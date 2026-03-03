using System;
using System.IO;
using System.Text;
using System.Threading;

namespace FA_IO_Monitor
{
	/// <summary>
	/// 调试类
	/// </summary>
	internal class Debug
	{
		/// <summary>
		/// 锁
		/// </summary>
		static object lock_log = new object();
		/// <summary>
		/// 目录
		/// </summary>
		static string dir = frmMain.RunLogDir;
		/// <summary>
		/// 日志文件
		/// </summary>
		static string logPath { get { return Path.Combine(dir, DateTime.Now.ToString("yyyyMMdd") + ".log"); } }
		/// <summary>
		/// 写入控制台
		/// </summary>
		/// <param name="text"></param>
		internal static void WriteLine(string text)
		{
			bool lockTaken = false;
			try
			{
				if (!Directory.Exists(dir))
				{
					Directory.CreateDirectory(dir);
				}
				Monitor.Enter(lock_log, ref lockTaken);
				File.AppendAllText(logPath, text + Environment.NewLine, Encoding.UTF8);
				Console.WriteLine(text);
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(lock_log);
				}
			}
		}
		/// <summary>
		/// 记录运行步骤[引用数量+2]
		/// </summary>
		/// <param name="step">步骤号</param>
		/// <param name="remark">信息</param>
		internal static void WriteStep(int step,string remark)
		{
			int currentThreadID = Thread.CurrentThread.ManagedThreadId;
			WriteLine(string.Format("{0} [{1}] [{2}]:  [{3}]", DateTime.Now.ToString("HH:mm:ss.fff"), currentThreadID, step, remark));
		}

	}
}
