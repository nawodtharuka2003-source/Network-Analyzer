namespace Network_Analyzer
{
    partial class Form1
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
			this.tabMain = new System.Windows.Forms.TabControl();
			this.mainWindow = new System.Windows.Forms.TabPage();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.lblPingTime = new System.Windows.Forms.Label();
			this.lblPingStatus = new System.Windows.Forms.Label();
			this.btnPing = new System.Windows.Forms.Button();
			this.txtPingTarget = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.tabPage2 = new System.Windows.Forms.TabPage();
			this.button1 = new System.Windows.Forms.Button();
			this.lblGateway = new System.Windows.Forms.Label();
			this.lblMac = new System.Windows.Forms.Label();
			this.lblLocalIP = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.tabPage3 = new System.Windows.Forms.TabPage();
			this.label6 = new System.Windows.Forms.Label();
			this.lstPortResults = new System.Windows.Forms.ListBox();
			this.textBox3 = new System.Windows.Forms.TextBox();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.btnScanPorts = new System.Windows.Forms.Button();
			this.txtEndPort = new System.Windows.Forms.Label();
			this.txtStartPort = new System.Windows.Forms.Label();
			this.txtPortIP = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.tabMain.SuspendLayout();
			this.mainWindow.SuspendLayout();
			this.tabPage2.SuspendLayout();
			this.tabPage3.SuspendLayout();
			this.SuspendLayout();
			// 
			// tabMain
			// 
			this.tabMain.Controls.Add(this.mainWindow);
			this.tabMain.Controls.Add(this.tabPage2);
			this.tabMain.Controls.Add(this.tabPage3);
			this.tabMain.Cursor = System.Windows.Forms.Cursors.Hand;
			this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tabMain.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tabMain.Location = new System.Drawing.Point(0, 0);
			this.tabMain.Name = "tabMain";
			this.tabMain.SelectedIndex = 0;
			this.tabMain.Size = new System.Drawing.Size(800, 450);
			this.tabMain.TabIndex = 0;
			// 
			// mainWindow
			// 
			this.mainWindow.BackColor = System.Drawing.Color.DarkSlateGray;
			this.mainWindow.Controls.Add(this.label3);
			this.mainWindow.Controls.Add(this.label2);
			this.mainWindow.Controls.Add(this.lblPingTime);
			this.mainWindow.Controls.Add(this.lblPingStatus);
			this.mainWindow.Controls.Add(this.btnPing);
			this.mainWindow.Controls.Add(this.txtPingTarget);
			this.mainWindow.Controls.Add(this.label1);
			this.mainWindow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.mainWindow.ForeColor = System.Drawing.Color.White;
			this.mainWindow.Location = new System.Drawing.Point(4, 25);
			this.mainWindow.Name = "mainWindow";
			this.mainWindow.Padding = new System.Windows.Forms.Padding(3);
			this.mainWindow.Size = new System.Drawing.Size(792, 421);
			this.mainWindow.TabIndex = 0;
			this.mainWindow.Text = "Ping";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.Color.White;
			this.label3.Location = new System.Drawing.Point(22, 154);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(126, 22);
			this.label3.TabIndex = 6;
			this.label3.Text = "Ping Results";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.Color.White;
			this.label2.Location = new System.Drawing.Point(22, 48);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(98, 22);
			this.label2.TabIndex = 5;
			this.label2.Text = "Ping Tool";
			// 
			// lblPingTime
			// 
			this.lblPingTime.AutoSize = true;
			this.lblPingTime.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblPingTime.Location = new System.Drawing.Point(23, 236);
			this.lblPingTime.Name = "lblPingTime";
			this.lblPingTime.Size = new System.Drawing.Size(47, 16);
			this.lblPingTime.TabIndex = 4;
			this.lblPingTime.Text = "Time :";
			this.lblPingTime.Click += new System.EventHandler(this.lblPingTime_Click);
			// 
			// lblPingStatus
			// 
			this.lblPingStatus.AutoSize = true;
			this.lblPingStatus.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblPingStatus.ForeColor = System.Drawing.Color.White;
			this.lblPingStatus.Location = new System.Drawing.Point(23, 202);
			this.lblPingStatus.Name = "lblPingStatus";
			this.lblPingStatus.Size = new System.Drawing.Size(54, 16);
			this.lblPingStatus.TabIndex = 3;
			this.lblPingStatus.Text = "Status :";
			// 
			// btnPing
			// 
			this.btnPing.BackColor = System.Drawing.Color.SeaGreen;
			this.btnPing.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.btnPing.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnPing.ForeColor = System.Drawing.Color.White;
			this.btnPing.Location = new System.Drawing.Point(429, 84);
			this.btnPing.Name = "btnPing";
			this.btnPing.Size = new System.Drawing.Size(109, 34);
			this.btnPing.TabIndex = 2;
			this.btnPing.Text = "Run Ping Test";
			this.btnPing.UseVisualStyleBackColor = false;
			this.btnPing.Click += new System.EventHandler(this.button1_Click);
			// 
			// txtPingTarget
			// 
			this.txtPingTarget.BackColor = System.Drawing.Color.White;
			this.txtPingTarget.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPingTarget.Location = new System.Drawing.Point(126, 91);
			this.txtPingTarget.Name = "txtPingTarget";
			this.txtPingTarget.Size = new System.Drawing.Size(265, 22);
			this.txtPingTarget.TabIndex = 1;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(22, 95);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(98, 16);
			this.label1.TabIndex = 0;
			this.label1.Text = "IP or Domain :";
			// 
			// tabPage2
			// 
			this.tabPage2.BackColor = System.Drawing.Color.DarkSlateGray;
			this.tabPage2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.tabPage2.Controls.Add(this.button1);
			this.tabPage2.Controls.Add(this.lblGateway);
			this.tabPage2.Controls.Add(this.lblMac);
			this.tabPage2.Controls.Add(this.lblLocalIP);
			this.tabPage2.Controls.Add(this.label4);
			this.tabPage2.Location = new System.Drawing.Point(4, 25);
			this.tabPage2.Name = "tabPage2";
			this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
			this.tabPage2.Size = new System.Drawing.Size(792, 421);
			this.tabPage2.TabIndex = 1;
			this.tabPage2.Text = "Info";
			// 
			// button1
			// 
			this.button1.BackColor = System.Drawing.Color.ForestGreen;
			this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.button1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.button1.ForeColor = System.Drawing.Color.White;
			this.button1.Location = new System.Drawing.Point(296, 184);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(106, 30);
			this.button1.TabIndex = 11;
			this.button1.Text = "Click Refresh";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click_1);
			// 
			// lblGateway
			// 
			this.lblGateway.AutoSize = true;
			this.lblGateway.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblGateway.ForeColor = System.Drawing.Color.White;
			this.lblGateway.Location = new System.Drawing.Point(18, 173);
			this.lblGateway.Name = "lblGateway";
			this.lblGateway.Size = new System.Drawing.Size(120, 16);
			this.lblGateway.TabIndex = 10;
			this.lblGateway.Text = "Default Gateway :";
			// 
			// lblMac
			// 
			this.lblMac.AutoSize = true;
			this.lblMac.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblMac.ForeColor = System.Drawing.Color.White;
			this.lblMac.Location = new System.Drawing.Point(18, 131);
			this.lblMac.Name = "lblMac";
			this.lblMac.Size = new System.Drawing.Size(102, 16);
			this.lblMac.TabIndex = 9;
			this.lblMac.Text = "MAC Address : ";
			// 
			// lblLocalIP
			// 
			this.lblLocalIP.AutoSize = true;
			this.lblLocalIP.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblLocalIP.ForeColor = System.Drawing.Color.White;
			this.lblLocalIP.Location = new System.Drawing.Point(18, 89);
			this.lblLocalIP.Name = "lblLocalIP";
			this.lblLocalIP.Size = new System.Drawing.Size(86, 16);
			this.lblLocalIP.TabIndex = 8;
			this.lblLocalIP.Text = "IP Address : ";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.ForeColor = System.Drawing.Color.White;
			this.label4.Location = new System.Drawing.Point(17, 39);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(199, 22);
			this.label4.TabIndex = 7;
			this.label4.Text = "Local Network Info : ";
			// 
			// tabPage3
			// 
			this.tabPage3.BackColor = System.Drawing.Color.DarkSlateGray;
			this.tabPage3.Controls.Add(this.label6);
			this.tabPage3.Controls.Add(this.lstPortResults);
			this.tabPage3.Controls.Add(this.textBox3);
			this.tabPage3.Controls.Add(this.textBox2);
			this.tabPage3.Controls.Add(this.textBox1);
			this.tabPage3.Controls.Add(this.btnScanPorts);
			this.tabPage3.Controls.Add(this.txtEndPort);
			this.tabPage3.Controls.Add(this.txtStartPort);
			this.tabPage3.Controls.Add(this.txtPortIP);
			this.tabPage3.Controls.Add(this.label5);
			this.tabPage3.Location = new System.Drawing.Point(4, 25);
			this.tabPage3.Name = "tabPage3";
			this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
			this.tabPage3.Size = new System.Drawing.Size(792, 421);
			this.tabPage3.TabIndex = 2;
			this.tabPage3.Text = "Port Scanner";
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label6.ForeColor = System.Drawing.Color.White;
			this.label6.Location = new System.Drawing.Point(24, 255);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(181, 19);
			this.label6.TabIndex = 17;
			this.label6.Text = "Port Scanner Results :";
			// 
			// lstPortResults
			// 
			this.lstPortResults.BackColor = System.Drawing.Color.Snow;
			this.lstPortResults.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lstPortResults.FormattingEnabled = true;
			this.lstPortResults.ItemHeight = 16;
			this.lstPortResults.Location = new System.Drawing.Point(28, 288);
			this.lstPortResults.Name = "lstPortResults";
			this.lstPortResults.Size = new System.Drawing.Size(407, 114);
			this.lstPortResults.TabIndex = 16;
			// 
			// textBox3
			// 
			this.textBox3.BackColor = System.Drawing.Color.White;
			this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox3.Location = new System.Drawing.Point(170, 166);
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new System.Drawing.Size(265, 22);
			this.textBox3.TabIndex = 15;
			// 
			// textBox2
			// 
			this.textBox2.BackColor = System.Drawing.Color.White;
			this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox2.Location = new System.Drawing.Point(170, 127);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new System.Drawing.Size(265, 22);
			this.textBox2.TabIndex = 14;
			// 
			// textBox1
			// 
			this.textBox1.BackColor = System.Drawing.Color.White;
			this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox1.Location = new System.Drawing.Point(170, 89);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(265, 22);
			this.textBox1.TabIndex = 13;
			// 
			// btnScanPorts
			// 
			this.btnScanPorts.BackColor = System.Drawing.Color.ForestGreen;
			this.btnScanPorts.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
			this.btnScanPorts.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnScanPorts.ForeColor = System.Drawing.Color.White;
			this.btnScanPorts.Location = new System.Drawing.Point(224, 209);
			this.btnScanPorts.Name = "btnScanPorts";
			this.btnScanPorts.Size = new System.Drawing.Size(106, 30);
			this.btnScanPorts.TabIndex = 12;
			this.btnScanPorts.Text = "Click Scan";
			this.btnScanPorts.UseVisualStyleBackColor = false;
			this.btnScanPorts.Click += new System.EventHandler(this.btnScanPorts_Click);
			// 
			// txtEndPort
			// 
			this.txtEndPort.AutoSize = true;
			this.txtEndPort.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtEndPort.ForeColor = System.Drawing.Color.White;
			this.txtEndPort.Location = new System.Drawing.Point(25, 169);
			this.txtEndPort.Name = "txtEndPort";
			this.txtEndPort.Size = new System.Drawing.Size(69, 16);
			this.txtEndPort.TabIndex = 11;
			this.txtEndPort.Text = "End Port :";
			// 
			// txtStartPort
			// 
			this.txtStartPort.AutoSize = true;
			this.txtStartPort.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtStartPort.ForeColor = System.Drawing.Color.White;
			this.txtStartPort.Location = new System.Drawing.Point(25, 127);
			this.txtStartPort.Name = "txtStartPort";
			this.txtStartPort.Size = new System.Drawing.Size(79, 16);
			this.txtStartPort.TabIndex = 10;
			this.txtStartPort.Text = "Start Port : ";
			// 
			// txtPortIP
			// 
			this.txtPortIP.AutoSize = true;
			this.txtPortIP.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtPortIP.ForeColor = System.Drawing.Color.White;
			this.txtPortIP.Location = new System.Drawing.Point(25, 89);
			this.txtPortIP.Name = "txtPortIP";
			this.txtPortIP.Size = new System.Drawing.Size(126, 16);
			this.txtPortIP.TabIndex = 9;
			this.txtPortIP.Text = "Target IP Address :";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.ForeColor = System.Drawing.Color.White;
			this.label5.Location = new System.Drawing.Point(24, 37);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(230, 22);
			this.label5.TabIndex = 8;
			this.label5.Text = "Network Port Scanner : ";
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.tabMain);
			this.Name = "Form1";
			this.Text = "Network Analyzer ";
			this.tabMain.ResumeLayout(false);
			this.mainWindow.ResumeLayout(false);
			this.mainWindow.PerformLayout();
			this.tabPage2.ResumeLayout(false);
			this.tabPage2.PerformLayout();
			this.tabPage3.ResumeLayout(false);
			this.tabPage3.PerformLayout();
			this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage mainWindow;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Button btnPing;
        private System.Windows.Forms.TextBox txtPingTarget;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblPingTime;
        private System.Windows.Forms.Label lblPingStatus;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblLocalIP;
        private System.Windows.Forms.Label lblGateway;
        private System.Windows.Forms.Label lblMac;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label txtEndPort;
        private System.Windows.Forms.Label txtStartPort;
        private System.Windows.Forms.Label txtPortIP;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnScanPorts;
        private System.Windows.Forms.ListBox lstPortResults;
        private System.Windows.Forms.Label label6;
    }
}

