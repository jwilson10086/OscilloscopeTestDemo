namespace WindowsFormsApp1
{
	partial class Binary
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
            this.tbn_Connect = new System.Windows.Forms.Button();
            this.lb_ipaddr = new System.Windows.Forms.Label();
            this.txb_address = new System.Windows.Forms.TextBox();
            this.btn_Enable = new System.Windows.Forms.Button();
            this.txtData = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // tbn_Connect
            // 
            this.tbn_Connect.Location = new System.Drawing.Point(345, 22);
            this.tbn_Connect.Name = "tbn_Connect";
            this.tbn_Connect.Size = new System.Drawing.Size(75, 23);
            this.tbn_Connect.TabIndex = 8;
            this.tbn_Connect.Text = "连接";
            this.tbn_Connect.UseVisualStyleBackColor = true;
            this.tbn_Connect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // lb_ipaddr
            // 
            this.lb_ipaddr.AutoSize = true;
            this.lb_ipaddr.Location = new System.Drawing.Point(27, 27);
            this.lb_ipaddr.Name = "lb_ipaddr";
            this.lb_ipaddr.Size = new System.Drawing.Size(17, 12);
            this.lb_ipaddr.TabIndex = 7;
            this.lb_ipaddr.Text = "IP";
            // 
            // txb_address
            // 
            this.txb_address.Location = new System.Drawing.Point(50, 24);
            this.txb_address.Name = "txb_address";
            this.txb_address.Size = new System.Drawing.Size(289, 21);
            this.txb_address.TabIndex = 6;
            this.txb_address.Text = "192.168.0.254";
            // 
            // btn_Enable
            // 
            this.btn_Enable.Location = new System.Drawing.Point(440, 22);
            this.btn_Enable.Name = "btn_Enable";
            this.btn_Enable.Size = new System.Drawing.Size(75, 23);
            this.btn_Enable.TabIndex = 9;
            this.btn_Enable.Text = "时间开始";
            this.btn_Enable.UseVisualStyleBackColor = true;
            this.btn_Enable.Click += new System.EventHandler(this.btnStartTime_Click);
            // 
            // txtData
            // 
            this.txtData.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.txtData.Location = new System.Drawing.Point(0, 105);
            this.txtData.Multiline = true;
            this.txtData.Name = "txtData";
            this.txtData.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtData.Size = new System.Drawing.Size(800, 345);
            this.txtData.TabIndex = 10;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(574, 22);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 9;
            this.button1.Text = "开始";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(667, 22);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 9;
            this.button2.Text = "停止";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(50, 51);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(107, 21);
            this.textBox1.TabIndex = 6;
            this.textBox1.Text = "5";
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(185, 76);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 9;
            this.button3.Text = "设定";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(50, 78);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(107, 21);
            this.textBox2.TabIndex = 6;
            this.textBox2.Text = "20000";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 12);
            this.label1.TabIndex = 7;
            this.label1.Text = "时间";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 81);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(17, 12);
            this.label2.TabIndex = 7;
            this.label2.Text = "点";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtData);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btn_Enable);
            this.Controls.Add(this.tbn_Connect);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lb_ipaddr);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.txb_address);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Button tbn_Connect;
		private System.Windows.Forms.Label lb_ipaddr;
		private System.Windows.Forms.TextBox txb_address;
		private System.Windows.Forms.Button btn_Enable;
		private System.Windows.Forms.TextBox txtData;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}