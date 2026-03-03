using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using Button = System.Windows.Forms.Button;

namespace FA_IO_Monitor
{
    public partial class MySqlTest : Form
    {
        public MySqlTest()
        {
            InitializeComponent();
        }

        MySqlConnection mysqlObj { get; set; } = null;


        private void WriteLine(string text)
        {
            txbLog.Text += DateTime.Now.ToString("HH:mm:ss.fff: ") + text + Environment.NewLine;
            txbLog.SelectionStart = txbLog.Text.Length;
            txbLog.ScrollToCaret();
        }

        private void btn_Write_Click(object sender, EventArgs e)
        {
            try
            {
                ((Button)sender).Enabled = false;
                if (mysqlObj is null || mysqlObj.State != ConnectionState.Open)
                {
                    WriteLine("数据库状态错误");
                    return;
                }
                string sql = $"replace into list() values('Test123', '9', '0.0.0.0', 'TEST', '{DateTime.Now:yyyyMMddHHmmss}');";
                MySqlCommand cmd = new MySqlCommand(sql, mysqlObj);
                cmd.CommandTimeout = 5000;
                int result = cmd.ExecuteNonQuery();
                WriteLine(result >= 1 ? "写入成功" : "写入失败");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ((Button)sender).Enabled = true;
            }
        }

        private void MySqlTest_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!(mysqlObj is null) && mysqlObj.State == ConnectionState.Open)
            { 
                mysqlObj.Close();
                mysqlObj.Dispose();
                mysqlObj = null;
            }
        }

        private void btn_Read_Click(object sender, EventArgs e)
        {
            try
            {
                ((Button)sender).Enabled = false;
                if (mysqlObj is null || mysqlObj.State != ConnectionState.Open)
                {
                    WriteLine("数据库状态错误");
                    return;
                }
                string sql = "SELECT line FROM list where sn = 'Test123';";
                MySqlCommand cmd = new MySqlCommand(sql, mysqlObj);
                cmd.CommandTimeout = 5000;
                WriteLine($"读取数据: '{cmd.ExecuteScalar()}'");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ((Button)sender).Enabled = true;
            }
        }

        private void btn_connect_Click(object sender, EventArgs e)
        {
            try
            {
                txbLog.Text = string.Empty;
                Button btn = (Button)sender;
                btn.Enabled = false;
                if (mysqlObj is null)
                {
                    WriteLine("创建连接对象");
                    mysqlObj = new MySqlConnection(txbConnectStr.Text);
                    WriteLine("开始连接数据库...");
                    mysqlObj.Open();
                    WriteLine($"连接结果 => {mysqlObj.State}");
                }
                else
                {
                    WriteLine("断开连接对象");
                    mysqlObj.Dispose();
                    mysqlObj = null;
                }
                if (mysqlObj != null && mysqlObj.State == ConnectionState.Open)
                {
                    btn.Text = "断开连接";
                }
                else
                {
                    btn.Text = "连接";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ((Button)sender).Enabled = true;
            }
        }

        private void MySqlTest_Load(object sender, EventArgs e)
        {
            txbConnectStr.Text = frmMain.ConnStr;
        }
    }
}
