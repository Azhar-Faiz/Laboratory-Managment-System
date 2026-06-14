namespace Semester_Project.Presentation_Layer
{
    partial class EXPENDITURES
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
            this.btnHOme = new System.Windows.Forms.Button();
            this.btnanalysis = new System.Windows.Forms.Button();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lbldate = new System.Windows.Forms.Label();
            this.lblelec = new System.Windows.Forms.Label();
            this.tbelect = new System.Windows.Forms.TextBox();
            this.lblgass = new System.Windows.Forms.Label();
            this.tbgas = new System.Windows.Forms.TextBox();
            this.lblwater = new System.Windows.Forms.Label();
            this.tbwater = new System.Windows.Forms.TextBox();
            this.lblmachine = new System.Windows.Forms.Label();
            this.tbmachine = new System.Windows.Forms.TextBox();
            this.btnadd = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.lbltotal = new System.Windows.Forms.Label();
            this.tbtotal = new System.Windows.Forms.TextBox();
            this.grid1 = new System.Windows.Forms.DataGridView();
            this.expDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.electricityBillDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gasBillDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.waterBillDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.machineExpDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.eXPENDITUREBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.proj1DataSet3 = new Semester_Project.Proj1DataSet3();
            this.cbdate = new System.Windows.Forms.ComboBox();
            this.btnclear = new System.Windows.Forms.Button();
            this.eXPENDITURETableAdapter = new Semester_Project.Proj1DataSet3TableAdapters.EXPENDITURETableAdapter();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.eXPENDITUREBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.proj1DataSet3)).BeginInit();
            this.SuspendLayout();
            // 
            // btnHOme
            // 
            this.btnHOme.BackColor = System.Drawing.Color.Indigo;
            this.btnHOme.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHOme.FlatAppearance.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.btnHOme.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHOme.Font = new System.Drawing.Font("Impact", 14.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHOme.ForeColor = System.Drawing.Color.White;
            this.btnHOme.Location = new System.Drawing.Point(743, 449);
            this.btnHOme.Name = "btnHOme";
            this.btnHOme.Size = new System.Drawing.Size(102, 38);
            this.btnHOme.TabIndex = 56;
            this.btnHOme.Text = "Back";
            this.btnHOme.UseVisualStyleBackColor = false;
            this.btnHOme.Click += new System.EventHandler(this.btnHOme_Click);
            // 
            // btnanalysis
            // 
            this.btnanalysis.BackColor = System.Drawing.Color.Indigo;
            this.btnanalysis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnanalysis.FlatAppearance.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.btnanalysis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnanalysis.Font = new System.Drawing.Font("Impact", 14.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnanalysis.ForeColor = System.Drawing.Color.White;
            this.btnanalysis.Location = new System.Drawing.Point(462, 449);
            this.btnanalysis.Name = "btnanalysis";
            this.btnanalysis.Size = new System.Drawing.Size(102, 38);
            this.btnanalysis.TabIndex = 54;
            this.btnanalysis.Text = "Analysis";
            this.btnanalysis.UseVisualStyleBackColor = false;
            this.btnanalysis.Click += new System.EventHandler(this.btnanalysis_Click);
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
            this.guna2Button1.Location = new System.Drawing.Point(818, 0);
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
            this.panel1.Size = new System.Drawing.Size(863, 92);
            this.panel1.TabIndex = 59;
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
            // lbldate
            // 
            this.lbldate.AutoSize = true;
            this.lbldate.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldate.ForeColor = System.Drawing.Color.Indigo;
            this.lbldate.Location = new System.Drawing.Point(92, 112);
            this.lbldate.Name = "lbldate";
            this.lbldate.Size = new System.Drawing.Size(64, 25);
            this.lbldate.TabIndex = 61;
            this.lbldate.Text = "DATE:";
            // 
            // lblelec
            // 
            this.lblelec.AutoSize = true;
            this.lblelec.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblelec.ForeColor = System.Drawing.Color.Indigo;
            this.lblelec.Location = new System.Drawing.Point(32, 154);
            this.lblelec.Name = "lblelec";
            this.lblelec.Size = new System.Drawing.Size(124, 50);
            this.lblelec.TabIndex = 63;
            this.lblelec.Text = "ELECTRICITY\r\nBILL:";
            // 
            // tbelect
            // 
            this.tbelect.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbelect.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbelect.ForeColor = System.Drawing.Color.White;
            this.tbelect.Location = new System.Drawing.Point(170, 157);
            this.tbelect.Name = "tbelect";
            this.tbelect.Size = new System.Drawing.Size(260, 29);
            this.tbelect.TabIndex = 62;
            this.tbelect.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblgass
            // 
            this.lblgass.AutoSize = true;
            this.lblgass.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblgass.ForeColor = System.Drawing.Color.Indigo;
            this.lblgass.Location = new System.Drawing.Point(58, 217);
            this.lblgass.Name = "lblgass";
            this.lblgass.Size = new System.Drawing.Size(98, 25);
            this.lblgass.TabIndex = 65;
            this.lblgass.Text = "GAS BILL:";
            // 
            // tbgas
            // 
            this.tbgas.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbgas.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbgas.ForeColor = System.Drawing.Color.White;
            this.tbgas.Location = new System.Drawing.Point(170, 217);
            this.tbgas.Name = "tbgas";
            this.tbgas.Size = new System.Drawing.Size(260, 29);
            this.tbgas.TabIndex = 64;
            this.tbgas.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblwater
            // 
            this.lblwater.AutoSize = true;
            this.lblwater.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblwater.ForeColor = System.Drawing.Color.Indigo;
            this.lblwater.Location = new System.Drawing.Point(33, 277);
            this.lblwater.Name = "lblwater";
            this.lblwater.Size = new System.Drawing.Size(123, 25);
            this.lblwater.TabIndex = 67;
            this.lblwater.Text = "WATER BILL:";
            // 
            // tbwater
            // 
            this.tbwater.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbwater.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbwater.ForeColor = System.Drawing.Color.White;
            this.tbwater.Location = new System.Drawing.Point(170, 277);
            this.tbwater.Name = "tbwater";
            this.tbwater.Size = new System.Drawing.Size(260, 29);
            this.tbwater.TabIndex = 66;
            this.tbwater.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblmachine
            // 
            this.lblmachine.AutoSize = true;
            this.lblmachine.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmachine.ForeColor = System.Drawing.Color.Indigo;
            this.lblmachine.Location = new System.Drawing.Point(11, 333);
            this.lblmachine.Name = "lblmachine";
            this.lblmachine.Size = new System.Drawing.Size(145, 25);
            this.lblmachine.TabIndex = 69;
            this.lblmachine.Text = "MACHINE EXP:";
            // 
            // tbmachine
            // 
            this.tbmachine.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbmachine.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbmachine.ForeColor = System.Drawing.Color.White;
            this.tbmachine.Location = new System.Drawing.Point(170, 333);
            this.tbmachine.Name = "tbmachine";
            this.tbmachine.Size = new System.Drawing.Size(260, 29);
            this.tbmachine.TabIndex = 68;
            this.tbmachine.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnadd
            // 
            this.btnadd.BackColor = System.Drawing.Color.Indigo;
            this.btnadd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnadd.FlatAppearance.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.btnadd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnadd.Font = new System.Drawing.Font("Impact", 14.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnadd.ForeColor = System.Drawing.Color.White;
            this.btnadd.Location = new System.Drawing.Point(170, 449);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(100, 38);
            this.btnadd.TabIndex = 70;
            this.btnadd.Text = "Add";
            this.btnadd.UseVisualStyleBackColor = false;
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);
            // 
            // btnupdate
            // 
            this.btnupdate.BackColor = System.Drawing.Color.Indigo;
            this.btnupdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnupdate.FlatAppearance.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.btnupdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnupdate.Font = new System.Drawing.Font("Impact", 14.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupdate.ForeColor = System.Drawing.Color.White;
            this.btnupdate.Location = new System.Drawing.Point(326, 449);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(104, 38);
            this.btnupdate.TabIndex = 71;
            this.btnupdate.Text = "Update";
            this.btnupdate.UseVisualStyleBackColor = false;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Red;
            this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button3.FlatAppearance.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Impact", 14.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(224, 507);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(156, 38);
            this.button3.TabIndex = 72;
            this.button3.Text = "Delete";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // lbltotal
            // 
            this.lbltotal.AutoSize = true;
            this.lbltotal.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotal.ForeColor = System.Drawing.Color.Indigo;
            this.lbltotal.Location = new System.Drawing.Point(83, 389);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(73, 25);
            this.lbltotal.TabIndex = 74;
            this.lbltotal.Text = "TOTAL:";
            // 
            // tbtotal
            // 
            this.tbtotal.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbtotal.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbtotal.ForeColor = System.Drawing.Color.White;
            this.tbtotal.Location = new System.Drawing.Point(170, 389);
            this.tbtotal.Name = "tbtotal";
            this.tbtotal.Size = new System.Drawing.Size(260, 29);
            this.tbtotal.TabIndex = 73;
            this.tbtotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbtotal.Click += new System.EventHandler(this.tbtotal_Click);
            // 
            // grid1
            // 
            this.grid1.AllowUserToAddRows = false;
            this.grid1.AllowUserToDeleteRows = false;
            this.grid1.AutoGenerateColumns = false;
            this.grid1.BackgroundColor = System.Drawing.Color.MediumSlateBlue;
            this.grid1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.expDateDataGridViewTextBoxColumn,
            this.electricityBillDataGridViewTextBoxColumn,
            this.gasBillDataGridViewTextBoxColumn,
            this.waterBillDataGridViewTextBoxColumn,
            this.machineExpDataGridViewTextBoxColumn,
            this.totalDataGridViewTextBoxColumn});
            this.grid1.DataSource = this.eXPENDITUREBindingSource;
            this.grid1.GridColor = System.Drawing.Color.MediumSlateBlue;
            this.grid1.Location = new System.Drawing.Point(449, 112);
            this.grid1.Name = "grid1";
            this.grid1.Size = new System.Drawing.Size(395, 311);
            this.grid1.TabIndex = 75;
            // 
            // expDateDataGridViewTextBoxColumn
            // 
            this.expDateDataGridViewTextBoxColumn.DataPropertyName = "Exp_Date";
            this.expDateDataGridViewTextBoxColumn.HeaderText = "Exp_Date";
            this.expDateDataGridViewTextBoxColumn.Name = "expDateDataGridViewTextBoxColumn";
            // 
            // electricityBillDataGridViewTextBoxColumn
            // 
            this.electricityBillDataGridViewTextBoxColumn.DataPropertyName = "Electricity_Bill";
            this.electricityBillDataGridViewTextBoxColumn.HeaderText = "Electricity_Bill";
            this.electricityBillDataGridViewTextBoxColumn.Name = "electricityBillDataGridViewTextBoxColumn";
            // 
            // gasBillDataGridViewTextBoxColumn
            // 
            this.gasBillDataGridViewTextBoxColumn.DataPropertyName = "Gas_Bill";
            this.gasBillDataGridViewTextBoxColumn.HeaderText = "Gas_Bill";
            this.gasBillDataGridViewTextBoxColumn.Name = "gasBillDataGridViewTextBoxColumn";
            // 
            // waterBillDataGridViewTextBoxColumn
            // 
            this.waterBillDataGridViewTextBoxColumn.DataPropertyName = "Water_Bill";
            this.waterBillDataGridViewTextBoxColumn.HeaderText = "Water_Bill";
            this.waterBillDataGridViewTextBoxColumn.Name = "waterBillDataGridViewTextBoxColumn";
            // 
            // machineExpDataGridViewTextBoxColumn
            // 
            this.machineExpDataGridViewTextBoxColumn.DataPropertyName = "Machine_Exp";
            this.machineExpDataGridViewTextBoxColumn.HeaderText = "Machine_Exp";
            this.machineExpDataGridViewTextBoxColumn.Name = "machineExpDataGridViewTextBoxColumn";
            // 
            // totalDataGridViewTextBoxColumn
            // 
            this.totalDataGridViewTextBoxColumn.DataPropertyName = "Total";
            this.totalDataGridViewTextBoxColumn.HeaderText = "Total";
            this.totalDataGridViewTextBoxColumn.Name = "totalDataGridViewTextBoxColumn";
            // 
            // eXPENDITUREBindingSource
            // 
            this.eXPENDITUREBindingSource.DataMember = "EXPENDITURE";
            this.eXPENDITUREBindingSource.DataSource = this.proj1DataSet3;
            // 
            // proj1DataSet3
            // 
            this.proj1DataSet3.DataSetName = "Proj1DataSet3";
            this.proj1DataSet3.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // cbdate
            // 
            this.cbdate.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.cbdate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbdate.ForeColor = System.Drawing.Color.White;
            this.cbdate.FormattingEnabled = true;
            this.cbdate.Location = new System.Drawing.Point(170, 112);
            this.cbdate.Name = "cbdate";
            this.cbdate.Size = new System.Drawing.Size(260, 29);
            this.cbdate.TabIndex = 76;
            this.cbdate.SelectedValueChanged += new System.EventHandler(this.cbdate_SelectedValueChanged);
            // 
            // btnclear
            // 
            this.btnclear.BackColor = System.Drawing.Color.Indigo;
            this.btnclear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnclear.FlatAppearance.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.btnclear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnclear.Font = new System.Drawing.Font("Impact", 14.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclear.ForeColor = System.Drawing.Color.White;
            this.btnclear.Location = new System.Drawing.Point(563, 507);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(211, 38);
            this.btnclear.TabIndex = 77;
            this.btnclear.Text = "Erase Record";
            this.btnclear.UseVisualStyleBackColor = false;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // eXPENDITURETableAdapter
            // 
            this.eXPENDITURETableAdapter.ClearBeforeFill = true;
            // 
            // EXPENDITURES
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(857, 557);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.cbdate);
            this.Controls.Add(this.grid1);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.tbtotal);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.btnadd);
            this.Controls.Add(this.lblmachine);
            this.Controls.Add(this.tbmachine);
            this.Controls.Add(this.lblwater);
            this.Controls.Add(this.tbwater);
            this.Controls.Add(this.lblgass);
            this.Controls.Add(this.tbgas);
            this.Controls.Add(this.lblelec);
            this.Controls.Add(this.tbelect);
            this.Controls.Add(this.lbldate);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnHOme);
            this.Controls.Add(this.btnanalysis);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "EXPENDITURES";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EXPENDITURES";
            this.Load += new System.EventHandler(this.EXPENDITURES_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.eXPENDITUREBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.proj1DataSet3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnHOme;
        private System.Windows.Forms.Button btnanalysis;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lbldate;
        private System.Windows.Forms.Label lblelec;
        private System.Windows.Forms.TextBox tbelect;
        private System.Windows.Forms.Label lblgass;
        private System.Windows.Forms.TextBox tbgas;
        private System.Windows.Forms.Label lblwater;
        private System.Windows.Forms.TextBox tbwater;
        private System.Windows.Forms.Label lblmachine;
        private System.Windows.Forms.TextBox tbmachine;
        private System.Windows.Forms.Button btnadd;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.TextBox tbtotal;
        private System.Windows.Forms.DataGridView grid1;
        private System.Windows.Forms.ComboBox cbdate;
        private System.Windows.Forms.Button btnclear;
        private Proj1DataSet3 proj1DataSet3;
        private System.Windows.Forms.BindingSource eXPENDITUREBindingSource;
        private Proj1DataSet3TableAdapters.EXPENDITURETableAdapter eXPENDITURETableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn expDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn electricityBillDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn gasBillDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn waterBillDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn machineExpDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalDataGridViewTextBoxColumn;
    }
}