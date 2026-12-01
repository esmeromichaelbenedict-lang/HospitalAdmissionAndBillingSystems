namespace HospitalUI.UI.NursePatient
{
    partial class NursePatient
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
            panel4 = new Panel();
            btnDashboard = new Button();
            btnLogout = new Button();
            panel5 = new Panel();
            label16 = new Label();
            panel6 = new Panel();
            btnNursesNotess = new Button();
            btnMedicationss = new Button();
            button8 = new Button();
            btnPatient = new Button();
            panel1 = new Panel();
            label1 = new Label();
            dgvPatients = new DataGridView();
            label2 = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            cmbStatusFilter = new ComboBox();
            cmbWardFilter = new ComboBox();
            button2 = new Button();
            btnMedication = new Button();
            btnNursesNotes = new Button();
            pnlProfile = new Panel();
            panel9 = new Panel();
            dgvCurrentMedications = new DataGridView();
            lblStatus = new Label();
            label32 = new Label();
            label33 = new Label();
            panel8 = new Panel();
            label25 = new Label();
            lblAttending = new Label();
            lblAdmissionDate = new Label();
            lblRoomBed = new Label();
            label21 = new Label();
            label20 = new Label();
            label19 = new Label();
            label18 = new Label();
            label17 = new Label();
            panel7 = new Panel();
            lblChiefComplaint = new Label();
            lblDiagnosis = new Label();
            label27 = new Label();
            label26 = new Label();
            panel3 = new Panel();
            lblContactNo = new Label();
            lblAddress = new Label();
            lblBirthdate = new Label();
            lblFullName = new Label();
            lblAdmissionID = new Label();
            lblAgeSex = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label15 = new Label();
            label3 = new Label();
            dateTimePicker1 = new DateTimePicker();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).BeginInit();
            pnlProfile.SuspendLayout();
            panel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCurrentMedications).BeginInit();
            panel8.SuspendLayout();
            panel7.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(0, 0, 64);
            panel4.Controls.Add(btnDashboard);
            panel4.Controls.Add(btnLogout);
            panel4.Controls.Add(panel5);
            panel4.Controls.Add(panel6);
            panel4.Controls.Add(btnNursesNotess);
            panel4.Controls.Add(btnMedicationss);
            panel4.Controls.Add(button8);
            panel4.Controls.Add(btnPatient);
            panel4.Location = new Point(-1, -2);
            panel4.Name = "panel4";
            panel4.Size = new Size(136, 752);
            panel4.TabIndex = 18;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(0, 0, 64);
            btnDashboard.FlatStyle = FlatStyle.Popup;
            btnDashboard.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(0, 66);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(136, 41);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(192, 0, 0);
            btnLogout.FlatStyle = FlatStyle.Popup;
            btnLogout.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(0, 542);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(136, 41);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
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
            // btnNursesNotess
            // 
            btnNursesNotess.BackColor = Color.FromArgb(0, 0, 64);
            btnNursesNotess.FlatStyle = FlatStyle.Popup;
            btnNursesNotess.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNursesNotess.ForeColor = Color.White;
            btnNursesNotess.Location = new Point(0, 217);
            btnNursesNotess.Name = "btnNursesNotess";
            btnNursesNotess.Size = new Size(136, 41);
            btnNursesNotess.TabIndex = 1;
            btnNursesNotess.Text = "Nurses Notes";
            btnNursesNotess.UseVisualStyleBackColor = false;
            btnNursesNotess.Click += btnNursesNotess_Click;
            // 
            // btnMedicationss
            // 
            btnMedicationss.BackColor = Color.FromArgb(0, 0, 64);
            btnMedicationss.FlatStyle = FlatStyle.Popup;
            btnMedicationss.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMedicationss.ForeColor = Color.White;
            btnMedicationss.Location = new Point(0, 179);
            btnMedicationss.Name = "btnMedicationss";
            btnMedicationss.Size = new Size(136, 41);
            btnMedicationss.TabIndex = 1;
            btnMedicationss.Text = "Medication";
            btnMedicationss.UseVisualStyleBackColor = false;
            btnMedicationss.Click += btnMedicationss_Click;
            // 
            // button8
            // 
            button8.BackColor = Color.FromArgb(0, 0, 64);
            button8.FlatStyle = FlatStyle.Popup;
            button8.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button8.ForeColor = Color.White;
            button8.Location = new Point(0, 141);
            button8.Name = "button8";
            button8.Size = new Size(136, 41);
            button8.TabIndex = 1;
            button8.Text = "Add Patient";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // btnPatient
            // 
            btnPatient.BackColor = Color.MidnightBlue;
            btnPatient.FlatStyle = FlatStyle.Popup;
            btnPatient.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPatient.ForeColor = Color.White;
            btnPatient.Location = new Point(0, 106);
            btnPatient.Name = "btnPatient";
            btnPatient.Size = new Size(136, 38);
            btnPatient.TabIndex = 1;
            btnPatient.Text = "Patient";
            btnPatient.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveBorder;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(121, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1250, 70);
            panel1.TabIndex = 17;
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
            // dgvPatients
            // 
            dgvPatients.BackgroundColor = Color.White;
            dgvPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPatients.Location = new Point(170, 239);
            dgvPatients.Name = "dgvPatients";
            dgvPatients.Size = new Size(1064, 448);
            dgvPatients.TabIndex = 21;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(141, 79);
            label2.Name = "label2";
            label2.Size = new Size(238, 32);
            label2.TabIndex = 22;
            label2.Text = "Patient Census/ List";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(170, 149);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(408, 23);
            txtSearch.TabIndex = 64;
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
            btnSearch.TabIndex = 65;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // cmbStatusFilter
            // 
            cmbStatusFilter.FormattingEnabled = true;
            cmbStatusFilter.Location = new Point(1087, 210);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(147, 23);
            cmbStatusFilter.TabIndex = 66;
            // 
            // cmbWardFilter
            // 
            cmbWardFilter.FormattingEnabled = true;
            cmbWardFilter.Location = new Point(934, 210);
            cmbWardFilter.Name = "cmbWardFilter";
            cmbWardFilter.Size = new Size(147, 23);
            cmbWardFilter.TabIndex = 67;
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
            // btnMedication
            // 
            btnMedication.BackColor = Color.FromArgb(0, 0, 64);
            btnMedication.FlatStyle = FlatStyle.Popup;
            btnMedication.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMedication.ForeColor = Color.White;
            btnMedication.Location = new Point(155, 235);
            btnMedication.Name = "btnMedication";
            btnMedication.Size = new Size(136, 41);
            btnMedication.TabIndex = 69;
            btnMedication.Text = "Medication";
            btnMedication.UseVisualStyleBackColor = false;
            // 
            // btnNursesNotes
            // 
            btnNursesNotes.BackColor = Color.FromArgb(0, 0, 64);
            btnNursesNotes.FlatStyle = FlatStyle.Popup;
            btnNursesNotes.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNursesNotes.ForeColor = Color.White;
            btnNursesNotes.Location = new Point(297, 235);
            btnNursesNotes.Name = "btnNursesNotes";
            btnNursesNotes.Size = new Size(136, 41);
            btnNursesNotes.TabIndex = 70;
            btnNursesNotes.Text = "Nurses Notes";
            btnNursesNotes.UseVisualStyleBackColor = false;
            btnNursesNotes.Click += btnNursesNotes_Click;
            // 
            // pnlProfile
            // 
            pnlProfile.BackColor = SystemColors.Control;
            pnlProfile.Controls.Add(panel9);
            pnlProfile.Controls.Add(panel8);
            pnlProfile.Controls.Add(panel7);
            pnlProfile.Controls.Add(panel3);
            pnlProfile.Controls.Add(button2);
            pnlProfile.Controls.Add(btnNursesNotes);
            pnlProfile.Controls.Add(btnMedication);
            pnlProfile.Location = new Point(223, 64);
            pnlProfile.Name = "pnlProfile";
            pnlProfile.Size = new Size(819, 533);
            pnlProfile.TabIndex = 18;
            // 
            // panel9
            // 
            panel9.BackColor = Color.White;
            panel9.Controls.Add(dgvCurrentMedications);
            panel9.Controls.Add(lblStatus);
            panel9.Controls.Add(label32);
            panel9.Controls.Add(label33);
            panel9.Location = new Point(450, 291);
            panel9.Name = "panel9";
            panel9.Size = new Size(352, 220);
            panel9.TabIndex = 73;
            // 
            // dgvCurrentMedications
            // 
            dgvCurrentMedications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCurrentMedications.Location = new Point(28, 43);
            dgvCurrentMedications.Name = "dgvCurrentMedications";
            dgvCurrentMedications.Size = new Size(295, 77);
            dgvCurrentMedications.TabIndex = 20;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(37, 168);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(15, 17);
            lblStatus.TabIndex = 19;
            lblStatus.Text = "0";
            // 
            // label32
            // 
            label32.AutoSize = true;
            label32.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label32.Location = new Point(18, 137);
            label32.Name = "label32";
            label32.Size = new Size(50, 17);
            label32.TabIndex = 18;
            label32.Text = "Status:";
            // 
            // label33
            // 
            label33.AutoSize = true;
            label33.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label33.Location = new Point(18, 17);
            label33.Name = "label33";
            label33.Size = new Size(137, 17);
            label33.TabIndex = 17;
            label33.Text = "Current Medications:";
            // 
            // panel8
            // 
            panel8.BackColor = Color.White;
            panel8.Controls.Add(label25);
            panel8.Controls.Add(lblAttending);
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
            // label25
            // 
            label25.AutoSize = true;
            label25.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label25.Location = new Point(127, 147);
            label25.Name = "label25";
            label25.Size = new Size(15, 17);
            label25.TabIndex = 24;
            label25.Text = "0";
            // 
            // lblAttending
            // 
            lblAttending.AutoSize = true;
            lblAttending.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAttending.Location = new Point(168, 113);
            lblAttending.Name = "lblAttending";
            lblAttending.Size = new Size(15, 17);
            lblAttending.TabIndex = 23;
            lblAttending.Text = "0";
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
            panel7.Controls.Add(lblDiagnosis);
            panel7.Controls.Add(label27);
            panel7.Controls.Add(label26);
            panel7.Location = new Point(13, 291);
            panel7.Name = "panel7";
            panel7.Size = new Size(420, 220);
            panel7.TabIndex = 72;
            // 
            // lblChiefComplaint
            // 
            lblChiefComplaint.AutoSize = true;
            lblChiefComplaint.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblChiefComplaint.Location = new Point(37, 168);
            lblChiefComplaint.Name = "lblChiefComplaint";
            lblChiefComplaint.Size = new Size(15, 17);
            lblChiefComplaint.TabIndex = 19;
            lblChiefComplaint.Text = "0";
            // 
            // lblDiagnosis
            // 
            lblDiagnosis.AutoSize = true;
            lblDiagnosis.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDiagnosis.Location = new Point(37, 43);
            lblDiagnosis.Name = "lblDiagnosis";
            lblDiagnosis.Size = new Size(15, 17);
            lblDiagnosis.TabIndex = 17;
            lblDiagnosis.Text = "0";
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label27.Location = new Point(18, 137);
            label27.Name = "label27";
            label27.Size = new Size(112, 17);
            label27.TabIndex = 18;
            label27.Text = "Chief Complaint:";
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label26.Location = new Point(18, 17);
            label26.Name = "label26";
            label26.Size = new Size(73, 17);
            label26.TabIndex = 17;
            label26.Text = "Diagnosis:";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(lblContactNo);
            panel3.Controls.Add(lblAddress);
            panel3.Controls.Add(lblBirthdate);
            panel3.Controls.Add(lblFullName);
            panel3.Controls.Add(lblAdmissionID);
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
            // lblContactNo
            // 
            lblContactNo.AutoSize = true;
            lblContactNo.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContactNo.Location = new Point(324, 83);
            lblContactNo.Name = "lblContactNo";
            lblContactNo.Size = new Size(15, 17);
            lblContactNo.TabIndex = 16;
            lblContactNo.Text = "0";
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
            // lblAdmissionID
            // 
            lblAdmissionID.AutoSize = true;
            lblAdmissionID.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAdmissionID.Location = new Point(142, 83);
            lblAdmissionID.Name = "lblAdmissionID";
            lblAdmissionID.Size = new Size(15, 17);
            lblAdmissionID.TabIndex = 12;
            lblAdmissionID.Text = "0";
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
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(717, 210);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(196, 23);
            dateTimePicker1.TabIndex = 68;
            // 
            // NursePatient
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1370, 749);
            Controls.Add(pnlProfile);
            Controls.Add(cmbWardFilter);
            Controls.Add(cmbStatusFilter);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(label2);
            Controls.Add(dgvPatients);
            Controls.Add(panel4);
            Controls.Add(panel1);
            Controls.Add(dateTimePicker1);
            Name = "NursePatient";
            Text = "NursePatient";
            WindowState = FormWindowState.Maximized;
            panel4.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).EndInit();
            pnlProfile.ResumeLayout(false);
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCurrentMedications).EndInit();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel4;
        private Button btnDashboard;
        private Button btnLogout;
        private Panel panel5;
        private Label label16;
        private Panel panel6;
        private Button btnNursesNotess;
        private Button btnMedicationss;
        private Button button8;
        private Button btnPatient;
        private Panel panel1;
        private Label label1;
        private DataGridView dgvPatients;
        private Label label2;
        private TextBox txtSearch;
        private Button btnSearch;
        private ComboBox cmbStatusFilter;
        private ComboBox cmbWardFilter;
        private Button button2;
        private Button btnMedication;
        private Button btnNursesNotes;
        private Panel pnlProfile;
        private Panel panel7;
        private Panel panel3;
        private Label label3;
        private Label lblAgeSex;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label15;
        private Panel panel8;
        private Label label25;
        private Label lblAttending;
        private Label lblAdmissionDate;
        private Label lblRoomBed;
        private Label label21;
        private Label label20;
        private Label label19;
        private Label label18;
        private Label label17;
        private Label lblContactNo;
        private Label lblAddress;
        private Label lblBirthdate;
        private Label lblFullName;
        private Label lblAdmissionID;
        private Panel panel9;
        private DataGridView dgvCurrentMedications;
        private Label lblStatus;
        private Label label32;
        private Label label33;
        private Label lblChiefComplaint;
        private Label lblDiagnosis;
        private Label label27;
        private Label label26;
        private DateTimePicker dateTimePicker1;
    }
}