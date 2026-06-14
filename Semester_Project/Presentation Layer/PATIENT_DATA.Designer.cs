namespace Semester_Project.Presentation_Layer
{
    partial class PATIENT_DATA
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PATIENT_DATA));
            this.grid1 = new System.Windows.Forms.DataGridView();
            this.patientIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.patientNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ageDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.genderDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.arrivalDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.patientAddressDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cellNumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.referredByDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sampleTypeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pATIENTBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.proj1DataSet = new Semester_Project.Proj1DataSet();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btnreport = new System.Windows.Forms.Button();
            this.btnHOme = new System.Windows.Forms.Button();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.Adminpicture = new System.Windows.Forms.PictureBox();
            this.btnhelp = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnadmin = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.btnaddpatient = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblid = new System.Windows.Forms.Label();
            this.tbdate = new System.Windows.Forms.TextBox();
            this.tbaddress = new System.Windows.Forms.TextBox();
            this.lbladdress = new System.Windows.Forms.Label();
            this.tbsampletype = new System.Windows.Forms.TextBox();
            this.lblsampletype = new System.Windows.Forms.Label();
            this.rbfemale = new System.Windows.Forms.RadioButton();
            this.rbMale = new System.Windows.Forms.RadioButton();
            this.tbrefferby = new System.Windows.Forms.TextBox();
            this.lblreffer = new System.Windows.Forms.Label();
            this.tbcellnumber = new System.Windows.Forms.TextBox();
            this.lblnumber = new System.Windows.Forms.Label();
            this.lbldate = new System.Windows.Forms.Label();
            this.lblgender = new System.Windows.Forms.Label();
            this.tbage = new System.Windows.Forms.TextBox();
            this.lblage = new System.Windows.Forms.Label();
            this.lblname = new System.Windows.Forms.Label();
            this.cbids = new System.Windows.Forms.ComboBox();
            this.btnadd = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnpatienttests = new System.Windows.Forms.Button();
            this.pATIENTTableAdapter = new Semester_Project.Proj1DataSetTableAdapters.PATIENTTableAdapter();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.tbname = new System.Windows.Forms.TextBox();
            this.printDialog1 = new System.Windows.Forms.PrintDialog();
            ((System.ComponentModel.ISupportInitialize)(this.grid1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pATIENTBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.proj1DataSet)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Adminpicture)).BeginInit();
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
            this.patientIdDataGridViewTextBoxColumn,
            this.patientNameDataGridViewTextBoxColumn,
            this.ageDataGridViewTextBoxColumn,
            this.genderDataGridViewTextBoxColumn,
            this.arrivalDateDataGridViewTextBoxColumn,
            this.patientAddressDataGridViewTextBoxColumn,
            this.cellNumberDataGridViewTextBoxColumn,
            this.referredByDataGridViewTextBoxColumn,
            this.sampleTypeDataGridViewTextBoxColumn});
            this.grid1.DataSource = this.pATIENTBindingSource;
            this.grid1.Location = new System.Drawing.Point(437, 113);
            this.grid1.Name = "grid1";
            this.grid1.Size = new System.Drawing.Size(455, 295);
            this.grid1.TabIndex = 22;
            // 
            // patientIdDataGridViewTextBoxColumn
            // 
            this.patientIdDataGridViewTextBoxColumn.DataPropertyName = "Patient_Id";
            this.patientIdDataGridViewTextBoxColumn.HeaderText = "Patient_Id";
            this.patientIdDataGridViewTextBoxColumn.Name = "patientIdDataGridViewTextBoxColumn";
            // 
            // patientNameDataGridViewTextBoxColumn
            // 
            this.patientNameDataGridViewTextBoxColumn.DataPropertyName = "Patient_Name";
            this.patientNameDataGridViewTextBoxColumn.HeaderText = "Patient_Name";
            this.patientNameDataGridViewTextBoxColumn.Name = "patientNameDataGridViewTextBoxColumn";
            // 
            // ageDataGridViewTextBoxColumn
            // 
            this.ageDataGridViewTextBoxColumn.DataPropertyName = "Age";
            this.ageDataGridViewTextBoxColumn.HeaderText = "Age";
            this.ageDataGridViewTextBoxColumn.Name = "ageDataGridViewTextBoxColumn";
            // 
            // genderDataGridViewTextBoxColumn
            // 
            this.genderDataGridViewTextBoxColumn.DataPropertyName = "Gender";
            this.genderDataGridViewTextBoxColumn.HeaderText = "Gender";
            this.genderDataGridViewTextBoxColumn.Name = "genderDataGridViewTextBoxColumn";
            // 
            // arrivalDateDataGridViewTextBoxColumn
            // 
            this.arrivalDateDataGridViewTextBoxColumn.DataPropertyName = "Arrival_Date";
            this.arrivalDateDataGridViewTextBoxColumn.HeaderText = "Arrival_Date";
            this.arrivalDateDataGridViewTextBoxColumn.Name = "arrivalDateDataGridViewTextBoxColumn";
            // 
            // patientAddressDataGridViewTextBoxColumn
            // 
            this.patientAddressDataGridViewTextBoxColumn.DataPropertyName = "Patient_Address";
            this.patientAddressDataGridViewTextBoxColumn.HeaderText = "Patient_Address";
            this.patientAddressDataGridViewTextBoxColumn.Name = "patientAddressDataGridViewTextBoxColumn";
            // 
            // cellNumberDataGridViewTextBoxColumn
            // 
            this.cellNumberDataGridViewTextBoxColumn.DataPropertyName = "Cell_Number";
            this.cellNumberDataGridViewTextBoxColumn.HeaderText = "Cell_Number";
            this.cellNumberDataGridViewTextBoxColumn.Name = "cellNumberDataGridViewTextBoxColumn";
            // 
            // referredByDataGridViewTextBoxColumn
            // 
            this.referredByDataGridViewTextBoxColumn.DataPropertyName = "Referred_By";
            this.referredByDataGridViewTextBoxColumn.HeaderText = "Referred_By";
            this.referredByDataGridViewTextBoxColumn.Name = "referredByDataGridViewTextBoxColumn";
            // 
            // sampleTypeDataGridViewTextBoxColumn
            // 
            this.sampleTypeDataGridViewTextBoxColumn.DataPropertyName = "Sample_Type";
            this.sampleTypeDataGridViewTextBoxColumn.HeaderText = "Sample_Type";
            this.sampleTypeDataGridViewTextBoxColumn.Name = "sampleTypeDataGridViewTextBoxColumn";
            // 
            // pATIENTBindingSource
            // 
            this.pATIENTBindingSource.DataMember = "PATIENT";
            this.pATIENTBindingSource.DataSource = this.proj1DataSet;
            // 
            // proj1DataSet
            // 
            this.proj1DataSet.DataSetName = "Proj1DataSet";
            this.proj1DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // btnupdate
            // 
            this.btnupdate.BackColor = System.Drawing.Color.Indigo;
            this.btnupdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnupdate.Font = new System.Drawing.Font("Impact", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupdate.ForeColor = System.Drawing.Color.White;
            this.btnupdate.Location = new System.Drawing.Point(301, 472);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(109, 41);
            this.btnupdate.TabIndex = 49;
            this.btnupdate.Text = "Update\r\n";
            this.btnupdate.UseVisualStyleBackColor = false;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // btnreport
            // 
            this.btnreport.BackColor = System.Drawing.Color.Indigo;
            this.btnreport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnreport.Font = new System.Drawing.Font("Impact", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnreport.ForeColor = System.Drawing.Color.White;
            this.btnreport.Location = new System.Drawing.Point(790, 431);
            this.btnreport.Name = "btnreport";
            this.btnreport.Size = new System.Drawing.Size(102, 52);
            this.btnreport.TabIndex = 50;
            this.btnreport.Text = "Invoice";
            this.btnreport.UseVisualStyleBackColor = false;
            this.btnreport.Click += new System.EventHandler(this.btnreport_Click);
            // 
            // btnHOme
            // 
            this.btnHOme.BackColor = System.Drawing.Color.Indigo;
            this.btnHOme.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHOme.Font = new System.Drawing.Font("Impact", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHOme.ForeColor = System.Drawing.Color.White;
            this.btnHOme.Location = new System.Drawing.Point(790, 510);
            this.btnHOme.Name = "btnHOme";
            this.btnHOme.Size = new System.Drawing.Size(102, 52);
            this.btnHOme.TabIndex = 51;
            this.btnHOme.Text = "Home";
            this.btnHOme.UseVisualStyleBackColor = false;
            this.btnHOme.Click += new System.EventHandler(this.btnHOme_Click);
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
            this.guna2Button1.Location = new System.Drawing.Point(860, 0);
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
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.guna2Button1);
            this.panel1.Controls.Add(this.lblTitle);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(903, 92);
            this.panel1.TabIndex = 60;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Indigo;
            this.panel2.Controls.Add(this.pictureBox5);
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Controls.Add(this.pictureBox2);
            this.panel2.Controls.Add(this.pictureBox3);
            this.panel2.Controls.Add(this.pictureBox4);
            this.panel2.Controls.Add(this.Adminpicture);
            this.panel2.Controls.Add(this.btnhelp);
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.btnadmin);
            this.panel2.Controls.Add(this.button2);
            this.panel2.Controls.Add(this.btnaddpatient);
            this.panel2.Controls.Add(this.button3);
            this.panel2.Location = new System.Drawing.Point(46, 87);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(173, 477);
            this.panel2.TabIndex = 59;
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.pictureBox5.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox5.BackgroundImage")));
            this.pictureBox5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox5.Location = new System.Drawing.Point(0, 428);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(39, 49);
            this.pictureBox5.TabIndex = 29;
            this.pictureBox5.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(1, 107);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(39, 49);
            this.pictureBox1.TabIndex = 25;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.pictureBox2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox2.BackgroundImage")));
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Location = new System.Drawing.Point(0, 350);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(39, 49);
            this.pictureBox2.TabIndex = 26;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.pictureBox3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox3.BackgroundImage")));
            this.pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox3.Location = new System.Drawing.Point(0, 272);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(39, 49);
            this.pictureBox3.TabIndex = 27;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.pictureBox4.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox4.BackgroundImage")));
            this.pictureBox4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox4.Location = new System.Drawing.Point(0, 189);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(39, 49);
            this.pictureBox4.TabIndex = 28;
            this.pictureBox4.TabStop = false;
            // 
            // Adminpicture
            // 
            this.Adminpicture.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.Adminpicture.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Adminpicture.BackgroundImage")));
            this.Adminpicture.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Adminpicture.Location = new System.Drawing.Point(1, 26);
            this.Adminpicture.Name = "Adminpicture";
            this.Adminpicture.Size = new System.Drawing.Size(39, 49);
            this.Adminpicture.TabIndex = 24;
            this.Adminpicture.TabStop = false;
            // 
            // btnhelp
            // 
            this.btnhelp.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnhelp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnhelp.FlatAppearance.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.btnhelp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnhelp.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnhelp.ForeColor = System.Drawing.Color.White;
            this.btnhelp.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnhelp.Location = new System.Drawing.Point(0, 428);
            this.btnhelp.Name = "btnhelp";
            this.btnhelp.Size = new System.Drawing.Size(173, 49);
            this.btnhelp.TabIndex = 11;
            this.btnhelp.Text = "  About Us";
            this.btnhelp.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.button1.Location = new System.Drawing.Point(1, 107);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(173, 49);
            this.button1.TabIndex = 10;
            this.button1.Text = "             Patient Data";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // btnadmin
            // 
            this.btnadmin.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnadmin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnadmin.FlatAppearance.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.btnadmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnadmin.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnadmin.ForeColor = System.Drawing.Color.White;
            this.btnadmin.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnadmin.Location = new System.Drawing.Point(0, 26);
            this.btnadmin.Name = "btnadmin";
            this.btnadmin.Size = new System.Drawing.Size(173, 49);
            this.btnadmin.TabIndex = 5;
            this.btnadmin.Text = "Admin";
            this.btnadmin.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.button2.Location = new System.Drawing.Point(3, 350);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(173, 49);
            this.button2.TabIndex = 6;
            this.button2.Text = "  Machines";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // btnaddpatient
            // 
            this.btnaddpatient.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnaddpatient.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnaddpatient.FlatAppearance.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.btnaddpatient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnaddpatient.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnaddpatient.ForeColor = System.Drawing.Color.White;
            this.btnaddpatient.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnaddpatient.Location = new System.Drawing.Point(0, 189);
            this.btnaddpatient.Name = "btnaddpatient";
            this.btnaddpatient.Size = new System.Drawing.Size(173, 49);
            this.btnaddpatient.TabIndex = 18;
            this.btnaddpatient.Text = "           New Patient\r\n";
            this.btnaddpatient.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button3.FlatAppearance.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.button3.Location = new System.Drawing.Point(0, 272);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(173, 49);
            this.button3.TabIndex = 17;
            this.button3.Text = "  Test Info";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(181, 21);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(560, 47);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Laboratory Management System";
            // 
            // lblid
            // 
            this.lblid.AutoSize = true;
            this.lblid.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblid.Location = new System.Drawing.Point(27, 113);
            this.lblid.Name = "lblid";
            this.lblid.Size = new System.Drawing.Size(85, 21);
            this.lblid.TabIndex = 80;
            this.lblid.Text = "Patient ID:";
            // 
            // tbdate
            // 
            this.tbdate.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbdate.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbdate.ForeColor = System.Drawing.Color.White;
            this.tbdate.Location = new System.Drawing.Point(128, 245);
            this.tbdate.Name = "tbdate";
            this.tbdate.Size = new System.Drawing.Size(282, 26);
            this.tbdate.TabIndex = 79;
            this.tbdate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbaddress
            // 
            this.tbaddress.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbaddress.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbaddress.ForeColor = System.Drawing.Color.White;
            this.tbaddress.Location = new System.Drawing.Point(128, 431);
            this.tbaddress.Multiline = true;
            this.tbaddress.Name = "tbaddress";
            this.tbaddress.Size = new System.Drawing.Size(282, 26);
            this.tbaddress.TabIndex = 78;
            this.tbaddress.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbaddress.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbaddress_KeyPress);
            // 
            // lbladdress
            // 
            this.lbladdress.AutoSize = true;
            this.lbladdress.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbladdress.Location = new System.Drawing.Point(38, 434);
            this.lbladdress.Name = "lbladdress";
            this.lbladdress.Size = new System.Drawing.Size(74, 21);
            this.lbladdress.TabIndex = 77;
            this.lbladdress.Text = "Address:";
            // 
            // tbsampletype
            // 
            this.tbsampletype.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbsampletype.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbsampletype.ForeColor = System.Drawing.Color.White;
            this.tbsampletype.Location = new System.Drawing.Point(128, 382);
            this.tbsampletype.Name = "tbsampletype";
            this.tbsampletype.Size = new System.Drawing.Size(282, 26);
            this.tbsampletype.TabIndex = 76;
            this.tbsampletype.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblsampletype
            // 
            this.lblsampletype.AutoSize = true;
            this.lblsampletype.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsampletype.Location = new System.Drawing.Point(5, 383);
            this.lblsampletype.Name = "lblsampletype";
            this.lblsampletype.Size = new System.Drawing.Size(107, 21);
            this.lblsampletype.TabIndex = 75;
            this.lblsampletype.Text = "Sample Type:";
            // 
            // rbfemale
            // 
            this.rbfemale.AutoSize = true;
            this.rbfemale.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbfemale.Location = new System.Drawing.Point(318, 207);
            this.rbfemale.Name = "rbfemale";
            this.rbfemale.Size = new System.Drawing.Size(92, 29);
            this.rbfemale.TabIndex = 74;
            this.rbfemale.TabStop = true;
            this.rbfemale.Text = "Female";
            this.rbfemale.UseVisualStyleBackColor = true;
            // 
            // rbMale
            // 
            this.rbMale.AutoSize = true;
            this.rbMale.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbMale.Location = new System.Drawing.Point(128, 207);
            this.rbMale.Name = "rbMale";
            this.rbMale.Size = new System.Drawing.Size(73, 29);
            this.rbMale.TabIndex = 73;
            this.rbMale.TabStop = true;
            this.rbMale.Text = "Male";
            this.rbMale.UseVisualStyleBackColor = true;
            // 
            // tbrefferby
            // 
            this.tbrefferby.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbrefferby.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbrefferby.ForeColor = System.Drawing.Color.White;
            this.tbrefferby.Location = new System.Drawing.Point(128, 336);
            this.tbrefferby.Name = "tbrefferby";
            this.tbrefferby.Size = new System.Drawing.Size(282, 26);
            this.tbrefferby.TabIndex = 72;
            this.tbrefferby.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblreffer
            // 
            this.lblreffer.AutoSize = true;
            this.lblreffer.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblreffer.Location = new System.Drawing.Point(11, 337);
            this.lblreffer.Name = "lblreffer";
            this.lblreffer.Size = new System.Drawing.Size(101, 21);
            this.lblreffer.TabIndex = 71;
            this.lblreffer.Text = "Reffered By:";
            // 
            // tbcellnumber
            // 
            this.tbcellnumber.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbcellnumber.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbcellnumber.ForeColor = System.Drawing.Color.White;
            this.tbcellnumber.Location = new System.Drawing.Point(128, 290);
            this.tbcellnumber.Name = "tbcellnumber";
            this.tbcellnumber.Size = new System.Drawing.Size(282, 26);
            this.tbcellnumber.TabIndex = 70;
            this.tbcellnumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblnumber
            // 
            this.lblnumber.AutoSize = true;
            this.lblnumber.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnumber.Location = new System.Drawing.Point(6, 291);
            this.lblnumber.Name = "lblnumber";
            this.lblnumber.Size = new System.Drawing.Size(106, 21);
            this.lblnumber.TabIndex = 69;
            this.lblnumber.Text = "Cell Number:";
            // 
            // lbldate
            // 
            this.lbldate.AutoSize = true;
            this.lbldate.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldate.Location = new System.Drawing.Point(64, 246);
            this.lbldate.Name = "lbldate";
            this.lbldate.Size = new System.Drawing.Size(48, 21);
            this.lbldate.TabIndex = 68;
            this.lbldate.Text = "Date:";
            // 
            // lblgender
            // 
            this.lblgender.AutoSize = true;
            this.lblgender.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblgender.Location = new System.Drawing.Point(43, 212);
            this.lblgender.Name = "lblgender";
            this.lblgender.Size = new System.Drawing.Size(69, 21);
            this.lblgender.TabIndex = 67;
            this.lblgender.Text = "Gender:";
            // 
            // tbage
            // 
            this.tbage.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbage.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbage.ForeColor = System.Drawing.Color.White;
            this.tbage.Location = new System.Drawing.Point(128, 177);
            this.tbage.Name = "tbage";
            this.tbage.Size = new System.Drawing.Size(282, 26);
            this.tbage.TabIndex = 66;
            this.tbage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblage
            // 
            this.lblage.AutoSize = true;
            this.lblage.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblage.Location = new System.Drawing.Point(68, 178);
            this.lblage.Name = "lblage";
            this.lblage.Size = new System.Drawing.Size(44, 21);
            this.lblage.TabIndex = 65;
            this.lblage.Text = "Age:";
            // 
            // lblname
            // 
            this.lblname.AutoSize = true;
            this.lblname.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblname.Location = new System.Drawing.Point(55, 145);
            this.lblname.Name = "lblname";
            this.lblname.Size = new System.Drawing.Size(57, 21);
            this.lblname.TabIndex = 63;
            this.lblname.Text = "Name:";
            // 
            // cbids
            // 
            this.cbids.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.cbids.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbids.ForeColor = System.Drawing.Color.White;
            this.cbids.FormattingEnabled = true;
            this.cbids.Location = new System.Drawing.Point(128, 110);
            this.cbids.Name = "cbids";
            this.cbids.Size = new System.Drawing.Size(282, 29);
            this.cbids.TabIndex = 81;
            this.cbids.SelectedValueChanged += new System.EventHandler(this.cbids_SelectedValueChanged);
            // 
            // btnadd
            // 
            this.btnadd.BackColor = System.Drawing.Color.Indigo;
            this.btnadd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnadd.Font = new System.Drawing.Font("Impact", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnadd.ForeColor = System.Drawing.Color.White;
            this.btnadd.Location = new System.Drawing.Point(128, 472);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(109, 41);
            this.btnadd.TabIndex = 82;
            this.btnadd.Text = "Add";
            this.btnadd.UseVisualStyleBackColor = false;
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);
            // 
            // btndelete
            // 
            this.btndelete.BackColor = System.Drawing.Color.Red;
            this.btndelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btndelete.Font = new System.Drawing.Font("Impact", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndelete.ForeColor = System.Drawing.Color.White;
            this.btndelete.Location = new System.Drawing.Point(164, 519);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(211, 41);
            this.btndelete.TabIndex = 83;
            this.btndelete.Text = "Delete";
            this.btndelete.UseVisualStyleBackColor = false;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // btnpatienttests
            // 
            this.btnpatienttests.BackColor = System.Drawing.Color.Indigo;
            this.btnpatienttests.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnpatienttests.Font = new System.Drawing.Font("Impact", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnpatienttests.ForeColor = System.Drawing.Color.White;
            this.btnpatienttests.Location = new System.Drawing.Point(437, 431);
            this.btnpatienttests.Name = "btnpatienttests";
            this.btnpatienttests.Size = new System.Drawing.Size(142, 52);
            this.btnpatienttests.TabIndex = 84;
            this.btnpatienttests.Text = "Patient Tests";
            this.btnpatienttests.UseVisualStyleBackColor = false;
            this.btnpatienttests.Click += new System.EventHandler(this.btnpatienttests_Click);
            // 
            // pATIENTTableAdapter
            // 
            this.pATIENTTableAdapter.ClearBeforeFill = true;
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // printPreviewDialog1
            // 
            this.printPreviewDialog1.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.ClientSize = new System.Drawing.Size(400, 300);
            this.printPreviewDialog1.Document = this.printDocument1;
            this.printPreviewDialog1.Enabled = true;
            this.printPreviewDialog1.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialog1.Icon")));
            this.printPreviewDialog1.Name = "printPreviewDialog1";
            this.printPreviewDialog1.Visible = false;
            // 
            // tbname
            // 
            this.tbname.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.tbname.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbname.ForeColor = System.Drawing.Color.White;
            this.tbname.Location = new System.Drawing.Point(128, 144);
            this.tbname.Name = "tbname";
            this.tbname.Size = new System.Drawing.Size(282, 26);
            this.tbname.TabIndex = 64;
            this.tbname.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // printDialog1
            // 
            this.printDialog1.UseEXDialog = true;
            // 
            // PATIENT_DATA
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(904, 574);
            this.Controls.Add(this.btnpatienttests);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.btnadd);
            this.Controls.Add(this.cbids);
            this.Controls.Add(this.lblid);
            this.Controls.Add(this.tbdate);
            this.Controls.Add(this.tbaddress);
            this.Controls.Add(this.lbladdress);
            this.Controls.Add(this.tbsampletype);
            this.Controls.Add(this.lblsampletype);
            this.Controls.Add(this.rbfemale);
            this.Controls.Add(this.rbMale);
            this.Controls.Add(this.tbrefferby);
            this.Controls.Add(this.lblreffer);
            this.Controls.Add(this.tbcellnumber);
            this.Controls.Add(this.lblnumber);
            this.Controls.Add(this.lbldate);
            this.Controls.Add(this.lblgender);
            this.Controls.Add(this.tbage);
            this.Controls.Add(this.lblage);
            this.Controls.Add(this.tbname);
            this.Controls.Add(this.lblname);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnHOme);
            this.Controls.Add(this.btnreport);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.grid1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PATIENT_DATA";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PATIENT_DATA";
            this.Load += new System.EventHandler(this.PATIENT_DATA_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grid1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pATIENTBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.proj1DataSet)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Adminpicture)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView grid1;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btnreport;
        private System.Windows.Forms.Button btnHOme;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox Adminpicture;
        private System.Windows.Forms.Button btnhelp;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnadmin;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnaddpatient;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblid;
        private System.Windows.Forms.TextBox tbdate;
        private System.Windows.Forms.TextBox tbaddress;
        private System.Windows.Forms.Label lbladdress;
        private System.Windows.Forms.TextBox tbsampletype;
        private System.Windows.Forms.Label lblsampletype;
        private System.Windows.Forms.RadioButton rbfemale;
        private System.Windows.Forms.RadioButton rbMale;
        private System.Windows.Forms.TextBox tbrefferby;
        private System.Windows.Forms.Label lblreffer;
        private System.Windows.Forms.TextBox tbcellnumber;
        private System.Windows.Forms.Label lblnumber;
        private System.Windows.Forms.Label lbldate;
        private System.Windows.Forms.Label lblgender;
        private System.Windows.Forms.TextBox tbage;
        private System.Windows.Forms.Label lblage;
        private System.Windows.Forms.Label lblname;
        private System.Windows.Forms.ComboBox cbids;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnadd;
        private System.Windows.Forms.Button btnpatienttests;
        private Proj1DataSet proj1DataSet;
        private System.Windows.Forms.BindingSource pATIENTBindingSource;
        private Proj1DataSetTableAdapters.PATIENTTableAdapter pATIENTTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn patientIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn patientNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ageDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn genderDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn arrivalDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn patientAddressDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cellNumberDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn referredByDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sampleTypeDataGridViewTextBoxColumn;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
        private System.Windows.Forms.TextBox tbname;
        private System.Windows.Forms.PrintDialog printDialog1;
    }
}