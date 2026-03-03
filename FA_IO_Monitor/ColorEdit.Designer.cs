namespace FA_IO_Monitor
{
    partial class ColorEdit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ColorEdit));
            this.txbText = new System.Windows.Forms.TextBox();
            this.label59 = new System.Windows.Forms.Label();
            this.txtUSN = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txbColor = new System.Windows.Forms.TextBox();
            this.button_EditDocument = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txbModel = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txbText
            // 
            this.txbText.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.txbText.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txbText.Location = new System.Drawing.Point(0, 67);
            this.txbText.Multiline = true;
            this.txbText.Name = "txbText";
            this.txbText.Size = new System.Drawing.Size(900, 394);
            this.txbText.TabIndex = 55;
            // 
            // label59
            // 
            this.label59.AutoSize = true;
            this.label59.Location = new System.Drawing.Point(6, 30);
            this.label59.Name = "label59";
            this.label59.Size = new System.Drawing.Size(30, 12);
            this.label59.TabIndex = 53;
            this.label59.Text = "USN:";
            // 
            // txtUSN
            // 
            this.txtUSN.Location = new System.Drawing.Point(42, 25);
            this.txtUSN.Name = "txtUSN";
            this.txtUSN.Size = new System.Drawing.Size(124, 22);
            this.txtUSN.TabIndex = 35;
            this.txtUSN.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(372, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 12);
            this.label1.TabIndex = 38;
            this.label1.Text = "Color:";
            // 
            // txbColor
            // 
            this.txbColor.Location = new System.Drawing.Point(413, 25);
            this.txbColor.Name = "txbColor";
            this.txbColor.Size = new System.Drawing.Size(166, 22);
            this.txbColor.TabIndex = 54;
            this.txbColor.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // button_EditDocument
            // 
            this.button_EditDocument.Location = new System.Drawing.Point(598, 22);
            this.button_EditDocument.Name = "button_EditDocument";
            this.button_EditDocument.Size = new System.Drawing.Size(86, 28);
            this.button_EditDocument.TabIndex = 39;
            this.button_EditDocument.Text = "SFCS获取";
            this.button_EditDocument.UseVisualStyleBackColor = true;
            this.button_EditDocument.Click += new System.EventHandler(this.button_EditDocument_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(802, 22);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(86, 28);
            this.button1.TabIndex = 0;
            this.button1.Text = "保存修改";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(183, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 12);
            this.label2.TabIndex = 57;
            this.label2.Text = "Model:";
            // 
            // txbModel
            // 
            this.txbModel.Location = new System.Drawing.Point(227, 25);
            this.txbModel.Name = "txbModel";
            this.txbModel.Size = new System.Drawing.Size(124, 22);
            this.txbModel.TabIndex = 56;
            this.txbModel.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(701, 22);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(86, 28);
            this.button2.TabIndex = 58;
            this.button2.Text = "匹配测试";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // ColorEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 461);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txbModel);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button_EditDocument);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txbColor);
            this.Controls.Add(this.label59);
            this.Controls.Add(this.txtUSN);
            this.Controls.Add(this.txbText);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimizeBox = false;
            this.Name = "ColorEdit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "机种模板颜色配置";
            this.Load += new System.EventHandler(this.ColorEdit_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txbText;
        private System.Windows.Forms.Label label59;
        private System.Windows.Forms.TextBox txtUSN;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txbColor;
        private System.Windows.Forms.Button button_EditDocument;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txbModel;
        private System.Windows.Forms.Button button2;
    }
}