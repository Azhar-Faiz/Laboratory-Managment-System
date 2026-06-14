namespace Semester_Project
{
    partial class MACHINES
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
            this.grid1 = new System.Windows.Forms.DataGridView();
            this.machineIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.companyNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.machineNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.warrentyDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.modelDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.priceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.purchasingDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mACHINEBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.proj1DataSet2 = new Semester_Project.Proj1DataSet2();
            this.tbcompany = new System.Windows.Forms.TextBox();
            this.lblcompany = new System.Windows.Forms.Label();
            this.tbname = new System.Windows.Forms.TextBox();
            this.lblname = new System.Windows.Forms.Label();
            this.tbprice = new System.Windows.Forms.TextBox();
            this.lblprice = new System.Windows.Forms.Label();
            this.tbmodel = new System.Windows.Forms.TextBox();
            this.lblmodel = new System.Windows.Forms.Label();
            this.tbwarrenty = new System.Windows.Forms.TextBox();
            this.lblwarrenty = new System.Windows.Forms.Label();
            this.tbdate = new System.Windows.Forms.TextBox();
            this.lbldate = new System.Windows.Forms.Label();
            this.btnadd = new System.Windows.Forms.Button();
            this.btnback = new System.Windows.Forms.Button();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblid = new System.Windows.Forms.Label();
            this.cbid = new System.Windows.Forms.ComboBox();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.proj1DataSet = new Semester_Project.Proj1DataSet();
            this.proj1DataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mACHINETableAdapter = new Semester_Project.Proj1DataSet2TableAdapters.MACHINETableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.grid1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mACHINEBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.proj1DataSet2)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.proj1DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.proj1DataSetBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // grid1
            // 
            this.grid1.AllowUserToAddRows = false;
            this.grid1.AllowUserToDeleteRows = false;
            this.grid1.AutoGenerateColumns = false;
            this.grid1.BackgroundColor = System.Drawing.Color.MediumSlateBlue;
            this.grid1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.machineIdDataGridViewTextBoxColumn,
            this.companyNameDataGridViewTextBoxColumn,
            this.machineNameDataGridViewTextBoxColumn,
            this.warrentyDataGridViewTextBoxColumn,
            this.modelDataGridViewTextBoxColumn,
            this.priceDataGridViewTextBoxColumn,
            this.purchasingDateDataGridViewTextBoxColumn});
            this.grid1.DataSource = this.mACHINEBindingSource;
            this.grid1.Location = new System.Drawing.Point(443, 114);
            this.grid1.Name = "grid1";
            this.grid1.Size = new System.Drawing.Size(404, 329);
            this.grid1.TabIndex = 19;
            // 
            // machineIdDataGridViewTextBoxColumn
            // 
            this.machineIdDataGridViewTextBoxColumn.DataPropertyName = "Machine_Id";
            this.machineIdDataGridViewTextBoxColumn.HeaderText = "Machine_Id";
            this.machineIdDataGridViewTextBoxColumn.Name = "machineIdDataGridViewTextBoxColumn";
            // 
            // companyNameDataGridViewTextBoxColumn
            // 
            this.companyNameDataGridViewTextBoxColumn.DataPropertyName = "Company_Name";
            this.companyNameDataGridViewTextBoxColumn.HeaderText = "Company_Name";
            this.companyNameDataGridViewTextBoxColumn.Name = "companyNameDataGridViewTextBoxColumn";
            // 
            // machineNameDataGridViewTextBoxColumn
            // 
            this.machineNameDataGridViewTextBoxColumn.DataPropertyName = "Machine_Name";
            this.machineNameDataGridViewTextBoxColumn.HeaderText = "Machine_Name";
            this.machineNameDataGridViewTextBoxColumn.Name = "machineNameDataGridViewTextBoxColumn";
            // 
            // warrentyDataGridViewTextBoxColumn
            // 
            this.warrentyDataGridViewTextBoxColumn.DataPropertyName = "Warrenty";
            this.warrentyDataGridViewTextBoxColumn.HeaderText = "Warrenty";
            this.warrentyDataGridViewTextBoxColumn.Name = "warrentyDataGridViewTextBoxColumn";
            // 
            // modelDataGridViewTextBoxColumn
            // 
            this.modelDataGridViewTextBoxColumn.DataPropertyName = "Model";
            this.modelDataGridViewTextBoxColumn.HeaderText = "Model";
            this.modelDataGridViewTextBoxColumn.Name = "modelDataGridViewTextBoxColumn";
            // 
            // priceDataGridViewTextBoxColumn
            // 
            this.priceDataGridViewTextBoxColumn.DataPropertyName = "Price";
            this.priceDataGridViewTextBoxColumn.HeaderText = "Price";
            this.priceDataGridViewTextBoxColumn.Name = "priceDataGridViewTextBoxColumn";
            // 
            // purchasingDateDataGridViewTextBoxColumn
            // 
            this.purchasingDateDataGridViewTextBoxColumn.DataPropertyName = "Purchasing_Date";
            this.purchasingDateDataGridViewTextBoxColumn.HeaderText = "Purchasing_Date";
            this.purchasingDateDataGridViewTextBoxColumn.Name = "purchasingDateDataGridViewTextBoxColumn";
            // 
            // mACHINEBindingSource
            // 
            this.mACHINEBindingSource.DataMember = "MACHINE";
            this.mACHINEBindingSource.DataSource = this.proj1DataSet2;
            // 
            // proj1DataSet2
            // 
            this.proj1DataSet2.DataSetName = "Proj1DataSet2";
            this.proj1DataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tbcompany
            // 
            this.tbcompany.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbcompany.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbcompany.ForeColor = System.Drawing.Color.White;
            this.tbcompany.Location = new System.Drawing.Point(153, 213);
            this.tbcompany.Name = "tbcompany";
            this.tbcompany.Size = new System.Drawing.Size(260, 29);
            this.tbcompany.TabIndex = 24;
            this.tbcompany.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblcompany
            // 
            this.lblcompany.AutoSize = true;
            this.lblcompany.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcompany.Location = new System.Drawing.Point(30, 219);
            this.lblcompany.Name = "lblcompany";
            this.lblcompany.Size = new System.Drawing.Size(88, 20);
            this.lblcompany.TabIndex = 23;
            this.lblcompany.Text = "Company:";
            // 
            // tbname
            // 
            this.tbname.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbname.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbname.ForeColor = System.Drawing.Color.White;
            this.tbname.Location = new System.Drawing.Point(153, 165);
            this.tbname.Name = "tbname";
            this.tbname.Size = new System.Drawing.Size(260, 29);
            this.tbname.TabIndex = 22;
            this.tbname.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblname
            // 
            this.lblname.AutoSize = true;
            this.lblname.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblname.Location = new System.Drawing.Point(30, 171);
            this.lblname.Name = "lblname";
            this.lblname.Size = new System.Drawing.Size(60, 20);
            this.lblname.TabIndex = 21;
            this.lblname.Text = "Name:";
            // 
            // tbprice
            // 
            this.tbprice.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbprice.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbprice.ForeColor = System.Drawing.Color.White;
            this.tbprice.Location = new System.Drawing.Point(153, 311);
            this.tbprice.Name = "tbprice";
            this.tbprice.Size = new System.Drawing.Size(260, 29);
            this.tbprice.TabIndex = 29;
            this.tbprice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblprice
            // 
            this.lblprice.AutoSize = true;
            this.lblprice.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblprice.Location = new System.Drawing.Point(30, 317);
            this.lblprice.Name = "lblprice";
            this.lblprice.Size = new System.Drawing.Size(54, 20);
            this.lblprice.TabIndex = 28;
            this.lblprice.Text = "Price:";
            // 
            // tbmodel
            // 
            this.tbmodel.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbmodel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbmodel.ForeColor = System.Drawing.Color.White;
            this.tbmodel.Location = new System.Drawing.Point(153, 263);
            this.tbmodel.Name = "tbmodel";
            this.tbmodel.Size = new System.Drawing.Size(260, 29);
            this.tbmodel.TabIndex = 27;
            this.tbmodel.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblmodel
            // 
            this.lblmodel.AutoSize = true;
            this.lblmodel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmodel.Location = new System.Drawing.Point(30, 269);
            this.lblmodel.Name = "lblmodel";
            this.lblmodel.Size = new System.Drawing.Size(62, 20);
            this.lblmodel.TabIndex = 26;
            this.lblmodel.Text = "Model:";
            // 
            // tbwarrenty
            // 
            this.tbwarrenty.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbwarrenty.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbwarrenty.ForeColor = System.Drawing.Color.White;
            this.tbwarrenty.Location = new System.Drawing.Point(153, 404);
            this.tbwarrenty.Name = "tbwarrenty";
            this.tbwarrenty.Size = new System.Drawing.Size(260, 29);
            this.tbwarrenty.TabIndex = 33;
            this.tbwarrenty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbwarrenty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbwarrenty_KeyPress);
            // 
            // lblwarrenty
            // 
            this.lblwarrenty.AutoSize = true;
            this.lblwarrenty.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblwarrenty.Location = new System.Drawing.Point(30, 410);
            this.lblwarrenty.Name = "lblwarrenty";
            this.lblwarrenty.Size = new System.Drawing.Size(86, 20);
            this.lblwarrenty.TabIndex = 32;
            this.lblwarrenty.Text = "Warrenty:";
            // 
            // tbdate
            // 
            this.tbdate.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbdate.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbdate.ForeColor = System.Drawing.Color.White;
            this.tbdate.Location = new System.Drawing.Point(153, 356);
            this.tbdate.Name = "tbdate";
            this.tbdate.Size = new System.Drawing.Size(260, 29);
            this.tbdate.TabIndex = 31;
            this.tbdate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbldate
            // 
            this.lbldate.AutoSize = true;
            this.lbldate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldate.Location = new System.Drawing.Point(30, 356);
            this.lbldate.Name = "lbldate";
            this.lbldate.Size = new System.Drawing.Size(98, 40);
            this.lbldate.TabIndex = 30;
            this.lbldate.Text = "Purchasing\r\nDate:";
            // 
            // btnadd
            // 
            this.btnadd.BackColor = System.Drawing.Color.Indigo;
            this.btnadd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnadd.Font = new System.Drawing.Font("Impact", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnadd.ForeColor = System.Drawing.Color.White;
            this.btnadd.Location = new System.Drawing.Point(153, 464);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(113, 43);
            this.btnadd.TabIndex = 34;
            this.btnadd.Text = "Add";
            this.btnadd.UseVisualStyleBackColor = false;
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);
            // 
            // btnback
            // 
            this.btnback.BackColor = System.Drawing.Color.Indigo;
            this.btnback.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnback.Font = new System.Drawing.Font("Impact", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnback.ForeColor = System.Drawing.Color.White;
            this.btnback.Location = new System.Drawing.Point(746, 510);
            this.btnback.Name = "btnback";
            this.btnback.Size = new System.Drawing.Size(101, 43);
            this.btnback.TabIndex = 35;
            this.btnback.Text = "Back";
            this.btnback.UseVisualStyleBackColor = false;
            this.btnback.Click += new System.EventHandler(this.btnhome_Click);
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
            this.guna2Button1.Location = new System.Drawing.Point(815, 0);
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
            this.panel1.Size = new System.Drawing.Size(859, 92);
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
            // lblid
            // 
            this.lblid.AutoSize = true;
            this.lblid.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblid.Location = new System.Drawing.Point(30, 120);
            this.lblid.Name = "lblid";
            this.lblid.Size = new System.Drawing.Size(33, 20);
            this.lblid.TabIndex = 60;
            this.lblid.Text = "ID:";
            // 
            // cbid
            // 
            this.cbid.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.cbid.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbid.ForeColor = System.Drawing.Color.White;
            this.cbid.FormattingEnabled = true;
            this.cbid.Location = new System.Drawing.Point(151, 119);
            this.cbid.Name = "cbid";
            this.cbid.Size = new System.Drawing.Size(260, 29);
            this.cbid.TabIndex = 61;
            this.cbid.SelectedValueChanged += new System.EventHandler(this.cbid_SelectedValueChanged);
            // 
            // btnupdate
            // 
            this.btnupdate.BackColor = System.Drawing.Color.Indigo;
            this.btnupdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnupdate.Font = new System.Drawing.Font("Impact", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupdate.ForeColor = System.Drawing.Color.White;
            this.btnupdate.Location = new System.Drawing.Point(298, 464);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(113, 43);
            this.btnupdate.TabIndex = 62;
            this.btnupdate.Text = "Update";
            this.btnupdate.UseVisualStyleBackColor = false;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // btndelete
            // 
            this.btndelete.BackColor = System.Drawing.Color.Red;
            this.btndelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btndelete.Font = new System.Drawing.Font("Impact", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndelete.ForeColor = System.Drawing.Color.White;
            this.btndelete.Location = new System.Drawing.Point(190, 513);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(202, 43);
            this.btndelete.TabIndex = 63;
            this.btndelete.Text = "Delete";
            this.btndelete.UseVisualStyleBackColor = false;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // proj1DataSet
            // 
            this.proj1DataSet.DataSetName = "Proj1DataSet";
            this.proj1DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // proj1DataSetBindingSource
            // 
            this.proj1DataSetBindingSource.DataSource = this.proj1DataSet;
            this.proj1DataSetBindingSource.Position = 0;
            // 
            // mACHINETableAdapter
            // 
            this.mACHINETableAdapter.ClearBeforeFill = true;
            // 
            // MACHINES
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(859, 565);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.cbid);
            this.Controls.Add(this.lblid);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnback);
            this.Controls.Add(this.btnadd);
            this.Controls.Add(this.tbwarrenty);
            this.Controls.Add(this.lblwarrenty);
            this.Controls.Add(this.tbdate);
            this.Controls.Add(this.lbldate);
            this.Controls.Add(this.tbprice);
            this.Controls.Add(this.lblprice);
            this.Controls.Add(this.tbmodel);
            this.Controls.Add(this.lblmodel);
            this.Controls.Add(this.tbcompany);
            this.Controls.Add(this.lblcompany);
            this.Controls.Add(this.tbname);
            this.Controls.Add(this.lblname);
            this.Controls.Add(this.grid1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MACHINES";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "`";
            this.Load += new System.EventHandler(this.MACHINES_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grid1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mACHINEBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.proj1DataSet2)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.proj1DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.proj1DataSetBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView grid1;
        private System.Windows.Forms.TextBox tbcompany;
        private System.Windows.Forms.Label lblcompany;
        private System.Windows.Forms.TextBox tbname;
        private System.Windows.Forms.Label lblname;
        private System.Windows.Forms.TextBox tbprice;
        private System.Windows.Forms.Label lblprice;
        private System.Windows.Forms.TextBox tbmodel;
        private System.Windows.Forms.Label lblmodel;
        private System.Windows.Forms.TextBox tbwarrenty;
        private System.Windows.Forms.Label lblwarrenty;
        private System.Windows.Forms.TextBox tbdate;
        private System.Windows.Forms.Label lbldate;
        private System.Windows.Forms.Button btnadd;
        private System.Windows.Forms.Button btnback;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.ComboBox cbid;
        private System.Windows.Forms.Label lblid;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.BindingSource proj1DataSetBindingSource;
        private Proj1DataSet proj1DataSet;
        private Proj1DataSet2 proj1DataSet2;
        private System.Windows.Forms.BindingSource mACHINEBindingSource;
        private Proj1DataSet2TableAdapters.MACHINETableAdapter mACHINETableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn machineIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn companyNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn machineNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn warrentyDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn modelDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn priceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn purchasingDateDataGridViewTextBoxColumn;
    }
}