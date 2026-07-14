namespace IMsystemFinals
{
    partial class InvoiceControl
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtBilledTo = new System.Windows.Forms.TextBox();
            this.btnConfirmRevision = new FrameworkTest.SATAButton();
            this.btnClearAll = new FrameworkTest.SATAButton();
            this.label3 = new System.Windows.Forms.Label();
            this.chkCheckAll = new System.Windows.Forms.CheckBox();
            this.clbFeeList = new System.Windows.Forms.CheckedListBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtOverallBalance = new System.Windows.Forms.TextBox();
            this.txtAmountPaid = new System.Windows.Forms.TextBox();
            this.Amount = new System.Windows.Forms.Label();
            this.txtRemainingBalance = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.clbStudentsList = new System.Windows.Forms.CheckedListBox();
            this.lblNotice = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(5, 6);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Invoice";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 78);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(155, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Billed To (ChildName)";
            // 
            // txtBilledTo
            // 
            this.txtBilledTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBilledTo.Location = new System.Drawing.Point(12, 101);
            this.txtBilledTo.Name = "txtBilledTo";
            this.txtBilledTo.Size = new System.Drawing.Size(393, 27);
            this.txtBilledTo.TabIndex = 2;
            this.txtBilledTo.TextChanged += new System.EventHandler(this.txtBilledTo_TextChanged);
            // 
            // btnConfirmRevision
            // 
            this.btnConfirmRevision.BackColor = System.Drawing.Color.Transparent;
            this.btnConfirmRevision.ButtonText = "CONFIRM PAYMENT";
            this.btnConfirmRevision.CheckedBackground = System.Drawing.Color.Transparent;
            this.btnConfirmRevision.CheckedForeColor = System.Drawing.Color.Transparent;
            this.btnConfirmRevision.CheckedImageTint = System.Drawing.Color.Transparent;
            this.btnConfirmRevision.CheckedOutline = System.Drawing.Color.Transparent;
            this.btnConfirmRevision.CustomDialogResult = System.Windows.Forms.DialogResult.None;
            this.btnConfirmRevision.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfirmRevision.HoverBackground = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnConfirmRevision.HoverForeColor = System.Drawing.Color.Black;
            this.btnConfirmRevision.HoverImage = null;
            this.btnConfirmRevision.HoverImageTint = System.Drawing.Color.White;
            this.btnConfirmRevision.HoverOutline = System.Drawing.Color.Empty;
            this.btnConfirmRevision.Image = null;
            this.btnConfirmRevision.ImageAutoCenter = true;
            this.btnConfirmRevision.ImageExpand = new System.Drawing.Point(0, 0);
            this.btnConfirmRevision.ImageOffset = new System.Drawing.Point(0, 0);
            this.btnConfirmRevision.ImageTint = System.Drawing.Color.White;
            this.btnConfirmRevision.IsToggleButton = false;
            this.btnConfirmRevision.IsToggled = false;
            this.btnConfirmRevision.Location = new System.Drawing.Point(143, 561);
            this.btnConfirmRevision.Margin = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.btnConfirmRevision.Name = "btnConfirmRevision";
            this.btnConfirmRevision.NormalBackground = System.Drawing.Color.Green;
            this.btnConfirmRevision.NormalForeColor = System.Drawing.Color.White;
            this.btnConfirmRevision.NormalOutline = System.Drawing.Color.Empty;
            this.btnConfirmRevision.OutlineThickness = 2F;
            this.btnConfirmRevision.PressedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnConfirmRevision.PressedForeColor = System.Drawing.Color.White;
            this.btnConfirmRevision.PressedImageTint = System.Drawing.Color.White;
            this.btnConfirmRevision.PressedOutline = System.Drawing.Color.Empty;
            this.btnConfirmRevision.Rounding = new System.Windows.Forms.Padding(30);
            this.btnConfirmRevision.Size = new System.Drawing.Size(817, 62);
            this.btnConfirmRevision.TabIndex = 123;
            this.btnConfirmRevision.TextAutoCenter = true;
            this.btnConfirmRevision.TextOffset = new System.Drawing.Point(0, 0);
            this.btnConfirmRevision.Click += new System.EventHandler(this.btnConfirmRevision_Click);
            // 
            // btnClearAll
            // 
            this.btnClearAll.BackColor = System.Drawing.Color.Transparent;
            this.btnClearAll.ButtonText = "CLEAR ALL";
            this.btnClearAll.CheckedBackground = System.Drawing.Color.Transparent;
            this.btnClearAll.CheckedForeColor = System.Drawing.Color.Transparent;
            this.btnClearAll.CheckedImageTint = System.Drawing.Color.Transparent;
            this.btnClearAll.CheckedOutline = System.Drawing.Color.Transparent;
            this.btnClearAll.CustomDialogResult = System.Windows.Forms.DialogResult.None;
            this.btnClearAll.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearAll.ForeColor = System.Drawing.Color.Transparent;
            this.btnClearAll.HoverBackground = System.Drawing.Color.Black;
            this.btnClearAll.HoverForeColor = System.Drawing.Color.White;
            this.btnClearAll.HoverImage = null;
            this.btnClearAll.HoverImageTint = System.Drawing.Color.Transparent;
            this.btnClearAll.HoverOutline = System.Drawing.Color.Empty;
            this.btnClearAll.Image = null;
            this.btnClearAll.ImageAutoCenter = true;
            this.btnClearAll.ImageExpand = new System.Drawing.Point(0, 0);
            this.btnClearAll.ImageOffset = new System.Drawing.Point(0, 0);
            this.btnClearAll.ImageTint = System.Drawing.Color.Transparent;
            this.btnClearAll.IsToggleButton = false;
            this.btnClearAll.IsToggled = false;
            this.btnClearAll.Location = new System.Drawing.Point(12, 561);
            this.btnClearAll.Margin = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.NormalBackground = System.Drawing.Color.Transparent;
            this.btnClearAll.NormalForeColor = System.Drawing.Color.Black;
            this.btnClearAll.NormalOutline = System.Drawing.Color.Black;
            this.btnClearAll.OutlineThickness = 1F;
            this.btnClearAll.Padding = new System.Windows.Forms.Padding(20);
            this.btnClearAll.PressedBackground = System.Drawing.Color.Transparent;
            this.btnClearAll.PressedForeColor = System.Drawing.Color.Black;
            this.btnClearAll.PressedImageTint = System.Drawing.Color.Transparent;
            this.btnClearAll.PressedOutline = System.Drawing.Color.Empty;
            this.btnClearAll.Rounding = new System.Windows.Forms.Padding(30);
            this.btnClearAll.Size = new System.Drawing.Size(120, 62);
            this.btnClearAll.TabIndex = 124;
            this.btnClearAll.TextAutoCenter = true;
            this.btnClearAll.TextOffset = new System.Drawing.Point(0, 0);
            this.btnClearAll.Click += new System.EventHandler(this.btnClearAll_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(8, 224);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(127, 20);
            this.label3.TabIndex = 129;
            this.label3.Text = "Account Payables:";
            // 
            // chkCheckAll
            // 
            this.chkCheckAll.AutoSize = true;
            this.chkCheckAll.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.chkCheckAll.Location = new System.Drawing.Point(12, 434);
            this.chkCheckAll.Name = "chkCheckAll";
            this.chkCheckAll.Size = new System.Drawing.Size(151, 24);
            this.chkCheckAll.TabIndex = 128;
            this.chkCheckAll.Text = "Check all fee types";
            this.chkCheckAll.UseVisualStyleBackColor = true;
            this.chkCheckAll.CheckedChanged += new System.EventHandler(this.chkCheckAll_CheckedChanged);
            // 
            // clbFeeList
            // 
            this.clbFeeList.BackColor = System.Drawing.SystemColors.Control;
            this.clbFeeList.CheckOnClick = true;
            this.clbFeeList.FormattingEnabled = true;
            this.clbFeeList.Location = new System.Drawing.Point(12, 248);
            this.clbFeeList.Name = "clbFeeList";
            this.clbFeeList.Size = new System.Drawing.Size(393, 180);
            this.clbFeeList.TabIndex = 127;
            this.clbFeeList.SelectedIndexChanged += new System.EventHandler(this.clbFeeList_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(436, 261);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 34);
            this.label4.TabIndex = 130;
            this.label4.Text = "Overall\r\nBalance";
            // 
            // txtOverallBalance
            // 
            this.txtOverallBalance.BackColor = System.Drawing.SystemColors.Control;
            this.txtOverallBalance.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtOverallBalance.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.txtOverallBalance.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOverallBalance.ForeColor = System.Drawing.Color.Black;
            this.txtOverallBalance.Location = new System.Drawing.Point(520, 262);
            this.txtOverallBalance.Name = "txtOverallBalance";
            this.txtOverallBalance.ReadOnly = true;
            this.txtOverallBalance.Size = new System.Drawing.Size(312, 28);
            this.txtOverallBalance.TabIndex = 131;
            this.txtOverallBalance.Text = "0.00";
            // 
            // txtAmountPaid
            // 
            this.txtAmountPaid.BackColor = System.Drawing.SystemColors.Control;
            this.txtAmountPaid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmountPaid.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.txtAmountPaid.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmountPaid.ForeColor = System.Drawing.Color.Red;
            this.txtAmountPaid.Location = new System.Drawing.Point(520, 301);
            this.txtAmountPaid.Name = "txtAmountPaid";
            this.txtAmountPaid.ReadOnly = true;
            this.txtAmountPaid.Size = new System.Drawing.Size(312, 28);
            this.txtAmountPaid.TabIndex = 133;
            this.txtAmountPaid.Text = "0.00";
            // 
            // Amount
            // 
            this.Amount.AutoSize = true;
            this.Amount.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Amount.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.Amount.Location = new System.Drawing.Point(436, 311);
            this.Amount.Name = "Amount";
            this.Amount.Size = new System.Drawing.Size(67, 17);
            this.Amount.TabIndex = 132;
            this.Amount.Text = "To be Paid";
            // 
            // txtRemainingBalance
            // 
            this.txtRemainingBalance.BackColor = System.Drawing.SystemColors.Control;
            this.txtRemainingBalance.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRemainingBalance.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.txtRemainingBalance.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRemainingBalance.ForeColor = System.Drawing.Color.Black;
            this.txtRemainingBalance.Location = new System.Drawing.Point(520, 343);
            this.txtRemainingBalance.Name = "txtRemainingBalance";
            this.txtRemainingBalance.ReadOnly = true;
            this.txtRemainingBalance.Size = new System.Drawing.Size(312, 28);
            this.txtRemainingBalance.TabIndex = 135;
            this.txtRemainingBalance.Text = "0.00";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label7.Location = new System.Drawing.Point(436, 341);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 34);
            this.label7.TabIndex = 134;
            this.label7.Text = "Remaining \r\nBalance";
            // 
            // clbStudentsList
            // 
            this.clbStudentsList.BackColor = System.Drawing.SystemColors.Control;
            this.clbStudentsList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.clbStudentsList.CheckOnClick = true;
            this.clbStudentsList.FormattingEnabled = true;
            this.clbStudentsList.Location = new System.Drawing.Point(12, 134);
            this.clbStudentsList.MaximumSize = new System.Drawing.Size(393, 22);
            this.clbStudentsList.Name = "clbStudentsList";
            this.clbStudentsList.Size = new System.Drawing.Size(393, 22);
            this.clbStudentsList.TabIndex = 136;
            this.clbStudentsList.SelectedIndexChanged += new System.EventHandler(this.clbStudentsList_SelectedIndexChanged);
            // 
            // lblNotice
            // 
            this.lblNotice.AutoSize = true;
            this.lblNotice.BackColor = System.Drawing.Color.Transparent;
            this.lblNotice.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotice.ForeColor = System.Drawing.Color.Red;
            this.lblNotice.Location = new System.Drawing.Point(92, 321);
            this.lblNotice.Name = "lblNotice";
            this.lblNotice.Size = new System.Drawing.Size(197, 25);
            this.lblNotice.TabIndex = 137;
            this.lblNotice.Text = "There are no fees yet.";
            this.lblNotice.Visible = false;
            // 
            // InvoiceControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.lblNotice);
            this.Controls.Add(this.clbStudentsList);
            this.Controls.Add(this.txtRemainingBalance);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtAmountPaid);
            this.Controls.Add(this.Amount);
            this.Controls.Add(this.txtOverallBalance);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.chkCheckAll);
            this.Controls.Add(this.clbFeeList);
            this.Controls.Add(this.btnClearAll);
            this.Controls.Add(this.btnConfirmRevision);
            this.Controls.Add(this.txtBilledTo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "InvoiceControl";
            this.Size = new System.Drawing.Size(965, 629);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtBilledTo;
        private FrameworkTest.SATAButton btnConfirmRevision;
        private FrameworkTest.SATAButton btnClearAll;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox chkCheckAll;
        private System.Windows.Forms.CheckedListBox clbFeeList;
        private System.Windows.Forms.Label label4;
        public System.Windows.Forms.TextBox txtOverallBalance;
        public System.Windows.Forms.TextBox txtAmountPaid;
        private System.Windows.Forms.Label Amount;
        public System.Windows.Forms.TextBox txtRemainingBalance;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.CheckedListBox clbStudentsList;
        private System.Windows.Forms.Label lblNotice;
    }
}
