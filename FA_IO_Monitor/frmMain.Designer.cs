namespace FA_IO_Monitor
{
    partial class frmMain
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
            CloseScanner();
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.panelBanner = new System.Windows.Forms.Panel();
            this.picWistronLogo = new System.Windows.Forms.PictureBox();
            this.lblAppName = new System.Windows.Forms.Label();
            this.txtRights = new System.Windows.Forms.TextBox();
            this.richMsg = new System.Windows.Forms.RichTextBox();
            this.label28 = new System.Windows.Forms.Label();
            this.tabSetting = new System.Windows.Forms.TabPage();
            this.groupBox12 = new System.Windows.Forms.GroupBox();
            this.ckb_userinfoSend = new System.Windows.Forms.CheckBox();
            this.label180 = new System.Windows.Forms.Label();
            this.txb_io_password = new System.Windows.Forms.TextBox();
            this.label181 = new System.Windows.Forms.Label();
            this.txb_io_user = new System.Windows.Forms.TextBox();
            this.gpb_wifi = new System.Windows.Forms.GroupBox();
            this.cmbWifiList = new System.Windows.Forms.ComboBox();
            this.label174 = new System.Windows.Forms.Label();
            this.txbWifiPassword = new System.Windows.Forms.TextBox();
            this.label177 = new System.Windows.Forms.Label();
            this.txbWifiName = new System.Windows.Forms.TextBox();
            this.groupBox9 = new System.Windows.Forms.GroupBox();
            this.ckbSnEnable = new System.Windows.Forms.CheckBox();
            this.label176 = new System.Windows.Forms.Label();
            this.txbSnPort = new System.Windows.Forms.TextBox();
            this.label175 = new System.Windows.Forms.Label();
            this.txbSnIP = new System.Windows.Forms.TextBox();
            this.groupBox11 = new System.Windows.Forms.GroupBox();
            this.button3 = new System.Windows.Forms.Button();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox_LocalDocument = new System.Windows.Forms.CheckBox();
            this.textBox_RemoteUrl = new System.Windows.Forms.TextBox();
            this.label173 = new System.Windows.Forms.Label();
            this.button_EditDocument = new System.Windows.Forms.Button();
            this.checkBox_RemoteDocument = new System.Windows.Forms.CheckBox();
            this.groupBox10 = new System.Windows.Forms.GroupBox();
            this.button2 = new System.Windows.Forms.Button();
            this.checkBox_tcp = new System.Windows.Forms.CheckBox();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox_setModelSize = new System.Windows.Forms.GroupBox();
            this.button_add = new System.Windows.Forms.Button();
            this.dataGridView_mdoelSize = new System.Windows.Forms.DataGridView();
            this.Model = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.data_Size = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.operation = new System.Windows.Forms.DataGridViewButtonColumn();
            this.textBox_size = new System.Windows.Forms.TextBox();
            this.label87 = new System.Windows.Forms.Label();
            this.textBox_model = new System.Windows.Forms.TextBox();
            this.label86 = new System.Windows.Forms.Label();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.btn_ConnectMysqlTest = new System.Windows.Forms.Button();
            this.txtDBName = new System.Windows.Forms.TextBox();
            this.label61 = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.label60 = new System.Windows.Forms.Label();
            this.label59 = new System.Windows.Forms.Label();
            this.txtDBID = new System.Windows.Forms.TextBox();
            this.label58 = new System.Windows.Forms.Label();
            this.txtDBIP = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.checkBox_SocketSendIP = new System.Windows.Forms.CheckBox();
            this.label133 = new System.Windows.Forms.Label();
            this.label134 = new System.Windows.Forms.Label();
            this.label135 = new System.Windows.Forms.Label();
            this.label136 = new System.Windows.Forms.Label();
            this.txt8thIp = new System.Windows.Forms.TextBox();
            this.txt7rdIp = new System.Windows.Forms.TextBox();
            this.txt6ndIp = new System.Windows.Forms.TextBox();
            this.checkBox_checkBC = new System.Windows.Forms.CheckBox();
            this.checkBox_dip = new System.Windows.Forms.CheckBox();
            this.checkBox_bystation = new System.Windows.Forms.CheckBox();
            this.txt5stIp = new System.Windows.Forms.TextBox();
            this.txt8thNetDisk = new System.Windows.Forms.TextBox();
            this.label137 = new System.Windows.Forms.Label();
            this.txt7rdNetDisk = new System.Windows.Forms.TextBox();
            this.label138 = new System.Windows.Forms.Label();
            this.txt6ndNetDisk = new System.Windows.Forms.TextBox();
            this.label139 = new System.Windows.Forms.Label();
            this.txt5stNetDisk = new System.Windows.Forms.TextBox();
            this.label140 = new System.Windows.Forms.Label();
            this.chkUse8Equ = new System.Windows.Forms.CheckBox();
            this.chkUse7Equ = new System.Windows.Forms.CheckBox();
            this.chkUse6Equ = new System.Windows.Forms.CheckBox();
            this.chkUse5Equ = new System.Windows.Forms.CheckBox();
            this.label30 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.txt4thIp = new System.Windows.Forms.TextBox();
            this.txt3rdIp = new System.Windows.Forms.TextBox();
            this.txt2ndIp = new System.Windows.Forms.TextBox();
            this.txt1stIp = new System.Windows.Forms.TextBox();
            this.txt4thNetDisk = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txt3rdNetDisk = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txt2ndNetDisk = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txt1stNetDisk = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.chkUse4Equ = new System.Windows.Forms.CheckBox();
            this.chkUse3Equ = new System.Windows.Forms.CheckBox();
            this.chkUse2Equ = new System.Windows.Forms.CheckBox();
            this.chkUse1Equ = new System.Windows.Forms.CheckBox();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.label89 = new System.Windows.Forms.Label();
            this.label90 = new System.Windows.Forms.Label();
            this.textBox_serverIP = new System.Windows.Forms.TextBox();
            this.textBox_snCache = new System.Windows.Forms.TextBox();
            this.textBox_serverPort = new System.Windows.Forms.TextBox();
            this.label100 = new System.Windows.Forms.Label();
            this.checkBox_sendStr = new System.Windows.Forms.CheckBox();
            this.txtBarTimeOut = new System.Windows.Forms.TextBox();
            this.label93 = new System.Windows.Forms.Label();
            this.label92 = new System.Windows.Forms.Label();
            this.txtBarLength = new System.Windows.Forms.TextBox();
            this.btnRefreshComport = new System.Windows.Forms.Button();
            this.cbComport = new System.Windows.Forms.ComboBox();
            this.chkUseBarcode = new System.Windows.Forms.CheckBox();
            this.label29 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtWebService = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.chkUseWeb = new System.Windows.Forms.CheckBox();
            this.tabMonitor = new System.Windows.Forms.TabPage();
            this.tableLayoutPanelMain = new System.Windows.Forms.TableLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lstWaitUseSN = new System.Windows.Forms.ListBox();
            this.listSN = new System.Windows.Forms.ListView();
            this.lstTempSN = new System.Windows.Forms.ListBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtSN = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Cb_ChangeLanguage = new System.Windows.Forms.ComboBox();
            this.btnSocketTest = new System.Windows.Forms.Button();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.btn8Equ = new System.Windows.Forms.Button();
            this.btn1Equ = new System.Windows.Forms.Button();
            this.btn2Equ = new System.Windows.Forms.Button();
            this.btn7Equ = new System.Windows.Forms.Button();
            this.btn3Equ = new System.Windows.Forms.Button();
            this.btn4Equ = new System.Windows.Forms.Button();
            this.btn6Equ = new System.Windows.Forms.Button();
            this.btn5Equ = new System.Windows.Forms.Button();
            this.btnCloseBarcode = new System.Windows.Forms.Button();
            this.btnOpenBarcode = new System.Windows.Forms.Button();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.textBox_threadCount = new System.Windows.Forms.TextBox();
            this.label179 = new System.Windows.Forms.Label();
            this.textBox_socket = new System.Windows.Forms.TextBox();
            this.label178 = new System.Windows.Forms.Label();
            this.txtInput8 = new System.Windows.Forms.TextBox();
            this.label129 = new System.Windows.Forms.Label();
            this.txtInput7 = new System.Windows.Forms.TextBox();
            this.label130 = new System.Windows.Forms.Label();
            this.txtInput6 = new System.Windows.Forms.TextBox();
            this.label131 = new System.Windows.Forms.Label();
            this.txtInput5 = new System.Windows.Forms.TextBox();
            this.label132 = new System.Windows.Forms.Label();
            this.txtScan = new System.Windows.Forms.TextBox();
            this.label91 = new System.Windows.Forms.Label();
            this.txtInput4 = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.txtInput3 = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.txtInput2 = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.txtInput1 = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.txtTotalInput = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label125 = new System.Windows.Forms.Label();
            this.txt8thWantDutStatus = new System.Windows.Forms.TextBox();
            this.label126 = new System.Windows.Forms.Label();
            this.txt7rdWantDutStatus = new System.Windows.Forms.TextBox();
            this.txt6ndWantDutStatus = new System.Windows.Forms.TextBox();
            this.label127 = new System.Windows.Forms.Label();
            this.txt5stWantDutStatus = new System.Windows.Forms.TextBox();
            this.label128 = new System.Windows.Forms.Label();
            this.txtInfoTest8Status = new System.Windows.Forms.TextBox();
            this.label119 = new System.Windows.Forms.Label();
            this.txtHaveDut8Status = new System.Windows.Forms.TextBox();
            this.label120 = new System.Windows.Forms.Label();
            this.txtOutOK8Status = new System.Windows.Forms.TextBox();
            this.label121 = new System.Windows.Forms.Label();
            this.txtTestNG8Status = new System.Windows.Forms.TextBox();
            this.label122 = new System.Windows.Forms.Label();
            this.txtTestOK8Status = new System.Windows.Forms.TextBox();
            this.label123 = new System.Windows.Forms.Label();
            this.txtReady8Status = new System.Windows.Forms.TextBox();
            this.label124 = new System.Windows.Forms.Label();
            this.txtInfoTest7Status = new System.Windows.Forms.TextBox();
            this.label113 = new System.Windows.Forms.Label();
            this.txtHaveDut7Status = new System.Windows.Forms.TextBox();
            this.label114 = new System.Windows.Forms.Label();
            this.txtOutOK7Status = new System.Windows.Forms.TextBox();
            this.label115 = new System.Windows.Forms.Label();
            this.txtTestNG7Status = new System.Windows.Forms.TextBox();
            this.label116 = new System.Windows.Forms.Label();
            this.txtTestOK7Status = new System.Windows.Forms.TextBox();
            this.label117 = new System.Windows.Forms.Label();
            this.txtReady7Status = new System.Windows.Forms.TextBox();
            this.label118 = new System.Windows.Forms.Label();
            this.txtInfoTest6Status = new System.Windows.Forms.TextBox();
            this.label107 = new System.Windows.Forms.Label();
            this.txtHaveDut6Status = new System.Windows.Forms.TextBox();
            this.label108 = new System.Windows.Forms.Label();
            this.txtOutOK6Status = new System.Windows.Forms.TextBox();
            this.label109 = new System.Windows.Forms.Label();
            this.txtTestNG6Status = new System.Windows.Forms.TextBox();
            this.label110 = new System.Windows.Forms.Label();
            this.txtTestOK6Status = new System.Windows.Forms.TextBox();
            this.label111 = new System.Windows.Forms.Label();
            this.txtReady6Status = new System.Windows.Forms.TextBox();
            this.label112 = new System.Windows.Forms.Label();
            this.txtInfoTest5Status = new System.Windows.Forms.TextBox();
            this.label99 = new System.Windows.Forms.Label();
            this.txtHaveDut5Status = new System.Windows.Forms.TextBox();
            this.label102 = new System.Windows.Forms.Label();
            this.txtOutOK5Status = new System.Windows.Forms.TextBox();
            this.label103 = new System.Windows.Forms.Label();
            this.txtTestNG5Status = new System.Windows.Forms.TextBox();
            this.label104 = new System.Windows.Forms.Label();
            this.txtTestOK5Status = new System.Windows.Forms.TextBox();
            this.label105 = new System.Windows.Forms.Label();
            this.txtReady5Status = new System.Windows.Forms.TextBox();
            this.label106 = new System.Windows.Forms.Label();
            this.txtInfoTest4Status = new System.Windows.Forms.TextBox();
            this.label85 = new System.Windows.Forms.Label();
            this.txtInfoTest3Status = new System.Windows.Forms.TextBox();
            this.label84 = new System.Windows.Forms.Label();
            this.txtInfoTest2Status = new System.Windows.Forms.TextBox();
            this.label83 = new System.Windows.Forms.Label();
            this.txtInfoTest1Status = new System.Windows.Forms.TextBox();
            this.label82 = new System.Windows.Forms.Label();
            this.txtHaveDut4Status = new System.Windows.Forms.TextBox();
            this.label77 = new System.Windows.Forms.Label();
            this.txtOutOK4Status = new System.Windows.Forms.TextBox();
            this.label78 = new System.Windows.Forms.Label();
            this.txtTestNG4Status = new System.Windows.Forms.TextBox();
            this.label79 = new System.Windows.Forms.Label();
            this.txtTestOK4Status = new System.Windows.Forms.TextBox();
            this.label80 = new System.Windows.Forms.Label();
            this.txtReady4Status = new System.Windows.Forms.TextBox();
            this.label81 = new System.Windows.Forms.Label();
            this.txtHaveDut3Status = new System.Windows.Forms.TextBox();
            this.label72 = new System.Windows.Forms.Label();
            this.txtOutOK3Status = new System.Windows.Forms.TextBox();
            this.label73 = new System.Windows.Forms.Label();
            this.txtTestNG3Status = new System.Windows.Forms.TextBox();
            this.label74 = new System.Windows.Forms.Label();
            this.txtTestOK3Status = new System.Windows.Forms.TextBox();
            this.label75 = new System.Windows.Forms.Label();
            this.txtReady3Status = new System.Windows.Forms.TextBox();
            this.label76 = new System.Windows.Forms.Label();
            this.txtHaveDut2Status = new System.Windows.Forms.TextBox();
            this.label67 = new System.Windows.Forms.Label();
            this.txtOutOK2Status = new System.Windows.Forms.TextBox();
            this.label68 = new System.Windows.Forms.Label();
            this.txtTestNG2Status = new System.Windows.Forms.TextBox();
            this.label69 = new System.Windows.Forms.Label();
            this.txtTestOK2Status = new System.Windows.Forms.TextBox();
            this.label70 = new System.Windows.Forms.Label();
            this.txtReady2Status = new System.Windows.Forms.TextBox();
            this.label71 = new System.Windows.Forms.Label();
            this.txtHaveDut1Status = new System.Windows.Forms.TextBox();
            this.label62 = new System.Windows.Forms.Label();
            this.txtOutOK1Status = new System.Windows.Forms.TextBox();
            this.label63 = new System.Windows.Forms.Label();
            this.txtTestNG1Status = new System.Windows.Forms.TextBox();
            this.label64 = new System.Windows.Forms.Label();
            this.txtTestOK1Status = new System.Windows.Forms.TextBox();
            this.label65 = new System.Windows.Forms.Label();
            this.txtReady1Status = new System.Windows.Forms.TextBox();
            this.label66 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.txtBarocdeStatus = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txt4thWantDutStatus = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.txtInfoRobotStatus = new System.Windows.Forms.TextBox();
            this.txt3rdWantDutStatus = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.txt1stPositionStatus = new System.Windows.Forms.TextBox();
            this.txt2ndWantDutStatus = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.txtUrRunStatus = new System.Windows.Forms.TextBox();
            this.txt1stWantDutStatus = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.btnClearSN = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabPLC = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBox_ss8 = new System.Windows.Forms.TextBox();
            this.label169 = new System.Windows.Forms.Label();
            this.textBox_ss7 = new System.Windows.Forms.TextBox();
            this.label170 = new System.Windows.Forms.Label();
            this.textBox_ss6 = new System.Windows.Forms.TextBox();
            this.label171 = new System.Windows.Forms.Label();
            this.textBox_ss5 = new System.Windows.Forms.TextBox();
            this.label172 = new System.Windows.Forms.Label();
            this.txtInfoTest8 = new System.Windows.Forms.TextBox();
            this.label145 = new System.Windows.Forms.Label();
            this.txtHaveDut8 = new System.Windows.Forms.TextBox();
            this.label146 = new System.Windows.Forms.Label();
            this.txtOutOK8 = new System.Windows.Forms.TextBox();
            this.label147 = new System.Windows.Forms.Label();
            this.txtTestNG8 = new System.Windows.Forms.TextBox();
            this.label148 = new System.Windows.Forms.Label();
            this.txtTestOK8 = new System.Windows.Forms.TextBox();
            this.label149 = new System.Windows.Forms.Label();
            this.txtReady8 = new System.Windows.Forms.TextBox();
            this.label150 = new System.Windows.Forms.Label();
            this.txtInfoTest7 = new System.Windows.Forms.TextBox();
            this.label151 = new System.Windows.Forms.Label();
            this.txtHaveDut7 = new System.Windows.Forms.TextBox();
            this.label152 = new System.Windows.Forms.Label();
            this.txtOutOK7 = new System.Windows.Forms.TextBox();
            this.label153 = new System.Windows.Forms.Label();
            this.txtTestNG7 = new System.Windows.Forms.TextBox();
            this.label154 = new System.Windows.Forms.Label();
            this.txtTestOK7 = new System.Windows.Forms.TextBox();
            this.label155 = new System.Windows.Forms.Label();
            this.txtReady7 = new System.Windows.Forms.TextBox();
            this.label156 = new System.Windows.Forms.Label();
            this.txtInfoTest6 = new System.Windows.Forms.TextBox();
            this.label157 = new System.Windows.Forms.Label();
            this.txtHaveDut6 = new System.Windows.Forms.TextBox();
            this.label158 = new System.Windows.Forms.Label();
            this.txtOutOK6 = new System.Windows.Forms.TextBox();
            this.label159 = new System.Windows.Forms.Label();
            this.txtTestNG6 = new System.Windows.Forms.TextBox();
            this.label160 = new System.Windows.Forms.Label();
            this.txtTestOK6 = new System.Windows.Forms.TextBox();
            this.label161 = new System.Windows.Forms.Label();
            this.txtReady6 = new System.Windows.Forms.TextBox();
            this.label162 = new System.Windows.Forms.Label();
            this.txtInfoTest5 = new System.Windows.Forms.TextBox();
            this.label163 = new System.Windows.Forms.Label();
            this.txtHaveDut5 = new System.Windows.Forms.TextBox();
            this.label164 = new System.Windows.Forms.Label();
            this.txtOutOK5 = new System.Windows.Forms.TextBox();
            this.label165 = new System.Windows.Forms.Label();
            this.txtTestNG5 = new System.Windows.Forms.TextBox();
            this.label166 = new System.Windows.Forms.Label();
            this.txtTestOK5 = new System.Windows.Forms.TextBox();
            this.label167 = new System.Windows.Forms.Label();
            this.txtReady5 = new System.Windows.Forms.TextBox();
            this.label168 = new System.Windows.Forms.Label();
            this.txt8thWantDut = new System.Windows.Forms.TextBox();
            this.label141 = new System.Windows.Forms.Label();
            this.txt7rdWantDut = new System.Windows.Forms.TextBox();
            this.label142 = new System.Windows.Forms.Label();
            this.txt6ndWantDut = new System.Windows.Forms.TextBox();
            this.label143 = new System.Windows.Forms.Label();
            this.txt5stWantDut = new System.Windows.Forms.TextBox();
            this.label144 = new System.Windows.Forms.Label();
            this.textBox_ss4 = new System.Windows.Forms.TextBox();
            this.label97 = new System.Windows.Forms.Label();
            this.textBox_ss3 = new System.Windows.Forms.TextBox();
            this.label96 = new System.Windows.Forms.Label();
            this.textBox_ss2 = new System.Windows.Forms.TextBox();
            this.label95 = new System.Windows.Forms.Label();
            this.textBox_ss1 = new System.Windows.Forms.TextBox();
            this.label94 = new System.Windows.Forms.Label();
            this.textBox_line = new System.Windows.Forms.TextBox();
            this.label88 = new System.Windows.Forms.Label();
            this.textBox_URchange = new System.Windows.Forms.TextBox();
            this.txtInfoTest4 = new System.Windows.Forms.TextBox();
            this.label56 = new System.Windows.Forms.Label();
            this.textBox_status = new System.Windows.Forms.TextBox();
            this.txtHaveDut4 = new System.Windows.Forms.TextBox();
            this.label57 = new System.Windows.Forms.Label();
            this.txtOutOK4 = new System.Windows.Forms.TextBox();
            this.label101 = new System.Windows.Forms.Label();
            this.label98 = new System.Windows.Forms.Label();
            this.label52 = new System.Windows.Forms.Label();
            this.txtTestNG4 = new System.Windows.Forms.TextBox();
            this.label53 = new System.Windows.Forms.Label();
            this.txtTestOK4 = new System.Windows.Forms.TextBox();
            this.label54 = new System.Windows.Forms.Label();
            this.txtReady4 = new System.Windows.Forms.TextBox();
            this.label55 = new System.Windows.Forms.Label();
            this.txtInfoTest3 = new System.Windows.Forms.TextBox();
            this.label50 = new System.Windows.Forms.Label();
            this.txtHaveDut3 = new System.Windows.Forms.TextBox();
            this.label51 = new System.Windows.Forms.Label();
            this.txtOutOK3 = new System.Windows.Forms.TextBox();
            this.label48 = new System.Windows.Forms.Label();
            this.txtTestNG3 = new System.Windows.Forms.TextBox();
            this.label49 = new System.Windows.Forms.Label();
            this.txtTestOK3 = new System.Windows.Forms.TextBox();
            this.label46 = new System.Windows.Forms.Label();
            this.txtReady3 = new System.Windows.Forms.TextBox();
            this.label47 = new System.Windows.Forms.Label();
            this.txtInfoTest2 = new System.Windows.Forms.TextBox();
            this.label42 = new System.Windows.Forms.Label();
            this.txtHaveDut2 = new System.Windows.Forms.TextBox();
            this.label43 = new System.Windows.Forms.Label();
            this.txtOutOK2 = new System.Windows.Forms.TextBox();
            this.label44 = new System.Windows.Forms.Label();
            this.txtTestNG2 = new System.Windows.Forms.TextBox();
            this.label45 = new System.Windows.Forms.Label();
            this.txtTestOK2 = new System.Windows.Forms.TextBox();
            this.label40 = new System.Windows.Forms.Label();
            this.txtReady2 = new System.Windows.Forms.TextBox();
            this.label41 = new System.Windows.Forms.Label();
            this.txtInfoTest1 = new System.Windows.Forms.TextBox();
            this.label39 = new System.Windows.Forms.Label();
            this.txtHaveDut1 = new System.Windows.Forms.TextBox();
            this.label38 = new System.Windows.Forms.Label();
            this.txtOutOK1 = new System.Windows.Forms.TextBox();
            this.label34 = new System.Windows.Forms.Label();
            this.txtTestNG1 = new System.Windows.Forms.TextBox();
            this.label35 = new System.Windows.Forms.Label();
            this.txtTestOK1 = new System.Windows.Forms.TextBox();
            this.label36 = new System.Windows.Forms.Label();
            this.txtReady1 = new System.Windows.Forms.TextBox();
            this.label37 = new System.Windows.Forms.Label();
            this.txt4thWantDut = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txt3rdWantDut = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txt2ndWantDut = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txt1stWantDut = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtUrRun = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txt1stPosition = new System.Windows.Forms.TextBox();
            this.txtInfoRobot = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPLCIP = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.timer_gc = new System.Windows.Forms.Timer(this.components);
            this.panelBanner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picWistronLogo)).BeginInit();
            this.tabSetting.SuspendLayout();
            this.groupBox12.SuspendLayout();
            this.gpb_wifi.SuspendLayout();
            this.groupBox9.SuspendLayout();
            this.groupBox11.SuspendLayout();
            this.groupBox10.SuspendLayout();
            this.groupBox_setModelSize.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_mdoelSize)).BeginInit();
            this.groupBox8.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.tabMonitor.SuspendLayout();
            this.tableLayoutPanelMain.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabPLC.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBanner
            // 
            this.panelBanner.BackColor = System.Drawing.SystemColors.Control;
            this.panelBanner.Controls.Add(this.picWistronLogo);
            this.panelBanner.Controls.Add(this.lblAppName);
            this.panelBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBanner.Location = new System.Drawing.Point(0, 0);
            this.panelBanner.Margin = new System.Windows.Forms.Padding(4);
            this.panelBanner.Name = "panelBanner";
            this.panelBanner.Size = new System.Drawing.Size(1924, 93);
            this.panelBanner.TabIndex = 2;
            // 
            // picWistronLogo
            // 
            this.picWistronLogo.Image = ((System.Drawing.Image)(resources.GetObject("picWistronLogo.Image")));
            this.picWistronLogo.Location = new System.Drawing.Point(299, 4);
            this.picWistronLogo.Margin = new System.Windows.Forms.Padding(4);
            this.picWistronLogo.Name = "picWistronLogo";
            this.picWistronLogo.Size = new System.Drawing.Size(269, 69);
            this.picWistronLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picWistronLogo.TabIndex = 2;
            this.picWistronLogo.TabStop = false;
            // 
            // lblAppName
            // 
            this.lblAppName.AutoSize = true;
            this.lblAppName.Font = new System.Drawing.Font("Calibri", 36F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(107)))), ((int)(((byte)(146)))));
            this.lblAppName.Location = new System.Drawing.Point(576, 4);
            this.lblAppName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(687, 73);
            this.lblAppName.TabIndex = 3;
            this.lblAppName.Text = "FA IO Equipments Monitor";
            // 
            // txtRights
            // 
            this.txtRights.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRights.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRights.Location = new System.Drawing.Point(3, 2265);
            this.txtRights.Margin = new System.Windows.Forms.Padding(4);
            this.txtRights.Name = "txtRights";
            this.txtRights.ReadOnly = true;
            this.txtRights.Size = new System.Drawing.Size(5008, 26);
            this.txtRights.TabIndex = 4;
            this.txtRights.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // richMsg
            // 
            this.richMsg.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.richMsg.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richMsg.Location = new System.Drawing.Point(1456, 100);
            this.richMsg.Margin = new System.Windows.Forms.Padding(4);
            this.richMsg.Name = "richMsg";
            this.richMsg.Size = new System.Drawing.Size(519, 925);
            this.richMsg.TabIndex = 5;
            this.richMsg.Text = "";
            // 
            // label28
            // 
            this.label28.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.Location = new System.Drawing.Point(1452, 77);
            this.label28.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(72, 18);
            this.label28.TabIndex = 15;
            this.label28.Text = "信息列表:";
            // 
            // tabSetting
            // 
            this.tabSetting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.tabSetting.Controls.Add(this.groupBox12);
            this.tabSetting.Controls.Add(this.gpb_wifi);
            this.tabSetting.Controls.Add(this.groupBox9);
            this.tabSetting.Controls.Add(this.groupBox11);
            this.tabSetting.Controls.Add(this.groupBox10);
            this.tabSetting.Controls.Add(this.groupBox_setModelSize);
            this.tabSetting.Controls.Add(this.groupBox8);
            this.tabSetting.Controls.Add(this.groupBox2);
            this.tabSetting.Controls.Add(this.groupBox7);
            this.tabSetting.Controls.Add(this.groupBox3);
            this.tabSetting.Location = new System.Drawing.Point(4, 28);
            this.tabSetting.Margin = new System.Windows.Forms.Padding(4);
            this.tabSetting.Name = "tabSetting";
            this.tabSetting.Padding = new System.Windows.Forms.Padding(4);
            this.tabSetting.Size = new System.Drawing.Size(1420, 913);
            this.tabSetting.TabIndex = 1;
            this.tabSetting.Text = "設置";
            // 
            // groupBox12
            // 
            this.groupBox12.Controls.Add(this.ckb_userinfoSend);
            this.groupBox12.Controls.Add(this.label180);
            this.groupBox12.Controls.Add(this.txb_io_password);
            this.groupBox12.Controls.Add(this.label181);
            this.groupBox12.Controls.Add(this.txb_io_user);
            this.groupBox12.Location = new System.Drawing.Point(7, 837);
            this.groupBox12.Name = "groupBox12";
            this.groupBox12.Size = new System.Drawing.Size(951, 57);
            this.groupBox12.TabIndex = 39;
            this.groupBox12.TabStop = false;
            this.groupBox12.Text = "IO电脑信息";
            // 
            // ckb_userinfoSend
            // 
            this.ckb_userinfoSend.AutoSize = true;
            this.ckb_userinfoSend.Location = new System.Drawing.Point(36, 37);
            this.ckb_userinfoSend.Margin = new System.Windows.Forms.Padding(4);
            this.ckb_userinfoSend.Name = "ckb_userinfoSend";
            this.ckb_userinfoSend.Size = new System.Drawing.Size(134, 20);
            this.ckb_userinfoSend.TabIndex = 39;
            this.ckb_userinfoSend.Text = "用户名密码发送";
            this.ckb_userinfoSend.UseVisualStyleBackColor = true;
            this.ckb_userinfoSend.Click += new System.EventHandler(this.ckb_userinfoSend_Click);
            // 
            // label180
            // 
            this.label180.AutoSize = true;
            this.label180.Location = new System.Drawing.Point(483, 41);
            this.label180.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label180.Name = "label180";
            this.label180.Size = new System.Drawing.Size(40, 16);
            this.label180.TabIndex = 38;
            this.label180.Text = "密码:";
            // 
            // txb_io_password
            // 
            this.txb_io_password.Location = new System.Drawing.Point(581, 35);
            this.txb_io_password.Margin = new System.Windows.Forms.Padding(4);
            this.txb_io_password.Name = "txb_io_password";
            this.txb_io_password.PasswordChar = '*';
            this.txb_io_password.Size = new System.Drawing.Size(143, 22);
            this.txb_io_password.TabIndex = 37;
            this.txb_io_password.Text = "123456";
            this.txb_io_password.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txb_io_password.TextChanged += new System.EventHandler(this.txb_io_password_TextChanged);
            // 
            // label181
            // 
            this.label181.AutoSize = true;
            this.label181.Location = new System.Drawing.Point(207, 41);
            this.label181.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label181.Name = "label181";
            this.label181.Size = new System.Drawing.Size(55, 16);
            this.label181.TabIndex = 36;
            this.label181.Text = "用户名:";
            // 
            // txb_io_user
            // 
            this.txb_io_user.Location = new System.Drawing.Point(305, 35);
            this.txb_io_user.Margin = new System.Windows.Forms.Padding(4);
            this.txb_io_user.Name = "txb_io_user";
            this.txb_io_user.Size = new System.Drawing.Size(142, 22);
            this.txb_io_user.TabIndex = 35;
            this.txb_io_user.Text = "User";
            this.txb_io_user.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txb_io_user.TextChanged += new System.EventHandler(this.txb_io_user_TextChanged);
            // 
            // gpb_wifi
            // 
            this.gpb_wifi.Controls.Add(this.cmbWifiList);
            this.gpb_wifi.Controls.Add(this.label174);
            this.gpb_wifi.Controls.Add(this.txbWifiPassword);
            this.gpb_wifi.Controls.Add(this.label177);
            this.gpb_wifi.Controls.Add(this.txbWifiName);
            this.gpb_wifi.Location = new System.Drawing.Point(616, 777);
            this.gpb_wifi.Name = "gpb_wifi";
            this.gpb_wifi.Size = new System.Drawing.Size(789, 57);
            this.gpb_wifi.TabIndex = 39;
            this.gpb_wifi.TabStop = false;
            this.gpb_wifi.Text = "WIFI自动重连";
            // 
            // cmbWifiList
            // 
            this.cmbWifiList.FormattingEnabled = true;
            this.cmbWifiList.Location = new System.Drawing.Point(17, 23);
            this.cmbWifiList.Margin = new System.Windows.Forms.Padding(4);
            this.cmbWifiList.Name = "cmbWifiList";
            this.cmbWifiList.Size = new System.Drawing.Size(231, 24);
            this.cmbWifiList.TabIndex = 39;
            this.cmbWifiList.SelectedIndexChanged += new System.EventHandler(this.cmbWifiList_SelectedIndexChanged);
            // 
            // label174
            // 
            this.label174.AutoSize = true;
            this.label174.Location = new System.Drawing.Point(584, 28);
            this.label174.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label174.Name = "label174";
            this.label174.Size = new System.Drawing.Size(70, 16);
            this.label174.TabIndex = 38;
            this.label174.Text = "Password:";
            // 
            // txbWifiPassword
            // 
            this.txbWifiPassword.Location = new System.Drawing.Point(652, 21);
            this.txbWifiPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txbWifiPassword.Name = "txbWifiPassword";
            this.txbWifiPassword.Size = new System.Drawing.Size(124, 22);
            this.txbWifiPassword.TabIndex = 37;
            this.txbWifiPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txbWifiPassword.TextChanged += new System.EventHandler(this.txbWifiPassword_TextChanged);
            // 
            // label177
            // 
            this.label177.AutoSize = true;
            this.label177.Location = new System.Drawing.Point(311, 28);
            this.label177.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label177.Name = "label177";
            this.label177.Size = new System.Drawing.Size(32, 16);
            this.label177.TabIndex = 36;
            this.label177.Text = "Wifi:";
            // 
            // txbWifiName
            // 
            this.txbWifiName.Location = new System.Drawing.Point(356, 21);
            this.txbWifiName.Margin = new System.Windows.Forms.Padding(4);
            this.txbWifiName.Name = "txbWifiName";
            this.txbWifiName.Size = new System.Drawing.Size(189, 22);
            this.txbWifiName.TabIndex = 35;
            this.txbWifiName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txbWifiName.TextChanged += new System.EventHandler(this.txbWifiName_TextChanged);
            // 
            // groupBox9
            // 
            this.groupBox9.Controls.Add(this.ckbSnEnable);
            this.groupBox9.Controls.Add(this.label176);
            this.groupBox9.Controls.Add(this.txbSnPort);
            this.groupBox9.Controls.Add(this.label175);
            this.groupBox9.Controls.Add(this.txbSnIP);
            this.groupBox9.Location = new System.Drawing.Point(7, 775);
            this.groupBox9.Name = "groupBox9";
            this.groupBox9.Size = new System.Drawing.Size(604, 57);
            this.groupBox9.TabIndex = 32;
            this.groupBox9.TabStop = false;
            this.groupBox9.Text = "SN比对";
            // 
            // ckbSnEnable
            // 
            this.ckbSnEnable.AutoSize = true;
            this.ckbSnEnable.Location = new System.Drawing.Point(41, 25);
            this.ckbSnEnable.Margin = new System.Windows.Forms.Padding(4);
            this.ckbSnEnable.Name = "ckbSnEnable";
            this.ckbSnEnable.Size = new System.Drawing.Size(108, 20);
            this.ckbSnEnable.TabIndex = 32;
            this.ckbSnEnable.Text = "启用SN比对";
            this.ckbSnEnable.UseVisualStyleBackColor = true;
            this.ckbSnEnable.CheckedChanged += new System.EventHandler(this.ckbSnEnable_CheckedChanged);
            // 
            // label176
            // 
            this.label176.AutoSize = true;
            this.label176.Location = new System.Drawing.Point(431, 28);
            this.label176.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label176.Name = "label176";
            this.label176.Size = new System.Drawing.Size(34, 16);
            this.label176.TabIndex = 38;
            this.label176.Text = "Port:";
            // 
            // txbSnPort
            // 
            this.txbSnPort.Location = new System.Drawing.Point(475, 21);
            this.txbSnPort.Margin = new System.Windows.Forms.Padding(4);
            this.txbSnPort.Name = "txbSnPort";
            this.txbSnPort.Size = new System.Drawing.Size(85, 22);
            this.txbSnPort.TabIndex = 37;
            this.txbSnPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txbSnPort.TextChanged += new System.EventHandler(this.txbSnPort_TextChanged);
            // 
            // label175
            // 
            this.label175.AutoSize = true;
            this.label175.Location = new System.Drawing.Point(207, 28);
            this.label175.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label175.Name = "label175";
            this.label175.Size = new System.Drawing.Size(22, 16);
            this.label175.TabIndex = 36;
            this.label175.Text = "IP:";
            // 
            // txbSnIP
            // 
            this.txbSnIP.Location = new System.Drawing.Point(237, 21);
            this.txbSnIP.Margin = new System.Windows.Forms.Padding(4);
            this.txbSnIP.Name = "txbSnIP";
            this.txbSnIP.Size = new System.Drawing.Size(145, 22);
            this.txbSnIP.TabIndex = 35;
            this.txbSnIP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txbSnIP.TextChanged += new System.EventHandler(this.txbSnIP_TextChanged);
            // 
            // groupBox11
            // 
            this.groupBox11.Controls.Add(this.button3);
            this.groupBox11.Controls.Add(this.checkBox1);
            this.groupBox11.Controls.Add(this.checkBox_LocalDocument);
            this.groupBox11.Controls.Add(this.textBox_RemoteUrl);
            this.groupBox11.Controls.Add(this.label173);
            this.groupBox11.Controls.Add(this.button_EditDocument);
            this.groupBox11.Controls.Add(this.checkBox_RemoteDocument);
            this.groupBox11.Location = new System.Drawing.Point(7, 680);
            this.groupBox11.Name = "groupBox11";
            this.groupBox11.Size = new System.Drawing.Size(1408, 63);
            this.groupBox11.TabIndex = 31;
            this.groupBox11.TabStop = false;
            this.groupBox11.Text = "机种模板匹配";
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(135, 25);
            this.button3.Margin = new System.Windows.Forms.Padding(4);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(147, 37);
            this.button3.TabIndex = 33;
            this.button3.Text = "编辑颜色匹配文档";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(4, 33);
            this.checkBox1.Margin = new System.Windows.Forms.Padding(4);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(119, 20);
            this.checkBox1.TabIndex = 32;
            this.checkBox1.Text = "模板颜色匹配";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.Click += new System.EventHandler(this.checkBox1_Click);
            // 
            // checkBox_LocalDocument
            // 
            this.checkBox_LocalDocument.AutoSize = true;
            this.checkBox_LocalDocument.Location = new System.Drawing.Point(461, 33);
            this.checkBox_LocalDocument.Margin = new System.Windows.Forms.Padding(4);
            this.checkBox_LocalDocument.Name = "checkBox_LocalDocument";
            this.checkBox_LocalDocument.Size = new System.Drawing.Size(119, 20);
            this.checkBox_LocalDocument.TabIndex = 31;
            this.checkBox_LocalDocument.Text = "使用本地文档";
            this.checkBox_LocalDocument.UseVisualStyleBackColor = true;
            this.checkBox_LocalDocument.Click += new System.EventHandler(this.checkBox_LocalDocument_Click);
            // 
            // textBox_RemoteUrl
            // 
            this.textBox_RemoteUrl.Location = new System.Drawing.Point(847, 29);
            this.textBox_RemoteUrl.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_RemoteUrl.Name = "textBox_RemoteUrl";
            this.textBox_RemoteUrl.Size = new System.Drawing.Size(551, 22);
            this.textBox_RemoteUrl.TabIndex = 18;
            this.textBox_RemoteUrl.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox_RemoteUrl.TextChanged += new System.EventHandler(this.textBox_RemoteUrl_TextChanged);
            // 
            // label173
            // 
            this.label173.AutoSize = true;
            this.label173.Location = new System.Drawing.Point(733, 36);
            this.label173.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label173.Name = "label173";
            this.label173.Size = new System.Drawing.Size(97, 16);
            this.label173.TabIndex = 17;
            this.label173.Text = "远程文档URL:";
            // 
            // button_EditDocument
            // 
            this.button_EditDocument.Location = new System.Drawing.Point(337, 25);
            this.button_EditDocument.Margin = new System.Windows.Forms.Padding(4);
            this.button_EditDocument.Name = "button_EditDocument";
            this.button_EditDocument.Size = new System.Drawing.Size(115, 37);
            this.button_EditDocument.TabIndex = 30;
            this.button_EditDocument.Text = "编辑模板文档";
            this.button_EditDocument.UseVisualStyleBackColor = true;
            this.button_EditDocument.Click += new System.EventHandler(this.button_EditDocument_Click);
            // 
            // checkBox_RemoteDocument
            // 
            this.checkBox_RemoteDocument.AutoSize = true;
            this.checkBox_RemoteDocument.Location = new System.Drawing.Point(597, 33);
            this.checkBox_RemoteDocument.Margin = new System.Windows.Forms.Padding(4);
            this.checkBox_RemoteDocument.Name = "checkBox_RemoteDocument";
            this.checkBox_RemoteDocument.Size = new System.Drawing.Size(119, 20);
            this.checkBox_RemoteDocument.TabIndex = 29;
            this.checkBox_RemoteDocument.Text = "使用远程文档";
            this.checkBox_RemoteDocument.UseVisualStyleBackColor = true;
            this.checkBox_RemoteDocument.Click += new System.EventHandler(this.checkBox_RemoteDocument_Click);
            // 
            // groupBox10
            // 
            this.groupBox10.Controls.Add(this.button2);
            this.groupBox10.Controls.Add(this.checkBox_tcp);
            this.groupBox10.Controls.Add(this.button1);
            this.groupBox10.Location = new System.Drawing.Point(19, 21);
            this.groupBox10.Name = "groupBox10";
            this.groupBox10.Size = new System.Drawing.Size(776, 63);
            this.groupBox10.TabIndex = 30;
            this.groupBox10.TabStop = false;
            this.groupBox10.Text = "TCP通信scanner测试";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(537, 25);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(100, 31);
            this.button2.TabIndex = 30;
            this.button2.Text = "触发相机";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // checkBox_tcp
            // 
            this.checkBox_tcp.AutoSize = true;
            this.checkBox_tcp.Location = new System.Drawing.Point(45, 31);
            this.checkBox_tcp.Margin = new System.Windows.Forms.Padding(4);
            this.checkBox_tcp.Name = "checkBox_tcp";
            this.checkBox_tcp.Size = new System.Drawing.Size(166, 20);
            this.checkBox_tcp.TabIndex = 29;
            this.checkBox_tcp.Text = "Scanner啓用TCP通信";
            this.checkBox_tcp.UseVisualStyleBackColor = true;
            this.checkBox_tcp.CheckedChanged += new System.EventHandler(this.checkBox_tcp_CheckedChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(292, 27);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 31);
            this.button1.TabIndex = 29;
            this.button1.Text = "连接相机";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox_setModelSize
            // 
            this.groupBox_setModelSize.Controls.Add(this.button_add);
            this.groupBox_setModelSize.Controls.Add(this.dataGridView_mdoelSize);
            this.groupBox_setModelSize.Controls.Add(this.textBox_size);
            this.groupBox_setModelSize.Controls.Add(this.label87);
            this.groupBox_setModelSize.Controls.Add(this.textBox_model);
            this.groupBox_setModelSize.Controls.Add(this.label86);
            this.groupBox_setModelSize.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox_setModelSize.Location = new System.Drawing.Point(800, 21);
            this.groupBox_setModelSize.Name = "groupBox_setModelSize";
            this.groupBox_setModelSize.Size = new System.Drawing.Size(600, 393);
            this.groupBox_setModelSize.TabIndex = 26;
            this.groupBox_setModelSize.TabStop = false;
            this.groupBox_setModelSize.Text = "ModelSizeSetting";
            // 
            // button_add
            // 
            this.button_add.Location = new System.Drawing.Point(481, 28);
            this.button_add.Name = "button_add";
            this.button_add.Size = new System.Drawing.Size(83, 43);
            this.button_add.TabIndex = 35;
            this.button_add.Text = "添加";
            this.button_add.UseVisualStyleBackColor = true;
            this.button_add.Click += new System.EventHandler(this.button_add_Click);
            // 
            // dataGridView_mdoelSize
            // 
            this.dataGridView_mdoelSize.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_mdoelSize.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dataGridView_mdoelSize.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_mdoelSize.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Model,
            this.data_Size,
            this.operation});
            this.dataGridView_mdoelSize.Location = new System.Drawing.Point(0, 81);
            this.dataGridView_mdoelSize.Name = "dataGridView_mdoelSize";
            this.dataGridView_mdoelSize.RowHeadersWidth = 51;
            this.dataGridView_mdoelSize.RowTemplate.Height = 27;
            this.dataGridView_mdoelSize.Size = new System.Drawing.Size(583, 312);
            this.dataGridView_mdoelSize.TabIndex = 34;
            this.dataGridView_mdoelSize.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_mdoelSize_CellContentClick);
            this.dataGridView_mdoelSize.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView_mdoelSize_CellFormatting);
            this.dataGridView_mdoelSize.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_mdoelSize_CellValueChanged);
            this.dataGridView_mdoelSize.RowStateChanged += new System.Windows.Forms.DataGridViewRowStateChangedEventHandler(this.dataGridView_mdoelSize_RowStateChanged);
            // 
            // Model
            // 
            this.Model.DataPropertyName = "Name";
            this.Model.HeaderText = "Model";
            this.Model.MinimumWidth = 6;
            this.Model.Name = "Model";
            // 
            // data_Size
            // 
            this.data_Size.DataPropertyName = "Size";
            this.data_Size.HeaderText = "Size";
            this.data_Size.MinimumWidth = 6;
            this.data_Size.Name = "data_Size";
            // 
            // operation
            // 
            this.operation.HeaderText = "操作";
            this.operation.MinimumWidth = 6;
            this.operation.Name = "operation";
            // 
            // textBox_size
            // 
            this.textBox_size.Location = new System.Drawing.Point(301, 40);
            this.textBox_size.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_size.Name = "textBox_size";
            this.textBox_size.Size = new System.Drawing.Size(101, 26);
            this.textBox_size.TabIndex = 33;
            this.textBox_size.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label87
            // 
            this.label87.AutoSize = true;
            this.label87.Location = new System.Drawing.Point(253, 44);
            this.label87.Name = "label87";
            this.label87.Size = new System.Drawing.Size(37, 18);
            this.label87.TabIndex = 32;
            this.label87.Text = "Size:";
            // 
            // textBox_model
            // 
            this.textBox_model.Location = new System.Drawing.Point(65, 40);
            this.textBox_model.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_model.Name = "textBox_model";
            this.textBox_model.Size = new System.Drawing.Size(97, 26);
            this.textBox_model.TabIndex = 31;
            this.textBox_model.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label86
            // 
            this.label86.AutoSize = true;
            this.label86.Location = new System.Drawing.Point(8, 44);
            this.label86.Name = "label86";
            this.label86.Size = new System.Drawing.Size(52, 18);
            this.label86.TabIndex = 0;
            this.label86.Text = "Model:";
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.btn_ConnectMysqlTest);
            this.groupBox8.Controls.Add(this.txtDBName);
            this.groupBox8.Controls.Add(this.label61);
            this.groupBox8.Controls.Add(this.txtPassword);
            this.groupBox8.Controls.Add(this.label60);
            this.groupBox8.Controls.Add(this.label59);
            this.groupBox8.Controls.Add(this.txtDBID);
            this.groupBox8.Controls.Add(this.label58);
            this.groupBox8.Controls.Add(this.txtDBIP);
            this.groupBox8.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox8.Location = new System.Drawing.Point(481, 180);
            this.groupBox8.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox8.Size = new System.Drawing.Size(292, 235);
            this.groupBox8.TabIndex = 25;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "Database Setting";
            // 
            // btn_ConnectMysqlTest
            // 
            this.btn_ConnectMysqlTest.Location = new System.Drawing.Point(120, 196);
            this.btn_ConnectMysqlTest.Margin = new System.Windows.Forms.Padding(4);
            this.btn_ConnectMysqlTest.Name = "btn_ConnectMysqlTest";
            this.btn_ConnectMysqlTest.Size = new System.Drawing.Size(147, 31);
            this.btn_ConnectMysqlTest.TabIndex = 31;
            this.btn_ConnectMysqlTest.Text = "数据库连接测试";
            this.btn_ConnectMysqlTest.UseVisualStyleBackColor = true;
            this.btn_ConnectMysqlTest.Click += new System.EventHandler(this.btn_ConnectMysqlTest_Click);
            // 
            // txtDBName
            // 
            this.txtDBName.Location = new System.Drawing.Point(120, 149);
            this.txtDBName.Margin = new System.Windows.Forms.Padding(4);
            this.txtDBName.Name = "txtDBName";
            this.txtDBName.Size = new System.Drawing.Size(145, 26);
            this.txtDBName.TabIndex = 38;
            this.txtDBName.Text = "iotest";
            this.txtDBName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDBName.TextChanged += new System.EventHandler(this.txtDBName_TextChanged);
            // 
            // label61
            // 
            this.label61.AutoSize = true;
            this.label61.Location = new System.Drawing.Point(29, 155);
            this.label61.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label61.Name = "label61";
            this.label61.Size = new System.Drawing.Size(69, 18);
            this.label61.TabIndex = 37;
            this.label61.Text = "DB Name:";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(120, 112);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(145, 26);
            this.txtPassword.TabIndex = 36;
            this.txtPassword.Text = "123456";
            this.txtPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPassword.TextChanged += new System.EventHandler(this.txtPassword_TextChanged);
            // 
            // label60
            // 
            this.label60.AutoSize = true;
            this.label60.Location = new System.Drawing.Point(29, 117);
            this.label60.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label60.Name = "label60";
            this.label60.Size = new System.Drawing.Size(71, 18);
            this.label60.TabIndex = 35;
            this.label60.Text = "Password:";
            // 
            // label59
            // 
            this.label59.AutoSize = true;
            this.label59.Location = new System.Drawing.Point(49, 83);
            this.label59.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label59.Name = "label59";
            this.label59.Size = new System.Drawing.Size(45, 18);
            this.label59.TabIndex = 34;
            this.label59.Text = "DB ID:";
            // 
            // txtDBID
            // 
            this.txtDBID.Location = new System.Drawing.Point(120, 75);
            this.txtDBID.Margin = new System.Windows.Forms.Padding(4);
            this.txtDBID.Name = "txtDBID";
            this.txtDBID.Size = new System.Drawing.Size(145, 26);
            this.txtDBID.TabIndex = 33;
            this.txtDBID.Text = "root";
            this.txtDBID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDBID.TextChanged += new System.EventHandler(this.txtDBID_TextChanged);
            // 
            // label58
            // 
            this.label58.AutoSize = true;
            this.label58.Location = new System.Drawing.Point(49, 43);
            this.label58.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label58.Name = "label58";
            this.label58.Size = new System.Drawing.Size(44, 18);
            this.label58.TabIndex = 32;
            this.label58.Text = "DB IP:";
            // 
            // txtDBIP
            // 
            this.txtDBIP.Location = new System.Drawing.Point(120, 37);
            this.txtDBIP.Margin = new System.Windows.Forms.Padding(4);
            this.txtDBIP.Name = "txtDBIP";
            this.txtDBIP.Size = new System.Drawing.Size(145, 26);
            this.txtDBIP.TabIndex = 31;
            this.txtDBIP.Text = "127.0.0.1";
            this.txtDBIP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDBIP.TextChanged += new System.EventHandler(this.txtDBIP_TextChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.checkBox_SocketSendIP);
            this.groupBox2.Controls.Add(this.label133);
            this.groupBox2.Controls.Add(this.label134);
            this.groupBox2.Controls.Add(this.label135);
            this.groupBox2.Controls.Add(this.label136);
            this.groupBox2.Controls.Add(this.txt8thIp);
            this.groupBox2.Controls.Add(this.txt7rdIp);
            this.groupBox2.Controls.Add(this.txt6ndIp);
            this.groupBox2.Controls.Add(this.checkBox_checkBC);
            this.groupBox2.Controls.Add(this.checkBox_dip);
            this.groupBox2.Controls.Add(this.checkBox_bystation);
            this.groupBox2.Controls.Add(this.txt5stIp);
            this.groupBox2.Controls.Add(this.txt8thNetDisk);
            this.groupBox2.Controls.Add(this.label137);
            this.groupBox2.Controls.Add(this.txt7rdNetDisk);
            this.groupBox2.Controls.Add(this.label138);
            this.groupBox2.Controls.Add(this.txt6ndNetDisk);
            this.groupBox2.Controls.Add(this.label139);
            this.groupBox2.Controls.Add(this.txt5stNetDisk);
            this.groupBox2.Controls.Add(this.label140);
            this.groupBox2.Controls.Add(this.chkUse8Equ);
            this.groupBox2.Controls.Add(this.chkUse7Equ);
            this.groupBox2.Controls.Add(this.chkUse6Equ);
            this.groupBox2.Controls.Add(this.chkUse5Equ);
            this.groupBox2.Controls.Add(this.label30);
            this.groupBox2.Controls.Add(this.label31);
            this.groupBox2.Controls.Add(this.label32);
            this.groupBox2.Controls.Add(this.label33);
            this.groupBox2.Controls.Add(this.txt4thIp);
            this.groupBox2.Controls.Add(this.txt3rdIp);
            this.groupBox2.Controls.Add(this.txt2ndIp);
            this.groupBox2.Controls.Add(this.txt1stIp);
            this.groupBox2.Controls.Add(this.txt4thNetDisk);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.txt3rdNetDisk);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.txt2ndNetDisk);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.txt1stNetDisk);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.chkUse4Equ);
            this.groupBox2.Controls.Add(this.chkUse3Equ);
            this.groupBox2.Controls.Add(this.chkUse2Equ);
            this.groupBox2.Controls.Add(this.chkUse1Equ);
            this.groupBox2.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(16, 441);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(1389, 220);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "IO Equipments Setting";
            // 
            // checkBox_SocketSendIP
            // 
            this.checkBox_SocketSendIP.AutoSize = true;
            this.checkBox_SocketSendIP.Location = new System.Drawing.Point(1215, 127);
            this.checkBox_SocketSendIP.Margin = new System.Windows.Forms.Padding(4);
            this.checkBox_SocketSendIP.Name = "checkBox_SocketSendIP";
            this.checkBox_SocketSendIP.Size = new System.Drawing.Size(147, 22);
            this.checkBox_SocketSendIP.TabIndex = 54;
            this.checkBox_SocketSendIP.Text = "分配IP到被测电脑";
            this.checkBox_SocketSendIP.UseVisualStyleBackColor = true;
            this.checkBox_SocketSendIP.CheckedChanged += new System.EventHandler(this.checkBox_SocketSendIP_CheckedChanged);
            // 
            // label133
            // 
            this.label133.AutoSize = true;
            this.label133.Location = new System.Drawing.Point(961, 170);
            this.label133.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label133.Name = "label133";
            this.label133.Size = new System.Drawing.Size(76, 18);
            this.label133.TabIndex = 53;
            this.label133.Text = "8號機器IP:";
            // 
            // label134
            // 
            this.label134.AutoSize = true;
            this.label134.Location = new System.Drawing.Point(961, 125);
            this.label134.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label134.Name = "label134";
            this.label134.Size = new System.Drawing.Size(76, 18);
            this.label134.TabIndex = 52;
            this.label134.Text = "7號機器IP:";
            // 
            // label135
            // 
            this.label135.AutoSize = true;
            this.label135.Location = new System.Drawing.Point(961, 77);
            this.label135.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label135.Name = "label135";
            this.label135.Size = new System.Drawing.Size(76, 18);
            this.label135.TabIndex = 51;
            this.label135.Text = "6號機器IP:";
            // 
            // label136
            // 
            this.label136.AutoSize = true;
            this.label136.Location = new System.Drawing.Point(961, 28);
            this.label136.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label136.Name = "label136";
            this.label136.Size = new System.Drawing.Size(76, 18);
            this.label136.TabIndex = 50;
            this.label136.Text = "5號機器IP:";
            // 
            // txt8thIp
            // 
            this.txt8thIp.Location = new System.Drawing.Point(1045, 168);
            this.txt8thIp.Margin = new System.Windows.Forms.Padding(4);
            this.txt8thIp.Name = "txt8thIp";
            this.txt8thIp.Size = new System.Drawing.Size(145, 26);
            this.txt8thIp.TabIndex = 49;
            this.txt8thIp.Text = "172.15.1.9";
            this.txt8thIp.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt8thIp.TextChanged += new System.EventHandler(this.txt8thIp_TextChanged);
            // 
            // txt7rdIp
            // 
            this.txt7rdIp.Location = new System.Drawing.Point(1045, 121);
            this.txt7rdIp.Margin = new System.Windows.Forms.Padding(4);
            this.txt7rdIp.Name = "txt7rdIp";
            this.txt7rdIp.Size = new System.Drawing.Size(145, 26);
            this.txt7rdIp.TabIndex = 48;
            this.txt7rdIp.Text = "172.15.1.8";
            this.txt7rdIp.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt7rdIp.TextChanged += new System.EventHandler(this.txt7rdIp_TextChanged);
            // 
            // txt6ndIp
            // 
            this.txt6ndIp.Location = new System.Drawing.Point(1045, 71);
            this.txt6ndIp.Margin = new System.Windows.Forms.Padding(4);
            this.txt6ndIp.Name = "txt6ndIp";
            this.txt6ndIp.Size = new System.Drawing.Size(145, 26);
            this.txt6ndIp.TabIndex = 47;
            this.txt6ndIp.Text = "172.15.1.7";
            this.txt6ndIp.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt6ndIp.TextChanged += new System.EventHandler(this.txt6ndIp_TextChanged);
            // 
            // checkBox_checkBC
            // 
            this.checkBox_checkBC.AutoSize = true;
            this.checkBox_checkBC.Location = new System.Drawing.Point(1215, 175);
            this.checkBox_checkBC.Margin = new System.Windows.Forms.Padding(4);
            this.checkBox_checkBC.Name = "checkBox_checkBC";
            this.checkBox_checkBC.Size = new System.Drawing.Size(137, 22);
            this.checkBox_checkBC.TabIndex = 33;
            this.checkBox_checkBC.Text = " 过滤IO站二维码";
            this.checkBox_checkBC.UseVisualStyleBackColor = true;
            this.checkBox_checkBC.CheckedChanged += new System.EventHandler(this.checkBox_checkBC_CheckedChanged);
            // 
            // checkBox_dip
            // 
            this.checkBox_dip.AutoSize = true;
            this.checkBox_dip.Location = new System.Drawing.Point(1215, 75);
            this.checkBox_dip.Margin = new System.Windows.Forms.Padding(4);
            this.checkBox_dip.Name = "checkBox_dip";
            this.checkBox_dip.Size = new System.Drawing.Size(132, 22);
            this.checkBox_dip.TabIndex = 32;
            this.checkBox_dip.Text = "分配IP到数据库";
            this.checkBox_dip.UseVisualStyleBackColor = true;
            this.checkBox_dip.CheckedChanged += new System.EventHandler(this.checkBox_dip_CheckedChanged);
            // 
            // checkBox_bystation
            // 
            this.checkBox_bystation.AutoSize = true;
            this.checkBox_bystation.Location = new System.Drawing.Point(1215, 24);
            this.checkBox_bystation.Margin = new System.Windows.Forms.Padding(4);
            this.checkBox_bystation.Name = "checkBox_bystation";
            this.checkBox_bystation.Size = new System.Drawing.Size(142, 22);
            this.checkBox_bystation.TabIndex = 31;
            this.checkBox_bystation.Text = "按站發送ATS模板";
            this.checkBox_bystation.UseVisualStyleBackColor = true;
            this.checkBox_bystation.CheckedChanged += new System.EventHandler(this.checkBox_bystation_CheckedChanged);
            // 
            // txt5stIp
            // 
            this.txt5stIp.Location = new System.Drawing.Point(1045, 23);
            this.txt5stIp.Margin = new System.Windows.Forms.Padding(4);
            this.txt5stIp.Name = "txt5stIp";
            this.txt5stIp.Size = new System.Drawing.Size(145, 26);
            this.txt5stIp.TabIndex = 46;
            this.txt5stIp.Text = "172.15.1.6";
            this.txt5stIp.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt5stIp.TextChanged += new System.EventHandler(this.txt5stIp_TextChanged);
            // 
            // txt8thNetDisk
            // 
            this.txt8thNetDisk.Location = new System.Drawing.Point(839, 169);
            this.txt8thNetDisk.Margin = new System.Windows.Forms.Padding(4);
            this.txt8thNetDisk.Name = "txt8thNetDisk";
            this.txt8thNetDisk.Size = new System.Drawing.Size(101, 26);
            this.txt8thNetDisk.TabIndex = 45;
            this.txt8thNetDisk.Text = "W:";
            this.txt8thNetDisk.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt8thNetDisk.TextChanged += new System.EventHandler(this.txt8rdNetDisk_TextChanged);
            // 
            // label137
            // 
            this.label137.AutoSize = true;
            this.label137.Location = new System.Drawing.Point(729, 170);
            this.label137.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label137.Name = "label137";
            this.label137.Size = new System.Drawing.Size(94, 18);
            this.label137.TabIndex = 44;
            this.label137.Text = "8號機器網槃:";
            // 
            // txt7rdNetDisk
            // 
            this.txt7rdNetDisk.Location = new System.Drawing.Point(839, 123);
            this.txt7rdNetDisk.Margin = new System.Windows.Forms.Padding(4);
            this.txt7rdNetDisk.Name = "txt7rdNetDisk";
            this.txt7rdNetDisk.Size = new System.Drawing.Size(101, 26);
            this.txt7rdNetDisk.TabIndex = 43;
            this.txt7rdNetDisk.Text = "V:";
            this.txt7rdNetDisk.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt7rdNetDisk.TextChanged += new System.EventHandler(this.txt7rdNetDisk_TextChanged);
            // 
            // label138
            // 
            this.label138.AutoSize = true;
            this.label138.Location = new System.Drawing.Point(729, 125);
            this.label138.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label138.Name = "label138";
            this.label138.Size = new System.Drawing.Size(94, 18);
            this.label138.TabIndex = 42;
            this.label138.Text = "7號機器網槃:";
            // 
            // txt6ndNetDisk
            // 
            this.txt6ndNetDisk.Location = new System.Drawing.Point(839, 72);
            this.txt6ndNetDisk.Margin = new System.Windows.Forms.Padding(4);
            this.txt6ndNetDisk.Name = "txt6ndNetDisk";
            this.txt6ndNetDisk.Size = new System.Drawing.Size(101, 26);
            this.txt6ndNetDisk.TabIndex = 41;
            this.txt6ndNetDisk.Text = "U:";
            this.txt6ndNetDisk.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt6ndNetDisk.TextChanged += new System.EventHandler(this.txt6ndNetDisk_TextChanged);
            // 
            // label139
            // 
            this.label139.AutoSize = true;
            this.label139.Location = new System.Drawing.Point(729, 76);
            this.label139.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label139.Name = "label139";
            this.label139.Size = new System.Drawing.Size(94, 18);
            this.label139.TabIndex = 40;
            this.label139.Text = "6號機器網槃:";
            // 
            // txt5stNetDisk
            // 
            this.txt5stNetDisk.BackColor = System.Drawing.SystemColors.Window;
            this.txt5stNetDisk.Location = new System.Drawing.Point(839, 24);
            this.txt5stNetDisk.Margin = new System.Windows.Forms.Padding(4);
            this.txt5stNetDisk.Name = "txt5stNetDisk";
            this.txt5stNetDisk.Size = new System.Drawing.Size(101, 26);
            this.txt5stNetDisk.TabIndex = 39;
            this.txt5stNetDisk.Text = "T:";
            this.txt5stNetDisk.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt5stNetDisk.TextChanged += new System.EventHandler(this.txt5stNetDisk_TextChanged);
            // 
            // label140
            // 
            this.label140.AutoSize = true;
            this.label140.Location = new System.Drawing.Point(729, 29);
            this.label140.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label140.Name = "label140";
            this.label140.Size = new System.Drawing.Size(94, 18);
            this.label140.TabIndex = 38;
            this.label140.Text = "5號機器網槃:";
            // 
            // chkUse8Equ
            // 
            this.chkUse8Equ.AutoSize = true;
            this.chkUse8Equ.Location = new System.Drawing.Point(604, 169);
            this.chkUse8Equ.Margin = new System.Windows.Forms.Padding(4);
            this.chkUse8Equ.Name = "chkUse8Equ";
            this.chkUse8Equ.Size = new System.Drawing.Size(112, 22);
            this.chkUse8Equ.TabIndex = 37;
            this.chkUse8Equ.Text = "啓用8號機器";
            this.chkUse8Equ.UseVisualStyleBackColor = true;
            this.chkUse8Equ.CheckedChanged += new System.EventHandler(this.chkUse8Equ_CheckedChanged);
            // 
            // chkUse7Equ
            // 
            this.chkUse7Equ.AutoSize = true;
            this.chkUse7Equ.Location = new System.Drawing.Point(604, 124);
            this.chkUse7Equ.Margin = new System.Windows.Forms.Padding(4);
            this.chkUse7Equ.Name = "chkUse7Equ";
            this.chkUse7Equ.Size = new System.Drawing.Size(112, 22);
            this.chkUse7Equ.TabIndex = 36;
            this.chkUse7Equ.Text = "啓用7號機器";
            this.chkUse7Equ.UseVisualStyleBackColor = true;
            this.chkUse7Equ.CheckedChanged += new System.EventHandler(this.chkUse7Equ_CheckedChanged);
            // 
            // chkUse6Equ
            // 
            this.chkUse6Equ.AutoSize = true;
            this.chkUse6Equ.Location = new System.Drawing.Point(604, 75);
            this.chkUse6Equ.Margin = new System.Windows.Forms.Padding(4);
            this.chkUse6Equ.Name = "chkUse6Equ";
            this.chkUse6Equ.Size = new System.Drawing.Size(112, 22);
            this.chkUse6Equ.TabIndex = 35;
            this.chkUse6Equ.Text = "啓用6號機器";
            this.chkUse6Equ.UseVisualStyleBackColor = true;
            this.chkUse6Equ.CheckedChanged += new System.EventHandler(this.chkUse6Equ_CheckedChanged);
            // 
            // chkUse5Equ
            // 
            this.chkUse5Equ.AutoSize = true;
            this.chkUse5Equ.Location = new System.Drawing.Point(604, 28);
            this.chkUse5Equ.Margin = new System.Windows.Forms.Padding(4);
            this.chkUse5Equ.Name = "chkUse5Equ";
            this.chkUse5Equ.Size = new System.Drawing.Size(112, 22);
            this.chkUse5Equ.TabIndex = 34;
            this.chkUse5Equ.Text = "啓用5號機器";
            this.chkUse5Equ.UseVisualStyleBackColor = true;
            this.chkUse5Equ.CheckedChanged += new System.EventHandler(this.chkUse5Equ_CheckedChanged);
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Location = new System.Drawing.Point(360, 175);
            this.label30.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(76, 18);
            this.label30.TabIndex = 30;
            this.label30.Text = "4號機器IP:";
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(360, 128);
            this.label31.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(76, 18);
            this.label31.TabIndex = 29;
            this.label31.Text = "3號機器IP:";
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(360, 77);
            this.label32.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(76, 18);
            this.label32.TabIndex = 28;
            this.label32.Text = "2號機器IP:";
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Location = new System.Drawing.Point(360, 29);
            this.label33.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(76, 18);
            this.label33.TabIndex = 27;
            this.label33.Text = "1號機器IP:";
            // 
            // txt4thIp
            // 
            this.txt4thIp.Location = new System.Drawing.Point(443, 169);
            this.txt4thIp.Margin = new System.Windows.Forms.Padding(4);
            this.txt4thIp.Name = "txt4thIp";
            this.txt4thIp.Size = new System.Drawing.Size(145, 26);
            this.txt4thIp.TabIndex = 26;
            this.txt4thIp.Text = "172.15.1.5";
            this.txt4thIp.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt4thIp.TextChanged += new System.EventHandler(this.txt4thIp_TextChanged);
            // 
            // txt3rdIp
            // 
            this.txt3rdIp.Location = new System.Drawing.Point(443, 123);
            this.txt3rdIp.Margin = new System.Windows.Forms.Padding(4);
            this.txt3rdIp.Name = "txt3rdIp";
            this.txt3rdIp.Size = new System.Drawing.Size(145, 26);
            this.txt3rdIp.TabIndex = 25;
            this.txt3rdIp.Text = "172.15.1.4";
            this.txt3rdIp.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt3rdIp.TextChanged += new System.EventHandler(this.txt3rdIp_TextChanged);
            // 
            // txt2ndIp
            // 
            this.txt2ndIp.Location = new System.Drawing.Point(443, 72);
            this.txt2ndIp.Margin = new System.Windows.Forms.Padding(4);
            this.txt2ndIp.Name = "txt2ndIp";
            this.txt2ndIp.Size = new System.Drawing.Size(145, 26);
            this.txt2ndIp.TabIndex = 24;
            this.txt2ndIp.Text = "172.15.1.3";
            this.txt2ndIp.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt2ndIp.TextChanged += new System.EventHandler(this.txt2ndIp_TextChanged);
            // 
            // txt1stIp
            // 
            this.txt1stIp.Location = new System.Drawing.Point(443, 24);
            this.txt1stIp.Margin = new System.Windows.Forms.Padding(4);
            this.txt1stIp.Name = "txt1stIp";
            this.txt1stIp.Size = new System.Drawing.Size(145, 26);
            this.txt1stIp.TabIndex = 23;
            this.txt1stIp.Text = "172.15.1.2";
            this.txt1stIp.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt1stIp.TextChanged += new System.EventHandler(this.txt1stIp_TextChanged);
            // 
            // txt4thNetDisk
            // 
            this.txt4thNetDisk.Location = new System.Drawing.Point(241, 169);
            this.txt4thNetDisk.Margin = new System.Windows.Forms.Padding(4);
            this.txt4thNetDisk.Name = "txt4thNetDisk";
            this.txt4thNetDisk.Size = new System.Drawing.Size(101, 26);
            this.txt4thNetDisk.TabIndex = 22;
            this.txt4thNetDisk.Text = "Z:";
            this.txt4thNetDisk.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt4thNetDisk.TextChanged += new System.EventHandler(this.txt4rdNetDisk_TextChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(140, 176);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(94, 18);
            this.label12.TabIndex = 21;
            this.label12.Text = "4號機器網槃:";
            // 
            // txt3rdNetDisk
            // 
            this.txt3rdNetDisk.Location = new System.Drawing.Point(241, 123);
            this.txt3rdNetDisk.Margin = new System.Windows.Forms.Padding(4);
            this.txt3rdNetDisk.Name = "txt3rdNetDisk";
            this.txt3rdNetDisk.Size = new System.Drawing.Size(101, 26);
            this.txt3rdNetDisk.TabIndex = 20;
            this.txt3rdNetDisk.Text = "Y:";
            this.txt3rdNetDisk.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt3rdNetDisk.TextChanged += new System.EventHandler(this.txt3rdNetDisk_TextChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(140, 129);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(94, 18);
            this.label11.TabIndex = 19;
            this.label11.Text = "3號機器網槃:";
            // 
            // txt2ndNetDisk
            // 
            this.txt2ndNetDisk.Location = new System.Drawing.Point(241, 72);
            this.txt2ndNetDisk.Margin = new System.Windows.Forms.Padding(4);
            this.txt2ndNetDisk.Name = "txt2ndNetDisk";
            this.txt2ndNetDisk.Size = new System.Drawing.Size(101, 26);
            this.txt2ndNetDisk.TabIndex = 18;
            this.txt2ndNetDisk.Text = "X:";
            this.txt2ndNetDisk.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt2ndNetDisk.TextChanged += new System.EventHandler(this.txt2ndNetDisk_TextChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(140, 79);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(94, 18);
            this.label10.TabIndex = 17;
            this.label10.Text = "2號機器網槃:";
            // 
            // txt1stNetDisk
            // 
            this.txt1stNetDisk.Location = new System.Drawing.Point(241, 24);
            this.txt1stNetDisk.Margin = new System.Windows.Forms.Padding(4);
            this.txt1stNetDisk.Name = "txt1stNetDisk";
            this.txt1stNetDisk.Size = new System.Drawing.Size(101, 26);
            this.txt1stNetDisk.TabIndex = 16;
            this.txt1stNetDisk.Text = "Y:";
            this.txt1stNetDisk.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt1stNetDisk.TextChanged += new System.EventHandler(this.txt1stNetDisk_TextChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(140, 31);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(94, 18);
            this.label9.TabIndex = 15;
            this.label9.Text = "1號機器網槃:";
            // 
            // chkUse4Equ
            // 
            this.chkUse4Equ.AutoSize = true;
            this.chkUse4Equ.Location = new System.Drawing.Point(13, 171);
            this.chkUse4Equ.Margin = new System.Windows.Forms.Padding(4);
            this.chkUse4Equ.Name = "chkUse4Equ";
            this.chkUse4Equ.Size = new System.Drawing.Size(112, 22);
            this.chkUse4Equ.TabIndex = 3;
            this.chkUse4Equ.Text = "啓用4號機器";
            this.chkUse4Equ.UseVisualStyleBackColor = true;
            this.chkUse4Equ.CheckedChanged += new System.EventHandler(this.chkUse4Equ_CheckedChanged);
            // 
            // chkUse3Equ
            // 
            this.chkUse3Equ.AutoSize = true;
            this.chkUse3Equ.Location = new System.Drawing.Point(13, 125);
            this.chkUse3Equ.Margin = new System.Windows.Forms.Padding(4);
            this.chkUse3Equ.Name = "chkUse3Equ";
            this.chkUse3Equ.Size = new System.Drawing.Size(112, 22);
            this.chkUse3Equ.TabIndex = 2;
            this.chkUse3Equ.Text = "啓用3號機器";
            this.chkUse3Equ.UseVisualStyleBackColor = true;
            this.chkUse3Equ.CheckedChanged += new System.EventHandler(this.chkUse3Equ_CheckedChanged);
            // 
            // chkUse2Equ
            // 
            this.chkUse2Equ.AutoSize = true;
            this.chkUse2Equ.Location = new System.Drawing.Point(13, 76);
            this.chkUse2Equ.Margin = new System.Windows.Forms.Padding(4);
            this.chkUse2Equ.Name = "chkUse2Equ";
            this.chkUse2Equ.Size = new System.Drawing.Size(112, 22);
            this.chkUse2Equ.TabIndex = 1;
            this.chkUse2Equ.Text = "啓用2號機器";
            this.chkUse2Equ.UseVisualStyleBackColor = true;
            this.chkUse2Equ.CheckedChanged += new System.EventHandler(this.chkUse2Equ_CheckedChanged);
            // 
            // chkUse1Equ
            // 
            this.chkUse1Equ.AutoSize = true;
            this.chkUse1Equ.Location = new System.Drawing.Point(13, 29);
            this.chkUse1Equ.Margin = new System.Windows.Forms.Padding(4);
            this.chkUse1Equ.Name = "chkUse1Equ";
            this.chkUse1Equ.Size = new System.Drawing.Size(112, 22);
            this.chkUse1Equ.TabIndex = 0;
            this.chkUse1Equ.Text = "啓用1號機器";
            this.chkUse1Equ.UseVisualStyleBackColor = true;
            this.chkUse1Equ.CheckedChanged += new System.EventHandler(this.chkUse1Equ_CheckedChanged);
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.label89);
            this.groupBox7.Controls.Add(this.label90);
            this.groupBox7.Controls.Add(this.textBox_serverIP);
            this.groupBox7.Controls.Add(this.textBox_snCache);
            this.groupBox7.Controls.Add(this.textBox_serverPort);
            this.groupBox7.Controls.Add(this.label100);
            this.groupBox7.Controls.Add(this.checkBox_sendStr);
            this.groupBox7.Controls.Add(this.txtBarTimeOut);
            this.groupBox7.Controls.Add(this.label93);
            this.groupBox7.Controls.Add(this.label92);
            this.groupBox7.Controls.Add(this.txtBarLength);
            this.groupBox7.Controls.Add(this.btnRefreshComport);
            this.groupBox7.Controls.Add(this.cbComport);
            this.groupBox7.Controls.Add(this.chkUseBarcode);
            this.groupBox7.Controls.Add(this.label29);
            this.groupBox7.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox7.Location = new System.Drawing.Point(11, 156);
            this.groupBox7.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox7.Size = new System.Drawing.Size(435, 259);
            this.groupBox7.TabIndex = 24;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Comport Setting";
            // 
            // label89
            // 
            this.label89.AutoSize = true;
            this.label89.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label89.Location = new System.Drawing.Point(28, 225);
            this.label89.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label89.Name = "label89";
            this.label89.Size = new System.Drawing.Size(75, 18);
            this.label89.TabIndex = 45;
            this.label89.Text = "BServer IP:";
            // 
            // label90
            // 
            this.label90.AutoSize = true;
            this.label90.Location = new System.Drawing.Point(291, 225);
            this.label90.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label90.Name = "label90";
            this.label90.Size = new System.Drawing.Size(38, 18);
            this.label90.TabIndex = 47;
            this.label90.Text = "Port:";
            // 
            // textBox_serverIP
            // 
            this.textBox_serverIP.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_serverIP.Location = new System.Drawing.Point(131, 221);
            this.textBox_serverIP.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_serverIP.Name = "textBox_serverIP";
            this.textBox_serverIP.Size = new System.Drawing.Size(144, 26);
            this.textBox_serverIP.TabIndex = 46;
            this.textBox_serverIP.Text = "169.254.126.10";
            this.textBox_serverIP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox_serverIP.TextChanged += new System.EventHandler(this.textBox_serverIP_TextChanged);
            // 
            // textBox_snCache
            // 
            this.textBox_snCache.Location = new System.Drawing.Point(341, 129);
            this.textBox_snCache.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_snCache.Name = "textBox_snCache";
            this.textBox_snCache.Size = new System.Drawing.Size(71, 26);
            this.textBox_snCache.TabIndex = 44;
            this.textBox_snCache.Text = "1";
            this.textBox_snCache.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox_snCache.TextChanged += new System.EventHandler(this.textBox_snCache_TextChanged);
            // 
            // textBox_serverPort
            // 
            this.textBox_serverPort.Location = new System.Drawing.Point(345, 221);
            this.textBox_serverPort.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_serverPort.Name = "textBox_serverPort";
            this.textBox_serverPort.Size = new System.Drawing.Size(63, 26);
            this.textBox_serverPort.TabIndex = 48;
            this.textBox_serverPort.Text = "2001";
            this.textBox_serverPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox_serverPort.TextChanged += new System.EventHandler(this.textBox_serverPort_TextChanged);
            // 
            // label100
            // 
            this.label100.AutoSize = true;
            this.label100.Location = new System.Drawing.Point(224, 135);
            this.label100.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label100.Name = "label100";
            this.label100.Size = new System.Drawing.Size(102, 18);
            this.label100.TabIndex = 43;
            this.label100.Text = "條碼最大緩存:";
            // 
            // checkBox_sendStr
            // 
            this.checkBox_sendStr.AutoSize = true;
            this.checkBox_sendStr.Location = new System.Drawing.Point(161, 39);
            this.checkBox_sendStr.Margin = new System.Windows.Forms.Padding(4);
            this.checkBox_sendStr.Name = "checkBox_sendStr";
            this.checkBox_sendStr.Size = new System.Drawing.Size(105, 22);
            this.checkBox_sendStr.TabIndex = 42;
            this.checkBox_sendStr.Text = "發送字符串";
            this.checkBox_sendStr.UseVisualStyleBackColor = true;
            this.checkBox_sendStr.CheckedChanged += new System.EventHandler(this.checkBox_sendStr_CheckedChanged);
            // 
            // txtBarTimeOut
            // 
            this.txtBarTimeOut.Location = new System.Drawing.Point(133, 172);
            this.txtBarTimeOut.Margin = new System.Windows.Forms.Padding(4);
            this.txtBarTimeOut.Name = "txtBarTimeOut";
            this.txtBarTimeOut.Size = new System.Drawing.Size(71, 26);
            this.txtBarTimeOut.TabIndex = 41;
            this.txtBarTimeOut.Text = "5";
            this.txtBarTimeOut.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtBarTimeOut.TextChanged += new System.EventHandler(this.txtBarTimeOut_TextChanged);
            // 
            // label93
            // 
            this.label93.AutoSize = true;
            this.label93.Location = new System.Drawing.Point(19, 176);
            this.label93.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label93.Name = "label93";
            this.label93.Size = new System.Drawing.Size(72, 18);
            this.label93.TabIndex = 40;
            this.label93.Text = "掃碼超時:";
            // 
            // label92
            // 
            this.label92.AutoSize = true;
            this.label92.Location = new System.Drawing.Point(19, 131);
            this.label92.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label92.Name = "label92";
            this.label92.Size = new System.Drawing.Size(102, 18);
            this.label92.TabIndex = 31;
            this.label92.Text = "條碼長度限制:";
            // 
            // txtBarLength
            // 
            this.txtBarLength.Location = new System.Drawing.Point(133, 125);
            this.txtBarLength.Margin = new System.Windows.Forms.Padding(4);
            this.txtBarLength.Name = "txtBarLength";
            this.txtBarLength.Size = new System.Drawing.Size(71, 26);
            this.txtBarLength.TabIndex = 39;
            this.txtBarLength.Text = "7";
            this.txtBarLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtBarLength.TextChanged += new System.EventHandler(this.txtBarLength_TextChanged);
            // 
            // btnRefreshComport
            // 
            this.btnRefreshComport.Location = new System.Drawing.Point(223, 84);
            this.btnRefreshComport.Margin = new System.Windows.Forms.Padding(4);
            this.btnRefreshComport.Name = "btnRefreshComport";
            this.btnRefreshComport.Size = new System.Drawing.Size(197, 35);
            this.btnRefreshComport.TabIndex = 3;
            this.btnRefreshComport.Text = "刷新串口";
            this.btnRefreshComport.UseVisualStyleBackColor = true;
            this.btnRefreshComport.Click += new System.EventHandler(this.btnRefreshComport_Click);
            // 
            // cbComport
            // 
            this.cbComport.FormattingEnabled = true;
            this.cbComport.Location = new System.Drawing.Point(131, 88);
            this.cbComport.Margin = new System.Windows.Forms.Padding(4);
            this.cbComport.Name = "cbComport";
            this.cbComport.Size = new System.Drawing.Size(80, 26);
            this.cbComport.TabIndex = 2;
            this.cbComport.TextChanged += new System.EventHandler(this.cbComport_TextChanged);
            // 
            // chkUseBarcode
            // 
            this.chkUseBarcode.AutoSize = true;
            this.chkUseBarcode.Location = new System.Drawing.Point(19, 40);
            this.chkUseBarcode.Margin = new System.Windows.Forms.Padding(4);
            this.chkUseBarcode.Name = "chkUseBarcode";
            this.chkUseBarcode.Size = new System.Drawing.Size(105, 22);
            this.chkUseBarcode.TabIndex = 1;
            this.chkUseBarcode.Text = "啓用條碼槍";
            this.chkUseBarcode.UseVisualStyleBackColor = true;
            this.chkUseBarcode.CheckedChanged += new System.EventHandler(this.chkUseBarcode_CheckedChanged);
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Location = new System.Drawing.Point(19, 92);
            this.label29.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(42, 18);
            this.label29.TabIndex = 0;
            this.label29.Text = "串口:";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtWebService);
            this.groupBox3.Controls.Add(this.label16);
            this.groupBox3.Controls.Add(this.chkUseWeb);
            this.groupBox3.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(11, 91);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox3.Size = new System.Drawing.Size(813, 57);
            this.groupBox3.TabIndex = 23;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "WebService Setting";
            // 
            // txtWebService
            // 
            this.txtWebService.Location = new System.Drawing.Point(301, 24);
            this.txtWebService.Margin = new System.Windows.Forms.Padding(4);
            this.txtWebService.Name = "txtWebService";
            this.txtWebService.Size = new System.Drawing.Size(460, 26);
            this.txtWebService.TabIndex = 16;
            this.txtWebService.Text = "http://10.62.201.92/Tester.WebService/WebService.asmx";
            this.txtWebService.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtWebService.TextChanged += new System.EventHandler(this.txtWebService_TextChanged);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(189, 31);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(85, 18);
            this.label16.TabIndex = 15;
            this.label16.Text = "WebService:";
            // 
            // chkUseWeb
            // 
            this.chkUseWeb.AutoSize = true;
            this.chkUseWeb.Location = new System.Drawing.Point(23, 29);
            this.chkUseWeb.Margin = new System.Windows.Forms.Padding(4);
            this.chkUseWeb.Name = "chkUseWeb";
            this.chkUseWeb.Size = new System.Drawing.Size(133, 22);
            this.chkUseWeb.TabIndex = 0;
            this.chkUseWeb.Text = "啓用WebService";
            this.chkUseWeb.UseVisualStyleBackColor = true;
            this.chkUseWeb.CheckedChanged += new System.EventHandler(this.chkUseWeb_CheckedChanged);
            // 
            // tabMonitor
            // 
            this.tabMonitor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.tabMonitor.Controls.Add(this.tableLayoutPanelMain);
            this.tabMonitor.Location = new System.Drawing.Point(4, 28);
            this.tabMonitor.Margin = new System.Windows.Forms.Padding(4);
            this.tabMonitor.Name = "tabMonitor";
            this.tabMonitor.Padding = new System.Windows.Forms.Padding(4);
            this.tabMonitor.Size = new System.Drawing.Size(1420, 913);
            this.tabMonitor.TabIndex = 0;
            this.tabMonitor.Text = "監控界面";
            // 
            // tableLayoutPanelMain
            // 
            this.tableLayoutPanelMain.ColumnCount = 2;
            this.tableLayoutPanelMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanelMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanelMain.Controls.Add(this.panel2, 1, 0);
            this.tableLayoutPanelMain.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelMain.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tableLayoutPanelMain.Location = new System.Drawing.Point(4, 4);
            this.tableLayoutPanelMain.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanelMain.Name = "tableLayoutPanelMain";
            this.tableLayoutPanelMain.RowCount = 1;
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelMain.Size = new System.Drawing.Size(1412, 905);
            this.tableLayoutPanelMain.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lstWaitUseSN);
            this.panel2.Controls.Add(this.listSN);
            this.panel2.Controls.Add(this.lstTempSN);
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.txtSN);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(851, 4);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(557, 897);
            this.panel2.TabIndex = 1;
            // 
            // lstWaitUseSN
            // 
            this.lstWaitUseSN.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstWaitUseSN.FormattingEnabled = true;
            this.lstWaitUseSN.ItemHeight = 18;
            this.lstWaitUseSN.Location = new System.Drawing.Point(288, 11);
            this.lstWaitUseSN.Margin = new System.Windows.Forms.Padding(4);
            this.lstWaitUseSN.Name = "lstWaitUseSN";
            this.lstWaitUseSN.Size = new System.Drawing.Size(241, 40);
            this.lstWaitUseSN.TabIndex = 4;
            // 
            // listSN
            // 
            this.listSN.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listSN.HideSelection = false;
            this.listSN.Location = new System.Drawing.Point(4, 105);
            this.listSN.Margin = new System.Windows.Forms.Padding(4);
            this.listSN.Name = "listSN";
            this.listSN.Size = new System.Drawing.Size(546, 790);
            this.listSN.TabIndex = 2;
            this.listSN.UseCompatibleStateImageBehavior = false;
            // 
            // lstTempSN
            // 
            this.lstTempSN.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstTempSN.FormattingEnabled = true;
            this.lstTempSN.ItemHeight = 18;
            this.lstTempSN.Location = new System.Drawing.Point(9, 11);
            this.lstTempSN.Margin = new System.Windows.Forms.Padding(4);
            this.lstTempSN.Name = "lstTempSN";
            this.lstTempSN.Size = new System.Drawing.Size(236, 40);
            this.lstTempSN.TabIndex = 0;
            this.lstTempSN.DoubleClick += new System.EventHandler(this.lstTempSN_DoubleClick);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Calibri", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(5, 72);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(138, 22);
            this.label13.TabIndex = 3;
            this.label13.Text = "Input Service Tag:";
            // 
            // txtSN
            // 
            this.txtSN.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSN.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSN.Location = new System.Drawing.Point(161, 61);
            this.txtSN.Margin = new System.Windows.Forms.Padding(4);
            this.txtSN.MaxLength = 25536;
            this.txtSN.Name = "txtSN";
            this.txtSN.Size = new System.Drawing.Size(393, 32);
            this.txtSN.TabIndex = 1;
            this.txtSN.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSN.TextChanged += new System.EventHandler(this.txtSN_TextChanged);
            this.txtSN.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSN_KeyPress);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.Cb_ChangeLanguage);
            this.panel1.Controls.Add(this.btnSocketTest);
            this.panel1.Controls.Add(this.groupBox6);
            this.panel1.Controls.Add(this.btnCloseBarcode);
            this.panel1.Controls.Add(this.btnOpenBarcode);
            this.panel1.Controls.Add(this.groupBox5);
            this.panel1.Controls.Add(this.groupBox4);
            this.panel1.Controls.Add(this.btnClearSN);
            this.panel1.Controls.Add(this.btnClear);
            this.panel1.Controls.Add(this.btnStop);
            this.panel1.Controls.Add(this.btnStart);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(4, 4);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(839, 897);
            this.panel1.TabIndex = 0;
            // 
            // Cb_ChangeLanguage
            // 
            this.Cb_ChangeLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cb_ChangeLanguage.FormattingEnabled = true;
            this.Cb_ChangeLanguage.ItemHeight = 18;
            this.Cb_ChangeLanguage.Items.AddRange(new object[] {
            "中文",
            "Tiếng Việt"});
            this.Cb_ChangeLanguage.Location = new System.Drawing.Point(715, 4);
            this.Cb_ChangeLanguage.Name = "Cb_ChangeLanguage";
            this.Cb_ChangeLanguage.Size = new System.Drawing.Size(104, 26);
            this.Cb_ChangeLanguage.TabIndex = 10;
            this.Cb_ChangeLanguage.SelectedIndexChanged += new System.EventHandler(this.Cb_ChangeLanguage_SelectedIndexChanged);
            // 
            // btnSocketTest
            // 
            this.btnSocketTest.Location = new System.Drawing.Point(591, 4);
            this.btnSocketTest.Margin = new System.Windows.Forms.Padding(4);
            this.btnSocketTest.Name = "btnSocketTest";
            this.btnSocketTest.Size = new System.Drawing.Size(104, 47);
            this.btnSocketTest.TabIndex = 9;
            this.btnSocketTest.Text = "Socket Test";
            this.btnSocketTest.UseVisualStyleBackColor = true;
            this.btnSocketTest.Click += new System.EventHandler(this.btnSocketTest_Click);
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.btn8Equ);
            this.groupBox6.Controls.Add(this.btn1Equ);
            this.groupBox6.Controls.Add(this.btn2Equ);
            this.groupBox6.Controls.Add(this.btn7Equ);
            this.groupBox6.Controls.Add(this.btn3Equ);
            this.groupBox6.Controls.Add(this.btn4Equ);
            this.groupBox6.Controls.Add(this.btn6Equ);
            this.groupBox6.Controls.Add(this.btn5Equ);
            this.groupBox6.Location = new System.Drawing.Point(4, 761);
            this.groupBox6.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox6.Size = new System.Drawing.Size(809, 99);
            this.groupBox6.TabIndex = 6;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Equipments Status";
            // 
            // btn8Equ
            // 
            this.btn8Equ.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn8Equ.Location = new System.Drawing.Point(724, 28);
            this.btn8Equ.Margin = new System.Windows.Forms.Padding(4);
            this.btn8Equ.Name = "btn8Equ";
            this.btn8Equ.Size = new System.Drawing.Size(80, 67);
            this.btn8Equ.TabIndex = 14;
            this.btn8Equ.Text = "8號";
            this.btn8Equ.UseVisualStyleBackColor = true;
            // 
            // btn1Equ
            // 
            this.btn1Equ.BackColor = System.Drawing.Color.Gainsboro;
            this.btn1Equ.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn1Equ.Location = new System.Drawing.Point(11, 28);
            this.btn1Equ.Margin = new System.Windows.Forms.Padding(4);
            this.btn1Equ.Name = "btn1Equ";
            this.btn1Equ.Size = new System.Drawing.Size(80, 67);
            this.btn1Equ.TabIndex = 7;
            this.btn1Equ.Text = "1號";
            this.btn1Equ.UseVisualStyleBackColor = false;
            // 
            // btn2Equ
            // 
            this.btn2Equ.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn2Equ.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn2Equ.Location = new System.Drawing.Point(108, 28);
            this.btn2Equ.Margin = new System.Windows.Forms.Padding(4);
            this.btn2Equ.Name = "btn2Equ";
            this.btn2Equ.Size = new System.Drawing.Size(80, 67);
            this.btn2Equ.TabIndex = 9;
            this.btn2Equ.Text = "2號";
            this.btn2Equ.UseVisualStyleBackColor = true;
            // 
            // btn7Equ
            // 
            this.btn7Equ.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn7Equ.Location = new System.Drawing.Point(615, 28);
            this.btn7Equ.Margin = new System.Windows.Forms.Padding(4);
            this.btn7Equ.Name = "btn7Equ";
            this.btn7Equ.Size = new System.Drawing.Size(80, 67);
            this.btn7Equ.TabIndex = 13;
            this.btn7Equ.Text = "7號";
            this.btn7Equ.UseVisualStyleBackColor = true;
            // 
            // btn3Equ
            // 
            this.btn3Equ.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn3Equ.Location = new System.Drawing.Point(208, 28);
            this.btn3Equ.Margin = new System.Windows.Forms.Padding(4);
            this.btn3Equ.Name = "btn3Equ";
            this.btn3Equ.Size = new System.Drawing.Size(80, 67);
            this.btn3Equ.TabIndex = 8;
            this.btn3Equ.Text = "3號";
            this.btn3Equ.UseVisualStyleBackColor = true;
            // 
            // btn4Equ
            // 
            this.btn4Equ.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn4Equ.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn4Equ.Location = new System.Drawing.Point(307, 28);
            this.btn4Equ.Margin = new System.Windows.Forms.Padding(4);
            this.btn4Equ.Name = "btn4Equ";
            this.btn4Equ.Size = new System.Drawing.Size(80, 67);
            this.btn4Equ.TabIndex = 10;
            this.btn4Equ.Text = "4號";
            this.btn4Equ.UseVisualStyleBackColor = true;
            // 
            // btn6Equ
            // 
            this.btn6Equ.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn6Equ.Location = new System.Drawing.Point(513, 28);
            this.btn6Equ.Margin = new System.Windows.Forms.Padding(4);
            this.btn6Equ.Name = "btn6Equ";
            this.btn6Equ.Size = new System.Drawing.Size(80, 67);
            this.btn6Equ.TabIndex = 12;
            this.btn6Equ.Text = "6號";
            this.btn6Equ.UseVisualStyleBackColor = true;
            // 
            // btn5Equ
            // 
            this.btn5Equ.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn5Equ.Location = new System.Drawing.Point(415, 28);
            this.btn5Equ.Margin = new System.Windows.Forms.Padding(4);
            this.btn5Equ.Name = "btn5Equ";
            this.btn5Equ.Size = new System.Drawing.Size(80, 67);
            this.btn5Equ.TabIndex = 11;
            this.btn5Equ.Text = "5號";
            this.btn5Equ.UseVisualStyleBackColor = true;
            // 
            // btnCloseBarcode
            // 
            this.btnCloseBarcode.Location = new System.Drawing.Point(495, 4);
            this.btnCloseBarcode.Margin = new System.Windows.Forms.Padding(4);
            this.btnCloseBarcode.Name = "btnCloseBarcode";
            this.btnCloseBarcode.Size = new System.Drawing.Size(88, 47);
            this.btnCloseBarcode.TabIndex = 8;
            this.btnCloseBarcode.Text = "關條碼槍";
            this.btnCloseBarcode.UseVisualStyleBackColor = true;
            this.btnCloseBarcode.Click += new System.EventHandler(this.btnCloseBarcode_Click);
            // 
            // btnOpenBarcode
            // 
            this.btnOpenBarcode.Location = new System.Drawing.Point(399, 4);
            this.btnOpenBarcode.Margin = new System.Windows.Forms.Padding(4);
            this.btnOpenBarcode.Name = "btnOpenBarcode";
            this.btnOpenBarcode.Size = new System.Drawing.Size(88, 47);
            this.btnOpenBarcode.TabIndex = 7;
            this.btnOpenBarcode.Text = "開條碼槍";
            this.btnOpenBarcode.UseVisualStyleBackColor = true;
            this.btnOpenBarcode.Click += new System.EventHandler(this.btnOpenBarcode_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.textBox_threadCount);
            this.groupBox5.Controls.Add(this.label179);
            this.groupBox5.Controls.Add(this.textBox_socket);
            this.groupBox5.Controls.Add(this.label178);
            this.groupBox5.Controls.Add(this.txtInput8);
            this.groupBox5.Controls.Add(this.label129);
            this.groupBox5.Controls.Add(this.txtInput7);
            this.groupBox5.Controls.Add(this.label130);
            this.groupBox5.Controls.Add(this.txtInput6);
            this.groupBox5.Controls.Add(this.label131);
            this.groupBox5.Controls.Add(this.txtInput5);
            this.groupBox5.Controls.Add(this.label132);
            this.groupBox5.Controls.Add(this.txtScan);
            this.groupBox5.Controls.Add(this.label91);
            this.groupBox5.Controls.Add(this.txtInput4);
            this.groupBox5.Controls.Add(this.label26);
            this.groupBox5.Controls.Add(this.txtInput3);
            this.groupBox5.Controls.Add(this.label27);
            this.groupBox5.Controls.Add(this.txtInput2);
            this.groupBox5.Controls.Add(this.label25);
            this.groupBox5.Controls.Add(this.txtInput1);
            this.groupBox5.Controls.Add(this.label24);
            this.groupBox5.Controls.Add(this.txtTotalInput);
            this.groupBox5.Controls.Add(this.label23);
            this.groupBox5.Location = new System.Drawing.Point(4, 59);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox5.Size = new System.Drawing.Size(817, 133);
            this.groupBox5.TabIndex = 5;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Input Qty.";
            // 
            // textBox_threadCount
            // 
            this.textBox_threadCount.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox_threadCount.Location = new System.Drawing.Point(383, 103);
            this.textBox_threadCount.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_threadCount.Name = "textBox_threadCount";
            this.textBox_threadCount.ReadOnly = true;
            this.textBox_threadCount.Size = new System.Drawing.Size(111, 26);
            this.textBox_threadCount.TabIndex = 51;
            this.textBox_threadCount.Text = "0";
            this.textBox_threadCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label179
            // 
            this.label179.AutoSize = true;
            this.label179.Location = new System.Drawing.Point(341, 109);
            this.label179.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label179.Name = "label179";
            this.label179.Size = new System.Drawing.Size(42, 18);
            this.label179.TabIndex = 50;
            this.label179.Text = "线程:";
            // 
            // textBox_socket
            // 
            this.textBox_socket.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.textBox_socket.Location = new System.Drawing.Point(57, 104);
            this.textBox_socket.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_socket.Name = "textBox_socket";
            this.textBox_socket.ReadOnly = true;
            this.textBox_socket.Size = new System.Drawing.Size(277, 26);
            this.textBox_socket.TabIndex = 49;
            this.textBox_socket.Text = "0";
            this.textBox_socket.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label178
            // 
            this.label178.AutoSize = true;
            this.label178.Location = new System.Drawing.Point(0, 109);
            this.label178.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label178.Name = "label178";
            this.label178.Size = new System.Drawing.Size(53, 18);
            this.label178.TabIndex = 48;
            this.label178.Text = "Socket:";
            // 
            // txtInput8
            // 
            this.txtInput8.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtInput8.Location = new System.Drawing.Point(705, 65);
            this.txtInput8.Margin = new System.Windows.Forms.Padding(4);
            this.txtInput8.Name = "txtInput8";
            this.txtInput8.ReadOnly = true;
            this.txtInput8.Size = new System.Drawing.Size(111, 26);
            this.txtInput8.TabIndex = 47;
            this.txtInput8.Text = "0";
            this.txtInput8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label129
            // 
            this.label129.AutoSize = true;
            this.label129.Location = new System.Drawing.Point(667, 71);
            this.label129.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label129.Name = "label129";
            this.label129.Size = new System.Drawing.Size(34, 18);
            this.label129.TabIndex = 46;
            this.label129.Text = "8號:";
            // 
            // txtInput7
            // 
            this.txtInput7.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtInput7.Location = new System.Drawing.Point(703, 28);
            this.txtInput7.Margin = new System.Windows.Forms.Padding(4);
            this.txtInput7.Name = "txtInput7";
            this.txtInput7.ReadOnly = true;
            this.txtInput7.Size = new System.Drawing.Size(112, 26);
            this.txtInput7.TabIndex = 44;
            this.txtInput7.Text = "0";
            this.txtInput7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label130
            // 
            this.label130.AutoSize = true;
            this.label130.Location = new System.Drawing.Point(668, 33);
            this.label130.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label130.Name = "label130";
            this.label130.Size = new System.Drawing.Size(34, 18);
            this.label130.TabIndex = 45;
            this.label130.Text = "7號:";
            // 
            // txtInput6
            // 
            this.txtInput6.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtInput6.Location = new System.Drawing.Point(544, 65);
            this.txtInput6.Margin = new System.Windows.Forms.Padding(4);
            this.txtInput6.Name = "txtInput6";
            this.txtInput6.ReadOnly = true;
            this.txtInput6.Size = new System.Drawing.Size(116, 26);
            this.txtInput6.TabIndex = 43;
            this.txtInput6.Text = "0";
            this.txtInput6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label131
            // 
            this.label131.AutoSize = true;
            this.label131.Location = new System.Drawing.Point(507, 71);
            this.label131.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label131.Name = "label131";
            this.label131.Size = new System.Drawing.Size(34, 18);
            this.label131.TabIndex = 42;
            this.label131.Text = "6號:";
            // 
            // txtInput5
            // 
            this.txtInput5.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtInput5.Location = new System.Drawing.Point(543, 28);
            this.txtInput5.Margin = new System.Windows.Forms.Padding(4);
            this.txtInput5.Name = "txtInput5";
            this.txtInput5.ReadOnly = true;
            this.txtInput5.Size = new System.Drawing.Size(116, 26);
            this.txtInput5.TabIndex = 40;
            this.txtInput5.Text = "0";
            this.txtInput5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label132
            // 
            this.label132.AutoSize = true;
            this.label132.Location = new System.Drawing.Point(505, 33);
            this.label132.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label132.Name = "label132";
            this.label132.Size = new System.Drawing.Size(34, 18);
            this.label132.TabIndex = 41;
            this.label132.Text = "5號:";
            // 
            // txtScan
            // 
            this.txtScan.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtScan.Location = new System.Drawing.Point(57, 28);
            this.txtScan.Margin = new System.Windows.Forms.Padding(4);
            this.txtScan.Name = "txtScan";
            this.txtScan.ReadOnly = true;
            this.txtScan.Size = new System.Drawing.Size(111, 26);
            this.txtScan.TabIndex = 39;
            this.txtScan.Text = "0";
            this.txtScan.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label91
            // 
            this.label91.AutoSize = true;
            this.label91.Location = new System.Drawing.Point(4, 33);
            this.label91.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label91.Name = "label91";
            this.label91.Size = new System.Drawing.Size(40, 18);
            this.label91.TabIndex = 38;
            this.label91.Text = "Scan:";
            // 
            // txtInput4
            // 
            this.txtInput4.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtInput4.Location = new System.Drawing.Point(385, 65);
            this.txtInput4.Margin = new System.Windows.Forms.Padding(4);
            this.txtInput4.Name = "txtInput4";
            this.txtInput4.ReadOnly = true;
            this.txtInput4.Size = new System.Drawing.Size(111, 26);
            this.txtInput4.TabIndex = 37;
            this.txtInput4.Text = "0";
            this.txtInput4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(347, 71);
            this.label26.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(34, 18);
            this.label26.TabIndex = 36;
            this.label26.Text = "4號:";
            // 
            // txtInput3
            // 
            this.txtInput3.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtInput3.Location = new System.Drawing.Point(383, 28);
            this.txtInput3.Margin = new System.Windows.Forms.Padding(4);
            this.txtInput3.Name = "txtInput3";
            this.txtInput3.ReadOnly = true;
            this.txtInput3.Size = new System.Drawing.Size(112, 26);
            this.txtInput3.TabIndex = 34;
            this.txtInput3.Text = "0";
            this.txtInput3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(348, 33);
            this.label27.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(34, 18);
            this.label27.TabIndex = 35;
            this.label27.Text = "3號:";
            // 
            // txtInput2
            // 
            this.txtInput2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtInput2.Location = new System.Drawing.Point(219, 65);
            this.txtInput2.Margin = new System.Windows.Forms.Padding(4);
            this.txtInput2.Name = "txtInput2";
            this.txtInput2.ReadOnly = true;
            this.txtInput2.Size = new System.Drawing.Size(116, 26);
            this.txtInput2.TabIndex = 33;
            this.txtInput2.Text = "0";
            this.txtInput2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(181, 71);
            this.label25.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(34, 18);
            this.label25.TabIndex = 32;
            this.label25.Text = "2號:";
            // 
            // txtInput1
            // 
            this.txtInput1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtInput1.Location = new System.Drawing.Point(217, 28);
            this.txtInput1.Margin = new System.Windows.Forms.Padding(4);
            this.txtInput1.Name = "txtInput1";
            this.txtInput1.ReadOnly = true;
            this.txtInput1.Size = new System.Drawing.Size(116, 26);
            this.txtInput1.TabIndex = 31;
            this.txtInput1.Text = "0";
            this.txtInput1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(180, 33);
            this.label24.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(34, 18);
            this.label24.TabIndex = 31;
            this.label24.Text = "1號:";
            // 
            // txtTotalInput
            // 
            this.txtTotalInput.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtTotalInput.Location = new System.Drawing.Point(59, 65);
            this.txtTotalInput.Margin = new System.Windows.Forms.Padding(4);
            this.txtTotalInput.Name = "txtTotalInput";
            this.txtTotalInput.ReadOnly = true;
            this.txtTotalInput.Size = new System.Drawing.Size(111, 26);
            this.txtTotalInput.TabIndex = 31;
            this.txtTotalInput.Text = "0";
            this.txtTotalInput.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(5, 71);
            this.label23.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(42, 18);
            this.label23.TabIndex = 0;
            this.label23.Text = "Total:";
            // 
            // groupBox4
            // 
            this.groupBox4.AutoSize = true;
            this.groupBox4.Controls.Add(this.label125);
            this.groupBox4.Controls.Add(this.txt8thWantDutStatus);
            this.groupBox4.Controls.Add(this.label126);
            this.groupBox4.Controls.Add(this.txt7rdWantDutStatus);
            this.groupBox4.Controls.Add(this.txt6ndWantDutStatus);
            this.groupBox4.Controls.Add(this.label127);
            this.groupBox4.Controls.Add(this.txt5stWantDutStatus);
            this.groupBox4.Controls.Add(this.label128);
            this.groupBox4.Controls.Add(this.txtInfoTest8Status);
            this.groupBox4.Controls.Add(this.label119);
            this.groupBox4.Controls.Add(this.txtHaveDut8Status);
            this.groupBox4.Controls.Add(this.label120);
            this.groupBox4.Controls.Add(this.txtOutOK8Status);
            this.groupBox4.Controls.Add(this.label121);
            this.groupBox4.Controls.Add(this.txtTestNG8Status);
            this.groupBox4.Controls.Add(this.label122);
            this.groupBox4.Controls.Add(this.txtTestOK8Status);
            this.groupBox4.Controls.Add(this.label123);
            this.groupBox4.Controls.Add(this.txtReady8Status);
            this.groupBox4.Controls.Add(this.label124);
            this.groupBox4.Controls.Add(this.txtInfoTest7Status);
            this.groupBox4.Controls.Add(this.label113);
            this.groupBox4.Controls.Add(this.txtHaveDut7Status);
            this.groupBox4.Controls.Add(this.label114);
            this.groupBox4.Controls.Add(this.txtOutOK7Status);
            this.groupBox4.Controls.Add(this.label115);
            this.groupBox4.Controls.Add(this.txtTestNG7Status);
            this.groupBox4.Controls.Add(this.label116);
            this.groupBox4.Controls.Add(this.txtTestOK7Status);
            this.groupBox4.Controls.Add(this.label117);
            this.groupBox4.Controls.Add(this.txtReady7Status);
            this.groupBox4.Controls.Add(this.label118);
            this.groupBox4.Controls.Add(this.txtInfoTest6Status);
            this.groupBox4.Controls.Add(this.label107);
            this.groupBox4.Controls.Add(this.txtHaveDut6Status);
            this.groupBox4.Controls.Add(this.label108);
            this.groupBox4.Controls.Add(this.txtOutOK6Status);
            this.groupBox4.Controls.Add(this.label109);
            this.groupBox4.Controls.Add(this.txtTestNG6Status);
            this.groupBox4.Controls.Add(this.label110);
            this.groupBox4.Controls.Add(this.txtTestOK6Status);
            this.groupBox4.Controls.Add(this.label111);
            this.groupBox4.Controls.Add(this.txtReady6Status);
            this.groupBox4.Controls.Add(this.label112);
            this.groupBox4.Controls.Add(this.txtInfoTest5Status);
            this.groupBox4.Controls.Add(this.label99);
            this.groupBox4.Controls.Add(this.txtHaveDut5Status);
            this.groupBox4.Controls.Add(this.label102);
            this.groupBox4.Controls.Add(this.txtOutOK5Status);
            this.groupBox4.Controls.Add(this.label103);
            this.groupBox4.Controls.Add(this.txtTestNG5Status);
            this.groupBox4.Controls.Add(this.label104);
            this.groupBox4.Controls.Add(this.txtTestOK5Status);
            this.groupBox4.Controls.Add(this.label105);
            this.groupBox4.Controls.Add(this.txtReady5Status);
            this.groupBox4.Controls.Add(this.label106);
            this.groupBox4.Controls.Add(this.txtInfoTest4Status);
            this.groupBox4.Controls.Add(this.label85);
            this.groupBox4.Controls.Add(this.txtInfoTest3Status);
            this.groupBox4.Controls.Add(this.label84);
            this.groupBox4.Controls.Add(this.txtInfoTest2Status);
            this.groupBox4.Controls.Add(this.label83);
            this.groupBox4.Controls.Add(this.txtInfoTest1Status);
            this.groupBox4.Controls.Add(this.label82);
            this.groupBox4.Controls.Add(this.txtHaveDut4Status);
            this.groupBox4.Controls.Add(this.label77);
            this.groupBox4.Controls.Add(this.txtOutOK4Status);
            this.groupBox4.Controls.Add(this.label78);
            this.groupBox4.Controls.Add(this.txtTestNG4Status);
            this.groupBox4.Controls.Add(this.label79);
            this.groupBox4.Controls.Add(this.txtTestOK4Status);
            this.groupBox4.Controls.Add(this.label80);
            this.groupBox4.Controls.Add(this.txtReady4Status);
            this.groupBox4.Controls.Add(this.label81);
            this.groupBox4.Controls.Add(this.txtHaveDut3Status);
            this.groupBox4.Controls.Add(this.label72);
            this.groupBox4.Controls.Add(this.txtOutOK3Status);
            this.groupBox4.Controls.Add(this.label73);
            this.groupBox4.Controls.Add(this.txtTestNG3Status);
            this.groupBox4.Controls.Add(this.label74);
            this.groupBox4.Controls.Add(this.txtTestOK3Status);
            this.groupBox4.Controls.Add(this.label75);
            this.groupBox4.Controls.Add(this.txtReady3Status);
            this.groupBox4.Controls.Add(this.label76);
            this.groupBox4.Controls.Add(this.txtHaveDut2Status);
            this.groupBox4.Controls.Add(this.label67);
            this.groupBox4.Controls.Add(this.txtOutOK2Status);
            this.groupBox4.Controls.Add(this.label68);
            this.groupBox4.Controls.Add(this.txtTestNG2Status);
            this.groupBox4.Controls.Add(this.label69);
            this.groupBox4.Controls.Add(this.txtTestOK2Status);
            this.groupBox4.Controls.Add(this.label70);
            this.groupBox4.Controls.Add(this.txtReady2Status);
            this.groupBox4.Controls.Add(this.label71);
            this.groupBox4.Controls.Add(this.txtHaveDut1Status);
            this.groupBox4.Controls.Add(this.label62);
            this.groupBox4.Controls.Add(this.txtOutOK1Status);
            this.groupBox4.Controls.Add(this.label63);
            this.groupBox4.Controls.Add(this.txtTestNG1Status);
            this.groupBox4.Controls.Add(this.label64);
            this.groupBox4.Controls.Add(this.txtTestOK1Status);
            this.groupBox4.Controls.Add(this.label65);
            this.groupBox4.Controls.Add(this.txtReady1Status);
            this.groupBox4.Controls.Add(this.label66);
            this.groupBox4.Controls.Add(this.label22);
            this.groupBox4.Controls.Add(this.txtBarocdeStatus);
            this.groupBox4.Controls.Add(this.label14);
            this.groupBox4.Controls.Add(this.txt4thWantDutStatus);
            this.groupBox4.Controls.Add(this.label15);
            this.groupBox4.Controls.Add(this.label21);
            this.groupBox4.Controls.Add(this.txtInfoRobotStatus);
            this.groupBox4.Controls.Add(this.txt3rdWantDutStatus);
            this.groupBox4.Controls.Add(this.label20);
            this.groupBox4.Controls.Add(this.txt1stPositionStatus);
            this.groupBox4.Controls.Add(this.txt2ndWantDutStatus);
            this.groupBox4.Controls.Add(this.label19);
            this.groupBox4.Controls.Add(this.label17);
            this.groupBox4.Controls.Add(this.txtUrRunStatus);
            this.groupBox4.Controls.Add(this.txt1stWantDutStatus);
            this.groupBox4.Controls.Add(this.label18);
            this.groupBox4.Location = new System.Drawing.Point(4, 200);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox4.Size = new System.Drawing.Size(829, 572);
            this.groupBox4.TabIndex = 4;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Sensor Status";
            // 
            // label125
            // 
            this.label125.AutoSize = true;
            this.label125.Location = new System.Drawing.Point(31, 520);
            this.label125.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label125.Name = "label125";
            this.label125.Size = new System.Drawing.Size(94, 18);
            this.label125.TabIndex = 133;
            this.label125.Text = "8號機器放料:";
            // 
            // txt8thWantDutStatus
            // 
            this.txt8thWantDutStatus.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txt8thWantDutStatus.Location = new System.Drawing.Point(136, 512);
            this.txt8thWantDutStatus.Margin = new System.Windows.Forms.Padding(4);
            this.txt8thWantDutStatus.Name = "txt8thWantDutStatus";
            this.txt8thWantDutStatus.ReadOnly = true;
            this.txt8thWantDutStatus.Size = new System.Drawing.Size(48, 26);
            this.txt8thWantDutStatus.TabIndex = 134;
            this.txt8thWantDutStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label126
            // 
            this.label126.AutoSize = true;
            this.label126.Location = new System.Drawing.Point(31, 484);
            this.label126.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label126.Name = "label126";
            this.label126.Size = new System.Drawing.Size(94, 18);
            this.label126.TabIndex = 131;
            this.label126.Text = "7號機器放料:";
            // 
            // txt7rdWantDutStatus
            // 
            this.txt7rdWantDutStatus.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txt7rdWantDutStatus.Location = new System.Drawing.Point(136, 477);
            this.txt7rdWantDutStatus.Margin = new System.Windows.Forms.Padding(4);
            this.txt7rdWantDutStatus.Name = "txt7rdWantDutStatus";
            this.txt7rdWantDutStatus.ReadOnly = true;
            this.txt7rdWantDutStatus.Size = new System.Drawing.Size(48, 26);
            this.txt7rdWantDutStatus.TabIndex = 132;
            this.txt7rdWantDutStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt6ndWantDutStatus
            // 
            this.txt6ndWantDutStatus.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txt6ndWantDutStatus.Location = new System.Drawing.Point(136, 443);
            this.txt6ndWantDutStatus.Margin = new System.Windows.Forms.Padding(4);
            this.txt6ndWantDutStatus.Name = "txt6ndWantDutStatus";
            this.txt6ndWantDutStatus.ReadOnly = true;
            this.txt6ndWantDutStatus.Size = new System.Drawing.Size(48, 26);
            this.txt6ndWantDutStatus.TabIndex = 130;
            this.txt6ndWantDutStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label127
            // 
            this.label127.AutoSize = true;
            this.label127.Location = new System.Drawing.Point(31, 448);
            this.label127.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label127.Name = "label127";
            this.label127.Size = new System.Drawing.Size(94, 18);
            this.label127.TabIndex = 129;
            this.label127.Text = "6號機器放料:";
            // 
            // txt5stWantDutStatus
            // 
            this.txt5stWantDutStatus.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txt5stWantDutStatus.Location = new System.Drawing.Point(139, 375);
            this.txt5stWantDutStatus.Margin = new System.Windows.Forms.Padding(4);
            this.txt5stWantDutStatus.Name = "txt5stWantDutStatus";
            this.txt5stWantDutStatus.ReadOnly = true;
            this.txt5stWantDutStatus.Size = new System.Drawing.Size(48, 26);
            this.txt5stWantDutStatus.TabIndex = 128;
            this.txt5stWantDutStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label128
            // 
            this.label128.AutoSize = true;
            this.label128.Location = new System.Drawing.Point(33, 379);
            this.label128.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label128.Name = "label128";
            this.label128.Size = new System.Drawing.Size(94, 18);
            this.label128.TabIndex = 127;
            this.label128.Text = "5號機器放料:";
            // 
            // txtInfoTest8Status
            // 
            this.txtInfoTest8Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtInfoTest8Status.Location = new System.Drawing.Point(756, 515);
            this.txtInfoTest8Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoTest8Status.Name = "txtInfoTest8Status";
            this.txtInfoTest8Status.ReadOnly = true;
            this.txtInfoTest8Status.Size = new System.Drawing.Size(59, 26);
            this.txtInfoTest8Status.TabIndex = 126;
            this.txtInfoTest8Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label119
            // 
            this.label119.AutoSize = true;
            this.label119.Location = new System.Drawing.Point(647, 518);
            this.label119.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label119.Name = "label119";
            this.label119.Size = new System.Drawing.Size(94, 18);
            this.label119.TabIndex = 125;
            this.label119.Text = "8號通知測試:";
            // 
            // txtHaveDut8Status
            // 
            this.txtHaveDut8Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtHaveDut8Status.Location = new System.Drawing.Point(756, 480);
            this.txtHaveDut8Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtHaveDut8Status.Name = "txtHaveDut8Status";
            this.txtHaveDut8Status.ReadOnly = true;
            this.txtHaveDut8Status.Size = new System.Drawing.Size(59, 26);
            this.txtHaveDut8Status.TabIndex = 124;
            this.txtHaveDut8Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label120
            // 
            this.label120.AutoSize = true;
            this.label120.Location = new System.Drawing.Point(647, 483);
            this.label120.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label120.Name = "label120";
            this.label120.Size = new System.Drawing.Size(64, 18);
            this.label120.TabIndex = 123;
            this.label120.Text = "8號有料:";
            // 
            // txtOutOK8Status
            // 
            this.txtOutOK8Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtOutOK8Status.Location = new System.Drawing.Point(544, 519);
            this.txtOutOK8Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtOutOK8Status.Name = "txtOutOK8Status";
            this.txtOutOK8Status.ReadOnly = true;
            this.txtOutOK8Status.Size = new System.Drawing.Size(59, 26);
            this.txtOutOK8Status.TabIndex = 122;
            this.txtOutOK8Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label121
            // 
            this.label121.AutoSize = true;
            this.label121.Location = new System.Drawing.Point(435, 524);
            this.label121.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label121.Name = "label121";
            this.label121.Size = new System.Drawing.Size(94, 18);
            this.label121.TabIndex = 121;
            this.label121.Text = "8號出料到位:";
            // 
            // txtTestNG8Status
            // 
            this.txtTestNG8Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtTestNG8Status.Location = new System.Drawing.Point(544, 487);
            this.txtTestNG8Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestNG8Status.Name = "txtTestNG8Status";
            this.txtTestNG8Status.ReadOnly = true;
            this.txtTestNG8Status.Size = new System.Drawing.Size(59, 26);
            this.txtTestNG8Status.TabIndex = 120;
            this.txtTestNG8Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label122
            // 
            this.label122.AutoSize = true;
            this.label122.Location = new System.Drawing.Point(435, 492);
            this.label122.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label122.Name = "label122";
            this.label122.Size = new System.Drawing.Size(83, 18);
            this.label122.TabIndex = 119;
            this.label122.Text = "8號測試NG:";
            // 
            // txtTestOK8Status
            // 
            this.txtTestOK8Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtTestOK8Status.Location = new System.Drawing.Point(544, 455);
            this.txtTestOK8Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestOK8Status.Name = "txtTestOK8Status";
            this.txtTestOK8Status.ReadOnly = true;
            this.txtTestOK8Status.Size = new System.Drawing.Size(59, 26);
            this.txtTestOK8Status.TabIndex = 118;
            this.txtTestOK8Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label123
            // 
            this.label123.AutoSize = true;
            this.label123.Location = new System.Drawing.Point(435, 460);
            this.label123.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label123.Name = "label123";
            this.label123.Size = new System.Drawing.Size(78, 18);
            this.label123.TabIndex = 117;
            this.label123.Text = "8號測試OK";
            // 
            // txtReady8Status
            // 
            this.txtReady8Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtReady8Status.Location = new System.Drawing.Point(544, 423);
            this.txtReady8Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtReady8Status.Name = "txtReady8Status";
            this.txtReady8Status.ReadOnly = true;
            this.txtReady8Status.Size = new System.Drawing.Size(59, 26);
            this.txtReady8Status.TabIndex = 116;
            this.txtReady8Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label124
            // 
            this.label124.AutoSize = true;
            this.label124.Location = new System.Drawing.Point(435, 428);
            this.label124.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label124.Name = "label124";
            this.label124.Size = new System.Drawing.Size(72, 18);
            this.label124.TabIndex = 115;
            this.label124.Text = "8號Ready:";
            // 
            // txtInfoTest7Status
            // 
            this.txtInfoTest7Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtInfoTest7Status.Location = new System.Drawing.Point(756, 448);
            this.txtInfoTest7Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoTest7Status.Name = "txtInfoTest7Status";
            this.txtInfoTest7Status.ReadOnly = true;
            this.txtInfoTest7Status.Size = new System.Drawing.Size(59, 26);
            this.txtInfoTest7Status.TabIndex = 114;
            this.txtInfoTest7Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label113
            // 
            this.label113.AutoSize = true;
            this.label113.Location = new System.Drawing.Point(647, 451);
            this.label113.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label113.Name = "label113";
            this.label113.Size = new System.Drawing.Size(94, 18);
            this.label113.TabIndex = 113;
            this.label113.Text = "7號通知測試:";
            // 
            // txtHaveDut7Status
            // 
            this.txtHaveDut7Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtHaveDut7Status.Location = new System.Drawing.Point(756, 416);
            this.txtHaveDut7Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtHaveDut7Status.Name = "txtHaveDut7Status";
            this.txtHaveDut7Status.ReadOnly = true;
            this.txtHaveDut7Status.Size = new System.Drawing.Size(59, 26);
            this.txtHaveDut7Status.TabIndex = 112;
            this.txtHaveDut7Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label114
            // 
            this.label114.AutoSize = true;
            this.label114.Location = new System.Drawing.Point(647, 416);
            this.label114.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label114.Name = "label114";
            this.label114.Size = new System.Drawing.Size(64, 18);
            this.label114.TabIndex = 111;
            this.label114.Text = "7號有料:";
            // 
            // txtOutOK7Status
            // 
            this.txtOutOK7Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtOutOK7Status.Location = new System.Drawing.Point(335, 519);
            this.txtOutOK7Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtOutOK7Status.Name = "txtOutOK7Status";
            this.txtOutOK7Status.ReadOnly = true;
            this.txtOutOK7Status.Size = new System.Drawing.Size(59, 26);
            this.txtOutOK7Status.TabIndex = 110;
            this.txtOutOK7Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label115
            // 
            this.label115.AutoSize = true;
            this.label115.Location = new System.Drawing.Point(221, 522);
            this.label115.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label115.Name = "label115";
            this.label115.Size = new System.Drawing.Size(94, 18);
            this.label115.TabIndex = 109;
            this.label115.Text = "7號出料到位:";
            // 
            // txtTestNG7Status
            // 
            this.txtTestNG7Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtTestNG7Status.Location = new System.Drawing.Point(335, 487);
            this.txtTestNG7Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestNG7Status.Name = "txtTestNG7Status";
            this.txtTestNG7Status.ReadOnly = true;
            this.txtTestNG7Status.Size = new System.Drawing.Size(59, 26);
            this.txtTestNG7Status.TabIndex = 108;
            this.txtTestNG7Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label116
            // 
            this.label116.AutoSize = true;
            this.label116.Location = new System.Drawing.Point(221, 490);
            this.label116.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label116.Name = "label116";
            this.label116.Size = new System.Drawing.Size(83, 18);
            this.label116.TabIndex = 107;
            this.label116.Text = "7號測試NG:";
            // 
            // txtTestOK7Status
            // 
            this.txtTestOK7Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtTestOK7Status.Location = new System.Drawing.Point(335, 455);
            this.txtTestOK7Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestOK7Status.Name = "txtTestOK7Status";
            this.txtTestOK7Status.ReadOnly = true;
            this.txtTestOK7Status.Size = new System.Drawing.Size(59, 26);
            this.txtTestOK7Status.TabIndex = 106;
            this.txtTestOK7Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label117
            // 
            this.label117.AutoSize = true;
            this.label117.Location = new System.Drawing.Point(221, 458);
            this.label117.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label117.Name = "label117";
            this.label117.Size = new System.Drawing.Size(78, 18);
            this.label117.TabIndex = 105;
            this.label117.Text = "7號測試OK";
            // 
            // txtReady7Status
            // 
            this.txtReady7Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtReady7Status.Location = new System.Drawing.Point(335, 423);
            this.txtReady7Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtReady7Status.Name = "txtReady7Status";
            this.txtReady7Status.ReadOnly = true;
            this.txtReady7Status.Size = new System.Drawing.Size(59, 26);
            this.txtReady7Status.TabIndex = 104;
            this.txtReady7Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label118
            // 
            this.label118.AutoSize = true;
            this.label118.Location = new System.Drawing.Point(221, 426);
            this.label118.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label118.Name = "label118";
            this.label118.Size = new System.Drawing.Size(72, 18);
            this.label118.TabIndex = 103;
            this.label118.Text = "7號Ready:";
            // 
            // txtInfoTest6Status
            // 
            this.txtInfoTest6Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtInfoTest6Status.Location = new System.Drawing.Point(756, 379);
            this.txtInfoTest6Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoTest6Status.Name = "txtInfoTest6Status";
            this.txtInfoTest6Status.ReadOnly = true;
            this.txtInfoTest6Status.Size = new System.Drawing.Size(59, 26);
            this.txtInfoTest6Status.TabIndex = 102;
            this.txtInfoTest6Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label107
            // 
            this.label107.AutoSize = true;
            this.label107.Location = new System.Drawing.Point(647, 383);
            this.label107.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label107.Name = "label107";
            this.label107.Size = new System.Drawing.Size(94, 18);
            this.label107.TabIndex = 101;
            this.label107.Text = "6號通知測試:";
            // 
            // txtHaveDut6Status
            // 
            this.txtHaveDut6Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtHaveDut6Status.Location = new System.Drawing.Point(756, 347);
            this.txtHaveDut6Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtHaveDut6Status.Name = "txtHaveDut6Status";
            this.txtHaveDut6Status.ReadOnly = true;
            this.txtHaveDut6Status.Size = new System.Drawing.Size(59, 26);
            this.txtHaveDut6Status.TabIndex = 100;
            this.txtHaveDut6Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label108
            // 
            this.label108.AutoSize = true;
            this.label108.Location = new System.Drawing.Point(647, 350);
            this.label108.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label108.Name = "label108";
            this.label108.Size = new System.Drawing.Size(64, 18);
            this.label108.TabIndex = 99;
            this.label108.Text = "6號有料:";
            // 
            // txtOutOK6Status
            // 
            this.txtOutOK6Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtOutOK6Status.Location = new System.Drawing.Point(756, 315);
            this.txtOutOK6Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtOutOK6Status.Name = "txtOutOK6Status";
            this.txtOutOK6Status.ReadOnly = true;
            this.txtOutOK6Status.Size = new System.Drawing.Size(59, 26);
            this.txtOutOK6Status.TabIndex = 98;
            this.txtOutOK6Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label109
            // 
            this.label109.AutoSize = true;
            this.label109.Location = new System.Drawing.Point(647, 318);
            this.label109.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label109.Name = "label109";
            this.label109.Size = new System.Drawing.Size(94, 18);
            this.label109.TabIndex = 97;
            this.label109.Text = "6號出料到位:";
            // 
            // txtTestNG6Status
            // 
            this.txtTestNG6Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtTestNG6Status.Location = new System.Drawing.Point(756, 283);
            this.txtTestNG6Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestNG6Status.Name = "txtTestNG6Status";
            this.txtTestNG6Status.ReadOnly = true;
            this.txtTestNG6Status.Size = new System.Drawing.Size(59, 26);
            this.txtTestNG6Status.TabIndex = 96;
            this.txtTestNG6Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label110
            // 
            this.label110.AutoSize = true;
            this.label110.Location = new System.Drawing.Point(647, 291);
            this.label110.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label110.Name = "label110";
            this.label110.Size = new System.Drawing.Size(83, 18);
            this.label110.TabIndex = 95;
            this.label110.Text = "6號測試NG:";
            // 
            // txtTestOK6Status
            // 
            this.txtTestOK6Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtTestOK6Status.Location = new System.Drawing.Point(756, 251);
            this.txtTestOK6Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestOK6Status.Name = "txtTestOK6Status";
            this.txtTestOK6Status.ReadOnly = true;
            this.txtTestOK6Status.Size = new System.Drawing.Size(59, 26);
            this.txtTestOK6Status.TabIndex = 94;
            this.txtTestOK6Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label111
            // 
            this.label111.AutoSize = true;
            this.label111.Location = new System.Drawing.Point(647, 257);
            this.label111.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label111.Name = "label111";
            this.label111.Size = new System.Drawing.Size(78, 18);
            this.label111.TabIndex = 93;
            this.label111.Text = "6號測試OK";
            // 
            // txtReady6Status
            // 
            this.txtReady6Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtReady6Status.Location = new System.Drawing.Point(756, 219);
            this.txtReady6Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtReady6Status.Name = "txtReady6Status";
            this.txtReady6Status.ReadOnly = true;
            this.txtReady6Status.Size = new System.Drawing.Size(59, 26);
            this.txtReady6Status.TabIndex = 92;
            this.txtReady6Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label112
            // 
            this.label112.AutoSize = true;
            this.label112.Location = new System.Drawing.Point(647, 222);
            this.label112.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label112.Name = "label112";
            this.label112.Size = new System.Drawing.Size(72, 18);
            this.label112.TabIndex = 91;
            this.label112.Text = "6號Ready:";
            // 
            // txtInfoTest5Status
            // 
            this.txtInfoTest5Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtInfoTest5Status.Location = new System.Drawing.Point(544, 385);
            this.txtInfoTest5Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoTest5Status.Name = "txtInfoTest5Status";
            this.txtInfoTest5Status.ReadOnly = true;
            this.txtInfoTest5Status.Size = new System.Drawing.Size(59, 26);
            this.txtInfoTest5Status.TabIndex = 90;
            this.txtInfoTest5Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label99
            // 
            this.label99.AutoSize = true;
            this.label99.Location = new System.Drawing.Point(435, 390);
            this.label99.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label99.Name = "label99";
            this.label99.Size = new System.Drawing.Size(94, 18);
            this.label99.TabIndex = 89;
            this.label99.Text = "5號通知測試:";
            // 
            // txtHaveDut5Status
            // 
            this.txtHaveDut5Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtHaveDut5Status.Location = new System.Drawing.Point(544, 353);
            this.txtHaveDut5Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtHaveDut5Status.Name = "txtHaveDut5Status";
            this.txtHaveDut5Status.ReadOnly = true;
            this.txtHaveDut5Status.Size = new System.Drawing.Size(59, 26);
            this.txtHaveDut5Status.TabIndex = 88;
            this.txtHaveDut5Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label102
            // 
            this.label102.AutoSize = true;
            this.label102.Location = new System.Drawing.Point(435, 358);
            this.label102.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label102.Name = "label102";
            this.label102.Size = new System.Drawing.Size(64, 18);
            this.label102.TabIndex = 87;
            this.label102.Text = "5號有料:";
            // 
            // txtOutOK5Status
            // 
            this.txtOutOK5Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtOutOK5Status.Location = new System.Drawing.Point(544, 321);
            this.txtOutOK5Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtOutOK5Status.Name = "txtOutOK5Status";
            this.txtOutOK5Status.ReadOnly = true;
            this.txtOutOK5Status.Size = new System.Drawing.Size(59, 26);
            this.txtOutOK5Status.TabIndex = 86;
            this.txtOutOK5Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label103
            // 
            this.label103.AutoSize = true;
            this.label103.Location = new System.Drawing.Point(435, 326);
            this.label103.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label103.Name = "label103";
            this.label103.Size = new System.Drawing.Size(94, 18);
            this.label103.TabIndex = 85;
            this.label103.Text = "5號出料到位:";
            // 
            // txtTestNG5Status
            // 
            this.txtTestNG5Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtTestNG5Status.Location = new System.Drawing.Point(544, 289);
            this.txtTestNG5Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestNG5Status.Name = "txtTestNG5Status";
            this.txtTestNG5Status.ReadOnly = true;
            this.txtTestNG5Status.Size = new System.Drawing.Size(59, 26);
            this.txtTestNG5Status.TabIndex = 84;
            this.txtTestNG5Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label104
            // 
            this.label104.AutoSize = true;
            this.label104.Location = new System.Drawing.Point(435, 294);
            this.label104.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label104.Name = "label104";
            this.label104.Size = new System.Drawing.Size(83, 18);
            this.label104.TabIndex = 83;
            this.label104.Text = "5號測試NG:";
            // 
            // txtTestOK5Status
            // 
            this.txtTestOK5Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtTestOK5Status.Location = new System.Drawing.Point(544, 257);
            this.txtTestOK5Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestOK5Status.Name = "txtTestOK5Status";
            this.txtTestOK5Status.ReadOnly = true;
            this.txtTestOK5Status.Size = new System.Drawing.Size(59, 26);
            this.txtTestOK5Status.TabIndex = 82;
            this.txtTestOK5Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label105
            // 
            this.label105.AutoSize = true;
            this.label105.Location = new System.Drawing.Point(435, 262);
            this.label105.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label105.Name = "label105";
            this.label105.Size = new System.Drawing.Size(78, 18);
            this.label105.TabIndex = 81;
            this.label105.Text = "5號測試OK";
            // 
            // txtReady5Status
            // 
            this.txtReady5Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtReady5Status.Location = new System.Drawing.Point(544, 225);
            this.txtReady5Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtReady5Status.Name = "txtReady5Status";
            this.txtReady5Status.ReadOnly = true;
            this.txtReady5Status.Size = new System.Drawing.Size(59, 26);
            this.txtReady5Status.TabIndex = 80;
            this.txtReady5Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label106
            // 
            this.label106.AutoSize = true;
            this.label106.Location = new System.Drawing.Point(435, 230);
            this.label106.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label106.Name = "label106";
            this.label106.Size = new System.Drawing.Size(72, 18);
            this.label106.TabIndex = 79;
            this.label106.Text = "5號Ready:";
            // 
            // txtInfoTest4Status
            // 
            this.txtInfoTest4Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtInfoTest4Status.Location = new System.Drawing.Point(335, 388);
            this.txtInfoTest4Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoTest4Status.Name = "txtInfoTest4Status";
            this.txtInfoTest4Status.ReadOnly = true;
            this.txtInfoTest4Status.Size = new System.Drawing.Size(59, 26);
            this.txtInfoTest4Status.TabIndex = 78;
            this.txtInfoTest4Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label85
            // 
            this.label85.AutoSize = true;
            this.label85.Location = new System.Drawing.Point(221, 391);
            this.label85.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label85.Name = "label85";
            this.label85.Size = new System.Drawing.Size(94, 18);
            this.label85.TabIndex = 77;
            this.label85.Text = "4號通知測試:";
            // 
            // txtInfoTest3Status
            // 
            this.txtInfoTest3Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtInfoTest3Status.Location = new System.Drawing.Point(756, 180);
            this.txtInfoTest3Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoTest3Status.Name = "txtInfoTest3Status";
            this.txtInfoTest3Status.ReadOnly = true;
            this.txtInfoTest3Status.Size = new System.Drawing.Size(59, 26);
            this.txtInfoTest3Status.TabIndex = 76;
            this.txtInfoTest3Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label84
            // 
            this.label84.AutoSize = true;
            this.label84.Location = new System.Drawing.Point(647, 190);
            this.label84.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label84.Name = "label84";
            this.label84.Size = new System.Drawing.Size(94, 18);
            this.label84.TabIndex = 75;
            this.label84.Text = "3號通知測試:";
            // 
            // txtInfoTest2Status
            // 
            this.txtInfoTest2Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtInfoTest2Status.Location = new System.Drawing.Point(545, 187);
            this.txtInfoTest2Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoTest2Status.Name = "txtInfoTest2Status";
            this.txtInfoTest2Status.ReadOnly = true;
            this.txtInfoTest2Status.Size = new System.Drawing.Size(59, 26);
            this.txtInfoTest2Status.TabIndex = 74;
            this.txtInfoTest2Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label83
            // 
            this.label83.AutoSize = true;
            this.label83.Location = new System.Drawing.Point(435, 192);
            this.label83.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label83.Name = "label83";
            this.label83.Size = new System.Drawing.Size(94, 18);
            this.label83.TabIndex = 73;
            this.label83.Text = "2號通知測試:";
            // 
            // txtInfoTest1Status
            // 
            this.txtInfoTest1Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtInfoTest1Status.Location = new System.Drawing.Point(335, 189);
            this.txtInfoTest1Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoTest1Status.Name = "txtInfoTest1Status";
            this.txtInfoTest1Status.ReadOnly = true;
            this.txtInfoTest1Status.Size = new System.Drawing.Size(59, 26);
            this.txtInfoTest1Status.TabIndex = 72;
            this.txtInfoTest1Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label82
            // 
            this.label82.AutoSize = true;
            this.label82.Location = new System.Drawing.Point(221, 192);
            this.label82.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label82.Name = "label82";
            this.label82.Size = new System.Drawing.Size(94, 18);
            this.label82.TabIndex = 71;
            this.label82.Text = "1號通知測試:";
            this.label82.Click += new System.EventHandler(this.label82_Click);
            // 
            // txtHaveDut4Status
            // 
            this.txtHaveDut4Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtHaveDut4Status.Location = new System.Drawing.Point(335, 356);
            this.txtHaveDut4Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtHaveDut4Status.Name = "txtHaveDut4Status";
            this.txtHaveDut4Status.ReadOnly = true;
            this.txtHaveDut4Status.Size = new System.Drawing.Size(59, 26);
            this.txtHaveDut4Status.TabIndex = 70;
            this.txtHaveDut4Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label77
            // 
            this.label77.AutoSize = true;
            this.label77.Location = new System.Drawing.Point(221, 359);
            this.label77.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label77.Name = "label77";
            this.label77.Size = new System.Drawing.Size(64, 18);
            this.label77.TabIndex = 69;
            this.label77.Text = "4號有料:";
            // 
            // txtOutOK4Status
            // 
            this.txtOutOK4Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtOutOK4Status.Location = new System.Drawing.Point(335, 324);
            this.txtOutOK4Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtOutOK4Status.Name = "txtOutOK4Status";
            this.txtOutOK4Status.ReadOnly = true;
            this.txtOutOK4Status.Size = new System.Drawing.Size(59, 26);
            this.txtOutOK4Status.TabIndex = 68;
            this.txtOutOK4Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label78
            // 
            this.label78.AutoSize = true;
            this.label78.Location = new System.Drawing.Point(221, 327);
            this.label78.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label78.Name = "label78";
            this.label78.Size = new System.Drawing.Size(94, 18);
            this.label78.TabIndex = 67;
            this.label78.Text = "4號出料到位:";
            // 
            // txtTestNG4Status
            // 
            this.txtTestNG4Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtTestNG4Status.Location = new System.Drawing.Point(335, 292);
            this.txtTestNG4Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestNG4Status.Name = "txtTestNG4Status";
            this.txtTestNG4Status.ReadOnly = true;
            this.txtTestNG4Status.Size = new System.Drawing.Size(59, 26);
            this.txtTestNG4Status.TabIndex = 66;
            this.txtTestNG4Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label79
            // 
            this.label79.AutoSize = true;
            this.label79.Location = new System.Drawing.Point(221, 295);
            this.label79.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label79.Name = "label79";
            this.label79.Size = new System.Drawing.Size(83, 18);
            this.label79.TabIndex = 65;
            this.label79.Text = "4號測試NG:";
            // 
            // txtTestOK4Status
            // 
            this.txtTestOK4Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtTestOK4Status.Location = new System.Drawing.Point(335, 260);
            this.txtTestOK4Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestOK4Status.Name = "txtTestOK4Status";
            this.txtTestOK4Status.ReadOnly = true;
            this.txtTestOK4Status.Size = new System.Drawing.Size(59, 26);
            this.txtTestOK4Status.TabIndex = 64;
            this.txtTestOK4Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label80
            // 
            this.label80.AutoSize = true;
            this.label80.Location = new System.Drawing.Point(221, 263);
            this.label80.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label80.Name = "label80";
            this.label80.Size = new System.Drawing.Size(78, 18);
            this.label80.TabIndex = 63;
            this.label80.Text = "4號測試OK";
            // 
            // txtReady4Status
            // 
            this.txtReady4Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtReady4Status.Location = new System.Drawing.Point(335, 228);
            this.txtReady4Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtReady4Status.Name = "txtReady4Status";
            this.txtReady4Status.ReadOnly = true;
            this.txtReady4Status.Size = new System.Drawing.Size(59, 26);
            this.txtReady4Status.TabIndex = 62;
            this.txtReady4Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label81
            // 
            this.label81.AutoSize = true;
            this.label81.Location = new System.Drawing.Point(221, 231);
            this.label81.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label81.Name = "label81";
            this.label81.Size = new System.Drawing.Size(72, 18);
            this.label81.TabIndex = 61;
            this.label81.Text = "4號Ready:";
            // 
            // txtHaveDut3Status
            // 
            this.txtHaveDut3Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtHaveDut3Status.Location = new System.Drawing.Point(756, 149);
            this.txtHaveDut3Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtHaveDut3Status.Name = "txtHaveDut3Status";
            this.txtHaveDut3Status.ReadOnly = true;
            this.txtHaveDut3Status.Size = new System.Drawing.Size(59, 26);
            this.txtHaveDut3Status.TabIndex = 60;
            this.txtHaveDut3Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label72
            // 
            this.label72.AutoSize = true;
            this.label72.Location = new System.Drawing.Point(647, 158);
            this.label72.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label72.Name = "label72";
            this.label72.Size = new System.Drawing.Size(64, 18);
            this.label72.TabIndex = 59;
            this.label72.Text = "3號有料:";
            // 
            // txtOutOK3Status
            // 
            this.txtOutOK3Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtOutOK3Status.Location = new System.Drawing.Point(756, 119);
            this.txtOutOK3Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtOutOK3Status.Name = "txtOutOK3Status";
            this.txtOutOK3Status.ReadOnly = true;
            this.txtOutOK3Status.Size = new System.Drawing.Size(59, 26);
            this.txtOutOK3Status.TabIndex = 58;
            this.txtOutOK3Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label73
            // 
            this.label73.AutoSize = true;
            this.label73.Location = new System.Drawing.Point(647, 126);
            this.label73.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label73.Name = "label73";
            this.label73.Size = new System.Drawing.Size(94, 18);
            this.label73.TabIndex = 57;
            this.label73.Text = "3號出料到位:";
            // 
            // txtTestNG3Status
            // 
            this.txtTestNG3Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtTestNG3Status.Location = new System.Drawing.Point(756, 88);
            this.txtTestNG3Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestNG3Status.Name = "txtTestNG3Status";
            this.txtTestNG3Status.ReadOnly = true;
            this.txtTestNG3Status.Size = new System.Drawing.Size(59, 26);
            this.txtTestNG3Status.TabIndex = 56;
            this.txtTestNG3Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label74
            // 
            this.label74.AutoSize = true;
            this.label74.Location = new System.Drawing.Point(647, 94);
            this.label74.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label74.Name = "label74";
            this.label74.Size = new System.Drawing.Size(83, 18);
            this.label74.TabIndex = 55;
            this.label74.Text = "3號測試NG:";
            // 
            // txtTestOK3Status
            // 
            this.txtTestOK3Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtTestOK3Status.Location = new System.Drawing.Point(756, 57);
            this.txtTestOK3Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestOK3Status.Name = "txtTestOK3Status";
            this.txtTestOK3Status.ReadOnly = true;
            this.txtTestOK3Status.Size = new System.Drawing.Size(59, 26);
            this.txtTestOK3Status.TabIndex = 54;
            this.txtTestOK3Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label75
            // 
            this.label75.AutoSize = true;
            this.label75.Location = new System.Drawing.Point(647, 62);
            this.label75.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label75.Name = "label75";
            this.label75.Size = new System.Drawing.Size(78, 18);
            this.label75.TabIndex = 53;
            this.label75.Text = "3號測試OK";
            // 
            // txtReady3Status
            // 
            this.txtReady3Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtReady3Status.Location = new System.Drawing.Point(756, 25);
            this.txtReady3Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtReady3Status.Name = "txtReady3Status";
            this.txtReady3Status.ReadOnly = true;
            this.txtReady3Status.Size = new System.Drawing.Size(59, 26);
            this.txtReady3Status.TabIndex = 52;
            this.txtReady3Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label76
            // 
            this.label76.AutoSize = true;
            this.label76.Location = new System.Drawing.Point(647, 30);
            this.label76.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label76.Name = "label76";
            this.label76.Size = new System.Drawing.Size(72, 18);
            this.label76.TabIndex = 51;
            this.label76.Text = "3號Ready:";
            // 
            // txtHaveDut2Status
            // 
            this.txtHaveDut2Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtHaveDut2Status.Location = new System.Drawing.Point(544, 155);
            this.txtHaveDut2Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtHaveDut2Status.Name = "txtHaveDut2Status";
            this.txtHaveDut2Status.ReadOnly = true;
            this.txtHaveDut2Status.Size = new System.Drawing.Size(59, 26);
            this.txtHaveDut2Status.TabIndex = 50;
            this.txtHaveDut2Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label67
            // 
            this.label67.AutoSize = true;
            this.label67.Location = new System.Drawing.Point(435, 160);
            this.label67.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label67.Name = "label67";
            this.label67.Size = new System.Drawing.Size(64, 18);
            this.label67.TabIndex = 49;
            this.label67.Text = "2號有料:";
            // 
            // txtOutOK2Status
            // 
            this.txtOutOK2Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtOutOK2Status.Location = new System.Drawing.Point(544, 123);
            this.txtOutOK2Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtOutOK2Status.Name = "txtOutOK2Status";
            this.txtOutOK2Status.ReadOnly = true;
            this.txtOutOK2Status.Size = new System.Drawing.Size(59, 26);
            this.txtOutOK2Status.TabIndex = 48;
            this.txtOutOK2Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label68
            // 
            this.label68.AutoSize = true;
            this.label68.Location = new System.Drawing.Point(435, 128);
            this.label68.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label68.Name = "label68";
            this.label68.Size = new System.Drawing.Size(94, 18);
            this.label68.TabIndex = 47;
            this.label68.Text = "2號出料到位:";
            // 
            // txtTestNG2Status
            // 
            this.txtTestNG2Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtTestNG2Status.Location = new System.Drawing.Point(544, 91);
            this.txtTestNG2Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestNG2Status.Name = "txtTestNG2Status";
            this.txtTestNG2Status.ReadOnly = true;
            this.txtTestNG2Status.Size = new System.Drawing.Size(59, 26);
            this.txtTestNG2Status.TabIndex = 46;
            this.txtTestNG2Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label69
            // 
            this.label69.AutoSize = true;
            this.label69.Location = new System.Drawing.Point(435, 96);
            this.label69.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label69.Name = "label69";
            this.label69.Size = new System.Drawing.Size(83, 18);
            this.label69.TabIndex = 45;
            this.label69.Text = "2號測試NG:";
            // 
            // txtTestOK2Status
            // 
            this.txtTestOK2Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtTestOK2Status.Location = new System.Drawing.Point(544, 59);
            this.txtTestOK2Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestOK2Status.Name = "txtTestOK2Status";
            this.txtTestOK2Status.ReadOnly = true;
            this.txtTestOK2Status.Size = new System.Drawing.Size(59, 26);
            this.txtTestOK2Status.TabIndex = 44;
            this.txtTestOK2Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label70
            // 
            this.label70.AutoSize = true;
            this.label70.Location = new System.Drawing.Point(435, 64);
            this.label70.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label70.Name = "label70";
            this.label70.Size = new System.Drawing.Size(78, 18);
            this.label70.TabIndex = 43;
            this.label70.Text = "2號測試OK";
            // 
            // txtReady2Status
            // 
            this.txtReady2Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtReady2Status.Location = new System.Drawing.Point(544, 27);
            this.txtReady2Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtReady2Status.Name = "txtReady2Status";
            this.txtReady2Status.ReadOnly = true;
            this.txtReady2Status.Size = new System.Drawing.Size(59, 26);
            this.txtReady2Status.TabIndex = 42;
            this.txtReady2Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label71
            // 
            this.label71.AutoSize = true;
            this.label71.Location = new System.Drawing.Point(435, 30);
            this.label71.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label71.Name = "label71";
            this.label71.Size = new System.Drawing.Size(72, 18);
            this.label71.TabIndex = 41;
            this.label71.Text = "2號Ready:";
            // 
            // txtHaveDut1Status
            // 
            this.txtHaveDut1Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtHaveDut1Status.Location = new System.Drawing.Point(335, 157);
            this.txtHaveDut1Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtHaveDut1Status.Name = "txtHaveDut1Status";
            this.txtHaveDut1Status.ReadOnly = true;
            this.txtHaveDut1Status.Size = new System.Drawing.Size(59, 26);
            this.txtHaveDut1Status.TabIndex = 40;
            this.txtHaveDut1Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label62
            // 
            this.label62.AutoSize = true;
            this.label62.Location = new System.Drawing.Point(221, 160);
            this.label62.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label62.Name = "label62";
            this.label62.Size = new System.Drawing.Size(64, 18);
            this.label62.TabIndex = 39;
            this.label62.Text = "1號有料:";
            // 
            // txtOutOK1Status
            // 
            this.txtOutOK1Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtOutOK1Status.Location = new System.Drawing.Point(335, 125);
            this.txtOutOK1Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtOutOK1Status.Name = "txtOutOK1Status";
            this.txtOutOK1Status.ReadOnly = true;
            this.txtOutOK1Status.Size = new System.Drawing.Size(59, 26);
            this.txtOutOK1Status.TabIndex = 38;
            this.txtOutOK1Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label63
            // 
            this.label63.AutoSize = true;
            this.label63.Location = new System.Drawing.Point(221, 128);
            this.label63.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label63.Name = "label63";
            this.label63.Size = new System.Drawing.Size(94, 18);
            this.label63.TabIndex = 37;
            this.label63.Text = "1號出料到位:";
            // 
            // txtTestNG1Status
            // 
            this.txtTestNG1Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtTestNG1Status.Location = new System.Drawing.Point(335, 93);
            this.txtTestNG1Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestNG1Status.Name = "txtTestNG1Status";
            this.txtTestNG1Status.ReadOnly = true;
            this.txtTestNG1Status.Size = new System.Drawing.Size(59, 26);
            this.txtTestNG1Status.TabIndex = 36;
            this.txtTestNG1Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label64
            // 
            this.label64.AutoSize = true;
            this.label64.Location = new System.Drawing.Point(221, 96);
            this.label64.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label64.Name = "label64";
            this.label64.Size = new System.Drawing.Size(83, 18);
            this.label64.TabIndex = 31;
            this.label64.Text = "1號測試NG:";
            // 
            // txtTestOK1Status
            // 
            this.txtTestOK1Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtTestOK1Status.Location = new System.Drawing.Point(335, 61);
            this.txtTestOK1Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestOK1Status.Name = "txtTestOK1Status";
            this.txtTestOK1Status.ReadOnly = true;
            this.txtTestOK1Status.Size = new System.Drawing.Size(59, 26);
            this.txtTestOK1Status.TabIndex = 34;
            this.txtTestOK1Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label65
            // 
            this.label65.AutoSize = true;
            this.label65.Location = new System.Drawing.Point(221, 64);
            this.label65.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label65.Name = "label65";
            this.label65.Size = new System.Drawing.Size(78, 18);
            this.label65.TabIndex = 31;
            this.label65.Text = "1號測試OK";
            // 
            // txtReady1Status
            // 
            this.txtReady1Status.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtReady1Status.Location = new System.Drawing.Point(335, 29);
            this.txtReady1Status.Margin = new System.Windows.Forms.Padding(4);
            this.txtReady1Status.Name = "txtReady1Status";
            this.txtReady1Status.ReadOnly = true;
            this.txtReady1Status.Size = new System.Drawing.Size(59, 26);
            this.txtReady1Status.TabIndex = 32;
            this.txtReady1Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label66
            // 
            this.label66.AutoSize = true;
            this.label66.Location = new System.Drawing.Point(221, 35);
            this.label66.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label66.Name = "label66";
            this.label66.Size = new System.Drawing.Size(72, 18);
            this.label66.TabIndex = 31;
            this.label66.Text = "1號Ready:";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(-2, 140);
            this.label22.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(87, 18);
            this.label22.TabIndex = 29;
            this.label22.Text = "條碼槍觸發:";
            // 
            // txtBarocdeStatus
            // 
            this.txtBarocdeStatus.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtBarocdeStatus.Location = new System.Drawing.Point(143, 137);
            this.txtBarocdeStatus.Margin = new System.Windows.Forms.Padding(4);
            this.txtBarocdeStatus.Name = "txtBarocdeStatus";
            this.txtBarocdeStatus.ReadOnly = true;
            this.txtBarocdeStatus.Size = new System.Drawing.Size(48, 26);
            this.txtBarocdeStatus.TabIndex = 30;
            this.txtBarocdeStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(33, 347);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(94, 18);
            this.label14.TabIndex = 27;
            this.label14.Text = "4號機器放料:";
            // 
            // txt4thWantDutStatus
            // 
            this.txt4thWantDutStatus.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txt4thWantDutStatus.Location = new System.Drawing.Point(139, 339);
            this.txt4thWantDutStatus.Margin = new System.Windows.Forms.Padding(4);
            this.txt4thWantDutStatus.Name = "txt4thWantDutStatus";
            this.txt4thWantDutStatus.ReadOnly = true;
            this.txt4thWantDutStatus.Size = new System.Drawing.Size(48, 26);
            this.txt4thWantDutStatus.TabIndex = 28;
            this.txt4thWantDutStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(33, 311);
            this.label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(94, 18);
            this.label15.TabIndex = 25;
            this.label15.Text = "3號機器放料:";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(-3, 37);
            this.label21.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(114, 18);
            this.label21.TabIndex = 15;
            this.label21.Text = "通知手臂Sensor:";
            // 
            // txtInfoRobotStatus
            // 
            this.txtInfoRobotStatus.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtInfoRobotStatus.Location = new System.Drawing.Point(143, 33);
            this.txtInfoRobotStatus.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoRobotStatus.Name = "txtInfoRobotStatus";
            this.txtInfoRobotStatus.ReadOnly = true;
            this.txtInfoRobotStatus.Size = new System.Drawing.Size(48, 26);
            this.txtInfoRobotStatus.TabIndex = 17;
            this.txtInfoRobotStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt3rdWantDutStatus
            // 
            this.txt3rdWantDutStatus.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txt3rdWantDutStatus.Location = new System.Drawing.Point(139, 304);
            this.txt3rdWantDutStatus.Margin = new System.Windows.Forms.Padding(4);
            this.txt3rdWantDutStatus.Name = "txt3rdWantDutStatus";
            this.txt3rdWantDutStatus.ReadOnly = true;
            this.txt3rdWantDutStatus.Size = new System.Drawing.Size(48, 26);
            this.txt3rdWantDutStatus.TabIndex = 26;
            this.txt3rdWantDutStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(-3, 71);
            this.label20.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(102, 18);
            this.label20.TabIndex = 16;
            this.label20.Text = "第一個抓取點:";
            // 
            // txt1stPositionStatus
            // 
            this.txt1stPositionStatus.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txt1stPositionStatus.Location = new System.Drawing.Point(143, 68);
            this.txt1stPositionStatus.Margin = new System.Windows.Forms.Padding(4);
            this.txt1stPositionStatus.Name = "txt1stPositionStatus";
            this.txt1stPositionStatus.ReadOnly = true;
            this.txt1stPositionStatus.Size = new System.Drawing.Size(48, 26);
            this.txt1stPositionStatus.TabIndex = 18;
            this.txt1stPositionStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt2ndWantDutStatus
            // 
            this.txt2ndWantDutStatus.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txt2ndWantDutStatus.Location = new System.Drawing.Point(139, 269);
            this.txt2ndWantDutStatus.Margin = new System.Windows.Forms.Padding(4);
            this.txt2ndWantDutStatus.Name = "txt2ndWantDutStatus";
            this.txt2ndWantDutStatus.ReadOnly = true;
            this.txt2ndWantDutStatus.Size = new System.Drawing.Size(48, 26);
            this.txt2ndWantDutStatus.TabIndex = 24;
            this.txt2ndWantDutStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(-3, 106);
            this.label19.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(62, 18);
            this.label19.TabIndex = 19;
            this.label19.Text = "UR 運行:";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(33, 275);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(94, 18);
            this.label17.TabIndex = 23;
            this.label17.Text = "2號機器放料:";
            // 
            // txtUrRunStatus
            // 
            this.txtUrRunStatus.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtUrRunStatus.Location = new System.Drawing.Point(143, 103);
            this.txtUrRunStatus.Margin = new System.Windows.Forms.Padding(4);
            this.txtUrRunStatus.Name = "txtUrRunStatus";
            this.txtUrRunStatus.ReadOnly = true;
            this.txtUrRunStatus.Size = new System.Drawing.Size(48, 26);
            this.txtUrRunStatus.TabIndex = 20;
            this.txtUrRunStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt1stWantDutStatus
            // 
            this.txt1stWantDutStatus.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txt1stWantDutStatus.Location = new System.Drawing.Point(139, 235);
            this.txt1stWantDutStatus.Margin = new System.Windows.Forms.Padding(4);
            this.txt1stWantDutStatus.Name = "txt1stWantDutStatus";
            this.txt1stWantDutStatus.ReadOnly = true;
            this.txt1stWantDutStatus.Size = new System.Drawing.Size(48, 26);
            this.txt1stWantDutStatus.TabIndex = 22;
            this.txt1stWantDutStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(33, 239);
            this.label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(94, 18);
            this.label18.TabIndex = 21;
            this.label18.Text = "1號機器放料:";
            // 
            // btnClearSN
            // 
            this.btnClearSN.Location = new System.Drawing.Point(303, 4);
            this.btnClearSN.Margin = new System.Windows.Forms.Padding(4);
            this.btnClearSN.Name = "btnClearSN";
            this.btnClearSN.Size = new System.Drawing.Size(88, 47);
            this.btnClearSN.TabIndex = 3;
            this.btnClearSN.Text = "清除條碼";
            this.btnClearSN.UseVisualStyleBackColor = true;
            this.btnClearSN.Click += new System.EventHandler(this.btnClearSN_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(207, 4);
            this.btnClear.Margin = new System.Windows.Forms.Padding(4);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(88, 47);
            this.btnClear.TabIndex = 2;
            this.btnClear.Text = "重置数据";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(111, 4);
            this.btnStop.Margin = new System.Windows.Forms.Padding(4);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(88, 47);
            this.btnStop.TabIndex = 1;
            this.btnStop.Text = "停止監控";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(15, 4);
            this.btnStart.Margin = new System.Windows.Forms.Padding(4);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(88, 47);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "開始監控";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // tabMain
            // 
            this.tabMain.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.tabMain.Appearance = System.Windows.Forms.TabAppearance.Buttons;
            this.tabMain.Controls.Add(this.tabMonitor);
            this.tabMain.Controls.Add(this.tabSetting);
            this.tabMain.Controls.Add(this.tabPLC);
            this.tabMain.Location = new System.Drawing.Point(16, 81);
            this.tabMain.Margin = new System.Windows.Forms.Padding(4);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1428, 945);
            this.tabMain.TabIndex = 1;
            // 
            // tabPLC
            // 
            this.tabPLC.Controls.Add(this.groupBox1);
            this.tabPLC.Location = new System.Drawing.Point(4, 28);
            this.tabPLC.Margin = new System.Windows.Forms.Padding(4);
            this.tabPLC.Name = "tabPLC";
            this.tabPLC.Size = new System.Drawing.Size(1420, 913);
            this.tabPLC.TabIndex = 2;
            this.tabPLC.Text = "PLC";
            this.tabPLC.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(222)))), ((int)(((byte)(222)))));
            this.groupBox1.Controls.Add(this.textBox_ss8);
            this.groupBox1.Controls.Add(this.label169);
            this.groupBox1.Controls.Add(this.textBox_ss7);
            this.groupBox1.Controls.Add(this.label170);
            this.groupBox1.Controls.Add(this.textBox_ss6);
            this.groupBox1.Controls.Add(this.label171);
            this.groupBox1.Controls.Add(this.textBox_ss5);
            this.groupBox1.Controls.Add(this.label172);
            this.groupBox1.Controls.Add(this.txtInfoTest8);
            this.groupBox1.Controls.Add(this.label145);
            this.groupBox1.Controls.Add(this.txtHaveDut8);
            this.groupBox1.Controls.Add(this.label146);
            this.groupBox1.Controls.Add(this.txtOutOK8);
            this.groupBox1.Controls.Add(this.label147);
            this.groupBox1.Controls.Add(this.txtTestNG8);
            this.groupBox1.Controls.Add(this.label148);
            this.groupBox1.Controls.Add(this.txtTestOK8);
            this.groupBox1.Controls.Add(this.label149);
            this.groupBox1.Controls.Add(this.txtReady8);
            this.groupBox1.Controls.Add(this.label150);
            this.groupBox1.Controls.Add(this.txtInfoTest7);
            this.groupBox1.Controls.Add(this.label151);
            this.groupBox1.Controls.Add(this.txtHaveDut7);
            this.groupBox1.Controls.Add(this.label152);
            this.groupBox1.Controls.Add(this.txtOutOK7);
            this.groupBox1.Controls.Add(this.label153);
            this.groupBox1.Controls.Add(this.txtTestNG7);
            this.groupBox1.Controls.Add(this.label154);
            this.groupBox1.Controls.Add(this.txtTestOK7);
            this.groupBox1.Controls.Add(this.label155);
            this.groupBox1.Controls.Add(this.txtReady7);
            this.groupBox1.Controls.Add(this.label156);
            this.groupBox1.Controls.Add(this.txtInfoTest6);
            this.groupBox1.Controls.Add(this.label157);
            this.groupBox1.Controls.Add(this.txtHaveDut6);
            this.groupBox1.Controls.Add(this.label158);
            this.groupBox1.Controls.Add(this.txtOutOK6);
            this.groupBox1.Controls.Add(this.label159);
            this.groupBox1.Controls.Add(this.txtTestNG6);
            this.groupBox1.Controls.Add(this.label160);
            this.groupBox1.Controls.Add(this.txtTestOK6);
            this.groupBox1.Controls.Add(this.label161);
            this.groupBox1.Controls.Add(this.txtReady6);
            this.groupBox1.Controls.Add(this.label162);
            this.groupBox1.Controls.Add(this.txtInfoTest5);
            this.groupBox1.Controls.Add(this.label163);
            this.groupBox1.Controls.Add(this.txtHaveDut5);
            this.groupBox1.Controls.Add(this.label164);
            this.groupBox1.Controls.Add(this.txtOutOK5);
            this.groupBox1.Controls.Add(this.label165);
            this.groupBox1.Controls.Add(this.txtTestNG5);
            this.groupBox1.Controls.Add(this.label166);
            this.groupBox1.Controls.Add(this.txtTestOK5);
            this.groupBox1.Controls.Add(this.label167);
            this.groupBox1.Controls.Add(this.txtReady5);
            this.groupBox1.Controls.Add(this.label168);
            this.groupBox1.Controls.Add(this.txt8thWantDut);
            this.groupBox1.Controls.Add(this.label141);
            this.groupBox1.Controls.Add(this.txt7rdWantDut);
            this.groupBox1.Controls.Add(this.label142);
            this.groupBox1.Controls.Add(this.txt6ndWantDut);
            this.groupBox1.Controls.Add(this.label143);
            this.groupBox1.Controls.Add(this.txt5stWantDut);
            this.groupBox1.Controls.Add(this.label144);
            this.groupBox1.Controls.Add(this.textBox_ss4);
            this.groupBox1.Controls.Add(this.label97);
            this.groupBox1.Controls.Add(this.textBox_ss3);
            this.groupBox1.Controls.Add(this.label96);
            this.groupBox1.Controls.Add(this.textBox_ss2);
            this.groupBox1.Controls.Add(this.label95);
            this.groupBox1.Controls.Add(this.textBox_ss1);
            this.groupBox1.Controls.Add(this.label94);
            this.groupBox1.Controls.Add(this.textBox_line);
            this.groupBox1.Controls.Add(this.label88);
            this.groupBox1.Controls.Add(this.textBox_URchange);
            this.groupBox1.Controls.Add(this.txtInfoTest4);
            this.groupBox1.Controls.Add(this.label56);
            this.groupBox1.Controls.Add(this.textBox_status);
            this.groupBox1.Controls.Add(this.txtHaveDut4);
            this.groupBox1.Controls.Add(this.label57);
            this.groupBox1.Controls.Add(this.txtOutOK4);
            this.groupBox1.Controls.Add(this.label101);
            this.groupBox1.Controls.Add(this.label98);
            this.groupBox1.Controls.Add(this.label52);
            this.groupBox1.Controls.Add(this.txtTestNG4);
            this.groupBox1.Controls.Add(this.label53);
            this.groupBox1.Controls.Add(this.txtTestOK4);
            this.groupBox1.Controls.Add(this.label54);
            this.groupBox1.Controls.Add(this.txtReady4);
            this.groupBox1.Controls.Add(this.label55);
            this.groupBox1.Controls.Add(this.txtInfoTest3);
            this.groupBox1.Controls.Add(this.label50);
            this.groupBox1.Controls.Add(this.txtHaveDut3);
            this.groupBox1.Controls.Add(this.label51);
            this.groupBox1.Controls.Add(this.txtOutOK3);
            this.groupBox1.Controls.Add(this.label48);
            this.groupBox1.Controls.Add(this.txtTestNG3);
            this.groupBox1.Controls.Add(this.label49);
            this.groupBox1.Controls.Add(this.txtTestOK3);
            this.groupBox1.Controls.Add(this.label46);
            this.groupBox1.Controls.Add(this.txtReady3);
            this.groupBox1.Controls.Add(this.label47);
            this.groupBox1.Controls.Add(this.txtInfoTest2);
            this.groupBox1.Controls.Add(this.label42);
            this.groupBox1.Controls.Add(this.txtHaveDut2);
            this.groupBox1.Controls.Add(this.label43);
            this.groupBox1.Controls.Add(this.txtOutOK2);
            this.groupBox1.Controls.Add(this.label44);
            this.groupBox1.Controls.Add(this.txtTestNG2);
            this.groupBox1.Controls.Add(this.label45);
            this.groupBox1.Controls.Add(this.txtTestOK2);
            this.groupBox1.Controls.Add(this.label40);
            this.groupBox1.Controls.Add(this.txtReady2);
            this.groupBox1.Controls.Add(this.label41);
            this.groupBox1.Controls.Add(this.txtInfoTest1);
            this.groupBox1.Controls.Add(this.label39);
            this.groupBox1.Controls.Add(this.txtHaveDut1);
            this.groupBox1.Controls.Add(this.label38);
            this.groupBox1.Controls.Add(this.txtOutOK1);
            this.groupBox1.Controls.Add(this.label34);
            this.groupBox1.Controls.Add(this.txtTestNG1);
            this.groupBox1.Controls.Add(this.label35);
            this.groupBox1.Controls.Add(this.txtTestOK1);
            this.groupBox1.Controls.Add(this.label36);
            this.groupBox1.Controls.Add(this.txtReady1);
            this.groupBox1.Controls.Add(this.label37);
            this.groupBox1.Controls.Add(this.txt4thWantDut);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txt3rdWantDut);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txt2ndWantDut);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txt1stWantDut);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtUrRun);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txt1stPosition);
            this.groupBox1.Controls.Add(this.txtInfoRobot);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtPLCIP);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(1420, 436);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "PLC Setting";
            // 
            // textBox_ss8
            // 
            this.textBox_ss8.Location = new System.Drawing.Point(1281, 376);
            this.textBox_ss8.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_ss8.Name = "textBox_ss8";
            this.textBox_ss8.Size = new System.Drawing.Size(55, 26);
            this.textBox_ss8.TabIndex = 137;
            this.textBox_ss8.Text = "M2058";
            this.textBox_ss8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox_ss8.TextChanged += new System.EventHandler(this.textBox_ss8_TextChanged);
            // 
            // label169
            // 
            this.label169.AutoSize = true;
            this.label169.Location = new System.Drawing.Point(1172, 380);
            this.label169.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label169.Name = "label169";
            this.label169.Size = new System.Drawing.Size(56, 18);
            this.label169.TabIndex = 136;
            this.label169.Text = "8#啟停:";
            // 
            // textBox_ss7
            // 
            this.textBox_ss7.Location = new System.Drawing.Point(1281, 340);
            this.textBox_ss7.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_ss7.Name = "textBox_ss7";
            this.textBox_ss7.Size = new System.Drawing.Size(55, 26);
            this.textBox_ss7.TabIndex = 135;
            this.textBox_ss7.Text = "M2057";
            this.textBox_ss7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox_ss7.TextChanged += new System.EventHandler(this.textBox_ss7_TextChanged);
            // 
            // label170
            // 
            this.label170.AutoSize = true;
            this.label170.Location = new System.Drawing.Point(1172, 344);
            this.label170.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label170.Name = "label170";
            this.label170.Size = new System.Drawing.Size(56, 18);
            this.label170.TabIndex = 134;
            this.label170.Text = "7#啟停:";
            // 
            // textBox_ss6
            // 
            this.textBox_ss6.Location = new System.Drawing.Point(1281, 305);
            this.textBox_ss6.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_ss6.Name = "textBox_ss6";
            this.textBox_ss6.Size = new System.Drawing.Size(55, 26);
            this.textBox_ss6.TabIndex = 133;
            this.textBox_ss6.Text = "M2056";
            this.textBox_ss6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox_ss6.TextChanged += new System.EventHandler(this.textBox_ss6_TextChanged);
            // 
            // label171
            // 
            this.label171.AutoSize = true;
            this.label171.Location = new System.Drawing.Point(1172, 309);
            this.label171.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label171.Name = "label171";
            this.label171.Size = new System.Drawing.Size(56, 18);
            this.label171.TabIndex = 132;
            this.label171.Text = "6#啟停:";
            // 
            // textBox_ss5
            // 
            this.textBox_ss5.Location = new System.Drawing.Point(1281, 272);
            this.textBox_ss5.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_ss5.Name = "textBox_ss5";
            this.textBox_ss5.Size = new System.Drawing.Size(55, 26);
            this.textBox_ss5.TabIndex = 131;
            this.textBox_ss5.Text = "M2055";
            this.textBox_ss5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox_ss5.TextChanged += new System.EventHandler(this.textBox_ss5_TextChanged);
            // 
            // label172
            // 
            this.label172.AutoSize = true;
            this.label172.Location = new System.Drawing.Point(1172, 276);
            this.label172.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label172.Name = "label172";
            this.label172.Size = new System.Drawing.Size(56, 18);
            this.label172.TabIndex = 130;
            this.label172.Text = "5#啟停:";
            // 
            // txtInfoTest8
            // 
            this.txtInfoTest8.Location = new System.Drawing.Point(1056, 381);
            this.txtInfoTest8.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoTest8.Name = "txtInfoTest8";
            this.txtInfoTest8.Size = new System.Drawing.Size(55, 26);
            this.txtInfoTest8.TabIndex = 129;
            this.txtInfoTest8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtInfoTest8.TextChanged += new System.EventHandler(this.txtInfoTest8_TextChanged);
            // 
            // label145
            // 
            this.label145.AutoSize = true;
            this.label145.Location = new System.Drawing.Point(924, 387);
            this.label145.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label145.Name = "label145";
            this.label145.Size = new System.Drawing.Size(94, 18);
            this.label145.TabIndex = 128;
            this.label145.Text = "8號通知測試:";
            // 
            // txtHaveDut8
            // 
            this.txtHaveDut8.Location = new System.Drawing.Point(1056, 348);
            this.txtHaveDut8.Margin = new System.Windows.Forms.Padding(4);
            this.txtHaveDut8.Name = "txtHaveDut8";
            this.txtHaveDut8.Size = new System.Drawing.Size(55, 26);
            this.txtHaveDut8.TabIndex = 127;
            this.txtHaveDut8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtHaveDut8.TextChanged += new System.EventHandler(this.txtHaveDut8_TextChanged);
            // 
            // label146
            // 
            this.label146.AutoSize = true;
            this.label146.Location = new System.Drawing.Point(924, 353);
            this.label146.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label146.Name = "label146";
            this.label146.Size = new System.Drawing.Size(64, 18);
            this.label146.TabIndex = 126;
            this.label146.Text = "8號有料:";
            // 
            // txtOutOK8
            // 
            this.txtOutOK8.Location = new System.Drawing.Point(1056, 317);
            this.txtOutOK8.Margin = new System.Windows.Forms.Padding(4);
            this.txtOutOK8.Name = "txtOutOK8";
            this.txtOutOK8.Size = new System.Drawing.Size(55, 26);
            this.txtOutOK8.TabIndex = 125;
            this.txtOutOK8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtOutOK8.TextChanged += new System.EventHandler(this.txtOutOK8_TextChanged);
            // 
            // label147
            // 
            this.label147.AutoSize = true;
            this.label147.Location = new System.Drawing.Point(924, 323);
            this.label147.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label147.Name = "label147";
            this.label147.Size = new System.Drawing.Size(94, 18);
            this.label147.TabIndex = 124;
            this.label147.Text = "8號出料到位:";
            // 
            // txtTestNG8
            // 
            this.txtTestNG8.Location = new System.Drawing.Point(1056, 284);
            this.txtTestNG8.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestNG8.Name = "txtTestNG8";
            this.txtTestNG8.Size = new System.Drawing.Size(55, 26);
            this.txtTestNG8.TabIndex = 123;
            this.txtTestNG8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTestNG8.TextChanged += new System.EventHandler(this.txtTestNG8_TextChanged);
            // 
            // label148
            // 
            this.label148.AutoSize = true;
            this.label148.Location = new System.Drawing.Point(924, 289);
            this.label148.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label148.Name = "label148";
            this.label148.Size = new System.Drawing.Size(83, 18);
            this.label148.TabIndex = 122;
            this.label148.Text = "8號測試NG:";
            // 
            // txtTestOK8
            // 
            this.txtTestOK8.Location = new System.Drawing.Point(1056, 251);
            this.txtTestOK8.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestOK8.Name = "txtTestOK8";
            this.txtTestOK8.Size = new System.Drawing.Size(55, 26);
            this.txtTestOK8.TabIndex = 121;
            this.txtTestOK8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTestOK8.TextChanged += new System.EventHandler(this.txtTestOK8_TextChanged);
            // 
            // label149
            // 
            this.label149.AutoSize = true;
            this.label149.Location = new System.Drawing.Point(924, 256);
            this.label149.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label149.Name = "label149";
            this.label149.Size = new System.Drawing.Size(82, 18);
            this.label149.TabIndex = 120;
            this.label149.Text = "8號測試OK:";
            // 
            // txtReady8
            // 
            this.txtReady8.Location = new System.Drawing.Point(1056, 217);
            this.txtReady8.Margin = new System.Windows.Forms.Padding(4);
            this.txtReady8.Name = "txtReady8";
            this.txtReady8.Size = new System.Drawing.Size(55, 26);
            this.txtReady8.TabIndex = 119;
            this.txtReady8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtReady8.TextChanged += new System.EventHandler(this.txtReady8_TextChanged);
            // 
            // label150
            // 
            this.label150.AutoSize = true;
            this.label150.Location = new System.Drawing.Point(924, 223);
            this.label150.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label150.Name = "label150";
            this.label150.Size = new System.Drawing.Size(114, 18);
            this.label150.TabIndex = 118;
            this.label150.Text = "8號Ready/Alarm:";
            // 
            // txtInfoTest7
            // 
            this.txtInfoTest7.Location = new System.Drawing.Point(1056, 184);
            this.txtInfoTest7.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoTest7.Name = "txtInfoTest7";
            this.txtInfoTest7.Size = new System.Drawing.Size(55, 26);
            this.txtInfoTest7.TabIndex = 117;
            this.txtInfoTest7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtInfoTest7.TextChanged += new System.EventHandler(this.txtInfoTest7_TextChanged);
            // 
            // label151
            // 
            this.label151.AutoSize = true;
            this.label151.Location = new System.Drawing.Point(924, 189);
            this.label151.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label151.Name = "label151";
            this.label151.Size = new System.Drawing.Size(94, 18);
            this.label151.TabIndex = 116;
            this.label151.Text = "7號通知測試:";
            // 
            // txtHaveDut7
            // 
            this.txtHaveDut7.Location = new System.Drawing.Point(1056, 151);
            this.txtHaveDut7.Margin = new System.Windows.Forms.Padding(4);
            this.txtHaveDut7.Name = "txtHaveDut7";
            this.txtHaveDut7.Size = new System.Drawing.Size(55, 26);
            this.txtHaveDut7.TabIndex = 115;
            this.txtHaveDut7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtHaveDut7.TextChanged += new System.EventHandler(this.txtHaveDut7_TextChanged);
            // 
            // label152
            // 
            this.label152.AutoSize = true;
            this.label152.Location = new System.Drawing.Point(924, 156);
            this.label152.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label152.Name = "label152";
            this.label152.Size = new System.Drawing.Size(64, 18);
            this.label152.TabIndex = 114;
            this.label152.Text = "7號有料:";
            // 
            // txtOutOK7
            // 
            this.txtOutOK7.Location = new System.Drawing.Point(1056, 117);
            this.txtOutOK7.Margin = new System.Windows.Forms.Padding(4);
            this.txtOutOK7.Name = "txtOutOK7";
            this.txtOutOK7.Size = new System.Drawing.Size(55, 26);
            this.txtOutOK7.TabIndex = 113;
            this.txtOutOK7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtOutOK7.TextChanged += new System.EventHandler(this.txtOutOK7_TextChanged);
            // 
            // label153
            // 
            this.label153.AutoSize = true;
            this.label153.Location = new System.Drawing.Point(924, 123);
            this.label153.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label153.Name = "label153";
            this.label153.Size = new System.Drawing.Size(94, 18);
            this.label153.TabIndex = 112;
            this.label153.Text = "7號出料到位:";
            // 
            // txtTestNG7
            // 
            this.txtTestNG7.Location = new System.Drawing.Point(1056, 84);
            this.txtTestNG7.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestNG7.Name = "txtTestNG7";
            this.txtTestNG7.Size = new System.Drawing.Size(55, 26);
            this.txtTestNG7.TabIndex = 111;
            this.txtTestNG7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTestNG7.TextChanged += new System.EventHandler(this.txtTestNG7_TextChanged);
            // 
            // label154
            // 
            this.label154.AutoSize = true;
            this.label154.Location = new System.Drawing.Point(924, 89);
            this.label154.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label154.Name = "label154";
            this.label154.Size = new System.Drawing.Size(83, 18);
            this.label154.TabIndex = 110;
            this.label154.Text = "7號測試NG:";
            // 
            // txtTestOK7
            // 
            this.txtTestOK7.Location = new System.Drawing.Point(1056, 51);
            this.txtTestOK7.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestOK7.Name = "txtTestOK7";
            this.txtTestOK7.Size = new System.Drawing.Size(55, 26);
            this.txtTestOK7.TabIndex = 109;
            this.txtTestOK7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTestOK7.TextChanged += new System.EventHandler(this.txtTestOK7_TextChanged);
            // 
            // label155
            // 
            this.label155.AutoSize = true;
            this.label155.Location = new System.Drawing.Point(924, 56);
            this.label155.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label155.Name = "label155";
            this.label155.Size = new System.Drawing.Size(82, 18);
            this.label155.TabIndex = 108;
            this.label155.Text = "7號測試OK:";
            // 
            // txtReady7
            // 
            this.txtReady7.Location = new System.Drawing.Point(1056, 17);
            this.txtReady7.Margin = new System.Windows.Forms.Padding(4);
            this.txtReady7.Name = "txtReady7";
            this.txtReady7.Size = new System.Drawing.Size(55, 26);
            this.txtReady7.TabIndex = 107;
            this.txtReady7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtReady7.TextChanged += new System.EventHandler(this.txtReady7_TextChanged);
            // 
            // label156
            // 
            this.label156.AutoSize = true;
            this.label156.Location = new System.Drawing.Point(924, 23);
            this.label156.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label156.Name = "label156";
            this.label156.Size = new System.Drawing.Size(114, 18);
            this.label156.TabIndex = 106;
            this.label156.Text = "7號Ready/Alarm:";
            // 
            // txtInfoTest6
            // 
            this.txtInfoTest6.Location = new System.Drawing.Point(836, 383);
            this.txtInfoTest6.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoTest6.Name = "txtInfoTest6";
            this.txtInfoTest6.Size = new System.Drawing.Size(55, 26);
            this.txtInfoTest6.TabIndex = 105;
            this.txtInfoTest6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtInfoTest6.TextChanged += new System.EventHandler(this.txtInfoTest6_TextChanged);
            // 
            // label157
            // 
            this.label157.AutoSize = true;
            this.label157.Location = new System.Drawing.Point(700, 388);
            this.label157.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label157.Name = "label157";
            this.label157.Size = new System.Drawing.Size(94, 18);
            this.label157.TabIndex = 104;
            this.label157.Text = "6號通知測試:";
            // 
            // txtHaveDut6
            // 
            this.txtHaveDut6.Location = new System.Drawing.Point(836, 349);
            this.txtHaveDut6.Margin = new System.Windows.Forms.Padding(4);
            this.txtHaveDut6.Name = "txtHaveDut6";
            this.txtHaveDut6.Size = new System.Drawing.Size(55, 26);
            this.txtHaveDut6.TabIndex = 103;
            this.txtHaveDut6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtHaveDut6.TextChanged += new System.EventHandler(this.txtHaveDut6_TextChanged);
            // 
            // label158
            // 
            this.label158.AutoSize = true;
            this.label158.Location = new System.Drawing.Point(700, 355);
            this.label158.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label158.Name = "label158";
            this.label158.Size = new System.Drawing.Size(64, 18);
            this.label158.TabIndex = 102;
            this.label158.Text = "6號有料:";
            // 
            // txtOutOK6
            // 
            this.txtOutOK6.Location = new System.Drawing.Point(836, 316);
            this.txtOutOK6.Margin = new System.Windows.Forms.Padding(4);
            this.txtOutOK6.Name = "txtOutOK6";
            this.txtOutOK6.Size = new System.Drawing.Size(55, 26);
            this.txtOutOK6.TabIndex = 101;
            this.txtOutOK6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtOutOK6.TextChanged += new System.EventHandler(this.txtOutOK6_TextChanged);
            // 
            // label159
            // 
            this.label159.AutoSize = true;
            this.label159.Location = new System.Drawing.Point(700, 321);
            this.label159.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label159.Name = "label159";
            this.label159.Size = new System.Drawing.Size(94, 18);
            this.label159.TabIndex = 100;
            this.label159.Text = "6號出料到位:";
            // 
            // txtTestNG6
            // 
            this.txtTestNG6.Location = new System.Drawing.Point(836, 283);
            this.txtTestNG6.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestNG6.Name = "txtTestNG6";
            this.txtTestNG6.Size = new System.Drawing.Size(55, 26);
            this.txtTestNG6.TabIndex = 99;
            this.txtTestNG6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTestNG6.TextChanged += new System.EventHandler(this.txtTestNG6_TextChanged);
            // 
            // label160
            // 
            this.label160.AutoSize = true;
            this.label160.Location = new System.Drawing.Point(700, 288);
            this.label160.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label160.Name = "label160";
            this.label160.Size = new System.Drawing.Size(83, 18);
            this.label160.TabIndex = 98;
            this.label160.Text = "6號測試NG:";
            // 
            // txtTestOK6
            // 
            this.txtTestOK6.Location = new System.Drawing.Point(836, 252);
            this.txtTestOK6.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestOK6.Name = "txtTestOK6";
            this.txtTestOK6.Size = new System.Drawing.Size(55, 26);
            this.txtTestOK6.TabIndex = 97;
            this.txtTestOK6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTestOK6.TextChanged += new System.EventHandler(this.txtTestOK6_TextChanged);
            // 
            // label161
            // 
            this.label161.AutoSize = true;
            this.label161.Location = new System.Drawing.Point(700, 257);
            this.label161.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label161.Name = "label161";
            this.label161.Size = new System.Drawing.Size(82, 18);
            this.label161.TabIndex = 96;
            this.label161.Text = "6號測試OK:";
            // 
            // txtReady6
            // 
            this.txtReady6.Location = new System.Drawing.Point(836, 219);
            this.txtReady6.Margin = new System.Windows.Forms.Padding(4);
            this.txtReady6.Name = "txtReady6";
            this.txtReady6.Size = new System.Drawing.Size(55, 26);
            this.txtReady6.TabIndex = 95;
            this.txtReady6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtReady6.TextChanged += new System.EventHandler(this.txtReady6_TextChanged);
            // 
            // label162
            // 
            this.label162.AutoSize = true;
            this.label162.Location = new System.Drawing.Point(700, 224);
            this.label162.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label162.Name = "label162";
            this.label162.Size = new System.Drawing.Size(114, 18);
            this.label162.TabIndex = 94;
            this.label162.Text = "6號Ready/Alarm:";
            // 
            // txtInfoTest5
            // 
            this.txtInfoTest5.Location = new System.Drawing.Point(836, 185);
            this.txtInfoTest5.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoTest5.Name = "txtInfoTest5";
            this.txtInfoTest5.Size = new System.Drawing.Size(55, 26);
            this.txtInfoTest5.TabIndex = 93;
            this.txtInfoTest5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtInfoTest5.TextChanged += new System.EventHandler(this.txtInfoTest5_TextChanged);
            // 
            // label163
            // 
            this.label163.AutoSize = true;
            this.label163.Location = new System.Drawing.Point(700, 191);
            this.label163.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label163.Name = "label163";
            this.label163.Size = new System.Drawing.Size(94, 18);
            this.label163.TabIndex = 92;
            this.label163.Text = "5號通知測試:";
            // 
            // txtHaveDut5
            // 
            this.txtHaveDut5.Location = new System.Drawing.Point(836, 152);
            this.txtHaveDut5.Margin = new System.Windows.Forms.Padding(4);
            this.txtHaveDut5.Name = "txtHaveDut5";
            this.txtHaveDut5.Size = new System.Drawing.Size(55, 26);
            this.txtHaveDut5.TabIndex = 91;
            this.txtHaveDut5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtHaveDut5.TextChanged += new System.EventHandler(this.txtHaveDut5_TextChanged);
            // 
            // label164
            // 
            this.label164.AutoSize = true;
            this.label164.Location = new System.Drawing.Point(700, 157);
            this.label164.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label164.Name = "label164";
            this.label164.Size = new System.Drawing.Size(64, 18);
            this.label164.TabIndex = 90;
            this.label164.Text = "5號有料:";
            // 
            // txtOutOK5
            // 
            this.txtOutOK5.Location = new System.Drawing.Point(836, 119);
            this.txtOutOK5.Margin = new System.Windows.Forms.Padding(4);
            this.txtOutOK5.Name = "txtOutOK5";
            this.txtOutOK5.Size = new System.Drawing.Size(55, 26);
            this.txtOutOK5.TabIndex = 89;
            this.txtOutOK5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtOutOK5.TextChanged += new System.EventHandler(this.txtOutOK5_TextChanged);
            // 
            // label165
            // 
            this.label165.AutoSize = true;
            this.label165.Location = new System.Drawing.Point(700, 124);
            this.label165.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label165.Name = "label165";
            this.label165.Size = new System.Drawing.Size(94, 18);
            this.label165.TabIndex = 88;
            this.label165.Text = "5號出料到位:";
            // 
            // txtTestNG5
            // 
            this.txtTestNG5.Location = new System.Drawing.Point(836, 85);
            this.txtTestNG5.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestNG5.Name = "txtTestNG5";
            this.txtTestNG5.Size = new System.Drawing.Size(55, 26);
            this.txtTestNG5.TabIndex = 87;
            this.txtTestNG5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTestNG5.TextChanged += new System.EventHandler(this.txtTestNG5_TextChanged);
            // 
            // label166
            // 
            this.label166.AutoSize = true;
            this.label166.Location = new System.Drawing.Point(700, 91);
            this.label166.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label166.Name = "label166";
            this.label166.Size = new System.Drawing.Size(83, 18);
            this.label166.TabIndex = 86;
            this.label166.Text = "5號測試NG:";
            // 
            // txtTestOK5
            // 
            this.txtTestOK5.Location = new System.Drawing.Point(836, 52);
            this.txtTestOK5.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestOK5.Name = "txtTestOK5";
            this.txtTestOK5.Size = new System.Drawing.Size(55, 26);
            this.txtTestOK5.TabIndex = 85;
            this.txtTestOK5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTestOK5.TextChanged += new System.EventHandler(this.txtTestOK5_TextChanged);
            // 
            // label167
            // 
            this.label167.AutoSize = true;
            this.label167.Location = new System.Drawing.Point(700, 57);
            this.label167.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label167.Name = "label167";
            this.label167.Size = new System.Drawing.Size(78, 18);
            this.label167.TabIndex = 84;
            this.label167.Text = "5號測試OK";
            // 
            // txtReady5
            // 
            this.txtReady5.Location = new System.Drawing.Point(836, 19);
            this.txtReady5.Margin = new System.Windows.Forms.Padding(4);
            this.txtReady5.Name = "txtReady5";
            this.txtReady5.Size = new System.Drawing.Size(55, 26);
            this.txtReady5.TabIndex = 83;
            this.txtReady5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtReady5.TextChanged += new System.EventHandler(this.txtReady5_TextChanged);
            // 
            // label168
            // 
            this.label168.AutoSize = true;
            this.label168.Location = new System.Drawing.Point(700, 24);
            this.label168.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label168.Name = "label168";
            this.label168.Size = new System.Drawing.Size(114, 18);
            this.label168.TabIndex = 82;
            this.label168.Text = "5號Ready/Alarm:";
            // 
            // txt8thWantDut
            // 
            this.txt8thWantDut.Location = new System.Drawing.Point(139, 388);
            this.txt8thWantDut.Margin = new System.Windows.Forms.Padding(4);
            this.txt8thWantDut.Name = "txt8thWantDut";
            this.txt8thWantDut.Size = new System.Drawing.Size(55, 26);
            this.txt8thWantDut.TabIndex = 81;
            this.txt8thWantDut.Text = "M5450";
            this.txt8thWantDut.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt8thWantDut.TextChanged += new System.EventHandler(this.txt8rdWantDut_TextChanged);
            // 
            // label141
            // 
            this.label141.AutoSize = true;
            this.label141.Location = new System.Drawing.Point(7, 392);
            this.label141.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label141.Name = "label141";
            this.label141.Size = new System.Drawing.Size(94, 18);
            this.label141.TabIndex = 80;
            this.label141.Text = "8號機器放料:";
            // 
            // txt7rdWantDut
            // 
            this.txt7rdWantDut.Location = new System.Drawing.Point(139, 355);
            this.txt7rdWantDut.Margin = new System.Windows.Forms.Padding(4);
            this.txt7rdWantDut.Name = "txt7rdWantDut";
            this.txt7rdWantDut.Size = new System.Drawing.Size(55, 26);
            this.txt7rdWantDut.TabIndex = 79;
            this.txt7rdWantDut.Text = "M5400";
            this.txt7rdWantDut.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt7rdWantDut.TextChanged += new System.EventHandler(this.txt7rdWantDut_TextChanged);
            // 
            // label142
            // 
            this.label142.AutoSize = true;
            this.label142.Location = new System.Drawing.Point(7, 359);
            this.label142.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label142.Name = "label142";
            this.label142.Size = new System.Drawing.Size(94, 18);
            this.label142.TabIndex = 78;
            this.label142.Text = "7號機器放料:";
            // 
            // txt6ndWantDut
            // 
            this.txt6ndWantDut.Location = new System.Drawing.Point(139, 321);
            this.txt6ndWantDut.Margin = new System.Windows.Forms.Padding(4);
            this.txt6ndWantDut.Name = "txt6ndWantDut";
            this.txt6ndWantDut.Size = new System.Drawing.Size(55, 26);
            this.txt6ndWantDut.TabIndex = 77;
            this.txt6ndWantDut.Text = "M5350";
            this.txt6ndWantDut.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt6ndWantDut.TextChanged += new System.EventHandler(this.txt6ndWantDut_TextChanged);
            // 
            // label143
            // 
            this.label143.AutoSize = true;
            this.label143.Location = new System.Drawing.Point(7, 325);
            this.label143.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label143.Name = "label143";
            this.label143.Size = new System.Drawing.Size(94, 18);
            this.label143.TabIndex = 76;
            this.label143.Text = "6號機器放料:";
            // 
            // txt5stWantDut
            // 
            this.txt5stWantDut.Location = new System.Drawing.Point(139, 288);
            this.txt5stWantDut.Margin = new System.Windows.Forms.Padding(4);
            this.txt5stWantDut.Name = "txt5stWantDut";
            this.txt5stWantDut.Size = new System.Drawing.Size(55, 26);
            this.txt5stWantDut.TabIndex = 75;
            this.txt5stWantDut.Text = "M5300";
            this.txt5stWantDut.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt5stWantDut.TextChanged += new System.EventHandler(this.txt5stWantDut_TextChanged);
            // 
            // label144
            // 
            this.label144.AutoSize = true;
            this.label144.Location = new System.Drawing.Point(7, 292);
            this.label144.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label144.Name = "label144";
            this.label144.Size = new System.Drawing.Size(94, 18);
            this.label144.TabIndex = 74;
            this.label144.Text = "5號機器放料:";
            // 
            // textBox_ss4
            // 
            this.textBox_ss4.Location = new System.Drawing.Point(1281, 233);
            this.textBox_ss4.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_ss4.Name = "textBox_ss4";
            this.textBox_ss4.Size = new System.Drawing.Size(55, 26);
            this.textBox_ss4.TabIndex = 73;
            this.textBox_ss4.Text = "M2054";
            this.textBox_ss4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox_ss4.TextChanged += new System.EventHandler(this.textBox_ss4_TextChanged);
            // 
            // label97
            // 
            this.label97.AutoSize = true;
            this.label97.Location = new System.Drawing.Point(1172, 237);
            this.label97.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label97.Name = "label97";
            this.label97.Size = new System.Drawing.Size(56, 18);
            this.label97.TabIndex = 72;
            this.label97.Text = "4#啟停:";
            // 
            // textBox_ss3
            // 
            this.textBox_ss3.Location = new System.Drawing.Point(1281, 196);
            this.textBox_ss3.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_ss3.Name = "textBox_ss3";
            this.textBox_ss3.Size = new System.Drawing.Size(55, 26);
            this.textBox_ss3.TabIndex = 71;
            this.textBox_ss3.Text = "M2053";
            this.textBox_ss3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox_ss3.TextChanged += new System.EventHandler(this.textBox_ss3_TextChanged);
            // 
            // label96
            // 
            this.label96.AutoSize = true;
            this.label96.Location = new System.Drawing.Point(1172, 200);
            this.label96.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label96.Name = "label96";
            this.label96.Size = new System.Drawing.Size(56, 18);
            this.label96.TabIndex = 70;
            this.label96.Text = "3#啟停:";
            // 
            // textBox_ss2
            // 
            this.textBox_ss2.Location = new System.Drawing.Point(1281, 160);
            this.textBox_ss2.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_ss2.Name = "textBox_ss2";
            this.textBox_ss2.Size = new System.Drawing.Size(55, 26);
            this.textBox_ss2.TabIndex = 69;
            this.textBox_ss2.Text = "M2052";
            this.textBox_ss2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox_ss2.TextChanged += new System.EventHandler(this.textBox_ss2_TextChanged);
            // 
            // label95
            // 
            this.label95.AutoSize = true;
            this.label95.Location = new System.Drawing.Point(1172, 164);
            this.label95.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label95.Name = "label95";
            this.label95.Size = new System.Drawing.Size(56, 18);
            this.label95.TabIndex = 68;
            this.label95.Text = "2#啟停:";
            // 
            // textBox_ss1
            // 
            this.textBox_ss1.Location = new System.Drawing.Point(1281, 125);
            this.textBox_ss1.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_ss1.Name = "textBox_ss1";
            this.textBox_ss1.Size = new System.Drawing.Size(55, 26);
            this.textBox_ss1.TabIndex = 67;
            this.textBox_ss1.Text = "M2051";
            this.textBox_ss1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox_ss1.TextChanged += new System.EventHandler(this.textBox_ss1_TextChanged);
            // 
            // label94
            // 
            this.label94.AutoSize = true;
            this.label94.Location = new System.Drawing.Point(1172, 129);
            this.label94.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label94.Name = "label94";
            this.label94.Size = new System.Drawing.Size(56, 18);
            this.label94.TabIndex = 66;
            this.label94.Text = "1#啟停:";
            // 
            // textBox_line
            // 
            this.textBox_line.Location = new System.Drawing.Point(1281, 89);
            this.textBox_line.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_line.Multiline = true;
            this.textBox_line.Name = "textBox_line";
            this.textBox_line.Size = new System.Drawing.Size(55, 28);
            this.textBox_line.TabIndex = 65;
            this.textBox_line.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox_line.TextChanged += new System.EventHandler(this.textBox_line_TextChanged);
            // 
            // label88
            // 
            this.label88.AutoSize = true;
            this.label88.Location = new System.Drawing.Point(1172, 93);
            this.label88.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label88.Name = "label88";
            this.label88.Size = new System.Drawing.Size(46, 18);
            this.label88.TabIndex = 64;
            this.label88.Text = "線別：";
            // 
            // textBox_URchange
            // 
            this.textBox_URchange.Location = new System.Drawing.Point(1281, 56);
            this.textBox_URchange.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_URchange.Name = "textBox_URchange";
            this.textBox_URchange.Size = new System.Drawing.Size(55, 26);
            this.textBox_URchange.TabIndex = 63;
            this.textBox_URchange.Text = "D1200";
            this.textBox_URchange.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox_URchange.TextChanged += new System.EventHandler(this.textBox_URchange_TextChanged);
            // 
            // txtInfoTest4
            // 
            this.txtInfoTest4.Location = new System.Drawing.Point(611, 387);
            this.txtInfoTest4.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoTest4.Name = "txtInfoTest4";
            this.txtInfoTest4.Size = new System.Drawing.Size(55, 26);
            this.txtInfoTest4.TabIndex = 62;
            this.txtInfoTest4.Text = "Y13";
            this.txtInfoTest4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtInfoTest4.TextChanged += new System.EventHandler(this.txtInfoTest4_TextChanged);
            // 
            // label56
            // 
            this.label56.AutoSize = true;
            this.label56.Location = new System.Drawing.Point(479, 392);
            this.label56.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label56.Name = "label56";
            this.label56.Size = new System.Drawing.Size(94, 18);
            this.label56.TabIndex = 61;
            this.label56.Text = "4號通知測試:";
            // 
            // textBox_status
            // 
            this.textBox_status.Location = new System.Drawing.Point(1281, 21);
            this.textBox_status.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_status.Name = "textBox_status";
            this.textBox_status.Size = new System.Drawing.Size(55, 26);
            this.textBox_status.TabIndex = 50;
            this.textBox_status.Text = "D3000";
            this.textBox_status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox_status.TextChanged += new System.EventHandler(this.txtStatusAddress_TextChanged);
            // 
            // txtHaveDut4
            // 
            this.txtHaveDut4.Location = new System.Drawing.Point(611, 353);
            this.txtHaveDut4.Margin = new System.Windows.Forms.Padding(4);
            this.txtHaveDut4.Name = "txtHaveDut4";
            this.txtHaveDut4.Size = new System.Drawing.Size(55, 26);
            this.txtHaveDut4.TabIndex = 60;
            this.txtHaveDut4.Text = "X33";
            this.txtHaveDut4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtHaveDut4.TextChanged += new System.EventHandler(this.txtHaveDut4_TextChanged);
            // 
            // label57
            // 
            this.label57.AutoSize = true;
            this.label57.Location = new System.Drawing.Point(479, 359);
            this.label57.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label57.Name = "label57";
            this.label57.Size = new System.Drawing.Size(64, 18);
            this.label57.TabIndex = 59;
            this.label57.Text = "4號有料:";
            // 
            // txtOutOK4
            // 
            this.txtOutOK4.Location = new System.Drawing.Point(611, 323);
            this.txtOutOK4.Margin = new System.Windows.Forms.Padding(4);
            this.txtOutOK4.Name = "txtOutOK4";
            this.txtOutOK4.Size = new System.Drawing.Size(55, 26);
            this.txtOutOK4.TabIndex = 58;
            this.txtOutOK4.Text = "X32";
            this.txtOutOK4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtOutOK4.TextChanged += new System.EventHandler(this.txtOutOK4_TextChanged);
            // 
            // label101
            // 
            this.label101.AutoSize = true;
            this.label101.Location = new System.Drawing.Point(1172, 59);
            this.label101.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label101.Name = "label101";
            this.label101.Size = new System.Drawing.Size(89, 18);
            this.label101.TabIndex = 49;
            this.label101.Text = "UR切換夾爪:";
            // 
            // label98
            // 
            this.label98.AutoSize = true;
            this.label98.Location = new System.Drawing.Point(1172, 31);
            this.label98.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label98.Name = "label98";
            this.label98.Size = new System.Drawing.Size(42, 18);
            this.label98.TabIndex = 49;
            this.label98.Text = "狀態:";
            // 
            // label52
            // 
            this.label52.AutoSize = true;
            this.label52.Location = new System.Drawing.Point(479, 328);
            this.label52.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label52.Name = "label52";
            this.label52.Size = new System.Drawing.Size(94, 18);
            this.label52.TabIndex = 57;
            this.label52.Text = "4號出料到位:";
            // 
            // txtTestNG4
            // 
            this.txtTestNG4.Location = new System.Drawing.Point(611, 289);
            this.txtTestNG4.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestNG4.Name = "txtTestNG4";
            this.txtTestNG4.Size = new System.Drawing.Size(55, 26);
            this.txtTestNG4.TabIndex = 56;
            this.txtTestNG4.Text = "X31";
            this.txtTestNG4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTestNG4.TextChanged += new System.EventHandler(this.txtTestNG4_TextChanged);
            // 
            // label53
            // 
            this.label53.AutoSize = true;
            this.label53.Location = new System.Drawing.Point(479, 295);
            this.label53.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label53.Name = "label53";
            this.label53.Size = new System.Drawing.Size(83, 18);
            this.label53.TabIndex = 55;
            this.label53.Text = "4號測試NG:";
            // 
            // txtTestOK4
            // 
            this.txtTestOK4.Location = new System.Drawing.Point(611, 256);
            this.txtTestOK4.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestOK4.Name = "txtTestOK4";
            this.txtTestOK4.Size = new System.Drawing.Size(55, 26);
            this.txtTestOK4.TabIndex = 54;
            this.txtTestOK4.Text = "X30";
            this.txtTestOK4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTestOK4.TextChanged += new System.EventHandler(this.txtTestOK4_TextChanged);
            // 
            // label54
            // 
            this.label54.AutoSize = true;
            this.label54.Location = new System.Drawing.Point(479, 261);
            this.label54.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label54.Name = "label54";
            this.label54.Size = new System.Drawing.Size(82, 18);
            this.label54.TabIndex = 53;
            this.label54.Text = "4號測試OK:";
            // 
            // txtReady4
            // 
            this.txtReady4.Location = new System.Drawing.Point(611, 223);
            this.txtReady4.Margin = new System.Windows.Forms.Padding(4);
            this.txtReady4.Name = "txtReady4";
            this.txtReady4.Size = new System.Drawing.Size(55, 26);
            this.txtReady4.TabIndex = 52;
            this.txtReady4.Text = "X27";
            this.txtReady4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtReady4.TextChanged += new System.EventHandler(this.txtReady4_TextChanged);
            // 
            // label55
            // 
            this.label55.AutoSize = true;
            this.label55.Location = new System.Drawing.Point(479, 228);
            this.label55.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label55.Name = "label55";
            this.label55.Size = new System.Drawing.Size(114, 18);
            this.label55.TabIndex = 51;
            this.label55.Text = "4號Ready/Alarm:";
            // 
            // txtInfoTest3
            // 
            this.txtInfoTest3.Location = new System.Drawing.Point(611, 188);
            this.txtInfoTest3.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoTest3.Name = "txtInfoTest3";
            this.txtInfoTest3.Size = new System.Drawing.Size(55, 26);
            this.txtInfoTest3.TabIndex = 50;
            this.txtInfoTest3.Text = "Y12";
            this.txtInfoTest3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtInfoTest3.TextChanged += new System.EventHandler(this.txtInfoTest3_TextChanged);
            // 
            // label50
            // 
            this.label50.AutoSize = true;
            this.label50.Location = new System.Drawing.Point(479, 193);
            this.label50.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label50.Name = "label50";
            this.label50.Size = new System.Drawing.Size(94, 18);
            this.label50.TabIndex = 49;
            this.label50.Text = "3號通知測試:";
            // 
            // txtHaveDut3
            // 
            this.txtHaveDut3.Location = new System.Drawing.Point(611, 155);
            this.txtHaveDut3.Margin = new System.Windows.Forms.Padding(4);
            this.txtHaveDut3.Name = "txtHaveDut3";
            this.txtHaveDut3.Size = new System.Drawing.Size(55, 26);
            this.txtHaveDut3.TabIndex = 48;
            this.txtHaveDut3.Text = "X26";
            this.txtHaveDut3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtHaveDut3.TextChanged += new System.EventHandler(this.txtHaveDut3_TextChanged);
            // 
            // label51
            // 
            this.label51.AutoSize = true;
            this.label51.Location = new System.Drawing.Point(479, 160);
            this.label51.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label51.Name = "label51";
            this.label51.Size = new System.Drawing.Size(64, 18);
            this.label51.TabIndex = 47;
            this.label51.Text = "3號有料:";
            // 
            // txtOutOK3
            // 
            this.txtOutOK3.Location = new System.Drawing.Point(611, 121);
            this.txtOutOK3.Margin = new System.Windows.Forms.Padding(4);
            this.txtOutOK3.Name = "txtOutOK3";
            this.txtOutOK3.Size = new System.Drawing.Size(55, 26);
            this.txtOutOK3.TabIndex = 46;
            this.txtOutOK3.Text = "X25";
            this.txtOutOK3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtOutOK3.TextChanged += new System.EventHandler(this.txtOutOK3_TextChanged);
            // 
            // label48
            // 
            this.label48.AutoSize = true;
            this.label48.Location = new System.Drawing.Point(479, 127);
            this.label48.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label48.Name = "label48";
            this.label48.Size = new System.Drawing.Size(94, 18);
            this.label48.TabIndex = 45;
            this.label48.Text = "3號出料到位:";
            // 
            // txtTestNG3
            // 
            this.txtTestNG3.Location = new System.Drawing.Point(611, 88);
            this.txtTestNG3.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestNG3.Name = "txtTestNG3";
            this.txtTestNG3.Size = new System.Drawing.Size(55, 26);
            this.txtTestNG3.TabIndex = 44;
            this.txtTestNG3.Text = "X24";
            this.txtTestNG3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTestNG3.TextChanged += new System.EventHandler(this.txtTestNG3_TextChanged);
            // 
            // label49
            // 
            this.label49.AutoSize = true;
            this.label49.Location = new System.Drawing.Point(479, 93);
            this.label49.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label49.Name = "label49";
            this.label49.Size = new System.Drawing.Size(83, 18);
            this.label49.TabIndex = 43;
            this.label49.Text = "3號測試NG:";
            // 
            // txtTestOK3
            // 
            this.txtTestOK3.Location = new System.Drawing.Point(611, 55);
            this.txtTestOK3.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestOK3.Name = "txtTestOK3";
            this.txtTestOK3.Size = new System.Drawing.Size(55, 26);
            this.txtTestOK3.TabIndex = 42;
            this.txtTestOK3.Text = "X23";
            this.txtTestOK3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTestOK3.TextChanged += new System.EventHandler(this.txtTestOK3_TextChanged);
            // 
            // label46
            // 
            this.label46.AutoSize = true;
            this.label46.Location = new System.Drawing.Point(479, 60);
            this.label46.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(82, 18);
            this.label46.TabIndex = 41;
            this.label46.Text = "3號測試OK:";
            // 
            // txtReady3
            // 
            this.txtReady3.Location = new System.Drawing.Point(611, 21);
            this.txtReady3.Margin = new System.Windows.Forms.Padding(4);
            this.txtReady3.Name = "txtReady3";
            this.txtReady3.Size = new System.Drawing.Size(55, 26);
            this.txtReady3.TabIndex = 40;
            this.txtReady3.Text = "X22";
            this.txtReady3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtReady3.TextChanged += new System.EventHandler(this.txtReady3_TextChanged);
            // 
            // label47
            // 
            this.label47.AutoSize = true;
            this.label47.Location = new System.Drawing.Point(479, 27);
            this.label47.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(114, 18);
            this.label47.TabIndex = 39;
            this.label47.Text = "3號Ready/Alarm:";
            // 
            // txtInfoTest2
            // 
            this.txtInfoTest2.Location = new System.Drawing.Point(375, 384);
            this.txtInfoTest2.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoTest2.Name = "txtInfoTest2";
            this.txtInfoTest2.Size = new System.Drawing.Size(55, 26);
            this.txtInfoTest2.TabIndex = 38;
            this.txtInfoTest2.Text = "Y11";
            this.txtInfoTest2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtInfoTest2.TextChanged += new System.EventHandler(this.txtInfoTest2_TextChanged);
            // 
            // label42
            // 
            this.label42.AutoSize = true;
            this.label42.Location = new System.Drawing.Point(239, 389);
            this.label42.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(94, 18);
            this.label42.TabIndex = 37;
            this.label42.Text = "2號通知測試:";
            // 
            // txtHaveDut2
            // 
            this.txtHaveDut2.Location = new System.Drawing.Point(375, 351);
            this.txtHaveDut2.Margin = new System.Windows.Forms.Padding(4);
            this.txtHaveDut2.Name = "txtHaveDut2";
            this.txtHaveDut2.Size = new System.Drawing.Size(55, 26);
            this.txtHaveDut2.TabIndex = 36;
            this.txtHaveDut2.Text = "X21";
            this.txtHaveDut2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtHaveDut2.TextChanged += new System.EventHandler(this.txtHaveDut2_TextChanged);
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.Location = new System.Drawing.Point(239, 356);
            this.label43.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(64, 18);
            this.label43.TabIndex = 35;
            this.label43.Text = "2號有料:";
            // 
            // txtOutOK2
            // 
            this.txtOutOK2.Location = new System.Drawing.Point(375, 317);
            this.txtOutOK2.Margin = new System.Windows.Forms.Padding(4);
            this.txtOutOK2.Name = "txtOutOK2";
            this.txtOutOK2.Size = new System.Drawing.Size(55, 26);
            this.txtOutOK2.TabIndex = 34;
            this.txtOutOK2.Text = "X20";
            this.txtOutOK2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtOutOK2.TextChanged += new System.EventHandler(this.txtOutOK2_TextChanged);
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.Location = new System.Drawing.Point(239, 323);
            this.label44.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(94, 18);
            this.label44.TabIndex = 33;
            this.label44.Text = "2號出料到位:";
            // 
            // txtTestNG2
            // 
            this.txtTestNG2.Location = new System.Drawing.Point(375, 284);
            this.txtTestNG2.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestNG2.Name = "txtTestNG2";
            this.txtTestNG2.Size = new System.Drawing.Size(55, 26);
            this.txtTestNG2.TabIndex = 32;
            this.txtTestNG2.Text = "X17";
            this.txtTestNG2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTestNG2.TextChanged += new System.EventHandler(this.txtTestNG2_TextChanged);
            // 
            // label45
            // 
            this.label45.AutoSize = true;
            this.label45.Location = new System.Drawing.Point(239, 289);
            this.label45.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(83, 18);
            this.label45.TabIndex = 31;
            this.label45.Text = "2號測試NG:";
            // 
            // txtTestOK2
            // 
            this.txtTestOK2.Location = new System.Drawing.Point(375, 253);
            this.txtTestOK2.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestOK2.Name = "txtTestOK2";
            this.txtTestOK2.Size = new System.Drawing.Size(55, 26);
            this.txtTestOK2.TabIndex = 30;
            this.txtTestOK2.Text = "X16";
            this.txtTestOK2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTestOK2.TextChanged += new System.EventHandler(this.txtTestOK2_TextChanged);
            // 
            // label40
            // 
            this.label40.AutoSize = true;
            this.label40.Location = new System.Drawing.Point(239, 259);
            this.label40.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(82, 18);
            this.label40.TabIndex = 29;
            this.label40.Text = "2號測試OK:";
            // 
            // txtReady2
            // 
            this.txtReady2.Location = new System.Drawing.Point(375, 220);
            this.txtReady2.Margin = new System.Windows.Forms.Padding(4);
            this.txtReady2.Name = "txtReady2";
            this.txtReady2.Size = new System.Drawing.Size(55, 26);
            this.txtReady2.TabIndex = 28;
            this.txtReady2.Text = "X15";
            this.txtReady2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtReady2.TextChanged += new System.EventHandler(this.txtReady2_TextChanged);
            // 
            // label41
            // 
            this.label41.AutoSize = true;
            this.label41.Location = new System.Drawing.Point(239, 225);
            this.label41.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(114, 18);
            this.label41.TabIndex = 27;
            this.label41.Text = "2號Ready/Alarm:";
            // 
            // txtInfoTest1
            // 
            this.txtInfoTest1.Location = new System.Drawing.Point(375, 187);
            this.txtInfoTest1.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoTest1.Name = "txtInfoTest1";
            this.txtInfoTest1.Size = new System.Drawing.Size(55, 26);
            this.txtInfoTest1.TabIndex = 26;
            this.txtInfoTest1.Text = "Y10";
            this.txtInfoTest1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtInfoTest1.TextChanged += new System.EventHandler(this.txtInfoTest1_TextChanged);
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.Location = new System.Drawing.Point(239, 192);
            this.label39.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(94, 18);
            this.label39.TabIndex = 25;
            this.label39.Text = "1號通知測試:";
            // 
            // txtHaveDut1
            // 
            this.txtHaveDut1.Location = new System.Drawing.Point(375, 153);
            this.txtHaveDut1.Margin = new System.Windows.Forms.Padding(4);
            this.txtHaveDut1.Name = "txtHaveDut1";
            this.txtHaveDut1.Size = new System.Drawing.Size(55, 26);
            this.txtHaveDut1.TabIndex = 24;
            this.txtHaveDut1.Text = "X14";
            this.txtHaveDut1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtHaveDut1.TextChanged += new System.EventHandler(this.txtHaveDut1_TextChanged);
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.Location = new System.Drawing.Point(239, 159);
            this.label38.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(64, 18);
            this.label38.TabIndex = 23;
            this.label38.Text = "1號有料:";
            // 
            // txtOutOK1
            // 
            this.txtOutOK1.Location = new System.Drawing.Point(375, 120);
            this.txtOutOK1.Margin = new System.Windows.Forms.Padding(4);
            this.txtOutOK1.Name = "txtOutOK1";
            this.txtOutOK1.Size = new System.Drawing.Size(55, 26);
            this.txtOutOK1.TabIndex = 22;
            this.txtOutOK1.Text = "X13";
            this.txtOutOK1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtOutOK1.TextChanged += new System.EventHandler(this.txtOutOK1_TextChanged);
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Location = new System.Drawing.Point(239, 125);
            this.label34.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(94, 18);
            this.label34.TabIndex = 21;
            this.label34.Text = "1號出料到位:";
            // 
            // txtTestNG1
            // 
            this.txtTestNG1.Location = new System.Drawing.Point(375, 87);
            this.txtTestNG1.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestNG1.Name = "txtTestNG1";
            this.txtTestNG1.Size = new System.Drawing.Size(55, 26);
            this.txtTestNG1.TabIndex = 20;
            this.txtTestNG1.Text = "X12";
            this.txtTestNG1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTestNG1.TextChanged += new System.EventHandler(this.txtTestNG1_TextChanged);
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Location = new System.Drawing.Point(239, 92);
            this.label35.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(83, 18);
            this.label35.TabIndex = 19;
            this.label35.Text = "1號測試NG:";
            // 
            // txtTestOK1
            // 
            this.txtTestOK1.Location = new System.Drawing.Point(375, 53);
            this.txtTestOK1.Margin = new System.Windows.Forms.Padding(4);
            this.txtTestOK1.Name = "txtTestOK1";
            this.txtTestOK1.Size = new System.Drawing.Size(55, 26);
            this.txtTestOK1.TabIndex = 18;
            this.txtTestOK1.Text = "X11";
            this.txtTestOK1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTestOK1.TextChanged += new System.EventHandler(this.txtTestOK1_TextChanged);
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Location = new System.Drawing.Point(239, 59);
            this.label36.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(78, 18);
            this.label36.TabIndex = 17;
            this.label36.Text = "1號測試OK";
            // 
            // txtReady1
            // 
            this.txtReady1.Location = new System.Drawing.Point(375, 20);
            this.txtReady1.Margin = new System.Windows.Forms.Padding(4);
            this.txtReady1.Name = "txtReady1";
            this.txtReady1.Size = new System.Drawing.Size(55, 26);
            this.txtReady1.TabIndex = 16;
            this.txtReady1.Text = "X10";
            this.txtReady1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtReady1.TextChanged += new System.EventHandler(this.txtReady1_TextChanged);
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Location = new System.Drawing.Point(239, 25);
            this.label37.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(114, 18);
            this.label37.TabIndex = 15;
            this.label37.Text = "1號Ready/Alarm:";
            // 
            // txt4thWantDut
            // 
            this.txt4thWantDut.Location = new System.Drawing.Point(139, 256);
            this.txt4thWantDut.Margin = new System.Windows.Forms.Padding(4);
            this.txt4thWantDut.Name = "txt4thWantDut";
            this.txt4thWantDut.Size = new System.Drawing.Size(55, 26);
            this.txt4thWantDut.TabIndex = 14;
            this.txt4thWantDut.Text = "M5250";
            this.txt4thWantDut.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt4thWantDut.TextChanged += new System.EventHandler(this.txt4rdWantDut_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(7, 260);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(94, 18);
            this.label8.TabIndex = 13;
            this.label8.Text = "4號機器放料:";
            // 
            // txt3rdWantDut
            // 
            this.txt3rdWantDut.Location = new System.Drawing.Point(139, 223);
            this.txt3rdWantDut.Margin = new System.Windows.Forms.Padding(4);
            this.txt3rdWantDut.Name = "txt3rdWantDut";
            this.txt3rdWantDut.Size = new System.Drawing.Size(55, 26);
            this.txt3rdWantDut.TabIndex = 12;
            this.txt3rdWantDut.Text = "M5200";
            this.txt3rdWantDut.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt3rdWantDut.TextChanged += new System.EventHandler(this.txt3rdWantDut_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(7, 227);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(94, 18);
            this.label7.TabIndex = 11;
            this.label7.Text = "3號機器放料:";
            // 
            // txt2ndWantDut
            // 
            this.txt2ndWantDut.Location = new System.Drawing.Point(139, 189);
            this.txt2ndWantDut.Margin = new System.Windows.Forms.Padding(4);
            this.txt2ndWantDut.Name = "txt2ndWantDut";
            this.txt2ndWantDut.Size = new System.Drawing.Size(55, 26);
            this.txt2ndWantDut.TabIndex = 10;
            this.txt2ndWantDut.Text = "M5150";
            this.txt2ndWantDut.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt2ndWantDut.TextChanged += new System.EventHandler(this.txt2ndWantDut_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 193);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(94, 18);
            this.label6.TabIndex = 9;
            this.label6.Text = "2號機器放料:";
            // 
            // txt1stWantDut
            // 
            this.txt1stWantDut.Location = new System.Drawing.Point(139, 156);
            this.txt1stWantDut.Margin = new System.Windows.Forms.Padding(4);
            this.txt1stWantDut.Name = "txt1stWantDut";
            this.txt1stWantDut.Size = new System.Drawing.Size(55, 26);
            this.txt1stWantDut.TabIndex = 8;
            this.txt1stWantDut.Text = "M5100";
            this.txt1stWantDut.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt1stWantDut.TextChanged += new System.EventHandler(this.txt1stWantDut_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(7, 160);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(94, 18);
            this.label5.TabIndex = 7;
            this.label5.Text = "1號機器放料:";
            // 
            // txtUrRun
            // 
            this.txtUrRun.Location = new System.Drawing.Point(139, 123);
            this.txtUrRun.Margin = new System.Windows.Forms.Padding(4);
            this.txtUrRun.Name = "txtUrRun";
            this.txtUrRun.Size = new System.Drawing.Size(55, 26);
            this.txtUrRun.TabIndex = 6;
            this.txtUrRun.Text = "X76";
            this.txtUrRun.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtUrRun.TextChanged += new System.EventHandler(this.txtUrRun_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 128);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 18);
            this.label4.TabIndex = 5;
            this.label4.Text = "UR 運行:";
            // 
            // txt1stPosition
            // 
            this.txt1stPosition.Location = new System.Drawing.Point(139, 89);
            this.txt1stPosition.Margin = new System.Windows.Forms.Padding(4);
            this.txt1stPosition.Name = "txt1stPosition";
            this.txt1stPosition.Size = new System.Drawing.Size(55, 26);
            this.txt1stPosition.TabIndex = 4;
            this.txt1stPosition.Text = "X2";
            this.txt1stPosition.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt1stPosition.TextChanged += new System.EventHandler(this.txt1stPosition_TextChanged);
            // 
            // txtInfoRobot
            // 
            this.txtInfoRobot.Location = new System.Drawing.Point(139, 56);
            this.txtInfoRobot.Margin = new System.Windows.Forms.Padding(4);
            this.txtInfoRobot.Name = "txtInfoRobot";
            this.txtInfoRobot.Size = new System.Drawing.Size(55, 26);
            this.txtInfoRobot.TabIndex = 3;
            this.txtInfoRobot.Text = "X1";
            this.txtInfoRobot.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtInfoRobot.TextChanged += new System.EventHandler(this.txtInfoRobot_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 93);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(102, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "第一個抓取點:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 60);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "通知手臂Sensor:";
            // 
            // txtPLCIP
            // 
            this.txtPLCIP.Location = new System.Drawing.Point(71, 23);
            this.txtPLCIP.Margin = new System.Windows.Forms.Padding(4);
            this.txtPLCIP.Name = "txtPLCIP";
            this.txtPLCIP.Size = new System.Drawing.Size(123, 26);
            this.txtPLCIP.TabIndex = 1;
            this.txtPLCIP.Text = "172.20.88.26";
            this.txtPLCIP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPLCIP.TextChanged += new System.EventHandler(this.txtPLCIP_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 28);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "PLC IP:";
            // 
            // timer_gc
            // 
            this.timer_gc.Interval = 10000;
            this.timer_gc.Tick += new System.EventHandler(this.timer_gc_Tick);
            // 
            // frmMain
            // 
            this.AcceptButton = this.button_add;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1032);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.richMsg);
            this.Controls.Add(this.txtRights);
            this.Controls.Add(this.panelBanner);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1461, 1038);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.Resize += new System.EventHandler(this.frmMain_Resize);
            this.panelBanner.ResumeLayout(false);
            this.panelBanner.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picWistronLogo)).EndInit();
            this.tabSetting.ResumeLayout(false);
            this.groupBox12.ResumeLayout(false);
            this.groupBox12.PerformLayout();
            this.gpb_wifi.ResumeLayout(false);
            this.gpb_wifi.PerformLayout();
            this.groupBox9.ResumeLayout(false);
            this.groupBox9.PerformLayout();
            this.groupBox11.ResumeLayout(false);
            this.groupBox11.PerformLayout();
            this.groupBox10.ResumeLayout(false);
            this.groupBox10.PerformLayout();
            this.groupBox_setModelSize.ResumeLayout(false);
            this.groupBox_setModelSize.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_mdoelSize)).EndInit();
            this.groupBox8.ResumeLayout(false);
            this.groupBox8.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.tabMonitor.ResumeLayout(false);
            this.tableLayoutPanelMain.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.tabPLC.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private AxActProgTypeLib.AxActProgType axActPlc;
        private AxActSupportMsgLib.AxActSupportMsg axActSupportMsg1;
        private System.Windows.Forms.Panel panelBanner;
        private System.Windows.Forms.PictureBox picWistronLogo;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.TextBox txtRights;
        private System.Windows.Forms.RichTextBox richMsg;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.TabPage tabSetting;
        private System.Windows.Forms.GroupBox groupBox8;
        private System.Windows.Forms.TextBox txtDBName;
        private System.Windows.Forms.Label label61;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label label60;
        private System.Windows.Forms.Label label59;
        private System.Windows.Forms.TextBox txtDBID;
        private System.Windows.Forms.Label label58;
        private System.Windows.Forms.TextBox txtDBIP;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.TextBox textBox_snCache;
        private System.Windows.Forms.Label label100;
        private System.Windows.Forms.CheckBox checkBox_sendStr;
        private System.Windows.Forms.TextBox txtBarTimeOut;
        private System.Windows.Forms.Label label93;
        private System.Windows.Forms.Label label92;
        private System.Windows.Forms.TextBox txtBarLength;
        private System.Windows.Forms.Button btnRefreshComport;
        private System.Windows.Forms.ComboBox cbComport;
        private System.Windows.Forms.CheckBox chkUseBarcode;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtWebService;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.CheckBox chkUseWeb;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.TextBox txt4thIp;
        private System.Windows.Forms.TextBox txt3rdIp;
        private System.Windows.Forms.TextBox txt2ndIp;
        private System.Windows.Forms.TextBox txt1stIp;
        private System.Windows.Forms.TextBox txt4thNetDisk;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txt3rdNetDisk;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txt2ndNetDisk;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txt1stNetDisk;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.CheckBox chkUse4Equ;
        private System.Windows.Forms.CheckBox chkUse3Equ;
        private System.Windows.Forms.CheckBox chkUse2Equ;
        private System.Windows.Forms.CheckBox chkUse1Equ;
        private System.Windows.Forms.TabPage tabMonitor;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelMain;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ListBox lstWaitUseSN;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ListView listSN;
        private System.Windows.Forms.TextBox txtSN;
        private System.Windows.Forms.ListBox lstTempSN;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnCloseBarcode;
        private System.Windows.Forms.Button btnOpenBarcode;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.Button btn4Equ;
        private System.Windows.Forms.Button btn2Equ;
        private System.Windows.Forms.Button btn3Equ;
        private System.Windows.Forms.Button btn1Equ;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox txtScan;
        private System.Windows.Forms.Label label91;
        private System.Windows.Forms.TextBox txtInput4;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.TextBox txtInput3;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.TextBox txtInput2;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtInput1;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox txtTotalInput;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox txtInfoTest4Status;
        private System.Windows.Forms.Label label85;
        private System.Windows.Forms.TextBox txtInfoTest3Status;
        private System.Windows.Forms.Label label84;
        private System.Windows.Forms.TextBox txtInfoTest2Status;
        private System.Windows.Forms.Label label83;
        private System.Windows.Forms.TextBox txtInfoTest1Status;
        private System.Windows.Forms.Label label82;
        private System.Windows.Forms.TextBox txtHaveDut4Status;
        private System.Windows.Forms.Label label77;
        private System.Windows.Forms.TextBox txtOutOK4Status;
        private System.Windows.Forms.Label label78;
        private System.Windows.Forms.TextBox txtTestNG4Status;
        private System.Windows.Forms.Label label79;
        private System.Windows.Forms.TextBox txtTestOK4Status;
        private System.Windows.Forms.Label label80;
        private System.Windows.Forms.TextBox txtReady4Status;
        private System.Windows.Forms.Label label81;
        private System.Windows.Forms.TextBox txtHaveDut3Status;
        private System.Windows.Forms.Label label72;
        private System.Windows.Forms.TextBox txtOutOK3Status;
        private System.Windows.Forms.Label label73;
        private System.Windows.Forms.TextBox txtTestNG3Status;
        private System.Windows.Forms.Label label74;
        private System.Windows.Forms.TextBox txtTestOK3Status;
        private System.Windows.Forms.Label label75;
        private System.Windows.Forms.TextBox txtReady3Status;
        private System.Windows.Forms.Label label76;
        private System.Windows.Forms.TextBox txtHaveDut2Status;
        private System.Windows.Forms.Label label67;
        private System.Windows.Forms.TextBox txtOutOK2Status;
        private System.Windows.Forms.Label label68;
        private System.Windows.Forms.TextBox txtTestNG2Status;
        private System.Windows.Forms.Label label69;
        private System.Windows.Forms.TextBox txtTestOK2Status;
        private System.Windows.Forms.Label label70;
        private System.Windows.Forms.TextBox txtReady2Status;
        private System.Windows.Forms.Label label71;
        private System.Windows.Forms.TextBox txtHaveDut1Status;
        private System.Windows.Forms.Label label62;
        private System.Windows.Forms.TextBox txtOutOK1Status;
        private System.Windows.Forms.Label label63;
        private System.Windows.Forms.TextBox txtTestNG1Status;
        private System.Windows.Forms.Label label64;
        private System.Windows.Forms.TextBox txtTestOK1Status;
        private System.Windows.Forms.Label label65;
        private System.Windows.Forms.TextBox txtReady1Status;
        private System.Windows.Forms.Label label66;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox txtBarocdeStatus;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txt4thWantDutStatus;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txtInfoRobotStatus;
        private System.Windows.Forms.TextBox txt3rdWantDutStatus;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txt1stPositionStatus;
        private System.Windows.Forms.TextBox txt2ndWantDutStatus;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtUrRunStatus;
        private System.Windows.Forms.TextBox txt1stWantDutStatus;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Button btnClearSN;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.GroupBox groupBox_setModelSize;
        private System.Windows.Forms.TextBox textBox_size;
        private System.Windows.Forms.Label label87;
        private System.Windows.Forms.TextBox textBox_model;
        private System.Windows.Forms.Label label86;
        private System.Windows.Forms.DataGridView dataGridView_mdoelSize;
        private System.Windows.Forms.Button button_add;
        private System.Windows.Forms.GroupBox groupBox10;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.CheckBox checkBox_tcp;
        private System.Windows.Forms.Label label89;
        private System.Windows.Forms.Label label90;
        private System.Windows.Forms.TextBox textBox_serverIP;
        private System.Windows.Forms.TextBox textBox_serverPort;
        private System.Windows.Forms.CheckBox checkBox_bystation;
        private System.Windows.Forms.CheckBox checkBox_dip;
        private System.Windows.Forms.CheckBox checkBox_checkBC;
        private System.Windows.Forms.Button btn8Equ;
        private System.Windows.Forms.Button btn7Equ;
        private System.Windows.Forms.Button btn6Equ;
        private System.Windows.Forms.Button btn5Equ;
        private System.Windows.Forms.Label label125;
        private System.Windows.Forms.TextBox txt8thWantDutStatus;
        private System.Windows.Forms.Label label126;
        private System.Windows.Forms.TextBox txt7rdWantDutStatus;
        private System.Windows.Forms.TextBox txt6ndWantDutStatus;
        private System.Windows.Forms.Label label127;
        private System.Windows.Forms.TextBox txt5stWantDutStatus;
        private System.Windows.Forms.Label label128;
        private System.Windows.Forms.TextBox txtInfoTest8Status;
        private System.Windows.Forms.Label label119;
        private System.Windows.Forms.TextBox txtHaveDut8Status;
        private System.Windows.Forms.Label label120;
        private System.Windows.Forms.TextBox txtOutOK8Status;
        private System.Windows.Forms.Label label121;
        private System.Windows.Forms.TextBox txtTestNG8Status;
        private System.Windows.Forms.Label label122;
        private System.Windows.Forms.TextBox txtTestOK8Status;
        private System.Windows.Forms.Label label123;
        private System.Windows.Forms.TextBox txtReady8Status;
        private System.Windows.Forms.Label label124;
        private System.Windows.Forms.TextBox txtInfoTest7Status;
        private System.Windows.Forms.Label label113;
        private System.Windows.Forms.TextBox txtHaveDut7Status;
        private System.Windows.Forms.Label label114;
        private System.Windows.Forms.TextBox txtOutOK7Status;
        private System.Windows.Forms.Label label115;
        private System.Windows.Forms.TextBox txtTestNG7Status;
        private System.Windows.Forms.Label label116;
        private System.Windows.Forms.TextBox txtTestOK7Status;
        private System.Windows.Forms.Label label117;
        private System.Windows.Forms.TextBox txtReady7Status;
        private System.Windows.Forms.Label label118;
        private System.Windows.Forms.TextBox txtInfoTest6Status;
        private System.Windows.Forms.Label label107;
        private System.Windows.Forms.TextBox txtHaveDut6Status;
        private System.Windows.Forms.Label label108;
        private System.Windows.Forms.TextBox txtOutOK6Status;
        private System.Windows.Forms.Label label109;
        private System.Windows.Forms.TextBox txtTestNG6Status;
        private System.Windows.Forms.Label label110;
        private System.Windows.Forms.TextBox txtTestOK6Status;
        private System.Windows.Forms.Label label111;
        private System.Windows.Forms.TextBox txtReady6Status;
        private System.Windows.Forms.Label label112;
        private System.Windows.Forms.TextBox txtInfoTest5Status;
        private System.Windows.Forms.Label label99;
        private System.Windows.Forms.TextBox txtHaveDut5Status;
        private System.Windows.Forms.Label label102;
        private System.Windows.Forms.TextBox txtOutOK5Status;
        private System.Windows.Forms.Label label103;
        private System.Windows.Forms.TextBox txtTestNG5Status;
        private System.Windows.Forms.Label label104;
        private System.Windows.Forms.TextBox txtTestOK5Status;
        private System.Windows.Forms.Label label105;
        private System.Windows.Forms.TextBox txtReady5Status;
        private System.Windows.Forms.Label label106;
        private System.Windows.Forms.TextBox txtInput8;
        private System.Windows.Forms.Label label129;
        private System.Windows.Forms.TextBox txtInput7;
        private System.Windows.Forms.Label label130;
        private System.Windows.Forms.TextBox txtInput6;
        private System.Windows.Forms.Label label131;
        private System.Windows.Forms.TextBox txtInput5;
        private System.Windows.Forms.Label label132;
        private System.Windows.Forms.Label label133;
        private System.Windows.Forms.Label label134;
        private System.Windows.Forms.Label label135;
        private System.Windows.Forms.Label label136;
        private System.Windows.Forms.TextBox txt8thIp;
        private System.Windows.Forms.TextBox txt7rdIp;
        private System.Windows.Forms.TextBox txt6ndIp;
        private System.Windows.Forms.TextBox txt5stIp;
        private System.Windows.Forms.TextBox txt8thNetDisk;
        private System.Windows.Forms.Label label137;
        private System.Windows.Forms.TextBox txt7rdNetDisk;
        private System.Windows.Forms.Label label138;
        private System.Windows.Forms.TextBox txt6ndNetDisk;
        private System.Windows.Forms.Label label139;
        private System.Windows.Forms.TextBox txt5stNetDisk;
        private System.Windows.Forms.Label label140;
        private System.Windows.Forms.CheckBox chkUse8Equ;
        private System.Windows.Forms.CheckBox chkUse7Equ;
        private System.Windows.Forms.CheckBox chkUse6Equ;
        private System.Windows.Forms.CheckBox chkUse5Equ;
        private System.Windows.Forms.DataGridViewTextBoxColumn Model;
        private System.Windows.Forms.DataGridViewTextBoxColumn data_Size;
        private System.Windows.Forms.DataGridViewButtonColumn operation;
        private System.Windows.Forms.GroupBox groupBox11;
        private System.Windows.Forms.TextBox textBox_RemoteUrl;
        private System.Windows.Forms.Label label173;
        private System.Windows.Forms.CheckBox checkBox_RemoteDocument;
        private System.Windows.Forms.Button button_EditDocument;
        private System.Windows.Forms.CheckBox checkBox_LocalDocument;
        private System.Windows.Forms.Button btn_ConnectMysqlTest;
        private System.Windows.Forms.GroupBox groupBox9;
        private System.Windows.Forms.CheckBox ckbSnEnable;
        private System.Windows.Forms.Label label176;
        private System.Windows.Forms.TextBox txbSnPort;
        private System.Windows.Forms.Label label175;
        private System.Windows.Forms.TextBox txbSnIP;
        private System.Windows.Forms.GroupBox gpb_wifi;
        private System.Windows.Forms.Label label174;
        private System.Windows.Forms.TextBox txbWifiPassword;
        private System.Windows.Forms.Label label177;
        private System.Windows.Forms.TextBox txbWifiName;
        private System.Windows.Forms.ComboBox cmbWifiList;
        private System.Windows.Forms.CheckBox checkBox_SocketSendIP;
        private System.Windows.Forms.TabPage tabPLC;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox textBox_ss8;
        private System.Windows.Forms.Label label169;
        private System.Windows.Forms.TextBox textBox_ss7;
        private System.Windows.Forms.Label label170;
        private System.Windows.Forms.TextBox textBox_ss6;
        private System.Windows.Forms.Label label171;
        private System.Windows.Forms.TextBox textBox_ss5;
        private System.Windows.Forms.Label label172;
        private System.Windows.Forms.TextBox txtInfoTest8;
        private System.Windows.Forms.Label label145;
        private System.Windows.Forms.TextBox txtHaveDut8;
        private System.Windows.Forms.Label label146;
        private System.Windows.Forms.TextBox txtOutOK8;
        private System.Windows.Forms.Label label147;
        private System.Windows.Forms.TextBox txtTestNG8;
        private System.Windows.Forms.Label label148;
        private System.Windows.Forms.TextBox txtTestOK8;
        private System.Windows.Forms.Label label149;
        private System.Windows.Forms.TextBox txtReady8;
        private System.Windows.Forms.Label label150;
        private System.Windows.Forms.TextBox txtInfoTest7;
        private System.Windows.Forms.Label label151;
        private System.Windows.Forms.TextBox txtHaveDut7;
        private System.Windows.Forms.Label label152;
        private System.Windows.Forms.TextBox txtOutOK7;
        private System.Windows.Forms.Label label153;
        private System.Windows.Forms.TextBox txtTestNG7;
        private System.Windows.Forms.Label label154;
        private System.Windows.Forms.TextBox txtTestOK7;
        private System.Windows.Forms.Label label155;
        private System.Windows.Forms.TextBox txtReady7;
        private System.Windows.Forms.Label label156;
        private System.Windows.Forms.TextBox txtInfoTest6;
        private System.Windows.Forms.Label label157;
        private System.Windows.Forms.TextBox txtHaveDut6;
        private System.Windows.Forms.Label label158;
        private System.Windows.Forms.TextBox txtOutOK6;
        private System.Windows.Forms.Label label159;
        private System.Windows.Forms.TextBox txtTestNG6;
        private System.Windows.Forms.Label label160;
        private System.Windows.Forms.TextBox txtTestOK6;
        private System.Windows.Forms.Label label161;
        private System.Windows.Forms.TextBox txtReady6;
        private System.Windows.Forms.Label label162;
        private System.Windows.Forms.TextBox txtInfoTest5;
        private System.Windows.Forms.Label label163;
        private System.Windows.Forms.TextBox txtHaveDut5;
        private System.Windows.Forms.Label label164;
        private System.Windows.Forms.TextBox txtOutOK5;
        private System.Windows.Forms.Label label165;
        private System.Windows.Forms.TextBox txtTestNG5;
        private System.Windows.Forms.Label label166;
        private System.Windows.Forms.TextBox txtTestOK5;
        private System.Windows.Forms.Label label167;
        private System.Windows.Forms.TextBox txtReady5;
        private System.Windows.Forms.Label label168;
        private System.Windows.Forms.TextBox txt8thWantDut;
        private System.Windows.Forms.Label label141;
        private System.Windows.Forms.TextBox txt7rdWantDut;
        private System.Windows.Forms.Label label142;
        private System.Windows.Forms.TextBox txt6ndWantDut;
        private System.Windows.Forms.Label label143;
        private System.Windows.Forms.TextBox txt5stWantDut;
        private System.Windows.Forms.Label label144;
        private System.Windows.Forms.TextBox textBox_ss4;
        private System.Windows.Forms.Label label97;
        private System.Windows.Forms.TextBox textBox_ss3;
        private System.Windows.Forms.Label label96;
        private System.Windows.Forms.TextBox textBox_ss2;
        private System.Windows.Forms.Label label95;
        private System.Windows.Forms.TextBox textBox_ss1;
        private System.Windows.Forms.Label label94;
        private System.Windows.Forms.TextBox textBox_line;
        private System.Windows.Forms.Label label88;
        private System.Windows.Forms.TextBox textBox_URchange;
        private System.Windows.Forms.TextBox txtInfoTest4;
        private System.Windows.Forms.Label label56;
        private System.Windows.Forms.TextBox textBox_status;
        private System.Windows.Forms.TextBox txtHaveDut4;
        private System.Windows.Forms.Label label57;
        private System.Windows.Forms.TextBox txtOutOK4;
        private System.Windows.Forms.Label label101;
        private System.Windows.Forms.Label label98;
        private System.Windows.Forms.Label label52;
        private System.Windows.Forms.TextBox txtTestNG4;
        private System.Windows.Forms.Label label53;
        private System.Windows.Forms.TextBox txtTestOK4;
        private System.Windows.Forms.Label label54;
        private System.Windows.Forms.TextBox txtReady4;
        private System.Windows.Forms.Label label55;
        private System.Windows.Forms.TextBox txtInfoTest3;
        private System.Windows.Forms.Label label50;
        private System.Windows.Forms.TextBox txtHaveDut3;
        private System.Windows.Forms.Label label51;
        private System.Windows.Forms.TextBox txtOutOK3;
        private System.Windows.Forms.Label label48;
        private System.Windows.Forms.TextBox txtTestNG3;
        private System.Windows.Forms.Label label49;
        private System.Windows.Forms.TextBox txtTestOK3;
        private System.Windows.Forms.Label label46;
        private System.Windows.Forms.TextBox txtReady3;
        private System.Windows.Forms.Label label47;
        private System.Windows.Forms.TextBox txtInfoTest2;
        private System.Windows.Forms.Label label42;
        private System.Windows.Forms.TextBox txtHaveDut2;
        private System.Windows.Forms.Label label43;
        private System.Windows.Forms.TextBox txtOutOK2;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.TextBox txtTestNG2;
        private System.Windows.Forms.Label label45;
        private System.Windows.Forms.TextBox txtTestOK2;
        private System.Windows.Forms.Label label40;
        private System.Windows.Forms.TextBox txtReady2;
        private System.Windows.Forms.Label label41;
        private System.Windows.Forms.TextBox txtInfoTest1;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.TextBox txtHaveDut1;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.TextBox txtOutOK1;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.TextBox txtTestNG1;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.TextBox txtTestOK1;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.TextBox txtReady1;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.TextBox txt4thWantDut;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txt3rdWantDut;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txt2ndWantDut;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txt1stWantDut;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtUrRun;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt1stPosition;
        private System.Windows.Forms.TextBox txtInfoRobot;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtPLCIP;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSocketTest;
        private System.Windows.Forms.TextBox textBox_socket;
        private System.Windows.Forms.Label label178;
        private System.Windows.Forms.Timer timer_gc;
        private System.Windows.Forms.TextBox textBox_threadCount;
        private System.Windows.Forms.Label label179;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.GroupBox groupBox12;
        private System.Windows.Forms.Label label180;
        private System.Windows.Forms.TextBox txb_io_password;
        private System.Windows.Forms.Label label181;
        private System.Windows.Forms.TextBox txb_io_user;
        private System.Windows.Forms.CheckBox ckb_userinfoSend;
        private System.Windows.Forms.ComboBox Cb_ChangeLanguage;
    }
}

