using Edward;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using Newtonsoft.Json;

namespace FA_IO_Monitor
{
    public partial class RemoteEdit : Form
    {
        string modelName = string.Empty;
        string modelSize = string.Empty;
        bool isRemoteModel = false;

        frmMain frmMain;

        public RemoteEdit(bool isRemoteModel, string modelName, string modelSize,frmMain frmMain = null)
        {
            InitializeComponent();
            this.modelName = modelName;
            this.modelSize = modelSize;
            this.isRemoteModel = isRemoteModel;
            this.frmMain = frmMain;
        }

        private void RemoteEdit_Load(object sender, EventArgs e)
        {
            if (isRemoteModel)
            {
                this.Text = "远程文档编辑";
                button1.Text = "提交修改";
                string url = IniFile.IniReadValue(frmMain.IniSection.SysConfig.ToString(), "RemoteRequest ", frmMain.IniFilePath);
                textBox_RemoteUrl.Text = url;
            }
            else
            {
                this.Text = "本地文档编辑";
                label173.Visible = false;
                button2.Visible = false;
                textBox_RemoteUrl.Visible = false;
                if (!File.Exists(frmMain.modelNamePath))
                {
                    File.WriteAllText(frmMain.modelNamePath, string.Empty);
                }
                if (!File.Exists(frmMain.modelSizePath))
                {
                    File.WriteAllText(frmMain.modelSizePath, string.Empty);
                }
                modelName = File.ReadAllText(frmMain.modelNamePath, Encoding.UTF8);
                modelSize = File.ReadAllText(frmMain.modelSizePath, Encoding.UTF8);
            }
            textBox_ModelName.Text = LoadDocument(modelName);
            textBox_ModelSize.Text = LoadDocument(modelSize);
            tabControl1.Focus();
        }

        /// <summary>
        /// 加载文档格式
        /// </summary>
        /// <param name="text">文档内容</param>
        /// <returns></returns>
        private string LoadDocument(string text)
        {
            //兼容不同换行符
            var items = text.Replace("\r\n", "@").Replace("\n", "@").Split('@')
                 .Where(line => !string.IsNullOrWhiteSpace(line))
                 .OrderBy(line => line)
                 .GroupBy(line => line.FirstOrDefault())
                 .OrderBy(group => group.Key);
            StringBuilder result = new StringBuilder(20480);
            foreach (var group in items)
            {
                foreach (var line in group)
                {
                    result.AppendLine(line);
                }
                result.AppendLine();
            }
            return result.ToString();
        }


        private void textBox_RemoteUrl_TextChanged(object sender, EventArgs e)
        {
            IniFile.IniWriteValue(frmMain.IniSection.SysConfig.ToString(), "RemoteRequest", textBox_RemoteUrl.Text, frmMain.IniFilePath);
        }

        private async void  button1_Click(object sender, EventArgs e)
        {
            try
            {
                button1.Enabled = false;
                if (isRemoteModel)
                {
                    string url = textBox_RemoteUrl.Text;
                    if (string.IsNullOrWhiteSpace(url))
                    {
                        MessageBox.Show("未配置远程文档提交地址,请重试", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        textBox_RemoteUrl.Focus();
                        return;
                    }
                    if (MessageBox.Show("一旦修改将同步到所有启用远程文档的设备", "远程文档保存二次确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        frmMain.DataModel data = new frmMain.DataModel()
                        {
                            ModelName = textBox_ModelName.Text,
                            ModelSize = textBox_ModelSize.Text,
                            Name = Environment.MachineName + '_' + Environment.UserName
                        };
                        string json = JsonConvert.SerializeObject(data);
                        await Task.Run(() =>
                        {
                            bool result = SendPostRequest(url, json, out string info);
                            MessageBox.Show(info, result ? "修改成功" : "提交失败", MessageBoxButtons.OK, result ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                        });
                    }
                }
                else
                {
                    if (MessageBox.Show("文档保存二次确认", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        File.WriteAllText(frmMain.modelNamePath, textBox_ModelName.Text, Encoding.UTF8);
                        File.WriteAllText(frmMain.modelSizePath, textBox_ModelSize.Text, Encoding.UTF8);
                        // 重新加载机种尺寸
                        if (frmMain != null)
                        {
                            frmMain.LoadModelSize();
                        }
                        MessageBox.Show("保存成功");
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), isRemoteModel ? "提交失败" : "保存失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                button1.Enabled = true;
                tabControl1.Focus();
            }
        }

        /// <summary>
        /// 发送提交请求
        /// </summary>
        /// <param name="url"></param>
        /// <param name="jsonData"></param>
        /// <param name="info"></param>
        /// <returns></returns>
        private bool SendPostRequest(string url, string jsonData, out string info)
        {
            try
            {
                // 创建HttpWebRequest
                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json";
                // 将JSON数据写入请求流
                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(jsonData);
                    streamWriter.Flush();
                    streamWriter.Close();
                }
                // 获取响应
                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    using (var streamReader = new StreamReader(response.GetResponseStream()))
                    {
                        info = streamReader.ReadToEnd();
                        return true;
                    }
                }
            }
            catch (WebException ex)
            {
                info = $"WebException: {ex.Message}";
                return false;
            }
            catch (Exception ex)
            {
                info = $"Exception: {ex.Message}";
                return false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("将当前文本框中数据保存到本地ModelName.txt | ModelSize.txt,这将会覆盖当前本地文档,是否继续保存?", "覆盖提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                File.WriteAllText(frmMain.modelNamePath, textBox_ModelName.Text,Encoding.UTF8);
                File.WriteAllText(frmMain.modelSizePath, textBox_ModelSize.Text,Encoding.UTF8);
                MessageBox.Show("保存到本地成功");
            }
        }
    }
}
