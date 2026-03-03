using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;

namespace Edward
{
    class Http
    {
        public string url = @"http://";
        public string HostIP = "172.30.28.41";
        public string Content = "";
        public string boundary = "SweetyTestBoundary";
        public string EnterKey = "\r\n";

        public Http(string hostIP, int port)
        {
            url = url + hostIP + ":" + port.ToString();
        }

        public string HttpPost(string content)
        {
            string status_Send = "";
            try
            {
                Uri uri = new Uri(url);
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(uri);
                request.Method = "POST";
                request.ContentType = "text/plain;charset=utf8";
                byte[] contentBytes = Encoding.UTF8.GetBytes(content);

                using (Stream myRequestStream = request.GetRequestStream())//定义请求流
                {
                    myRequestStream.Write(contentBytes, 0, contentBytes.Length);//将字节写入流中
                }
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();//发送
                string encoding = response.ContentEncoding;
                if (encoding == null || encoding.Length < 1)
                {
                    encoding = "UTF-8";
                }
                Stream myResponseStream = response.GetResponseStream();//获取返回值
                StreamReader myStreamReader = new StreamReader(myResponseStream, Encoding.GetEncoding(encoding));
                string retString = myStreamReader.ReadToEnd();
                if (retString == content)
                    status_Send = "Upload to I40 is successful...";
                else
                    status_Send = "Upload to I40 is failed...";
                myResponseStream.Close();
            }
            catch (Exception ex)
            {
                status_Send = "Upload to I40 is failed..." + ex.Message;
                //Thread.Sleep(2000);
            }

            return status_Send;
        }
    }
}
