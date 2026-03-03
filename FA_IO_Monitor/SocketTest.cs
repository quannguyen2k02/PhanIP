using System;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace FA_IO_Monitor
{
    public partial class SocketTest : Form
    {
        public SocketTest()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string ip = maskedTextBox1.Text;
                int port = Convert.ToInt32(maskedTextBox2.Text);
                Task.Run(() =>
                {
                    try
                    {
                        MessageBox.Show("'" + SendTextToServer(ip, port, textBox1.Text) + "'", "Receive");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString(), "Socket Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 发送文本数据到指定的IP地址和端口
        /// </summary>
        /// <param name="serverIp">服务器的IP地址</param>
        /// <param name="port">服务器的端口</param>
        /// <param name="text">要发送的文本</param>
        internal static string SendTextToServer(string serverIp, int port, string text)
        {
            using (Socket clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
            {
                IPAddress ip = IPAddress.Parse(serverIp);
                IPEndPoint endPoint = new IPEndPoint(ip, port);
                clientSocket.Connect(endPoint);
                byte[] messageBytes = Encoding.UTF8.GetBytes(text);
                clientSocket.Send(messageBytes);
                byte[] buffer = new byte[1024];
                int bytesReceived = clientSocket.Receive(buffer);
                string response = Encoding.UTF8.GetString(buffer, 0, bytesReceived);
                clientSocket.Close();
                return response;
            }
        }
    }
}
