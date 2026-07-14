namespace IMsystemFinals
{
    partial class IssueBillCtrl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IssueBillCtrl));
            this.cmbClassLevel = new System.Windows.Forms.ComboBox();
            this.clbStudentsList = new System.Windows.Forms.CheckedListBox();
            this.chkCheckAllStuds = new System.Windows.Forms.CheckBox();
            this.chkCheckAllFeeTypes = new System.Windows.Forms.CheckBox();
            this.clbFeeList = new System.Windows.Forms.CheckedListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnUncheckAll = new FrameworkTest.SATAButton();
            this.btnConfirmBilling = new FrameworkTest.SATAButton();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlMoreOptions = new System.Windows.Forms.Panel();
            this.btnEditFee = new System.Windows.Forms.Button();
            this.btnAddFee = new System.Windows.Forms.Button();
            this.btnMoreOptions = new System.Windows.Forms.Button();
            this.btnToggle = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtMonthlyBilling = new System.Windows.Forms.TextBox();
            this.txtFeeCount = new System.Windows.Forms.TextBox();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtSearchName = new System.Windows.Forms.TextBox();
            this.pnlMoreOptions.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbClassLevel
            // 
            this.cmbClassLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClassLevel.FormattingEnabled = true;
            resources.ApplyResources(this.cmbClassLevel, "cmbClassLevel");
            this.cmbClassLevel.Name = "cmbClassLevel";
            this.cmbClassLevel.SelectedIndexChanged += new System.EventHandler(this.cmbClassLevel_SelectedIndexChanged);
            // 
            // clbStudentsList
            // 
            this.clbStudentsList.BackColor = System.Drawing.SystemColors.Control;
            this.clbStudentsList.CheckOnClick = true;
            this.clbStudentsList.FormattingEnabled = true;
            resources.ApplyResources(this.clbStudentsList, "clbStudentsList");
            this.clbStudentsList.Name = "clbStudentsList";
            // 
            // chkCheckAllStuds
            // 
            resources.ApplyResources(this.chkCheckAllStuds, "chkCheckAllStuds");
            this.chkCheckAllStuds.Name = "chkCheckAllStuds";
            this.chkCheckAllStuds.UseVisualStyleBackColor = true;
            this.chkCheckAllStuds.CheckedChanged += new System.EventHandler(this.chkCheckAllStuds_CheckedChanged);
            // 
            // chkCheckAllFeeTypes
            // 
            resources.ApplyResources(this.chkCheckAllFeeTypes, "chkCheckAllFeeTypes");
            this.chkCheckAllFeeTypes.Name = "chkCheckAllFeeTypes";
            this.chkCheckAllFeeTypes.UseVisualStyleBackColor = true;
            this.chkCheckAllFeeTypes.CheckedChanged += new System.EventHandler(this.chkCheckAllFeeTypes_CheckedChanged);
            // 
            // clbFeeList
            // 
            this.clbFeeList.CheckOnClick = true;
            this.clbFeeList.FormattingEnabled = true;
            resources.ApplyResources(this.clbFeeList, "clbFeeList");
            this.clbFeeList.Name = "clbFeeList";
            this.clbFeeList.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbFeeList_ItemCheck);
            this.clbFeeList.SelectedIndexChanged += new System.EventHandler(this.clbFeeList_SelectedIndexChanged);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // btnUncheckAll
            // 
            this.btnUncheckAll.BackColor = System.Drawing.Color.Transparent;
            this.btnUncheckAll.ButtonText = "UNCHECK ALL";
            this.btnUncheckAll.CheckedBackground = System.Drawing.Color.Transparent;
            this.btnUncheckAll.CheckedForeColor = System.Drawing.Color.Transparent;
            this.btnUncheckAll.CheckedImageTint = System.Drawing.Color.Transparent;
            this.btnUncheckAll.CheckedOutline = System.Drawing.Color.Transparent;
            this.btnUncheckAll.CustomDialogResult = System.Windows.Forms.DialogResult.None;
            resources.ApplyResources(this.btnUncheckAll, "btnUncheckAll");
            this.btnUncheckAll.ForeColor = System.Drawing.Color.Transparent;
            this.btnUncheckAll.HoverBackground = System.Drawing.Color.Black;
            this.btnUncheckAll.HoverForeColor = System.Drawing.Color.White;
            this.btnUncheckAll.HoverImage = null;
            this.btnUncheckAll.HoverImageTint = System.Drawing.Color.Transparent;
            this.btnUncheckAll.HoverOutline = System.Drawing.Color.Empty;
            this.btnUncheckAll.Image = null;
            this.btnUncheckAll.ImageAutoCenter = true;
            this.btnUncheckAll.ImageExpand = new System.Drawing.Point(0, 0);
            this.btnUncheckAll.ImageOffset = new System.Drawing.Point(0, 0);
            this.btnUncheckAll.ImageTint = System.Drawing.Color.Transparent;
            this.btnUncheckAll.IsToggleButton = false;
            this.btnUncheckAll.IsToggled = false;
            this.btnUncheckAll.Name = "btnUncheckAll";
            this.btnUncheckAll.NormalBackground = System.Drawing.Color.Transparent;
            this.btnUncheckAll.NormalForeColor = System.Drawing.Color.Black;
            this.btnUncheckAll.NormalOutline = System.Drawing.Color.Black;
            this.btnUncheckAll.OutlineThickness = 1F;
            this.btnUncheckAll.PressedBackground = System.Drawing.Color.Transparent;
            this.btnUncheckAll.PressedForeColor = System.Drawing.Color.Black;
            this.btnUncheckAll.PressedImageTint = System.Drawing.Color.Transparent;
            this.btnUncheckAll.PressedOutline = System.Drawing.Color.Empty;
            this.btnUncheckAll.Rounding = new System.Windows.Forms.Padding(30);
            this.btnUncheckAll.TextAutoCenter = true;
            this.btnUncheckAll.TextOffset = new System.Drawing.Point(0, 0);
            this.btnUncheckAll.Click += new System.EventHandler(this.btnUncheckAll_Click);
            // 
            // btnConfirmBilling
            // 
            this.btnConfirmBilling.BackColor = System.Drawing.Color.Transparent;
            this.btnConfirmBilling.ButtonText = "CONFIRM BILLING";
            this.btnConfirmBilling.CheckedBackground = System.Drawing.Color.Transparent;
            this.btnConfirmBilling.CheckedForeColor = System.Drawing.Color.Transparent;
            this.btnConfirmBilling.CheckedImageTint = System.Drawing.Color.Transparent;
            this.btnConfirmBilling.CheckedOutline = System.Drawing.Color.Transparent;
            this.btnConfirmBilling.CustomDialogResult = System.Windows.Forms.DialogResult.None;
            resources.ApplyResources(this.btnConfirmBilling, "btnConfirmBilling");
            this.btnConfirmBilling.HoverBackground = System.Drawing.Color.Lime;
            this.btnConfirmBilling.HoverForeColor = System.Drawing.Color.Black;
            this.btnConfirmBilling.HoverImage = null;
            this.btnConfirmBilling.HoverImageTint = System.Drawing.Color.White;
            this.btnConfirmBilling.HoverOutline = System.Drawing.Color.Empty;
            this.btnConfirmBilling.Image = null;
            this.btnConfirmBilling.ImageAutoCenter = true;
            this.btnConfirmBilling.ImageExpand = new System.Drawing.Point(0, 0);
            this.btnConfirmBilling.ImageOffset = new System.Drawing.Point(0, 0);
            this.btnConfirmBilling.ImageTint = System.Drawing.Color.White;
            this.btnConfirmBilling.IsToggleButton = false;
            this.btnConfirmBilling.IsToggled = false;
            this.btnConfirmBilling.Name = "btnConfirmBilling";
            this.btnConfirmBilling.NormalBackground = System.Drawing.Color.Green;
            this.btnConfirmBilling.NormalForeColor = System.Drawing.Color.White;
            this.btnConfirmBilling.NormalOutline = System.Drawing.Color.Empty;
            this.btnConfirmBilling.OutlineThickness = 2F;
            this.btnConfirmBilling.PressedBackground = System.Drawing.Color.Lime;
            this.btnConfirmBilling.PressedForeColor = System.Drawing.Color.Black;
            this.btnConfirmBilling.PressedImageTint = System.Drawing.Color.White;
            this.btnConfirmBilling.PressedOutline = System.Drawing.Color.Empty;
            this.btnConfirmBilling.Rounding = new System.Windows.Forms.Padding(30);
            this.btnConfirmBilling.TextAutoCenter = true;
            this.btnConfirmBilling.TextOffset = new System.Drawing.Point(0, 0);
            this.btnConfirmBilling.Click += new System.EventHandler(this.btnConfirmBilling_Click);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label1.Name = "label1";
            // 
            // pnlMoreOptions
            // 
            this.pnlMoreOptions.Controls.Add(this.btnEditFee);
            this.pnlMoreOptions.Controls.Add(this.btnAddFee);
            resources.ApplyResources(this.pnlMoreOptions, "pnlMoreOptions");
            this.pnlMoreOptions.Name = "pnlMoreOptions";
            // 
            // btnEditFee
            // 
            this.btnEditFee.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnEditFee, "btnEditFee");
            this.btnEditFee.Name = "btnEditFee";
            this.btnEditFee.UseVisualStyleBackColor = true;
            this.btnEditFee.Click += new System.EventHandler(this.btnEditFee_Click);
            // 
            // btnAddFee
            // 
            this.btnAddFee.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnAddFee, "btnAddFee");
            this.btnAddFee.Name = "btnAddFee";
            this.btnAddFee.UseVisualStyleBackColor = true;
            this.btnAddFee.Click += new System.EventHandler(this.btnAddFee_Click);
            // 
            // btnMoreOptions
            // 
            this.btnMoreOptions.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnMoreOptions, "btnMoreOptions");
            this.btnMoreOptions.Name = "btnMoreOptions";
            this.btnMoreOptions.UseVisualStyleBackColor = true;
            this.btnMoreOptions.Click += new System.EventHandler(this.btnMoreOptions_Click);
            // 
            // btnToggle
            // 
            this.btnToggle.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnToggle, "btnToggle");
            this.btnToggle.Name = "btnToggle";
            this.btnToggle.UseVisualStyleBackColor = true;
            this.btnToggle.Click += new System.EventHandler(this.btnToggle_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.txtMonthlyBilling);
            this.panel1.Controls.Add(this.txtFeeCount);
            this.panel1.Controls.Add(this.txtTotalAmount);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label2);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // txtMonthlyBilling
            // 
            this.txtMonthlyBilling.BackColor = System.Drawing.SystemColors.Control;
            this.txtMonthlyBilling.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtMonthlyBilling, "txtMonthlyBilling");
            this.txtMonthlyBilling.Name = "txtMonthlyBilling";
            this.txtMonthlyBilling.ReadOnly = true;
            // 
            // txtFeeCount
            // 
            this.txtFeeCount.BackColor = System.Drawing.SystemColors.Control;
            this.txtFeeCount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtFeeCount, "txtFeeCount");
            this.txtFeeCount.ForeColor = System.Drawing.Color.Red;
            this.txtFeeCount.Name = "txtFeeCount";
            this.txtFeeCount.ReadOnly = true;
            // 
            // txtTotalAmount
            // 
            this.txtTotalAmount.BackColor = System.Drawing.SystemColors.Control;
            this.txtTotalAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtTotalAmount, "txtTotalAmount");
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.ReadOnly = true;
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // txtSearchName
            // 
            this.txtSearchName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.txtSearchName, "txtSearchName");
            this.txtSearchName.Name = "txtSearchName";
            this.txtSearchName.TextChanged += new System.EventHandler(this.txtSearchName_TextChanged);
            // 
            // IssueBillCtrl
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label7);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlMoreOptions);
            this.Controls.Add(this.btnMoreOptions);
            this.Controls.Add(this.btnToggle);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnUncheckAll);
            this.Controls.Add(this.btnConfirmBilling);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.chkCheckAllFeeTypes);
            this.Controls.Add(this.clbFeeList);
            this.Controls.Add(this.chkCheckAllStuds);
            this.Controls.Add(this.clbStudentsList);
            this.Controls.Add(this.cmbClassLevel);
            this.Controls.Add(this.txtSearchName);
            this.Name = "IssueBillCtrl";
            this.pnlMoreOptions.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox cmbClassLevel;
        private System.Windows.Forms.CheckedListBox clbStudentsList;
        private System.Windows.Forms.CheckBox chkCheckAllStuds;
        private System.Windows.Forms.CheckBox chkCheckAllFeeTypes;
        private System.Windows.Forms.Label label3;
        private FrameworkTest.SATAButton btnUncheckAll;
        private FrameworkTest.SATAButton btnConfirmBilling;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlMoreOptions;
        private System.Windows.Forms.Button btnEditFee;
        private System.Windows.Forms.Button btnAddFee;
        private System.Windows.Forms.Button btnMoreOptions;
        private System.Windows.Forms.Button btnToggle;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        public System.Windows.Forms.TextBox txtMonthlyBilling;
        public System.Windows.Forms.TextBox txtFeeCount;
        public System.Windows.Forms.TextBox txtTotalAmount;
        public System.Windows.Forms.CheckedListBox clbFeeList;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtSearchName;
    }
}
