namespace HospitalUI.UI.AdminDischargeUI
{
    public partial class AdminDischargePatientUI : Form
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
            cmbWardFilter = new ComboBox();
            cmbStatusFilter = new ComboBox();
            btnSearch = new Button();
            txtSearch = new TextBox();
            label2 = new Label();
            dgvDischargedPatients = new DataGridView();
            panel1 = new Panel();
            label1 = new Label();
            pnlPatientProfile = new Panel();
            panel9 = new Panel();
            dgvDiagnoses = new DataGridView();
            label26 = new Label();
            panel8 = new Panel();
            lblAllergies = new Label();
            lblAttendingPhysician = new Label();
            lblAdmissionDate = new Label();
            lblRoomBed = new Label();
            label21 = new Label();
            label20 = new Label();
            label19 = new Label();
            label18 = new Label();
            label17 = new Label();
            panel7 = new Panel();
            lblChiefComplaint = new Label();
            lblStatus = new Label();
            label27 = new Label();
            label32 = new Label();
            panel3 = new Panel();
            lblContactNumber = new Label();
            lblAddress = new Label();
            lblBirthdate = new Label();
            lblFullName = new Label();
            lblAdmissionId = new Label();
            lblAgeSex = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label15 = new Label();
            label3 = new Label();
            button2 = new Button();
            panel2 = new Panel();
            btnServices = new Button();
            btnDischarge = new Button();
            btnDiagnosis = new Button();
            btnLogout = new Button();
            panel4 = new Panel();
            label9 = new Label();
            panel5 = new Panel();
            button5 = new Button();
            btnRoom = new Button();
            btnPatient = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDischargedPatients).BeginInit();
            panel1.SuspendLayout();
            pnlPatientProfile.SuspendLayout();
            panel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDiagnoses).BeginInit();
            panel8.SuspendLayout();
            panel7.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // cmbWardFilter
            // 
            cmbWardFilter.FormattingEnabled = true;
            cmbWardFilter.Location = new Point(934, 210);
            cmbWardFilter.Name = "cmbWardFilter";
            cmbWardFilter.Size = new Size(147, 23);
            cmbWardFilter.TabIndex = 75;
            // 
            // cmbStatusFilter
            // 
            cmbStatusFilter.FormattingEnabled = true;
            cmbStatusFilter.Location = new Point(1087, 210);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(147, 23);
            cmbStatusFilter.TabIndex = 74;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(0, 0, 64);
            btnSearch.FlatStyle = FlatStyle.Popup;
            btnSearch.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(595, 139);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(136, 41);
            btnSearch.TabIndex = 73;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(170, 149);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(408, 23);
            txtSearch.TabIndex = 72;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(141, 79);
            label2.Name = "label2";
            label2.Size = new Size(278, 32);
            label2.TabIndex = 71;
            label2.Text = "Patient Discharge / List";
            // 
            // dgvDischargedPatients
            // 
            dgvDischargedPatients.BackgroundColor = Color.White;
            dgvDischargedPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDischargedPatients.Location = new Point(170, 239);
            dgvDischargedPatients.Name = "dgvDischargedPatients";
            dgvDischargedPatients.Size = new Size(1064, 448);
            dgvDischargedPatients.TabIndex = 70;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveBorder;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(103, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1268, 70);
            panel1.TabIndex = 68;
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
            // pnlPatientProfile
            // 
            pnlPatientProfile.BackColor = SystemColors.Control;
            pnlPatientProfile.Controls.Add(panel9);
            pnlPatientProfile.Controls.Add(panel8);
            pnlPatientProfile.Controls.Add(panel7);
            pnlPatientProfile.Controls.Add(panel3);
            pnlPatientProfile.Controls.Add(button2);
            pnlPatientProfile.Location = new Point(196, 186);
            pnlPatientProfile.Name = "pnlPatientProfile";
            pnlPatientProfile.Size = new Size(819, 533);
            pnlPatientProfile.TabIndex = 76;
            // 
            // panel9
            // 
            panel9.BackColor = Color.White;
            panel9.Controls.Add(dgvDiagnoses);
            panel9.Controls.Add(label26);
            panel9.Location = new Point(450, 291);
            panel9.Name = "panel9";
            panel9.Size = new Size(352, 220);
            panel9.TabIndex = 73;
            // 
            // dgvDiagnoses
            // 
            dgvDiagnoses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDiagnoses.Location = new Point(16, 48);
            dgvDiagnoses.Name = "dgvDiagnoses";
            dgvDiagnoses.Size = new Size(321, 153);
            dgvDiagnoses.TabIndex = 20;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label26.Location = new Point(16, 12);
            label26.Name = "label26";
            label26.Size = new Size(73, 17);
            label26.TabIndex = 17;
            label26.Text = "Diagnosis:";
            // 
            // panel8
            // 
            panel8.BackColor = Color.White;
            panel8.Controls.Add(lblAllergies);
            panel8.Controls.Add(lblAttendingPhysician);
            panel8.Controls.Add(lblAdmissionDate);
            panel8.Controls.Add(lblRoomBed);
            panel8.Controls.Add(label21);
            panel8.Controls.Add(label20);
            panel8.Controls.Add(label19);
            panel8.Controls.Add(label18);
            panel8.Controls.Add(label17);
            panel8.Location = new Point(510, 13);
            panel8.Name = "panel8";
            panel8.Size = new Size(292, 203);
            panel8.TabIndex = 73;
            // 
            // lblAllergies
            // 
            lblAllergies.AutoSize = true;
            lblAllergies.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAllergies.Location = new Point(127, 147);
            lblAllergies.Name = "lblAllergies";
            lblAllergies.Size = new Size(15, 17);
            lblAllergies.TabIndex = 24;
            lblAllergies.Text = "0";
            // 
            // lblAttendingPhysician
            // 
            lblAttendingPhysician.AutoSize = true;
            lblAttendingPhysician.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAttendingPhysician.Location = new Point(168, 113);
            lblAttendingPhysician.Name = "lblAttendingPhysician";
            lblAttendingPhysician.Size = new Size(15, 17);
            lblAttendingPhysician.TabIndex = 23;
            lblAttendingPhysician.Text = "0";
            // 
            // lblAdmissionDate
            // 
            lblAdmissionDate.AutoSize = true;
            lblAdmissionDate.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAdmissionDate.Location = new Point(151, 83);
            lblAdmissionDate.Name = "lblAdmissionDate";
            lblAdmissionDate.Size = new Size(15, 17);
            lblAdmissionDate.TabIndex = 22;
            lblAdmissionDate.Text = "0";
            // 
            // lblRoomBed
            // 
            lblRoomBed.AutoSize = true;
            lblRoomBed.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRoomBed.Location = new Point(127, 48);
            lblRoomBed.Name = "lblRoomBed";
            lblRoomBed.Size = new Size(15, 17);
            lblRoomBed.TabIndex = 21;
            lblRoomBed.Text = "0";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label21.Location = new Point(19, 147);
            label21.Name = "label21";
            label21.Size = new Size(61, 17);
            label21.TabIndex = 20;
            label21.Text = "Allergies:";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label20.Location = new Point(19, 113);
            label20.Name = "label20";
            label20.Size = new Size(123, 17);
            label20.TabIndex = 19;
            label20.Text = "Attending Physician:";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label19.Location = new Point(19, 83);
            label19.Name = "label19";
            label19.Size = new Size(102, 17);
            label19.TabIndex = 18;
            label19.Text = "Admission Date:";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.Location = new Point(3, 8);
            label18.Name = "label18";
            label18.Size = new Size(226, 32);
            label18.TabIndex = 17;
            label18.Text = "Room Information";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label17.Location = new Point(19, 48);
            label17.Name = "label17";
            label17.Size = new Size(73, 17);
            label17.TabIndex = 17;
            label17.Text = "Room/Bed:";
            // 
            // panel7
            // 
            panel7.BackColor = Color.White;
            panel7.Controls.Add(lblChiefComplaint);
            panel7.Controls.Add(lblStatus);
            panel7.Controls.Add(label27);
            panel7.Controls.Add(label32);
            panel7.Location = new Point(13, 291);
            panel7.Name = "panel7";
            panel7.Size = new Size(420, 220);
            panel7.TabIndex = 72;
            // 
            // lblChiefComplaint
            // 
            lblChiefComplaint.AutoSize = true;
            lblChiefComplaint.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblChiefComplaint.Location = new Point(31, 48);
            lblChiefComplaint.Name = "lblChiefComplaint";
            lblChiefComplaint.Size = new Size(15, 17);
            lblChiefComplaint.TabIndex = 19;
            lblChiefComplaint.Text = "0";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(31, 155);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(15, 17);
            lblStatus.TabIndex = 19;
            lblStatus.Text = "0";
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label27.Location = new Point(18, 12);
            label27.Name = "label27";
            label27.Size = new Size(112, 17);
            label27.TabIndex = 18;
            label27.Text = "Chief Complaint:";
            // 
            // label32
            // 
            label32.AutoSize = true;
            label32.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label32.Location = new Point(18, 113);
            label32.Name = "label32";
            label32.Size = new Size(50, 17);
            label32.TabIndex = 18;
            label32.Text = "Status:";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(lblContactNumber);
            panel3.Controls.Add(lblAddress);
            panel3.Controls.Add(lblBirthdate);
            panel3.Controls.Add(lblFullName);
            panel3.Controls.Add(lblAdmissionId);
            panel3.Controls.Add(lblAgeSex);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(label7);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label15);
            panel3.Controls.Add(label3);
            panel3.Location = new Point(13, 13);
            panel3.Name = "panel3";
            panel3.Size = new Size(479, 203);
            panel3.TabIndex = 71;
            // 
            // lblContactNumber
            // 
            lblContactNumber.AutoSize = true;
            lblContactNumber.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContactNumber.Location = new Point(324, 83);
            lblContactNumber.Name = "lblContactNumber";
            lblContactNumber.Size = new Size(15, 17);
            lblContactNumber.TabIndex = 16;
            lblContactNumber.Text = "0";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddress.Location = new Point(142, 176);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(15, 17);
            lblAddress.TabIndex = 15;
            lblAddress.Text = "0";
            // 
            // lblBirthdate
            // 
            lblBirthdate.AutoSize = true;
            lblBirthdate.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBirthdate.Location = new Point(142, 147);
            lblBirthdate.Name = "lblBirthdate";
            lblBirthdate.Size = new Size(15, 17);
            lblBirthdate.TabIndex = 14;
            lblBirthdate.Text = "0";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFullName.Location = new Point(142, 48);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(15, 17);
            lblFullName.TabIndex = 13;
            lblFullName.Text = "0";
            // 
            // lblAdmissionId
            // 
            lblAdmissionId.AutoSize = true;
            lblAdmissionId.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAdmissionId.Location = new Point(142, 83);
            lblAdmissionId.Name = "lblAdmissionId";
            lblAdmissionId.Size = new Size(15, 17);
            lblAdmissionId.TabIndex = 12;
            lblAdmissionId.Text = "0";
            // 
            // lblAgeSex
            // 
            lblAgeSex.AutoSize = true;
            lblAgeSex.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAgeSex.Location = new Point(142, 113);
            lblAgeSex.Name = "lblAgeSex";
            lblAgeSex.Size = new Size(15, 17);
            lblAgeSex.TabIndex = 11;
            lblAgeSex.Text = "0";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(221, 83);
            label8.Name = "label8";
            label8.Size = new Size(77, 17);
            label8.TabIndex = 10;
            label8.Text = "Contact No:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(18, 113);
            label7.Name = "label7";
            label7.Size = new Size(59, 17);
            label7.TabIndex = 9;
            label7.Text = "Age/Sex:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(18, 176);
            label6.Name = "label6";
            label6.Size = new Size(59, 17);
            label6.TabIndex = 8;
            label6.Text = "Address:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(18, 147);
            label5.Name = "label5";
            label5.Size = new Size(63, 17);
            label5.TabIndex = 7;
            label5.Text = "Birthdate:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(18, 83);
            label4.Name = "label4";
            label4.Size = new Size(86, 17);
            label4.TabIndex = 6;
            label4.Text = "Admission Id:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.Location = new Point(18, 48);
            label15.Name = "label15";
            label15.Size = new Size(69, 17);
            label15.TabIndex = 5;
            label15.Text = "Full Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(3, 8);
            label3.Name = "label3";
            label3.Size = new Size(177, 32);
            label3.TabIndex = 1;
            label3.Text = "Patient Profile";
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(0, 0, 64);
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.White;
            button2.Location = new Point(13, 235);
            button2.Name = "button2";
            button2.Size = new Size(136, 41);
            button2.TabIndex = 4;
            button2.Text = "Overview";
            button2.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(0, 0, 64);
            panel2.Controls.Add(btnServices);
            panel2.Controls.Add(btnDischarge);
            panel2.Controls.Add(btnDiagnosis);
            panel2.Controls.Add(btnLogout);
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(panel5);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(btnRoom);
            panel2.Controls.Add(btnPatient);
            panel2.Controls.Add(button1);
            panel2.Location = new Point(-2, 1);
            panel2.Name = "panel2";
            panel2.Size = new Size(116, 759);
            panel2.TabIndex = 80;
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
            // 
            // btnDischarge
            // 
            btnDischarge.BackColor = Color.MidnightBlue;
            btnDischarge.FlatStyle = FlatStyle.Popup;
            btnDischarge.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDischarge.ForeColor = Color.White;
            btnDischarge.Location = new Point(0, 241);
            btnDischarge.Name = "btnDischarge";
            btnDischarge.Size = new Size(116, 41);
            btnDischarge.TabIndex = 5;
            btnDischarge.Text = "Discharge";
            btnDischarge.UseVisualStyleBackColor = false;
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
            panel4.Controls.Add(label9);
            panel4.Location = new Point(150, 116);
            panel4.Name = "panel4";
            panel4.Size = new Size(147, 104);
            panel4.TabIndex = 2;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Arial Narrow", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(21, 20);
            label9.Name = "label9";
            label9.Size = new Size(110, 29);
            label9.TabIndex = 0;
            label9.Text = "Hi, Admin!";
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
            button1.BackColor = Color.FromArgb(0, 0, 64);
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
            // AdminDischargePatientUI
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1370, 749);
            Controls.Add(panel2);
            Controls.Add(pnlPatientProfile);
            Controls.Add(cmbWardFilter);
            Controls.Add(cmbStatusFilter);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(label2);
            Controls.Add(dgvDischargedPatients);
            Controls.Add(panel1);
            Name = "AdminDischargePatientUI";
            Text = "AdminDischargePatientUI";
            ((System.ComponentModel.ISupportInitialize)dgvDischargedPatients).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlPatientProfile.ResumeLayout(false);
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDiagnoses).EndInit();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbWardFilter;
        private ComboBox cmbStatusFilter;
        private Button btnSearch;
        private TextBox txtSearch;
        private Label label2;
        private DataGridView dgvDischargedPatients;
        private Panel panel1;
        private Label label1;
        private Panel pnlPatientProfile;
        private Panel panel9;
        private DataGridView dgvDiagnoses;
        private Label label26;
        private Panel panel8;
        private Label lblAllergies;
        private Label lblAttendingPhysician;
        private Label lblAdmissionDate;
        private Label lblRoomBed;
        private Label label21;
        private Label label20;
        private Label label19;
        private Label label18;
        private Label label17;
        private Panel panel7;
        private Label lblChiefComplaint;
        private Label lblStatus;
        private Label label27;
        private Label label32;
        private Panel panel3;
        private Label lblContactNumber;
        private Label lblAddress;
        private Label lblBirthdate;
        private Label lblFullName;
        private Label lblAdmissionId;
        private Label lblAgeSex;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label15;
        private Label label3;
        private Button button2;
        private Panel panel2;
        private Button btnServices;
        private Button btnDischarge;
        private Button btnDiagnosis;
        private Button btnLogout;
        private Panel panel4;
        private Label label9;
        private Panel panel5;
        private Button button5;
        private Button btnRoom;
        private Button btnPatient;
        private Button button1;
    }
}