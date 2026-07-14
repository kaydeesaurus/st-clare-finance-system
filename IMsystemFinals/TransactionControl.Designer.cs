namespace IMsystemFinals
{
    partial class TransactionControl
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
            this.flpTransac = new System.Windows.Forms.FlowLayoutPanel();
            this.lblNotice = new System.Windows.Forms.Label();
            this.lblNotice2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 10);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(177, 37);
            this.label1.TabIndex = 3;
            this.label1.Text = "Transactions";
            // 
            // flpTransac
            // 
            this.flpTransac.AutoSize = true;
            this.flpTransac.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpTransac.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpTransac.Location = new System.Drawing.Point(13, 51);
            this.flpTransac.Name = "flpTransac";
            this.flpTransac.Size = new System.Drawing.Size(0, 0);
            this.flpTransac.TabIndex = 4;
            // 
            // lblNotice
            // 
            this.lblNotice.AutoSize = true;
            this.lblNotice.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotice.ForeColor = System.Drawing.Color.Red;
            this.lblNotice.Location = new System.Drawing.Point(8, 51);
            this.lblNotice.Name = "lblNotice";
            this.lblNotice.Size = new System.Drawing.Size(269, 25);
            this.lblNotice.TabIndex = 5;
            this.lblNotice.Text = "There are no transactions yet.";
            this.lblNotice.Visible = false;
            // 
            // lblNotice2
            // 
            this.lblNotice2.AutoSize = true;
            this.lblNotice2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotice2.ForeColor = System.Drawing.Color.Black;
            this.lblNotice2.Location = new System.Drawing.Point(10, 76);
            this.lblNotice2.Name = "lblNotice2";
            this.lblNotice2.Size = new System.Drawing.Size(329, 85);
            this.lblNotice2.TabIndex = 6;
            this.lblNotice2.Text = "Try these techniques\r\n- Creating one through the invoice panel\r\n- Restrating the " +
    "application\r\n\r\nIf such events persist, please contact the IT Department\r\n";
            this.lblNotice2.Visible = false;
            // 
            // TransactionControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.Controls.Add(this.flpTransac);
            this.Controls.Add(this.lblNotice2);
            this.Controls.Add(this.lblNotice);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "TransactionControl";
            this.Size = new System.Drawing.Size(965, 570);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel flpTransac;
        private System.Windows.Forms.Label lblNotice;
        private System.Windows.Forms.Label lblNotice2;
    }
}
