using Edward;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.IO.Ports;
using MySql.Data.MySqlClient;
using System.Net.Sockets;
using System.Collections;
using System.Threading.Tasks;
using System.Data;
using System.Net;
using System.Runtime.InteropServices;
using Newtonsoft.Json;
using System.Management;
using SimpleWifi;
using System.Net.NetworkInformation;
using CheckBox = System.Windows.Forms.CheckBox;
using Application = System.Windows.Forms.Application;
using FA_IO_Monitor.WebFA;
using MySqlX.XDevAPI.Common;
using System.Globalization;
using System.Reflection.Emit;
namespace FA_IO_Monitor
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            Debug.WriteStep(0, "Initialize");
            InitializeComponent();
            MoniterModelSize();
            CheckForIllegalCrossThreadCalls = false;
        }

        #region 初始化三菱组件
        /// <summary>
        /// 初始化三菱组件
        /// </summary>
        void InitAxAct()
        {
            //组件对象资源
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            //创建实例
            this.axActSupportMsg1 = new AxActSupportMsgLib.AxActSupportMsg();
            this.axActPlc = new AxActProgTypeLib.AxActProgType();
            //初始化开始
            ((System.ComponentModel.ISupportInitialize)(this.axActSupportMsg1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.axActPlc)).BeginInit();
            // 设定组件
            this.axActSupportMsg1.Enabled = true;
            this.axActSupportMsg1.Location = new Point(1214, 58);
            this.axActSupportMsg1.Name = "axActSupportMsg1";
            this.axActSupportMsg1.OcxState = ((AxHost.State)(resources.GetObject("axActSupportMsg1.OcxState")));
            this.axActSupportMsg1.Size = new Size(32, 32);
            this.axActSupportMsg1.TabIndex = 16;
            // 设定组件
            this.axActPlc.Enabled = true;
            this.axActPlc.Location = new Point(932, 32);
            this.axActPlc.Name = "axActPlc";
            this.axActPlc.OcxState = ((AxHost.State)(resources.GetObject("axActPlc.OcxState")));
            this.axActPlc.Size = new Size(32, 32);
            this.axActPlc.TabIndex = 0;
            //添加到窗体
            this.Controls.Add(this.axActSupportMsg1);
            this.Controls.Add(this.axActPlc);
            //初始化完成
            ((System.ComponentModel.ISupportInitialize)(this.axActSupportMsg1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.axActPlc)).EndInit();
        }
        #endregion

        #region 防止屏幕闪烁
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }
        #endregion

        #region 參數
        /// <summary>
        /// 数据库对象
        /// </summary>
        MySqlConnection Mysql { get; set; }
        /// <summary>
        /// Web服务
        /// </summary>
        WebFA.WebService ws = new WebFA.WebService();

        /// <summary>
        /// 日志写入的队列实例
        /// </summary>
        Ike.Standard.DynamicQueue<string> LogQueue = new Ike.Standard.DynamicQueue<string>();
        /// <summary>
        /// 数据目录
        /// </summary>
        internal static string BasePath = @"D:\FA_IO_Monitor_Data\";
        /// <summary>
        /// 程序配置档文件路径
        /// </summary>
        internal static string IniFilePath = Path.Combine(BasePath, "SysConfig.ini");
        /// <summary>
        /// LOG目录
        /// </summary>
        internal static string AppLogFolder = Path.Combine(BasePath, "Log");
        /// <summary>
        /// 机种SN
        /// </summary>
        internal static readonly string PathName = Path.Combine(BasePath, "ModelSN.txt");
        /// <summary>
        /// 运行日志目录
        /// </summary>
        internal static readonly string RunLogDir = Path.Combine(BasePath, "RunLog");
        /// <summary>
        /// 所有运行日志目录
        /// </summary>
        internal static readonly string AllLogDir = Path.Combine(BasePath, "AllLog");
        /// <summary>
        /// 机种名称文档路径
        /// </summary>
        internal static readonly string modelNamePath = Path.Combine(BasePath, "ModelName.txt");
        /// <summary>
        /// 机种颜色名称文档路径
        /// </summary>
        internal static readonly string modelColorPath = Path.Combine(BasePath, "ModelColor.txt");
        internal static readonly string ModelTypeSPPath = Path.Combine(BasePath, "ModelTypeSP.txt");
        /// <summary>
        /// 机种尺寸文件路径
        /// </summary>
        internal static readonly string modelSizePath = Path.Combine(BasePath, "ModelSize.txt");
        /// <summary>
        /// 机种尺寸字典
        /// </summary>
        private Dictionary<string, int> sizeDic { get; set; }
        /// <summary>
        /// 获取当前是否设置为启用远程文档
        /// </summary>
        bool IsEnableRemoteDoc
        {
            get
            {
                return IniFile.IniReadValue(IniSection.SysConfig.ToString(), "DocumentMatching", IniFilePath) == "Remote";
            }
        }
        /// <summary>
        /// 程序启动时间
        /// </summary>
        private readonly DateTime openTime = DateTime.Now;
        /// <summary>
        /// Socket通讯计数
        /// </summary>
        int _SocketCount = 0;
        /// <summary>
        /// <inheritdoc cref="_SocketCount"/>
        /// </summary>
        int SocketCount
        {
            get
            {
                return _SocketCount;
            }
            set
            {

                if (value > 10000)
                {
                    value = 1;
                }
                _SocketCount = value;
                IniFile.IniWriteValue("Data", "SocketCount", value.ToString(), IniFilePath);
                ShowRatioValue(textBox_socket, SocketCount, SocketCount - SocketFail);
            }
        }
        /// <summary>
        /// Socket通讯Fail计数
        /// </summary>
        int _SocketFail = 0;
        /// <summary>
        /// <inheritdoc cref="_SocketFail"/>
        /// </summary>
        int SocketFail
        {
            get
            {
                return _SocketFail;
            }
            set
            {
                if (value > 10000)
                {
                    value = 1;
                }
                _SocketFail = value;
                IniFile.IniWriteValue("Data", "SocketFail", value.ToString(), IniFilePath);
                ShowRatioValue(textBox_socket, SocketCount, SocketCount - SocketFail);
            }
        }

        /// <summary>
        /// 待测电脑IP是否正常
        /// </summary>
        private bool ipIsOK { get; set; } = false;

        /// <summary>
        /// 远程文档是否获取成功标志
        /// </summary>
        bool RemoteDocIsSuccessfully { get; set; }
        //web
        static string WebService = "http://10.62.202.105/Tester.WebService/WebService.asmx";
        static string UseWebService = "1";
        //plc
        static string PLCIP = "172.20.88.26";
        static string szInfoRobot = "X1";
        static string sz1stPosition = "X2";
        static string szUrRun = "X76";
        static string sz1stWantDut = "M5100";
        static string sz2ndWantDut = "M5150";
        static string sz3rdWantDut = "M5200";
        static string sz4rdWantDut = "M5250";
        static string sz5stWantDut = "M5300";
        static string sz6ndWantDut = "M5350";
        static string sz7rdWantDut = "";
        static string sz8rdWantDut = "";

        static string szReady1 = "X10";
        static string szTestOK1 = "X11";
        static string szTestNG1 = "X12";
        static string szOutOK1 = "X13";
        static string szHaveDut1 = "X14";
        static string szInfoTest1 = "Y10";

        static string szReady2 = "X15";
        static string szTestOK2 = "X16";
        static string szTestNG2 = "X17";
        static string szOutOK2 = "X20";
        static string szHaveDut2 = "X21";
        static string szInfoTest2 = "Y11";

        static string szReady3 = "X22";
        static string szTestOK3 = "X23";
        static string szTestNG3 = "X24";
        static string szOutOK3 = "X25";
        static string szHaveDut3 = "X26";
        static string szInfoTest3 = "Y12";

        static string szReady4 = "X27";
        static string szTestOK4 = "X30";
        static string szTestNG4 = "X31";
        static string szOutOK4 = "X32";
        static string szHaveDut4 = "X33";
        static string szInfoTest4 = "Y13";

        static string szReady5 = "X34";
        static string szTestOK5 = "X35";
        static string szTestNG5 = "X36";
        static string szOutOK5 = "X37";
        static string szHaveDut5 = "X40";
        static string szInfoTest5 = "Y14";

        static string szReady6 = "X41";
        static string szTestOK6 = "X42";
        static string szTestNG6 = "X43";
        static string szOutOK6 = "X44";
        static string szHaveDut6 = "X45";
        static string szInfoTest6 = "Y15";

        static string szReady7 = "";
        static string szTestOK7 = "";
        static string szTestNG7 = "";
        static string szOutOK7 = "";
        static string szHaveDut7 = "";
        static string szInfoTest7 = "";

        static string szReady8 = "";
        static string szTestOK8 = "";
        static string szTestNG8 = "";
        static string szOutOK8 = "";
        static string szHaveDut8 = "";
        static string szInfoTest8 = "";

        static string StatusAddress = "D3000";
        static string URchange = "D1200";
        static string SS1 = "M2051";
        static string SS2 = "M2052";
        static string SS3 = "M2053";
        static string SS4 = "M2054";
        static string SS5 = "M2055";
        static string SS6 = "M2056";
        static string SS7 = "";
        static string SS8 = "";


        static string Line = "";

        //io equipments
        static string Use1Equ = "1";
        static string disk1Net = "W:";
        static string Use2Equ = "1";
        static string disk2Net = "X:";
        static string Use3Equ = "1";
        static string disk3Net = "Y:";
        static string Use4Equ = "1";
        static string disk4Net = "Z:";
        static string Equ1stIP = "172.15.1.2";
        static string Equ2ndIP = "172.15.1.3";
        static string Equ3rdIP = "172.15.1.4";
        static string Equ4thIP = "172.15.1.5";
        //new
        static string Use5Equ = "0";
        static string disk5Net = "T:";
        static string Use6Equ = "0";
        static string disk6Net = "U:";
        static string Use7Equ = "0";
        static string disk7Net = "V:";
        static string Use8Equ = "0";
        static string disk8Net = "W:";
        static string Equ5stIP = "172.15.1.6";
        static string Equ6ndIP = "172.15.1.7";
        static string Equ7rdIP = "172.15.1.8";
        static string Equ8thIP = "172.15.1.9";
        //
        static string ByStation = "0";
        /// <summary>
        /// 分配IP到数据库
        /// </summary>
        static string Diliverip = "0";
        /// <summary>
        /// 分配IP到被测电脑
        /// </summary>
        static string SocketSendIP = "0";
        static string CheckBC = "0";


        //comport
        static string Comport = "";
        static string UseBarcode = "1";
        static int BarLength = 7;
        static int BarTimeout = 1;
        static int SNMaxCached = 1;
        static string SendString = "0";
        static string UseTcp = "1";
        static string ServerIp = "127.0.0.1";
        static string ServerPort = "2001";

        /// <summary>
        ///数据库服务地址
        /// </summary>
        static string DBIP = "127.0.0.1";
        /// <summary>
        /// 数据库登录用户名
        /// </summary>
        static string DBID = "root";
        /// <summary>
        /// 数据库登录密码
        /// </summary>
        static string Password = "123456";
        /// <summary>
        /// 数据库名称
        /// </summary>
        static string DBName = "iotest";
        /// <summary>
        /// 数据库连接字符串
        /// </summary>
        internal static string ConnStr
        {
            get
            {
                return string.Format("Server={0};Database={1};UserID={2};Password={3};SslMode=None;", DBIP, DBName, DBID, Password);
            }
        }

        static string LastSN = "";

        /// <summary>
        /// IO側插設備的List
        /// </summary>
        List<IOEquipment> IOEuqiments = new List<IOEquipment>();
        /// <summary>
        /// 當前暫存的service tag相關信息
        /// </summary>
        List<ServiceTag> ServiceTags = new List<ServiceTag>();
        /// <summary>
        /// 正在使用的service tag
        /// </summary>
        ServiceTag STAG_IN_USE = new ServiceTag();
        SerialPort spBarcode;
        /// <summary>
        /// 远程文档数据
        /// </summary>
        private DataModel remoteModelData = new frmMain.DataModel();

        /// <summary>
        /// 是否成功鏈接上webservice
        /// </summary>
        bool b_connectWebService = false;
        /// <summary>
        /// 是否成功連接上PLC
        /// </summary>
        bool b_connectPLC = false;
        /// <summary>
        /// 是否成功打開串口
        /// </summary>
        bool b_openComport = false;
        bool b_openTcp = false;
        /// <summary>
        /// 是否運行檢查PLC狀態的綫程
        /// </summary>
        bool b_IschkPLCStatusRun = false;
        /// <summary>
        /// 刷條碼是否成功
        /// </summary>
        bool b_IsGetBarcode = false;


        //
        public Thread chkPLCStatus;
        public Thread appRun;

        //plc status

        public int LastInfoRobot = -1;
        public int Last1stPosition = -1;
        public int LastUrRun = -1;
        public int Last1stWantDut = -1;
        public int Last2ndWantDut = -1;
        public int Last3rdWantDut = -1;
        public int Last4rdWantDut = -1;

        public int Last5stWantDut = -1;
        public int Last6ndWantDut = -1;
        public int Last7rdWantDut = -1;
        public int Last8rdWantDut = -1;

        public int LastReady1 = -1;
        public int LastTestOK1 = -1;
        public int LastTestNG1 = -1;
        public int LastOutOK1 = -1;
        public int LastHaveDut1 = -1;
        public int LastInfoTest1 = -1;

        public int LastReady2 = -1;
        public int LastTestOK2 = -1;
        public int LastTestNG2 = -1;
        public int LastOutOK2 = -1;
        public int LastHaveDut2 = -1;
        public int LastInfoTest2 = -1;

        public int LastReady3 = -1;
        public int LastTestOK3 = -1;
        public int LastTestNG3 = -1;
        public int LastOutOK3 = -1;
        public int LastHaveDut3 = -1;
        public int LastInfoTest3 = -1;

        public int LastReady4 = -1;
        public int LastTestOK4 = -1;
        public int LastTestNG4 = -1;
        public int LastOutOK4 = -1;
        public int LastHaveDut4 = -1;
        public int LastInfoTest4 = -1;

        public int LastReady5 = -1;
        public int LastTestOK5 = -1;
        public int LastTestNG5 = -1;
        public int LastOutOK5 = -1;
        public int LastHaveDut5 = -1;
        public int LastInfoTest5 = -1;

        public int LastReady6 = -1;
        public int LastTestOK6 = -1;
        public int LastTestNG6 = -1;
        public int LastOutOK6 = -1;
        public int LastHaveDut6 = -1;
        public int LastInfoTest6 = -1;

        public int LastReady7 = -1;
        public int LastTestOK7 = -1;
        public int LastTestNG7 = -1;
        public int LastOutOK7 = -1;
        public int LastHaveDut7 = -1;
        public int LastInfoTest7 = -1;

        public int LastReady8 = -1;
        public int LastTestOK8 = -1;
        public int LastTestNG8 = -1;
        public int LastOutOK8 = -1;
        public int LastHaveDut8 = -1;
        public int LastInfoTest8 = -1;



        int iScanTotal = 0;
        int iScanOK_TotalTest = 0;

        int iTestTotalOK = 0;
        int iTestTotal1 = 0;
        int iTestTotal2 = 0;
        int iTestTotal3 = 0;
        int iTestTotal4 = 0;
        int iTestTotal5 = 0;
        int iTestTotal6 = 0;
        int iTestTotal7 = 0;
        int iTestTotal8 = 0;
        int iTestOK1 = 0;
        int iTestOK2 = 0;
        int iTestOK3 = 0;
        int iTestOK4 = 0;
        int iTestOK5 = 0;
        int iTestOK6 = 0;
        int iTestOK7 = 0;
        int iTestOK8 = 0;

        /// <summary>
        /// 测试中状态颜色
        /// </summary>
        Color testingColor = Color.LightGreen;
        /// <summary>
        /// 测试完成状态颜色
        /// </summary>
        Color testedColor = Color.LightSteelBlue;
        /// <summary>
        /// 设备要料状态颜色
        /// </summary>
        Color wantDutColor = Color.Bisque;
        /// <summary>
        /// 设备默认状态颜色
        /// </summary>
        Color defaultColor = Color.LightGray;
        /// <summary>
        /// 设备空闲状态颜色
        /// </summary>
        Color emptyColor = Color.White;
        /// <summary>
        /// WIFI实例
        /// </summary>
        Wifi wifi = new Wifi();


        public class DataModel
        {
            public string ModelName { get; set; } = string.Empty;
            public string ModelSize { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
        }


        public enum MessageType
        {
            Begin,
            Success,
            Failure,
            Warning,
            Error
        }

        public enum IniSection
        {
            SysConfig,
            WebSet,
            PLCSet,
            IOSet,
            NetSet,
            Testset,
            ComSet,
            DBSet,
            I40Set,
            SnComparison
        }

        public enum LogType
        {
            SysLog,
            SNScanlog,
            SNLog,
            I40Log
        }

        /// <summary>
        /// 设备信息结构
        /// </summary>
        class IOEquipment
        {
            public int StationNo { set; get; }
            public string ServTag { set; get; }
            public string NetDisk { set; get; }
            /// <summary>
            /// 设备是否启用
            /// </summary>
            public bool? IsUse { set; get; }
            /// <summary>
            /// 设备是否要料
            /// </summary>
            public bool IsWantDut { set; get; }
            public string IP { set; get; }
            public string status { set; get; }
            public int CT { set; get; }
            public int WaitTime { set; get; }
            public int RunTime { set; get; }
            public bool IsHaveDut { set; get; }
            public bool IsTestComplete { set; get; }

        }

        /// <summary>
        /// 当前机台信息结构
        /// </summary>
        public class ServiceTag
        {
            /// <summary>
            /// 是否被分配
            /// </summary>
            public bool IsUse { set; get; } = false;
            /// <summary>
            /// SN
            /// </summary>
            public string USN { set; get; }
            /// <summary>
            /// 待测电脑IP,需要启用分配设备IP到待测电脑时才会使用此项
            /// </summary>
            public string ComputerUnderTestIP { set; get; } = string.Empty;
            /// <summary>
            /// 机种名称
            /// </summary>
            public string MODEL { set; get; }
            /// <summary>
            /// IO设备编号
            /// </summary>
            public string STATION { set; get; }
            public string CPNCOLOR { set; get; }
            public string MODELFAMILY { set; get; }
            /// <summary>
            /// 线别
            /// </summary>
            public string LINE { set; get; }
            /// <summary>
            /// 日期
            /// </summary>
            public string DATETIME { set; get; }
            public string TypeSP { set; get; }


        }

        public class ModelSize
        {
            private string _name;
            private int _size;
            /// <summary>
            /// 机种名称
            /// </summary>
            public string Name { get => _name; set => _name = value; }
            /// <summary>
            /// 机种尺寸
            /// </summary>
            public int Size { get => _size; set => _size = value; }
        }




        #endregion

        #region Ini 配置


        /// <summary>
        /// create ini file
        /// </summary>
        /// <param name="inifilepath">ini file path </param>
        public static void createIniFile(string inifilepath)
        {
            IniFile.CreateIniFile(inifilepath);
            //File.SetAttributes(inifilepath, FileAttributes.Hidden);
            //IniFile.IniWriteValue(IniSection.SysConfig.ToString(), "AppName", AppName, inifilepath);
            IniFile.IniWriteValue(IniSection.WebSet.ToString(), "WebService", WebService, inifilepath);
            IniFile.IniWriteValue(IniSection.WebSet.ToString(), "UseWebService", UseWebService, inifilepath);

            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "PLCIP", PLCIP, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "szInfoRobot", szInfoRobot, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "sz1stPosition", sz1stPosition, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "szUrRun", szUrRun, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "sz1stWantDut", sz1stWantDut, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "sz2ndWantDut", sz2ndWantDut, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "sz3rdWantDut", sz3rdWantDut, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "sz4rdWantDut", sz4rdWantDut, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "Ready1", szReady1, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestOK1", szTestOK1, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestNG1", szTestNG1, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "OutOK1", szOutOK1, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "HaveDut1", szHaveDut1, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "InfoTest1", szInfoTest1, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "Ready2", szReady2, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestOK2", szTestOK2, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestNG2", szTestNG2, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "OutOK2", szOutOK2, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "HaveDut2", szHaveDut2, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "InfoTest2", szInfoTest2, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "Ready3", szReady3, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestOK3", szTestOK3, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestNG3", szTestNG3, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "OutDut3", szOutOK3, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "HaveDut3", szHaveDut3, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "InfoTest3", szInfoTest3, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "Ready4", szReady4, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestOK4", szTestOK4, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestNG4", szTestNG4, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "OutOK4", szOutOK4, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "HaveDut4", szHaveDut4, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "InfoTest4", szInfoTest4, inifilepath);
            //new
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "sz5stWantDut", sz5stWantDut, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "sz6ndWantDut", sz6ndWantDut, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "sz7rdWantDut", sz7rdWantDut, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "sz8rdWantDut", sz8rdWantDut, inifilepath);

            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "Ready5", szReady5, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestOK5", szTestOK5, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestNG5", szTestNG5, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "OutOK5", szOutOK5, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "HaveDut5", szHaveDut5, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "InfoTest5", szInfoTest5, inifilepath);

            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "Ready6", szReady6, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestOK6", szTestOK6, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestNG6", szTestNG6, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "OutOK6", szOutOK6, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "HaveDut6", szHaveDut6, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "InfoTest6", szInfoTest6, inifilepath);

            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "Ready7", szReady7, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestOK7", szTestOK7, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestNG7", szTestNG7, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "OutDut7", szOutOK7, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "HaveDut7", szHaveDut7, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "InfoTest7", szInfoTest7, inifilepath);

            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "Ready8", szReady8, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestOK8", szTestOK8, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestNG8", szTestNG8, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "OutOK8", szOutOK8, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "HaveDut8", szHaveDut8, inifilepath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "InfoTest8", szInfoTest8, inifilepath);

            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "SS1", SS1, IniFilePath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "SS2", SS2, IniFilePath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "SS3", SS3, IniFilePath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "SS4", SS4, IniFilePath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "SS5", SS5, IniFilePath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "SS6", SS6, IniFilePath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "SS7", SS7, IniFilePath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "SS8", SS8, IniFilePath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "Line", Line, IniFilePath);

            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Use1Equ", Use1Equ, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "disk1Net", disk1Net, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Use2Equ", Use2Equ, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "disk2Net", disk2Net, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Use3Equ", Use3Equ, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "disk3Net", disk3Net, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Use4Equ", Use4Equ, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "disk4Net", disk4Net, inifilepath);

            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Use5Equ", Use5Equ, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "disk5Net", disk5Net, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Use6Equ", Use6Equ, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "disk6Net", disk6Net, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Use7Equ", Use7Equ, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "disk7Net", disk7Net, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Use8Equ", Use8Equ, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "disk8Net", disk8Net, inifilepath);

            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Equ1stIP", Equ1stIP, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Equ2ndIP", Equ2ndIP, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Equ3rdIP", Equ3rdIP, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Equ4thIP", Equ4thIP, inifilepath);

            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Equ5stIP", Equ5stIP, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Equ6ndIP", Equ6ndIP, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Equ7rdIP", Equ7rdIP, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Equ8thIP", Equ8thIP, inifilepath);

            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "ByStation", ByStation, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Diliverip", Diliverip, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "SocketSendIP", SocketSendIP, inifilepath);
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "CheckBC", CheckBC, inifilepath);

            IniFile.IniWriteValue(IniSection.ComSet.ToString(), "UseBarcode", UseBarcode, inifilepath);
            IniFile.IniWriteValue(IniSection.ComSet.ToString(), "Comport", Comport, inifilepath);
            IniFile.IniWriteValue(IniSection.ComSet.ToString(), "BarLength", BarLength.ToString(), inifilepath);
            IniFile.IniWriteValue(IniSection.ComSet.ToString(), "BarTimeout", BarTimeout.ToString(), inifilepath);
            IniFile.IniWriteValue(IniSection.ComSet.ToString(), "SNMaxCached", SNMaxCached.ToString(), IniFilePath);

            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "StatusAddress", StatusAddress, IniFilePath);
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "URchange", URchange, IniFilePath);

            IniFile.IniWriteValue(IniSection.DBSet.ToString(), "DBIP", DBIP, inifilepath);
            IniFile.IniWriteValue(IniSection.DBSet.ToString(), "DBID", DBID, inifilepath);
            IniFile.IniWriteValue(IniSection.DBSet.ToString(), "Password", Password, inifilepath);
            IniFile.IniWriteValue(IniSection.DBSet.ToString(), "DBName", DBName, inifilepath);

            IniFile.IniWriteValue(IniSection.SnComparison.ToString(), "IP", "127.0.0.1", inifilepath);
            IniFile.IniWriteValue(IniSection.SnComparison.ToString(), "Port", "5200", inifilepath);
            IniFile.IniWriteValue(IniSection.SnComparison.ToString(), "Enable", "False", inifilepath);


        }


        /// <summary>
        /// read ini file value 
        /// </summary>
        /// <param name="inifilepath">ini file path</param>
        public void readIniValue(string inifilepath)
        {

            WebService = IniFile.IniReadValue(IniSection.WebSet.ToString(), "WebService", inifilepath);
            UseWebService = IniFile.IniReadValue(IniSection.WebSet.ToString(), "UseWebService", inifilepath);

            PLCIP = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "PLCIP", inifilepath);
            szInfoRobot = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "szInfoRobot", inifilepath);
            sz1stPosition = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "sz1stPosition", inifilepath);
            szUrRun = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "szUrRun", inifilepath);
            sz1stWantDut = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "sz1stWantDut", inifilepath);
            sz2ndWantDut = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "sz2ndWantDut", inifilepath);
            sz3rdWantDut = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "sz3rdWantDut", inifilepath);
            sz4rdWantDut = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "sz4rdWantDut", inifilepath);
            sz5stWantDut = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "sz5stWantDut", inifilepath);
            sz6ndWantDut = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "sz6ndWantDut", inifilepath);
            sz7rdWantDut = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "sz7rdWantDut", inifilepath);
            sz8rdWantDut = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "sz8rdWantDut", inifilepath);

            szReady1 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "Ready1", inifilepath);
            szTestOK1 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "TestOK1", inifilepath);
            szTestNG1 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "TestNG1", inifilepath);
            szOutOK1 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "OutOK1", inifilepath);
            szHaveDut1 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "HaveDut1", inifilepath);
            szInfoTest1 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "InfoTest1", inifilepath);
            szReady2 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "Ready2", inifilepath);
            szTestOK2 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "TestOK2", inifilepath);
            szTestNG2 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "TestNG2", inifilepath);
            szOutOK2 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "OutOK2", inifilepath);
            szHaveDut2 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "HaveDut2", inifilepath);
            szInfoTest2 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "InfoTest2", inifilepath);
            szReady3 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "Ready3", inifilepath);
            szTestOK3 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "TestOK3", inifilepath);
            szTestNG3 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "TestNG3", inifilepath);
            szOutOK3 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "OutDut3", inifilepath);
            szHaveDut3 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "HaveDut3", inifilepath);
            szInfoTest3 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "InfoTest3", inifilepath);
            szReady4 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "Ready4", inifilepath);
            szTestOK4 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "TestOK4", inifilepath);
            szTestNG4 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "TestNG4", inifilepath);
            szOutOK4 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "OutOK4", inifilepath);
            szHaveDut4 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "HaveDut4", inifilepath);
            szInfoTest4 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "InfoTest4", inifilepath);
            szReady5 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "Ready5", inifilepath);
            szTestOK5 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "TestOK5", inifilepath);
            szTestNG5 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "TestNG5", inifilepath);
            szOutOK5 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "OutOK5", inifilepath);
            szHaveDut5 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "HaveDut5", inifilepath);
            szInfoTest5 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "InfoTest5", inifilepath);
            szReady6 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "Ready6", inifilepath);
            szTestOK6 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "TestOK6", inifilepath);
            szTestNG6 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "TestNG6", inifilepath);
            szOutOK6 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "OutOK6", inifilepath);
            szHaveDut6 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "HaveDut6", inifilepath);
            szInfoTest6 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "InfoTest6", inifilepath);
            szReady7 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "Ready7", inifilepath);
            szTestOK7 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "TestOK7", inifilepath);
            szTestNG7 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "TestNG7", inifilepath);
            szOutOK7 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "OutDut7", inifilepath);
            szHaveDut7 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "HaveDut7", inifilepath);
            szInfoTest7 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "InfoTest7", inifilepath);
            szReady8 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "Ready8", inifilepath);
            szTestOK8 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "TestOK8", inifilepath);
            szTestNG8 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "TestNG8", inifilepath);
            szOutOK8 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "OutOK8", inifilepath);
            szHaveDut8 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "HaveDut8", inifilepath);
            szInfoTest8 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "InfoTest8", inifilepath);
            StatusAddress = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "StatusAddress", inifilepath);
            URchange = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "URchange", inifilepath);
            SS1 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "SS1", inifilepath);
            SS2 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "SS2", inifilepath);
            SS3 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "SS3", inifilepath);
            SS4 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "SS4", inifilepath);
            SS5 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "SS5", inifilepath);
            SS6 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "SS6", inifilepath);
            SS7 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "SS7", inifilepath);
            SS8 = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "SS8", inifilepath);
            Line = IniFile.IniReadValue(IniSection.PLCSet.ToString(), "Line", IniFilePath);


            Use1Equ = IniFile.IniReadValue(IniSection.IOSet.ToString(), "Use1Equ", inifilepath);
            disk1Net = IniFile.IniReadValue(IniSection.IOSet.ToString(), "disk1Net", inifilepath);
            Use2Equ = IniFile.IniReadValue(IniSection.IOSet.ToString(), "Use2Equ", inifilepath);
            disk2Net = IniFile.IniReadValue(IniSection.IOSet.ToString(), "disk2Net", inifilepath);
            Use3Equ = IniFile.IniReadValue(IniSection.IOSet.ToString(), "Use3Equ", inifilepath);
            disk3Net = IniFile.IniReadValue(IniSection.IOSet.ToString(), "disk3Net", inifilepath);
            Use4Equ = IniFile.IniReadValue(IniSection.IOSet.ToString(), "Use4Equ", inifilepath);
            disk4Net = IniFile.IniReadValue(IniSection.IOSet.ToString(), "disk4Net", inifilepath);
            Use5Equ = IniFile.IniReadValue(IniSection.IOSet.ToString(), "Use5Equ", inifilepath);
            disk5Net = IniFile.IniReadValue(IniSection.IOSet.ToString(), "disk5Net", inifilepath);
            Use6Equ = IniFile.IniReadValue(IniSection.IOSet.ToString(), "Use6Equ", inifilepath);
            disk6Net = IniFile.IniReadValue(IniSection.IOSet.ToString(), "disk6Net", inifilepath);
            Use7Equ = IniFile.IniReadValue(IniSection.IOSet.ToString(), "Use7Equ", inifilepath);
            disk7Net = IniFile.IniReadValue(IniSection.IOSet.ToString(), "disk7Net", inifilepath);
            Use8Equ = IniFile.IniReadValue(IniSection.IOSet.ToString(), "Use8Equ", inifilepath);
            disk8Net = IniFile.IniReadValue(IniSection.IOSet.ToString(), "disk8Net", inifilepath);
            Equ1stIP = IniFile.IniReadValue(IniSection.IOSet.ToString(), "Equ1stIP", inifilepath);
            Equ2ndIP = IniFile.IniReadValue(IniSection.IOSet.ToString(), "Equ2ndIP", inifilepath);
            Equ3rdIP = IniFile.IniReadValue(IniSection.IOSet.ToString(), "Equ3rdIP", inifilepath);
            Equ4thIP = IniFile.IniReadValue(IniSection.IOSet.ToString(), "Equ4thIP", inifilepath);
            Equ5stIP = IniFile.IniReadValue(IniSection.IOSet.ToString(), "Equ5stIP", inifilepath);
            Equ6ndIP = IniFile.IniReadValue(IniSection.IOSet.ToString(), "Equ6ndIP", inifilepath);
            Equ7rdIP = IniFile.IniReadValue(IniSection.IOSet.ToString(), "Equ7rdIP", inifilepath);
            Equ8thIP = IniFile.IniReadValue(IniSection.IOSet.ToString(), "Equ8thIP", inifilepath);
            ByStation = IniFile.IniReadValue(IniSection.IOSet.ToString(), "ByStation", inifilepath);
            Diliverip = IniFile.IniReadValue(IniSection.IOSet.ToString(), "Diliverip", inifilepath);
            SocketSendIP = IniFile.IniReadValue(IniSection.IOSet.ToString(), "SocketSendIP", inifilepath);
            CheckBC = IniFile.IniReadValue(IniSection.IOSet.ToString(), "CheckBC", inifilepath);

            UseBarcode = IniFile.IniReadValue(IniSection.ComSet.ToString(), "UseBarcode", inifilepath);
            Comport = IniFile.IniReadValue(IniSection.ComSet.ToString(), "Comport", inifilepath);

            try
            {
                BarLength = Convert.ToInt16(IniFile.IniReadValue(IniSection.ComSet.ToString(), "BarLength", inifilepath));
            }
            catch (Exception)
            {
                BarLength = 7;
            }

            try
            {
                BarTimeout = Convert.ToInt16(IniFile.IniReadValue(IniSection.ComSet.ToString(), "BarTimeout", inifilepath));
            }
            catch (Exception)
            {
                BarTimeout = 1;
            }



            if (int.TryParse(IniFile.IniReadValue(IniSection.ComSet.ToString(), "SNMaxCached", inifilepath), out int ret))
                SNMaxCached = ret;
            else
            {
                ShowMessageInternal(MessageType.Error, richMsg, "SNMaxCached格式不正确,设置成默认值1");
                SNMaxCached = 1;
                IniFile.IniWriteValue(IniSection.ComSet.ToString(), "SNMaxCached", SNMaxCached.ToString(), inifilepath);
            }

            SendString = IniFile.IniReadValue(IniSection.ComSet.ToString(), "SendString", inifilepath);
            UseTcp = IniFile.IniReadValue(IniSection.ComSet.ToString(), "UseTcp", inifilepath);
            ServerIp = IniFile.IniReadValue(IniSection.ComSet.ToString(), "ServerIp", inifilepath);
            ServerPort = IniFile.IniReadValue(IniSection.ComSet.ToString(), "ServerPort", inifilepath);



            DBIP = IniFile.IniReadValue(IniSection.DBSet.ToString(), "DBIP", inifilepath);
            DBID = IniFile.IniReadValue(IniSection.DBSet.ToString(), "DBID", inifilepath);
            Password = IniFile.IniReadValue(IniSection.DBSet.ToString(), "Password", inifilepath);
            DBName = IniFile.IniReadValue(IniSection.DBSet.ToString(), "DBName", inifilepath);

            if (bool.TryParse(IniFile.IniReadValue(IniSection.SnComparison.ToString(), "Enable", inifilepath).Trim(), out bool snIsEnable))
            {
                ckbSnEnable.Checked = snIsEnable;
            }
            string snIp = IniFile.IniReadValue(IniSection.SnComparison.ToString(), "IP", inifilepath).Trim();
            if (string.IsNullOrWhiteSpace(snIp))
            {
                txbSnIP.Text = snIp;
            }
            if (int.TryParse(IniFile.IniReadValue(IniSection.SnComparison.ToString(), "Port", inifilepath).Trim(), out ret))
            {
                txbSnPort.Text = ret.ToString();
            }
            string ioUser = IniFile.IniReadValue(IniSection.IOSet.ToString(), "User", inifilepath).Trim();
            txb_io_user.Text = ioUser;
            string ioUserPassword = IniFile.IniReadValue(IniSection.IOSet.ToString(), "Password", inifilepath).Trim();
            txb_io_password.Text = ioUserPassword;
            //if (string.IsNullOrWhiteSpace(ioUser) || string.IsNullOrWhiteSpace(ioUserPassword))
            //{
            //    MessageBox.Show("未配置IO设备电脑用户名或密码", "Tips", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}

        }

        private void LoadIniData()
        {
            txtWebService.Text = WebService;
            LoadBoolUIChange(UseWebService, chkUseWeb, txtWebService);
            txtPLCIP.Text = PLCIP;
            txtInfoRobot.Text = szInfoRobot;
            txt1stPosition.Text = sz1stPosition;
            txtUrRun.Text = szUrRun;
            txt1stWantDut.Text = sz1stWantDut;
            txt2ndWantDut.Text = sz2ndWantDut;
            txt3rdWantDut.Text = sz3rdWantDut;
            txt4thWantDut.Text = sz4rdWantDut;
            txt5stWantDut.Text = sz5stWantDut;
            txt6ndWantDut.Text = sz6ndWantDut;
            txt7rdWantDut.Text = sz7rdWantDut;
            txt8thWantDut.Text = sz8rdWantDut;
            txtReady1.Text = szReady1;
            txtTestOK1.Text = szTestOK1;
            txtTestNG1.Text = szTestNG1;
            txtOutOK1.Text = szOutOK1;
            txtHaveDut1.Text = szHaveDut1;
            txtInfoTest1.Text = szInfoTest1;
            txtReady2.Text = szReady2;
            txtTestOK2.Text = szTestOK2;
            txtTestNG2.Text = szTestNG2;
            txtOutOK2.Text = szOutOK2;
            txtHaveDut2.Text = szHaveDut2;
            txtInfoTest2.Text = szInfoTest2;
            txtReady3.Text = szReady3;
            txtTestOK3.Text = szTestOK3;
            txtTestNG3.Text = szTestNG3;
            txtOutOK3.Text = szOutOK3;
            txtHaveDut3.Text = szHaveDut3;
            txtInfoTest3.Text = szInfoTest3;
            txtReady4.Text = szReady4;
            txtTestOK4.Text = szTestOK4;
            txtTestNG4.Text = szTestNG4;
            txtOutOK4.Text = szOutOK4;
            txtHaveDut4.Text = szHaveDut4;
            txtInfoTest4.Text = szInfoTest4;

            txtReady5.Text = szReady5;
            txtTestOK5.Text = szTestOK5;
            txtTestNG5.Text = szTestNG5;
            txtOutOK5.Text = szOutOK5;
            txtHaveDut5.Text = szHaveDut5;
            txtInfoTest5.Text = szInfoTest5;
            txtReady6.Text = szReady6;
            txtTestOK6.Text = szTestOK6;
            txtTestNG6.Text = szTestNG6;
            txtOutOK6.Text = szOutOK6;
            txtHaveDut6.Text = szHaveDut6;
            txtInfoTest6.Text = szInfoTest6;
            txtReady7.Text = szReady7;
            txtTestOK7.Text = szTestOK7;
            txtTestNG7.Text = szTestNG7;
            txtOutOK7.Text = szOutOK7;
            txtHaveDut7.Text = szHaveDut7;
            txtInfoTest7.Text = szInfoTest7;
            txtReady8.Text = szReady8;
            txtTestOK8.Text = szTestOK8;
            txtTestNG8.Text = szTestNG8;
            txtOutOK8.Text = szOutOK8;
            txtHaveDut8.Text = szHaveDut8;
            txtInfoTest8.Text = szInfoTest8;

            LoadBoolUIChange(Use1Equ, chkUse1Equ, txt1stNetDisk);
            txt1stNetDisk.Text = disk1Net;
            txt1stIp.Text = Equ1stIP;
            LoadBoolUIChange(Use2Equ, chkUse2Equ, txt2ndNetDisk);
            txt2ndNetDisk.Text = disk2Net;
            txt2ndIp.Text = Equ2ndIP;
            LoadBoolUIChange(Use3Equ, chkUse3Equ, txt3rdNetDisk);
            txt3rdNetDisk.Text = disk3Net;
            txt3rdIp.Text = Equ3rdIP;
            LoadBoolUIChange(Use4Equ, chkUse4Equ, txt4thNetDisk);
            txt4thNetDisk.Text = disk4Net;
            txt4thIp.Text = Equ4thIP;
            LoadBoolUIChange(Use5Equ, chkUse5Equ, txt5stNetDisk);
            txt5stNetDisk.Text = disk5Net;
            txt5stIp.Text = Equ5stIP;
            LoadBoolUIChange(Use6Equ, chkUse6Equ, txt6ndNetDisk);
            txt6ndNetDisk.Text = disk6Net;
            txt6ndIp.Text = Equ6ndIP;
            LoadBoolUIChange(Use7Equ, chkUse7Equ, txt7rdNetDisk);
            txt7rdNetDisk.Text = disk7Net;
            txt7rdIp.Text = Equ7rdIP;
            LoadBoolUIChange(Use8Equ, chkUse8Equ, txt8thNetDisk);
            txt8thNetDisk.Text = disk8Net;
            txt8thIp.Text = Equ8thIP;

            if (int.TryParse(ByStation, out int ret))
                checkBox_bystation.Checked = Convert.ToBoolean(ret);
            if (int.TryParse(Diliverip, out int retv))
                checkBox_dip.Checked = Convert.ToBoolean(retv);
            if (int.TryParse(SocketSendIP, out retv))
                checkBox_SocketSendIP.Checked = Convert.ToBoolean(retv);
            if (int.TryParse(CheckBC, out int retva))
                checkBox_checkBC.Checked = Convert.ToBoolean(retva);

            LoadBoolUIChange(UseBarcode, chkUseBarcode, cbComport);
            cbComport.Text = Comport;
            txtBarLength.Text = BarLength.ToString();
            txtBarTimeOut.Text = BarTimeout.ToString();
            textBox_snCache.Text = SNMaxCached.ToString();

            if (SendString == "1")
                checkBox_sendStr.Checked = true;
            if (UseTcp == "1")
                checkBox_tcp.Checked = true;
            textBox_serverIP.Text = ServerIp;
            textBox_serverPort.Text = ServerPort;

            //

            txtDBIP.Text = DBIP;
            txtDBID.Text = DBID;
            txtPassword.Text = Password;
            txtDBName.Text = DBName;

            //
            textBox_status.Text = StatusAddress;
            textBox_URchange.Text = URchange;
            textBox_line.Text = Line;
            textBox_ss1.Text = SS1;
            textBox_ss2.Text = SS2;
            textBox_ss3.Text = SS3;
            textBox_ss4.Text = SS4;
            textBox_ss5.Text = SS5;
            textBox_ss6.Text = SS6;
            textBox_ss7.Text = SS7;
            textBox_ss8.Text = SS8;

            string remotePostUrl = IniFile.IniReadValue(IniSection.SysConfig.ToString(), "RemoteRequest", IniFilePath);
            if (string.IsNullOrWhiteSpace(remotePostUrl))
            {
                IniFile.IniWriteValue(IniSection.SysConfig.ToString(), "RemoteRequest", "http://10.62.201.200:5000/api/ModelMatching/UpdateIoMonitorDocument", IniFilePath);
            }

            string remoteurl = IniFile.IniReadValue(IniSection.SysConfig.ToString(), "RemoteUrl", IniFilePath);
            if (string.IsNullOrWhiteSpace(remoteurl))
            {
                remoteurl = "http://10.62.201.200:5000/api/ModelMatching/GetIoMonitorDocument";
            }
            textBox_RemoteUrl.Text = remoteurl;

            string snComparisonIP = IniFile.IniReadValue(IniSection.SnComparison.ToString(), "IP", IniFilePath);
            if (string.IsNullOrWhiteSpace(snComparisonIP))
            {
                snComparisonIP = "127.0.0.1";
            }
            txbSnIP.Text = snComparisonIP;

            string snComparisonPort = IniFile.IniReadValue(IniSection.SnComparison.ToString(), "Port", IniFilePath);
            if (string.IsNullOrWhiteSpace(snComparisonPort))
            {
                snComparisonPort = "5200";
            }
            txbSnPort.Text = snComparisonPort;

            string snComparisonEnable = IniFile.IniReadValue(IniSection.SnComparison.ToString(), "Enable", IniFilePath);
            if (!bool.TryParse(snComparisonEnable, out bool snComparison))
            {
                snComparison = false;
            }
            ckbSnEnable.Checked = snComparison;

            if (IsEnableRemoteDoc)
            {
                checkBox_RemoteDocument.Checked = true;
                checkBox_LocalDocument.Checked = false;
                groupBox_setModelSize.Visible = false;
                textBox_RemoteUrl.BackColor = Color.LimeGreen;
            }
            else
            {
                checkBox_RemoteDocument.Checked = false;
                checkBox_LocalDocument.Checked = true;
                groupBox_setModelSize.Visible = true;
            }

            string sc = IniFile.IniReadValue("Data", "SocketCount", IniFilePath);
            if (int.TryParse(sc, out ret))
            {
                SocketCount = ret;
            }
            string sf = IniFile.IniReadValue("Data", "SocketFail", IniFilePath);
            if (int.TryParse(sf, out ret))
            {
                SocketFail = ret;
            }
            if (IniFile.IniReadValue(IniSection.SysConfig.ToString(), "ColorTemplate", IniFilePath).Equals("true", StringComparison.OrdinalIgnoreCase))
            {
                checkBox1.Checked = true;
            }
            if (IniFile.IniReadValue(IniSection.SysConfig.ToString(), "SendMapInfo", IniFilePath).Equals("true", StringComparison.OrdinalIgnoreCase))
            {
                ckb_userinfoSend.Checked = true;
            }
        }


        /// <summary>
        /// 根據bool變量(字符串)變化UI
        /// </summary>
        /// <param name="boolparam"></param>
        /// <param name="checkbox"></param>
        /// <param name="textbox"></param>
        private void LoadBoolUIChange(string boolparam, CheckBox checkbox, TextBox textbox)
        {
            if (boolparam == "1")
            {
                checkbox.Checked = true;
                textbox.BackColor = Color.LimeGreen;
                textbox.ForeColor = Color.Black;
            }
            else
            {
                checkbox.Checked = false;
                textbox.BackColor = Color.Yellow;
                textbox.ForeColor = Color.White;
            }

        }

        /// <summary>
        /// 根據bool變量(字符串)變化UI
        /// </summary>
        /// <param name="boolparam"></param>
        /// <param name="checkbox"></param>
        /// <param name="textbox"></param>
        private void LoadBoolUIChange(string boolparam, CheckBox checkbox, ComboBox combox)
        {
            if (boolparam == "1")
            {
                checkbox.Checked = true;
                combox.BackColor = Color.LimeGreen;
                combox.ForeColor = Color.Black;
            }
            else
            {
                checkbox.Checked = false;
                combox.BackColor = Color.Yellow;
                combox.ForeColor = Color.White;
            }

        }


        #endregion

        #region auto save pram

        #region others
        private void chkUseWeb_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUseWeb.Checked)
                UseWebService = "1";
            else
                UseWebService = "0";
            IniFile.IniWriteValue(IniSection.WebSet.ToString(), "UseWebService", UseWebService, IniFilePath);
            LoadBoolUIChange(UseWebService, chkUseWeb, txtWebService);

        }
        private void txtWebService_TextChanged(object sender, EventArgs e)
        {
            WebService = txtWebService.Text.Trim();
            IniFile.IniWriteValue(IniSection.WebSet.ToString(), "WebService", WebService, IniFilePath);
        }
        private void txtPLCIP_TextChanged(object sender, EventArgs e)
        {
            PLCIP = txtPLCIP.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "PLCIP", PLCIP, IniFilePath);
        }
        private void txtInfoRobot_TextChanged(object sender, EventArgs e)
        {
            szInfoRobot = txtInfoRobot.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "szInfoRobot", szInfoRobot, IniFilePath);
        }
        private void txt1stPosition_TextChanged(object sender, EventArgs e)
        {
            sz1stPosition = txt1stPosition.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "sz1stPosition", sz1stPosition, IniFilePath);
        }
        private void txtUrRun_TextChanged(object sender, EventArgs e)
        {
            szUrRun = txtUrRun.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "szUrRun", szUrRun, IniFilePath);

        }
        private void txtDBIP_TextChanged(object sender, EventArgs e)
        {
            DBIP = txtDBIP.Text.Trim();
            IniFile.IniWriteValue(IniSection.DBSet.ToString(), "DBIP", DBIP, IniFilePath);
        }
        private void txtDBID_TextChanged(object sender, EventArgs e)
        {
            DBID = txtDBID.Text.Trim();
            IniFile.IniWriteValue(IniSection.DBSet.ToString(), "DBID", DBID, IniFilePath);
        }
        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            Password = txtPassword.Text.Trim();
            IniFile.IniWriteValue(IniSection.DBSet.ToString(), "Password", Password, IniFilePath);
        }
        private void txtDBName_TextChanged(object sender, EventArgs e)
        {
            DBName = txtDBName.Text.Trim();
            IniFile.IniWriteValue(IniSection.DBSet.ToString(), "DBName", DBName, IniFilePath);
        }
        private void txtBarLength_TextChanged(object sender, EventArgs e)
        {
            try
            {
                BarLength = Convert.ToInt16(txtBarLength.Text.Trim());
            }
            catch (Exception)
            {

                BarLength = 7;
                txtBarLength.Text = BarLength.ToString();
                txtBarLength.SelectAll();
            }
            IniFile.IniWriteValue(IniSection.ComSet.ToString(), "BarLength", BarLength.ToString(), IniFilePath);
        }
        private void checkBox_bystation_CheckedChanged(object sender, EventArgs e)
        {
            ByStation = Convert.ToInt32(checkBox_bystation.Checked).ToString();

            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "ByStation", ByStation, IniFilePath);
        }
        private void checkBox_dip_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBox_SocketSendIP.Checked && !checkBox_dip.Checked)
            {
                MessageBox.Show("必须启用一个分配模式,否则设备IP将无法进行分配!", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                checkBox_dip.Checked = true;
                return;
            }
            else if (!checkBox_dip.Checked)
            {
                DialogResult result = MessageBox.Show("停用 '分配IP到数据库' 需要确保所有待测电脑均已更新IP获取程式,否则将导致机台无法正常测试,是否确认停用?", "警告", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.No)
                {
                    checkBox_dip.Checked = true;
                    return;
                }
            }

            Diliverip = Convert.ToInt32(checkBox_dip.Checked).ToString();

            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Diliverip", Diliverip, IniFilePath);
        }
        private void chkUseBarcode_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUseBarcode.Checked)
                UseBarcode = "1";
            else
                UseBarcode = "0";
            IniFile.IniWriteValue(IniSection.ComSet.ToString(), "UseBarcode", UseBarcode, IniFilePath);
            LoadBoolUIChange(UseBarcode, chkUseBarcode, cbComport);
        }
        private void txtStatusAddress_TextChanged(object sender, EventArgs e)
        {
            StatusAddress = textBox_status.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "StatusAddress", StatusAddress, IniFilePath);
        }
        private void txtBarTimeOut_TextChanged(object sender, EventArgs e)
        {
            BarTimeout = Convert.ToInt16(txtBarTimeOut.Text.Trim());
            IniFile.IniWriteValue(IniSection.ComSet.ToString(), "BarTimeout", BarTimeout.ToString(), IniFilePath);
        }
        private void textBox_URchange_TextChanged(object sender, EventArgs e)
        {
            URchange = textBox_URchange.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "URchange", URchange, IniFilePath);
        }
        private void textBox_snCache_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(textBox_snCache.Text.Trim(), out int ret))
            {

                IniFile.IniWriteValue(IniSection.ComSet.ToString(), "SNMaxCached", ret.ToString(), IniFilePath);
                SNMaxCached = ret;
            }
            else
                MessageBox.Show("输入格式错误");
        }
        private void checkBox_sendStr_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_sendStr.Checked)
                SendString = "1";
            else
                SendString = "0";
            IniFile.IniWriteValue(IniSection.ComSet.ToString(), "SendString", SendString, IniFilePath);
        }
        private void checkBox_tcp_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_tcp.Checked)
                UseTcp = "1";
            else
                UseTcp = "0";
            IniFile.IniWriteValue(IniSection.ComSet.ToString(), "UseTcp", UseTcp, IniFilePath);
        }
        private void textBox_serverIP_TextChanged(object sender, EventArgs e)
        {
            ServerIp = textBox_serverIP.Text.Trim();
            IniFile.IniWriteValue(IniSection.ComSet.ToString(), "ServerIp", ServerIp, IniFilePath);
        }
        private void textBox_serverPort_TextChanged(object sender, EventArgs e)
        {
            ServerPort = textBox_serverPort.Text.Trim();
            IniFile.IniWriteValue(IniSection.ComSet.ToString(), "ServerPort", ServerPort, IniFilePath);
        }
        private void textBox_line_TextChanged(object sender, EventArgs e)
        {
            Line = textBox_line.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "Line", Line, IniFilePath);
        }
        private void cbComport_TextChanged(object sender, EventArgs e)
        {
            Comport = cbComport.Text.Trim();
            IniFile.IniWriteValue(IniSection.ComSet.ToString(), "Comport", Comport, IniFilePath);
        }
        #endregion

        #region 选择启用IO设备
        private void chkUse1Equ_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUse1Equ.Checked)
                Use1Equ = "1";
            else
                Use1Equ = "0";
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Use1Equ", Use1Equ, IniFilePath);
            LoadBoolUIChange(Use1Equ, chkUse1Equ, txt1stNetDisk);
            try
            {
                if (IOEuqiments.ElementAtOrDefault(0) != null)
                    IOEuqiments.ElementAtOrDefault(0).IsUse = ChangeString2Bool(Use1Equ);
            }
            catch (Exception)
            {

                //throw;
            }
        }
        private void chkUse2Equ_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUse2Equ.Checked)
                Use2Equ = "1";
            else
                Use2Equ = "0";
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Use2Equ", Use2Equ, IniFilePath);
            LoadBoolUIChange(Use2Equ, chkUse2Equ, txt2ndNetDisk);
            try
            {
                if (IOEuqiments.ElementAtOrDefault(1) != null)
                    IOEuqiments.ElementAtOrDefault(1).IsUse = ChangeString2Bool(Use2Equ);
            }
            catch (Exception)
            {
            }
        }
        private void chkUse3Equ_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUse3Equ.Checked)
                Use3Equ = "1";
            else
                Use3Equ = "0";
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Use3Equ", Use3Equ, IniFilePath);
            LoadBoolUIChange(Use3Equ, chkUse3Equ, txt3rdNetDisk);

            if (IOEuqiments.ElementAtOrDefault(2) != null)
                IOEuqiments.ElementAtOrDefault(2).IsUse = ChangeString2Bool(Use3Equ);
        }
        private void chkUse4Equ_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUse4Equ.Checked)
                Use4Equ = "1";
            else
                Use4Equ = "0";
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Use4Equ", Use4Equ, IniFilePath);
            LoadBoolUIChange(Use4Equ, chkUse4Equ, txt4thNetDisk);
            if (IOEuqiments.ElementAtOrDefault(3) != null)
                IOEuqiments.ElementAtOrDefault(3).IsUse = ChangeString2Bool(Use4Equ);
        }
        private void chkUse5Equ_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUse5Equ.Checked)
                Use5Equ = "1";
            else
                Use5Equ = "0";
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Use5Equ", Use5Equ, IniFilePath);
            LoadBoolUIChange(Use5Equ, chkUse5Equ, txt5stNetDisk);
            try
            {
                if (IOEuqiments.ElementAtOrDefault(4) != null)
                    IOEuqiments.ElementAtOrDefault(4).IsUse = ChangeString2Bool(Use5Equ);
            }
            catch (Exception)
            {

                //throw;
            }
        }
        private void chkUse6Equ_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUse6Equ.Checked)
                Use6Equ = "1";
            else
                Use6Equ = "0";
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Use6Equ", Use6Equ, IniFilePath);
            LoadBoolUIChange(Use6Equ, chkUse6Equ, txt6ndNetDisk);
            try
            {
                if (IOEuqiments.ElementAtOrDefault(5) != null)
                    IOEuqiments.ElementAtOrDefault(5).IsUse = ChangeString2Bool(Use6Equ);
            }
            catch (Exception)
            {
            }
        }
        private void chkUse7Equ_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUse7Equ.Checked)
                Use7Equ = "1";
            else
                Use7Equ = "0";
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Use7Equ", Use7Equ, IniFilePath);
            LoadBoolUIChange(Use7Equ, chkUse7Equ, txt7rdNetDisk);

            if (IOEuqiments.ElementAtOrDefault(6) != null)
                IOEuqiments.ElementAtOrDefault(6).IsUse = ChangeString2Bool(Use7Equ);
        }
        private void chkUse8Equ_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUse8Equ.Checked)
                Use8Equ = "1";
            else
                Use8Equ = "0";
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Use8Equ", Use8Equ, IniFilePath);
            LoadBoolUIChange(Use8Equ, chkUse8Equ, txt8thNetDisk);

            if (IOEuqiments.ElementAtOrDefault(7) != null)
                IOEuqiments.ElementAtOrDefault(7).IsUse = ChangeString2Bool(Use8Equ);
        }
        #endregion

        #region 设备盘符
        private void txt1stNetDisk_TextChanged(object sender, EventArgs e)
        {
            disk1Net = txt1stNetDisk.Text.Trim();
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "disk1Net", disk1Net, IniFilePath);
            if (IOEuqiments.Count > 0)
                IOEuqiments[0].NetDisk = disk1Net;
        }
        private void txt2ndNetDisk_TextChanged(object sender, EventArgs e)
        {
            disk2Net = txt2ndNetDisk.Text.Trim();
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "disk2Net", disk2Net, IniFilePath);

            if (IOEuqiments.Count > 0)
                IOEuqiments[1].NetDisk = disk2Net;

        }
        private void txt3rdNetDisk_TextChanged(object sender, EventArgs e)
        {
            disk3Net = txt3rdNetDisk.Text.Trim();
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "disk3Net", disk3Net, IniFilePath);
            if (IOEuqiments.Count > 0)
                IOEuqiments[2].NetDisk = disk3Net;


        }
        private void txt4rdNetDisk_TextChanged(object sender, EventArgs e)
        {
            disk4Net = txt4thNetDisk.Text.Trim();
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "disk4Net", disk4Net, IniFilePath);

            if (IOEuqiments.Count > 0)
                IOEuqiments[3].NetDisk = disk4Net;


        }
        private void txt5stNetDisk_TextChanged(object sender, EventArgs e)
        {
            disk5Net = txt5stNetDisk.Text.Trim();
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "disk5Net", disk5Net, IniFilePath);
            if (IOEuqiments.Count > 0)
                IOEuqiments[4].NetDisk = disk5Net;
        }
        private void txt6ndNetDisk_TextChanged(object sender, EventArgs e)
        {
            disk6Net = txt6ndNetDisk.Text.Trim();
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "disk6Net", disk6Net, IniFilePath);

            if (IOEuqiments.Count > 0)
                IOEuqiments[5].NetDisk = disk6Net;
        }
        private void txt7rdNetDisk_TextChanged(object sender, EventArgs e)
        {
            disk7Net = txt7rdNetDisk.Text.Trim();
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "disk7Net", disk7Net, IniFilePath);
            if (IOEuqiments.Count > 0)
                IOEuqiments[6].NetDisk = disk7Net;
        }
        private void txt8rdNetDisk_TextChanged(object sender, EventArgs e)
        {
            disk8Net = txt8thNetDisk.Text.Trim();
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "disk8Net", disk8Net, IniFilePath);

            if (IOEuqiments.Count > 0)
                IOEuqiments[7].NetDisk = disk8Net;


        }
        #endregion

        #region 设备IP
        private void txt1stIp_TextChanged(object sender, EventArgs e)
        {
            Equ1stIP = txt1stIp.Text.Trim();
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Equ1stIP", Equ1stIP, IniFilePath);
        }
        private void txt2ndIp_TextChanged(object sender, EventArgs e)
        {
            Equ2ndIP = txt2ndIp.Text.Trim();
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Equ2ndIP", Equ2ndIP, IniFilePath);
        }
        private void txt3rdIp_TextChanged(object sender, EventArgs e)
        {
            Equ3rdIP = txt3rdIp.Text.Trim();
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Equ3rdIP", Equ3rdIP, IniFilePath);
        }
        private void txt4thIp_TextChanged(object sender, EventArgs e)
        {
            Equ4thIP = txt4thIp.Text.Trim();
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Equ4thIP", Equ4thIP, IniFilePath);
        }
        private void txt5stIp_TextChanged(object sender, EventArgs e)
        {
            Equ5stIP = txt5stIp.Text.Trim();
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Equ5stIP", Equ5stIP, IniFilePath);
        }
        private void txt6ndIp_TextChanged(object sender, EventArgs e)
        {
            Equ6ndIP = txt6ndIp.Text.Trim();
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Equ6ndIP", Equ6ndIP, IniFilePath);
        }
        private void txt7rdIp_TextChanged(object sender, EventArgs e)
        {
            Equ7rdIP = txt7rdIp.Text.Trim();
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Equ7rdIP", Equ7rdIP, IniFilePath);
        }
        private void txt8thIp_TextChanged(object sender, EventArgs e)
        {
            Equ8thIP = txt8thIp.Text.Trim();
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Equ8thIP", Equ8thIP, IniFilePath);
        }
        #endregion

        #region 设备放料信号
        private void txt1stWantDut_TextChanged(object sender, EventArgs e)
        {
            sz1stWantDut = txt1stWantDut.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "sz1stWantDut", sz1stWantDut, IniFilePath);

        }
        private void txt2ndWantDut_TextChanged(object sender, EventArgs e)
        {
            sz2ndWantDut = txt2ndWantDut.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "sz2ndWantDut", sz2ndWantDut, IniFilePath);
        }
        private void txt3rdWantDut_TextChanged(object sender, EventArgs e)
        {
            sz3rdWantDut = txt3rdWantDut.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "sz3rdWantDut", sz3rdWantDut, IniFilePath);
        }
        private void txt4rdWantDut_TextChanged(object sender, EventArgs e)
        {
            sz4rdWantDut = txt4thWantDut.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "sz4rdWantDut", sz4rdWantDut, IniFilePath);
        }
        private void txt5stWantDut_TextChanged(object sender, EventArgs e)
        {
            sz5stWantDut = txt5stWantDut.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "sz5stWantDut", sz5stWantDut, IniFilePath);
        }
        private void txt6ndWantDut_TextChanged(object sender, EventArgs e)
        {
            sz6ndWantDut = txt6ndWantDut.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "sz6ndWantDut", sz6ndWantDut, IniFilePath);
        }
        private void txt7rdWantDut_TextChanged(object sender, EventArgs e)
        {
            sz7rdWantDut = txt7rdWantDut.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "sz7rdWantDut", sz7rdWantDut, IniFilePath);
        }
        private void txt8rdWantDut_TextChanged(object sender, EventArgs e)
        {
            sz8rdWantDut = txt8thWantDut.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "sz8rdWantDut", sz8rdWantDut, IniFilePath);
        }
        #endregion

        #region Ready/Alarm
        private void txtReady1_TextChanged(object sender, EventArgs e)
        {
            szReady1 = txtReady1.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "Ready1", szReady1, IniFilePath);
        }
        private void txtReady2_TextChanged(object sender, EventArgs e)
        {
            szReady2 = txtReady2.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "Ready2", szReady2, IniFilePath);
        }
        private void txtReady3_TextChanged(object sender, EventArgs e)
        {
            szReady3 = txtReady3.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "Ready3", szReady3, IniFilePath);
        }
        private void txtReady4_TextChanged(object sender, EventArgs e)
        {
            szReady4 = txtReady4.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "Ready4", szReady4, IniFilePath);
        }
        private void txtReady5_TextChanged(object sender, EventArgs e)
        {
            szReady5 = txtReady5.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "Ready5", szReady5, IniFilePath);
        }
        private void txtReady6_TextChanged(object sender, EventArgs e)
        {
            szReady6 = txtReady6.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "Ready6", szReady6, IniFilePath);
        }
        private void txtReady7_TextChanged(object sender, EventArgs e)
        {
            szReady7 = txtReady7.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "Ready7", szReady7, IniFilePath);
        }
        private void txtReady8_TextChanged(object sender, EventArgs e)
        {
            szReady8 = txtReady8.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "Ready8", szReady8, IniFilePath);
        }
        #endregion

        #region 测试OK
        private void txtTestOK1_TextChanged(object sender, EventArgs e)
        {
            szTestOK1 = txtTestOK1.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestOK1", szTestOK1, IniFilePath);
        }
        private void txtTestOK2_TextChanged(object sender, EventArgs e)
        {
            szTestOK2 = txtTestOK2.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestOK2", szTestOK2, IniFilePath);
        }
        private void txtTestOK3_TextChanged(object sender, EventArgs e)
        {
            szTestOK3 = txtTestOK3.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestOK3", szTestOK3, IniFilePath);
        }
        private void txtTestOK4_TextChanged(object sender, EventArgs e)
        {
            szTestOK4 = txtTestOK4.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestOK4", szTestOK4, IniFilePath);
        }
        private void txtTestOK5_TextChanged(object sender, EventArgs e)
        {
            szTestOK5 = txtTestOK5.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestOK5", szTestOK5, IniFilePath);
        }
        private void txtTestOK6_TextChanged(object sender, EventArgs e)
        {
            szTestOK6 = txtTestOK6.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestOK6", szTestOK6, IniFilePath);
        }
        private void txtTestOK7_TextChanged(object sender, EventArgs e)
        {
            szTestOK7 = txtTestOK7.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestOK7", szTestOK7, IniFilePath);
        }
        private void txtTestOK8_TextChanged(object sender, EventArgs e)
        {
            szTestOK8 = txtTestOK8.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestOK8", szTestOK8, IniFilePath);
        }
        #endregion

        #region 测试NG
        private void txtTestNG1_TextChanged(object sender, EventArgs e)
        {
            szTestNG1 = txtTestNG1.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestNG1", szTestNG1, IniFilePath);
        }
        private void txtTestNG2_TextChanged(object sender, EventArgs e)
        {
            szTestNG2 = txtTestNG2.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestNG2", szTestNG2, IniFilePath);
        }
        private void txtTestNG3_TextChanged(object sender, EventArgs e)
        {
            szTestNG3 = txtTestNG3.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestNG3", szTestNG3, IniFilePath);
        }
        private void txtTestNG4_TextChanged(object sender, EventArgs e)
        {
            szTestNG4 = txtTestNG4.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestNG4", szTestNG4, IniFilePath);
        }
        private void txtTestNG5_TextChanged(object sender, EventArgs e)
        {
            szTestNG5 = txtTestNG5.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestNG5", szTestNG5, IniFilePath);
        }
        private void txtTestNG6_TextChanged(object sender, EventArgs e)
        {
            szTestNG6 = txtTestNG6.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestNG6", szTestNG6, IniFilePath);
        }
        private void txtTestNG7_TextChanged(object sender, EventArgs e)
        {
            szTestNG7 = txtTestNG7.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestNG7", szTestNG7, IniFilePath);
        }
        private void txtTestNG8_TextChanged(object sender, EventArgs e)
        {
            szTestNG8 = txtTestNG8.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "TestNG8", szTestNG8, IniFilePath);
        }
        #endregion

        #region 出料到位
        private void txtOutOK1_TextChanged(object sender, EventArgs e)
        {
            szOutOK1 = txtOutOK1.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "OutOK1", szOutOK1, IniFilePath);
        }
        private void txtOutOK2_TextChanged(object sender, EventArgs e)
        {
            szOutOK2 = txtOutOK2.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "OutOK2", szOutOK2, IniFilePath);
        }
        private void txtOutOK3_TextChanged(object sender, EventArgs e)
        {
            szOutOK3 = txtOutOK3.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "OutOK3", szOutOK3, IniFilePath);
        }
        private void txtOutOK4_TextChanged(object sender, EventArgs e)
        {
            szOutOK4 = txtOutOK4.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "OutOK4", szOutOK4, IniFilePath);
        }
        private void txtOutOK5_TextChanged(object sender, EventArgs e)
        {
            szOutOK5 = txtOutOK5.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "OutOK5", szOutOK5, IniFilePath);
        }
        private void txtOutOK6_TextChanged(object sender, EventArgs e)
        {
            szOutOK6 = txtOutOK6.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "OutOK6", szOutOK6, IniFilePath);
        }
        private void txtOutOK7_TextChanged(object sender, EventArgs e)
        {
            szOutOK7 = txtOutOK7.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "OutOK7", szOutOK7, IniFilePath);
        }
        private void txtOutOK8_TextChanged(object sender, EventArgs e)
        {
            szOutOK8 = txtOutOK8.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "OutOK8", szOutOK8, IniFilePath);
        }
        #endregion

        #region 有料
        private void txtHaveDut1_TextChanged(object sender, EventArgs e)
        {
            szHaveDut1 = txtHaveDut1.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "HaveDut1", szHaveDut1, IniFilePath);
        }
        private void txtHaveDut2_TextChanged(object sender, EventArgs e)
        {
            szHaveDut2 = txtHaveDut2.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "HaveDut2", szHaveDut2, IniFilePath);
        }
        private void txtHaveDut3_TextChanged(object sender, EventArgs e)
        {
            szHaveDut3 = txtHaveDut3.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "HaveDut3", szHaveDut3, IniFilePath);
        }
        private void txtHaveDut4_TextChanged(object sender, EventArgs e)
        {
            szHaveDut4 = txtHaveDut4.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "HaveDut4", szHaveDut4, IniFilePath);
        }
        private void txtHaveDut5_TextChanged(object sender, EventArgs e)
        {
            szHaveDut5 = txtHaveDut5.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "HaveDut5", szHaveDut5, IniFilePath);
        }
        private void txtHaveDut6_TextChanged(object sender, EventArgs e)
        {
            szHaveDut6 = txtHaveDut6.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "HaveDut6", szHaveDut6, IniFilePath);
        }
        private void txtHaveDut7_TextChanged(object sender, EventArgs e)
        {
            szHaveDut7 = txtHaveDut7.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "HaveDut7", szHaveDut7, IniFilePath);
        }
        private void txtHaveDut8_TextChanged(object sender, EventArgs e)
        {
            szHaveDut8 = txtHaveDut8.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "HaveDut8", szHaveDut8, IniFilePath);
        }
        #endregion

        #region 通知测试
        private void txtInfoTest1_TextChanged(object sender, EventArgs e)
        {
            szInfoTest1 = txtInfoTest1.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "InfoTest1", szInfoTest1, IniFilePath);
        }
        private void txtInfoTest2_TextChanged(object sender, EventArgs e)
        {
            szInfoTest2 = txtInfoTest2.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "InfoTest2", szInfoTest2, IniFilePath);
        }
        private void txtInfoTest3_TextChanged(object sender, EventArgs e)
        {
            szInfoTest3 = txtInfoTest3.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "InfoTest3", szInfoTest3, IniFilePath);
        }
        private void txtInfoTest4_TextChanged(object sender, EventArgs e)
        {
            szInfoTest4 = txtInfoTest4.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "InfoTest4", szInfoTest4, IniFilePath);
        }
        private void txtInfoTest5_TextChanged(object sender, EventArgs e)
        {
            szInfoTest5 = txtInfoTest5.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "InfoTest5", szInfoTest5, IniFilePath);
        }
        private void txtInfoTest6_TextChanged(object sender, EventArgs e)
        {
            szInfoTest6 = txtInfoTest6.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "InfoTest6", szInfoTest6, IniFilePath);
        }
        private void txtInfoTest7_TextChanged(object sender, EventArgs e)
        {
            szInfoTest7 = txtInfoTest7.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "InfoTest7", szInfoTest7, IniFilePath);
        }
        private void txtInfoTest8_TextChanged(object sender, EventArgs e)
        {
            szInfoTest8 = txtInfoTest8.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "InfoTest8", szInfoTest8, IniFilePath);
        }
        #endregion

        #region 启停信号
        private void textBox_ss1_TextChanged(object sender, EventArgs e)
        {
            SS1 = textBox_ss1.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "SS1", SS1, IniFilePath);
        }
        private void textBox_ss2_TextChanged(object sender, EventArgs e)
        {
            SS2 = textBox_ss2.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "SS2", SS2, IniFilePath);
        }
        private void textBox_ss3_TextChanged(object sender, EventArgs e)
        {
            SS3 = textBox_ss3.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "SS3", SS3, IniFilePath);
        }
        private void textBox_ss4_TextChanged(object sender, EventArgs e)
        {
            SS4 = textBox_ss4.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "SS4", SS4, IniFilePath);
        }
        private void textBox_ss5_TextChanged(object sender, EventArgs e)
        {
            SS5 = textBox_ss5.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "SS5", SS5, IniFilePath);
        }
        private void textBox_ss6_TextChanged(object sender, EventArgs e)
        {
            SS6 = textBox_ss6.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "SS6", SS6, IniFilePath);
        }
        private void textBox_ss7_TextChanged(object sender, EventArgs e)
        {
            SS7 = textBox_ss7.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "SS7", SS7, IniFilePath);
        }
        private void textBox_ss8_TextChanged(object sender, EventArgs e)
        {
            SS8 = textBox_ss8.Text.Trim();
            IniFile.IniWriteValue(IniSection.PLCSet.ToString(), "SS8", SS8, IniFilePath);
        }
        #endregion

        #endregion

        #region sub


        /// <summary>
        /// 创建目录
        /// </summary>
        public static void CheckFolder()
        {
            if (!Directory.Exists(BasePath))
            {
                Directory.CreateDirectory(BasePath);
            }
            if (!Directory.Exists(AppLogFolder))
            {
                Directory.CreateDirectory(AppLogFolder);
            }
            if (!Directory.Exists(RunLogDir))
            {
                Directory.CreateDirectory(RunLogDir);
            }
            if (!Directory.Exists(AllLogDir))
            {
                Directory.CreateDirectory(AllLogDir);
            }
        }


        /// <summary>
        /// 更新logo的位置
        /// </summary>
        private void UpdateLogoNameLocation()
        {
            int parWidth = panelBanner.Width;
            int childLogWidth = picWistronLogo.Width;
            int childTitleWidth = lblAppName.Width;
            int logStartPo = (parWidth / 2) - ((childLogWidth + childTitleWidth) / 2);
            int titleStartPo = logStartPo + childLogWidth + 5;
            picWistronLogo.Location = new Point(logStartPo, picWistronLogo.Location.Y);
            lblAppName.Location = new Point(titleStartPo, lblAppName.Location.Y);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="status"></param>
        /// <param name="richmessage"></param>
        /// <param name="message"></param>
        private void ShowMessageInternal(MessageType status, RichTextBox richmessage, string message)
        {

            if (message == null)
                message = status.ToString();

            if (richmessage.InvokeRequired)
            {
                richmessage.BeginInvoke(new MethodInvoker(() =>
                {
                    ShowMessageInternal(status, richmessage, message);
                }));
                return;
            }
            switch (status)
            {
                case MessageType.Begin:
                    richmessage.SelectionColor = Color.FromArgb(1, 107, 146);
                    richmessage.AppendText(DateTime.Now.ToString("HH:mm:ss") + " " + message + "\n");
                    richmessage.Update();
                    break;
                case MessageType.Success:
                    richmessage.SelectionColor = Color.Green;
                    richmessage.AppendText(DateTime.Now.ToString("HH:mm:ss") + " " + message + "\n");
                    richmessage.Update();
                    break;
                case MessageType.Failure:
                    richmessage.SelectionColor = Color.Red;
                    richmessage.AppendText(DateTime.Now.ToString("HH:mm:ss") + " " + message + "\n");
                    richmessage.Update();
                    break;
                case MessageType.Warning:
                    richmessage.SelectionColor = Color.DarkRed;
                    richmessage.AppendText(DateTime.Now.ToString("HH:mm:ss") + " " + message + "\n");
                    richmessage.Update();
                    break;
                case MessageType.Error:
                    richmessage.SelectionColor = Color.Red;
                    richmessage.AppendText(DateTime.Now.ToString("HH:mm:ss") + " " + message + "\n");
                    richmessage.Update();
                    break;
                default:
                    break;
            }
            if (richmessage.TextLength > richmessage.MaxLength - 1000)
                richmessage.Clear();
            richmessage.SelectionStart = richmessage.TextLength;
            richmessage.ScrollToCaret();
            // 所有内容写入文件
            string info = $"{DateTime.Now:HH:mm:ss.fff}:  [{status}]  {message}\r\n";
            LogQueue.Add(info);
        }

        /// <summary>
        /// 初始化<see cref="ListView"/>控件
        /// </summary>
        /// <param name="listview"></param>
        public static void SetListView(ListView listview)
        {
            listview.Clear();
            listview.View = View.Details;
            listview.HeaderStyle = ColumnHeaderStyle.Clickable;
            listview.MultiSelect = false;
            listview.AutoArrange = true;
            listview.GridLines = true;
            listview.FullRowSelect = true;
            listview.Columns.Add("SN", 70, HorizontalAlignment.Center);
            listview.Columns.Add("MODEL", 70, HorizontalAlignment.Center);
            listview.Columns.Add("MODELFANILY", 100, HorizontalAlignment.Center);
            listview.Columns.Add("CPNCOLOR", 50, HorizontalAlignment.Center);
            listview.Columns.Add("STATION", 60, HorizontalAlignment.Center);
            listview.Columns.Add("DATETIME", 100, HorizontalAlignment.Center);
        }



        public static void AddSNList(string sn, ListBox list)
        {
            if (list.InvokeRequired)
            {
                list.BeginInvoke(new MethodInvoker(() => AddSNList(sn, list)));
                return;
            }
            Debug.WriteStep(110, "SN添加到UI List");

            string item = DateTime.Now.ToString("HHmmss") + ":" + sn;


            list.Items.Add(item);
            list.SelectedIndex = list.Items.Count - 1;

        }


        /// <summary>
        /// 更新机台信息到UI列表
        /// </summary>
        /// <param name="listview"></param>
        /// <param name="st"></param>
        private void UpdateSevTagInfo2Listview(ListView listview, ServiceTag st)
        {
            if (listview.InvokeRequired)
            {
                listview.BeginInvoke(new MethodInvoker(() => UpdateSevTagInfo2Listview(listview, st)));
                return;
            }
            Debug.WriteStep(109, "更新SN到UI List");
            listview.BeginUpdate();
            ListViewItem lt = new ListViewItem();
            lt = listview.Items.Add(st.USN);
            lt.SubItems.Add(st.MODEL);
            lt.SubItems.Add(st.MODELFAMILY);
            lt.SubItems.Add(st.CPNCOLOR);
            lt.SubItems.Add(st.STATION);
            lt.SubItems.Add(st.DATETIME);
            //结束数据处理，UI界面一次性绘制。
            listview.EndUpdate();
            if (listview.Items.Count <= 0 || listview.SelectedItems.Count <= 0)
                return;
            listview.Focus();
            listview.SelectedItems[listview.SelectedItems.Count - 1].Focused = true;
            listview.SelectedItems[listview.SelectedItems.Count - 1].EnsureVisible();

        }






        /// <summary>
        /// 
        /// </summary>
        /// <param name="listview"></param>
        /// <param name="st"></param>
        private void UpdateSevTagInfo2Listview(ListView listview, string usn, string station = "NA")
        {
            if (listview.InvokeRequired)
            {
                listview.BeginInvoke(new MethodInvoker(() => UpdateSevTagInfo2Listview(listview, usn, station)));
                return;
            }
            listview.BeginUpdate();
            for (int i = 0; i < listview.Items.Count; i++)
            {
                if (listview.Items[i].SubItems[0].Text == usn)
                    listview.Items[i].SubItems[4].Text = station;
            }

            listview.EndUpdate();//结束数据处理，UI界面一次性绘制。
        }



        /// <summary>
        /// 
        /// </summary>
        private void InitSensorStatus()
        {
            txtInfoRobotStatus.BackColor = Color.Yellow;
            txt1stPositionStatus.BackColor = Color.Yellow;
            txtUrRunStatus.BackColor = Color.Yellow;
            txtBarocdeStatus.BackColor = Color.Yellow;
            txt1stWantDutStatus.BackColor = Color.Yellow;
            txt2ndWantDutStatus.BackColor = Color.Yellow;
            txt3rdWantDutStatus.BackColor = Color.Yellow;
            txt4thWantDutStatus.BackColor = Color.Yellow;
            txt5stWantDutStatus.BackColor = Color.Yellow;
            txt6ndWantDutStatus.BackColor = Color.Yellow;
            txt7rdWantDutStatus.BackColor = Color.Yellow;
            txt8thWantDutStatus.BackColor = Color.Yellow;

            txtReady1Status.BackColor = Color.Yellow;
            txtTestOK1Status.BackColor = Color.Yellow;
            txtTestNG1Status.BackColor = Color.Yellow;
            txtOutOK1Status.BackColor = Color.Yellow;
            txtHaveDut1Status.BackColor = Color.Yellow;
            txtInfoTest1Status.BackColor = Color.Yellow;

            txtReady2Status.BackColor = Color.Yellow;
            txtTestOK2Status.BackColor = Color.Yellow;
            txtTestNG2Status.BackColor = Color.Yellow;
            txtOutOK2Status.BackColor = Color.Yellow;
            txtHaveDut2Status.BackColor = Color.Yellow;
            txtInfoTest2Status.BackColor = Color.Yellow;

            txtReady3Status.BackColor = Color.Yellow;
            txtTestOK3Status.BackColor = Color.Yellow;
            txtTestNG3Status.BackColor = Color.Yellow;
            txtOutOK3Status.BackColor = Color.Yellow;
            txtHaveDut3Status.BackColor = Color.Yellow;
            txtInfoTest3Status.BackColor = Color.Yellow;

            txtReady4Status.BackColor = Color.Yellow;
            txtTestOK4Status.BackColor = Color.Yellow;
            txtTestNG4Status.BackColor = Color.Yellow;
            txtOutOK4Status.BackColor = Color.Yellow;
            txtHaveDut4Status.BackColor = Color.Yellow;
            txtInfoTest4Status.BackColor = Color.Yellow;

            txtReady5Status.BackColor = Color.Yellow;
            txtTestOK5Status.BackColor = Color.Yellow;
            txtTestNG5Status.BackColor = Color.Yellow;
            txtOutOK5Status.BackColor = Color.Yellow;
            txtHaveDut5Status.BackColor = Color.Yellow;
            txtInfoTest5Status.BackColor = Color.Yellow;

            txtReady6Status.BackColor = Color.Yellow;
            txtTestOK6Status.BackColor = Color.Yellow;
            txtTestNG6Status.BackColor = Color.Yellow;
            txtOutOK6Status.BackColor = Color.Yellow;
            txtHaveDut6Status.BackColor = Color.Yellow;
            txtInfoTest6Status.BackColor = Color.Yellow;

            txtReady7Status.BackColor = Color.Yellow;
            txtTestOK7Status.BackColor = Color.Yellow;
            txtTestNG7Status.BackColor = Color.Yellow;
            txtOutOK7Status.BackColor = Color.Yellow;
            txtHaveDut7Status.BackColor = Color.Yellow;
            txtInfoTest7Status.BackColor = Color.Yellow;

            txtReady8Status.BackColor = Color.Yellow;
            txtTestOK8Status.BackColor = Color.Yellow;
            txtTestNG8Status.BackColor = Color.Yellow;
            txtOutOK8Status.BackColor = Color.Yellow;
            txtHaveDut8Status.BackColor = Color.Yellow;
            txtInfoTest8Status.BackColor = Color.Yellow;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="logtype"></param>
        /// <param name="logcontents"></param>
        public void SaveLog(LogType logtype, string logcontents)
        {
            string logfile = string.Empty;
            switch (logtype)
            {
                case LogType.SysLog:
                    logfile = AppLogFolder + @"\" + DateTime.Now.ToString("yyyyMMdd") + "_Sys.log";
                    break;
                case LogType.SNScanlog:
                    logfile = AppLogFolder + @"\" + DateTime.Now.ToString("yyyyMMdd") + "_SNScan.log";
                    break;
                case LogType.SNLog:
                    logfile = AppLogFolder + @"\" + DateTime.Now.ToString("yyyyMMdd") + "_SN.csv";
                    break;
                case LogType.I40Log:
                    logfile = AppLogFolder + @"\" + DateTime.Now.ToString("yyyyMMdd") + "_I40.csv";
                    break;
                default:
                    break;
            }
            try
            {
                //Delay(100);
                StreamWriter sw = new StreamWriter(logfile, true, Encoding.UTF8);
                if (logtype != LogType.SNLog)
                    sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "->" + logcontents);
                else
                    sw.WriteLine(logcontents);
                sw.Close();
            }
            catch (Exception e)
            {
                ShowMessageInternal(MessageType.Error, richMsg, e.Message);
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private bool CheckRunStatus()
        {
            if (string.IsNullOrEmpty(PLCIP))
            {
                ShowMessageInternal(MessageType.Error, richMsg, "PLCIP不能爲空,請重新輸入.");
                SaveLog(LogType.SysLog, "PLCIP不能爲空,請重新輸入.");
                tabMain.SelectedTab = tabSetting;
                txtPLCIP.Focus();
                return false;

            }

            if (string.IsNullOrEmpty(WebService))
            {
                ShowMessageInternal(MessageType.Error, richMsg, "WebService地址不能爲空,請重新輸入.");
                SaveLog(LogType.SysLog, "WebService地址不能爲空,請重新輸入.");
                tabMain.SelectedTab = tabSetting;
                txtWebService.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(szInfoRobot))
            {
                ShowMessageInternal(MessageType.Error, richMsg, "通知機械手臂信號地址不能爲空,請重新輸入.");
                SaveLog(LogType.SysLog, "通知機械手臂信號地址不能爲空,請重新輸入.");
                tabMain.SelectedTab = tabSetting;
                txtInfoRobot.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(sz1stPosition))
            {
                ShowMessageInternal(MessageType.Error, richMsg, "第一個抓取點地址不能爲空,請重新輸入.");
                SaveLog(LogType.SysLog, "第一個抓取點地址不能爲空,請重新輸入.");
                tabMain.SelectedTab = tabSetting;
                txt1stPosition.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(szUrRun))
            {
                ShowMessageInternal(MessageType.Error, richMsg, "UR手臂運行信號地址不能爲空,請重新輸入.");
                SaveLog(LogType.SysLog, "UR手臂運行信號地址不能爲空,請重新輸入.");
                tabMain.SelectedTab = tabSetting;
                txtUrRun.Focus();
                return false;
            }

            //设备信号判断新增chkUse1Equ.Checked,如有启用才进行判断
            if (string.IsNullOrEmpty(sz1stWantDut) && chkUse1Equ.Checked)
            {
                ShowMessageInternal(MessageType.Error, richMsg, "1號機器要料信號不能爲空,請重新輸入.");
                SaveLog(LogType.SysLog, "1號機器要料信號不能爲空,請重新輸入.");
                tabMain.SelectedTab = tabSetting;
                txt1stWantDut.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(sz2ndWantDut) && chkUse2Equ.Checked)
            {
                ShowMessageInternal(MessageType.Error, richMsg, "2號機器要料信號不能爲空,請重新輸入.");
                SaveLog(LogType.SysLog, "2號機器要料信號不能爲空,請重新輸入.");
                tabMain.SelectedTab = tabSetting;
                txt2ndWantDut.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(sz3rdWantDut) && chkUse3Equ.Checked)
            {
                ShowMessageInternal(MessageType.Error, richMsg, "3號機器要料信號不能爲空,請重新輸入.");
                SaveLog(LogType.SysLog, "3號機器要料信號不能爲空,請重新輸入.");
                tabMain.SelectedTab = tabSetting;
                txt3rdWantDut.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(sz4rdWantDut) && chkUse4Equ.Checked)
            {
                ShowMessageInternal(MessageType.Error, richMsg, "4號機器要料信號不能爲空,請重新輸入.");
                SaveLog(LogType.SysLog, "4號機器要料信號不能爲空,請重新輸入.");
                tabMain.SelectedTab = tabSetting;
                txt4thWantDut.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(sz5stWantDut) && chkUse5Equ.Checked)
            {
                ShowMessageInternal(MessageType.Error, richMsg, "5號機器要料信號不能爲空,請重新輸入.");
                SaveLog(LogType.SysLog, "5號機器要料信號不能爲空,請重新輸入.");
                tabMain.SelectedTab = tabSetting;
                txt5stWantDut.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(sz6ndWantDut) && chkUse6Equ.Checked)
            {
                ShowMessageInternal(MessageType.Error, richMsg, "6號機器要料信號不能爲空,請重新輸入.");
                SaveLog(LogType.SysLog, "6號機器要料信號不能爲空,請重新輸入.");
                tabMain.SelectedTab = tabSetting;
                txt6ndWantDut.Focus();
                return false;
            }


            if (string.IsNullOrEmpty(sz7rdWantDut) && chkUse7Equ.Checked)
            {
                ShowMessageInternal(MessageType.Error, richMsg, "7號機器要料信號不能爲空,請重新輸入.");
                SaveLog(LogType.SysLog, "7號機器要料信號不能爲空,請重新輸入.");
                tabMain.SelectedTab = tabSetting;
                txt7rdWantDut.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(sz8rdWantDut) && chkUse8Equ.Checked)
            {
                ShowMessageInternal(MessageType.Error, richMsg, "8號機器要料信號不能爲空,請重新輸入.");
                SaveLog(LogType.SysLog, "8號機器要料信號不能爲空,請重新輸入.");
                tabMain.SelectedTab = tabSetting;
                txt8thWantDut.Focus();
                return false;
            }

            if (ChangeString2Bool(UseBarcode))
            {
                if (string.IsNullOrEmpty(Comport))
                {
                    ShowMessageInternal(MessageType.Error, richMsg, "Barcode Comport不能爲空,請重新輸入.");
                    SaveLog(LogType.SysLog, "Barcode Comport不能爲空,請重新輸入.");
                    tabMain.SelectedTab = tabSetting;
                    cbComport.Focus();
                    return false;
                }
            }

            if (!CheckNetDisk())
                return false;

            if (!CheckNetDiskExists())
                return false;

            return true;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private bool CheckNetDisk()
        {
            foreach (var item in IOEuqiments)
            {
                if ((bool)item.IsUse)
                {
                    if (string.IsNullOrEmpty(item.NetDisk))
                    {
                        ShowMessageInternal(MessageType.Error, richMsg, item.StationNo.ToString() + "號機器的網槃地址不能爲空,請重新輸入.");
                        SaveLog(LogType.SysLog, item.StationNo.ToString() + "號機器的網槃地址不能爲空,請重新輸入.");
                        tabMain.SelectedTab = tabSetting;

                        switch (item.StationNo)
                        {
                            case 1:
                                txt1stNetDisk.Focus();
                                break;
                            case 2:
                                txt2ndNetDisk.Focus();
                                break;
                            case 3:
                                txt3rdNetDisk.Focus();
                                break;
                            case 4:
                                txt4thNetDisk.Focus();
                                break;
                            case 5:
                                txt5stNetDisk.Focus();
                                break;
                            case 6:
                                txt6ndNetDisk.Focus();
                                break;
                            case 7:
                                txt7rdNetDisk.Focus();
                                break;
                            case 8:
                                txt8thNetDisk.Focus();
                                break;
                            default:
                                break;
                        }

                        return false;
                    }
                }
            }
            return true;
        }



        /// <summary>
        /// 检查映射网盘是否存在
        /// </summary>
        /// <returns></returns>
        private bool CheckNetDiskExists()
        {
            foreach (var item in IOEuqiments)
            {
                if ((bool)item.IsUse)
                {
                    //尝试重新映射网盘
                    if (!Directory.Exists(item.NetDisk))
                    {
                        string driveLetter = item.NetDisk;
                        string ipAddress = item.IP;
                        string sharedFolder = "hcb\\Product";
                        string username = txb_io_user.Text;
                        string password = txb_io_password.Text;
                        MapNetworkDrive(driveLetter, ipAddress, sharedFolder, username, password);
                    }
                    if (!Directory.Exists(item.NetDisk))
                    {
                        ShowMessageInternal(MessageType.Error, richMsg, item.StationNo.ToString() + "號機器的網槃地址不存在,請重新輸入.");
                        SaveLog(LogType.SysLog, item.StationNo.ToString() + "號機器的網槃地址不存在,請重新輸入.");
                        tabMain.SelectedTab = tabSetting;
                        switch (item.StationNo)
                        {
                            case 1:
                                txt1stNetDisk.SelectAll();
                                txt1stNetDisk.Focus();
                                break;
                            case 2:
                                txt2ndNetDisk.SelectAll();
                                txt2ndNetDisk.Focus();
                                break;
                            case 3:
                                txt3rdNetDisk.SelectAll();
                                txt3rdNetDisk.Focus();
                                break;
                            case 4:
                                txt4thNetDisk.SelectAll();
                                txt4thNetDisk.Focus();
                                break;
                            case 5:
                                txt5stNetDisk.SelectAll();
                                txt5stNetDisk.Focus();
                                break;
                            case 6:
                                txt6ndNetDisk.SelectAll();
                                txt6ndNetDisk.Focus();
                                break;
                            case 7:
                                txt7rdNetDisk.SelectAll();
                                txt7rdNetDisk.Focus();
                                break;
                            case 8:
                                txt8thNetDisk.SelectAll();
                                txt8thNetDisk.Focus();
                                break;
                            default:
                                break;
                        }
                        return false;
                    }
                }
            }
            return true;
        }


        /// <summary>
        /// 
        /// </summary>
        private void InitIOEquimentsInfo()
        {

            for (int i = 1; i <= 8; i++)
            {
                IOEquipment io = new IOEquipment();
                io.IsWantDut = false;
                io.StationNo = i;
                IOEuqiments.Add(io);
            }
            IOEuqiments[0].IsUse = ChangeString2Bool(Use1Equ);
            IOEuqiments[0].NetDisk = disk1Net;
            IOEuqiments[0].IP = Equ1stIP;

            IOEuqiments[1].IsUse = ChangeString2Bool(Use2Equ);
            IOEuqiments[1].NetDisk = disk2Net;
            IOEuqiments[1].IP = Equ2ndIP;
            IOEuqiments[2].IsUse = ChangeString2Bool(Use3Equ);
            IOEuqiments[2].NetDisk = disk3Net;
            IOEuqiments[2].IP = Equ3rdIP;

            IOEuqiments[3].IsUse = ChangeString2Bool(Use4Equ);
            IOEuqiments[3].NetDisk = disk4Net;
            IOEuqiments[3].IP = Equ4thIP;
            //new
            IOEuqiments[4].IsUse = ChangeString2Bool(Use5Equ);
            IOEuqiments[4].NetDisk = disk5Net;
            IOEuqiments[4].IP = Equ5stIP;
            IOEuqiments[5].IsUse = ChangeString2Bool(Use6Equ);
            IOEuqiments[5].NetDisk = disk6Net;
            IOEuqiments[5].IP = Equ6ndIP;
            IOEuqiments[6].IsUse = ChangeString2Bool(Use7Equ);
            IOEuqiments[6].NetDisk = disk7Net;
            IOEuqiments[6].IP = Equ7rdIP;
            IOEuqiments[7].IsUse = ChangeString2Bool(Use8Equ);
            IOEuqiments[7].NetDisk = disk8Net;
            IOEuqiments[7].IP = Equ8thIP;
            foreach (var item in IOEuqiments)
            {
                item.IsHaveDut = false;
                item.IsTestComplete = false;
                item.RunTime = 0;
                item.CT = 0;
                item.status = "0";
                item.WaitTime = 0;

            }


        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        private bool ChangeString2Bool(string str)
        {
            if (str == "1")
                return true;

            return false;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        private bool ChangeString2Bool(int str)
        {
            if (str == 1)
                return true;

            return false;

        }

        /// <summary>
        /// 
        /// </summary>
        private void apPStartRun()
        {
            Stopwatch sw = new Stopwatch();
            TimeSpan ts = new TimeSpan();
            sw.Start();

            if (UseWebService == "1")
            {
                ShowMessageInternal(MessageType.Begin, richMsg, "Initializing WebService...");
                SaveLog(LogType.SysLog, "Initializing...");
                ws.Url = WebService;
                ShowMessageInternal(MessageType.Begin, richMsg, "Loading WebService Assembly...");
                SaveLog(LogType.SysLog, "Loading Assembly...");
                //try
                //{
                //    //ws.Discover();
                //    sw.Stop();
                //    ts = sw.Elapsed;
                //    ShowMessageInternal(MessageType.Success, richMsg, "Load assembly sucessful,Used time(ms):" + ts.Milliseconds);
                //    SaveLog(LogType.SysLog, "Load assembly sucessful,Used time(ms):" + ts.Milliseconds);
                //    b_connectWebService = true;
                //}
                //catch (Exception e)
                //{
                //    sw.Stop();
                //    ts = sw.Elapsed;
                //    ShowMessageInternal(MessageType.Failure, richMsg, "Fail to load assembly,Used time(ms):" + ts.Milliseconds);
                //    SaveLog(LogType.SysLog, "Fail to load assembly,Used time(ms):" + ts.Milliseconds);
                //    ShowMessageInternal(MessageType.Error, richMsg, e.Message);
                //    SaveLog(LogType.SysLog, e.Message);
                //    b_connectWebService = false;
                //    return;
                //}
                try
                {
                    HttpWebRequest request =
                        (HttpWebRequest)WebRequest.Create(
                            ws.Url.TrimEnd('?') + "?wsdl"
                        );

                    request.Method = "GET";
                    request.Timeout = 5000; // 5 giây

                    using (HttpWebResponse response =
                        (HttpWebResponse)request.GetResponse())
                    {
                        if (response.StatusCode != HttpStatusCode.OK)
                        {
                            throw new Exception("Cannot connect to SOAP Web Service.");
                        }
                    }

                    sw.Stop();
                    ts = sw.Elapsed;

                    ShowMessageInternal(MessageType.Success, richMsg,
                        "Connect WebService successful, Used time(ms):" + ts.TotalMilliseconds);

                    SaveLog(LogType.SysLog,
                        "Connect WebService successful, Used time(ms):" + ts.TotalMilliseconds);

                    b_connectWebService = true;
                }
                catch (Exception e)
                {
                    sw.Stop();
                    ts = sw.Elapsed;

                    ShowMessageInternal(MessageType.Failure, richMsg,
                        "Fail to connect WebService, Used time(ms):" + ts.TotalMilliseconds);

                    SaveLog(LogType.SysLog,
                        "Fail to connect WebService, Used time(ms):" + ts.TotalMilliseconds);

                    ShowMessageInternal(MessageType.Error, richMsg, e.Message);
                    SaveLog(LogType.SysLog, e.Message);

                    b_connectWebService = false;
                    return;
                }
            }

            ///////////////////////////////
            if (ChangeString2Bool(UseBarcode))
            {
                if (!OpenSerialPort(spBarcode, Comport))
                    return;
            }

            if (ChangeString2Bool(UseTcp))
            {
                if (OpenScanner())
                    b_openTcp = true;
                else
                    return;
            }


            ////////////////////////////////
            Invoke((EventHandler)(delegate
            {
                PLCIP = txtPLCIP.Text.Trim();
            }));

            if (string.IsNullOrEmpty(PLCIP))
            {
                ShowMessageInternal(MessageType.Error, richMsg, Properties.Resources.Error_PLCIP_Empty);
                SaveLog(LogType.SysLog, "PLC 的 IP 爲空,請重新選擇后再試.");
                b_connectPLC = false;
                return;
            }


            int iReturnCode = -1;//定義返回值
            int iMaxRetry = 3;
            //设置PLC属性            
            axActPlc.ActHostAddress = PLCIP;
            //FX3U
            axActPlc.ActProtocolType = 0x005;
            axActPlc.ActUnitType = 0x004A;
            axActPlc.ActIONumber = 0x03FF;
            axActPlc.ActCpuType = 0x0208;
            //axActPLC.ActCpuType = 0x0000;

            //Stopwatch sw = new Stopwatch();
            //TimeSpan ts = new TimeSpan();

            sw = new Stopwatch();
            ts = new TimeSpan();

            for (int i = 1; i <= iMaxRetry; i++)
            {
                sw.Start();
                ShowMessageInternal(MessageType.Begin, richMsg, Properties.Resources.Wait + i + Properties.Resources.Connecting_PLC);
                SaveLog(LogType.SysLog, "第" + i + "次连接PLC-FX3U");
                Application.DoEvents();
                try
                {
                    iReturnCode = axActPlc.Open();
                }
                catch (Exception ex)
                {
                    ShowMessageInternal(MessageType.Warning, richMsg, Properties.Resources.Wait + i + Properties.Resources.Connecting_PLC + " NG,Message:" + ex.Message);
                    SaveLog(LogType.SysLog, "第" + i + "次连接PLC NG-FX3U,Message:" + ex.Message);
                }
                sw.Stop();
                ts = sw.Elapsed;
                if (iReturnCode == 0)
                {
                    ShowMessageInternal(MessageType.Success, richMsg, Properties.Resources.Wait + i + Properties.Resources.Connecting_Robot_PLC + " ,Used time(s):" + ts.Seconds);
                    SaveLog(LogType.SysLog, "第" + i + "次连接Robot PLC-FX3U,Used time(s):" + ts.Seconds);
                    b_connectPLC = true;

                    if (!ChangeString2Bool(UseWebService))
                        b_connectWebService = true;
                    if (!ChangeString2Bool(UseBarcode))
                        b_openComport = true;
                    if (!ChangeString2Bool(UseTcp))
                        b_openTcp = true;

                    if (b_connectPLC && b_connectWebService && b_openComport && b_openTcp)
                    {
                        CtrlStart();
                        if (!b_IschkPLCStatusRun)
                        {
                            //启动PLC线程
                            StartChkPLCStatusThread();
                        }
                    }
                    return;
                }


            }
            string sErrCode = string.Format("0x{0:x8}", iReturnCode);
            ShowMessageInternal(MessageType.Failure, richMsg, Properties.Resources.Wait + iMaxRetry + Properties.Resources.Connecting_PLC + " NG," + Properties.Resources.Reach_max_attps + "Errorcode=" + sErrCode + ",Used time(ms):" + ts.Milliseconds);
            SaveLog(LogType.SysLog, "第" + iMaxRetry + "次连接PLC NG-FX3U,已达到最大retry数，Errorcode=" + sErrCode + ",Used time(ms):" + ts.Milliseconds);
            string result = "";
            axActSupportMsg1.GetErrorMessage(iReturnCode, out result);
            ShowMessageInternal(MessageType.Failure, richMsg, result);
            SaveLog(LogType.SysLog, result);
            b_connectPLC = false; ;
            if (ChangeString2Bool(UseBarcode) && b_openComport)
                CloseSerialPort(spBarcode);
            if (ChangeString2Bool(UseTcp) && b_openTcp)
                CloseScanner();
        }


        /// <summary>
        /// 
        /// </summary>
        private void CtrlStart()
        {
            Invoke((EventHandler)(delegate
            {

                btnStart.Enabled = false;
                btnStop.Enabled = true;
                //btnClear.Enabled = false;
                btnOpenBarcode.Enabled = false;
                btnCloseBarcode.Enabled = false;
            }));

        }

        private void CtrlStop()
        {
            Invoke((EventHandler)(delegate
            {
                btnStart.Enabled = true;
                btnStop.Enabled = false;
                btnClear.Enabled = true;
                btnOpenBarcode.Enabled = true;
                btnCloseBarcode.Enabled = false;
                btn1Equ.BackColor = Color.LightGray;
                btn2Equ.BackColor = Color.LightGray;
                btn3Equ.BackColor = Color.LightGray;
                btn4Equ.BackColor = Color.LightGray;
                btn5Equ.BackColor = Color.LightGray;
                btn6Equ.BackColor = Color.LightGray;
                btn7Equ.BackColor = Color.LightGray;
                btn8Equ.BackColor = Color.LightGray;
            }));

        }


        /// <summary>
        /// 
        /// </summary>
        private void StartChkPLCStatusThread()
        {
            try
            {
                b_IschkPLCStatusRun = true;
                chkPLCStatus = new Thread(new ThreadStart(chkPLCStatusThread));
                chkPLCStatus.Start();
            }
            catch (Exception)
            {
            }

        }


        /// <summary>
        /// 
        /// </summary>
        private bool _1stWantS = false;
        private bool _2stWantS = false;
        private bool _3stWantS = false;
        private bool _4stWantS = false;
        private bool _5stWantS = false;
        private bool _6stWantS = false;
        private bool _7stWantS = false;
        private bool _8stWantS = false;
        private bool _ss1bool = false, _ss2bool = false, _ss3bool = false, _ss4bool = false, _ss5bool = false, _ss6bool = false, _ss7bool = false, _ss8bool = false;


        /// <summary>
        /// PLC线程
        /// </summary>
        private void chkPLCStatusThread()
        {
            while (b_IschkPLCStatusRun)
            {
                try
                {
                    #region 初始变量
                    //new
                    bool _1EquipmentUse = (bool)IOEuqiments[0].IsUse;
                    bool _2EquipmentUse = (bool)IOEuqiments[1].IsUse;
                    bool _3EquipmentUse = (bool)IOEuqiments[2].IsUse;
                    bool _4EquipmentUse = (bool)IOEuqiments[3].IsUse;
                    bool _5EquipmentUse = (bool)IOEuqiments[4].IsUse;
                    bool _6EquipmentUse = (bool)IOEuqiments[5].IsUse;
                    bool _7EquipmentUse = (bool)IOEuqiments[6].IsUse;
                    bool _8EquipmentUse = (bool)IOEuqiments[7].IsUse;

                    int _InfoRobot = -1;
                    int _1stPosition = -1;
                    int _1stWantDut = -1;
                    int _2ndWantDut = -1;
                    int _3rdWantDut = -1;
                    int _4rdWantDut = -1;
                    int _5stWantDut = -1;
                    int _6ndWantDut = -1;
                    int _7rdWantDut = -1;
                    int _8rdWantDut = -1;

                    int _ss1 = -1;
                    int _ss2 = -1;
                    int _ss3 = -1;
                    int _ss4 = -1;
                    int _ss5 = -1;
                    int _ss6 = -1;
                    int _ss7 = -1;
                    int _ss8 = -1;

                    int _Ready1 = -1;
                    int _TestOK1 = -1;
                    int _TestNG1 = -1;
                    int _OutOK1 = -1;
                    int _HaveDut1 = -1;
                    int _InfoTest1 = -1;

                    int _Ready2 = -1;
                    int _TestOK2 = -1;
                    int _TestNG2 = -1;
                    int _OutOK2 = -1;
                    int _HaveDut2 = -1;
                    int _InfoTest2 = -1;

                    int _Ready3 = -1;
                    int _TestOK3 = -1;
                    int _TestNG3 = -1;
                    int _OutOK3 = -1;
                    int _HaveDut3 = -1;
                    int _InfoTest3 = -1;

                    int _Ready4 = -1;
                    int _TestOK4 = -1;
                    int _TestNG4 = -1;
                    int _OutOK4 = -1;
                    int _HaveDut4 = -1;
                    int _InfoTest4 = -1;

                    int _Ready5 = -1;
                    int _TestOK5 = -1;
                    int _TestNG5 = -1;
                    int _OutOK5 = -1;
                    int _HaveDut5 = -1;
                    int _InfoTest5 = -1;

                    int _Ready6 = -1;
                    int _TestOK6 = -1;
                    int _TestNG6 = -1;
                    int _OutOK6 = -1;
                    int _HaveDut6 = -1;
                    int _InfoTest6 = -1;

                    int _Ready7 = -1;
                    int _TestOK7 = -1;
                    int _TestNG7 = -1;
                    int _OutOK7 = -1;
                    int _HaveDut7 = -1;
                    int _InfoTest7 = -1;

                    int _Ready8 = -1;
                    int _TestOK8 = -1;
                    int _TestNG8 = -1;
                    int _OutOK8 = -1;
                    int _HaveDut8 = -1;
                    int _InfoTest8 = -1;

                    #endregion

                    Thread.Sleep(100);

                    #region 到位扫码
                    //机台到位扫码
                    if (ReadPLC(szInfoRobot, ref _InfoRobot))
                    {
                        if (LastInfoRobot != _InfoRobot)
                        {
                            //通知手臂時開始抓取設備,掃碼分配條碼
                            ChangeColorByValue(_InfoRobot, txtInfoRobotStatus);
                            ShowMessageByValue(_InfoRobot, "通知Robot信號被觸發.", "通知Robot信號未被觸發.");
                            if (ChangeString2Bool(_InfoRobot))
                            {
                                Debug.WriteStep(100, "机台到位");
                                if ((ChangeString2Bool(UseBarcode) && spBarcode.IsOpen) || ChangeString2Bool(UseTcp))
                                {
                                    b_IsGetBarcode = false;
                                    noScanCount = 1;
                                    if (checkBox_tcp.Checked)
                                    {
                                        StartScan();
                                    }
                                    else if (checkBox_sendStr.Checked)
                                        OpenBarcode(spBarcode);
                                    else
                                        OpenBarcodeByDec(spBarcode);
                                    iScanTotal++;
                                    waitStart.Reset();
                                    Stopwatch stopwatch = new Stopwatch();
                                    stopwatch.Start();
                                    Debug.WriteStep(102, $"等待扫码执行 {BarTimeout + 2}s.");
                                    waitStart.WaitOne((BarTimeout + 2) * 1000, false);
                                    stopwatch.Stop();
                                    Debug.WriteStep(102, $"等待扫码结束 {stopwatch.ElapsedMilliseconds}ms.");
                                    if (!b_IsGetBarcode)
                                    {
                                        if (sn.ToLower() == "noread")
                                        {
                                            ShowMessageInternal(MessageType.Failure, richMsg, "掃碼不成功.");
                                            SaveLog(LogType.SysLog, "掃碼不成功");
                                        }
                                        if (checkBox_tcp.Checked)
                                        {
                                            //StopScan();
                                        }
                                        else if (checkBox_sendStr.Checked)
                                        {
                                            CloseBarcode(spBarcode);
                                        }
                                        else
                                        {
                                            CloseBarcodeByDec(spBarcode);
                                        }
                                        string st = "NA" + iScanTotal;
                                        AddSNList(st, lstTempSN);
                                        ShowMessageInternal(MessageType.Warning, richMsg, "SN:" + st);
                                        ServiceTag stag = new ServiceTag();
                                        stag.USN = st;
                                        stag.STATION = "NA";
                                        stag.MODEL = "NA";
                                        stag.MODELFAMILY = "NA";
                                        stag.CPNCOLOR = "NA";
                                        stag.DATETIME = DateTime.Now.ToString("yyyyMMddHHmmss");
                                        ServiceTags.Add(stag);
                                        UpdateSevTagInfo2Listview(listSN, stag);
                                        RefreshWaitUse(ServiceTags, lstWaitUseSN);
                                    }
                                    GetCurrentUSNInfo();

                                    //如果启用则获取远程文档
                                    bool isRemoteDoc = IsEnableRemoteDoc;
                                    string getContent = string.Empty;
                                    if (isRemoteDoc && GetRemoteDoc(textBox_RemoteUrl.Text, out getContent))
                                    {
                                        remoteModelData = JsonConvert.DeserializeObject<DataModel>(getContent);
                                        if (!string.IsNullOrEmpty(remoteModelData.ModelSize))
                                        {
                                            sizeDic.Clear();
                                            foreach (var item in remoteModelData.ModelSize.Replace("\r\n", "@").Replace("\n", "@").Split('@'))
                                            {
                                                if (!string.IsNullOrWhiteSpace(item))
                                                {
                                                    string[] separator = new string[] { "=" };
                                                    string[] strArray2 = item.Split(separator, StringSplitOptions.RemoveEmptyEntries);
                                                    if ((strArray2.Length == 2) && !sizeDic.Keys.Contains(strArray2[0]) && int.TryParse(strArray2[1], out int num))
                                                    {
                                                        sizeDic.Add(strArray2[0], num);
                                                    }
                                                }
                                            }
                                            ShowMessageInternal(MessageType.Begin, richMsg, $"机种尺寸匹配模式[远程文档] -> '{sizeDic.Count}'");
                                        }
                                    }
                                    else
                                    {
                                        remoteModelData = new DataModel()
                                        {
                                            ModelName = File.ReadAllText(modelNamePath, Encoding.UTF8),
                                            ModelSize = File.ReadAllText(modelSizePath, Encoding.UTF8)
                                        };
                                        if (isRemoteDoc)
                                        {
                                            ShowMessageInternal(MessageType.Warning, richMsg, getContent);
                                            Debug.WriteStep(177, "获取远程文档失败:" + getContent);
                                        }
                                        ShowMessageInternal(MessageType.Begin, richMsg, $"机种尺寸匹配模式[本地文档] -> '{sizeDic.Count}'");
                                    }

                                    if (ServiceTags.Count > 0)
                                    {
                                        if (ServiceTags.Last().MODEL == "NA")
                                        {
                                            Write20();
                                        }
                                        else
                                        {
                                            WriteModelSize();
                                        }
                                    }
                                    else
                                    {
                                        Debug.WriteStep(144, "跳过通知手臂,数据为空");
                                    }
                                    //是否按站分配,如果不是则写入机种名称到所有设备
                                    if (!checkBox_bystation.Checked)
                                    {
                                        WriteModelAll();
                                    }
                                }
                            }
                            else if (isScanerRead)
                            {
                                if (checkBox_tcp.Checked)
                                {
                                    StopScan();
                                }
                                else if (checkBox_sendStr.Checked)
                                {
                                    CloseBarcode(spBarcode);
                                }
                                else
                                {
                                    CloseBarcodeByDec(spBarcode);
                                }
                            }
                        }
                        LastInfoRobot = _InfoRobot;
                    }
                    //抓取点
                    if (ReadPLC(sz1stPosition, ref _1stPosition))
                    {
                        if (Last1stPosition != _1stPosition)
                        {
                            if (_1stPosition == 1)
                            {
                                Debug.WriteStep(144, "机台抓取点");
                            }
                        }
                        Last1stPosition = _1stPosition;
                    }

                    #endregion

                    #region 读取设备启停信号
                    if (_1EquipmentUse && ReadPLC(SS1, ref _ss1))
                    {
                        if (_ss1 == 1)
                        {
                            _ss1bool = true;

                        }
                        else
                        {
                            _ss1bool = false;
                        }
                    }
                    if (_2EquipmentUse && ReadPLC(SS2, ref _ss2))
                    {
                        if (_ss2 == 1)
                        {
                            _ss2bool = true;

                        }
                        else
                        {
                            _ss2bool = false;
                        }
                    }
                    if (_3EquipmentUse && ReadPLC(SS3, ref _ss3))
                    {
                        if (_ss3 == 1)
                        {
                            _ss3bool = true;

                        }
                        else
                        {
                            _ss3bool = false;
                        }
                    }
                    if (_4EquipmentUse && ReadPLC(SS4, ref _ss4))
                    {
                        if (_ss4 == 1)
                        {
                            _ss4bool = true;

                        }
                        else
                        {
                            _ss4bool = false;
                        }
                    }
                    if (_5EquipmentUse && ReadPLC(SS5, ref _ss5))
                    {
                        if (_ss5 == 1)
                        {
                            _ss5bool = true;

                        }
                        else
                        {
                            _ss5bool = false;
                        }
                    }
                    if (_6EquipmentUse && ReadPLC(SS6, ref _ss6))
                    {
                        if (_ss6 == 1)
                        {
                            _ss6bool = true;

                        }
                        else
                        {
                            _ss6bool = false;
                        }
                    }
                    if (_7EquipmentUse && ReadPLC(SS7, ref _ss7))
                    {
                        if (_ss7 == 1)
                        {
                            _ss7bool = true;

                        }
                        else
                        {
                            _ss7bool = false;
                        }
                    }
                    if (_8EquipmentUse && ReadPLC(SS8, ref _ss8))
                    {
                        if (_ss8 == 1)
                        {
                            _ss8bool = true;

                        }
                        else
                        {
                            _ss8bool = false;
                        }
                    }
                    #endregion

                    #region 读取设备要料信号
                    if (_1EquipmentUse && ReadPLC(sz1stWantDut, ref _1stWantDut))
                    {
                        if (Last1stWantDut != _1stWantDut)
                        {
                            ChangeColorByValue(_1stWantDut, txt1stWantDutStatus);
                            ShowMessageByValue(_1stWantDut, "1號機器要料信號被觸發,[開始分配條碼].", "1號機器要料信號未被觸發.");
                            if (_1stWantDut == 1)
                            {
                                Debug.WriteStep(136, "1号设备要料");
                                _1stWantS = true;
                                IOEuqiments[0].IsWantDut = true;
                                DeliveryBarcode();
                                //手臂抓料后ATS切换程序
                                if (checkBox_bystation.Checked)
                                    WriteModel();
                                if (ServiceTags.Count > 0)
                                    WriteModelAndSN(ServiceTags[0]);
                                AllocationIP();
                                ++iTestTotal1;
                            }
                            else
                            {
                                _1stWantS = false;
                                IOEuqiments[0].IsWantDut = false;
                            }
                        }
                        Last1stWantDut = _1stWantDut;
                    }
                    if (_2EquipmentUse && ReadPLC(sz2ndWantDut, ref _2ndWantDut))
                    {
                        if (Last2ndWantDut != _2ndWantDut)
                        {
                            ChangeColorByValue(_2ndWantDut, txt2ndWantDutStatus);
                            ShowMessageByValue(_1stWantDut, "2號機器要料信號被觸發,[開始分配條碼].", "2號機器要料信號未被觸發.");
                            if (_2ndWantDut == 1)
                            {
                                Debug.WriteStep(137, "2号设备要料");
                                _2stWantS = true;
                                IOEuqiments[1].IsWantDut = true;
                                DeliveryBarcode();
                                //手臂抓料后ATS切换程序
                                if (checkBox_bystation.Checked)
                                    WriteModel();
                                if (ServiceTags.Count > 0)
                                    WriteModelAndSN(ServiceTags[0]);
                                AllocationIP();
                                ++iTestTotal2;
                            }
                            else
                            {
                                _2stWantS = false;
                                IOEuqiments[1].IsWantDut = false;
                            }
                        }
                        Last2ndWantDut = _2ndWantDut;
                    }
                    if (_3EquipmentUse && ReadPLC(sz3rdWantDut, ref _3rdWantDut))
                    {
                        if (Last3rdWantDut != _3rdWantDut)
                        {
                            ChangeColorByValue(_3rdWantDut, txt3rdWantDutStatus);
                            ShowMessageByValue(_1stWantDut, "3號機器要料信號被觸發,[開始分配條碼].", "3號機器要料信號未被觸發.");
                            if (_3rdWantDut == 1)
                            {
                                Debug.WriteStep(138, "3号设备要料");
                                _3stWantS = true;
                                IOEuqiments[2].IsWantDut = true;
                                DeliveryBarcode();
                                //手臂抓料后ATS切换程序
                                if (checkBox_bystation.Checked)
                                    WriteModel();
                                if (ServiceTags.Count > 0)
                                    WriteModelAndSN(ServiceTags[0]);
                                AllocationIP();
                                ++iTestTotal3;
                            }
                            else
                            {
                                _3stWantS = false;
                                IOEuqiments[2].IsWantDut = false;
                            }
                        }
                        Last3rdWantDut = _3rdWantDut;
                    }
                    if (_4EquipmentUse && ReadPLC(sz4rdWantDut, ref _4rdWantDut))
                    {
                        if (Last4rdWantDut != _4rdWantDut)
                        {
                            ChangeColorByValue(_4rdWantDut, txt4thWantDutStatus);
                            ShowMessageByValue(_1stWantDut, "4號機器要料信號被觸發,[開始分配條碼].", "4號機器要料信號未被觸發.");
                            if (_4rdWantDut == 1)
                            {
                                Debug.WriteStep(139, "4号设备要料");
                                _4stWantS = true;
                                IOEuqiments[3].IsWantDut = true;
                                DeliveryBarcode();
                                //手臂抓料后ATS切换程序
                                if (checkBox_bystation.Checked)
                                    WriteModel();
                                if (ServiceTags.Count > 0)
                                    WriteModelAndSN(ServiceTags[0]);
                                AllocationIP();
                                ++iTestTotal4;
                            }
                            else
                            {
                                _4stWantS = false;
                                IOEuqiments[3].IsWantDut = false;
                            }
                        }
                        Last4rdWantDut = _4rdWantDut;
                    }
                    if (_5EquipmentUse && ReadPLC(sz5stWantDut, ref _5stWantDut))
                    {
                        if (Last5stWantDut != _5stWantDut)
                        {
                            ChangeColorByValue(_5stWantDut, txt5stWantDutStatus);
                            ShowMessageByValue(_5stWantDut, "5號機器要料信號被觸發,[開始分配條碼].", "5號機器要料信號未被觸發.");
                            if (_5stWantDut == 1)
                            {
                                Debug.WriteStep(140, "5号设备要料");
                                _5stWantS = true;
                                IOEuqiments[4].IsWantDut = true;
                                DeliveryBarcode();
                                //手臂抓料后ATS切换程序
                                if (checkBox_bystation.Checked)
                                    WriteModel();
                                if (ServiceTags.Count > 0)
                                    WriteModelAndSN(ServiceTags[0]);
                                AllocationIP();
                                ++iTestTotal5;
                            }
                            else
                            {
                                _5stWantS = false;
                                IOEuqiments[4].IsWantDut = false;
                            }
                        }
                        Last5stWantDut = _5stWantDut;
                    }
                    if (_6EquipmentUse && ReadPLC(sz6ndWantDut, ref _6ndWantDut))
                    {
                        if (Last6ndWantDut != _6ndWantDut)
                        {
                            ChangeColorByValue(_6ndWantDut, txt6ndWantDutStatus);
                            ShowMessageByValue(_6ndWantDut, "6號機器要料信號被觸發,[開始分配條碼].", "6號機器要料信號未被觸發.");
                            if (_6ndWantDut == 1)
                            {
                                Debug.WriteStep(141, "6号设备要料");
                                _6stWantS = true;
                                IOEuqiments[5].IsWantDut = true;
                                DeliveryBarcode();
                                //手臂抓料后ATS切换程序
                                if (checkBox_bystation.Checked)
                                    WriteModel();
                                if (ServiceTags.Count > 0)
                                    WriteModelAndSN(ServiceTags[0]);
                                AllocationIP();
                                ++iTestTotal6;
                            }
                            else
                            {
                                _6stWantS = false;
                                IOEuqiments[5].IsWantDut = false;
                            }
                        }
                        Last6ndWantDut = _6ndWantDut;
                    }
                    if (_7EquipmentUse && ReadPLC(sz7rdWantDut, ref _7rdWantDut))
                    {
                        if (Last7rdWantDut != _7rdWantDut)
                        {
                            ChangeColorByValue(_7rdWantDut, txt7rdWantDutStatus);
                            ShowMessageByValue(_7rdWantDut, "7號機器要料信號被觸發,[開始分配條碼].", "7號機器要料信號未被觸發.");
                            if (_7rdWantDut == 1)
                            {
                                Debug.WriteStep(142, "7号设备要料");
                                _7stWantS = true;
                                IOEuqiments[6].IsWantDut = true;
                                DeliveryBarcode();
                                //手臂抓料后ATS切换程序
                                if (checkBox_bystation.Checked)
                                    WriteModel();
                                if (ServiceTags.Count > 0)
                                    WriteModelAndSN(ServiceTags[0]);
                                AllocationIP();
                                ++iTestTotal7;
                            }
                            else
                            {
                                _7stWantS = false;
                                IOEuqiments[6].IsWantDut = false;
                            }
                        }
                        Last7rdWantDut = _7rdWantDut;
                    }
                    if (_8EquipmentUse && ReadPLC(sz8rdWantDut, ref _8rdWantDut))
                    {
                        if (Last8rdWantDut != _8rdWantDut)
                        {
                            ChangeColorByValue(_8rdWantDut, txt8thWantDutStatus);
                            ShowMessageByValue(_8rdWantDut, "8號機器要料信號被觸發,[開始分配條碼].", "8號機器要料信號未被觸發.");
                            if (_8rdWantDut == 1)
                            {
                                Debug.WriteStep(143, "8号设备要料");
                                _8stWantS = true;
                                IOEuqiments[7].IsWantDut = true;
                                DeliveryBarcode();
                                //手臂抓料后ATS切换程序
                                if (checkBox_bystation.Checked)
                                    WriteModel();
                                if (ServiceTags.Count > 0)
                                    WriteModelAndSN(ServiceTags[0]);
                                AllocationIP();

                                //if (STAG_IN_USE.USN != "NaN")
                                ++iTestTotal8;
                            }
                            else
                            {
                                _8stWantS = false;
                                IOEuqiments[7].IsWantDut = false;
                            }
                        }
                        Last8rdWantDut = _8rdWantDut;
                    }
                    #endregion

                    #region 读取设备Ready/Alarm信号
                    if (_1EquipmentUse && ReadPLC(szReady1, ref _Ready1))
                    {
                        if (LastReady1 != _Ready1)
                        {
                            ChangeColorByValue(_Ready1, txtReady1Status);
                            ShowMessageByValue(_Ready1, "1號機器Ready信號被觸發.", "1號機器Ready信號未被觸發.");
                        }
                        LastReady1 = _Ready1;
                    }
                    if (_2EquipmentUse && ReadPLC(szReady2, ref _Ready2))
                    {
                        if (LastReady2 != _Ready2)
                        {
                            ChangeColorByValue(_Ready2, txtReady2Status);
                            ShowMessageByValue(_Ready2, "2號機器Ready信號被觸發.", "2號機器Ready信號未被觸發.");
                        }
                        LastReady2 = _Ready2;
                    }
                    if (_3EquipmentUse && ReadPLC(szReady3, ref _Ready3))
                    {
                        if (LastReady3 != _Ready3)
                        {
                            ChangeColorByValue(_Ready3, txtReady3Status);
                            ShowMessageByValue(_Ready3, "3號機器Ready信號被觸發.", "3號機器Ready信號未被觸發.");
                        }
                        LastReady3 = _Ready3;
                    }
                    if (_4EquipmentUse && ReadPLC(szReady4, ref _Ready4))
                    {
                        if (LastReady4 != _Ready4)
                        {
                            ChangeColorByValue(_Ready4, txtReady4Status);
                            ShowMessageByValue(_Ready4, "4號機器Ready信號被觸發.", "4號機器Ready信號未被觸發.");
                        }
                        LastReady4 = _Ready4;
                    }
                    //=============================================================================================
                    if (_5EquipmentUse && ReadPLC(szReady5, ref _Ready5))
                    {
                        if (LastReady5 != _Ready5)
                        {
                            ChangeColorByValue(_Ready5, txtReady5Status);
                            ShowMessageByValue(_Ready5, "5號機器Ready信號被觸發.", "5號機器Ready信號未被觸發.");
                        }
                        LastReady5 = _Ready5;
                    }
                    if (_6EquipmentUse && ReadPLC(szReady6, ref _Ready6))
                    {
                        if (LastReady6 != _Ready6)
                        {
                            ChangeColorByValue(_Ready6, txtReady6Status);
                            ShowMessageByValue(_Ready6, "6號機器Ready信號被觸發.", "6號機器Ready信號未被觸發.");
                        }
                        LastReady6 = _Ready6;
                    }
                    if (_7EquipmentUse && ReadPLC(szReady7, ref _Ready7))
                    {
                        if (LastReady7 != _Ready7)
                        {
                            ChangeColorByValue(_Ready7, txtReady7Status);
                            ShowMessageByValue(_Ready7, "7號機器Ready信號被觸發.", "7號機器Ready信號未被觸發.");
                        }
                        LastReady7 = _Ready7;
                    }
                    if (_8EquipmentUse && ReadPLC(szReady8, ref _Ready8))
                    {
                        if (LastReady8 != _Ready8)
                        {
                            ChangeColorByValue(_Ready8, txtReady8Status);
                            ShowMessageByValue(_Ready8, "8號機器Ready信號被觸發.", "8號機器Ready信號未被觸發.");
                        }
                        LastReady8 = _Ready8;
                    }
                    #endregion

                    #region 读取设备测试OK信号
                    if (_1EquipmentUse && ReadPLC(szTestOK1, ref _TestOK1))
                    {
                        if (LastTestOK1 != _TestOK1)
                        {
                            ChangeColorByValue(_TestOK1, txtTestOK1Status);
                            ShowMessageByValue(_TestOK1, Properties.Resources.IO1_TestOK, "1號機器TestOK信號未被觸發.");
                            if (ChangeString2Bool(_TestOK1))
                            {
                                IOEuqiments[0].IsTestComplete = true;
                                ++iTestOK1;
                                ++iTestTotalOK;
                                ShowRatioValue(txtInput1, iTestTotal1, iTestOK1);
                                ShowRatioValue(txtTotalInput, iTestTotal1 + iTestTotal2 + iTestTotal3 + iTestTotal4 + iTestTotal5 + iTestTotal6 + iTestTotal7 + iTestTotal8, iTestTotalOK);
                            }
                            else
                                IOEuqiments[0].IsTestComplete = false;
                        }
                        LastTestOK1 = _TestOK1;
                    }
                    if (_2EquipmentUse && ReadPLC(szTestOK2, ref _TestOK2))
                    {
                        if (LastTestOK2 != _TestOK2)
                        {
                            ChangeColorByValue(_TestOK2, txtTestOK2Status);
                            ShowMessageByValue(_TestOK2, Properties.Resources.IO2_TestOK, "2號機器TestOK信號未被觸發.");
                            if (ChangeString2Bool(_TestOK2))
                            {
                                IOEuqiments[1].IsTestComplete = true;
                                ++iTestOK2;
                                ++iTestTotalOK;
                                ShowRatioValue(txtInput2, iTestTotal2, iTestOK2);
                                ShowRatioValue(txtTotalInput, iTestTotal1 + iTestTotal2 + iTestTotal3 + iTestTotal4 + iTestTotal5 + iTestTotal6 + iTestTotal7 + iTestTotal8, iTestTotalOK);
                            }
                            else
                                IOEuqiments[1].IsTestComplete = false;
                        }
                        LastTestOK2 = _TestOK2;
                    }
                    if (_3EquipmentUse && ReadPLC(szTestOK3, ref _TestOK3))
                    {
                        if (LastTestOK3 != _TestOK3)
                        {
                            ChangeColorByValue(_TestOK3, txtTestOK3Status);
                            ShowMessageByValue(_TestOK3, Properties.Resources.IO3_TestOK, "3號機器TestOK信號未被觸發.");
                            if (ChangeString2Bool(_TestOK3))
                            {
                                IOEuqiments[2].IsTestComplete = true;
                                ++iTestOK3;
                                ++iTestTotalOK;
                                ShowRatioValue(txtInput3, iTestTotal3, iTestOK3);
                                ShowRatioValue(txtTotalInput, iTestTotal1 + iTestTotal2 + iTestTotal3 + iTestTotal4 + iTestTotal5 + iTestTotal6 + iTestTotal7 + iTestTotal8, iTestTotalOK);
                            }
                            else
                                IOEuqiments[2].IsTestComplete = false;
                        }
                        LastTestOK3 = _TestOK3;
                    }
                    if (_4EquipmentUse && ReadPLC(szTestOK4, ref _TestOK4))
                    {
                        if (LastTestOK4 != _TestOK4)
                        {
                            ChangeColorByValue(_TestOK4, txtTestOK4Status);
                            ShowMessageByValue(_TestOK4, Properties.Resources.IO4_TestOK, "4號機器TestOK信號未被觸發.");
                            if (ChangeString2Bool(_TestOK4))
                            {
                                IOEuqiments[3].IsTestComplete = true;
                                ++iTestOK4;
                                ++iTestTotalOK;
                                ShowRatioValue(txtInput4, iTestTotal4, iTestOK4);
                                ShowRatioValue(txtTotalInput, iTestTotal1 + iTestTotal2 + iTestTotal3 + iTestTotal4 + iTestTotal5 + iTestTotal6 + iTestTotal7 + iTestTotal8, iTestTotalOK);
                            }
                            else
                                IOEuqiments[3].IsTestComplete = false;
                        }
                        LastTestOK4 = _TestOK4;
                    }
                    //=============================================================================================
                    if (_5EquipmentUse && ReadPLC(szTestOK5, ref _TestOK5))
                    {
                        if (LastTestOK5 != _TestOK5)
                        {
                            ChangeColorByValue(_TestOK5, txtTestOK5Status);
                            ShowMessageByValue(_TestOK5, Properties.Resources.IO5_TestOK, "5號機器TestOK信號未被觸發.");
                            if (ChangeString2Bool(_TestOK5))
                            {
                                IOEuqiments[4].IsTestComplete = true;
                                ++iTestOK5;
                                ++iTestTotalOK;
                                ShowRatioValue(txtInput5, iTestTotal5, iTestOK5);
                                ShowRatioValue(txtTotalInput, iTestTotal1 + iTestTotal2 + iTestTotal3 + iTestTotal4 + iTestTotal5 + iTestTotal6 + iTestTotal7 + iTestTotal8, iTestTotalOK);
                            }
                            else
                                IOEuqiments[4].IsTestComplete = false;
                        }
                        LastTestOK5 = _TestOK5;
                    }
                    if (_6EquipmentUse && ReadPLC(szTestOK6, ref _TestOK6))
                    {
                        if (LastTestOK6 != _TestOK6)
                        {
                            ChangeColorByValue(_TestOK6, txtTestOK6Status);
                            ShowMessageByValue(_TestOK6, Properties.Resources.IO6_TestOK, "6號機器TestOK信號未被觸發.");
                            if (ChangeString2Bool(_TestOK6))
                            {
                                IOEuqiments[5].IsTestComplete = true;
                                ++iTestOK6;
                                ++iTestTotalOK;
                                ShowRatioValue(txtInput6, iTestTotal6, iTestOK6);
                                ShowRatioValue(txtTotalInput, iTestTotal1 + iTestTotal2 + iTestTotal3 + iTestTotal4 + iTestTotal5 + iTestTotal6 + iTestTotal7 + iTestTotal8, iTestTotalOK);
                            }
                            else
                                IOEuqiments[5].IsTestComplete = false;
                        }
                        LastTestOK6 = _TestOK6;
                    }
                    if (_7EquipmentUse && ReadPLC(szTestOK7, ref _TestOK7))
                    {
                        if (LastTestOK7 != _TestOK7)
                        {
                            ChangeColorByValue(_TestOK7, txtTestOK7Status);
                            ShowMessageByValue(_TestOK7, Properties.Resources.IO7_TestOK, "7號機器TestOK信號未被觸發.");
                            if (ChangeString2Bool(_TestOK7))
                            {
                                IOEuqiments[6].IsTestComplete = true;
                                ++iTestOK7;
                                ++iTestTotalOK;
                                ShowRatioValue(txtInput7, iTestTotal7, iTestOK7);
                                ShowRatioValue(txtTotalInput, iTestTotal1 + iTestTotal2 + iTestTotal3 + iTestTotal4 + iTestTotal5 + iTestTotal6 + iTestTotal7 + iTestTotal8, iTestTotalOK);
                            }
                            else
                                IOEuqiments[6].IsTestComplete = false;
                        }
                        LastTestOK7 = _TestOK7;
                    }
                    if (_8EquipmentUse && ReadPLC(szTestOK8, ref _TestOK8))
                    {
                        if (LastTestOK8 != _TestOK8)
                        {
                            ChangeColorByValue(_TestOK8, txtTestOK8Status);
                            ShowMessageByValue(_TestOK8, Properties.Resources.IO8_TestOK, "8號機器TestOK信號未被觸發.");
                            if (ChangeString2Bool(_TestOK8))
                            {
                                IOEuqiments[7].IsTestComplete = true;
                                ++iTestOK8;
                                ++iTestTotalOK;
                                ShowRatioValue(txtInput8, iTestTotal8, iTestOK8);
                                ShowRatioValue(txtTotalInput, iTestTotal1 + iTestTotal2 + iTestTotal3 + iTestTotal4 + iTestTotal5 + iTestTotal6 + iTestTotal7 + iTestTotal8, iTestTotalOK);
                            }
                            else
                                IOEuqiments[7].IsTestComplete = false;
                        }
                        LastTestOK8 = _TestOK8;
                    }
                    #endregion

                    #region 读取设备测试NG信号
                    if (_1EquipmentUse && ReadPLC(szTestNG1, ref _TestNG1))
                    {
                        if (LastTestNG1 != _TestNG1)
                        {
                            ChangeColorByValue(_TestNG1, txtTestNG1Status);
                            ShowMessageByValue(_TestNG1, Properties.Resources.TestNG1, "1號機器TestNG信號未被觸發.");
                            if (ChangeString2Bool(_TestNG1))
                            {
                                IOEuqiments[0].IsTestComplete = true;
                            }
                            else
                                IOEuqiments[0].IsTestComplete = false;
                        }
                        LastTestNG1 = _TestNG1;
                    }
                    if (_2EquipmentUse && ReadPLC(szTestNG2, ref _TestNG2))
                    {
                        if (LastTestNG2 != _TestNG2)
                        {
                            ChangeColorByValue(_TestNG2, txtTestNG2Status);
                            ShowMessageByValue(_TestNG2, Properties.Resources.TestNG2, "2號機器TestNG信號未被觸發.");
                            if (ChangeString2Bool(_TestNG2))
                            {
                                IOEuqiments[1].IsTestComplete = true;
                            }
                            else
                                IOEuqiments[1].IsTestComplete = false;
                        }
                        LastTestNG2 = _TestNG2;
                    }
                    if (_3EquipmentUse && ReadPLC(szTestNG3, ref _TestNG3))
                    {
                        if (LastTestNG3 != _TestNG3)
                        {
                            ChangeColorByValue(_TestNG3, txtTestNG3Status);
                            ShowMessageByValue(_TestNG3, Properties.Resources.TestNG3, "3號機器TestNG信號未被觸發.");
                            if (ChangeString2Bool(_TestNG3))
                            {
                                IOEuqiments[2].IsTestComplete = true;
                            }
                            else
                                IOEuqiments[2].IsTestComplete = false;
                        }
                        LastTestNG3 = _TestNG3;
                    }
                    if (_4EquipmentUse && ReadPLC(szTestNG4, ref _TestNG4))
                    {
                        if (LastTestNG4 != _TestNG4)
                        {
                            ChangeColorByValue(_TestNG4, txtTestNG4Status);
                            ShowMessageByValue(_TestNG4, Properties.Resources.TestNG4, "4號機器TestNG信號未被觸發.");
                            if (ChangeString2Bool(_TestNG4))
                            {
                                IOEuqiments[3].IsTestComplete = true;
                            }
                            else
                                IOEuqiments[3].IsTestComplete = false;
                        }
                        LastTestNG4 = _TestNG4;
                    }
                    //=============================================================================================
                    if (_5EquipmentUse && ReadPLC(szTestNG5, ref _TestNG5))
                    {
                        if (LastTestNG5 != _TestNG5)
                        {
                            ChangeColorByValue(_TestNG5, txtTestNG5Status);
                            ShowMessageByValue(_TestNG5, Properties.Resources.TestNG5, "5號機器TestNG信號未被觸發.");
                            if (ChangeString2Bool(_TestNG5))
                            {
                                IOEuqiments[4].IsTestComplete = true;
                            }
                            else
                                IOEuqiments[4].IsTestComplete = false;
                        }
                        LastTestNG5 = _TestNG5;
                    }
                    if (_6EquipmentUse && ReadPLC(szTestNG6, ref _TestNG6))
                    {
                        if (LastTestNG6 != _TestNG6)
                        {
                            ChangeColorByValue(_TestNG6, txtTestNG6Status);
                            ShowMessageByValue(_TestNG6, Properties.Resources.TestNG6, "6號機器TestNG信號未被觸發.");
                            if (ChangeString2Bool(_TestNG6))
                            {
                                IOEuqiments[5].IsTestComplete = true;

                            }
                            else
                                IOEuqiments[5].IsTestComplete = false;
                        }
                        LastTestNG6 = _TestNG6;
                    }
                    if (_7EquipmentUse && ReadPLC(szTestNG7, ref _TestNG7))
                    {
                        if (LastTestNG7 != _TestNG7)
                        {
                            ChangeColorByValue(_TestNG7, txtTestNG7Status);
                            ShowMessageByValue(_TestNG7, Properties.Resources.TestNG7, "7號機器TestNG信號未被觸發.");
                            if (ChangeString2Bool(_TestNG7))
                            {
                                IOEuqiments[6].IsTestComplete = true;

                            }
                            else
                                IOEuqiments[6].IsTestComplete = false;
                        }
                        LastTestNG7 = _TestNG7;
                    }
                    if (_8EquipmentUse && ReadPLC(szTestNG8, ref _TestNG8))
                    {
                        if (LastTestNG8 != _TestNG8)
                        {
                            ChangeColorByValue(_TestNG8, txtTestNG8Status);
                            ShowMessageByValue(_TestNG8, Properties.Resources.TestNG8, "8號機器TestNG信號未被觸發.");
                            if (ChangeString2Bool(_TestNG8))
                            {
                                IOEuqiments[7].IsTestComplete = true;

                            }
                            else
                                IOEuqiments[7].IsTestComplete = false;
                        }
                        LastTestNG8 = _TestNG8;
                    }
                    #endregion

                    #region 读取设备出料信号
                    if (_1EquipmentUse && ReadPLC(szOutOK1, ref _OutOK1))
                    {
                        if (LastOutOK1 != _OutOK1)
                        {
                            ChangeColorByValue(_OutOK1, txtOutOK1Status);
                            ShowMessageByValue(_OutOK1, Properties.Resources.OutOK1, "1號機器出料到位信號未被觸發.");
                            if (IOEuqiments[0].IsTestComplete && IOEuqiments[0].IsHaveDut && ChangeString2Bool(_OutOK1))
                            {
                                Debug.WriteStep(155, "1号设备出料");
                                IOEuqiments[0].status = "2";
                            }
                        }
                        LastOutOK1 = _OutOK1;
                    }
                    if (_2EquipmentUse && ReadPLC(szOutOK2, ref _OutOK2))
                    {
                        if (LastOutOK2 != _OutOK2)
                        {
                            ChangeColorByValue(_OutOK2, txtOutOK2Status);
                            ShowMessageByValue(_OutOK2, Properties.Resources.OutOK2, "2號機器出料到位信號未被觸發.");
                            if (IOEuqiments[1].IsTestComplete && IOEuqiments[1].IsHaveDut && ChangeString2Bool(_OutOK2))
                            {
                                Debug.WriteStep(156, "2号设备出料");
                                IOEuqiments[1].status = "2";
                            }
                        }
                        LastOutOK2 = _OutOK2;
                    }
                    if (_3EquipmentUse && ReadPLC(szOutOK3, ref _OutOK3))
                    {
                        if (LastOutOK3 != _OutOK3)
                        {
                            ChangeColorByValue(_OutOK3, txtOutOK3Status);
                            ShowMessageByValue(_OutOK3, Properties.Resources.OutOK3, "3號機器出料到位信號未被觸發.");
                            if (IOEuqiments[2].IsTestComplete && IOEuqiments[2].IsHaveDut && ChangeString2Bool(_OutOK3))
                            {
                                Debug.WriteStep(157, "3号设备出料");
                                IOEuqiments[2].status = "2";
                            }
                        }
                        LastOutOK3 = _OutOK3;
                    }
                    if (_4EquipmentUse && ReadPLC(szOutOK4, ref _OutOK4))
                    {
                        if (LastOutOK4 != _OutOK4)
                        {
                            ChangeColorByValue(_OutOK4, txtOutOK4Status);
                            ShowMessageByValue(_OutOK4, Properties.Resources.OutOK4, "4號機器出料到位信號未被觸發.");
                            if (IOEuqiments[3].IsTestComplete && IOEuqiments[3].IsHaveDut && ChangeString2Bool(_OutOK4))
                            {
                                Debug.WriteStep(158, "4号设备出料");
                                IOEuqiments[3].status = "2";
                            }
                        }
                        LastOutOK4 = _OutOK4;
                    }
                    //=============================================================================================
                    if (_5EquipmentUse && ReadPLC(szOutOK5, ref _OutOK5))
                    {
                        if (LastOutOK5 != _OutOK5)
                        {
                            ChangeColorByValue(_OutOK5, txtOutOK5Status);
                            ShowMessageByValue(_OutOK5, Properties.Resources.OutOK5, "5號機器出料到位信號未被觸發.");
                            if (IOEuqiments[4].IsTestComplete && IOEuqiments[4].IsHaveDut && ChangeString2Bool(_OutOK5))
                            {
                                Debug.WriteStep(159, "5号设备出料");
                                IOEuqiments[4].status = "2";
                            }
                        }
                        LastOutOK5 = _OutOK5;
                    }
                    if (_6EquipmentUse && ReadPLC(szOutOK6, ref _OutOK6))
                    {
                        if (LastOutOK6 != _OutOK6)
                        {
                            ChangeColorByValue(_OutOK6, txtOutOK6Status);
                            ShowMessageByValue(_OutOK6, Properties.Resources.OutOK6, "6號機器出料到位信號未被觸發.");

                            if (IOEuqiments[5].IsTestComplete && IOEuqiments[5].IsHaveDut && ChangeString2Bool(_OutOK6))
                            {
                                IOEuqiments[5].status = "2";
                            }
                        }
                        LastOutOK6 = _OutOK6;
                    }
                    if (_7EquipmentUse && ReadPLC(szOutOK7, ref _OutOK7))
                    {
                        if (LastOutOK7 != _OutOK7)
                        {
                            ChangeColorByValue(_OutOK7, txtOutOK7Status);
                            ShowMessageByValue(_OutOK7, Properties.Resources.OutOK7, "7號機器出料到位信號未被觸發.");

                            if (IOEuqiments[6].IsTestComplete && IOEuqiments[6].IsHaveDut && ChangeString2Bool(_OutOK7))
                            {
                                IOEuqiments[6].status = "2";
                            }
                        }
                        LastOutOK7 = _OutOK7;
                    }
                    if (_8EquipmentUse && ReadPLC(szOutOK8, ref _OutOK8))
                    {
                        if (LastOutOK8 != _OutOK8)
                        {
                            ChangeColorByValue(_OutOK8, txtOutOK8Status);
                            ShowMessageByValue(_OutOK8, Properties.Resources.OutOK8, "8號機器出料到位信號未被觸發.");
                            if (IOEuqiments[7].IsTestComplete && IOEuqiments[7].IsHaveDut && ChangeString2Bool(_OutOK8))
                            {
                                IOEuqiments[7].status = "2";
                            }
                        }
                        LastOutOK8 = _OutOK8;
                    }
                    #endregion

                    #region 读取设备有料信号
                    if (_1EquipmentUse && ReadPLC(szHaveDut1, ref _HaveDut1))
                    {
                        if (LastHaveDut1 != _HaveDut1)
                        {
                            ChangeColorByValue(_HaveDut1, txtHaveDut1Status);
                            ShowMessageByValue(_HaveDut1, Properties.Resources.HaveDUT1, "1號機器有料信號未被觸發.");
                            if (ChangeString2Bool(_HaveDut1))
                            {
                                Debug.WriteStep(160, "1号设备有料信号触发");
                                IOEuqiments[0].IsHaveDut = true;
                            }
                            else
                            {

                                if (checkBox_dip.Checked)
                                    CopyAndDeleteDB(IOEuqiments.ElementAtOrDefault(0).ServTag, IOEuqiments.ElementAtOrDefault(0).StationNo.ToString());
                                IOEuqiments[0].IsHaveDut = false;
                            }
                        }
                        LastHaveDut1 = _HaveDut1;
                    }
                    if (_2EquipmentUse && ReadPLC(szHaveDut2, ref _HaveDut2))
                    {
                        if (LastHaveDut2 != _HaveDut2)
                        {
                            ChangeColorByValue(_HaveDut2, txtHaveDut2Status);
                            ShowMessageByValue(_HaveDut2, Properties.Resources.HaveDUT2, "2號機器有料信號未被觸發.");
                            if (ChangeString2Bool(_HaveDut2))
                            {
                                Debug.WriteStep(161, "2号设备有料信号触发");
                                IOEuqiments[1].IsHaveDut = true;
                            }
                            else
                            {
                                if (checkBox_dip.Checked)
                                    CopyAndDeleteDB(IOEuqiments.ElementAtOrDefault(1).ServTag, IOEuqiments.ElementAtOrDefault(1).StationNo.ToString());
                                IOEuqiments[1].IsHaveDut = false;
                            }
                        }
                        LastHaveDut2 = _HaveDut2;
                    }
                    if (_3EquipmentUse && ReadPLC(szHaveDut3, ref _HaveDut3))
                    {
                        if (LastHaveDut3 != _HaveDut3)
                        {
                            ChangeColorByValue(_HaveDut3, txtHaveDut3Status);
                            ShowMessageByValue(_HaveDut3, Properties.Resources.HaveDUT3, "3號機器有料信號未被觸發.");
                            if (ChangeString2Bool(_HaveDut3))
                            {
                                Debug.WriteStep(162, "3号设备有料信号触发");
                                IOEuqiments[2].IsHaveDut = true;
                            }
                            else
                            {
                                if (checkBox_dip.Checked)
                                    CopyAndDeleteDB(IOEuqiments.ElementAtOrDefault(2).ServTag, IOEuqiments.ElementAtOrDefault(2).StationNo.ToString());
                                IOEuqiments[2].IsHaveDut = false;
                            }

                        }
                        LastHaveDut3 = _HaveDut3;
                    }
                    if (_4EquipmentUse && ReadPLC(szHaveDut4, ref _HaveDut4))
                    {
                        if (LastHaveDut4 != _HaveDut4)
                        {
                            ChangeColorByValue(_HaveDut4, txtHaveDut4Status);
                            ShowMessageByValue(_HaveDut4, Properties.Resources.HaveDUT4, "4號機器有料信號未被觸發.");
                            if (ChangeString2Bool(_HaveDut4))
                            {
                                Debug.WriteStep(163, "4号设备有料信号触发");
                                IOEuqiments[3].IsHaveDut = true;
                            }
                            else
                            {
                                if (checkBox_dip.Checked)
                                    CopyAndDeleteDB(IOEuqiments.ElementAtOrDefault(3).ServTag, IOEuqiments.ElementAtOrDefault(3).StationNo.ToString());
                                IOEuqiments[3].IsHaveDut = false;
                            }
                        }
                        LastHaveDut4 = _HaveDut4;
                    }
                    //=============================================================================================
                    if (_5EquipmentUse && ReadPLC(szHaveDut5, ref _HaveDut5))
                    {
                        if (LastHaveDut5 != _HaveDut5)
                        {
                            ChangeColorByValue(_HaveDut5, txtHaveDut5Status);
                            ShowMessageByValue(_HaveDut5, Properties.Resources.HaveDUT5, "5號機器有料信號未被觸發.");
                            if (ChangeString2Bool(_HaveDut5))
                            {
                                Debug.WriteStep(164, "5号设备有料信号触发");
                                IOEuqiments[4].IsHaveDut = true;
                            }
                            else
                            {

                                if (checkBox_dip.Checked)
                                    CopyAndDeleteDB(IOEuqiments.ElementAtOrDefault(4).ServTag, IOEuqiments.ElementAtOrDefault(4).StationNo.ToString());
                                IOEuqiments[4].IsHaveDut = false;
                            }
                        }
                        LastHaveDut5 = _HaveDut5;
                    }
                    if (_6EquipmentUse && ReadPLC(szHaveDut6, ref _HaveDut6))
                    {
                        if (LastHaveDut6 != _HaveDut6)
                        {
                            ChangeColorByValue(_HaveDut6, txtHaveDut6Status);
                            ShowMessageByValue(_HaveDut6, Properties.Resources.HaveDUT6, "6號機器有料信號未被觸發.");
                            if (ChangeString2Bool(_HaveDut6))
                                IOEuqiments[5].IsHaveDut = true;
                            else
                            {
                                if (checkBox_dip.Checked)
                                    CopyAndDeleteDB(IOEuqiments.ElementAtOrDefault(5).ServTag, IOEuqiments.ElementAtOrDefault(5).StationNo.ToString());
                                IOEuqiments[5].IsHaveDut = false;
                            }
                        }
                        LastHaveDut6 = _HaveDut6;
                    }
                    if (_7EquipmentUse && ReadPLC(szHaveDut7, ref _HaveDut7))
                    {
                        if (LastHaveDut7 != _HaveDut7)
                        {
                            ChangeColorByValue(_HaveDut7, txtHaveDut7Status);
                            ShowMessageByValue(_HaveDut7, Properties.Resources.HaveDUT7, "7號機器有料信號未被觸發.");
                            if (ChangeString2Bool(_HaveDut7))
                                IOEuqiments[6].IsHaveDut = true;
                            else
                            {
                                if (checkBox_dip.Checked)
                                    CopyAndDeleteDB(IOEuqiments.ElementAtOrDefault(6).ServTag, IOEuqiments.ElementAtOrDefault(6).StationNo.ToString());
                                IOEuqiments[6].IsHaveDut = false;
                            }

                        }
                        LastHaveDut7 = _HaveDut7;
                    }
                    if (_8EquipmentUse && ReadPLC(szHaveDut8, ref _HaveDut8))
                    {
                        if (LastHaveDut8 != _HaveDut8)
                        {
                            ChangeColorByValue(_HaveDut8, txtHaveDut8Status);
                            ShowMessageByValue(_HaveDut8, Properties.Resources.HaveDUT8, "8號機器有料信號未被觸發.");
                            if (ChangeString2Bool(_HaveDut8))
                                IOEuqiments[7].IsHaveDut = true;
                            else
                            {
                                if (checkBox_dip.Checked)
                                    CopyAndDeleteDB(IOEuqiments.ElementAtOrDefault(7).ServTag, IOEuqiments.ElementAtOrDefault(7).StationNo.ToString());
                                IOEuqiments[7].IsHaveDut = false;
                            }
                        }
                        LastHaveDut8 = _HaveDut8;
                    }
                    #endregion

                    #region 读取设备通知信号
                    if (_1EquipmentUse && ReadPLC(szInfoTest1, ref _InfoTest1))
                    {
                        if (LastInfoTest1 != _InfoTest1)
                        {
                            ChangeColorByValue(_InfoTest1, txtInfoTest1Status);
                            ShowMessageByValue(_InfoTest1, Properties.Resources.Info_Test1, "1號機器通知測試信號未被觸發.");
                            if (_InfoTest1 == 1)
                            {
                                Debug.WriteStep(165, "1号设备通知测试信号触发");
                                IOEuqiments[0].IsWantDut = true;
                                IOEuqiments[0].status = "1";
                            }
                            else
                            {
                                IOEuqiments[0].IsWantDut = false;
                            }
                        }
                        LastInfoTest1 = _InfoTest1;
                    }
                    if (_2EquipmentUse && ReadPLC(szInfoTest2, ref _InfoTest2))
                    {
                        if (LastInfoTest2 != _InfoTest2)
                        {
                            ChangeColorByValue(_InfoTest2, txtInfoTest2Status);
                            ShowMessageByValue(_InfoTest2, Properties.Resources.Info_Test2, "2號機器通知測試信號未被觸發.");
                            if (_InfoTest2 == 1)
                            {
                                Debug.WriteStep(166, "2号设备通知测试信号触发");
                                IOEuqiments[1].IsWantDut = true;
                                IOEuqiments[1].status = "1";
                            }
                            else
                            {
                                IOEuqiments[1].IsWantDut = false;
                            }
                        }
                        LastInfoTest2 = _InfoTest2;
                    }
                    if (_3EquipmentUse && ReadPLC(szInfoTest3, ref _InfoTest3))
                    {
                        if (LastInfoTest3 != _InfoTest3)
                        {
                            ChangeColorByValue(_InfoTest3, txtInfoTest3Status);
                            ShowMessageByValue(_InfoTest3, Properties.Resources.Info_Test3, "3號機器通知測試信號未被觸發.");
                            if (_InfoTest3 == 1)
                            {
                                Debug.WriteStep(167, "3号设备通知测试信号触发");
                                IOEuqiments[2].IsWantDut = true;
                                IOEuqiments[2].status = "1";
                            }
                            else
                            {
                                IOEuqiments[2].IsWantDut = false;
                            }
                        }
                        LastInfoTest3 = _InfoTest3;
                    }
                    if (_4EquipmentUse && ReadPLC(szInfoTest4, ref _InfoTest4))
                    {
                        if (LastInfoTest4 != _InfoTest4)
                        {
                            ChangeColorByValue(_InfoTest4, txtInfoTest4Status);
                            ShowMessageByValue(_InfoTest4, Properties.Resources.Info_Test4, "4號機器通知測試信號未被觸發.");
                            if (_InfoTest4 == 1)
                            {
                                Debug.WriteStep(168, "4号设备通知测试信号触发");
                                IOEuqiments[3].IsWantDut = true;
                                IOEuqiments[3].status = "1";
                            }
                            else
                            {
                                IOEuqiments[3].IsWantDut = false;
                            }
                        }
                        LastInfoTest4 = _InfoTest4;
                    }
                    if (_5EquipmentUse && ReadPLC(szInfoTest5, ref _InfoTest5))
                    {
                        if (LastInfoTest5 != _InfoTest5)
                        {
                            ChangeColorByValue(_InfoTest5, txtInfoTest5Status);
                            ShowMessageByValue(_InfoTest5, Properties.Resources.Info_Test5, "5號機器通知測試信號未被觸發.");
                            if (_InfoTest5 == 1)
                            {
                                Debug.WriteStep(169, "5号设备通知测试信号触发");
                                IOEuqiments[4].IsWantDut = true;
                                IOEuqiments[4].status = "1";
                            }
                            else
                            {
                                IOEuqiments[4].IsWantDut = false;
                            }
                        }
                        LastInfoTest5 = _InfoTest5;
                    }
                    if (_6EquipmentUse && ReadPLC(szInfoTest6, ref _InfoTest6))
                    {
                        if (LastInfoTest6 != _InfoTest6)
                        {
                            ChangeColorByValue(_InfoTest6, txtInfoTest6Status);
                            ShowMessageByValue(_InfoTest6, Properties.Resources.Info_Test6, "6號機器通知測試信號未被觸發.");
                            if (_InfoTest6 == 1)
                            {
                                IOEuqiments[5].IsWantDut = true;
                                IOEuqiments[5].status = "1";
                            }
                            else
                            {
                                IOEuqiments[5].IsWantDut = false;
                            }
                        }
                        LastInfoTest6 = _InfoTest6;
                    }
                    if (_7EquipmentUse && ReadPLC(szInfoTest7, ref _InfoTest7))
                    {
                        if (LastInfoTest7 != _InfoTest7)
                        {
                            ChangeColorByValue(_InfoTest7, txtInfoTest7Status);
                            ShowMessageByValue(_InfoTest7, Properties.Resources.Info_Test7, "7號機器通知測試信號未被觸發.");
                            if (_InfoTest7 == 1)
                            {
                                IOEuqiments[6].IsWantDut = true;
                                IOEuqiments[6].status = "1";
                            }
                            else
                            {
                                IOEuqiments[6].IsWantDut = false;
                            }
                        }
                        LastInfoTest7 = _InfoTest7;
                    }
                    if (_8EquipmentUse && ReadPLC(szInfoTest8, ref _InfoTest8))
                    {
                        if (LastInfoTest8 != _InfoTest8)
                        {
                            ChangeColorByValue(_InfoTest8, txtInfoTest8Status);
                            ShowMessageByValue(_InfoTest8, Properties.Resources.Info_Test8, "8號機器通知測試信號未被觸發.");
                            if (_InfoTest8 == 1)
                            {
                                IOEuqiments[7].IsWantDut = true;
                                IOEuqiments[7].status = "1";
                            }
                            else
                            {
                                IOEuqiments[7].IsWantDut = false;
                            }
                        }
                        LastInfoTest8 = _InfoTest8;
                    }
                    #endregion

                    CheckRatio();

                    #region 显示设备状态


                    if (_1EquipmentUse)
                    {
                        if (_HaveDut1 == 1)
                        {
                            if (_OutOK1 == 1)
                            {
                                if (_1stWantDut == 1)
                                    btn1Equ.BackColor = wantDutColor;
                                else
                                    btn1Equ.BackColor = testedColor;
                            }
                            else
                                btn1Equ.BackColor = testingColor;
                        }
                        else
                        {
                            if (_1stWantDut == 1)
                                btn1Equ.BackColor = wantDutColor;
                            else
                                btn1Equ.BackColor = emptyColor;
                        }
                    }
                    else
                        btn1Equ.BackColor = defaultColor;


                    if (_2EquipmentUse)
                    {
                        if (_HaveDut2 == 1)
                        {
                            if (_OutOK2 == 1)
                            {
                                if (_2ndWantDut == 1)
                                    btn2Equ.BackColor = wantDutColor;
                                else
                                    btn2Equ.BackColor = testedColor;
                            }
                            else
                                btn2Equ.BackColor = testingColor;
                        }
                        else
                        {
                            if (_2ndWantDut == 1)
                                btn2Equ.BackColor = wantDutColor;
                            else
                                btn2Equ.BackColor = emptyColor;
                        }
                    }
                    else
                        btn2Equ.BackColor = defaultColor;

                    if (_3EquipmentUse)
                    {
                        if (_HaveDut3 == 1)
                        {
                            if (_OutOK3 == 1)
                            {
                                if (_3rdWantDut == 1)
                                    btn3Equ.BackColor = wantDutColor;
                                else
                                    btn3Equ.BackColor = testedColor;
                            }
                            else
                                btn3Equ.BackColor = testingColor;
                        }
                        else
                        {
                            if (_3rdWantDut == 1)
                                btn3Equ.BackColor = wantDutColor;
                            else
                                btn3Equ.BackColor = emptyColor;
                        }
                    }
                    else
                        btn3Equ.BackColor = defaultColor;

                    if (_4EquipmentUse)
                    {
                        if (_HaveDut4 == 1)
                        {
                            if (_OutOK4 == 1)
                            {
                                if (_4rdWantDut == 1)
                                    btn4Equ.BackColor = wantDutColor;
                                else
                                    btn4Equ.BackColor = testedColor;
                            }
                            else
                                btn4Equ.BackColor = testingColor;
                        }
                        else
                        {
                            if (_4rdWantDut == 1)
                                btn4Equ.BackColor = wantDutColor;
                            else
                                btn4Equ.BackColor = emptyColor;
                        }
                    }
                    else
                        btn4Equ.BackColor = defaultColor;

                    if (_5EquipmentUse)
                    {
                        if (_HaveDut5 == 1)
                        {
                            if (_OutOK5 == 1)
                            {
                                if (_5stWantDut == 1)
                                    btn5Equ.BackColor = wantDutColor;
                                else
                                    btn5Equ.BackColor = testedColor;
                            }
                            else
                                btn5Equ.BackColor = testingColor;
                        }
                        else
                        {
                            if (_5stWantDut == 1)
                                btn5Equ.BackColor = wantDutColor;
                            else
                                btn5Equ.BackColor = emptyColor;
                        }
                    }
                    else
                        btn5Equ.BackColor = defaultColor;

                    if (_6EquipmentUse)
                    {
                        if (_HaveDut6 == 1)
                        {
                            if (_OutOK6 == 1)
                            {
                                if (_6ndWantDut == 1)
                                    btn6Equ.BackColor = wantDutColor;
                                else
                                    btn6Equ.BackColor = testedColor;
                            }
                            else
                                btn6Equ.BackColor = testingColor;
                        }
                        else
                        {
                            if (_6ndWantDut == 1)
                                btn6Equ.BackColor = wantDutColor;
                            else
                                btn6Equ.BackColor = emptyColor;
                        }
                    }
                    else
                        btn6Equ.BackColor = defaultColor;

                    if (_7EquipmentUse)
                    {
                        if (_HaveDut7 == 1)
                        {
                            if (_OutOK7 == 1)
                            {
                                if (_7rdWantDut == 1)
                                    btn7Equ.BackColor = wantDutColor;
                                else
                                    btn7Equ.BackColor = testedColor;
                            }
                            else
                                btn7Equ.BackColor = testingColor;
                        }
                        else
                        {
                            if (_7rdWantDut == 1)
                                btn7Equ.BackColor = wantDutColor;
                            else
                                btn7Equ.BackColor = emptyColor;
                        }
                    }
                    else
                        btn7Equ.BackColor = defaultColor;

                    if (_8EquipmentUse)
                    {
                        if (_HaveDut8 == 1)
                        {
                            if (_OutOK8 == 1)
                            {
                                if (_8rdWantDut == 1)
                                    btn8Equ.BackColor = wantDutColor;
                                else
                                    btn8Equ.BackColor = testedColor;
                            }
                            else
                                btn8Equ.BackColor = testingColor;
                        }
                        else
                        {
                            if (_8rdWantDut == 1)
                                btn8Equ.BackColor = wantDutColor;
                            else
                                btn8Equ.BackColor = emptyColor;
                        }
                    }
                    else
                        btn8Equ.BackColor = defaultColor;
                }
                catch (Exception ex)
                {
                    ShowMessageInternal(MessageType.Error, richMsg, "进程异常:" + ex.ToString());
                    Debug.WriteStep(200, "PLC进程异常:" + ex.Message);
                }
                #endregion
            }
        }

        /// <summary>
        /// 备份数据库分配记录,并从list表删除
        /// </summary>
        /// <param name="st"></param>
        /// <param name="station"></param>
        private void CopyAndDeleteDB(string st, string station)
        {
            //未启用数据库则跳出备份
            if (!checkBox_dip.Checked)
            {
                return;
            }
            if (string.IsNullOrWhiteSpace(st))
            {
                Debug.WriteStep(178, "无SN信息,跳过备份/移除数据库相关数据");
                return;
            }
            Thread main = Thread.CurrentThread;
            ThreadPool.QueueUserWorkItem((o) =>
            {
                Thread curr = Thread.CurrentThread;
                if (main != curr)
                {
                    CopyToHistory(st + "IO", station);
                    DeleteCompletedStagFromDB(st + "IO", station);
                }
            });

        }

        private void CheckRatio()
        {
            if (iTestTotal1 < iTestOK1)
                iTestOK1 = iTestTotal1;
            if (iTestTotal2 < iTestOK2)
                iTestOK2 = iTestTotal2;
            if (iTestTotal3 < iTestOK3)
                iTestOK3 = iTestTotal3;
            if (iTestTotal4 < iTestOK4)
                iTestOK4 = iTestTotal4;
            //new
            if (iTestTotal5 < iTestOK5)
                iTestOK5 = iTestTotal5;
            if (iTestTotal6 < iTestOK6)
                iTestOK6 = iTestTotal6;
            if (iTestTotal7 < iTestOK7)
                iTestOK7 = iTestTotal7;
            if (iTestTotal8 < iTestOK8)
                iTestOK8 = iTestTotal8;
            if (iScanOK_TotalTest < iTestTotalOK)
                iTestTotalOK = iScanOK_TotalTest;
            if (iScanTotal < iScanOK_TotalTest)
                iScanOK_TotalTest = iScanTotal;
        }


        /// <summary>
        /// 更新當前待分配的條碼
        /// </summary>
        /// <param name="stags"></param>
        /// <param name="listbox"></param>
        private void RefreshWaitUse(List<ServiceTag> stags, ListBox listbox)
        {
            if (listbox.InvokeRequired)
            {
                listbox.BeginInvoke(new MethodInvoker(() => RefreshWaitUse(stags, listbox)));
                return;
            }
            Debug.WriteStep(111, "更新当前SN到UI WaitUse");
            listbox.Items.Clear();
            foreach (ServiceTag tag in stags)
            {
                if (!string.IsNullOrEmpty(tag.USN))
                {
                    listbox.Items.Add(tag.USN);
                }
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="strvalue"></param>
        /// <param name="textbox"></param>
        private void ChangeColorByValue(int strvalue, TextBox textbox)
        {
            if (textbox.InvokeRequired)
            {
                textbox.BeginInvoke(new MethodInvoker(() =>
                {
                    ChangeColorByValue(strvalue, textbox);
                }));
                return;
            }
            if (strvalue == 1)
                textbox.BackColor = Color.LimeGreen;
            else
                textbox.BackColor = Color.Yellow;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="intStrvalue"></param>
        /// <param name="trueshowmsg"></param>
        /// <param name="falseshowmsg"></param>
        private void ShowMessageByValue(int intStrvalue, string trueshowmsg, string falseshowmsg)
        {

            if (intStrvalue == 1)
            {
                ShowMessageInternal(MessageType.Begin, richMsg, trueshowmsg);
                SaveLog(LogType.SysLog, trueshowmsg);
            }
            //else
            //{
            //    ShowMessageInternal(MessageType.Begin, richMsg, falseshowmsg);
            //    SaveLog(LogType.SysLog, falseshowmsg);
            //}
        }

        /// <summary>
        /// 分配条码
        /// </summary>
        private void DeliveryBarcode()
        {
            Debug.WriteStep(134, "开始分配条码");
            if (ServiceTags.Count > 0)
            {
                STAG_IN_USE = ServiceTags[0];
                foreach (var io in IOEuqiments)
                {
                    if ((bool)io.IsUse && io.IsWantDut)
                    {
                        if (string.IsNullOrEmpty(STAG_IN_USE.USN))
                        {
                            STAG_IN_USE.USN = "NA";
                            STAG_IN_USE.MODEL = "NA";
                            STAG_IN_USE.DATETIME = DateTime.Now.ToString("yyyyMMddHHmmss");
                        }
                        io.ServTag = STAG_IN_USE.USN;
                        Debug.WriteStep(136, $"分配条码  {STAG_IN_USE.USN} -> {io.StationNo}");
                        ShowMessageInternal(MessageType.Success, richMsg, STAG_IN_USE.USN + "->" + io.StationNo.ToString());
                        SaveLog(LogType.SysLog, STAG_IN_USE.USN + "->" + io.StationNo.ToString());
                        io.IsWantDut = false;
                        STAG_IN_USE.STATION = io.StationNo.ToString();
                        break;
                    }
                }
            }
            else
            {
                Debug.WriteStep(135, "跳过分配条码,数据为空");
            }
        }


        /// <summary>
        /// 獲取當前即將要分配的條碼的機種信息
        /// </summary>
        private void GetCurrentUSNInfo()
        {
            if (lstTempSN.InvokeRequired)
            {
                lstTempSN.BeginInvoke(new MethodInvoker(() => GetCurrentUSNInfo()));
                return;
            }
            string sn = string.Empty;
            if (lstTempSN.Items.Count > 0)
            {
                sn = lstTempSN.Items[0].ToString();
                sn = sn.Substring(sn.LastIndexOf(':') + 1, sn.Length - sn.LastIndexOf(':') - 1);
                lstTempSN.Items.RemoveAt(0);
                if (lstTempSN.Items.Count > 0)
                    lstTempSN.SelectedIndex = lstTempSN.Items.Count - 1;
            }
            Debug.WriteStep(112, $"获取即将要分配的条码信息 '{sn}'");
        }


        /// <summary>
        /// 延時子程序
        /// </summary>
        /// <param name="interval">延時的時間，单位毫秒</param>
        private void Delay(double interval)
        {
            DateTime time = DateTime.Now;
            double span = interval * 10000;
            while (DateTime.Now.Ticks - time.Ticks < span)
            {
                Application.DoEvents();
            }

        }

        #endregion

        #region PLC

        /// <summary>
        /// 从Robot PLC中读取指定寄存器的值
        /// </summary>
        /// <param name="readaddress">寄存器的地址</param>
        /// <param name="readdata">读出的值</param>
        /// <returns></returns>
        public bool ReadPLC(string readaddress, ref int readdata)
        {
            int iReturn = -1; //执行返回的值

            try
            {
                iReturn = axActPlc.GetDevice(readaddress, out readdata);
            }
            catch (Exception e)
            {
                ShowMessageInternal(MessageType.Failure, richMsg, "Read " + readaddress + " Fail.");
                ShowMessageInternal(MessageType.Failure, richMsg, e.Message);
                SaveLog(LogType.SysLog, "Read " + readaddress + " Fail," + e.Message);
                Thread.Sleep(1000);
                return false;
            }

            if (iReturn == 0)
            {
                return true;
            }
            else
            {
                string sErrCode = string.Format("0x{0:x8}", iReturn);
                ShowMessageInternal(MessageType.Failure, richMsg, "Read " + readaddress + " Fail,ErrorCode = " + sErrCode);
                SaveLog(LogType.SysLog, "Read " + readaddress + " Fail,ErrorCode = " + sErrCode);
                string result = "";
                axActSupportMsg1.GetErrorMessage(iReturn, out result);
                ShowMessageInternal(MessageType.Failure, richMsg, result);
                SaveLog(LogType.SysLog, result);
                Thread.Sleep(1000);
                return false;
            }


        }

        /// <summary>
        /// 向PLC指定的寄存器写值
        /// </summary>
        /// <param name="devicename"></param>
        /// <param name="writedata"></param>
        private bool WritePLC(string devicename, int writedata)
        {
            int iReturn = -1;//寄存器操作返回的值
                             //先读要写入的寄存器的值，若值等于要写入的值，则不用写
            int dataread = -1;
            if (!ReadPLC(devicename, ref dataread))
                return false;
            if (dataread == writedata)
                return true; //值已相等
                             //int retry = 0;
                             //while (retry <= 1)
                             //{
            try
            {
                iReturn = axActPlc.SetDevice(devicename, writedata);
            }
            catch (Exception e)
            {
                ShowMessageInternal(MessageType.Failure, richMsg, "Write " + devicename + " Fail");
                ShowMessageInternal(MessageType.Failure, richMsg, e.Message);
                SaveLog(LogType.SysLog, "Write " + devicename + " Fail," + e.Message);
                Thread.Sleep(1000);
                return false;
            }

            if (iReturn != 0)
            {
                string sErrCode = string.Format("0x{0:x8}", iReturn);

                ShowMessageInternal(MessageType.Failure, richMsg, "Write " + devicename + " Fail,ErrorCode = " + sErrCode);
                SaveLog(LogType.SysLog, "Write " + devicename + " Fail,ErrorCode = " + sErrCode);
                string result = "";
                axActSupportMsg1.GetErrorMessage(iReturn, out result);
                ShowMessageInternal(MessageType.Failure, richMsg, result);
                SaveLog(LogType.SysLog, result);
                Thread.Sleep(1000);
                return false;
            }
            else
            {
                return true;
            }
            //}

        }

        /// <summary>
        /// 断开Robot PLC
        /// </summary>   
        /// <returns></returns>
        private bool ClosePLC()
        {
            try
            {
                axActPlc.Close();
                ShowMessageInternal(MessageType.Begin, richMsg, "Clsoe PLC,IP:" + axActPlc.ActHostAddress);
                SaveLog(LogType.SysLog, "Clsoe PLC,IP:" + axActPlc.ActHostAddress);

            }
            catch (Exception e)
            {
                ShowMessageInternal(MessageType.Failure, richMsg, "Clsoe PLC,IP:" + axActPlc.ActHostAddress + "," + e.Message);
                SaveLog(LogType.SysLog, "Clsoe PLC,IP:" + axActPlc.ActHostAddress + "," + e.Message);
                return false;
            }
            return true;
        }

        #endregion

        #region 串口操作（SerialPort）


        /// <summary>
        /// 获取串口 
        /// </summary>
        /// <param name="combox"></param>
        private void GetSerialPort(ComboBox combox)
        {
            combox.Items.Clear();
            combox.Text = string.Empty;
            foreach (string sp in System.IO.Ports.SerialPort.GetPortNames())
                combox.Items.Add(sp);
            if (combox.Items.Count > 0)
                combox.SelectedIndex = 0;
        }


        /// <summary>
        /// 打开串口
        /// </summary>
        /// <param name="sp">控件</param>
        /// <param name="portname">串口名称</param>
        /// <returns>OK=true,NG=false</returns>
        private bool OpenSerialPort(SerialPort sp, string portname)
        {
            if (!sp.IsOpen)
            {
                try
                {
                    sp.PortName = portname;
                    sp.Open();
                    ShowMessageInternal(MessageType.Begin, richMsg, "Open SerialPort=" + portname + " success.");
                    SaveLog(LogType.SysLog, "Open SerialPort=" + portname + " success.");
                    b_openComport = true;
                }
                catch (Exception e)
                {
                    ShowMessageInternal(MessageType.Error, richMsg, "Can't open SerialPort=" + portname + ",Message:" + e.Message);
                    SaveLog(LogType.SysLog, "Can't open SerialPort=" + portname + ",Message:" + e.Message);
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// close serial port
        /// </summary>
        /// <param name="sp">OK=true,NG=false</param>
        /// <returns></returns>
        private bool CloseSerialPort(SerialPort sp)
        {
            if (sp.IsOpen)
            {
                try
                {
                    sp.Close();
                    ShowMessageInternal(MessageType.Begin, richMsg, "Close SerialPort=" + sp.PortName + " success.");
                    SaveLog(LogType.SysLog, "Open SerialPort=" + sp.PortName + " success.");
                    b_openComport = false;
                }
                catch (Exception e)
                {
                    ShowMessageInternal(MessageType.Error, richMsg, "Can't close SerialPort=" + sp.PortName.ToString() + ",Message:" + e.Message);
                    SaveLog(LogType.SysLog, "Can't close SerialPort=" + sp.PortName.ToString() + ",Message:" + e.Message);
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 打開條碼槍
        /// </summary>
        /// <param name="spport"></param>
        /// 
        private bool isScanerRead = false;

        private void OpenBarcodeByDec(SerialPort spport)
        {
            try
            {
                Byte[] buffer = new Byte[3];
                buffer[0] = 0x16;
                buffer[1] = 0x54;
                buffer[2] = 0x0D;
                spport.Write(buffer, 0, buffer.Length);
                isScanerRead = true;
                ShowMessageInternal(MessageType.Begin, richMsg, "Send " + spport.PortName + " " + "0X16540D" + " success.");
                SaveLog(LogType.SysLog, "Send " + spport.PortName + " " + "0X16540D" + " success.");
                //return true;
            }
            catch (Exception e)
            {
                isScanerRead = false;
                ShowMessageInternal(MessageType.Error, richMsg, "Send " + spport.PortName + " " + "0X16540D" + " fail." + e.Message);
                SaveLog(LogType.SysLog, "Send " + spport.PortName + " " + "0X16540D" + " fail." + e.Message);
                //return false;
            }
        }


        private void OpenBarcode(SerialPort spport)
        {
            try
            {
                spport.Write("16540D");
                isScanerRead = true;
                ShowMessageInternal(MessageType.Begin, richMsg, "Send " + spport.PortName + " 16540D success.");
                SaveLog(LogType.SysLog, "Send " + spport.PortName + " 16540D success.");
            }
            catch (Exception exception)
            {
                isScanerRead = false;
                ShowMessageInternal(MessageType.Error, richMsg, "Send " + spport.PortName + " 16540D fail." + exception.Message);
                SaveLog(LogType.SysLog, "Send " + spport.PortName + " 16540D fail." + exception.Message);
            }
        }

        /// <summary>
        /// 關閉條碼槍
        /// </summary>
        /// <param name="spport"></param>
        private void CloseBarcodeByDec(SerialPort spport)
        {
            try
            {
                Byte[] buffer = new Byte[3];
                buffer[0] = 0x16;
                buffer[1] = 0x55;
                buffer[2] = 0x0D;
                spport.Write(buffer, 0, buffer.Length);
                isScanerRead = false;
                ShowMessageInternal(MessageType.Begin, richMsg, "Send " + spport.PortName + " " + "0X16550D" + " success.");
                SaveLog(LogType.SysLog, "Send " + spport.PortName + " " + "0X16550D" + " success.");
                //return true;
            }
            catch (Exception e)
            {
                isScanerRead = false;
                ShowMessageInternal(MessageType.Error, richMsg, "Send " + spport.PortName + " " + "0X16550D" + " fail." + e.Message);
                SaveLog(LogType.SysLog, "Send " + spport.PortName + " " + "0X16550D" + " fail." + e.Message);
                //return false;
            }
        }

        private void CloseBarcode(SerialPort spport)
        {
            try
            {
                spport.Write("16550D");
                isScanerRead = false;
                ShowMessageInternal(MessageType.Begin, richMsg, "Send " + spport.PortName + " 0X16550D success.");
                SaveLog(LogType.SysLog, "Send " + spport.PortName + " 16550D success.");
            }
            catch (Exception exception)
            {
                ShowMessageInternal(MessageType.Error, richMsg, "Send " + spport.PortName + " 16550D fail." + exception.Message);
                SaveLog(LogType.SysLog, "Send " + spport.PortName + " 16550D fail." + exception.Message);
            }
        }

        /// <summary>
        /// 获取并且赋值颜色属性
        /// </summary>
        /// <param name="stageCode">站别</param>
        /// <param name="keyInfoType">端口号</param>
        /// <returns>是否获取成功</returns>
        public bool GetKeyInfoFromView(string stageCode, string keyInfoType, ref ServiceTag stag)
        {
            stag.CPNCOLOR = string.Empty;
            clsInfoNameValue[] clsInfoNameValues = new clsInfoNameValue[] { };
            string keyInfoFromView = ws.GetKeyInfoFromView(stag.USN, stageCode, keyInfoType, ref clsInfoNameValues);
            if (keyInfoFromView == "OK")
            {
                foreach (var item in clsInfoNameValues)
                {
                    switch (item.InfoName)
                    {
                        case "CPNCOLOR":
                            stag.CPNCOLOR = item.InfoValue.Trim().Replace(",", "").Replace(" ", "");
                            return true;
                    }
                }
            }
            return false;
        }

        public bool GetKeyInfoFromView_ForCode100(string stageCode, string keyInfoType, ref ServiceTag stag)
        {
            stag.TypeSP = string.Empty;

            clsInfoNameValue[] clsInfoNameValues = new clsInfoNameValue[] { };
            string keyInfoFromView = ws.GetKeyInfoFromView(stag.USN, stageCode, keyInfoType, ref clsInfoNameValues);
            if (keyInfoFromView == "OK")
            {
                foreach (var item in clsInfoNameValues)
                {
                    
                    switch (item.InfoName)
                    {
                        case "TYPESP":
                            stag.TypeSP = item.InfoValue.Trim().Replace(",", "").Replace(" ", "");
                            return true;
                    }
                }
            }
            return false;

        }


        /// <summary>
        /// SFCS获取机种信息
        /// </summary>
        /// <param name="webservice"></param>
        /// <param name="stag"></param>
        private void GetInfoFromSFCS(string webservice, ref ServiceTag stag)
        {
            try
            {
                Debug.WriteStep(107, $"SFCS获取机种信息");
                ws.Url = webservice;
                //ws.Discover();
                

                WebFA.clsRequestData clsRequestData = new WebFA.clsRequestData();
                WebFA.clsRequestData result = ws.GetUUTData(stag.USN.ToUpper(), "TS", clsRequestData, 0);
                bool colorResult = GetKeyInfoFromView("TS", "53", ref stag);
                bool Code100Result = GetKeyInfoFromView_ForCode100("TS", "100", ref stag);
                if (!colorResult)
                {
                    ShowMessageInternal(MessageType.Error, richMsg, "GetKeyInfoFromView CPNCOLOR Fail");
                    SaveLog(LogType.SysLog, "GetKeyInfoFromView CPNCOLOR Fail");
                }
                
                else
                {
                    ShowMessageInternal(MessageType.Success, richMsg, "GetKeyInfoFromView CPNCOLOR -> " + stag.CPNCOLOR);
                }

                if (!Code100Result)
                {
                    ShowMessageInternal(MessageType.Error, richMsg, "GetKeyInfoFromView Code 100 Fail");
                    SaveLog(LogType.SysLog, "GetKeyInfoFromView Code 100 Fail");
                }
                else
                {
                    ShowMessageInternal(MessageType.Success, richMsg, "GetKeyInfoFromView Code 100 -> TypeSP: " + stag.TypeSP);
                }

                if (result == null)
                {
                    ShowMessageInternal(MessageType.Error, richMsg, "GetUUTData return null");
                    SaveLog(LogType.SysLog, "GetUUTData return null");
                    return;
                }
                bool isGet = result.Result == "OK";

                if (isGet)
                {
                    stag.MODEL = result.Model;
                    stag.MODELFAMILY = result.ModelFamily;
                    stag.DATETIME = DateTime.Now.ToString("yyyyMMddHHmmss");
                    ShowMessageInternal(MessageType.Success, richMsg, "Get Model -> " + result.Model);
                }
                else
                {
                    ShowMessageInternal(MessageType.Error, richMsg, result.ToString());
                    SaveLog(LogType.SysLog, result.ToString());
                }
                Debug.WriteStep(108, "SFCS获取结果 '" + (isGet ? stag.MODEL : result.Result) + "'");
            }
            catch (Exception e)
            {
                ShowMessageInternal(MessageType.Error, richMsg, e.ToString());
                SaveLog(LogType.SysLog, e.ToString());
                return;
            }

        }


        #endregion
        #region (Change language)
        /// <summary>
        /// Change language
        /// </summary>
        private void ApplyChangeLanguage(string cultureName)
        {
            CultureInfo culture = new CultureInfo(cultureName);
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            label103.Text = Properties.Resources.Label103_Text;
            btnStart.Text = Properties.Resources.BtnStart_Text;
            btnStop.Text = Properties.Resources.BtnStop_Text;
        }

        private void Cb_ChangeLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedLang = this.Cb_ChangeLanguage.SelectedItem.ToString();
            switch (selectedLang)
            {
                case "中文":
                    ApplyChangeLanguage("");
                    this.label24.Text = Properties.Resources.Label24_Text;
                    this.label66.Text = Properties.Resources.Label66_Text;
                    this.label63.Text = Properties.Resources.Label63_Text;
                    this.label62.Text = Properties.Resources.Label62_Text;
                    this.label33.Text = Properties.Resources.Label33_Text;
                    this.label18.Text = Properties.Resources.Label18_Text;
                    this.label9.Text = Properties.Resources.Label9_Text;
                    this.label64.Text = Properties.Resources.Label64_Text;
                    this.label65.Text = Properties.Resources.Label65_Text;
                    this.label82.Text = Properties.Resources.Label82_Text;
                    this.label25.Text = Properties.Resources.Label25_Text;
                    this.label71.Text = Properties.Resources.Label71_Text;
                    this.label68.Text = Properties.Resources.Label68_Text;
                    this.label67.Text = Properties.Resources.label67_Text;
                    this.label32.Text = Properties.Resources.Label32_Text;
                    this.label17.Text = Properties.Resources.Label17_text;
                    this.label10.Text = Properties.Resources.Label10_Text;
                    this.label69.Text = Properties.Resources.Label69_Text;
                    this.label70.Text = Properties.Resources.Label70_Text;
                    this.label83.Text = Properties.Resources.label83_Text;
                    this.label27.Text = Properties.Resources.Label27_Text;
                    this.label76.Text = Properties.Resources.Label76_Text;
                    this.label73.Text = Properties.Resources.Label73_Text;
                    this.label72.Text = Properties.Resources.Label72_Text;
                    this.label31.Text = Properties.Resources.Label31_Text;
                    this.label15.Text = Properties.Resources.Label15_Text;
                    this.label11.Text = Properties.Resources.Label11_Text;
                    this.label74.Text = Properties.Resources.Label74_Text;
                    this.label75.Text = Properties.Resources.Label75_Text;
                    this.label84.Text = Properties.Resources.Label84_text;
                    this.label26.Text = Properties.Resources.Label26_Text;
                    this.label81.Text = Properties.Resources.Label81_Text;
                    this.label78.Text = Properties.Resources.Label78_Text;
                    this.label77.Text = Properties.Resources.Label77_Text;
                    this.label30.Text = Properties.Resources.Label30_Text;
                    this.label14.Text = Properties.Resources.Label14_text;
                    this.label12.Text = Properties.Resources.Label12_Text;
                    this.label79.Text = Properties.Resources.Label79_Text;
                    this.label80.Text = Properties.Resources.Label80_Text;
                    this.label85.Text = Properties.Resources.Label85_Text;
                    this.label132.Text = Properties.Resources.Label132_Text;
                    this.label106.Text = Properties.Resources.Label106_Text;
                    this.label103.Text = Properties.Resources.Label103_Text;
                    this.label102.Text = Properties.Resources.Label102_Text;
                    this.label136.Text = Properties.Resources.Label136_Text;
                    this.label128.Text = Properties.Resources.Label128_Text;
                    this.label140.Text = Properties.Resources.Label140_Text;
                    this.label105.Text = Properties.Resources.Label105_Text;
                    this.label99.Text = Properties.Resources.Label99_Text;
                    this.label131.Text = Properties.Resources.Label131_text;
                    this.label112.Text = Properties.Resources.Label112_Text;
                    this.label109.Text = Properties.Resources.Label109_Text;
                    this.label108.Text = Properties.Resources.Label108_Text;
                    this.label135.Text = Properties.Resources.Label135_Text;
                    this.label127.Text = Properties.Resources.Label127_text;
                    this.label139.Text = Properties.Resources.Label139_Text;
                    this.label110.Text = Properties.Resources.Label110_Text;
                    this.label111.Text = Properties.Resources.Label111_Text;
                    this.label107.Text = Properties.Resources.Label107_Text;
                    this.label130.Text = Properties.Resources.Label130_Text;
                    this.label118.Text = Properties.Resources.Label118_Text;
                    this.label115.Text = Properties.Resources.Label115_Text;
                    this.label114.Text = Properties.Resources.Label114_Text;
                    this.label134.Text = Properties.Resources.Label134_Text;
                    this.label126.Text = Properties.Resources.Label126_Text;
                    this.label138.Text = Properties.Resources.Label138_Text;
                    this.label116.Text = Properties.Resources.Label116_Text;
                    this.label117.Text = Properties.Resources.Label117_Text;
                    this.label113.Text = Properties.Resources.Label113_Text;
                    this.label129.Text = Properties.Resources.Label129_Text;
                    this.label124.Text = Properties.Resources.Label124_Text;
                    this.label121.Text = Properties.Resources.Label121_Text;
                    this.label120.Text = Properties.Resources.Label120_Text;
                    this.label133.Text = Properties.Resources.Label133_Text;
                    this.label125.Text = Properties.Resources.Label125_Text;
                    this.label137.Text = Properties.Resources.Label137_Text;
                    this.label122.Text = Properties.Resources.Label122_Text;
                    this.label123.Text = Properties.Resources.Label123_Text;
                    this.label119.Text = Properties.Resources.Label119_Text;
                    this.label104.Text = Properties.Resources.Label104_Text;
                    this.label29.Text = Properties.Resources.Label29_Text;
                    //PLC
                    this.label2.Text = Properties.Resources.Label2_Text;
                    this.label3.Text = Properties.Resources.Label3_Text;
                    this.label4.Text = Properties.Resources.Label4_Text;
                    this.label5.Text = Properties.Resources.Label5_Text;
                    this.label6.Text = Properties.Resources.Label6_Text;
                    this.label7.Text = Properties.Resources.Label7_Text;
                    this.label8.Text = Properties.Resources.Label8_Text;
                    this.label144.Text = Properties.Resources.Label144_Text;
                    this.label143.Text = Properties.Resources.Label143_Text;
                    this.label142.Text = Properties.Resources.Label142_Text;
                    this.label141.Text = Properties.Resources.Label141_Text;
                    this.label37.Text = Properties.Resources.Label37_Text;
                    this.label36.Text = Properties.Resources.Label36_Text;
                    this.label35.Text = Properties.Resources.Label5_Text;
                    this.label38.Text = Properties.Resources.Label35_Text;
                    this.label39.Text = Properties.Resources.Label39_Text;
                    this.label41.Text = Properties.Resources.Label41_Text;
                    this.label40.Text = Properties.Resources.Label40_Text;
                    this.label45.Text = Properties.Resources.Label45_Text;
                    this.label44.Text = Properties.Resources.Label44_Text;
                    this.label43.Text = Properties.Resources.Label43_Text;
                    this.label47.Text = Properties.Resources.Label47_Text;
                    this.label46.Text = Properties.Resources.Label46_Text;
                    this.label49.Text = Properties.Resources.Label49_Text;
                    this.label48.Text = Properties.Resources.Label48_Text;
                    this.label51.Text = Properties.Resources.Label51_Text;
                    this.label50.Text = Properties.Resources.Label50_Text;
                    this.label55.Text = Properties.Resources.Label55_Text;
                    this.label54.Text = Properties.Resources.Label54_Text;
                    this.label53.Text = Properties.Resources.Label53_Text;
                    this.label52.Text = Properties.Resources.Label52_Text;
                    this.label57.Text = Properties.Resources.Label57_Text;
                    this.label56.Text = Properties.Resources.Label56_Text;
                    this.label168.Text = Properties.Resources.Label168_Text;
                    this.label167.Text = Properties.Resources.Label167_Text;
                    this.label166.Text = Properties.Resources.Label166_Text;
                    this.label165.Text = Properties.Resources.Label165_Text;
                    this.label164.Text = Properties.Resources.Label164_Text;
                    this.label163.Text = Properties.Resources.Label163_Text;
                    this.label162.Text = Properties.Resources.Label162_Text;
                    this.label161.Text = Properties.Resources.Label161_Text;
                    this.label160.Text = Properties.Resources.Label160_Text;
                    this.label159.Text = Properties.Resources.Label159_Text;
                    this.label158.Text = Properties.Resources.Label158_Text;
                    this.label157.Text = Properties.Resources.Label157_Text;
                    this.label156.Text = Properties.Resources.Label156_Text;
                    this.label155.Text = Properties.Resources.Label155_Text;
                    this.label154.Text = Properties.Resources.Label154_Text;
                    this.label153.Text = Properties.Resources.Label153_Text;
                    this.label152.Text = Properties.Resources.Label152_Text;
                    this.label151.Text = Properties.Resources.Label151_Text;
                    this.label150.Text = Properties.Resources.Label150_Text;
                    this.label149.Text = Properties.Resources.Label149_Text;
                    this.label148.Text = Properties.Resources.Label148_Text;
                    this.label147.Text = Properties.Resources.Label147_Text;
                    this.label146.Text = Properties.Resources.Label146_Text;
                    this.label145.Text = Properties.Resources.Label145_Text;
                    this.label98.Text = Properties.Resources.Label98_Text;
                    this.label101.Text = Properties.Resources.Label101_Text;
                    this.label88.Text = Properties.Resources.Label88_Text;
                    this.label94.Text = Properties.Resources.Label94_Text;
                    this.label95.Text = Properties.Resources.Label95_Text;
                    this.label96.Text = Properties.Resources.Label96_Text;
                    this.label97.Text = Properties.Resources.Label97_Text;
                    this.label172.Text = Properties.Resources.Label172_Text;
                    this.label171.Text = Properties.Resources.Label171_Text;
                    this.label170.Text = Properties.Resources.Label170_Text;
                    this.label169.Text = Properties.Resources.Label169_Text;
                    this.label34.Text = Properties.Resources.Label34_Text;
                    this.label42.Text = Properties.Resources.Label42_Text;


                    this.btn1Equ.Text = Properties.Resources.Btn1Equi_Text;
                    this.btn2Equ.Text = Properties.Resources.Btn2Equi_Text;
                    this.btn3Equ.Text = Properties.Resources.Btn3Equi_Text;
                    this.btn4Equ.Text = Properties.Resources.Btn4Equi_Text;
                    this.btn5Equ.Text = Properties.Resources.Btn5Equi_Text;
                    this.btn6Equ.Text = Properties.Resources.Btn6Equi_Text;
                    this.btn7Equ.Text = Properties.Resources.Btn7Equi_Text;
                    this.btn8Equ.Text = Properties.Resources.Btn8Equi_Text;
                    this.groupBox12.Text = Properties.Resources.Groupbox12_Text;
                    this.checkBox_tcp.Text = Properties.Resources.CheckboxTCP_Text;
                    this.groupBox4.Text = Properties.Resources.GroupBox4_Text;
                    this.groupBox9.Text = Properties.Resources.Groupbox9_Text;
                    this.groupBox10.Text = Properties.Resources.Groupbox10_Text;
                    this.label19.Text = Properties.Resources.Label19_Text;
                    this.gpb_wifi.Text = Properties.Resources.Gpb_Wifi;
                    this.checkBox_LocalDocument.Text = Properties.Resources.CheckboxLocalDcm_Text;
                    this.checkBox_RemoteDocument.Text = Properties.Resources.CheckboxRemoteDcm_Text;
                    this.label28.Text = Properties.Resources.Label28_Text;
                    this.btnStop.Text = Properties.Resources.BtnStop_Text;
                    this.checkBox_dip.Text = Properties.Resources.CheckboxDip_Text;
                    this.checkBox_SocketSendIP.Text = Properties.Resources.CheckboxSocketSendIP_Text;
                    this.btnRefreshComport.Text = Properties.Resources.BtnRefreshComport_Text;
                    this.ckbSnEnable.Text = Properties.Resources.ChkSNEnable_Text;
                    this.chkUse1Equ.Text = Properties.Resources.ChkUse1Equ;
                    this.chkUse2Equ.Text = Properties.Resources.ChkUse2Equ;
                    this.chkUse3Equ.Text = Properties.Resources.ChkUse3Equ;
                    this.chkUse4Equ.Text = Properties.Resources.ChkUse4Equ;
                    this.chkUse5Equ.Text = Properties.Resources.ChkUse5Equ;
                    this.chkUse6Equ.Text = Properties.Resources.ChkUse6Equ;
                    this.chkUse7Equ.Text = Properties.Resources.ChkUse7Equ;
                    this.chkUse8Equ.Text = Properties.Resources.ChkUse8Equ;
                    this.chkUseWeb.Text = Properties.Resources.ChkUseWeb_Text;
                    this.chkUseBarcode.Text = Properties.Resources.ChkUseBarcode_Text;
                    this.label180.Text = Properties.Resources.Label180_Text;
                    this.checkBox_bystation.Text = Properties.Resources.CheckboxByStation;
                    this.label93.Text = Properties.Resources.Label93_Text;
                    this.btn_ConnectMysqlTest.Text = Properties.Resources.Btn_Connect_Mysql_Text;
                    this.groupBox11.Text = Properties.Resources.GroupBox11_Text;
                    this.label100.Text = Properties.Resources.Label100_Text;
                    this.label22.Text = Properties.Resources.Label22_Text;
                    this.label92.Text = Properties.Resources.Label92_Text;
                    this.checkBox1.Text = Properties.Resources.Checkbox1_Text;
                    this.button_add.Text = Properties.Resources.ButtonAdd_Text;
                    this.btnClearSN.Text = Properties.Resources.BtnClearSN_Text;
                    this.label181.Text = Properties.Resources.Label181_Text;
                    this.ckb_userinfoSend.Text = Properties.Resources.CkbUserInforSend_Text;
                    this.checkBox_sendStr.Text = Properties.Resources.CheckBox_SendStr;
                    this.label20.Text = Properties.Resources.Label20_Text;
                    this.button_EditDocument.Text = Properties.Resources.ButtonEditDocument_Text;
                    this.button3.Text = Properties.Resources.Button3_Text;
                    this.button2.Text = Properties.Resources.Button2_Text;
                    this.checkBox_checkBC.Text = Properties.Resources.CheckboxCheckBC_Text;
                    this.label173.Text = Properties.Resources.Label173_Text;
                    this.button1.Text = Properties.Resources.Button1_Text;
                    this.label21.Text = Properties.Resources.Label21_Text;
                    this.btnClear.Text = Properties.Resources.BtnClear_Text;
                    this.btnOpenBarcode.Text = Properties.Resources.BtnOpenBarcode_Text;
                    this.btnCloseBarcode.Text = Properties.Resources.BtnCloseBarcode_Text;
                    break;

                case "Tiếng Việt":
                    ApplyChangeLanguage("vi");
                    this.label24.Text = Properties.Resources.Label24_Text;
                    this.label66.Text = Properties.Resources.Label66_Text;
                    this.label63.Text = Properties.Resources.Label63_Text;
                    this.label62.Text = Properties.Resources.Label62_Text;
                    this.label33.Text = Properties.Resources.Label33_Text;
                    this.label18.Text = Properties.Resources.Label18_Text;
                    this.label9.Text = Properties.Resources.Label9_Text;
                    this.label64.Text = Properties.Resources.Label64_Text;
                    this.label65.Text = Properties.Resources.Label65_Text;
                    this.label82.Text = Properties.Resources.Label82_Text;
                    this.label25.Text = Properties.Resources.Label25_Text;
                    this.label71.Text  = Properties.Resources.Label71_Text;
                    this.label68.Text = Properties.Resources.Label68_Text;
                    this.label67.Text = Properties.Resources.label67_Text;
                    this.label32.Text = Properties.Resources.Label32_Text;
                    this.label17.Text = Properties.Resources.Label17_text;
                    this.label10.Text = Properties.Resources.Label10_Text;
                    this.label69.Text = Properties.Resources.Label69_Text;
                    this.label70.Text = Properties.Resources.Label70_Text;
                    this.label83.Text = Properties.Resources.label83_Text;
                    this.label27.Text = Properties.Resources.Label27_Text;
                    this.label76.Text = Properties.Resources.Label76_Text;
                    this.label73.Text = Properties.Resources.Label73_Text;
                    this.label72.Text = Properties.Resources.Label72_Text;
                    this.label31.Text = Properties.Resources.Label31_Text;
                    this.label15.Text = Properties.Resources.Label15_Text;
                    this.label11.Text = Properties.Resources.Label11_Text;
                    this.label74.Text = Properties.Resources.Label74_Text;
                    this.label75.Text = Properties.Resources.Label75_Text;
                    this.label84.Text = Properties.Resources.Label84_text;
                    this.label26.Text = Properties.Resources.Label26_Text;
                    this.label81.Text = Properties.Resources.Label81_Text;
                    this.label78.Text = Properties.Resources.Label78_Text;
                    this.label77.Text = Properties.Resources.Label77_Text;
                    this.label30.Text = Properties.Resources.Label30_Text;
                    this.label14.Text = Properties.Resources.Label14_text;
                    this.label12.Text = Properties.Resources.Label12_Text;
                    this.label79.Text = Properties.Resources.Label79_Text;
                    this.label80.Text = Properties.Resources.Label80_Text;
                    this.label85.Text = Properties.Resources.Label85_Text;
                    this.label132.Text = Properties.Resources.Label132_Text;
                    this.label106.Text = Properties.Resources.Label106_Text;
                    this.label103.Text = Properties.Resources.Label103_Text;
                    this.label102.Text = Properties.Resources.Label102_Text;
                    this.label136.Text = Properties.Resources.Label136_Text;
                    this.label128.Text= Properties.Resources.Label128_Text;
                    this.label140.Text = Properties.Resources.Label140_Text;
                    this.label105.Text = Properties.Resources.Label105_Text;
                    this.label99.Text = Properties.Resources.Label99_Text;
                    this.label131.Text = Properties.Resources.Label131_text;
                    this.label112.Text = Properties.Resources.Label112_Text;
                    this.label109.Text = Properties.Resources.Label109_Text;
                    this.label108.Text = Properties.Resources.Label108_Text;
                    this.label135.Text = Properties.Resources.Label135_Text;
                    this.label127.Text = Properties.Resources.Label127_text;
                    this.label139.Text = Properties.Resources.Label139_Text;
                    this.label110.Text = Properties.Resources.Label110_Text;
                    this.label111.Text = Properties.Resources.Label111_Text;
                    this.label107.Text = Properties.Resources.Label107_Text;
                    this.label130.Text = Properties.Resources.Label130_Text;
                    this.label118.Text = Properties.Resources.Label118_Text;
                    this.label115.Text = Properties.Resources.Label115_Text;
                    this.label114.Text = Properties.Resources.Label114_Text;
                    this.label134.Text = Properties.Resources.Label134_Text;
                    this.label126.Text = Properties.Resources.Label126_Text;
                    this.label138.Text = Properties.Resources.Label138_Text;
                    this.label116.Text = Properties.Resources.Label116_Text;
                    this.label117.Text = Properties.Resources.Label117_Text;
                    this.label113.Text = Properties.Resources.Label113_Text;
                    this.label129.Text = Properties.Resources.Label129_Text;
                    this.label124.Text = Properties.Resources.Label124_Text;
                    this.label121.Text = Properties.Resources.Label121_Text;
                    this.label120.Text = Properties.Resources.Label120_Text;
                    this.label133.Text = Properties.Resources.Label133_Text;
                    this.label125.Text = Properties.Resources.Label125_Text;
                    this.label137.Text = Properties.Resources.Label137_Text;
                    this.label122.Text = Properties.Resources.Label122_Text;
                    this.label123.Text = Properties.Resources.Label123_Text;
                    this.label119.Text = Properties.Resources.Label119_Text;
                    this.label104.Text = Properties.Resources.Label104_Text;
                    this.label29.Text = Properties.Resources.Label29_Text;

                    this.label2.Text = Properties.Resources.Label2_Text;
                    this.label3.Text = Properties.Resources.Label3_Text;
                    this.label4.Text = Properties.Resources.Label4_Text;
                    this.label5.Text = Properties.Resources.Label5_Text;
                    this.label6.Text = Properties.Resources.Label6_Text;
                    this.label7.Text = Properties.Resources.Label7_Text;
                    this.label8.Text = Properties.Resources.Label8_Text;
                    this.label144.Text = Properties.Resources.Label144_Text;
                    this.label143.Text = Properties.Resources.Label143_Text;
                    this.label142.Text = Properties.Resources.Label142_Text;
                    this.label141.Text = Properties.Resources.Label141_Text;
                    this.label37.Text = Properties.Resources.Label37_Text;
                    this.label36.Text = Properties.Resources.Label36_Text;
                    this.label35.Text = Properties.Resources.Label5_Text;
                    this.label38.Text = Properties.Resources.Label35_Text;
                    this.label39.Text = Properties.Resources.Label39_Text;
                    this.label41.Text = Properties.Resources.Label41_Text;
                    this.label40.Text = Properties.Resources.Label40_Text;
                    this.label45.Text = Properties.Resources.Label45_Text;
                    this.label44.Text = Properties.Resources.Label44_Text;
                    this.label43.Text = Properties.Resources.Label43_Text;
                    this.label47.Text = Properties.Resources.Label47_Text;
                    this.label46.Text = Properties.Resources.Label46_Text;
                    this.label49.Text = Properties.Resources.Label49_Text;
                    this.label48.Text = Properties.Resources.Label48_Text;
                    this.label51.Text = Properties.Resources.Label51_Text;
                    this.label50.Text = Properties.Resources.Label50_Text;
                    this.label55.Text = Properties.Resources.Label55_Text;
                    this.label54.Text = Properties.Resources.Label54_Text;
                    this.label53.Text = Properties.Resources.Label53_Text;
                    this.label52.Text = Properties.Resources.Label52_Text;
                    this.label57.Text = Properties.Resources.Label57_Text;
                    this.label56.Text = Properties.Resources.Label56_Text;
                    this.label168.Text = Properties.Resources.Label168_Text;
                    this.label167.Text = Properties.Resources.Label167_Text;
                    this.label166.Text = Properties.Resources.Label166_Text;
                    this.label165.Text = Properties.Resources.Label165_Text;
                    this.label164.Text = Properties.Resources.Label164_Text;
                    this.label163.Text = Properties.Resources.Label163_Text;
                    this.label162.Text = Properties.Resources.Label162_Text;
                    this.label161.Text = Properties.Resources.Label161_Text;
                    this.label160.Text = Properties.Resources.Label160_Text;
                    this.label159.Text = Properties.Resources.Label159_Text;
                    this.label158.Text = Properties.Resources.Label158_Text;
                    this.label157.Text = Properties.Resources.Label157_Text;
                    this.label156.Text = Properties.Resources.Label156_Text;
                    this.label155.Text = Properties.Resources.Label155_Text;
                    this.label154.Text = Properties.Resources.Label154_Text;
                    this.label153.Text = Properties.Resources.Label153_Text;
                    this.label152.Text = Properties.Resources.Label152_Text;
                    this.label151.Text = Properties.Resources.Label151_Text;
                    this.label150.Text = Properties.Resources.Label150_Text;
                    this.label149.Text = Properties.Resources.Label149_Text;
                    this.label148.Text = Properties.Resources.Label148_Text;
                    this.label147.Text = Properties.Resources.Label147_Text;
                    this.label146.Text = Properties.Resources.Label146_Text;
                    this.label145.Text = Properties.Resources.Label145_Text;
                    this.label98.Text = Properties.Resources.Label98_Text;
                    this.label101.Text = Properties.Resources.Label101_Text;
                    this.label88.Text = Properties.Resources.Label88_Text;
                    this.label94.Text = Properties.Resources.Label94_Text;
                    this.label95.Text = Properties.Resources.Label95_Text;
                    this.label96.Text = Properties.Resources.Label96_Text;
                    this.label97.Text = Properties.Resources.Label97_Text;
                    this.label172.Text = Properties.Resources.Label172_Text;
                    this.label171.Text = Properties.Resources.Label171_Text;
                    this.label170.Text = Properties.Resources.Label170_Text;
                    this.label169.Text = Properties.Resources.Label169_Text;
                    this.label34.Text = Properties.Resources.Label34_Text;
                    this.label42.Text = Properties.Resources.Label42_Text;
                    this.btn1Equ.Text = Properties.Resources.Btn1Equi_Text;
                    this.btn2Equ.Text = Properties.Resources.Btn2Equi_Text;
                    this.btn3Equ.Text = Properties.Resources.Btn3Equi_Text;
                    this.btn4Equ.Text = Properties.Resources.Btn4Equi_Text;
                    this.btn5Equ.Text = Properties.Resources.Btn5Equi_Text;
                    this.btn6Equ.Text = Properties.Resources.Btn6Equi_Text;
                    this.btn7Equ.Text = Properties.Resources.Btn7Equi_Text;
                    this.btn8Equ.Text = Properties.Resources.Btn8Equi_Text;
                    this.groupBox12.Text = Properties.Resources.Groupbox12_Text;
                    this.checkBox_tcp.Text = Properties.Resources.CheckboxTCP_Text;
                    this.groupBox4.Text = Properties.Resources.GroupBox4_Text;
                    this.groupBox9.Text = Properties.Resources.Groupbox9_Text;
                    this.groupBox10.Text = Properties.Resources.Groupbox10_Text;
                    this.label19.Text = Properties.Resources.Label19_Text;
                    this.gpb_wifi.Text = Properties.Resources.Gpb_Wifi;
                    this.checkBox_LocalDocument.Text = Properties.Resources.CheckboxLocalDcm_Text;
                    this.checkBox_RemoteDocument.Text = Properties.Resources.CheckboxRemoteDcm_Text;
                    this.label28.Text = Properties.Resources.Label28_Text;
                    this.btnStop.Text = Properties.Resources.BtnStop_Text;
                    this.checkBox_dip.Text = Properties.Resources.CheckboxDip_Text;
                    this.checkBox_SocketSendIP.Text = Properties.Resources.CheckboxSocketSendIP_Text;
                    this.btnRefreshComport.Text = Properties.Resources.BtnRefreshComport_Text;
                    this.ckbSnEnable.Text = Properties.Resources.ChkSNEnable_Text;
                    this.chkUse1Equ.Text = Properties.Resources.ChkUse1Equ;
                    this.chkUse2Equ.Text = Properties.Resources.ChkUse2Equ;
                    this.chkUse3Equ.Text = Properties.Resources.ChkUse3Equ;
                    this.chkUse4Equ.Text = Properties.Resources.ChkUse4Equ;
                    this.chkUse5Equ.Text = Properties.Resources.ChkUse5Equ;
                    this.chkUse6Equ.Text = Properties.Resources.ChkUse6Equ;
                    this.chkUse7Equ.Text = Properties.Resources.ChkUse7Equ;
                    this.chkUse8Equ.Text = Properties.Resources.ChkUse8Equ;
                    this.chkUseWeb.Text = Properties.Resources.ChkUseWeb_Text;
                    this.chkUseBarcode.Text = Properties.Resources.ChkUseBarcode_Text;
                    this.label180.Text = Properties.Resources.Label180_Text;
                    this.checkBox_bystation.Text = Properties.Resources.CheckboxByStation;
                    this.label93.Text = Properties.Resources.Label93_Text;
                    this.btn_ConnectMysqlTest.Text = Properties.Resources.Btn_Connect_Mysql_Text;
                    this.groupBox11.Text = Properties.Resources.GroupBox11_Text;
                    this.label100.Text = Properties.Resources.Label100_Text;
                    this.label22.Text = Properties.Resources.Label22_Text;
                    this.label92.Text = Properties.Resources.Label92_Text;
                    this.checkBox1.Text = Properties.Resources.Checkbox1_Text;
                    this.button_add.Text = Properties.Resources.ButtonAdd_Text;
                    this.btnClearSN.Text = Properties.Resources.BtnClearSN_Text;
                    this.label181.Text = Properties.Resources.Label181_Text;
                    this.ckb_userinfoSend.Text = Properties.Resources.CkbUserInforSend_Text;
                    this.checkBox_sendStr.Text = Properties.Resources.CheckBox_SendStr;
                    this.label20.Text = Properties.Resources.Label20_Text;
                    this.button_EditDocument.Text = Properties.Resources.ButtonEditDocument_Text;
                    this.button3.Text = Properties.Resources.Button3_Text;
                    this.button2.Text = Properties.Resources.Button2_Text;
                    this.checkBox_checkBC.Text = Properties.Resources.CheckboxCheckBC_Text;
                    this.label173.Text = Properties.Resources.Label173_Text;
                    this.button1.Text = Properties.Resources.Button1_Text;
                    this.label21.Text = Properties.Resources.Label21_Text;
                    this.btnClear.Text = Properties.Resources.BtnClear_Text;
                    this.btnOpenBarcode.Text = Properties.Resources.BtnOpenBarcode_Text;
                    this.btnCloseBarcode.Text = Properties.Resources.BtnCloseBarcode_Text;
                    break;
            }

        }

        #endregion

        private void InitialCOM()
        {
            if (spBarcode == null)
                spBarcode = new SerialPort();
            spBarcode.StopBits = StopBits.One;
            spBarcode.DataBits = 8;
            spBarcode.Parity = Parity.None;
            spBarcode.BaudRate = 9600;
            spBarcode.DataReceived += spBarcode_DataReceived;
        }


        private void frmMain_Load(object sender, EventArgs e)
        {
            try
            {
                Console.InputEncoding = Encoding.UTF8;
                Console.OutputEncoding = Encoding.UTF8;
            }
            catch { }

            Debug.WriteStep(0, "LoadEvent");
            // 设置CPU处理优先级
            Process process = Process.GetCurrentProcess();
            process.PriorityClass = ProcessPriorityClass.High;

            Text = $"{Application.ProductName},Ver:{Application.ProductVersion}_[{openTime:yyyy-MM-dd HH:mm:ss}]_[{Process.GetCurrentProcess().WorkingSet64 / (1024.0 * 1024.0):F2} MB]";

            LogQueue.SetConsumerAction(info =>
            {
                try
                {
                    string path = Path.Combine(AllLogDir, DateTime.Now.ToString("yyyyMMdd") + ".log");
                    File.AppendAllText(path, info, Encoding.UTF8);
                }
                catch { }

            });
            LogQueue.StartConsuming();


            timer_gc.Start();
            CheckFolder();
            if (!File.Exists(IniFilePath))
            {
                createIniFile(IniFilePath);
            }
            IniFile.iniFilePathValue = IniFilePath;
            readIniValue(IniFilePath);
            LoadIniData();
            SetListView(listSN);
            InitSensorStatus();
            InitIOEquimentsInfo();
            LoadModelSize();
            InitialCOM();

            CtrlStop();

            keepAliveWatch.Reset();

            txtRights.BackColor = Color.FromArgb(1, 107, 146);
            txtRights.ForeColor = Color.White;

            UpdateLogoNameLocation();

            //WIFI相关
            if (!IsWifiAvailable())
            {
                gpb_wifi.Visible = false;
            }
            else
            {
                wifi.ConnectionStatusChanged += Wifi_ConnectionStatusChanged;
                wifi.GetAccessPoints().ForEach(item =>
                {
                    if (!string.IsNullOrWhiteSpace(item.Name) && !item.Name.Contains('?'))
                    {
                        cmbWifiList.Items.Add(item.Name);
                    }
                });
            }
            //参数需要放到下拉框赋值后加载,否则会被覆盖
            txbWifiName.Text = IniFile.IniReadValue(IniSection.SysConfig.ToString(), "WifiName", IniFilePath);
            txbWifiPassword.Text = IniFile.IniReadValue(IniSection.SysConfig.ToString(), "WifiPassword", IniFilePath);

            if (cmbWifiList.Items.Count > 0)
            {
                cmbWifiList.SelectedIndex = 0;
                if (string.IsNullOrWhiteSpace(txbWifiName.Text))
                {
                    txbWifiName.Text = cmbWifiList.Text;
                }
            }
            if (!IsWifiConnected(txbWifiName.Text))
            {
                ConnectToWifi(txbWifiName.Text, txbWifiPassword.Text);
            }
            //测试代码
            Debug.WriteStep(0, "Loading completed");
        }

        /// <summary>
        /// WIFI状态变更事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Wifi_ConnectionStatusChanged(object sender, WifiStatusEventArgs e)
        {
            try
            {
                if (e.NewStatus == WifiStatus.Disconnected)
                {
                    ShowMessageInternal(MessageType.Warning, richMsg, "WIFI断开");
                    Debug.WriteStep(180, "WIFI断开");
                    ConnectToWifi(txbWifiName.Text, txbWifiPassword.Text);
                }
                else
                {
                    ShowMessageInternal(MessageType.Success, richMsg, "WIFI已连接");
                    Debug.WriteStep(183, "WIFI已连接");
                }
            }
            catch (Exception ex)
            {
                ShowMessageInternal(MessageType.Error, richMsg, "WIFI状态监听异常: " + ex.Message);
                Debug.WriteStep(184, "WIFI状态监听异常: " + ex.Message);
            }
        }

        private void frmMain_Resize(object sender, EventArgs e)
        {
            UpdateLogoNameLocation();
        }

        /// <summary>
        /// 显示机种尺寸数据到列表
        /// </summary>
        /// <param name="dataGridView"></param>
        /// <param name="modelSizes"></param>
        private void showModelSizeDataGridView(DataGridView dataGridView, List<ModelSize> modelSizes)
        {
            if (dataGridView.InvokeRequired)
            {
                dataGridView.BeginInvoke(new MethodInvoker(() => showModelSizeDataGridView(dataGridView, modelSizes)));
                return;
            }
            dataGridView.TopLeftHeaderCell.Value = "編號";
            dataGridView.AutoGenerateColumns = false;
            dataGridView.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView.DataSource = modelSizes;
            if ((dataGridView.RowCount > row) && (dataGridView.ColumnCount > col))
                dataGridView.CurrentCell = dataGridView.Rows[row].Cells[col];

        }

        /// <summary>
        /// 加载本地机种尺寸数据
        /// </summary>
        /// <returns></returns>
        private List<ModelSize> LoadModelSizeData()
        {
            if (sizeDic == null)
            {
                sizeDic = new Dictionary<string, int>();
            }

            readModelSize(modelSizePath);
            List<ModelSize> list = new List<ModelSize>();
            foreach (KeyValuePair<string, int> pair in sizeDic)
            {
                ModelSize item = new ModelSize
                {
                    Name = pair.Key,
                    Size = pair.Value
                };
                list.Add(item);
            }
            return list;
        }

        /// <summary>
        /// 读取机种尺寸文件
        /// </summary>
        /// <param name="path"></param>
        private void readModelSize(string path)
        {
            if (File.Exists(path))
            {
                ReaderWriterLock locker = new ReaderWriterLock();
                locker.AcquireReaderLock(5 * 1000);
                string[] strArray = File.ReadAllLines(path);
                if (sizeDic == null)
                {
                    sizeDic = new Dictionary<string, int>();
                }
                else
                {
                    sizeDic.Clear();
                }
                locker.ReleaseReaderLock();
                for (int i = 0; i < strArray.Length; i++)
                {
                    int num2;
                    string[] separator = new string[] { "=" };
                    string[] strArray2 = strArray[i].Split(separator, StringSplitOptions.RemoveEmptyEntries);
                    if (((strArray2.Length >= 2) && !sizeDic.Keys.Contains<string>(strArray2[0])) && int.TryParse(strArray2[1], out num2))
                    {
                        sizeDic.Add(strArray2[0], num2);
                    }
                }
            }
        }

        private void Watcher_Changed(object sender, FileSystemEventArgs e)
        {
            Thread.Sleep(100);
            readModelSize(e.FullPath);
            List<ModelSize> modelSizes = LoadModelSizeData();
            LoadModelSize();
        }
        private void MoniterModelSize()
        {
            FileSystemWatcher watcher1 = new FileSystemWatcher(Application.StartupPath)
            {
                Filter = "modelSize.txt",
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size | NotifyFilters.FileName
            };
            watcher1.Changed += new FileSystemEventHandler(Watcher_Changed);
            watcher1.EnableRaisingEvents = true;
        }




        #region UI controller operation
        private void txtSN_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                string sn = txtSN.Text.Trim();
                txtSN.Text = sn + Other.Chr(13);
                txtSN.SelectAll();
            }
        }
        private void dataGridView_mdoelSize_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dataGridView_mdoelSize.Columns[2].DefaultCellStyle.NullValue = "删除";
        }
        /// <summary>
        /// 输入SN
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtSN_TextChanged(object sender, EventArgs e)
        {
            string sn = txtSN.Text;
            if (sn.Length >= 7)
            {
                sn = sn.Substring(0, 7);
                if (!string.IsNullOrEmpty(sn))
                {
                    b_IsGetBarcode = true;
                    txtSN.SelectAll();
                    AddSNList(sn, lstTempSN);
                    ShowMessageInternal(MessageType.Begin, richMsg, "SN:" + sn);
                    txtSN.Text = "";

                    ServiceTag stag = new ServiceTag();
                    stag.USN = sn;
                    stag.MODEL = "NA";
                    if (!ChangeString2Bool(UseWebService))
                    {
                        stag.STATION = "NA";
                        stag.MODEL = "NA";
                        stag.MODELFAMILY = "NA";
                        stag.CPNCOLOR = "NA";
                    }
                    else
                    {
                        //從SFCS獲取信息
                        GetInfoFromSFCS(WebService, ref stag);
                    }
                    stag.LINE = Line;
                    stag.DATETIME = DateTime.Now.ToString("yyyyMMddHHmmss");

                    if (stag != null)
                    {
                        ServiceTags.Add(stag);

                        UpdateSevTagInfo2Listview(listSN, stag);
                        RefreshWaitUse(ServiceTags, lstWaitUseSN);
                        //
                        DeliveryBarcode();
                    }
                }
            }

        }

        private void btnClearSN_Click(object sender, EventArgs e)
        {
            LastSN = "";
            noScanCount = 1;
            ServiceTags.Clear();
            lstWaitUseSN.Items.Clear();
            lstTempSN.Items.Clear();
        }

        /// <summary>
        /// 关闭事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnStop_Click(object sender, EventArgs e)
        {
            try
            {
                b_IschkPLCStatusRun = false;
                if (chkPLCStatus != null)
                {
                    chkPLCStatus.Abort();
                }
                if (axActPlc != null)
                {
                    ClosePLC();
                }
                CtrlStop();
                CloseScanner();
                if (Mysql != null && Mysql.State == ConnectionState.Open)
                {
                    Mysql.Close();
                    Mysql.Dispose();
                    Mysql = null;
                }
            }
            catch (Exception ex)
            {
                ShowMessageInternal(MessageType.Failure, richMsg, ex.ToString());
                SaveLog(LogType.SysLog, ex.ToString());
            }

        }


        /// <summary>
        /// 点击开始监控
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                //初始化三菱组件
                if (axActSupportMsg1 is null || axActPlc is null)
                {
                    InitAxAct();
                }

                keepAliveFlag = true;
                if (!CheckRunStatus())
                    return;
                if (!checkBox_dip.Checked)
                {
                    ShowMessageInternal(MessageType.Begin, richMsg, "未启用数据库分配IP,跳过数据库连接步骤");
                }
                else if (!CheckDatabaseConnection())
                {
                    ShowMessageInternal(MessageType.Failure, richMsg, "数据库连接失败");
                    return;
                }

                btnStart.Cursor = Cursors.WaitCursor;
                appRun = new Thread(new ThreadStart(apPStartRun))
                {
                    IsBackground = true
                };
                appRun.Start();

                btnStart.Cursor = Cursors.Default;
            }
            catch (Exception ex)
            {
                ShowMessageInternal(MessageType.Failure, richMsg, ex.ToString());
                SaveLog(LogType.SysLog, ex.ToString());
            }
        }

        private void lstTempSN_DoubleClick(object sender, EventArgs e)
        {

            try
            {
                string sn = lstTempSN.SelectedItem.ToString();
                sn = sn.Substring(sn.LastIndexOf(':') + 1, sn.Length - sn.LastIndexOf(':') - 1);
                Clipboard.SetText(sn);
            }
            catch (Exception)
            {
                //throw;
            }

        }

        private void btnRefreshComport_Click(object sender, EventArgs e)
        {
            GetSerialPort(cbComport);
        }

        private void btnOpenBarcode_Click(object sender, EventArgs e)
        {
            if (checkBox_tcp.Checked)
            {
                if (OpenScanner())
                {
                    btnOpenBarcode.Enabled = false;
                    btnCloseBarcode.Enabled = true;
                }
            }
            else if (chkUseBarcode.Checked)
            {
                if (OpenSerialPort(spBarcode, Comport))
                {

                    if (checkBox_sendStr.Checked)
                        OpenBarcode(spBarcode);
                    else
                        OpenBarcodeByDec(spBarcode);
                    btnOpenBarcode.Enabled = false;
                    btnCloseBarcode.Enabled = true;
                }
                else
                {
                    tabMain.SelectedTab = tabSetting;
                    cbComport.Focus();
                }

            }

        }

        private void btnCloseBarcode_Click(object sender, EventArgs e)
        {

            if (checkBox_tcp.Checked)
            {
                CloseScanner();
                btnOpenBarcode.Enabled = true;
                btnCloseBarcode.Enabled = false;
            }
            else if (chkUseBarcode.Checked)
            {
                if (spBarcode.IsOpen)
                {
                    if (checkBox_sendStr.Checked)
                        CloseBarcode(spBarcode);
                    else
                        CloseBarcodeByDec(spBarcode);
                    CloseSerialPort(spBarcode);
                    btnOpenBarcode.Enabled = true;
                    btnCloseBarcode.Enabled = false;
                }

            }

        }




        #endregion
        /// <summary>
        /// 扫码等待事件
        /// </summary>
        AutoResetEvent waitStart = new AutoResetEvent(false);
        /// <summary>
        /// 串口扫码数据接收
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void spBarcode_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (spBarcode.BytesToRead != 0)
            {
                Delay(50.0);
                string sn = spBarcode.ReadExisting().Trim();
                Debug.WriteStep(103, $"接收扫码数据'{sn}'");
                spBarcode.DiscardInBuffer();
                int num = CheckBarcode1(BarLength, sn);
                if (num == 1)
                {
                    iScanOK_TotalTest++;
                    ShowRatioValue(txtScan, iScanTotal, iScanOK_TotalTest);
                    ShowMessageInternal(MessageType.Success, richMsg, "Barocode:" + sn);
                    SaveLog(LogType.SysLog, "Barocode:" + sn);
                    ChangeColor(txtBarocdeStatus);
                    Delay(150.0);
                    if (!string.IsNullOrEmpty(sn))
                    {
                        b_IsGetBarcode = true;
                        AddSNList(sn, lstTempSN);
                        ShowMessageInternal(MessageType.Begin, richMsg, "SN:" + sn);
                        ServiceTag stag = new ServiceTag
                        {
                            USN = sn
                        };
                        if (!ChangeString2Bool(UseWebService))
                        {
                            Debug.WriteStep(106, $"扫码重复'{sn}'");
                            stag.STATION = "NA";
                            stag.MODEL = "NA";
                            stag.MODELFAMILY = "NA";
                            stag.CPNCOLOR = "NA";
                        }
                        else
                        {
                            GetInfoFromSFCS(WebService, ref stag);
                        }
                        stag.LINE = Line;
                        stag.DATETIME = DateTime.Now.ToString("yyyyMMddHHmmss");
                        if (stag != null)
                        {
                            showText(textBox_model, stag.MODEL);
                            ServiceTags.Add(stag);
                            if (ServiceTags.Count > SNMaxCached)
                            {
                                int num2 = ServiceTags.Count - SNMaxCached;
                                for (int i = 0; i < num2; i++)
                                {
                                    string uSN = ServiceTags.ElementAtOrDefault(0).USN;
                                    ServiceTags.RemoveAt(0);
                                    removeFromListView(listSN, uSN);

                                    object[] objArray1 = new object[] { "SN緩存數量大於設定值:", SNMaxCached, ",移除", uSN };
                                    string msg = string.Concat(objArray1);
                                    showTextList(richMsg, msg);
                                    SaveLog(LogType.SysLog, msg);
                                }
                            }
                            UpdateSevTagInfo2Listview(listSN, stag);
                            RefreshWaitUse(ServiceTags, lstWaitUseSN);
                        }
                    }
                }
                else if (num == 0)
                {
                    Debug.WriteStep(104, $"条码长度不符'{sn}'");
                    b_IsGetBarcode = false;
                    ShowMessageInternal(MessageType.Warning, richMsg, string.Concat(new object[] { sn, "的長度不符合", BarLength, "位,不滿足條碼要求." }));
                    SaveLog(LogType.SysLog, string.Concat(new object[] { sn, "的長度不符合", BarLength, "位,不滿足條碼要求." }));
                }
                else
                {
                    Debug.WriteStep(105, $"扫码重复'{sn}'");
                    b_IsGetBarcode = true;
                    showTextList(richMsg, sn + "扫码重复");
                    SaveLog(LogType.SysLog, sn + "扫码重复");
                }
                waitStart.Set();
            }

        }


        private void ChangeColor(TextBox box)
        {
            if (box.InvokeRequired)
            {
                box.BeginInvoke(new MethodInvoker(() => ChangeColor(box)));
                return;
            }
            box.BackColor = Color.LimeGreen;
            box.BackColor = Color.Yellow;
        }


        /// <summary>
        /// 顯示比例
        /// </summary>
        /// <param name="textbox">顯示的文本框</param>
        /// <param name="denominator">分母</param>
        /// <param name="member">分子</param>
        private void ShowRatioValue(TextBox textbox, int denominator, int member)
        {
            member = member < denominator ? member : denominator;

            double result = (double)member / denominator;
            if (textbox.InvokeRequired)
            {
                textbox.BeginInvoke(new MethodInvoker(() => ShowRatioValue(textbox, denominator, member)));
                return;
            }
            if (denominator == 0 && member == 0)
            {
                textbox.BackColor = Color.White;
                textbox.ForeColor = Color.Black;
                textbox.Text = "0/0=100%";
                return;
            }

            if (result >= 0.95)
            {
                textbox.BackColor = Color.LimeGreen;
                textbox.ForeColor = Color.Black;
            }
            else if (result > 0.80)
            {
                textbox.BackColor = Color.Yellow;
                textbox.ForeColor = Color.Black;
            }
            else
            {
                textbox.BackColor = Color.Red;
                textbox.ForeColor = Color.White;
            }

            textbox.Text = member.ToString() + "/" + denominator.ToString() + "=" + result.ToString("P1");

        }

        #region Mysql

        /// <summary>
        /// 判斷數據庫是能否連接成功
        /// </summary>
        /// <returns></returns>
        private bool CheckDatabaseConnection()
        {
            ShowMessageInternal(MessageType.Begin, richMsg, "检查数据库状态...");
            if (Mysql is null)
            {
                Mysql = new MySqlConnection(ConnStr);
            }
            if (Mysql.State != ConnectionState.Open)
            {
                Mysql.Open();
            }
            return Mysql.State == ConnectionState.Open;
        }

        /// <summary>
        /// 重连数据库
        /// </summary>
        /// <returns></returns>
        private bool ReConnectDatabase()
        {
            Debug.WriteStep(173, $"执行数据库重连动作");
            if (Mysql != null)
            {
                Mysql.Close();
                Mysql.Dispose();
            }
            Mysql = new MySqlConnection(ConnStr);
            Mysql.Open();
            Debug.WriteStep(174, $"数据库重连动作执行完成,当前状态 '{Mysql.State}'");
            return Mysql.State == ConnectionState.Open;
        }
        /// <summary>
        /// 重新将数据写入数据库
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="ex"></param>
        /// <param name="isRecord"></param>
        /// <returns></returns>
        private bool ReWriteDatabase(string sql, out string ex, bool isRecord = false)
        {
            ex = string.Empty;
            try
            {
                ReConnectDatabase();
                MySqlCommand cmd = new MySqlCommand(sql, Mysql);
                cmd.CommandTimeout = 5000;
                int result = cmd.ExecuteNonQuery();
                bool ret = result > 0;
                if (isRecord)
                {
                    Debug.WriteStep(175, ret ? "二次写入数据库成功" : "二次写入数据库失败");
                }
                return ret;
            }
            catch (Exception e)
            {
                ex = e.Message;
                if (isRecord)
                {
                    Debug.WriteStep(176, $"二次写入数据库异常 '{ex}");
                }
                return false;
            }
        }
        /// <summary>
        /// 插入数据到数据库
        /// </summary>
        /// <param name="connstr"></param>
        /// <param name="sql"></param>
        /// <param name="isRecord">是否记录</param>
        /// <returns></returns>
        public bool InsertDate2Database(string sql, out string ex, bool isRecord = false)
        {
            ex = string.Empty;
            try
            {
                if (Mysql is null)
                {
                    Mysql = new MySqlConnection(ConnStr);
                }
                if (Mysql.State != ConnectionState.Open)
                {
                    Debug.WriteStep(172, $"数据库状态错误 '{Mysql.State}'");
                    if (!ReConnectDatabase())
                    {
                        if (isRecord)
                        {
                            Debug.WriteStep(125, $"跳过数据写入数据库,数据库状态错误 '{Mysql.State}'");
                        }
                        return false;
                    }
                }
                MySqlCommand cmd = new MySqlCommand(sql, Mysql);
                cmd.CommandTimeout = 5000;
                int result = cmd.ExecuteNonQuery();
                Debug.WriteStep(170, string.Format("{0} => [{1}]", sql.Replace(Environment.NewLine, " "), result));
                bool ret = result > 0;
                if (isRecord)
                {
                    Debug.WriteStep(126, ret ? "写入数据库成功" : "写入数据库失败");
                }
                return ret;
            }
            catch (Exception e)
            {
                ex = e.Message;
                if (isRecord)
                {
                    Debug.WriteStep(127, $"数据写入数据库异常 '{ex}");
                }
                return ReWriteDatabase(sql, out ex, isRecord);
            }
        }

        /// <summary>
        /// 分配IP到(数据库 | 待测电脑)
        /// </summary>
        private void AllocationIP()
        {
            string info = string.Empty;
            Debug.WriteStep(124, "准备分配设备IP");
            if (ServiceTags.Count > 0)
            {
                STAG_IN_USE = ServiceTags[0];
                if (STAG_IN_USE != null)
                {
                    if (string.IsNullOrWhiteSpace(STAG_IN_USE.USN))
                    {
                        info = "跳过设备IP分配,SN数据为空";
                        Debug.WriteStep(125, info);
                        ShowMessageInternal(MessageType.Warning, richMsg, info);
                        return;
                    }
                    if (!STAG_IN_USE.USN.StartsWith("NA"))
                    {
                        string result = string.Empty;
                        string equipmentIP = GetIPByStationNO(STAG_IN_USE.STATION);
                        //分配IP到被测电脑
                        if (checkBox_SocketSendIP.Checked && ipIsOK)
                        {
                            if (string.IsNullOrWhiteSpace(STAG_IN_USE.ComputerUnderTestIP))
                            {
                                info = "跳过分配IP到待测电脑,原因:未获取到待测电脑IP信息";
                                Debug.WriteStep(193, info);
                                ShowMessageInternal(MessageType.Warning, richMsg, info);
                            }
                            else
                            {
                                info = string.Format("准备将设备IP '{0}' 发送到待测电脑 '{1}' -> [{2}]", equipmentIP, STAG_IN_USE.USN, STAG_IN_USE.ComputerUnderTestIP);
                                Debug.WriteStep(191, info);
                                ShowMessageInternal(MessageType.Begin, richMsg, info);
                                string read = IniFile.IniReadValue(IniSection.SysConfig.ToString(), "SocketReTryCount", IniFilePath).Trim();
                                string re_port = IniFile.IniReadValue(IniSection.SysConfig.ToString(), "SocketPort", IniFilePath).Trim();
                                int retry = 1, port = 11100;
                                //读取重试次数
                                if (string.IsNullOrWhiteSpace(read))
                                {
                                    IniFile.IniWriteValue(IniSection.SysConfig.ToString(), "SocketReTryCount", retry.ToString(), IniFilePath);
                                }
                                else
                                {
                                    if (!int.TryParse(read, out retry))
                                    {
                                        IniFile.IniWriteValue(IniSection.SysConfig.ToString(), "SocketReTryCount", retry.ToString(), IniFilePath);
                                    }
                                }
                                //读取socket端口
                                if (string.IsNullOrWhiteSpace(re_port))
                                {
                                    IniFile.IniWriteValue(IniSection.SysConfig.ToString(), "SocketPort", port.ToString(), IniFilePath);
                                }
                                else
                                {
                                    if (!int.TryParse(re_port, out port))
                                    {
                                        IniFile.IniWriteValue(IniSection.SysConfig.ToString(), "SocketPort", port.ToString(), IniFilePath);
                                    }
                                }
                                SendIpToServer(equipmentIP, STAG_IN_USE.ComputerUnderTestIP, port, retry);
                            }
                        }
                        //分配IP到数据库
                        if (checkBox_dip.Checked)
                        {
                            Debug.WriteStep(192, string.Format("准备将设备IP '{0}' 分配到数据库", equipmentIP));
                            string sql = "replace into list() values('" + STAG_IN_USE.USN + "IO" + "','" + STAG_IN_USE.STATION + "','" + equipmentIP + "','" + STAG_IN_USE.LINE + "','" + STAG_IN_USE.DATETIME + "')";
                            Thread main = Thread.CurrentThread;
                            ThreadPool.QueueUserWorkItem((o) =>
                            {
                                Thread curr = Thread.CurrentThread;
                                if (main == curr)
                                {
                                    return;
                                }
                                Debug.WriteStep(131, $"将SN写入数据库 '{STAG_IN_USE.USN}'");
                                if (InsertDate2Database(sql, out result, true))
                                {
                                    ShowMessageInternal(MessageType.Begin, richMsg, "將" + STAG_IN_USE.STATION + "號機條碼寫入數據庫成功," + STAG_IN_USE.USN + "-" + STAG_IN_USE.MODEL);
                                    SaveLog(LogType.SysLog, "將" + STAG_IN_USE.STATION + "號機條碼寫入數據庫成功," + STAG_IN_USE.USN + "-" + STAG_IN_USE.MODEL);
                                    UpdateSevTagInfo2Listview(listSN, STAG_IN_USE.USN, STAG_IN_USE.STATION);
                                }
                                else
                                {
                                    ShowMessageInternal(MessageType.Error, richMsg, "將" + STAG_IN_USE.STATION + "號機條碼寫入數據庫失敗," + STAG_IN_USE.USN + "-" + STAG_IN_USE.MODEL);
                                    ShowMessageInternal(MessageType.Error, richMsg, "失敗原因:" + result);
                                    SaveLog(LogType.SysLog, "將" + STAG_IN_USE.STATION + "號機條碼寫入數據庫失敗," + STAG_IN_USE.USN + "-" + STAG_IN_USE.MODEL);
                                    SaveLog(LogType.SysLog, "失敗原因:" + result);
                                }
                            });
                        }
                    }
                    else
                    {
                        ShowMessageInternal(MessageType.Begin, richMsg, "分配未掃上條碼的占位用符號:" + STAG_IN_USE.USN + " -> " + STAG_IN_USE.STATION);
                        SaveLog(LogType.SysLog, "分配未掃上條碼的占位用符號:" + STAG_IN_USE.USN + " -> " + STAG_IN_USE.STATION);
                    }
                    ServiceTags.RemoveAt(0);
                    RefreshWaitUse(ServiceTags, lstWaitUseSN);
                    ShowMessageInternal(MessageType.Begin, richMsg, "釋放條碼");
                }
                else
                {
                    ShowMessageInternal(MessageType.Error, richMsg, "沒有可供分配的條碼寫入數據庫.");
                    SaveLog(LogType.SysLog, "沒有可供分配的條碼寫入數據庫.");
                    Debug.WriteStep(128, "沒有可供分配的条码写入数据库");
                }
            }
            else
            {
                Debug.WriteStep(125, "跳过数据写入数据库,数据为空");
            }
        }

        /// <summary>
        /// 备份数据库数据
        /// </summary>
        /// <param name="st"></param>
        /// <param name="stationNo"></param>
        private void CopyToHistory(string st, string stationNo)
        {
            string str;
            string[] textArray1 = new string[] { "insert into list_history(sn,station,ip,line,time) (select sn,station,ip,line,dtime from list where sn = '", st, "' and station = '", stationNo, "')" };
            if (InsertDate2Database(string.Concat(textArray1), out str))
            {
                showTextList(richMsg, stationNo + "#机测试结束，备份相关数据");
                SaveLog(LogType.SysLog, stationNo + "#机测试结束，备份相关数据");
            }
            else
            {
                str = $"备份{stationNo}#数据失败({str}),SN={st}";
                ShowMessageInternal(MessageType.Error, richMsg, str);
                SaveLog(LogType.SysLog, str);
            }
        }


        /// <summary>
        /// 删除测试完成的数据
        /// </summary>
        /// <param name="st"></param>
        /// <param name="stationNo"></param>
        private void DeleteCompletedStagFromDB(string st, string stationNo)
        {
            string str;
            string[] textArray1 = new string[] { "delete from list where  station = '", stationNo, "' and line = '", Line, "'" };
            if (InsertDate2Database(string.Concat(textArray1), out str))
            {
                showTextList(richMsg, stationNo + "#机测试结束，清除分配的相关数据");
                SaveLog(LogType.SysLog, stationNo + "#机测试结束，清除分配的相关数据");
            }
            else
            {
                str = $"删除{stationNo}#数据失败({str}),SN={st}";
                ShowMessageInternal(MessageType.Error, richMsg, str);
                SaveLog(LogType.SysLog, str);
            }
        }


        /// <summary>
        /// 获取指定设备IP
        /// </summary>
        /// <param name="station">设备编号</param>
        /// <returns></returns>
        private string GetIPByStationNO(string station)
        {
            string ip = string.Empty;
            switch (station)
            {
                case "1":
                    ip = Equ1stIP;
                    break;
                case "2":
                    ip = Equ2ndIP;
                    break;
                case "3":
                    ip = Equ3rdIP;
                    break;
                case "4":
                    ip = Equ4thIP;
                    break;
                case "5":
                    ip = Equ5stIP;
                    break;
                case "6":
                    ip = Equ6ndIP;
                    break;
                case "7":
                    ip = Equ7rdIP;
                    break;
                case "8":
                    ip = Equ8thIP;
                    break;
                default:
                    break;
            }
            return ip;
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
                ShowMessageInternal(MessageType.Warning, richMsg, $"机种颜色匹配: 机种Color为空 '{color}'");
                return atsTemplateName;
            }
            if (!File.Exists(modelColorPath))
            {
                File.WriteAllText(modelColorPath, "Template,Color,ModelName,\r\n");
            }
            string par = IniFile.IniReadValue(IniSection.SysConfig.ToString(), "ColorTemplate", IniFilePath);
            if (string.IsNullOrWhiteSpace(par))
            {
                par = "False";
            }
            bool re = bool.TryParse(par, out bool cb);
            // 数据没有转换成功或者数据转换成功但是数据是False则返回原模板名称
            if (!re)
            {
                ShowMessageInternal(MessageType.Begin, richMsg, $"机种模板颜色未进行匹配 (re={re} cb={cb}) -> {atsTemplateName}");
                return atsTemplateName;
            }
            if (re && !cb)
            {
                ShowMessageInternal(MessageType.Begin, richMsg, $"未开启模板颜色匹配功能,跳过颜色匹配");
                return atsTemplateName;
            }
            string[] allLines = File.ReadAllLines(modelColorPath);
            ShowMessageInternal(MessageType.Begin, richMsg,
            $"ModelColorTemplate Info:\r\n" +
            $"atsTemplateName:{atsTemplateName}\r\n" +
            $"color:{color}");
            // 如果颜色文档中存在指定信息,则返回对应的模板
            foreach (var line in allLines)
            {
                string[] items = line.Split(',');
                // 判断当前行包含颜色以及机种模板名称
                if (items.Contains(color) && items.Contains(atsTemplateName))
                {
                    string result = items.First();
                    ShowMessageInternal(MessageType.Success, richMsg, $"{Properties.Resources.Convert_ModelColor_Success} {atsTemplateName} -> {result}");
                    return result;
                }
                else
                {
                    ShowMessageInternal(MessageType.Begin, richMsg, $"Mismatching:{line}");
                }
            }
            ShowMessageInternal(MessageType.Begin, richMsg, $"{Properties.Resources.Convert_ModelColor_Success} -> {atsTemplateName}");
            return atsTemplateName;
        }

        private string ModelTypeSPTemplate(string typeSP, string atsTemplateName)
        {
            Debug.WriteStep(1232, "Model TypeSP Check");
            if (string.IsNullOrWhiteSpace(typeSP))
            {
                ShowMessageInternal(MessageType.Warning, richMsg, $"TypeSP was empty.'{typeSP}'");
                return atsTemplateName;
            }
            if (!File.Exists(ModelTypeSPPath))
            {
                File.WriteAllText(ModelTypeSPPath, "Template,TypeSP,ModelName,\r\n");
            }
            string par = IniFile.IniReadValue(IniSection.SysConfig.ToString(), "TypeSPTemplate", IniFilePath);
            if (string.IsNullOrWhiteSpace(par))
            {
                par = "False";
            }
            bool re = bool.TryParse(par, out bool cb);
            // 数据没有转换成功或者数据转换成功但是数据是False则返回原模板名称
            if (!re)
            {
                ShowMessageInternal(MessageType.Begin, richMsg, $"Can not find TypeSPTemplate (re={re} cb={cb}) -> {atsTemplateName}");
                return atsTemplateName;
            }
            if (re && !cb)
            {
                ShowMessageInternal(MessageType.Begin, richMsg, $"TypeSPTemplate was turn off.");
                return atsTemplateName;
            }
            string[] allLines = File.ReadAllLines(ModelTypeSPPath);
            ShowMessageInternal(MessageType.Begin, richMsg,
            $"ModelTypeSPTemplate Info:\r\n" +
            $"atsTemplateName:{atsTemplateName}\r\n" +
            $"TypeSP:{typeSP}");
            // 如果颜色文档中存在指定信息,则返回对应的模板
            foreach (var line in allLines)
            {
                string[] items = line.Split(',');
                // 判断当前行包含颜色以及机种模板名称
                if (items.Contains(typeSP) && items.Contains(atsTemplateName))
                {
                    string result = items.First();
                    ShowMessageInternal(MessageType.Success, richMsg, $"Convert astTemplate sucessfully {atsTemplateName} -> {result}");
                    return result;
                }
                else
                {
                    ShowMessageInternal(MessageType.Begin, richMsg, $"Mismatching:{line}");
                }
            }
            ShowMessageInternal(MessageType.Begin, richMsg, $"Convert astTemplate sucessfully -> {atsTemplateName}");
            return atsTemplateName;
        }


        /// <summary>
        /// 發送機種信息到指定的測試設備
        /// </summary>
        private void WriteModel()
        {
            Debug.WriteStep(121, "写入机种名称到设备");
            // 匹配机种模板颜色
            string atsTemplateNameByColor = ModelColorTemplate(STAG_IN_USE.CPNCOLOR, STAG_IN_USE.MODEL);
            string atsTemplateName = ModelTypeSPTemplate(STAG_IN_USE.TypeSP, atsTemplateNameByColor);
            int station = Convert.ToInt16(STAG_IN_USE.STATION);
            if (string.IsNullOrEmpty(atsTemplateName) || atsTemplateName == "NA")
            {
                Debug.WriteStep(122, "跳过写入机种名称到设备,数据为空");
                return;
            }
            string[] names = new string[] { };
            //启用远程文档进行匹配
            if (IsEnableRemoteDoc && RemoteDocIsSuccessfully)
            {
                //兼容不同换行符
                names = remoteModelData.ModelName.Replace("\r\n", "@").Replace("\n", "@").Split('@');
                ShowMessageInternal(MessageType.Begin, richMsg, $"机种匹配模式[远程文档] -> '{names.Length}'");
            }
            else if (File.Exists(modelNamePath))
            {
                names = File.ReadAllLines(modelNamePath);
                ShowMessageInternal(MessageType.Begin, richMsg, $"机种匹配模式[本地文档] -> '{names.Length}'");
            }
            else
            {
                Debug.WriteStep(175, "未匹配机种文档,直接使用机种名");
            }
            foreach (var item in names)
            {
                if (item.Contains(atsTemplateName))
                {
                    string[] templates = item.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);
                    if (templates.Contains(atsTemplateName))
                    {
                        atsTemplateName = templates.First();
                        showTextList(richMsg, item + "------>" + atsTemplateName);
                        SaveLog(LogType.SysLog, item + "------>" + atsTemplateName);
                        break;
                    }
                }
            }

            foreach (IOEquipment io in IOEuqiments)
            {
                if (io.StationNo == station)
                {
                    try
                    {
                        File.WriteAllText(io.NetDisk + @"\Product.txt", atsTemplateName);
                        string text = "Write '" + STAG_IN_USE.USN + "-" + atsTemplateName + "' to " + station + " is sucess";
                        ShowMessageInternal(MessageType.Success, richMsg, text);
                        SaveLog(LogType.SysLog, text);
                        Debug.WriteStep(123, text);
                        break;
                    }
                    catch (Exception e)
                    {
                        string text = "Write '" + STAG_IN_USE.USN + "-" + atsTemplateName + "' to " + station + " is failed, " + e.ToString();
                        ShowMessageInternal(MessageType.Error, richMsg, text);
                        SaveLog(LogType.SysLog, text);
                        Debug.WriteStep(124, text);
                        return;
                    }
                }
            }
        }


        /// <summary>
        /// 發送機種信息到所有的測試設備
        /// </summary>
        private void WriteModelAll()
        {
            Debug.WriteStep(117, "写入机种名称到所有设备");
            int count = ServiceTags.Count;
            if (count > 0)
            {
                STAG_IN_USE = new ServiceTag();
                if (count > 1)
                {
                    STAG_IN_USE = ServiceTags[count - 1];
                }
                else
                {
                    STAG_IN_USE = ServiceTags[0];
                }
                // 匹配机种模板颜色
                string atsTemplateNameByColor = ModelColorTemplate(STAG_IN_USE.CPNCOLOR, STAG_IN_USE.MODEL);
                string atsTemplateName = ModelTypeSPTemplate(STAG_IN_USE.TypeSP, atsTemplateNameByColor);
                if (string.IsNullOrEmpty(atsTemplateName) || atsTemplateName == "NA")
                {
                    Debug.WriteStep(121, "跳过写入机种名称到所有设备,机种名称为空");
                    return;
                }
                string[] names = new string[] { };
                //启用远程文档进行匹配
                if (IsEnableRemoteDoc)
                {
                    //兼容不同换行符
                    names = remoteModelData.ModelName.Replace("\r\n", "@").Replace("\n", "@").Split('@');
                    string show = RemoteDocIsSuccessfully ? "远程" : "本地";
                    ShowMessageInternal(MessageType.Begin, richMsg, $"机种匹配模式[{show}文档] -> '{names.Length}'");
                }
                else if (File.Exists(modelNamePath))
                {
                    names = File.ReadAllLines(modelNamePath);
                    ShowMessageInternal(MessageType.Begin, richMsg, $"机种匹配模式[本地文档] -> '{names.Length}'");
                }
                else
                {
                    Debug.WriteStep(176, "未匹配机种文档,直接使用机种名");
                }
                foreach (var item in names)
                {
                    if (item.Contains(atsTemplateName))
                    {
                        string[] templates = item.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);
                        if (templates.Contains(atsTemplateName))
                        {
                            atsTemplateName = templates.First();
                            showTextList(richMsg, item + "------>" + atsTemplateName);
                            SaveLog(LogType.SysLog, item + "------>" + atsTemplateName);
                            break;
                        }
                    }
                }
                int station = Convert.ToInt16(STAG_IN_USE.STATION);
                foreach (IOEquipment io in IOEuqiments)
                {
                    if (io.StationNo == 1 && (_1stWantS || !_ss1bool))
                        continue;
                    if (io.StationNo == 2 && (_2stWantS || !_ss2bool))
                        continue;
                    if (io.StationNo == 3 && (_3stWantS || !_ss3bool))
                        continue;
                    if (io.StationNo == 4 && (_4stWantS || !_ss4bool))
                        continue;
                    if (io.StationNo == 5 && (_5stWantS || !_ss5bool))
                        continue;
                    if (io.StationNo == 6 && (_6stWantS || !_ss6bool))
                        continue;
                    if (io.StationNo == 7 && (_7stWantS || !_ss7bool))
                        continue;
                    if (io.StationNo == 8 && (_8stWantS || !_ss8bool))
                        continue;
                    try
                    {
                        File.WriteAllText(io.NetDisk + @"\Product.txt", atsTemplateName);
                        string text = "Write '" + STAG_IN_USE.USN + "-" + atsTemplateName + "' to " + io.StationNo + " is sucess";
                        ShowMessageInternal(MessageType.Success, richMsg, text);
                        SaveLog(LogType.SysLog, text);
                        Debug.WriteStep(119, $"写入机种名称 '{atsTemplateName}' 到 {io.StationNo}#设备成功");
                    }
                    catch (Exception e)
                    {
                        string text = "Write '" + STAG_IN_USE.USN + "-" + atsTemplateName + "' to " + io.StationNo + " is failed, " + e.Message;
                        ShowMessageInternal(MessageType.Failure, richMsg, text);
                        SaveLog(LogType.SysLog, text);
                        Debug.WriteStep(120, $"写入机种名称 '{atsTemplateName}' 到 {io.StationNo}#设备失败");
                        continue;
                    }
                }
            }
            else
            {
                Debug.WriteStep(118, "跳过写入机种名称到所有设备,数据为空");
            }
        }
        #endregion

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(Properties.Resources.Close_Form_Title, Properties.Resources.Close_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
            else
            {
                btnStop_Click(sender, e);
                timer_gc.Stop();
                Environment.Exit(0);
            }
        }

        /// <summary>
        /// 检测条码内容
        /// </summary>
        /// <param name="barlength">长度</param>
        /// <param name="bar">内容</param>
        /// <returns></returns>
        private int CheckBarcode1(int barlength, string bar)
        {
            //长度不正确
            if (bar.Length != (checkBox_checkBC.Checked ? barlength + 2 : barlength))
            {
                return 0;
            }
            if (bar != LastSN)
            {
                LastSN = bar;
                if (checkBox_checkBC.Checked)
                {
                    //是IO后缀SN
                    if (bar.ToUpper().EndsWith("IO"))
                    {
                        return 1;
                    }
                    return -2;
                }
                return 1;
            }
            return -1;
        }


        /// <summary>
        /// 点击添加机种尺寸
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_add_Click(object sender, EventArgs e)
        {
            string str = textBox_model.Text.Trim();
            if (string.IsNullOrEmpty(str))
            {
                MessageBox.Show("機種不能為空", "消息", MessageBoxButtons.OK);
            }
            else
            {
                if (!int.TryParse(textBox_size.Text, out int num))
                {
                    MessageBox.Show("尺寸數據格式不對,尺寸為數字類型", "消息", MessageBoxButtons.OK);
                }
                else
                {
                    if (sizeDic == null)
                    {
                        sizeDic = new Dictionary<string, int>();
                    }
                    if (sizeDic.ContainsKey(str))
                    {
                        MessageBox.Show("機種已經存在,不能重複添加", "消息", MessageBoxButtons.OK);
                    }
                    else
                    {
                        sizeDic.Add(str, num);
                        SaveModelSize(modelSizePath);
                    }
                }
            }
        }

        /// <summary>
        /// 保存机种尺寸到文件
        /// </summary>
        /// <param name="path"></param>
        private void SaveModelSize(string path)
        {
            if ((sizeDic != null) && (sizeDic.Count != 0))
            {
                string[] contents = new string[sizeDic.Count];
                int index = 0;
                foreach (KeyValuePair<string, int> pair in sizeDic)
                {
                    contents[index] = pair.Key + "=" + pair.Value;
                    index++;
                }
                File.WriteAllLines(path, contents);
            }
            else
                File.WriteAllText(path, string.Empty);
        }

        private void removeFromListView(ListView listSN, string svtag)
        {
            if (listSN.InvokeRequired)
            {
                listSN.BeginInvoke(new MethodInvoker(() => removeFromListView(listSN, svtag)));
                return;
            }
            listSN.Items.RemoveByKey(svtag);

        }

        private void WriteModelAndSN(ServiceTag tag)
        {
            File.WriteAllText(PathName, tag.MODEL + "," + tag.USN + "," + tag.STATION);
        }

        /// <summary>
        /// 发送信号让手臂将机台直接抓到流水线
        /// </summary>
        private void Write20()
        {
            Debug.WriteStep(113, "写入20抓走");
            for (int i = 0; i < 3; ++i)
            {
                if (WritePLC(URchange, 20))
                {
                    ShowMessageInternal(MessageType.Warning, richMsg, "写入20抓走");
                    SaveLog(LogType.SysLog, "写入20抓走");
                    break;
                }
                else
                {
                    ShowMessageInternal(MessageType.Error, richMsg, "写入20失败");
                    SaveLog(LogType.SysLog, "写入20失败");
                }

            }


        }


        /// <summary>
        /// 写入机种尺寸到PLC,手臂接收后抓取机台
        /// </summary>
        private void WriteModelSize()
        {
            Debug.WriteStep(114, "准备写入机种尺寸到PLC");
            if ((sizeDic == null) || (ServiceTags.Count<ServiceTag>() == 0))
            {
                Debug.WriteStep(115, "退出写入机种尺寸到PLC,找不到数据");
                ShowMessageInternal(MessageType.Warning, richMsg, "sizeDic==null || ServiceTags.Count == 0");
                SaveLog(LogType.SysLog, "sizeDic==null || ServiceTags.Count == 0");
                return;
            }

            string mODEL = ServiceTags.Last<ServiceTag>().MODEL;
            if (sizeDic.ContainsKey((mODEL != null) ? mODEL : string.Empty))
            {
                int writedata = sizeDic[mODEL];
                for (int i = 0; i < 3; ++i)
                {
                    bool isWrite = WritePLC(URchange, writedata);
                    Debug.WriteStep(117, isWrite ? $"写入机种尺寸到PLC成功 -> '{writedata}'" : "写入机种尺寸到PLC失败");
                    if (isWrite)
                    {
                        object[] objArray1 = new object[] { "將機種:", mODEL, "的尺寸:", writedata, "寫入", URchange, "成功" };
                        string msg = string.Concat(objArray1);
                        showTextList(richMsg, msg);
                        SaveLog(LogType.SysLog, msg);
                        break;
                    }
                    else
                    {
                        object[] objArray2 = new object[] { "將機種:", mODEL, "的尺寸:", writedata, "寫入", URchange, "失败" };
                        string str3 = string.Concat(objArray2);
                        ShowMessageInternal(MessageType.Error, richMsg, str3);
                        SaveLog(LogType.SysLog, str3);
                    }
                }
                return;
            }
            if (IsEnableRemoteDoc)
            {
                Debug.WriteStep(116, "远程文档中找不到机种尺寸");
                ShowMessageInternal(MessageType.Warning, richMsg, "未能在远程文档中查询到机种尺寸" + mODEL);
                SaveLog(LogType.SysLog, "未能在远程文档中查询到机种尺寸" + mODEL);
            }
            else
            {
                Debug.WriteStep(116, "ModelSize.txt中找不到机种");
                ShowMessageInternal(MessageType.Warning, richMsg, "未能在ModelSize.txt中查询到" + mODEL);
                SaveLog(LogType.SysLog, "未能在ModelSize.txt中查询到" + mODEL);
            }
        }


        private void showTextList(RichTextBox rich, string msg)
        {
            if (rich.InvokeRequired)
            {
                rich.BeginInvoke(new MethodInvoker(() => showTextList(rich, msg)));
                return;
            }

            rich.SelectionColor = Color.Green;
            rich.AppendText(DateTime.Now.ToString("HH:mm:ss") + " " + msg + "\r\n");
            rich.ScrollToCaret();
            rich.Update();
        }

        private void showText(TextBox box, string mssg)
        {
            if (box.InvokeRequired)
            {
                box.BeginInvoke(new MethodInvoker(() => showText(box, mssg)));
                return;
            }
            box.Text = mssg;
        }

        private void dataGridView_mdoelSize_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 2) return;
            object data = dataGridView_mdoelSize.Rows[e.RowIndex].DataBoundItem;
            if ((e.ColumnIndex >= 0) && (data is ModelSize))
            {
                ModelSize model = data as ModelSize;
                if (model != null)
                {
                    if (MessageBox.Show($"确认删除 '{model.Name}' 这个机种尺寸吗?", "删除提醒", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    {
                        return;
                    }
                    sizeDic.Remove(model.Name);
                    SaveModelSize(modelSizePath);
                }
            }
            LoadModelSize();
        }


        int row = 0, col = 0;

        private void dataGridView_mdoelSize_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            e.Row.HeaderCell.Value = string.Format("{0}", e.Row.Index + 1);
        }

        private void dataGridView_mdoelSize_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            object dataBoundItem = dataGridView_mdoelSize.Rows[e.RowIndex].DataBoundItem;
            if (e.ColumnIndex < 0)
                return;
            row = e.RowIndex;
            col = e.ColumnIndex;
            if (dataBoundItem is ModelSize)
            {
                ModelSize size = dataBoundItem as ModelSize;
                if (size != null)
                {
                    if (sizeDic.ContainsKey(size.Name))
                        sizeDic[size.Name] = size.Size;
                    else
                    {
                        sizeDic.Remove(sizeDic.ElementAt<KeyValuePair<string, int>>(e.RowIndex).Key);
                        sizeDic.Add(size.Name, size.Size);
                    }
                    SaveModelSize(modelSizePath);
                }
            }

        }

        private void RemoveFromListbox(ListBox box, string name)
        {
            if (box.InvokeRequired)
            {
                box.BeginInvoke(new MethodInvoker(() =>
                {
                    RemoveFromListbox(box, name);
                }));
                return;
            }

            ArrayList arrayList = new ArrayList();
            arrayList.InsertRange(0, box.Items);

            var items = arrayList.GetEnumerator();
            while (items.MoveNext())
            {
                if (items.Current.ToString().Contains(name))
                    box.Items.Remove(items.Current);
            }
        }


        #region TCP通信条码枪操作


        private Socket client = null;
        private byte[] recData = new byte[1024];
        /// <summary>
        /// 扫码SN记录
        /// </summary>
        private string sn { get; set; } = "";
        private int noScanCount = 1;
        private AutoResetEvent autoReset = new AutoResetEvent(false);
        private bool OpenScanner()
        {
            CloseScanner();

            if (client == null)
                client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                client.BeginConnect(ServerIp, int.Parse(ServerPort), ConnectCallback, client);
            }
            catch (Exception ex)
            {
                ShowMessageInternal(MessageType.Error, richMsg, "连接扫码器失败---->" + ex.Message);
                SaveLog(LogType.SNScanlog, "连接扫码器失败---->" + ex.Message);
                return false;
            }
            autoReset.WaitOne();
            client.BeginReceive(recData, 0, recData.Length, 0, out SocketError err, receiveCallback, client);
            if (err != SocketError.Success)
            {
                ShowMessageInternal(MessageType.Error, richMsg, "BeginReceive: " + err.ToString());
                SaveLog(LogType.SNScanlog, "BeginReceive: " + err.ToString());
                return false;
            }
            return true;
        }


        /// <summary>
        /// 发送SN到SN比对程序
        /// </summary>
        /// <param name="sn"></param>
        private void SendSN(string sn)
        {
            if (!ckbSnEnable.Checked)
            {
                return;
            }
            Task.Run(() =>
            {
                try
                {
                    // 创建一个TCP/IP  socket
                    using (Socket clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
                    {
                        // 连接到指定的服务端
                        clientSocket.Connect(txbSnIP.Text, Convert.ToInt32(txbSnPort.Text));
                        // 将SN转换为字节数组
                        byte[] messageBytes = Encoding.UTF8.GetBytes(sn);
                        // 发送
                        clientSocket.Send(messageBytes);
                        ShowMessageInternal(MessageType.Success, richMsg, $"发送 '{sn}' 到 ComparisonSVCTAG 成功");
                        clientSocket.Close();
                    }
                }
                catch (Exception exception)
                {
                    ShowMessageInternal(MessageType.Error, richMsg, "发送SN异常[" + exception.Message + "]");
                }
            });
        }


        /// <summary>
        /// 发送设备IP到待测电脑(需要待测电脑开启特定端口监听)
        /// </summary>
        /// <param name="equipmentIp">设备IP</param>
        /// <param name="serverIp">待测电脑IP</param>
        /// <param name="port">Socket端口号</param>
        /// <param name="reTry">失败重试次数</param>
        /// <returns></returns>
        private void SendIpToServer(string equipmentIp, string serverIp, int port = 11100, int reTry = 1)
        {
            Task.Run(() =>
            {
                SocketCount++;
                bool flag = false;
                for (int i = 1; i < reTry + 2; i++)
                {
                    try
                    {
                        using (Socket clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
                        {
                            //创建连接
                            clientSocket.Connect(new IPEndPoint(IPAddress.Parse(serverIp), port));
                            //发送数据,指定格式 [[IP]]
                            byte[] messageBytes = Encoding.UTF8.GetBytes($"[[{equipmentIp}]]");
                            clientSocket.Send(messageBytes);
                            string info = string.Format("第{0}次发送设备IP {1} 到待测电脑 {2}:{3} 成功", i, equipmentIp, serverIp, port);
                            ShowMessageInternal(MessageType.Success, richMsg, info);
                            Debug.WriteStep(196, info);
                            //接收返回数据
                            byte[] buffer = new byte[1024];
                            int bytesReceived = clientSocket.Receive(buffer);
                            string response = Encoding.UTF8.GetString(buffer, 0, bytesReceived);
                            string responseInfo = string.Format("接收待测电脑返回数据 -> '{0}' ", response);
                            Debug.WriteStep(197, responseInfo);
                            clientSocket.Close();
                            //返回 [[IP_OK]] 代表数据被正常接收,跳出循环
                            if (response.Equals("[[IP_OK]]", StringComparison.OrdinalIgnoreCase))
                            {
                                flag = true;
                                ShowMessageInternal(MessageType.Begin, richMsg, responseInfo);
                                ShowMessageInternal(MessageType.Success, richMsg, "设备IP发送到待测电脑成功");
                                break;
                            }
                            else
                            {
                                ShowMessageInternal(MessageType.Warning, richMsg, responseInfo);
                                Debug.WriteStep(199, $"发送设备IP到待测电脑数据异常 -> '{response}'");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        string info = string.Format("第{0}次发送设备IP {1} 到待测电脑 {2}:{3} 异常 -> [{4}]", i, equipmentIp, serverIp, port, ex.Message);
                        ShowMessageInternal(MessageType.Warning, richMsg, info);
                        Debug.WriteStep(198, info);
                    }
                }
                if (!flag)
                {
                    SocketFail++;
                    foreach (IOEquipment io in IOEuqiments)
                    {
                        if (io.IP == equipmentIp)
                        {
                            string path = io.NetDisk + @"\USB\";
                            if (Directory.Exists(path))
                            {
                                Directory.Delete(path, true);
                            }
                            string info = string.Format("准备写入 '{0}' 执行插U盘动作", path);
                            ShowMessageInternal(MessageType.Begin, richMsg, info);
                            Debug.WriteStep(206, info);
                            Directory.CreateDirectory(path);
                            info = "写入触发文件成功";
                            ShowMessageInternal(MessageType.Success, richMsg, info);
                            Debug.WriteStep(207, info);
                            break;
                        }
                    }
                }
            });
        }

        /// <summary>
        /// 保存扫码数据以及发送SN
        /// </summary>
        /// <param name="sn">扫码数据</param>
        private void SaveScannerData(string sn)
        {
            try
            {
                if (sn.EndsWith("IO"))
                {
                    sn = sn.Substring(0, sn.Length - 2);
                }
                if (sn.ToLower().Contains("noread"))
                {
                    return;
                }
                else if (sn.Length == 7 || sn.Length == 24)
                {
                    string targetPath = @"D:\ServiceTag\";
                    sn = sn.ToUpper();

                    SendSN(sn);
                    string date = DateTime.Now.ToString("yyyyMMdd");
                    string time = DateTime.Now.ToString("HH:mm:ss");
                    string filePath = targetPath + "Record\\";
                    string fileName = filePath + date + ".csv";
                    string snFile = targetPath + "SN.TXT";
                    if (!Directory.Exists(filePath)) Directory.CreateDirectory(filePath);
                    if (!File.Exists(fileName))
                    {
                        File.WriteAllText(fileName, "Date,Time,SN" + Environment.NewLine);
                    }
                    string addText = date + "," + time + "," + sn + Environment.NewLine;
                    File.WriteAllText(snFile, sn);
                    File.AppendAllText(fileName, addText);
                    ShowMessageInternal(MessageType.Begin, richMsg, " [" + sn + "] 保存成功->'" + fileName + "'");
                }
                else
                {
                    ShowMessageInternal(MessageType.Warning, richMsg, $"储存条码记录:SN长度不正确 '{sn.Length}'");
                }
            }
            catch (Exception exception)
            {
                ShowMessageInternal(MessageType.Error, richMsg, "保存SN异常[" + exception.Message + "]");
            }
        }

        /// <summary>
        /// 扫码接收回调事件
        /// </summary>
        /// <param name="ar"></param>
        private void receiveCallback(IAsyncResult ar)
        {
            if (client == null) return;


            Socket socket = ar.AsyncState as Socket;
            if (client == null) return;
            int count = socket.EndReceive(ar, out SocketError err);

            if (err != SocketError.Success && count == 0)
            {
                RconnectScanner();
                ShowMessageInternal(MessageType.Error, richMsg, "扫码器---->" + err.ToString() + ", receive count: " + count);
                SaveLog(LogType.SNScanlog, "扫码器---->" + err.ToString() + ", receive count: " + count);
                return;
            }

            sn = Encoding.Default.GetString(recData, 0, count);
            if (sn.Contains("<p>"))
            {
                sn = sn.Replace("<p>", "").Replace("</p>", "");
            }
            showTextList(richMsg, Properties.Resources.Scan_Barcode + sn);
            SaveLog(LogType.SNScanlog, "接收scanner扫码数据：" + sn);
            if (sn.ToLower() == "noread" && noScanCount < BarTimeout)
            {
                // 延时一秒一次
                Thread.Sleep(1000);
                StartScan();
                ++noScanCount;
            }

            ProcessData(sn);

            if (sn.ToLower() != "noread")
            {
                waitStart.Set();
                noScanCount = 1;
            }

            if (client == null) return;
            for (int i = 0; i < recData.Length; i++)
                recData[i] = 0;
            socket.BeginReceive(recData, 0, recData.Length, 0, out SocketError error, receiveCallback, socket);
            if (error != SocketError.Success)
            {
                ShowMessageInternal(MessageType.Error, richMsg, error.ToString());
                SaveLog(LogType.SNScanlog, "接收scanner数据：" + error.ToString());
            }

        }

        private void RconnectScanner()
        {
            Thread main = Thread.CurrentThread;
            ThreadPool.QueueUserWorkItem((o) =>
            {
                Thread curr = Thread.CurrentThread;
                if (main != curr)
                {
                    while (!OpenScanner())
                        Thread.Sleep(10 * 1000);
                }
            });
        }


        /// <summary>
        /// 处理扫码数据
        /// </summary>
        /// <param name="servicetag">扫码内容</param>
        private void ProcessData(string servicetag)
        {
            if (servicetag.ToLower() == "noread")
                return;
            //解析二维码IP字符串
            string analysisIP = string.Empty;
            if (servicetag.Contains('.') && servicetag.Contains('_'))
            {
                string[] strings = servicetag.Split('_');
                analysisIP = strings[0];
                servicetag = strings[1];
                Debug.WriteStep(194, $"解析扫码内容[{analysisIP}] : [{servicetag}]");
                string ipInfo = IniFile.IniReadValue(IniSection.SysConfig.ToString(), "IPSegment", IniFilePath);
                if (string.IsNullOrWhiteSpace(ipInfo))
                {
                    ipInfo = "172.15.";
                    IniFile.IniWriteValue(IniSection.SysConfig.ToString(), "IPSegment", ipInfo, IniFilePath);
                }
                if (analysisIP.StartsWith(ipInfo))
                {
                    ipIsOK = true;
                }
                else
                {
                    ipIsOK = false;
                    string info = $"待测电脑IP '{analysisIP}' 错误,请检查WIFI是否连接正确";
                    ShowMessageInternal(MessageType.Error, richMsg, info);
                    Debug.WriteStep(205, info);
                }
            }
            //发送测试数据到待测电脑
            if (checkBox_SocketSendIP.Checked && !string.IsNullOrWhiteSpace(analysisIP) && ipIsOK)
            {
                // Ping IP
                Task.Run(() =>
                {
                    try
                    {
                        int ok = 0, fail = 0, total = 5;
                        for (int i = 0; i < total; i++)
                        {
                            if (PingIp(analysisIP))
                            {
                                ok++;
                                ShowMessageInternal(MessageType.Success, richMsg, $"Ping {analysisIP} OK");
                            }
                            else
                            {
                                fail++;
                                ShowMessageInternal(MessageType.Warning, richMsg, $"Ping {analysisIP} Fail");
                            }
                        }
                        MessageType messageType = MessageType.Warning;
                        if (ok == 0)
                        {
                            messageType = MessageType.Error;
                        }
                        else if (ok == total)
                        {
                            messageType = MessageType.Success;
                        }
                        else if (ok > 0)
                        {
                            messageType = MessageType.Begin;
                        }
                        string info = $"Ping {analysisIP} -> Pass:{ok}  -  Fail:{fail}";
                        ShowMessageInternal(messageType, richMsg, info);
                        Debug.WriteStep(208, info);
                    }
                    catch (Exception ex)
                    {
                        ShowMessageInternal(MessageType.Warning, richMsg, "Ping IP: " + ex.Message);
                    }
                });

                // 发送通讯测试信息
                Task.Run(() =>
                {
                    try
                    {
                        Thread.Sleep(100);
                        string info = ckb_userinfoSend.Checked ? $"[MAP]{txb_io_user}:{txb_io_password}" : "Communication Test";
                        string receive = SocketTest.SendTextToServer(analysisIP, 11100, info);
                        ShowMessageInternal(MessageType.Success, richMsg, "Socket Test: " + receive);
                    }
                    catch (Exception ex)
                    {
                        ShowMessageInternal(MessageType.Warning, richMsg, "Socket Test: " + ex.Message);
                    }
                });
            }

            //保存扫码数据
            SaveScannerData(servicetag);

            int num = CheckBarcode1(BarLength, servicetag);

            #region 1.0.4.9 修改,适配条码长度
            //等于0表示长度不符合,判断是否为7和24,如果是,检查另一个长度是否正确(只适用于当前2种码长度,新增其它长度需要修改逻辑)
            int[] lengths = new int[] { 7, 24 };
            int tempLength = BarLength;
            if (num == 0 && lengths.Contains(BarLength) && servicetag.EndsWith("IO", StringComparison.CurrentCultureIgnoreCase))
            {
                num = 1;
                tempLength = servicetag.Length - 2;
                LastSN = servicetag;
                ShowMessageInternal(MessageType.Success, richMsg, $"已自动适配条码长度");
            }
            #endregion
            //IO后缀SN
            if (num == 1)
            {
                iScanOK_TotalTest++;
                ShowRatioValue(txtScan, iScanTotal, iScanOK_TotalTest);
                if (servicetag.Length > tempLength)
                {
                    servicetag = servicetag.Substring(0, tempLength);
                }
                ShowMessageInternal(MessageType.Success, richMsg, "Barocode:" + servicetag);
                SaveLog(LogType.SysLog, "Barocode:" + servicetag);
                ChangeColor(txtBarocdeStatus);
                if (!string.IsNullOrEmpty(servicetag))
                {
                    b_IsGetBarcode = true;
                    AddSNList(servicetag, lstTempSN);
                    ShowMessageInternal(MessageType.Begin, richMsg, "SN:" + servicetag);
                    ServiceTag stag = new ServiceTag
                    {
                        USN = servicetag,
                        ComputerUnderTestIP = analysisIP,
                        MODEL = "NA"
                    };
                    if (!ChangeString2Bool(UseWebService))
                    {
                        stag.STATION = "NA";
                        stag.MODEL = "NA";
                        stag.MODELFAMILY = "NA";
                        stag.CPNCOLOR = "NA";
                    }
                    else
                    {
                        GetInfoFromSFCS(WebService, ref stag);
                    }

                    stag.LINE = Line;
                    stag.DATETIME = DateTime.Now.ToString("yyyyMMddHHmmss");
                    if (stag != null)
                    {
                        showText(textBox_model, stag.MODEL);
                        ServiceTags.Add(stag);
                        if (ServiceTags.Count > SNMaxCached)
                        {
                            int num2 = ServiceTags.Count - SNMaxCached;
                            for (int i = 0; i < num2; i++)
                            {
                                string uSN = ServiceTags.ElementAtOrDefault<ServiceTag>(0).USN;
                                ServiceTags.RemoveAt(0);
                                removeFromListView(listSN, uSN);
                                RemoveFromListbox(lstTempSN, uSN);
                                object[] objArray1 = new object[] { "SN緩存數量大於設定值:", SNMaxCached, ",移除", uSN };
                                string msg = string.Concat(objArray1);
                                showTextList(richMsg, msg);
                                SaveLog(LogType.SysLog, msg);
                            }
                        }
                        UpdateSevTagInfo2Listview(listSN, stag);
                        RefreshWaitUse(ServiceTags, lstWaitUseSN);
                    }
                }
            }
            else if (num == 0)
            {
                b_IsGetBarcode = false;
                iScanOK_TotalTest++;
                ShowMessageInternal(MessageType.Warning, richMsg, string.Concat(new object[] { servicetag, "的長度不符合", checkBox_checkBC.Checked ? BarLength + 2 : BarLength, "位,不滿足條碼要求." }));
                SaveLog(LogType.SysLog, string.Concat(new object[] { servicetag, "的長度不符合", checkBox_checkBC.Checked ? BarLength + 2 : BarLength, "位,不滿足條碼要求." }));
            }
            else if (num == -2)
            {
                b_IsGetBarcode = false;
                iScanOK_TotalTest++;
                ShowMessageInternal(MessageType.Warning, richMsg, servicetag + "非IO站别");
                SaveLog(LogType.SysLog, servicetag + "非IO站别");
            }
            else
            {
                b_IsGetBarcode = true;
                iScanOK_TotalTest++;
                ShowMessageInternal(MessageType.Warning, richMsg, servicetag + "扫码重复 [" + num + "]");
                SaveLog(LogType.SysLog, servicetag + "扫码重复 [" + num + "]");
            }
        }


        private bool keepAliveFlag = true;
        private void ConnectCallback(IAsyncResult ar)
        {
            if (client == null) return;
            try
            {
                Socket socket = ar.AsyncState as Socket;
                socket.EndConnect(ar);
                keepAliveWatch.Restart();
                Thread main = Thread.CurrentThread;
                ThreadPool.QueueUserWorkItem((o) =>
                {
                    Thread curr = Thread.CurrentThread;
                    if (main != curr)
                    {
                        while (keepAliveFlag)
                            KeepAlive(keepAliveWatch);
                    }
                });
                showTextList(richMsg, "连接scanner成功");
                SaveLog(LogType.SNScanlog, "连接scanner成功");
            }
            catch (Exception ex)
            {
                ShowMessageInternal(MessageType.Error, richMsg, ex.Message);
                SaveLog(LogType.SNScanlog, ex.Message);
                return;
            }
            finally
            {
                autoReset.Set();
            }
        }

        private void CloseScanner()
        {
            try
            {
                if (client == null) return;
                if (client.Connected)
                    client.Shutdown(SocketShutdown.Both);
                client.Close();
                client = null;
                keepAliveFlag = false;
                showTextList(richMsg, "断开连接scanner成功");
                SaveLog(LogType.SNScanlog, "断开连接scanner成功");
            }
            catch (Exception ex)
            {
                ShowMessageInternal(MessageType.Error, richMsg, ex.Message);
                SaveLog(LogType.SNScanlog, ex.Message);
                return;
            }
        }

        private void DisconnectScanner()
        {
            if (client == null || !client.Connected) return;
            try
            {
                client.BeginDisconnect(true, DisconnectCallback, client);
            }
            catch (Exception ex)
            {
                ShowMessageInternal(MessageType.Error, richMsg, ex.Message);
                SaveLog(LogType.SNScanlog, ex.Message);
                return;
            }

        }

        private void DisconnectCallback(IAsyncResult ar)
        {
            if (client == null) return;
            try
            {
                Socket socket = ar.AsyncState as Socket;
                socket.EndDisconnect(ar);
                showTextList(richMsg, "断开与scanner的连接成功");
                SaveLog(LogType.SNScanlog, "断开与scanner的连接成功");
            }
            catch (Exception ex)
            {
                ShowMessageInternal(MessageType.Error, richMsg, ex.Message);
                SaveLog(LogType.SNScanlog, ex.Message);
                return;
            }
        }

        /// <summary>
        /// 发送开始扫码
        /// </summary>
        private void StartScan()
        {
            Debug.WriteStep(101, "开始扫码");
            if (client == null) return;
            string str = "start";
            byte[] sendBuffer = Encoding.Default.GetBytes(str);

            client.BeginSend(sendBuffer, 0, sendBuffer.Length, 0, out SocketError err, sendCallback, client);
            if (err != SocketError.Success)
            {
                ShowMessageInternal(MessageType.Error, richMsg, "扫码器---->" + client.LocalEndPoint + " " + err.ToString());
                SaveLog(LogType.SNScanlog, "扫码器---->" + client.LocalEndPoint + " " + err.ToString());
            }
        }
        /// <summary>
        /// 停止扫码
        /// </summary>
        private void StopScan()
        {
            Debug.WriteStep(129, "发送停止扫码");
            if (client == null) return;
            string str = "stop";
            byte[] sendBuffer = Encoding.Default.GetBytes(str);

            client.BeginSend(sendBuffer, 0, sendBuffer.Length, 0, out SocketError errorCode, (ar) =>
            {
                try
                {
                    Socket socket = ar.AsyncState as Socket;
                    socket.EndSend(ar);
                    showTextList(richMsg, "发送stop成功,关闭扫码");
                    Debug.WriteStep(130, "发送停止扫码成功");
                }
                catch (Exception ex)
                {
                    ShowMessageInternal(MessageType.Error, richMsg, ex.Message);
                    SaveLog(LogType.SNScanlog, ex.Message);
                    Debug.WriteStep(130, "发送停止扫码失败");
                    return;
                }

            }, client);
            if (errorCode != SocketError.Success)
            {
                ShowMessageInternal(MessageType.Error, richMsg, errorCode.ToString());
                SaveLog(LogType.SNScanlog, errorCode.ToString());
                return;
            }

        }

        Stopwatch keepAliveWatch = new Stopwatch();

        /// <summary>
        /// 获取远程文档内容
        /// </summary>
        /// <param name="url">远程文档地址</param>
        /// <param name="result">返回结果</param>
        /// <returns></returns>
        private bool GetRemoteDoc(string url, out string result)
        {
            result = string.Empty;
            RemoteDocIsSuccessfully = false;
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                        {
                            result = reader.ReadToEnd();
                        }
                        RemoteDocIsSuccessfully = true;
                        return true;
                    }
                    else
                    {
                        result = "获取远程文档失败,状态码: " + (int)response.StatusCode;
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                result = string.Format("获取远程文档异常 '{0}'", ex.Message);
                return false;
            }
        }


        /// <summary>
        /// 点击编辑机种匹配文档
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_EditDocument_Click(object sender, EventArgs e)
        {
            try
            {
                if (checkBox_RemoteDocument.Checked)
                {
                    if (!GetRemoteDoc(textBox_RemoteUrl.Text, out string getContent))
                    {
                        MessageBox.Show(getContent, "获取远程文档失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    else
                    {
                        DataModel data = JsonConvert.DeserializeObject<DataModel>(getContent);
                        RemoteEdit remoteEdit = new RemoteEdit(true, data.ModelName, data.ModelSize);
                        remoteEdit.ShowDialog();
                    }
                }
                else
                {
                    RemoteEdit remoteEdit = new RemoteEdit(false, string.Empty, string.Empty, this);
                    remoteEdit.ShowDialog();
                    LoadModelSize();
                }
            }
            catch (Exception ex)
            {
                ShowMessageInternal(MessageType.Error, richMsg, ex.Message);
                SaveLog(LogType.SysLog, ex.Message);
            }
        }
        [DllImport("User32.dll")]
        private static extern IntPtr FindWindow(string className, string captionName);
        [DllImport("user32.dll ")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
        [DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
        private static extern int ShowWindow(IntPtr hwnd, int nCmdShow);
        /// <summary>
        /// 设置窗体状态
        /// </summary>
        /// <param name="windowIntPtr"></param>
        internal void SetWindowState(IntPtr windowIntPtr)
        {
            try
            {
                int nCmdShow = 1;
                if (!windowIntPtr.Equals(IntPtr.Zero))
                {
                    if (windowIntPtr.Equals(IntPtr.Zero))
                    {
                        return;
                    }
                    SetWindowPos(windowIntPtr, IntPtr.Zero, 0, 0, 0, 0, 67u);
                    ShowWindow(windowIntPtr, nCmdShow);
                }
            }
            catch (Exception ex)
            {
                ShowMessageInternal(MessageType.Error, richMsg, ex.Message);
                SaveLog(LogType.SysLog, ex.Message);
            }
        }

        /// <summary>
        /// 查找窗体句柄
        /// </summary>
        /// <param name="windowNameorClassName">类名</param>
        /// <returns></returns>
        internal IntPtr FindWindowIntPtr(string windowNameorClassName)
        {
            try
            {
                IntPtr result = FindWindow(null, windowNameorClassName);
                if (result.Equals(IntPtr.Zero))
                {
                    result = FindWindow(windowNameorClassName, null);
                    if (result.Equals(IntPtr.Zero))
                    {
                        return IntPtr.Zero;
                    }

                    return result;
                }

                return result;
            }
            catch (Exception ex)
            {
                ShowMessageInternal(MessageType.Error, richMsg, ex.Message);
                SaveLog(LogType.SysLog, ex.Message);
                return IntPtr.Zero;
            }
        }
        /// <summary>
        /// 修改远程文档URL
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBox_RemoteUrl_TextChanged(object sender, EventArgs e)
        {
            IniFile.IniWriteValue(IniSection.SysConfig.ToString(), "RemoteUrl", textBox_RemoteUrl.Text, IniFilePath);
        }
        /// <summary>
        /// 点击远程文档单选框
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void checkBox_RemoteDocument_Click(object sender, EventArgs e)
        {
            try
            {
                if (checkBox_RemoteDocument.Checked)
                {
                    if (string.IsNullOrWhiteSpace(textBox_RemoteUrl.Text))
                    {
                        checkBox_RemoteDocument.Checked = false;
                        checkBox_LocalDocument.Checked = true;
                        IniFile.IniWriteValue(IniSection.SysConfig.ToString(), "DocumentMatching", "Local", IniFilePath);
                        LoadModelSize();
                        textBox_RemoteUrl.BackColor = Color.White;
                        groupBox_setModelSize.Visible = true;
                        MessageBox.Show("未输入远程URL地址", "启用远程文档失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else if (!GetRemoteDoc(textBox_RemoteUrl.Text, out string getContent))
                    {
                        checkBox_RemoteDocument.Checked = false;
                        checkBox_LocalDocument.Checked = true;
                        IniFile.IniWriteValue(IniSection.SysConfig.ToString(), "DocumentMatching", "Local", IniFilePath);
                        LoadModelSize();
                        textBox_RemoteUrl.BackColor = Color.White;
                        groupBox_setModelSize.Visible = true;
                        MessageBox.Show(getContent, "启用远程文档失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else if (string.IsNullOrWhiteSpace(getContent))
                    {
                        checkBox_RemoteDocument.Checked = false;
                        checkBox_LocalDocument.Checked = true;
                        IniFile.IniWriteValue(IniSection.SysConfig.ToString(), "DocumentMatching", "Local", IniFilePath);
                        LoadModelSize();
                        textBox_RemoteUrl.BackColor = Color.White;
                        MessageBox.Show("远程文档数据内容为空", "启用远程文档失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        checkBox_LocalDocument.Checked = false;
                        IniFile.IniWriteValue(IniSection.SysConfig.ToString(), "DocumentMatching", "Remote", IniFilePath);
                        groupBox_setModelSize.Visible = false;
                        textBox_RemoteUrl.BackColor = Color.LimeGreen;
                        MessageBox.Show("启用远程文档成功");
                    }
                }
                else
                {
                    checkBox_LocalDocument.Checked = true;
                    textBox_RemoteUrl.BackColor = Color.White;
                    groupBox_setModelSize.Visible = true;
                    IniFile.IniWriteValue(IniSection.SysConfig.ToString(), "DocumentMatching", "Local", IniFilePath);
                    LoadModelSize();
                }
            }
            catch (Exception ex)
            {
                ShowMessageInternal(MessageType.Error, richMsg, ex.Message);
                SaveLog(LogType.SysLog, ex.Message);
            }
        }

        /// <summary>
        /// 点击本地文档单选框
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void checkBox_LocalDocument_Click(object sender, EventArgs e)
        {
            if (checkBox_LocalDocument.Checked)
            {
                checkBox_RemoteDocument.Checked = false;
                IniFile.IniWriteValue(IniSection.SysConfig.ToString(), "DocumentMatching", "Local", IniFilePath);
                LoadModelSize();

                groupBox_setModelSize.Visible = true;
                textBox_RemoteUrl.BackColor = Color.White;
            }
            else
            {
                checkBox_LocalDocument.Checked = true;
                MessageBox.Show("如需取消本地文档,请勾选'使用远程文档'");
            }
        }

        /// <summary>
        /// 重新加载机种尺寸文件
        /// </summary>
        public void LoadModelSize()
        {
            showModelSizeDataGridView(dataGridView_mdoelSize, LoadModelSizeData());
        }

        /// <summary>
        /// 数据库连接测试
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_ConnectMysqlTest_Click(object sender, EventArgs e)
        {
            MySqlTest test = new MySqlTest();
            test.ShowDialog();
        }

        private void txbSnIP_TextChanged(object sender, EventArgs e)
        {
            IniFile.IniWriteValue(IniSection.SnComparison.ToString(), "IP", txbSnIP.Text, IniFilePath);
        }

        private void txbSnPort_TextChanged(object sender, EventArgs e)
        {
            IniFile.IniWriteValue(IniSection.SnComparison.ToString(), "Port", txbSnPort.Text, IniFilePath);
        }

        private void ckbSnEnable_CheckedChanged(object sender, EventArgs e)
        {
            IniFile.IniWriteValue(IniSection.SnComparison.ToString(), "Enable", ckbSnEnable.Checked.ToString(), IniFilePath);
        }


        private void sendCallback(IAsyncResult ar)
        {
            if (client == null)
                return;

            Socket socket = ar.AsyncState as Socket;
            socket.EndSend(ar, out SocketError err);
            if (err == SocketError.Success)
            {
                keepAliveWatch.Restart();
                showTextList(richMsg, "发送start成功,开始扫码");
                SaveLog(LogType.SNScanlog, "发送start成功,开始扫码");
                return;
            }
            ShowMessageInternal(MessageType.Error, richMsg, "发送start失败，" + err.ToString());
            SaveLog(LogType.SNScanlog, "发送start失败，" + err.ToString());
        }


        private void KeepAlive(Stopwatch stopwatch)
        {
            if (stopwatch.ElapsedMilliseconds > 30 * 60 * 1000)
            {
                SendKeepAlive();
                stopwatch.Restart();
            }
        }

        private void SendKeepAlive()
        {
            if (client == null) return;
            string str = "keepalive";
            byte[] sendBuffer = Encoding.Default.GetBytes(str);

            client.BeginSend(sendBuffer, 0, sendBuffer.Length, 0, out SocketError err, keepAliveCallback, client);
            if (err != SocketError.Success)
            {
                ShowMessageInternal(MessageType.Error, richMsg, "扫码器---->" + client.LocalEndPoint + " " + err.ToString());
                SaveLog(LogType.SNScanlog, "扫码器---->" + client.LocalEndPoint + " " + err.ToString());
            }

        }

        private void keepAliveCallback(IAsyncResult ar)
        {
            if (client == null) return;
            if (ar.AsyncState is Socket socket)
            {
                socket.EndSend(ar, out SocketError err);
                if (err == SocketError.Success)
                {
                    showTextList(richMsg, "扫码器keepalive检测");
                    SaveLog(LogType.SNScanlog, "扫码器keepalive检测");
                    return;
                }
                ShowMessageInternal(MessageType.Error, richMsg, "扫码器keepalive检测, " + err.ToString());
                SaveLog(LogType.SNScanlog, "扫码器keepalive检测，" + err.ToString());

            }
        }

        private void txbWifiName_TextChanged(object sender, EventArgs e)
        {
            IniFile.IniWriteValue(IniSection.SysConfig.ToString(), "WifiName", txbWifiName.Text, IniFilePath);
        }

        private void cmbWifiList_SelectedIndexChanged(object sender, EventArgs e)
        {
            txbWifiName.Text = cmbWifiList.SelectedItem.ToString();
        }

        private void txbWifiPassword_TextChanged(object sender, EventArgs e)
        {
            IniFile.IniWriteValue(IniSection.SysConfig.ToString(), "WifiPassword", txbWifiPassword.Text, IniFilePath);
        }

        private void checkBox_SocketSendIP_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBox_SocketSendIP.Checked && !checkBox_dip.Checked)
            {
                MessageBox.Show("必须启用一个分配模式,否则设备IP将无法进行分配!", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                checkBox_SocketSendIP.Checked = true;
                return;
            }
            SocketSendIP = Convert.ToInt32(checkBox_SocketSendIP.Checked).ToString();

            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "SocketSendIP", SocketSendIP, IniFilePath);
        }


        /// <summary>
        /// Socket 测试点击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSocketTest_Click(object sender, EventArgs e)
        {
            SocketTest socketTest = new SocketTest();
            socketTest.ShowDialog();
        }


        /// <summary>
        /// 计时器中计数
        /// </summary>
        private int timerCount = 0;
        /// <summary>
        /// 10分钟触发一次定时器
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timer_gc_Tick(object sender, EventArgs e)
        {
            timerCount++;
            textBox_threadCount.Text = Process.GetCurrentProcess().Threads.Count.ToString();
            if (timerCount >= 60)
            {
                timerCount = 0;
                richMsg.Clear();
                if (listSN.Items.Count > 1000)
                {
                    for (int i = 0; listSN.Items.Count > 50; i++)
                    {
                        listSN.Items.Remove(listSN.Items[i]);
                    }
                }
                int o = (int)(Process.GetCurrentProcess().WorkingSet64 / (1024.0 * 1024.0));
                GC.Collect();
                Thread.Sleep(1000);
                int n = (int)(Process.GetCurrentProcess().WorkingSet64 / (1024.0 * 1024.0));
                Debug.WriteStep(104, $"触发手动GC回收[{o} -> {n}]");
                Text = $"{Application.ProductName},Ver:{Application.ProductVersion}_[{openTime:yyyy-MM-dd HH:mm:ss}]_[{Process.GetCurrentProcess().WorkingSet64 / (1024.0 * 1024.0):F2} MB]";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenScanner();
        }
        /// <summary>
        /// 打开颜色模板匹配窗口
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button3_Click(object sender, EventArgs e)
        {
            ColorEdit colorFrom = new ColorEdit(STAG_IN_USE, modelColorPath);
            colorFrom.ShowDialog();
        }


        /// <summary>
        /// 点击选中是否启用模板颜色配置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void checkBox1_Click(object sender, EventArgs e)
        {
            IniFile.IniWriteValue(IniSection.SysConfig.ToString(), "ColorTemplate", checkBox1.Checked.ToString(), IniFilePath);
        }

        private void txb_io_user_TextChanged(object sender, EventArgs e)
        {
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "User", txb_io_user.Text, IniFilePath);
        }

        private void txb_io_password_TextChanged(object sender, EventArgs e)
        {
            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "Password", txb_io_password.Text, IniFilePath);
        }

        private void ckb_userinfoSend_Click(object sender, EventArgs e)
        {
            IniFile.IniWriteValue(IniSection.SysConfig.ToString(), "SendMapInfo", ckb_userinfoSend.Checked.ToString(), IniFilePath);
        }

        private void label82_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            StartScan();
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            iScanTotal = 0;
            iScanOK_TotalTest = 0;

            iTestTotalOK = 0;
            iTestTotal1 = 0;
            iTestTotal2 = 0;
            iTestTotal3 = 0;
            iTestTotal4 = 0;
            iTestTotal5 = 0;
            iTestTotal6 = 0;
            iTestTotal7 = 0;
            iTestTotal8 = 0;
            iTestOK1 = 0;
            iTestOK2 = 0;
            iTestOK3 = 0;
            iTestOK4 = 0;
            iTestOK5 = 0;
            iTestOK6 = 0;
            iTestOK7 = 0;
            iTestOK8 = 0;
            SocketCount = 0;
            SocketFail = 0;

            ShowRatioValue(textBox_socket, 0, 0);
            ShowRatioValue(txtScan, 0, 0);
            ShowRatioValue(txtInput1, 0, 0);
            ShowRatioValue(txtInput2, 0, 0);
            ShowRatioValue(txtInput3, 0, 0);
            ShowRatioValue(txtInput4, 0, 0);
            ShowRatioValue(txtInput5, 0, 0);
            ShowRatioValue(txtInput6, 0, 0);
            ShowRatioValue(txtInput7, 0, 0);
            ShowRatioValue(txtInput8, 0, 0);
            ShowRatioValue(txtTotalInput, 0, 0);

        }



        private void checkBox_checkBC_CheckedChanged(object sender, EventArgs e)
        {
            CheckBC = Convert.ToInt32(checkBox_checkBC.Checked).ToString();

            IniFile.IniWriteValue(IniSection.IOSet.ToString(), "CheckBC", CheckBC, IniFilePath);
        }



        #endregion

        /// <summary>
        /// 电脑WIFI是否可用
        /// </summary>
        /// <returns></returns>
        bool IsWifiAvailable()
        {
            try
            {
                ManagementObjectSearcher searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_NetworkAdapter WHERE NetConnectionID IS NOT NULL");
                foreach (ManagementObject queryObj in searcher.Get())
                {
                    if (queryObj["Description"] != null && queryObj["Description"] is string description)
                    {
                        if (description.ToLower().Contains("wireless") || description.ToLower().Contains("wi-fi"))
                        {
                            return true;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ShowMessageInternal(MessageType.Warning, richMsg, "查询WMI数据时发生错误:" + e.Message);
                Debug.WriteStep(189, "查询WMI数据时发生错误:" + e.Message);
            }
            return false;
        }

        /// <summary>
        /// 查询是否连接到指定WIFI
        /// </summary>
        /// <param name="wifiName">WIFI名称</param>
        /// <returns></returns>
        bool IsWifiConnected(string wifiName)
        {
            try
            {
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = "netsh",
                    Arguments = "wlan show interfaces",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                using (Process process = Process.Start(startInfo))
                {
                    using (System.IO.StreamReader reader = process.StandardOutput)
                    {
                        while (!reader.EndOfStream)
                        {
                            string line = reader.ReadLine().Trim();
                            if (line.StartsWith("SSID"))
                            {
                                string[] arr = line.Split(':');
                                if (arr.Length == 2 && arr[1].Trim() == wifiName)
                                {
                                    return true;
                                }
                            }
                        }
                        return false;
                    }
                }
            }
            catch (Exception e)
            {
                ShowMessageInternal(MessageType.Warning, richMsg, "查询WIFI数据时发生错误:" + e.Message);
                Debug.WriteStep(190, "查询WIFI数据时发生错误:" + e.Message);
                return false;
            }
        }


        /// <summary>
        /// 连接指定WiFi
        /// </summary>
        /// <param name="wifiName">WIFI名称</param>
        /// <param name="password">WIFI密码</param>
        /// <returns></returns>
        void ConnectToWifi(string wifiName, string password)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(wifiName))
                {
                    Wifi wifi = new Wifi();
                    bool isFound = false;
                    wifi.GetAccessPoints().ForEach(item =>
                    {
                        if (item.Name.Contains(wifiName))
                        {
                            isFound = true;
                            AuthRequest authRequest = new AuthRequest(item);
                            authRequest.Password = password;
                            bool result = item.Connect(authRequest);
                            ShowMessageInternal(result ? MessageType.Success : MessageType.Error, richMsg, $"WIFI断开重连结果 '{wifiName}' -> {result}");
                            Debug.WriteStep(181, $"WIFI断开重连结果 '{wifiName}' -> {result}");
                        }
                    });
                    if (!isFound)
                    {
                        ShowMessageInternal(MessageType.Error, richMsg, $"WIFI重连失败,原因: 未找到WIFI '{wifiName}'");
                        Debug.WriteStep(182, $"WIFI重连失败,原因: 未找到WIFI '{wifiName}'");
                    }
                }
                else
                {
                    ShowMessageInternal(MessageType.Warning, richMsg, "未配置WIFI,无法重连");
                    Debug.WriteStep(185, "未配置WIFI,无法重连");
                }
            }
            catch (Exception e)
            {
                ShowMessageInternal(MessageType.Warning, richMsg, "连接WIFI错误:" + e.Message);
            }
        }

        /// <summary>
        /// 映射网盘
        /// </summary>
        /// <param name="driveLetter">盘符</param>
        /// <param name="ipAddress">IP地址</param>
        /// <param name="sharedFolder">共享目录</param>
        /// <param name="username">用户名</param>
        /// <param name="password">密码</param>
        private void MapNetworkDrive(string driveLetter, string ipAddress, string sharedFolder, string username, string password)
        {
            try
            {
                string networkPath = $"\\\\{ipAddress}\\{sharedFolder}";
                string arguments = $"use {driveLetter} {networkPath} /u:{username} {password}";

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = "net",
                    Arguments = arguments,
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                using (Process process = Process.Start(startInfo))
                {
                    using (StreamReader reader = process.StandardOutput)
                    {
                        string output = reader.ReadToEnd().Trim();
                        ShowMessageInternal(MessageType.Begin, richMsg, $"映射网盘-> {driveLetter} '{networkPath}' -> '{output}'");
                        Debug.WriteStep(186, $"映射网盘-> {driveLetter} '{networkPath}' -> '{output}'");
                    }
                    process.WaitForExit();
                    if (process.ExitCode != 0)
                    {
                        ShowMessageInternal(MessageType.Warning, richMsg, "映射网盘失败,退出代码 :" + process.ExitCode);
                        Debug.WriteStep(187, "映射网盘失败,退出代码 :" + process.ExitCode);
                    }
                }
            }
            catch (Exception e)
            {
                ShowMessageInternal(MessageType.Warning, richMsg, "映射网盘错误:" + e.Message);
                Debug.WriteStep(188, "映射网盘错误:" + e.Message);
            }
        }

        public static bool PingIp(string ip)
        {
            Ping ping = new Ping();
            try
            {
                return ping.Send(ip).Status == IPStatus.Success;
            }
            finally
            {
                ((IDisposable)ping)?.Dispose();
            }
        }
    }
}
