namespace HospitalPRAC.UI.AdminPatient
{
    partial class AdmitPatient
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
            panel1 = new Panel();
            btnAdmitPatient = new Button();
            label1 = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnEdit = new Button();
            btnCancel = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            panel2 = new Panel();
            txtMemberID = new TextBox();
            label28 = new Label();
            txtInsuranceCompany = new TextBox();
            label27 = new Label();
            cmbPayerType = new ComboBox();
            label24 = new Label();
            lblAge = new Label();
            txtMI = new TextBox();
            txtLastName = new TextBox();
            txtHeight = new TextBox();
            label23 = new Label();
            txtSuffix = new TextBox();
            label22 = new Label();
            label21 = new Label();
            label20 = new Label();
            label19 = new Label();
            txtWeight = new TextBox();
            label18 = new Label();
            label6 = new Label();
            dtpDOB = new DateTimePicker();
            txtContactNumber = new TextBox();
            txtAddress = new TextBox();
            cmbCivilStatus = new ComboBox();
            cmbSex = new ComboBox();
            label17 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label5 = new Label();
            txtFirstName = new TextBox();
            label4 = new Label();
            label2 = new Label();
            panel3 = new Panel();
            label14 = new Label();
            cmbNurse = new ComboBox();
            label38 = new Label();
            label37 = new Label();
            cmbRoom = new ComboBox();
            cmbAttending = new ComboBox();
            cmbResident = new ComboBox();
            label36 = new Label();
            cmbBed = new ComboBox();
            label35 = new Label();
            cmbRoomType = new ComboBox();
            label34 = new Label();
            label33 = new Label();
            cmbPriority = new ComboBox();
            label26 = new Label();
            cmbAdmissionType = new ComboBox();
            label25 = new Label();
            txtChiefComplaint = new TextBox();
            cmbWard = new ComboBox();
            label15 = new Label();
            label29 = new Label();
            txtCompanionRelationship = new TextBox();
            txtCompanionContact = new TextBox();
            txtCompanionName = new TextBox();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label3 = new Label();
            txtAdmittingDiagnosis = new TextBox();
            label32 = new Label();
            dtpAdmissionDate = new DateTimePicker();
            label30 = new Label();
            label31 = new Label();
            dgvPatients = new DataGridView();
            panel4 = new Panel();
            btnMedications = new Button();
            btnServices = new Button();
            btnDischarge = new Button();
            btnDiagnosis = new Button();
            btnLogout = new Button();
            panel5 = new Panel();
            label16 = new Label();
            panel6 = new Panel();
            btnRoom = new Button();
            btnPatient = new Button();
            button1 = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).BeginInit();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveBorder;
            panel1.Controls.Add(btnAdmitPatient);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(115, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1257, 70);
            panel1.TabIndex = 0;
            // 
            // btnAdmitPatient
            // 
            btnAdmitPatient.BackColor = Color.Lime;
            btnAdmitPatient.FlatStyle = FlatStyle.Flat;
            btnAdmitPatient.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdmitPatient.Location = new Point(1108, 16);
            btnAdmitPatient.Name = "btnAdmitPatient";
            btnAdmitPatient.Size = new Size(118, 33);
            btnAdmitPatient.TabIndex = 12;
            btnAdmitPatient.Text = "Admit Patient";
            btnAdmitPatient.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(28, 16);
            label1.Name = "label1";
            label1.Size = new Size(94, 32);
            label1.TabIndex = 0;
            label1.Text = "Patient";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(159, 90);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(363, 23);
            txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(548, 84);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(118, 33);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(128, 255, 128);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEdit.Location = new Point(809, 84);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(118, 33);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = SystemColors.ActiveBorder;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(942, 84);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(118, 33);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(128, 255, 128);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(1078, 84);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(118, 33);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(255, 128, 128);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(1223, 84);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(118, 33);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(txtMemberID);
            panel2.Controls.Add(label28);
            panel2.Controls.Add(txtInsuranceCompany);
            panel2.Controls.Add(label27);
            panel2.Controls.Add(cmbPayerType);
            panel2.Controls.Add(label24);
            panel2.Controls.Add(lblAge);
            panel2.Controls.Add(txtMI);
            panel2.Controls.Add(txtLastName);
            panel2.Controls.Add(txtHeight);
            panel2.Controls.Add(label23);
            panel2.Controls.Add(txtSuffix);
            panel2.Controls.Add(label22);
            panel2.Controls.Add(label21);
            panel2.Controls.Add(label20);
            panel2.Controls.Add(label19);
            panel2.Controls.Add(txtWeight);
            panel2.Controls.Add(label18);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(dtpDOB);
            panel2.Controls.Add(txtContactNumber);
            panel2.Controls.Add(txtAddress);
            panel2.Controls.Add(cmbCivilStatus);
            panel2.Controls.Add(cmbSex);
            panel2.Controls.Add(label17);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(txtFirstName);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(159, 327);
            panel2.Name = "panel2";
            panel2.Size = new Size(729, 334);
            panel2.TabIndex = 8;
            // 
            // txtMemberID
            // 
            txtMemberID.Location = new Point(534, 287);
            txtMemberID.Name = "txtMemberID";
            txtMemberID.Size = new Size(95, 23);
            txtMemberID.TabIndex = 56;
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label28.Location = new Point(451, 288);
            label28.Name = "label28";
            label28.Size = new Size(77, 17);
            label28.TabIndex = 55;
            label28.Text = "Member ID:";
            // 
            // txtInsuranceCompany
            // 
            txtInsuranceCompany.Location = new Point(332, 287);
            txtInsuranceCompany.Name = "txtInsuranceCompany";
            txtInsuranceCompany.Size = new Size(113, 23);
            txtInsuranceCompany.TabIndex = 54;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label27.Location = new Point(201, 287);
            label27.Name = "label27";
            label27.Size = new Size(125, 17);
            label27.TabIndex = 53;
            label27.Text = "Insurance Company:";
            // 
            // cmbPayerType
            // 
            cmbPayerType.FormattingEnabled = true;
            cmbPayerType.Items.AddRange(new object[] { "Male", "Female" });
            cmbPayerType.Location = new Point(92, 285);
            cmbPayerType.Name = "cmbPayerType";
            cmbPayerType.Size = new Size(103, 23);
            cmbPayerType.TabIndex = 52;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label24.Location = new Point(12, 286);
            label24.Name = "label24";
            label24.Size = new Size(74, 17);
            label24.TabIndex = 51;
            label24.Text = "Payer Type:";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAge.Location = new Point(333, 75);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(14, 16);
            lblAge.TabIndex = 50;
            lblAge.Text = "0";
            // 
            // txtMI
            // 
            txtMI.Location = new Point(578, 36);
            txtMI.Name = "txtMI";
            txtMI.Size = new Size(139, 23);
            txtMI.TabIndex = 49;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(96, 34);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(142, 23);
            txtLastName.TabIndex = 48;
            // 
            // txtHeight
            // 
            txtHeight.Location = new Point(128, 249);
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(142, 23);
            txtHeight.TabIndex = 47;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label23.Location = new Point(481, 36);
            label23.Name = "label23";
            label23.Size = new Size(91, 17);
            label23.TabIndex = 46;
            label23.Text = "Middle Name:";
            // 
            // txtSuffix
            // 
            txtSuffix.Location = new Point(529, 70);
            txtSuffix.Name = "txtSuffix";
            txtSuffix.Size = new Size(35, 23);
            txtSuffix.TabIndex = 45;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label22.Location = new Point(481, 73);
            label22.Name = "label22";
            label22.Size = new Size(42, 17);
            label22.TabIndex = 43;
            label22.Text = "Suffix:";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label21.Location = new Point(17, 35);
            label21.Name = "label21";
            label21.Size = new Size(73, 17);
            label21.TabIndex = 42;
            label21.Text = "Last Name:";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label20.Location = new Point(276, 250);
            label20.Name = "label20";
            label20.Size = new Size(25, 17);
            label20.TabIndex = 41;
            label20.Text = "cm";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label19.Location = new Point(276, 221);
            label19.Name = "label19";
            label19.Size = new Size(22, 17);
            label19.TabIndex = 40;
            label19.Text = "kg";
            // 
            // txtWeight
            // 
            txtWeight.Location = new Point(128, 220);
            txtWeight.Name = "txtWeight";
            txtWeight.Size = new Size(142, 23);
            txtWeight.TabIndex = 38;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label18.Location = new Point(73, 250);
            label18.Name = "label18";
            label18.Size = new Size(49, 17);
            label18.TabIndex = 37;
            label18.Text = "Height:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(71, 221);
            label6.Name = "label6";
            label6.Size = new Size(51, 17);
            label6.TabIndex = 36;
            label6.Text = "Weight:";
            // 
            // dtpDOB
            // 
            dtpDOB.CustomFormat = "yyyy-MM-dd";
            dtpDOB.Format = DateTimePickerFormat.Short;
            dtpDOB.Location = new Point(102, 70);
            dtpDOB.Name = "dtpDOB";
            dtpDOB.Size = new Size(185, 23);
            dtpDOB.TabIndex = 32;
            // 
            // txtContactNumber
            // 
            txtContactNumber.Location = new Point(128, 191);
            txtContactNumber.Name = "txtContactNumber";
            txtContactNumber.Size = new Size(142, 23);
            txtContactNumber.TabIndex = 35;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(102, 162);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(392, 23);
            txtAddress.TabIndex = 34;
            // 
            // cmbCivilStatus
            // 
            cmbCivilStatus.FormattingEnabled = true;
            cmbCivilStatus.Items.AddRange(new object[] { "Single", "", "Married", "", "Widowed", "", "Separated", "", "Annulled", "", "Divorced" });
            cmbCivilStatus.Location = new Point(102, 133);
            cmbCivilStatus.Name = "cmbCivilStatus";
            cmbCivilStatus.Size = new Size(142, 23);
            cmbCivilStatus.TabIndex = 33;
            // 
            // cmbSex
            // 
            cmbSex.FormattingEnabled = true;
            cmbSex.Items.AddRange(new object[] { "Male", "Female" });
            cmbSex.Location = new Point(102, 104);
            cmbSex.Name = "cmbSex";
            cmbSex.Size = new Size(142, 23);
            cmbSex.TabIndex = 32;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label17.Location = new Point(62, 105);
            label17.Name = "label17";
            label17.Size = new Size(31, 17);
            label17.TabIndex = 24;
            label17.Text = "Sex:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(293, 74);
            label10.Name = "label10";
            label10.Size = new Size(34, 16);
            label10.TabIndex = 22;
            label10.Text = "Age:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(17, 192);
            label9.Name = "label9";
            label9.Size = new Size(107, 17);
            label9.TabIndex = 21;
            label9.Text = "Contact Number:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(34, 163);
            label8.Name = "label8";
            label8.Size = new Size(59, 17);
            label8.TabIndex = 20;
            label8.Text = "Address:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(20, 134);
            label7.Name = "label7";
            label7.Size = new Size(73, 17);
            label7.TabIndex = 19;
            label7.Text = "Civil Status:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(12, 73);
            label5.Name = "label5";
            label5.Size = new Size(84, 17);
            label5.TabIndex = 11;
            label5.Text = "Date of Birth:";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(333, 35);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(142, 23);
            txtFirstName.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(253, 35);
            label4.Name = "label4";
            label4.Size = new Size(74, 17);
            label4.TabIndex = 2;
            label4.Text = "First Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(4, 4);
            label2.Name = "label2";
            label2.Size = new Size(201, 25);
            label2.TabIndex = 1;
            label2.Text = "Personal Information";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(label14);
            panel3.Controls.Add(cmbNurse);
            panel3.Controls.Add(label38);
            panel3.Controls.Add(label37);
            panel3.Controls.Add(cmbRoom);
            panel3.Controls.Add(cmbAttending);
            panel3.Controls.Add(cmbResident);
            panel3.Controls.Add(label36);
            panel3.Controls.Add(cmbBed);
            panel3.Controls.Add(label35);
            panel3.Controls.Add(cmbRoomType);
            panel3.Controls.Add(label34);
            panel3.Controls.Add(label33);
            panel3.Controls.Add(cmbPriority);
            panel3.Controls.Add(label26);
            panel3.Controls.Add(cmbAdmissionType);
            panel3.Controls.Add(label25);
            panel3.Controls.Add(txtChiefComplaint);
            panel3.Controls.Add(cmbWard);
            panel3.Controls.Add(label15);
            panel3.Controls.Add(label29);
            panel3.Controls.Add(txtCompanionRelationship);
            panel3.Controls.Add(txtCompanionContact);
            panel3.Controls.Add(txtCompanionName);
            panel3.Controls.Add(label13);
            panel3.Controls.Add(label12);
            panel3.Controls.Add(label11);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(txtAdmittingDiagnosis);
            panel3.Controls.Add(label32);
            panel3.Controls.Add(dtpAdmissionDate);
            panel3.Controls.Add(label30);
            panel3.Controls.Add(label31);
            panel3.Location = new Point(903, 136);
            panel3.Name = "panel3";
            panel3.Size = new Size(438, 525);
            panel3.TabIndex = 9;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.Location = new Point(32, 403);
            label14.Name = "label14";
            label14.Size = new Size(76, 16);
            label14.TabIndex = 55;
            label14.Text = "Room Type:";
            // 
            // cmbNurse
            // 
            cmbNurse.FormattingEnabled = true;
            cmbNurse.Location = new Point(114, 430);
            cmbNurse.Name = "cmbNurse";
            cmbNurse.Size = new Size(303, 23);
            cmbNurse.TabIndex = 54;
            // 
            // label38
            // 
            label38.AutoSize = true;
            label38.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label38.Location = new Point(15, 490);
            label38.Name = "label38";
            label38.Size = new Size(127, 16);
            label38.TabIndex = 53;
            label38.Text = "Attending Physician:";
            // 
            // label37
            // 
            label37.AutoSize = true;
            label37.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label37.Location = new Point(15, 461);
            label37.Name = "label37";
            label37.Size = new Size(104, 16);
            label37.TabIndex = 52;
            label37.Text = "Resident/Doctor:";
            // 
            // cmbRoom
            // 
            cmbRoom.FormattingEnabled = true;
            cmbRoom.Location = new Point(304, 399);
            cmbRoom.Name = "cmbRoom";
            cmbRoom.Size = new Size(113, 23);
            cmbRoom.TabIndex = 51;
            // 
            // cmbAttending
            // 
            cmbAttending.FormattingEnabled = true;
            cmbAttending.Location = new Point(148, 488);
            cmbAttending.Name = "cmbAttending";
            cmbAttending.Size = new Size(269, 23);
            cmbAttending.TabIndex = 50;
            // 
            // cmbResident
            // 
            cmbResident.FormattingEnabled = true;
            cmbResident.Location = new Point(125, 459);
            cmbResident.Name = "cmbResident";
            cmbResident.Size = new Size(292, 23);
            cmbResident.TabIndex = 49;
            // 
            // label36
            // 
            label36.AutoSize = true;
            label36.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label36.Location = new Point(63, 432);
            label36.Name = "label36";
            label36.Size = new Size(45, 16);
            label36.TabIndex = 48;
            label36.Text = "Nurse:";
            // 
            // cmbBed
            // 
            cmbBed.FormattingEnabled = true;
            cmbBed.Location = new Point(304, 370);
            cmbBed.Name = "cmbBed";
            cmbBed.Size = new Size(113, 23);
            cmbBed.TabIndex = 47;
            // 
            // label35
            // 
            label35.AutoSize = true;
            label35.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label35.Location = new Point(253, 401);
            label35.Name = "label35";
            label35.Size = new Size(45, 16);
            label35.TabIndex = 46;
            label35.Text = "Room:";
            // 
            // cmbRoomType
            // 
            cmbRoomType.FormattingEnabled = true;
            cmbRoomType.Location = new Point(114, 401);
            cmbRoomType.Name = "cmbRoomType";
            cmbRoomType.Size = new Size(133, 23);
            cmbRoomType.TabIndex = 45;
            // 
            // label34
            // 
            label34.AutoSize = true;
            label34.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label34.Location = new Point(264, 372);
            label34.Name = "label34";
            label34.Size = new Size(34, 16);
            label34.TabIndex = 44;
            label34.Text = "Bed:";
            // 
            // label33
            // 
            label33.AutoSize = true;
            label33.Font = new Font("Arial Narrow", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label33.Location = new Point(15, 341);
            label33.Name = "label33";
            label33.Size = new Size(110, 23);
            label33.TabIndex = 43;
            label33.Text = "Assignments";
            // 
            // cmbPriority
            // 
            cmbPriority.FormattingEnabled = true;
            cmbPriority.Items.AddRange(new object[] { "Single", "", "Married", "", "Widowed", "", "Separated", "", "Annulled", "", "Divorced" });
            cmbPriority.Location = new Point(181, 307);
            cmbPriority.Name = "cmbPriority";
            cmbPriority.Size = new Size(236, 23);
            cmbPriority.TabIndex = 42;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label26.Location = new Point(89, 309);
            label26.Name = "label26";
            label26.Size = new Size(85, 16);
            label26.TabIndex = 41;
            label26.Text = "Priority Level:";
            // 
            // cmbAdmissionType
            // 
            cmbAdmissionType.FormattingEnabled = true;
            cmbAdmissionType.Items.AddRange(new object[] { "Single", "", "Married", "", "Widowed", "", "Separated", "", "Annulled", "", "Divorced" });
            cmbAdmissionType.Location = new Point(181, 278);
            cmbAdmissionType.Name = "cmbAdmissionType";
            cmbAdmissionType.Size = new Size(236, 23);
            cmbAdmissionType.TabIndex = 40;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label25.Location = new Point(56, 280);
            label25.Name = "label25";
            label25.Size = new Size(119, 16);
            label25.TabIndex = 39;
            label25.Text = "Type Of Admission:";
            // 
            // txtChiefComplaint
            // 
            txtChiefComplaint.Location = new Point(181, 249);
            txtChiefComplaint.Name = "txtChiefComplaint";
            txtChiefComplaint.Size = new Size(236, 23);
            txtChiefComplaint.TabIndex = 38;
            // 
            // cmbWard
            // 
            cmbWard.FormattingEnabled = true;
            cmbWard.Location = new Point(114, 370);
            cmbWard.Name = "cmbWard";
            cmbWard.Size = new Size(133, 23);
            cmbWard.TabIndex = 24;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.Location = new Point(72, 251);
            label15.Name = "label15";
            label15.Size = new Size(102, 16);
            label15.TabIndex = 37;
            label15.Text = "Chief Complaint:";
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label29.Location = new Point(39, 372);
            label29.Name = "label29";
            label29.Size = new Size(69, 16);
            label29.TabIndex = 26;
            label29.Text = "Ward/Unit:";
            // 
            // txtCompanionRelationship
            // 
            txtCompanionRelationship.Location = new Point(181, 79);
            txtCompanionRelationship.Name = "txtCompanionRelationship";
            txtCompanionRelationship.Size = new Size(236, 23);
            txtCompanionRelationship.TabIndex = 29;
            // 
            // txtCompanionContact
            // 
            txtCompanionContact.Location = new Point(181, 106);
            txtCompanionContact.Name = "txtCompanionContact";
            txtCompanionContact.Size = new Size(236, 23);
            txtCompanionContact.TabIndex = 28;
            // 
            // txtCompanionName
            // 
            txtCompanionName.Location = new Point(181, 50);
            txtCompanionName.Name = "txtCompanionName";
            txtCompanionName.Size = new Size(236, 23);
            txtCompanionName.TabIndex = 27;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(67, 110);
            label13.Name = "label13";
            label13.Size = new Size(107, 17);
            label13.TabIndex = 26;
            label13.Text = "Contact Number:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(32, 81);
            label12.Name = "label12";
            label12.Size = new Size(142, 17);
            label12.TabIndex = 25;
            label12.Text = "Relationship to patient:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(105, 52);
            label11.Name = "label11";
            label11.Size = new Size(69, 17);
            label11.TabIndex = 24;
            label11.Text = "Full Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(15, 14);
            label3.Name = "label3";
            label3.Size = new Size(221, 25);
            label3.TabIndex = 2;
            label3.Text = "Accompanaying Person";
            // 
            // txtAdmittingDiagnosis
            // 
            txtAdmittingDiagnosis.Location = new Point(181, 196);
            txtAdmittingDiagnosis.Multiline = true;
            txtAdmittingDiagnosis.Name = "txtAdmittingDiagnosis";
            txtAdmittingDiagnosis.Size = new Size(236, 47);
            txtAdmittingDiagnosis.TabIndex = 24;
            // 
            // label32
            // 
            label32.AutoSize = true;
            label32.Font = new Font("Arial Narrow", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label32.Location = new Point(11, 140);
            label32.Name = "label32";
            label32.Size = new Size(146, 23);
            label32.TabIndex = 2;
            label32.Text = "Admission Details";
            // 
            // dtpAdmissionDate
            // 
            dtpAdmissionDate.CustomFormat = "MMM dd, yyyy hh:mm tt";
            dtpAdmissionDate.Format = DateTimePickerFormat.Custom;
            dtpAdmissionDate.Location = new Point(181, 167);
            dtpAdmissionDate.Name = "dtpAdmissionDate";
            dtpAdmissionDate.Size = new Size(236, 23);
            dtpAdmissionDate.TabIndex = 29;
            // 
            // label30
            // 
            label30.AutoSize = true;
            label30.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label30.Location = new Point(47, 198);
            label30.Name = "label30";
            label30.Size = new Size(127, 16);
            label30.TabIndex = 25;
            label30.Text = "Admitting Diagnosis:";
            // 
            // label31
            // 
            label31.AutoSize = true;
            label31.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label31.Location = new Point(15, 172);
            label31.Name = "label31";
            label31.Size = new Size(160, 16);
            label31.TabIndex = 24;
            label31.Text = "Admission Date and Time:";
            // 
            // dgvPatients
            // 
            dgvPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPatients.Location = new Point(160, 136);
            dgvPatients.Name = "dgvPatients";
            dgvPatients.Size = new Size(728, 172);
            dgvPatients.TabIndex = 12;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(0, 0, 64);
            panel4.Controls.Add(btnMedications);
            panel4.Controls.Add(btnServices);
            panel4.Controls.Add(btnDischarge);
            panel4.Controls.Add(btnDiagnosis);
            panel4.Controls.Add(btnLogout);
            panel4.Controls.Add(panel5);
            panel4.Controls.Add(panel6);
            panel4.Controls.Add(btnRoom);
            panel4.Controls.Add(btnPatient);
            panel4.Controls.Add(button1);
            panel4.Location = new Point(0, -1);
            panel4.Name = "panel4";
            panel4.Size = new Size(116, 759);
            panel4.TabIndex = 13;
            // 
            // btnMedications
            // 
            btnMedications.BackColor = Color.FromArgb(0, 0, 64);
            btnMedications.FlatStyle = FlatStyle.Popup;
            btnMedications.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMedications.ForeColor = Color.White;
            btnMedications.Location = new Point(3, 284);
            btnMedications.Name = "btnMedications";
            btnMedications.Size = new Size(116, 41);
            btnMedications.TabIndex = 8;
            btnMedications.Text = "Medications";
            btnMedications.UseVisualStyleBackColor = false;
            btnMedications.Click += button6_Click;
            // 
            // btnServices
            // 
            btnServices.BackColor = Color.FromArgb(0, 0, 64);
            btnServices.FlatStyle = FlatStyle.Popup;
            btnServices.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnServices.ForeColor = Color.White;
            btnServices.Location = new Point(0, 243);
            btnServices.Name = "btnServices";
            btnServices.Size = new Size(116, 41);
            btnServices.TabIndex = 6;
            btnServices.Text = "Services";
            btnServices.UseVisualStyleBackColor = false;
            btnServices.Click += btnServices_Click;
            // 
            // btnDischarge
            // 
            btnDischarge.BackColor = Color.FromArgb(0, 0, 64);
            btnDischarge.FlatStyle = FlatStyle.Popup;
            btnDischarge.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDischarge.ForeColor = Color.White;
            btnDischarge.Location = new Point(0, 206);
            btnDischarge.Name = "btnDischarge";
            btnDischarge.Size = new Size(116, 41);
            btnDischarge.TabIndex = 5;
            btnDischarge.Text = "Discharge";
            btnDischarge.UseVisualStyleBackColor = false;
            btnDischarge.Click += btnDischarge_Click;
            // 
            // btnDiagnosis
            // 
            btnDiagnosis.BackColor = Color.FromArgb(0, 0, 64);
            btnDiagnosis.FlatStyle = FlatStyle.Popup;
            btnDiagnosis.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDiagnosis.ForeColor = Color.White;
            btnDiagnosis.Location = new Point(0, 169);
            btnDiagnosis.Name = "btnDiagnosis";
            btnDiagnosis.Size = new Size(116, 41);
            btnDiagnosis.TabIndex = 4;
            btnDiagnosis.Text = "Diagnosis";
            btnDiagnosis.UseVisualStyleBackColor = false;
            btnDiagnosis.Click += btnDiagnosis_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(192, 0, 0);
            btnLogout.FlatStyle = FlatStyle.Popup;
            btnLogout.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(-1, 656);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(117, 41);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // panel5
            // 
            panel5.BackColor = SystemColors.AppWorkspace;
            panel5.Controls.Add(label16);
            panel5.Location = new Point(150, 116);
            panel5.Name = "panel5";
            panel5.Size = new Size(147, 104);
            panel5.TabIndex = 2;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Arial Narrow", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(21, 20);
            label16.Name = "label16";
            label16.Size = new Size(110, 29);
            label16.TabIndex = 0;
            label16.Text = "Hi, Admin!";
            // 
            // panel6
            // 
            panel6.Location = new Point(122, 2);
            panel6.Name = "panel6";
            panel6.Size = new Size(200, 79);
            panel6.TabIndex = 1;
            // 
            // btnRoom
            // 
            btnRoom.BackColor = Color.FromArgb(0, 0, 64);
            btnRoom.FlatStyle = FlatStyle.Popup;
            btnRoom.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRoom.ForeColor = Color.White;
            btnRoom.Location = new Point(3, 136);
            btnRoom.Name = "btnRoom";
            btnRoom.Size = new Size(116, 41);
            btnRoom.TabIndex = 1;
            btnRoom.Text = "Room";
            btnRoom.UseVisualStyleBackColor = false;
            btnRoom.Click += btnRoom_Click;
            // 
            // btnPatient
            // 
            btnPatient.BackColor = Color.FromArgb(0, 0, 64);
            btnPatient.FlatStyle = FlatStyle.Popup;
            btnPatient.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPatient.ForeColor = Color.White;
            btnPatient.Location = new Point(0, 106);
            btnPatient.Name = "btnPatient";
            btnPatient.Size = new Size(116, 38);
            btnPatient.TabIndex = 1;
            btnPatient.Text = "Admitting";
            btnPatient.UseVisualStyleBackColor = false;
            btnPatient.Click += button1_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.MidnightBlue;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(0, 66);
            button1.Name = "button1";
            button1.Size = new Size(116, 41);
            button1.TabIndex = 0;
            button1.Text = "Dashboard";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnDashboard_Click;
            // 
            // AdmitPatient
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1370, 749);
            Controls.Add(panel4);
            Controls.Add(dgvPatients);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnCancel);
            Controls.Add(btnEdit);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(panel1);
            Name = "AdmitPatient";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Patient";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).EndInit();
            panel4.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnEdit;
        private Button btnCancel;
        private Button btnUpdate;
        private Label label1;
        private Button btnDelete;
        private ListBox listBox1;
        private Panel panel2;
        private Label label4;
        private Label label2;
        private Panel panel3;
        private Label label3;
        private Label label9;
        private Label label8;
        private Label label7;
        private ComboBox cmbPriority;
        private ComboBox cmbAdmissionType;
        private TextBox textBox7;
        private Label label6;
        private Label label5;
        private TextBox txtFirstName;
        private TextBox txtAge;
        private Label label10;
        private TextBox txtReason;
        private DateTimePicker dtpAdmission;
        private Label lblAge;
        private Label label13;
        private Label label12;
        private Label label11;
        private Button btnAdmitPatient;
        private TextBox txtContactNumber;
        private TextBox txtAddress;
        private ComboBox cmbCivilStatus;
        private ComboBox cmbSex;
        private Label label17;
        private DataGridView dgvPatients;
        private DateTimePicker dtpDOB;
        private Label label21;
        private Label label20;
        private Label label19;
        private TextBox txtWeight;
        private Label label18;
        private Label label23;
        private TextBox txtSuffix;
        private Label label22;
        private TextBox txtMI;
        private TextBox txtLastName;
        private TextBox txtHeight;
        private TextBox txtCompanionName;
        private TextBox txtCompanionContact;
        private TextBox txtCompanionRelationship;
        private ComboBox cmbWard;
        private TextBox txtAdmittingDiagnosis;
        private DateTimePicker dtpAdmissionDate;
        private Label label29;
        private Label label30;
        private Label label31;
        private Label label32;
        private TextBox txtChiefComplaint;
        private Label label15;
        private Label label34;
        private Label label33;
        private Label label26;
        private Label label25;
        private Label label38;
        private Label label37;
        private ComboBox cmbRoom;
        private ComboBox cmbAttending;
        private ComboBox cmbResident;
        private Label label36;
        private ComboBox cmbBed;
        private Label label35;
        private ComboBox cmbRoomType;
        private Label label14;
        private ComboBox cmbNurse;
        private ComboBox cmbPayerType;
        private Label label24;
        private TextBox txtMemberID;
        private Label label28;
        private TextBox txtInsuranceCompany;
        private Label label27;
        private Panel panel4;
        private Button btnServices;
        private Button btnDischarge;
        private Button btnDiagnosis;
        private Button btnLogout;
        private Panel panel5;
        private Label label16;
        private Panel panel6;
        private Button btnRoom;
        private Button btnPatient;
        private Button button1;
        private Button btnMedications;
    }
}