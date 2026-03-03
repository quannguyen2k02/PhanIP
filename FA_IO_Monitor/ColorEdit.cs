using Edward;
using FA_IO_Monitor.WebFA;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using static FA_IO_Monitor.frmMain;

namespace FA_IO_Monitor
{
	public partial class ColorEdit : Form
	{
		/// <summary>
		/// 构造函数
		/// </summary>
		/// <param name="serviceTag"></param>
		/// <param name="filePath"></param>
		public ColorEdit(ServiceTag serviceTag,string filePath)
		{
			InitializeComponent();
			if (serviceTag != null)
			{
				txtUSN.Text = serviceTag.USN;
				txbColor.Text = serviceTag.CPNCOLOR;
				txbModel.Text = serviceTag.MODEL;
				if (File.Exists(filePath))
				{
					txbText.Text = File.ReadAllText(filePath);
				}
			}
		}

		WebFA.WebService ws = new WebService();

		/// <summary>
		/// 获取颜色
		/// </summary>
		/// <param name="usn">USN</param>
		/// <returns></returns>
		private bool GetColor(string usn,out string color,out string model)
		{
			bool result = false;
			color = string.Empty;
			model = string.Empty;
			clsInfoNameValue[] clsInfoNameValues = new clsInfoNameValue[] { };
			string keyInfoFromView = ws.GetKeyInfoFromView(usn, "TS", "53", ref clsInfoNameValues);
			if (keyInfoFromView == "OK")
			{
				result = true;
				foreach (var item in clsInfoNameValues)
				{
					switch (item.InfoName)
					{
						case "CPNCOLOR":
							color = item.InfoValue.Trim().Replace(",", "").Replace(" ", "");
							break;
						case "MODEL":
							model = item.InfoValue;
							break;
					}
				}
			}
			return result;
		}

		private void ColorEdit_Load(object sender, EventArgs e)
		{
			try
			{
				txbColor.Focus();
				ws.Url = IniFile.IniReadValue(IniSection.WebSet.ToString(), "WebService", IniFilePath); ;
				ws.Discover();
			}
			catch(Exception ex) 
			{
				MessageBox.Show(ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
				this.Close();
			}
		}

		/// <summary>
		/// SFCS查询
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void button_EditDocument_Click(object sender, EventArgs e)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(txtUSN.Text))
				{
					MessageBox.Show("USN为空");
					return;
				}
				if (GetColor(txtUSN.Text, out string color,out string model))
				{
					txbColor.Text = color;
					txbModel.Text = model;
				}
				else
				{
					throw new Exception(txbColor.Text);
				}
			}
			catch(Exception ex)
			{
				MessageBox.Show(ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		/// <summary>
		/// 保存修改
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				File.WriteAllText(modelColorPath, txbText.Text, Encoding.UTF8);
				MessageBox.Show("保存成功");
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "保存失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			string model = txbModel.Text;
			string color = txbColor.Text;
			string result = ModelColorTemplate(color, model);
			bool isOK = model != result;
			MessageBox.Show($"机种名称:[{model}]\r\n匹配模板:[{result}]\r\n机种颜色:[{color}]", isOK ? "匹配成功" : "匹配失败", MessageBoxButtons.OK, isOK ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        }


		/// <summary>
		/// 获取指定模板颜色并且返回指定调用的模板
		/// </summary>
		/// <param name="color">查询得颜色标志</param>
		/// <param name="atsTemplateName">匹配到的模板名称</param>
		/// <returns></returns>
		private string ModelColorTemplate(string color, string atsTemplateName)
		{
			Debug.WriteStep(1231, "匹配机种指定颜色模板");
			if (string.IsNullOrWhiteSpace(color))
			{
				return atsTemplateName;
			}
			string[] allLines = txbText.Lines;
			// 如果颜色文档中存在指定信息,则返回对应的模板
			foreach (var line in allLines)
			{
				string[] items = line.Split(',');
				// 判断当前行包含颜色以及机种模板名称
				if (items.Contains(color) && items.Contains(atsTemplateName))
				{
					string result = items.First();
					return result;
				}
				else
				{
				}
			}
			return atsTemplateName;
		}



	}
}
