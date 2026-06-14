namespace Semester_Project.Presentation_Layer
{
    partial class ANALYSIS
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
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblincome = new System.Windows.Forms.Label();
            this.tbincome = new System.Windows.Forms.TextBox();
            this.lblexpenses = new System.Windows.Forms.Label();
            this.tbexp = new System.Windows.Forms.TextBox();
            this.lblmonth = new System.Windows.Forms.Label();
            this.tbnum = new System.Windows.Forms.TextBox();
            this.lblstatment = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.TargetControl = this;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Indigo;
            this.panel1.Controls.Add(this.lblTitle);
            this.panel1.Controls.Add(this.guna2Button1);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(838, 92);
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
            this.guna2Button1.Location = new System.Drawing.Point(795, 0);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.ShadowDecoration.Parent = this.guna2Button1;
            this.guna2Button1.Size = new System.Drawing.Size(43, 26);
            this.guna2Button1.TabIndex = 58;
            this.guna2Button1.Text = "X";
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.Indigo;
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Impact", 14.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(725, 457);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(102, 53);
            this.btnBack.TabIndex = 62;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblincome
            // 
            this.lblincome.AutoSize = true;
            this.lblincome.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblincome.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblincome.Location = new System.Drawing.Point(162, 246);
            this.lblincome.Name = "lblincome";
            this.lblincome.Size = new System.Drawing.Size(163, 25);
            this.lblincome.TabIndex = 75;
            this.lblincome.Text = "Monthly Income:";
            // 
            // tbincome
            // 
            this.tbincome.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbincome.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbincome.ForeColor = System.Drawing.Color.White;
            this.tbincome.Location = new System.Drawing.Point(351, 242);
            this.tbincome.Name = "tbincome";
            this.tbincome.Size = new System.Drawing.Size(235, 29);
            this.tbincome.TabIndex = 74;
            this.tbincome.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblexpenses
            // 
            this.lblexpenses.AutoSize = true;
            this.lblexpenses.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblexpenses.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblexpenses.Location = new System.Drawing.Point(147, 190);
            this.lblexpenses.Name = "lblexpenses";
            this.lblexpenses.Size = new System.Drawing.Size(178, 25);
            this.lblexpenses.TabIndex = 73;
            this.lblexpenses.Text = "Monthly Expenses:";
            // 
            // tbexp
            // 
            this.tbexp.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbexp.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbexp.ForeColor = System.Drawing.Color.White;
            this.tbexp.Location = new System.Drawing.Point(351, 186);
            this.tbexp.Name = "tbexp";
            this.tbexp.Size = new System.Drawing.Size(235, 29);
            this.tbexp.TabIndex = 72;
            this.tbexp.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblmonth
            // 
            this.lblmonth.AutoSize = true;
            this.lblmonth.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmonth.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblmonth.Location = new System.Drawing.Point(116, 130);
            this.lblmonth.Name = "lblmonth";
            this.lblmonth.Size = new System.Drawing.Size(209, 25);
            this.lblmonth.TabIndex = 71;
            this.lblmonth.Text = "Enter Month Number:";
            // 
            // tbnum
            // 
            this.tbnum.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbnum.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbnum.ForeColor = System.Drawing.Color.White;
            this.tbnum.Location = new System.Drawing.Point(351, 126);
            this.tbnum.Name = "tbnum";
            this.tbnum.Size = new System.Drawing.Size(235, 29);
            this.tbnum.TabIndex = 70;
            this.tbnum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbnum.TextChanged += new System.EventHandler(this.tbgas_TextChanged);
            // 
            // lblstatment
            // 
            this.lblstatment.AutoSize = true;
            this.lblstatment.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblstatment.Location = new System.Drawing.Point(168, 323);
            this.lblstatment.Name = "lblstatment";
            this.lblstatment.Size = new System.Drawing.Size(0, 25);
            this.lblstatment.TabIndex = 76;
            // 
            // ANALYSIS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(839, 522);
            this.ControlBox = false;
            this.Controls.Add(this.lblstatment);
            this.Controls.Add(this.lblincome);
            this.Controls.Add(this.tbincome);
            this.Controls.Add(this.lblexpenses);
            this.Controls.Add(this.tbexp);
            this.Controls.Add(this.lblmonth);
            this.Controls.Add(this.tbnum);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ANALYSIS";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ANALYSIS";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblstatment;
        private System.Windows.Forms.Label lblincome;
        private System.Windows.Forms.TextBox tbincome;
        private System.Windows.Forms.Label lblexpenses;
        private System.Windows.Forms.TextBox tbexp;
        private System.Windows.Forms.Label lblmonth;
        private System.Windows.Forms.TextBox tbnum;
    }
}