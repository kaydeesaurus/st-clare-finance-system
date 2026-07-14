namespace IMsystemFinals
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</summary>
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.panelSide = new System.Windows.Forms.Panel();
            this.btnIssueBill = new System.Windows.Forms.Button();
            this.btnCtrlStudents = new System.Windows.Forms.Button();
            this.btnCtrlInvoice = new System.Windows.Forms.Button();
            this.btnCtrlTransactionRecords = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnCtrlDashboard = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.btnSettings = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.panelSide.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSide
            // 
            this.panelSide.BackColor = System.Drawing.Color.Maroon;
            this.panelSide.Controls.Add(this.btnIssueBill);
            this.panelSide.Controls.Add(this.btnCtrlStudents);
            this.panelSide.Controls.Add(this.btnCtrlInvoice);
            this.panelSide.Controls.Add(this.btnCtrlTransactionRecords);
            this.panelSide.Controls.Add(this.label2);
            this.panelSide.Controls.Add(this.btnCtrlDashboard);
            this.panelSide.Controls.Add(this.label1);
            this.panelSide.Location = new System.Drawing.Point(0, 0);
            this.panelSide.Name = "panelSide";
            this.panelSide.Size = new System.Drawing.Size(200, 705);
            this.panelSide.TabIndex = 0;
            // 
            // btnIssueBill
            // 
            this.btnIssueBill.BackColor = System.Drawing.Color.Maroon;
            this.btnIssueBill.FlatAppearance.BorderColor = System.Drawing.Color.Maroon;
            this.btnIssueBill.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIssueBill.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIssueBill.ForeColor = System.Drawing.Color.White;
            this.btnIssueBill.Image = ((System.Drawing.Image)(resources.GetObject("btnIssueBill.Image")));
            this.btnIssueBill.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIssueBill.Location = new System.Drawing.Point(-3, 381);
            this.btnIssueBill.Name = "btnIssueBill";
            this.btnIssueBill.Size = new System.Drawing.Size(204, 57);
            this.btnIssueBill.TabIndex = 12;
            this.btnIssueBill.Text = "        Issue Bill ";
            this.btnIssueBill.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIssueBill.UseVisualStyleBackColor = false;
            this.btnIssueBill.Click += new System.EventHandler(this.btnIssueBill_Click);
            // 
            // btnCtrlStudents
            // 
            this.btnCtrlStudents.BackColor = System.Drawing.Color.Maroon;
            this.btnCtrlStudents.FlatAppearance.BorderColor = System.Drawing.Color.Maroon;
            this.btnCtrlStudents.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCtrlStudents.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCtrlStudents.ForeColor = System.Drawing.Color.White;
            this.btnCtrlStudents.Image = ((System.Drawing.Image)(resources.GetObject("btnCtrlStudents.Image")));
            this.btnCtrlStudents.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCtrlStudents.Location = new System.Drawing.Point(0, 318);
            this.btnCtrlStudents.Name = "btnCtrlStudents";
            this.btnCtrlStudents.Size = new System.Drawing.Size(200, 57);
            this.btnCtrlStudents.TabIndex = 8;
            this.btnCtrlStudents.Text = "       Students";
            this.btnCtrlStudents.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCtrlStudents.UseVisualStyleBackColor = false;
            this.btnCtrlStudents.Click += new System.EventHandler(this.btnCtrlStudents_Click);
            // 
            // btnCtrlInvoice
            // 
            this.btnCtrlInvoice.BackColor = System.Drawing.Color.Maroon;
            this.btnCtrlInvoice.FlatAppearance.BorderColor = System.Drawing.Color.Maroon;
            this.btnCtrlInvoice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCtrlInvoice.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCtrlInvoice.ForeColor = System.Drawing.Color.White;
            this.btnCtrlInvoice.Image = ((System.Drawing.Image)(resources.GetObject("btnCtrlInvoice.Image")));
            this.btnCtrlInvoice.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCtrlInvoice.Location = new System.Drawing.Point(0, 192);
            this.btnCtrlInvoice.Name = "btnCtrlInvoice";
            this.btnCtrlInvoice.Size = new System.Drawing.Size(200, 57);
            this.btnCtrlInvoice.TabIndex = 11;
            this.btnCtrlInvoice.Text = "        Invoice";
            this.btnCtrlInvoice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCtrlInvoice.UseVisualStyleBackColor = false;
            this.btnCtrlInvoice.Click += new System.EventHandler(this.btnCtrlInvoice_Click);
            // 
            // btnCtrlTransactionRecords
            // 
            this.btnCtrlTransactionRecords.BackColor = System.Drawing.Color.Maroon;
            this.btnCtrlTransactionRecords.FlatAppearance.BorderColor = System.Drawing.Color.Maroon;
            this.btnCtrlTransactionRecords.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCtrlTransactionRecords.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCtrlTransactionRecords.ForeColor = System.Drawing.Color.White;
            this.btnCtrlTransactionRecords.Image = ((System.Drawing.Image)(resources.GetObject("btnCtrlTransactionRecords.Image")));
            this.btnCtrlTransactionRecords.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCtrlTransactionRecords.Location = new System.Drawing.Point(0, 255);
            this.btnCtrlTransactionRecords.Name = "btnCtrlTransactionRecords";
            this.btnCtrlTransactionRecords.Size = new System.Drawing.Size(200, 57);
            this.btnCtrlTransactionRecords.TabIndex = 10;
            this.btnCtrlTransactionRecords.Text = "       Transaction\r\n       Records";
            this.btnCtrlTransactionRecords.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCtrlTransactionRecords.UseVisualStyleBackColor = false;
            this.btnCtrlTransactionRecords.Click += new System.EventHandler(this.btnCtrlTransactionRecords_Click_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(14, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 21);
            this.label2.TabIndex = 6;
            this.label2.Text = "Digital Services";
            // 
            // btnCtrlDashboard
            // 
            this.btnCtrlDashboard.BackColor = System.Drawing.Color.Maroon;
            this.btnCtrlDashboard.FlatAppearance.BorderColor = System.Drawing.Color.Maroon;
            this.btnCtrlDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCtrlDashboard.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCtrlDashboard.ForeColor = System.Drawing.Color.White;
            this.btnCtrlDashboard.Image = ((System.Drawing.Image)(resources.GetObject("btnCtrlDashboard.Image")));
            this.btnCtrlDashboard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCtrlDashboard.Location = new System.Drawing.Point(0, 129);
            this.btnCtrlDashboard.Name = "btnCtrlDashboard";
            this.btnCtrlDashboard.Size = new System.Drawing.Size(200, 57);
            this.btnCtrlDashboard.TabIndex = 0;
            this.btnCtrlDashboard.Text = "       Dashboard";
            this.btnCtrlDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCtrlDashboard.UseVisualStyleBackColor = false;
            this.btnCtrlDashboard.Click += new System.EventHandler(this.btnCtrlDashboard_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(12, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(125, 32);
            this.label1.TabIndex = 5;
            this.label1.Text = "SCCDBLI";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.lblRole);
            this.panel1.Controls.Add(this.lblUsername);
            this.panel1.Controls.Add(this.btnSettings);
            this.panel1.Location = new System.Drawing.Point(956, 7);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(253, 54);
            this.panel1.TabIndex = 3;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Location = new System.Drawing.Point(55, 26);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(58, 21);
            this.lblRole.TabIndex = 3;
            this.lblRole.Text = "lblRole";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(55, 6);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(156, 21);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "Username Username";
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = System.Drawing.Color.Transparent;
            this.btnSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSettings.FlatAppearance.BorderSize = 0;
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Image = ((System.Drawing.Image)(resources.GetObject("btnSettings.Image")));
            this.btnSettings.Location = new System.Drawing.Point(3, 5);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(45, 43);
            this.btnSettings.TabIndex = 1;
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.Location = new System.Drawing.Point(207, 67);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1005, 570);
            this.pnlMain.TabIndex = 4;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1221, 655);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panelSide);
            this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximumSize = new System.Drawing.Size(1237, 694);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SCCDBLI Billing System";
            this.panelSide.ResumeLayout(false);
            this.panelSide.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelSide;
        private System.Windows.Forms.Button btnCtrlDashboard;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCtrlStudents;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnCtrlTransactionRecords;
        private System.Windows.Forms.Button btnCtrlInvoice;
        public System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Button btnSettings;
        public System.Windows.Forms.Label lblRole;
        public System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Button btnIssueBill;
    }
}