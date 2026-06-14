namespace Semester_Project
{
    partial class TESTS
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
            this.testNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.testPriceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tESTBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.proj1DataSet1 = new Semester_Project.Proj1DataSet1();
            this.pATIENTBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.proj1DataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.proj1DataSet = new Semester_Project.Proj1DataSet();
            this.btnhome = new System.Windows.Forms.Button();
            this.btnaddtest = new System.Windows.Forms.Button();
            this.btnupdateTest = new System.Windows.Forms.Button();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btndelete = new System.Windows.Forms.Button();
            this.tbprice = new System.Windows.Forms.TextBox();
            this.lblprice = new System.Windows.Forms.Label();
            this.lblname = new System.Windows.Forms.Label();
            this.cbname = new System.Windows.Forms.ComboBox();
            this.pATIENTTableAdapter = new Semester_Project.Proj1DataSetTableAdapters.PATIENTTableAdapter();
            this.tESTTableAdapter = new Semester_Project.Proj1DataSet1TableAdapters.TESTTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.grid1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tESTBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.proj1DataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pATIENTBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.proj1DataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.proj1DataSet)).BeginInit();
            this.panel1.SuspendLayout();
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
            this.testNameDataGridViewTextBoxColumn,
            this.testPriceDataGridViewTextBoxColumn});
            this.grid1.DataSource = this.tESTBindingSource;
            this.grid1.Location = new System.Drawing.Point(454, 98);
            this.grid1.Name = "grid1";
            this.grid1.Size = new System.Drawing.Size(393, 314);
            this.grid1.TabIndex = 19;
            // 
            // testNameDataGridViewTextBoxColumn
            // 
            this.testNameDataGridViewTextBoxColumn.DataPropertyName = "Test_Name";
            this.testNameDataGridViewTextBoxColumn.HeaderText = "Test_Name";
            this.testNameDataGridViewTextBoxColumn.Name = "testNameDataGridViewTextBoxColumn";
            // 
            // testPriceDataGridViewTextBoxColumn
            // 
            this.testPriceDataGridViewTextBoxColumn.DataPropertyName = "Test_Price";
            this.testPriceDataGridViewTextBoxColumn.HeaderText = "Test_Price";
            this.testPriceDataGridViewTextBoxColumn.Name = "testPriceDataGridViewTextBoxColumn";
            // 
            // tESTBindingSource
            // 
            this.tESTBindingSource.DataMember = "TEST";
            this.tESTBindingSource.DataSource = this.proj1DataSet1;
            // 
            // proj1DataSet1
            // 
            this.proj1DataSet1.DataSetName = "Proj1DataSet1";
            this.proj1DataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // pATIENTBindingSource
            // 
            this.pATIENTBindingSource.DataMember = "PATIENT";
            this.pATIENTBindingSource.DataSource = this.proj1DataSetBindingSource;
            // 
            // proj1DataSetBindingSource
            // 
            this.proj1DataSetBindingSource.DataSource = this.proj1DataSet;
            this.proj1DataSetBindingSource.Position = 0;
            // 
            // proj1DataSet
            // 
            this.proj1DataSet.DataSetName = "Proj1DataSet";
            this.proj1DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // btnhome
            // 
            this.btnhome.BackColor = System.Drawing.Color.Indigo;
            this.btnhome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnhome.Font = new System.Drawing.Font("Impact", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnhome.ForeColor = System.Drawing.Color.White;
            this.btnhome.Location = new System.Drawing.Point(738, 507);
            this.btnhome.Name = "btnhome";
            this.btnhome.Size = new System.Drawing.Size(109, 41);
            this.btnhome.TabIndex = 21;
            this.btnhome.Text = "Home";
            this.btnhome.UseVisualStyleBackColor = false;
            this.btnhome.Click += new System.EventHandler(this.btnhome_Click);
            // 
            // btnaddtest
            // 
            this.btnaddtest.BackColor = System.Drawing.Color.Indigo;
            this.btnaddtest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnaddtest.Font = new System.Drawing.Font("Impact", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnaddtest.ForeColor = System.Drawing.Color.White;
            this.btnaddtest.Location = new System.Drawing.Point(97, 300);
            this.btnaddtest.Name = "btnaddtest";
            this.btnaddtest.Size = new System.Drawing.Size(109, 41);
            this.btnaddtest.TabIndex = 22;
            this.btnaddtest.Text = "Add";
            this.btnaddtest.UseVisualStyleBackColor = false;
            this.btnaddtest.Click += new System.EventHandler(this.btnaddtest_Click);
            // 
            // btnupdateTest
            // 
            this.btnupdateTest.BackColor = System.Drawing.Color.Indigo;
            this.btnupdateTest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnupdateTest.Font = new System.Drawing.Font("Impact", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupdateTest.ForeColor = System.Drawing.Color.White;
            this.btnupdateTest.Location = new System.Drawing.Point(303, 300);
            this.btnupdateTest.Name = "btnupdateTest";
            this.btnupdateTest.Size = new System.Drawing.Size(109, 41);
            this.btnupdateTest.TabIndex = 23;
            this.btnupdateTest.Text = "Update";
            this.btnupdateTest.UseVisualStyleBackColor = false;
            this.btnupdateTest.Click += new System.EventHandler(this.btnupdateTest_Click);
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
            this.guna2Button1.Location = new System.Drawing.Point(815, 1);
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
            this.panel1.Size = new System.Drawing.Size(860, 92);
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
            // btndelete
            // 
            this.btndelete.BackColor = System.Drawing.Color.Red;
            this.btndelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btndelete.Font = new System.Drawing.Font("Impact", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndelete.ForeColor = System.Drawing.Color.White;
            this.btndelete.Location = new System.Drawing.Point(153, 365);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(202, 41);
            this.btndelete.TabIndex = 60;
            this.btndelete.Text = "Delete";
            this.btndelete.UseVisualStyleBackColor = false;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // tbprice
            // 
            this.tbprice.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbprice.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbprice.ForeColor = System.Drawing.Color.White;
            this.tbprice.Location = new System.Drawing.Point(97, 193);
            this.tbprice.Name = "tbprice";
            this.tbprice.Size = new System.Drawing.Size(315, 29);
            this.tbprice.TabIndex = 64;
            this.tbprice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbprice_KeyPress);
            // 
            // lblprice
            // 
            this.lblprice.AutoSize = true;
            this.lblprice.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblprice.Location = new System.Drawing.Point(27, 195);
            this.lblprice.Name = "lblprice";
            this.lblprice.Size = new System.Drawing.Size(54, 20);
            this.lblprice.TabIndex = 63;
            this.lblprice.Text = "Price:";
            // 
            // lblname
            // 
            this.lblname.AutoSize = true;
            this.lblname.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblname.Location = new System.Drawing.Point(21, 147);
            this.lblname.Name = "lblname";
            this.lblname.Size = new System.Drawing.Size(60, 20);
            this.lblname.TabIndex = 61;
            this.lblname.Text = "Name:";
            // 
            // cbname
            // 
            this.cbname.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.cbname.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbname.ForeColor = System.Drawing.Color.White;
            this.cbname.FormattingEnabled = true;
            this.cbname.Location = new System.Drawing.Point(97, 147);
            this.cbname.Name = "cbname";
            this.cbname.Size = new System.Drawing.Size(315, 29);
            this.cbname.TabIndex = 65;
            this.cbname.SelectedValueChanged += new System.EventHandler(this.cbname_SelectedValueChanged);
            // 
            // pATIENTTableAdapter
            // 
            this.pATIENTTableAdapter.ClearBeforeFill = true;
            // 
            // tESTTableAdapter
            // 
            this.tESTTableAdapter.ClearBeforeFill = true;
            // 
            // TESTS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(859, 560);
            this.Controls.Add(this.cbname);
            this.Controls.Add(this.tbprice);
            this.Controls.Add(this.lblprice);
            this.Controls.Add(this.lblname);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnupdateTest);
            this.Controls.Add(this.btnaddtest);
            this.Controls.Add(this.btnhome);
            this.Controls.Add(this.grid1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "TESTS";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TESTS";
            this.Load += new System.EventHandler(this.TESTS_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grid1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tESTBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.proj1DataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pATIENTBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.proj1DataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.proj1DataSet)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView grid1;
        private System.Windows.Forms.Button btnhome;
        private System.Windows.Forms.Button btnaddtest;
        private System.Windows.Forms.Button btnupdateTest;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.ComboBox cbname;
        private System.Windows.Forms.TextBox tbprice;
        private System.Windows.Forms.Label lblprice;
        private System.Windows.Forms.Label lblname;
        private System.Windows.Forms.BindingSource proj1DataSetBindingSource;
        private Proj1DataSet proj1DataSet;
        private System.Windows.Forms.BindingSource pATIENTBindingSource;
        private Proj1DataSetTableAdapters.PATIENTTableAdapter pATIENTTableAdapter;
        private Proj1DataSet1 proj1DataSet1;
        private System.Windows.Forms.BindingSource tESTBindingSource;
        private Proj1DataSet1TableAdapters.TESTTableAdapter tESTTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn testNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn testPriceDataGridViewTextBoxColumn;
    }
}