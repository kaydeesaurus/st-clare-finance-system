namespace IMsystemFinals
{
    partial class pnlStudentList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pnlStudentList));
            this.label1 = new System.Windows.Forms.Label();
            this.lblClassName = new System.Windows.Forms.Label();
            this.flpStudentsData = new System.Windows.Forms.FlowLayoutPanel();
            this.lblNotice = new System.Windows.Forms.Label();
            this.lblNotice2 = new System.Windows.Forms.Label();
            this.pnlMoreOptions = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnMoreOptions = new System.Windows.Forms.Button();
            this.pnlMoreOptions.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 16);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(129, 37);
            this.label1.TabIndex = 2;
            this.label1.Text = "Students";
            // 
            // lblClassName
            // 
            this.lblClassName.AutoSize = true;
            this.lblClassName.Font = new System.Drawing.Font("Segoe UI Semibold", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClassName.Location = new System.Drawing.Point(126, 16);
            this.lblClassName.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblClassName.Name = "lblClassName";
            this.lblClassName.Size = new System.Drawing.Size(166, 37);
            this.lblClassName.TabIndex = 3;
            this.lblClassName.Text = "- className";
            // 
            // flpStudentsData
            // 
            this.flpStudentsData.AutoScroll = true;
            this.flpStudentsData.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpStudentsData.Location = new System.Drawing.Point(6, 54);
            this.flpStudentsData.Name = "flpStudentsData";
            this.flpStudentsData.Size = new System.Drawing.Size(956, 513);
            this.flpStudentsData.TabIndex = 6;
            this.flpStudentsData.WrapContents = false;
            // 
            // lblNotice
            // 
            this.lblNotice.AutoSize = true;
            this.lblNotice.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotice.ForeColor = System.Drawing.Color.Red;
            this.lblNotice.Location = new System.Drawing.Point(8, 58);
            this.lblNotice.Name = "lblNotice";
            this.lblNotice.Size = new System.Drawing.Size(236, 25);
            this.lblNotice.TabIndex = 7;
            this.lblNotice.Text = "There are no students yet.";
            this.lblNotice.Visible = false;
            // 
            // lblNotice2
            // 
            this.lblNotice2.AutoSize = true;
            this.lblNotice2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotice2.ForeColor = System.Drawing.Color.Black;
            this.lblNotice2.Location = new System.Drawing.Point(10, 83);
            this.lblNotice2.Name = "lblNotice2";
            this.lblNotice2.Size = new System.Drawing.Size(329, 85);
            this.lblNotice2.TabIndex = 8;
            this.lblNotice2.Text = "Try these techniques\r\n- Registering one\r\n- Restrating the application\r\n\r\nIf such " +
    "events persist, please contact the IT Department\r\n";
            this.lblNotice2.Visible = false;
            // 
            // pnlMoreOptions
            // 
            this.pnlMoreOptions.Controls.Add(this.btnBack);
            this.pnlMoreOptions.Location = new System.Drawing.Point(737, 54);
            this.pnlMoreOptions.Name = "pnlMoreOptions";
            this.pnlMoreOptions.Size = new System.Drawing.Size(208, 51);
            this.pnlMoreOptions.TabIndex = 121;
            this.pnlMoreOptions.Visible = false;
            // 
            // btnBack
            // 
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.Location = new System.Drawing.Point(3, 4);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(197, 44);
            this.btnBack.TabIndex = 1;
            this.btnBack.Text = "Navigate Back";
            this.btnBack.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnMoreOptions
            // 
            this.btnMoreOptions.FlatAppearance.BorderSize = 0;
            this.btnMoreOptions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoreOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnMoreOptions.Image")));
            this.btnMoreOptions.Location = new System.Drawing.Point(894, 9);
            this.btnMoreOptions.Name = "btnMoreOptions";
            this.btnMoreOptions.Size = new System.Drawing.Size(51, 44);
            this.btnMoreOptions.TabIndex = 120;
            this.btnMoreOptions.UseVisualStyleBackColor = true;
            this.btnMoreOptions.Click += new System.EventHandler(this.btnMoreOptions_Click);
            // 
            // pnlStudentList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblNotice2);
            this.Controls.Add(this.lblNotice);
            this.Controls.Add(this.pnlMoreOptions);
            this.Controls.Add(this.btnMoreOptions);
            this.Controls.Add(this.flpStudentsData);
            this.Controls.Add(this.lblClassName);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "pnlStudentList";
            this.Size = new System.Drawing.Size(965, 570);
            this.pnlMoreOptions.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel flpStudentsData;
        public System.Windows.Forms.Label lblClassName;
        private System.Windows.Forms.Panel pnlMoreOptions;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnMoreOptions;
        private System.Windows.Forms.Label lblNotice;
        private System.Windows.Forms.Label lblNotice2;
    }
}
