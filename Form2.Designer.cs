namespace WindowsFormsApplication2
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.btnReg = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblReg = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lblFname = new System.Windows.Forms.Label();
            this.LblLname = new System.Windows.Forms.Label();
            this.lblDob = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.txtFname = new System.Windows.Forms.TextBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.txtLname = new System.Windows.Forms.TextBox();
            this.radioMale = new System.Windows.Forms.RadioButton();
            this.radioFemale = new System.Windows.Forms.RadioButton();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblMobile = new System.Windows.Forms.Label();
            this.lblHome = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtMobile = new System.Windows.Forms.TextBox();
            this.txthome = new System.Windows.Forms.TextBox();
            this.lblParent = new System.Windows.Forms.Label();
            this.lblNic = new System.Windows.Forms.Label();
            this.lblContact = new System.Windows.Forms.Label();
            this.txtParent = new System.Windows.Forms.TextBox();
            this.txtNic = new System.Windows.Forms.TextBox();
            this.txtContacct = new System.Windows.Forms.TextBox();
            this.gbStudent = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.gbParent = new System.Windows.Forms.GroupBox();
            this.gbContact = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.linkLogout = new System.Windows.Forms.LinkLabel();
            this.linkExit = new System.Windows.Forms.LinkLabel();
            this.gbStudent.SuspendLayout();
            this.gbParent.SuspendLayout();
            this.gbContact.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnReg
            // 
            this.btnReg.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnReg.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReg.Font = new System.Drawing.Font("Segoe Marker", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReg.Location = new System.Drawing.Point(8, 574);
            this.btnReg.Name = "btnReg";
            this.btnReg.Size = new System.Drawing.Size(92, 31);
            this.btnReg.TabIndex = 2;
            this.btnReg.Text = "Register";
            this.btnReg.UseVisualStyleBackColor = false;
            this.btnReg.Click += new System.EventHandler(this.btnReg_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe Marker", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(106, 574);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(80, 31);
            this.btnUpdate.TabIndex = 3;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Goldenrod;
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.Font = new System.Drawing.Font("Segoe Marker", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.Black;
            this.btnClear.Location = new System.Drawing.Point(334, 578);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 30);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Goldenrod;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.Font = new System.Drawing.Font("Segoe Marker", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.Black;
            this.btnDelete.Location = new System.Drawing.Point(415, 578);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 30);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // lblReg
            // 
            this.lblReg.AutoSize = true;
            this.lblReg.ForeColor = System.Drawing.Color.White;
            this.lblReg.Location = new System.Drawing.Point(65, 22);
            this.lblReg.Name = "lblReg";
            this.lblReg.Size = new System.Drawing.Size(69, 27);
            this.lblReg.TabIndex = 7;
            this.lblReg.Text = "Reg No :";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(135, 19);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(111, 35);
            this.comboBox1.TabIndex = 8;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(29, 143);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Basic Details";
            // 
            // lblFname
            // 
            this.lblFname.AutoSize = true;
            this.lblFname.ForeColor = System.Drawing.Color.White;
            this.lblFname.Location = new System.Drawing.Point(6, 36);
            this.lblFname.Name = "lblFname";
            this.lblFname.Size = new System.Drawing.Size(90, 27);
            this.lblFname.TabIndex = 10;
            this.lblFname.Text = "First Name :";
            // 
            // LblLname
            // 
            this.LblLname.AutoSize = true;
            this.LblLname.ForeColor = System.Drawing.Color.White;
            this.LblLname.Location = new System.Drawing.Point(6, 72);
            this.LblLname.Name = "LblLname";
            this.LblLname.Size = new System.Drawing.Size(89, 27);
            this.LblLname.TabIndex = 11;
            this.LblLname.Text = "Last Name :";
            this.LblLname.Click += new System.EventHandler(this.label6_Click);
            // 
            // lblDob
            // 
            this.lblDob.AutoSize = true;
            this.lblDob.BackColor = System.Drawing.Color.Transparent;
            this.lblDob.ForeColor = System.Drawing.Color.White;
            this.lblDob.Location = new System.Drawing.Point(1, 106);
            this.lblDob.Name = "lblDob";
            this.lblDob.Size = new System.Drawing.Size(106, 27);
            this.lblDob.TabIndex = 12;
            this.lblDob.Text = "Date Of Birth :";
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.ForeColor = System.Drawing.Color.White;
            this.lblGender.Location = new System.Drawing.Point(4, 137);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(67, 27);
            this.lblGender.TabIndex = 13;
            this.lblGender.Text = "Gender :";
            // 
            // txtFname
            // 
            this.txtFname.Location = new System.Drawing.Point(108, 27);
            this.txtFname.Name = "txtFname";
            this.txtFname.Size = new System.Drawing.Size(344, 35);
            this.txtFname.TabIndex = 14;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(108, 100);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(152, 35);
            this.dateTimePicker1.TabIndex = 15;
            this.dateTimePicker1.Value = new System.DateTime(2025, 8, 9, 0, 0, 0, 0);
            // 
            // txtLname
            // 
            this.txtLname.Location = new System.Drawing.Point(108, 64);
            this.txtLname.Name = "txtLname";
            this.txtLname.Size = new System.Drawing.Size(344, 35);
            this.txtLname.TabIndex = 16;
            // 
            // radioMale
            // 
            this.radioMale.AutoSize = true;
            this.radioMale.ForeColor = System.Drawing.Color.White;
            this.radioMale.Location = new System.Drawing.Point(114, 135);
            this.radioMale.Name = "radioMale";
            this.radioMale.Size = new System.Drawing.Size(63, 31);
            this.radioMale.TabIndex = 17;
            this.radioMale.TabStop = true;
            this.radioMale.Text = "Male";
            this.radioMale.UseVisualStyleBackColor = true;
            this.radioMale.CheckedChanged += new System.EventHandler(this.radioMale_CheckedChanged);
            // 
            // radioFemale
            // 
            this.radioFemale.AutoSize = true;
            this.radioFemale.ForeColor = System.Drawing.Color.White;
            this.radioFemale.Location = new System.Drawing.Point(183, 135);
            this.radioFemale.Name = "radioFemale";
            this.radioFemale.Size = new System.Drawing.Size(78, 31);
            this.radioFemale.TabIndex = 18;
            this.radioFemale.TabStop = true;
            this.radioFemale.Text = "Female";
            this.radioFemale.UseVisualStyleBackColor = true;
            this.radioFemale.CheckedChanged += new System.EventHandler(this.radioFemale_CheckedChanged);
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.ForeColor = System.Drawing.Color.White;
            this.lblAddress.Location = new System.Drawing.Point(0, 44);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(76, 27);
            this.lblAddress.TabIndex = 20;
            this.lblAddress.Text = "Address : ";
            this.lblAddress.Click += new System.EventHandler(this.label10_Click);
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.ForeColor = System.Drawing.Color.White;
            this.lblEmail.Location = new System.Drawing.Point(2, 90);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(56, 27);
            this.lblEmail.TabIndex = 21;
            this.lblEmail.Text = "Email :";
            // 
            // lblMobile
            // 
            this.lblMobile.AutoSize = true;
            this.lblMobile.Font = new System.Drawing.Font("Myanmar Text", 11.25F);
            this.lblMobile.ForeColor = System.Drawing.Color.White;
            this.lblMobile.Location = new System.Drawing.Point(-2, 134);
            this.lblMobile.Name = "lblMobile";
            this.lblMobile.Size = new System.Drawing.Size(111, 27);
            this.lblMobile.TabIndex = 22;
            this.lblMobile.Text = "Mobile Phone :";
            // 
            // lblHome
            // 
            this.lblHome.AutoSize = true;
            this.lblHome.Font = new System.Drawing.Font("Myanmar Text", 11.25F);
            this.lblHome.ForeColor = System.Drawing.Color.White;
            this.lblHome.Location = new System.Drawing.Point(225, 133);
            this.lblHome.Name = "lblHome";
            this.lblHome.Size = new System.Drawing.Size(105, 27);
            this.lblHome.TabIndex = 23;
            this.lblHome.Text = "Home Phone :";
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(108, 41);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(344, 35);
            this.txtAddress.TabIndex = 24;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(108, 82);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(344, 35);
            this.txtEmail.TabIndex = 25;
            this.txtEmail.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // txtMobile
            // 
            this.txtMobile.Location = new System.Drawing.Point(109, 125);
            this.txtMobile.Name = "txtMobile";
            this.txtMobile.Size = new System.Drawing.Size(111, 35);
            this.txtMobile.TabIndex = 26;
            this.txtMobile.TextChanged += new System.EventHandler(this.txtMobile_TextChanged);
            // 
            // txthome
            // 
            this.txthome.Location = new System.Drawing.Point(336, 126);
            this.txthome.Name = "txthome";
            this.txthome.Size = new System.Drawing.Size(116, 35);
            this.txthome.TabIndex = 27;
            this.txthome.TextChanged += new System.EventHandler(this.txthome_TextChanged);
            // 
            // lblParent
            // 
            this.lblParent.AutoSize = true;
            this.lblParent.ForeColor = System.Drawing.Color.White;
            this.lblParent.Location = new System.Drawing.Point(0, 36);
            this.lblParent.Name = "lblParent";
            this.lblParent.Size = new System.Drawing.Size(105, 27);
            this.lblParent.TabIndex = 29;
            this.lblParent.Text = "Parent Name :";
            // 
            // lblNic
            // 
            this.lblNic.AutoSize = true;
            this.lblNic.ForeColor = System.Drawing.Color.White;
            this.lblNic.Location = new System.Drawing.Point(-1, 75);
            this.lblNic.Name = "lblNic";
            this.lblNic.Size = new System.Drawing.Size(43, 27);
            this.lblNic.TabIndex = 30;
            this.lblNic.Text = "NIC :";
            // 
            // lblContact
            // 
            this.lblContact.AutoSize = true;
            this.lblContact.ForeColor = System.Drawing.Color.White;
            this.lblContact.Location = new System.Drawing.Point(-4, 117);
            this.lblContact.Name = "lblContact";
            this.lblContact.Size = new System.Drawing.Size(128, 27);
            this.lblContact.TabIndex = 31;
            this.lblContact.Text = "Contact Number :";
            // 
            // txtParent
            // 
            this.txtParent.Location = new System.Drawing.Point(119, 33);
            this.txtParent.Name = "txtParent";
            this.txtParent.Size = new System.Drawing.Size(331, 35);
            this.txtParent.TabIndex = 32;
            // 
            // txtNic
            // 
            this.txtNic.Location = new System.Drawing.Point(119, 73);
            this.txtNic.Name = "txtNic";
            this.txtNic.Size = new System.Drawing.Size(331, 35);
            this.txtNic.TabIndex = 33;
            // 
            // txtContacct
            // 
            this.txtContacct.Location = new System.Drawing.Point(119, 113);
            this.txtContacct.Name = "txtContacct";
            this.txtContacct.Size = new System.Drawing.Size(331, 35);
            this.txtContacct.TabIndex = 34;
            // 
            // gbStudent
            // 
            this.gbStudent.BackColor = System.Drawing.Color.Transparent;
            this.gbStudent.Controls.Add(this.button1);
            this.gbStudent.Controls.Add(this.gbParent);
            this.gbStudent.Controls.Add(this.gbContact);
            this.gbStudent.Controls.Add(this.groupBox2);
            this.gbStudent.Controls.Add(this.btnDelete);
            this.gbStudent.Controls.Add(this.btnReg);
            this.gbStudent.Controls.Add(this.btnUpdate);
            this.gbStudent.Controls.Add(this.comboBox1);
            this.gbStudent.Controls.Add(this.btnClear);
            this.gbStudent.Controls.Add(this.lblReg);
            this.gbStudent.Font = new System.Drawing.Font("Myanmar Text", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbStudent.ForeColor = System.Drawing.Color.Black;
            this.gbStudent.Location = new System.Drawing.Point(22, 91);
            this.gbStudent.Name = "gbStudent";
            this.gbStudent.Size = new System.Drawing.Size(496, 614);
            this.gbStudent.TabIndex = 35;
            this.gbStudent.TabStop = false;
            this.gbStudent.Text = "Student Registration";
            this.gbStudent.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(306, 22);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 34);
            this.button1.TabIndex = 38;
            this.button1.Text = "Search";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // gbParent
            // 
            this.gbParent.Controls.Add(this.lblParent);
            this.gbParent.Controls.Add(this.txtParent);
            this.gbParent.Controls.Add(this.lblNic);
            this.gbParent.Controls.Add(this.txtNic);
            this.gbParent.Controls.Add(this.txtContacct);
            this.gbParent.Controls.Add(this.lblContact);
            this.gbParent.ForeColor = System.Drawing.Color.Black;
            this.gbParent.Location = new System.Drawing.Point(10, 399);
            this.gbParent.Name = "gbParent";
            this.gbParent.Size = new System.Drawing.Size(468, 156);
            this.gbParent.TabIndex = 37;
            this.gbParent.TabStop = false;
            this.gbParent.Text = "Parent Details";
            // 
            // gbContact
            // 
            this.gbContact.Controls.Add(this.lblAddress);
            this.gbContact.Controls.Add(this.txtAddress);
            this.gbContact.Controls.Add(this.lblEmail);
            this.gbContact.Controls.Add(this.txtEmail);
            this.gbContact.Controls.Add(this.lblMobile);
            this.gbContact.Controls.Add(this.txtMobile);
            this.gbContact.Controls.Add(this.lblHome);
            this.gbContact.Controls.Add(this.txthome);
            this.gbContact.ForeColor = System.Drawing.Color.Black;
            this.gbContact.Location = new System.Drawing.Point(10, 226);
            this.gbContact.Name = "gbContact";
            this.gbContact.Size = new System.Drawing.Size(468, 167);
            this.gbContact.TabIndex = 36;
            this.gbContact.TabStop = false;
            this.gbContact.Text = "Contact Details";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtFname);
            this.groupBox2.Controls.Add(this.lblFname);
            this.groupBox2.Controls.Add(this.LblLname);
            this.groupBox2.Controls.Add(this.txtLname);
            this.groupBox2.Controls.Add(this.lblDob);
            this.groupBox2.Controls.Add(this.dateTimePicker1);
            this.groupBox2.Controls.Add(this.lblGender);
            this.groupBox2.Controls.Add(this.radioMale);
            this.groupBox2.Controls.Add(this.radioFemale);
            this.groupBox2.ForeColor = System.Drawing.Color.Black;
            this.groupBox2.Location = new System.Drawing.Point(10, 52);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(468, 168);
            this.groupBox2.TabIndex = 35;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Basic Dtails";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(106, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(321, 85);
            this.pictureBox1.TabIndex = 38;
            this.pictureBox1.TabStop = false;
            // 
            // linkLogout
            // 
            this.linkLogout.AutoSize = true;
            this.linkLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.linkLogout.Font = new System.Drawing.Font("Segoe Marker", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLogout.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
            this.linkLogout.Location = new System.Drawing.Point(0, 0);
            this.linkLogout.Name = "linkLogout";
            this.linkLogout.Size = new System.Drawing.Size(60, 22);
            this.linkLogout.TabIndex = 0;
            this.linkLogout.TabStop = true;
            this.linkLogout.Text = "LogOut";
            this.linkLogout.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // linkExit
            // 
            this.linkExit.AutoSize = true;
            this.linkExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.linkExit.Font = new System.Drawing.Font("Segoe Marker", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkExit.ForeColor = System.Drawing.Color.Red;
            this.linkExit.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
            this.linkExit.LinkColor = System.Drawing.Color.Red;
            this.linkExit.Location = new System.Drawing.Point(496, 715);
            this.linkExit.Name = "linkExit";
            this.linkExit.Size = new System.Drawing.Size(34, 22);
            this.linkExit.TabIndex = 39;
            this.linkExit.TabStop = true;
            this.linkExit.Text = "Exit";
            this.linkExit.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkExit_LinkClicked);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(530, 737);
            this.Controls.Add(this.linkExit);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.gbStudent);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.linkLogout);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form2";
            this.Text = "Student Registration - Skills International";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.gbStudent.ResumeLayout(false);
            this.gbStudent.PerformLayout();
            this.gbParent.ResumeLayout(false);
            this.gbParent.PerformLayout();
            this.gbContact.ResumeLayout(false);
            this.gbContact.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnReg;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblReg;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblFname;
        private System.Windows.Forms.Label LblLname;
        private System.Windows.Forms.Label lblDob;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.TextBox txtFname;
        private System.Windows.Forms.TextBox txtLname;
        private System.Windows.Forms.RadioButton radioMale;
        private System.Windows.Forms.RadioButton radioFemale;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblMobile;
        private System.Windows.Forms.Label lblHome;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtMobile;
        private System.Windows.Forms.TextBox txthome;
        private System.Windows.Forms.Label lblParent;
        private System.Windows.Forms.Label lblNic;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.TextBox txtParent;
        private System.Windows.Forms.TextBox txtNic;
        private System.Windows.Forms.TextBox txtContacct;
        private System.Windows.Forms.GroupBox gbStudent;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox gbContact;
        private System.Windows.Forms.GroupBox gbParent;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.LinkLabel linkLogout;
        private System.Windows.Forms.LinkLabel linkExit;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Button button1;
    }
}