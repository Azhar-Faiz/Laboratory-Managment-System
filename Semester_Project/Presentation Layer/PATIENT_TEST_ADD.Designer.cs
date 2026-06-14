namespace Semester_Project.Presentation_Layer
{
    partial class PATIENT_TEST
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
            this.components = new System.ComponentModel.Container();
            this.lblselect = new System.Windows.Forms.Label();
            this.cbtests = new System.Windows.Forms.ComboBox();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblnames = new System.Windows.Forms.Label();
            this.lblprice = new System.Windows.Forms.Label();
            this.lbldiscount = new System.Windows.Forms.Label();
            this.lblamount = new System.Windows.Forms.Label();
            this.tbprice = new System.Windows.Forms.TextBox();
            this.tbdiscount = new System.Windows.Forms.TextBox();
            this.tbpay = new System.Windows.Forms.TextBox();
            this.cbids = new System.Windows.Forms.ComboBox();
            this.lblid = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.datetime = new System.Windows.Forms.DateTimePicker();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblselect
            // 
            this.lblselect.AutoSize = true;
            this.lblselect.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblselect.Location = new System.Drawing.Point(12, 182);
            this.lblselect.Name = "lblselect";
            this.lblselect.Size = new System.Drawing.Size(111, 22);
            this.lblselect.TabIndex = 22;
            this.lblselect.Text = "Select Tests:";
            // 
            // cbtests
            // 
            this.cbtests.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cbtests.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.cbtests.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbtests.FormattingEnabled = true;
            this.cbtests.Location = new System.Drawing.Point(24, 216);
            this.cbtests.Name = "cbtests";
            this.cbtests.Size = new System.Drawing.Size(225, 29);
            this.cbtests.TabIndex = 23;
            this.cbtests.SelectedValueChanged += new System.EventHandler(this.cbtests_SelectedValueChanged);
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.TargetControl = this;
            // 
            // guna2Button1
            // 
            this.guna2Button1.CheckedState.Parent = this.guna2Button1;
            this.guna2Button1.CustomImages.Parent = this.guna2Button1;
            this.guna2Button1.FillColor = System.Drawing.Color.White;
            this.guna2Button1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button1.ForeColor = System.Drawing.Color.Red;
            this.guna2Button1.HoverState.FillColor = System.Drawing.Color.Red;
            this.guna2Button1.HoverState.ForeColor = System.Drawing.Color.White;
            this.guna2Button1.HoverState.Parent = this.guna2Button1;
            this.guna2Button1.Location = new System.Drawing.Point(826, 0);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.ShadowDecoration.Parent = this.guna2Button1;
            this.guna2Button1.Size = new System.Drawing.Size(43, 26);
            this.guna2Button1.TabIndex = 58;
            this.guna2Button1.Text = "X";
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Indigo;
            this.panel1.Controls.Add(this.lblTitle);
            this.panel1.Controls.Add(this.guna2Button1);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(872, 92);
            this.panel1.TabIndex = 60;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(145, 19);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(560, 47);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Laboratory Management System";
            // 
            // lblnames
            // 
            this.lblnames.AutoSize = true;
            this.lblnames.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnames.Location = new System.Drawing.Point(406, 120);
            this.lblnames.Name = "lblnames";
            this.lblnames.Size = new System.Drawing.Size(0, 20);
            this.lblnames.TabIndex = 61;
            // 
            // lblprice
            // 
            this.lblprice.AutoSize = true;
            this.lblprice.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblprice.Location = new System.Drawing.Point(34, 401);
            this.lblprice.Name = "lblprice";
            this.lblprice.Size = new System.Drawing.Size(47, 20);
            this.lblprice.TabIndex = 62;
            this.lblprice.Text = "Price:";
            // 
            // lbldiscount
            // 
            this.lbldiscount.AutoSize = true;
            this.lbldiscount.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldiscount.Location = new System.Drawing.Point(8, 448);
            this.lbldiscount.Name = "lbldiscount";
            this.lbldiscount.Size = new System.Drawing.Size(73, 20);
            this.lbldiscount.TabIndex = 63;
            this.lbldiscount.Text = "Discount:";
            // 
            // lblamount
            // 
            this.lblamount.AutoSize = true;
            this.lblamount.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblamount.Location = new System.Drawing.Point(4, 487);
            this.lblamount.Name = "lblamount";
            this.lblamount.Size = new System.Drawing.Size(77, 40);
            this.lblamount.TabIndex = 64;
            this.lblamount.Text = "Amoun to\r\nbe Paid:";
            // 
            // tbprice
            // 
            this.tbprice.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbprice.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbprice.ForeColor = System.Drawing.Color.White;
            this.tbprice.Location = new System.Drawing.Point(100, 403);
            this.tbprice.Name = "tbprice";
            this.tbprice.Size = new System.Drawing.Size(149, 29);
            this.tbprice.TabIndex = 65;
            this.tbprice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbprice.Click += new System.EventHandler(this.tbprice_Click);
            this.tbprice.TextChanged += new System.EventHandler(this.tbprice_TextChanged);
            // 
            // tbdiscount
            // 
            this.tbdiscount.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbdiscount.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbdiscount.ForeColor = System.Drawing.Color.White;
            this.tbdiscount.Location = new System.Drawing.Point(100, 448);
            this.tbdiscount.Name = "tbdiscount";
            this.tbdiscount.Size = new System.Drawing.Size(149, 29);
            this.tbdiscount.TabIndex = 66;
            this.tbdiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbdiscount.TextChanged += new System.EventHandler(this.tbdiscount_TextChanged);
            // 
            // tbpay
            // 
            this.tbpay.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbpay.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbpay.ForeColor = System.Drawing.Color.White;
            this.tbpay.Location = new System.Drawing.Point(100, 498);
            this.tbpay.Name = "tbpay";
            this.tbpay.Size = new System.Drawing.Size(149, 29);
            this.tbpay.TabIndex = 67;
            this.tbpay.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // cbids
            // 
            this.cbids.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.cbids.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbids.ForeColor = System.Drawing.Color.White;
            this.cbids.FormattingEnabled = true;
            this.cbids.Location = new System.Drawing.Point(124, 111);
            this.cbids.Name = "cbids";
            this.cbids.Size = new System.Drawing.Size(125, 29);
            this.cbids.TabIndex = 83;
            // 
            // lblid
            // 
            this.lblid.AutoSize = true;
            this.lblid.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblid.Location = new System.Drawing.Point(12, 111);
            this.lblid.Name = "lblid";
            this.lblid.Size = new System.Drawing.Size(85, 21);
            this.lblid.TabIndex = 82;
            this.lblid.Text = "Patient ID:";
            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.Indigo;
            this.btnOK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOK.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Location = new System.Drawing.Point(722, 497);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(139, 50);
            this.btnOK.TabIndex = 84;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // datetime
            // 
            this.datetime.CalendarMonthBackground = System.Drawing.Color.MediumSlateBlue;
            this.datetime.CalendarTitleBackColor = System.Drawing.Color.MediumSlateBlue;
            this.datetime.CalendarTrailingForeColor = System.Drawing.Color.MediumSlateBlue;
            this.datetime.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.datetime.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.datetime.Location = new System.Drawing.Point(24, 361);
            this.datetime.Name = "datetime";
            this.datetime.Size = new System.Drawing.Size(225, 29);
            this.datetime.TabIndex = 85;
            // 
            // PATIENT_TEST
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(873, 559);
            this.Controls.Add(this.datetime);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.cbids);
            this.Controls.Add(this.lblid);
            this.Controls.Add(this.tbpay);
            this.Controls.Add(this.tbdiscount);
            this.Controls.Add(this.tbprice);
            this.Controls.Add(this.lblamount);
            this.Controls.Add(this.lbldiscount);
            this.Controls.Add(this.lblprice);
            this.Controls.Add(this.lblnames);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.cbtests);
            this.Controls.Add(this.lblselect);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PATIENT_TEST";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PATIENT_TEST";
            this.Load += new System.EventHandler(this.PATIENT_TEST_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblselect;
        private System.Windows.Forms.ComboBox cbtests;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox tbpay;
        private System.Windows.Forms.TextBox tbdiscount;
        private System.Windows.Forms.TextBox tbprice;
        private System.Windows.Forms.Label lblamount;
        private System.Windows.Forms.Label lbldiscount;
        private System.Windows.Forms.Label lblprice;
        private System.Windows.Forms.Label lblnames;
        private System.Windows.Forms.ComboBox cbids;
        private System.Windows.Forms.Label lblid;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.DateTimePicker datetime;
    }
}