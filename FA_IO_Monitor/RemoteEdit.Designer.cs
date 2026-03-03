namespace FA_IO_Monitor
{
    partial class RemoteEdit
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RemoteEdit));
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox_RemoteUrl = new System.Windows.Forms.TextBox();
            this.label173 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.textBox_ModelName = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.textBox_ModelSize = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.textBox_RemoteUrl);
            this.panel1.Controls.Add(this.label173);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1264, 53);
            this.panel1.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.button2);
            this.panel2.Controls.Add(this.button1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(1038, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(226, 53);
            this.panel2.TabIndex = 22;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(45, 15);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 36);
            this.button2.TabIndex = 22;
            this.button2.Text = "同步到本地";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(148, 14);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 36);
            this.button1.TabIndex = 21;
            this.button1.Text = "保存修改";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox_RemoteUrl
            // 
            this.textBox_RemoteUrl.Location = new System.Drawing.Point(113, 19);
            this.textBox_RemoteUrl.Name = "textBox_RemoteUrl";
            this.textBox_RemoteUrl.Size = new System.Drawing.Size(479, 22);
            this.textBox_RemoteUrl.TabIndex = 40;
            this.textBox_RemoteUrl.Text = "http://10.62.201.200:5000/api/ModelMatching/UpdateIoMonitorDocument";
            this.textBox_RemoteUrl.TextChanged += new System.EventHandler(this.textBox_RemoteUrl_TextChanged);
            // 
            // label173
            // 
            this.label173.AutoSize = true;
            this.label173.Location = new System.Drawing.Point(4, 24);
            this.label173.Name = "label173";
            this.label173.Size = new System.Drawing.Size(103, 12);
            this.label173.TabIndex = 19;
            this.label173.Text = "文档提交储存URL:";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.tabControl1.Location = new System.Drawing.Point(0, 53);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1264, 658);
            this.tabControl1.TabIndex = 50;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.textBox_ModelName);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1256, 629);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "ModelName";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // textBox_ModelName
            // 
            this.textBox_ModelName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_ModelName.Font = new System.Drawing.Font("微软雅黑", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_ModelName.Location = new System.Drawing.Point(3, 3);
            this.textBox_ModelName.Multiline = true;
            this.textBox_ModelName.Name = "textBox_ModelName";
            this.textBox_ModelName.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBox_ModelName.Size = new System.Drawing.Size(1250, 623);
            this.textBox_ModelName.TabIndex = 20;
            this.textBox_ModelName.WordWrap = false;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.textBox_ModelSize);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1256, 629);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "ModelSize";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // textBox_ModelSize
            // 
            this.textBox_ModelSize.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_ModelSize.Font = new System.Drawing.Font("微软雅黑", 11.25F);
            this.textBox_ModelSize.Location = new System.Drawing.Point(3, 3);
            this.textBox_ModelSize.Multiline = true;
            this.textBox_ModelSize.Name = "textBox_ModelSize";
            this.textBox_ModelSize.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBox_ModelSize.Size = new System.Drawing.Size(1250, 623);
            this.textBox_ModelSize.TabIndex = 1;
            // 
            // RemoteEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 711);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "RemoteEdit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "文档编辑";
            this.Load += new System.EventHandler(this.RemoteEdit_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox textBox_RemoteUrl;
        private System.Windows.Forms.Label label173;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TextBox textBox_ModelName;
        private System.Windows.Forms.TextBox textBox_ModelSize;
        private System.Windows.Forms.Button button2;
    }
}