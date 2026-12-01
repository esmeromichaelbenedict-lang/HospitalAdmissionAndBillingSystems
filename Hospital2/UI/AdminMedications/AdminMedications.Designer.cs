namespace HospitalUI.UI.AdminMedications
{
    partial class AdminMedications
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
            label2 = new Label();
            panel1 = new Panel();
            label1 = new Label();
            dgvPatientList = new DataGridView();
            txtSearch = new TextBox();
            btnSearch = new Button();
            panel2 = new Panel();
            label11 = new Label();
            label4 = new Label();
            lblBirthdate = new Label();
            lblFullName = new Label();
            lblAgeSex = new Label();
            lblAdmissionId = new Label();
            label5 = new Label();
            label3 = new Label();
            label7 = new Label();
            lblAttendingPhysician = new Label();
            lblAdmissionDate = new Label();
            label20 = new Label();
            label18 = new Label();
            lblRoomBed = new Label();
            label17 = new Label();
            label19 = new Label();
            panel8 = new Panel();
            lblAllergies = new Label();
            label21 = new Label();
            Panel = new Panel();
            btnAdd = new Button();
            cmbMedication = new ComboBox();
            dtpEndDate = new DateTimePicker();
            dtpStartDate = new DateTimePicker();
            label13 = new Label();
            label8 = new Label();
            label6 = new Label();
            cmbFrequency = new ComboBox();
            cmbRoute = new ComboBox();
            cmbDose = new ComboBox();
            dtpTime = new DateTimePicker();
            label9 = new Label();
            label10 = new Label();
            label12 = new Label();
            label14 = new Label();
            Medications = new Label();
            panel3 = new Panel();
            btnServices = new Button();
            btnDischarge = new Button();
            btnDiagnosis = new Button();
            btnLogout = new Button();
            panel4 = new Panel();
            label15 = new Label();
            panel5 = new Panel();
            button5 = new Button();
            btnRoom = new Button();
            btnPatient = new Button();
            button1 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPatientList).BeginInit();
            panel2.SuspendLayout();
            panel8.SuspendLayout();
            Panel.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(141, 79);
            label2.Name = "label2";
            label2.Size = new Size(143, 32);
            label2.TabIndex = 28;
            label2.Text = "Medication";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveBorder;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(100, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1271, 70);
            panel1.TabIndex = 26;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 20);
            label1.Name = "label1";
            label1.Size = new Size(94, 32);
            label1.TabIndex = 0;
            label1.Text = "Patient";
            // 
            // dgvPatientList
            // 
            dgvPatientList.BackgroundColor = Color.White;
            dgvPatientList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPatientList.Location = new Point(208, 177);
            dgvPatientList.Name = "dgvPatientList";
            dgvPatientList.Size = new Size(760, 187);
            dgvPatientList.TabIndex = 29;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(208, 134);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(408, 23);
            txtSearch.TabIndex = 65;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(0, 0, 64);
            btnSearch.FlatStyle = FlatStyle.Popup;
            btnSearch.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(635, 124);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(136, 41);
            btnSearch.TabIndex = 66;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(label11);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(lblBirthdate);
            panel2.Controls.Add(lblFullName);
            panel2.Controls.Add(lblAgeSex);
            panel2.Controls.Add(lblAdmissionId);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label7);
            panel2.Location = new Point(208, 384);
            panel2.Name = "panel2";
            panel2.Size = new Size(394, 197);
            panel2.TabIndex = 67;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(19, 49);
            label11.Name = "label11";
            label11.Size = new Size(69, 17);
            label11.TabIndex = 25;
            label11.Text = "Full Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(3, 4);
            label4.Name = "label4";
            label4.Size = new Size(201, 25);
            label4.TabIndex = 2;
            label4.Text = "Personal Information";
            // 
            // lblBirthdate
            // 
            lblBirthdate.AutoSize = true;
            lblBirthdate.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBirthdate.Location = new Point(146, 142);
            lblBirthdate.Name = "lblBirthdate";
            lblBirthdate.Size = new Size(15, 17);
            lblBirthdate.TabIndex = 14;
            lblBirthdate.Text = "0";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFullName.Location = new Point(146, 49);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(15, 17);
            lblFullName.TabIndex = 13;
            lblFullName.Text = "0";
            // 
            // lblAgeSex
            // 
            lblAgeSex.AutoSize = true;
            lblAgeSex.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAgeSex.Location = new Point(146, 108);
            lblAgeSex.Name = "lblAgeSex";
            lblAgeSex.Size = new Size(15, 17);
            lblAgeSex.TabIndex = 11;
            lblAgeSex.Text = "0";
            // 
            // lblAdmissionId
            // 
            lblAdmissionId.AutoSize = true;
            lblAdmissionId.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAdmissionId.Location = new Point(146, 80);
            lblAdmissionId.Name = "lblAdmissionId";
            lblAdmissionId.Size = new Size(15, 17);
            lblAdmissionId.TabIndex = 12;
            lblAdmissionId.Text = "0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(19, 142);
            label5.Name = "label5";
            label5.Size = new Size(63, 17);
            label5.TabIndex = 7;
            label5.Text = "Birthdate:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(19, 80);
            label3.Name = "label3";
            label3.Size = new Size(86, 17);
            label3.TabIndex = 6;
            label3.Text = "Admission Id:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(19, 108);
            label7.Name = "label7";
            label7.Size = new Size(59, 17);
            label7.TabIndex = 9;
            label7.Text = "Age/Sex:";
            // 
            // lblAttendingPhysician
            // 
            lblAttendingPhysician.AutoSize = true;
            lblAttendingPhysician.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAttendingPhysician.Location = new Point(175, 108);
            lblAttendingPhysician.Name = "lblAttendingPhysician";
            lblAttendingPhysician.Size = new Size(15, 17);
            lblAttendingPhysician.TabIndex = 23;
            lblAttendingPhysician.Text = "0";
            // 
            // lblAdmissionDate
            // 
            lblAdmissionDate.AutoSize = true;
            lblAdmissionDate.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAdmissionDate.Location = new Point(175, 80);
            lblAdmissionDate.Name = "lblAdmissionDate";
            lblAdmissionDate.Size = new Size(15, 17);
            lblAdmissionDate.TabIndex = 22;
            lblAdmissionDate.Text = "0";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label20.Location = new Point(19, 108);
            label20.Name = "label20";
            label20.Size = new Size(123, 17);
            label20.TabIndex = 19;
            label20.Text = "Attending Physician:";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.Location = new Point(3, 2);
            label18.Name = "label18";
            label18.Size = new Size(226, 32);
            label18.TabIndex = 17;
            label18.Text = "Room Information";
            // 
            // lblRoomBed
            // 
            lblRoomBed.AutoSize = true;
            lblRoomBed.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRoomBed.Location = new Point(175, 45);
            lblRoomBed.Name = "lblRoomBed";
            lblRoomBed.Size = new Size(15, 17);
            lblRoomBed.TabIndex = 21;
            lblRoomBed.Text = "0";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label17.Location = new Point(19, 45);
            label17.Name = "label17";
            label17.Size = new Size(73, 17);
            label17.TabIndex = 17;
            label17.Text = "Room/Bed:";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label19.Location = new Point(19, 80);
            label19.Name = "label19";
            label19.Size = new Size(102, 17);
            label19.TabIndex = 18;
            label19.Text = "Admission Date:";
            // 
            // panel8
            // 
            panel8.BackColor = Color.White;
            panel8.Controls.Add(lblAllergies);
            panel8.Controls.Add(lblAttendingPhysician);
            panel8.Controls.Add(label21);
            panel8.Controls.Add(label18);
            panel8.Controls.Add(label20);
            panel8.Controls.Add(lblAdmissionDate);
            panel8.Controls.Add(label17);
            panel8.Controls.Add(lblRoomBed);
            panel8.Controls.Add(label19);
            panel8.Location = new Point(608, 384);
            panel8.Name = "panel8";
            panel8.Size = new Size(360, 197);
            panel8.TabIndex = 74;
            // 
            // lblAllergies
            // 
            lblAllergies.AutoSize = true;
            lblAllergies.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAllergies.Location = new Point(175, 142);
            lblAllergies.Name = "lblAllergies";
            lblAllergies.Size = new Size(15, 17);
            lblAllergies.TabIndex = 24;
            lblAllergies.Text = "0";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label21.Location = new Point(19, 142);
            label21.Name = "label21";
            label21.Size = new Size(61, 17);
            label21.TabIndex = 20;
            label21.Text = "Allergies:";
            // 
            // Panel
            // 
            Panel.BackColor = Color.White;
            Panel.Controls.Add(btnAdd);
            Panel.Controls.Add(cmbMedication);
            Panel.Controls.Add(dtpEndDate);
            Panel.Controls.Add(dtpStartDate);
            Panel.Controls.Add(label13);
            Panel.Controls.Add(label8);
            Panel.Controls.Add(label6);
            Panel.Controls.Add(cmbFrequency);
            Panel.Controls.Add(cmbRoute);
            Panel.Controls.Add(cmbDose);
            Panel.Controls.Add(dtpTime);
            Panel.Controls.Add(label9);
            Panel.Controls.Add(label10);
            Panel.Controls.Add(label12);
            Panel.Controls.Add(label14);
            Panel.Controls.Add(Medications);
            Panel.Location = new Point(986, 177);
            Panel.Name = "Panel";
            Panel.Size = new Size(372, 404);
            Panel.TabIndex = 75;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(0, 192, 0);
            btnAdd.FlatStyle = FlatStyle.Popup;
            btnAdd.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(132, 325);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(136, 41);
            btnAdd.TabIndex = 76;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // cmbMedication
            // 
            cmbMedication.FormattingEnabled = true;
            cmbMedication.Location = new Point(107, 44);
            cmbMedication.Name = "cmbMedication";
            cmbMedication.Size = new Size(182, 23);
            cmbMedication.TabIndex = 34;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Format = DateTimePickerFormat.Custom;
            dtpEndDate.Location = new Point(107, 207);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(182, 23);
            dtpEndDate.TabIndex = 33;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Format = DateTimePickerFormat.Custom;
            dtpStartDate.Location = new Point(107, 177);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(182, 23);
            dtpStartDate.TabIndex = 32;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(19, 250);
            label13.Name = "label13";
            label13.Size = new Size(39, 17);
            label13.TabIndex = 31;
            label13.Text = "Time:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(19, 211);
            label8.Name = "label8";
            label8.Size = new Size(64, 17);
            label8.TabIndex = 30;
            label8.Text = "End Date:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(19, 181);
            label6.Name = "label6";
            label6.Size = new Size(69, 17);
            label6.TabIndex = 29;
            label6.Text = "Start Date:";
            // 
            // cmbFrequency
            // 
            cmbFrequency.FormattingEnabled = true;
            cmbFrequency.Location = new Point(107, 141);
            cmbFrequency.Name = "cmbFrequency";
            cmbFrequency.Size = new Size(182, 23);
            cmbFrequency.TabIndex = 28;
            // 
            // cmbRoute
            // 
            cmbRoute.FormattingEnabled = true;
            cmbRoute.Location = new Point(107, 108);
            cmbRoute.Name = "cmbRoute";
            cmbRoute.Size = new Size(182, 23);
            cmbRoute.TabIndex = 27;
            // 
            // cmbDose
            // 
            cmbDose.FormattingEnabled = true;
            cmbDose.Location = new Point(107, 79);
            cmbDose.Name = "cmbDose";
            cmbDose.Size = new Size(182, 23);
            cmbDose.TabIndex = 26;
            // 
            // dtpTime
            // 
            dtpTime.Format = DateTimePickerFormat.Time;
            dtpTime.Location = new Point(107, 246);
            dtpTime.Name = "dtpTime";
            dtpTime.Size = new Size(182, 23);
            dtpTime.TabIndex = 25;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(19, 142);
            label9.Name = "label9";
            label9.Size = new Size(70, 17);
            label9.TabIndex = 20;
            label9.Text = "Frequency:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(3, 2);
            label10.Name = "label10";
            label10.Size = new Size(226, 32);
            label10.TabIndex = 17;
            label10.Text = "Room Information";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(19, 111);
            label12.Name = "label12";
            label12.Size = new Size(45, 17);
            label12.TabIndex = 19;
            label12.Text = "Route:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.Location = new Point(19, 45);
            label14.Name = "label14";
            label14.Size = new Size(82, 17);
            label14.TabIndex = 17;
            label14.Text = "Medications:";
            // 
            // Medications
            // 
            Medications.AutoSize = true;
            Medications.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Medications.Location = new Point(19, 80);
            Medications.Name = "Medications";
            Medications.Size = new Size(41, 17);
            Medications.TabIndex = 18;
            Medications.Text = "Dose:";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(0, 0, 64);
            panel3.Controls.Add(btnServices);
            panel3.Controls.Add(btnDischarge);
            panel3.Controls.Add(btnDiagnosis);
            panel3.Controls.Add(btnLogout);
            panel3.Controls.Add(panel4);
            panel3.Controls.Add(panel5);
            panel3.Controls.Add(button5);
            panel3.Controls.Add(btnRoom);
            panel3.Controls.Add(btnPatient);
            panel3.Controls.Add(button1);
            panel3.Location = new Point(-3, 1);
            panel3.Name = "panel3";
            panel3.Size = new Size(116, 759);
            panel3.TabIndex = 77;
            // 
            // btnServices
            // 
            btnServices.BackColor = Color.FromArgb(0, 0, 64);
            btnServices.FlatStyle = FlatStyle.Popup;
            btnServices.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnServices.ForeColor = Color.White;
            btnServices.Location = new Point(0, 279);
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
            btnDischarge.Location = new Point(0, 241);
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
            btnDiagnosis.Location = new Point(0, 207);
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
            btnLogout.Click += btnLogout_Click;
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.AppWorkspace;
            panel4.Controls.Add(label15);
            panel4.Location = new Point(150, 116);
            panel4.Name = "panel4";
            panel4.Size = new Size(147, 104);
            panel4.TabIndex = 2;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Arial Narrow", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(21, 20);
            label15.Name = "label15";
            label15.Size = new Size(110, 29);
            label15.TabIndex = 0;
            label15.Text = "Hi, Admin!";
            // 
            // panel5
            // 
            panel5.Location = new Point(122, 2);
            panel5.Name = "panel5";
            panel5.Size = new Size(200, 79);
            panel5.TabIndex = 1;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(0, 0, 64);
            button5.FlatStyle = FlatStyle.Popup;
            button5.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button5.ForeColor = Color.White;
            button5.Location = new Point(0, 173);
            button5.Name = "button5";
            button5.Size = new Size(116, 41);
            button5.TabIndex = 1;
            button5.Text = "Medications";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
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
            btnPatient.Click += btnPatient_Click;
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
            button1.Click += button1_Click;
            // 
            // AdminMedications
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1370, 749);
            Controls.Add(panel3);
            Controls.Add(Panel);
            Controls.Add(panel8);
            Controls.Add(panel2);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(dgvPatientList);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "AdminMedications";
            Text = "AdminMedications";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPatientList).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            Panel.ResumeLayout(false);
            Panel.PerformLayout();
            panel3.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Panel panel1;
        private Label label1;
        private DataGridView dgvPatientList;
        private TextBox txtSearch;
        private Button btnSearch;
        private Panel panel2;
        private Label label4;
        private Label label11;
        private Label lblAttendingPhysician;
        private Label lblAdmissionDate;
        private Label label20;
        private Label label18;
        private Label lblRoomBed;
        private Label label17;
        private Label label19;
        private Panel panel8;
        private Label lblAllergies;
        private Label label21;
        private Label lblBirthdate;
        private Label lblFullName;
        private Label lblAgeSex;
        private Label lblAdmissionId;
        private Label label5;
        private Label label3;
        private Label label7;
        private Panel Panel;
        private DateTimePicker dtpTime;
        private Label label9;
        private Label label10;
        private Label label12;
        private Label label14;
        private Label Medications;
        private ComboBox cmbRoute;
        private ComboBox cmbDose;
        private ComboBox cmbFrequency;
        private Button btnAdd;
        private ComboBox cmbMedication;
        private DateTimePicker dtpEndDate;
        private DateTimePicker dtpStartDate;
        private Label label13;
        private Label label8;
        private Label label6;
        private Panel panel3;
        private Button btnServices;
        private Button btnDischarge;
        private Button btnDiagnosis;
        private Button btnLogout;
        private Panel panel4;
        private Label label15;
        private Panel panel5;
        private Button button5;
        private Button btnRoom;
        private Button btnPatient;
        private Button button1;
    }
}