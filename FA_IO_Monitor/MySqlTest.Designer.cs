namespace FA_IO_Monitor
{
    partial class MySqlTest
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MySqlTest));
            this.label58 = new System.Windows.Forms.Label();
            this.txbConnectStr = new System.Windows.Forms.TextBox();
            this.btn_connect = new System.Windows.Forms.Button();
            this.btn_Write = new System.Windows.Forms.Button();
            this.btn_Read = new System.Windows.Forms.Button();
            this.txbLog = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label58
            // 
            this.label58.AutoSize = true;
            this.label58.Font = new System.Drawing.Font("微軟正黑體", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label58.Location = new System.Drawing.Point(14, 24);
            this.label58.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label58.Name = "label58";
            this.label58.Size = new System.Drawing.Size(132, 19);
            this.label58.TabIndex = 32;
            this.label58.Text = "数据库连接字符串:";
            // 
            // txbConnectStr
            // 
            this.txbConnectStr.Font = new System.Drawing.Font("微軟正黑體", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txbConnectStr.Location = new System.Drawing.Point(145, 21);
            this.txbConnectStr.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txbConnectStr.Name = "txbConnectStr";
            this.txbConnectStr.Size = new System.Drawing.Size(708, 27);
            this.txbConnectStr.TabIndex = 31;
            // 
            // btn_connect
            // 
            this.btn_connect.Location = new System.Drawing.Point(760, 73);
            this.btn_connect.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_connect.Name = "btn_connect";
            this.btn_connect.Size = new System.Drawing.Size(93, 40);
            this.btn_connect.TabIndex = 27;
            this.btn_connect.Tag = "False";
            this.btn_connect.Text = "连接";
            this.btn_connect.UseVisualStyleBackColor = true;
            this.btn_connect.Click += new System.EventHandler(this.btn_connect_Click);
            // 
            // btn_Write
            // 
            this.btn_Write.Location = new System.Drawing.Point(760, 204);
            this.btn_Write.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_Write.Name = "btn_Write";
            this.btn_Write.Size = new System.Drawing.Size(93, 40);
            this.btn_Write.TabIndex = 39;
            this.btn_Write.Tag = "False";
            this.btn_Write.Text = "写入测试";
            this.btn_Write.UseVisualStyleBackColor = true;
            this.btn_Write.Click += new System.EventHandler(this.btn_Write_Click);
            // 
            // btn_Read
            // 
            this.btn_Read.Location = new System.Drawing.Point(760, 140);
            this.btn_Read.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_Read.Name = "btn_Read";
            this.btn_Read.Size = new System.Drawing.Size(93, 40);
            this.btn_Read.TabIndex = 40;
            this.btn_Read.Tag = "False";
            this.btn_Read.Text = "读取测试";
            this.btn_Read.UseVisualStyleBackColor = true;
            this.btn_Read.Click += new System.EventHandler(this.btn_Read_Click);
            // 
            // txbLog
            // 
            this.txbLog.Location = new System.Drawing.Point(16, 73);
            this.txbLog.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txbLog.Multiline = true;
            this.txbLog.Name = "txbLog";
            this.txbLog.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txbLog.Size = new System.Drawing.Size(722, 169);
            this.txbLog.TabIndex = 41;
            // 
            // MySqlTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(866, 260);
            this.Controls.Add(this.txbLog);
            this.Controls.Add(this.btn_connect);
            this.Controls.Add(this.btn_Read);
            this.Controls.Add(this.btn_Write);
            this.Controls.Add(this.txbConnectStr);
            this.Controls.Add(this.label58);
            this.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MySqlTest";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MySqlTest";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MySqlTest_FormClosed);
            this.Load += new System.EventHandler(this.MySqlTest_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label58;
        private System.Windows.Forms.TextBox txbConnectStr;
        private System.Windows.Forms.Button btn_connect;
        private System.Windows.Forms.Button btn_Write;
        private System.Windows.Forms.Button btn_Read;
        private System.Windows.Forms.TextBox txbLog;
    }
}