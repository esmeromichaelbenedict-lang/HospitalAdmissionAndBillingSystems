namespace HospitalUI.UI.AdminDiagnosisUI
{
    partial class AdminDiagnosisUI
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
            Panel = new Panel();
            btnAdd = new Button();
            label6 = new Label();
            cmbFrequency = new ComboBox();
            cmbRoute = new ComboBox();
            cmbDose = new ComboBox();
            label9 = new Label();
            label10 = new Label();
            label12 = new Label();
            label14 = new Label();
            Medications = new Label();
            panel8 = new Panel();
            lblAllergies = new Label();
            lblAttendingPhysician = new Label();
            label21 = new Label();
            label18 = new Label();
            label20 = new Label();
            lblAdmissionDate = new Label();
            label17 = new Label();
            lblRoomBed = new Label();
            label19 = new Label();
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
            btnSearch = new Button();
            txtSearch = new TextBox();
            dgvPatientList = new DataGridView();
            label2 = new Label();
            panel4 = new Panel();
            btnDashboard = new Button();
            btnLogout = new Button();
            panel5 = new Panel();
            label16 = new Label();
            panel6 = new Panel();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            btnPatient = new Button();
            panel1 = new Panel();
            label1 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            Panel.SuspendLayout();
            panel8.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPatientList).BeginInit();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // Panel
            // 
            Panel.BackColor = Color.White;
            Panel.Controls.Add(textBox2);
            Panel.Controls.Add(textBox1);
            Panel.Controls.Add(btnAdd);
            Panel.Controls.Add(label6);
            Panel.Controls.Add(cmbFrequency);
            Panel.Controls.Add(cmbRoute);
            Panel.Controls.Add(cmbDose);
            Panel.Controls.Add(label9);
            Panel.Controls.Add(label10);
            Panel.Controls.Add(label12);
            Panel.Controls.Add(label14);
            Panel.Controls.Add(Medications);
            Panel.Location = new Point(986, 177);
            Panel.Name = "Panel";
            Panel.Size = new Size(372, 404);
            Panel.TabIndex = 84;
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
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(27, 242);
            label6.Name = "label6";
            label6.Size = new Size(107, 17);
            label6.TabIndex = 29;
            label6.Text = "Diagnosis Notes:";
            // 
            // cmbFrequency
            // 
            cmbFrequency.FormattingEnabled = true;
            cmbFrequency.Location = new Point(152, 207);
            cmbFrequency.Name = "cmbFrequency";
            cmbFrequency.Size = new Size(182, 23);
            cmbFrequency.TabIndex = 28;
            // 
            // cmbRoute
            // 
            cmbRoute.FormattingEnabled = true;
            cmbRoute.Location = new Point(152, 169);
            cmbRoute.Name = "cmbRoute";
            cmbRoute.Size = new Size(182, 23);
            cmbRoute.TabIndex = 27;
            // 
            // cmbDose
            // 
            cmbDose.FormattingEnabled = true;
            cmbDose.Location = new Point(152, 132);
            cmbDose.Name = "cmbDose";
            cmbDose.Size = new Size(182, 23);
            cmbDose.TabIndex = 26;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(27, 208);
            label9.Name = "label9";
            label9.Size = new Size(56, 17);
            label9.TabIndex = 20;
            label9.Text = "Severity:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(3, 2);
            label10.Name = "label10";
            label10.Size = new Size(271, 32);
            label10.TabIndex = 17;
            label10.Text = "Diagnosis Information";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(27, 170);
            label12.Name = "label12";
            label12.Size = new Size(123, 17);
            label12.TabIndex = 19;
            label12.Text = "Attending Physician:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.Location = new Point(27, 76);
            label14.Name = "label14";
            label14.Size = new Size(68, 17);
            label14.TabIndex = 17;
            label14.Text = "Diagnosis:";
            // 
            // Medications
            // 
            Medications.AutoSize = true;
            Medications.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Medications.Location = new Point(27, 133);
            Medications.Name = "Medications";
            Medications.Size = new Size(99, 17);
            Medications.TabIndex = 18;
            Medications.Text = "Diagnosis Type:";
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
            panel8.TabIndex = 83;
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
            panel2.TabIndex = 82;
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
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(0, 0, 64);
            btnSearch.FlatStyle = FlatStyle.Popup;
            btnSearch.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(635, 124);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(136, 41);
            btnSearch.TabIndex = 81;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(208, 134);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(408, 23);
            txtSearch.TabIndex = 80;
            // 
            // dgvPatientList
            // 
            dgvPatientList.BackgroundColor = Color.White;
            dgvPatientList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPatientList.Location = new Point(208, 177);
            dgvPatientList.Name = "dgvPatientList";
            dgvPatientList.Size = new Size(760, 187);
            dgvPatientList.TabIndex = 79;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(141, 79);
            label2.Name = "label2";
            label2.Size = new Size(126, 32);
            label2.TabIndex = 78;
            label2.Text = "Diagnosis";
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(0, 0, 64);
            panel4.Controls.Add(button2);
            panel4.Controls.Add(button1);
            panel4.Controls.Add(btnDashboard);
            panel4.Controls.Add(btnLogout);
            panel4.Controls.Add(panel5);
            panel4.Controls.Add(panel6);
            panel4.Controls.Add(button6);
            panel4.Controls.Add(button7);
            panel4.Controls.Add(button8);
            panel4.Controls.Add(btnPatient);
            panel4.Location = new Point(-1, -2);
            panel4.Name = "panel4";
            panel4.Size = new Size(136, 752);
            panel4.TabIndex = 77;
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
            // button6
            // 
            button6.BackColor = Color.FromArgb(0, 0, 0, 64);
            button6.FlatStyle = FlatStyle.Popup;
            button6.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button6.ForeColor = Color.White;
            button6.Location = new Point(0, 217);
            button6.Name = "button6";
            button6.Size = new Size(136, 41);
            button6.TabIndex = 1;
            button6.Text = "Medication";
            button6.UseVisualStyleBackColor = false;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(0, 0, 64);
            button7.FlatStyle = FlatStyle.Popup;
            button7.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button7.ForeColor = Color.White;
            button7.Location = new Point(0, 179);
            button7.Name = "button7";
            button7.Size = new Size(136, 41);
            button7.TabIndex = 1;
            button7.Text = "Room";
            button7.UseVisualStyleBackColor = false;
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
            // 
            // btnPatient
            // 
            btnPatient.BackColor = Color.FromArgb(0, 0, 64);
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
            panel1.TabIndex = 76;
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
            // textBox1
            // 
            textBox1.Location = new Point(152, 44);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(182, 82);
            textBox1.TabIndex = 77;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(152, 236);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(182, 64);
            textBox2.TabIndex = 78;
            // 
            // button1
            // 
            button1.BackColor = Color.MidnightBlue;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(0, 257);
            button1.Name = "button1";
            button1.Size = new Size(136, 41);
            button1.TabIndex = 4;
            button1.Text = "Diagnosis";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(0, 0, 0, 64);
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.White;
            button2.Location = new Point(0, 297);
            button2.Name = "button2";
            button2.Size = new Size(136, 41);
            button2.TabIndex = 5;
            button2.Text = "Services";
            button2.UseVisualStyleBackColor = false;
            // 
            // AdminDiagnosisUI
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1370, 749);
            Controls.Add(Panel);
            Controls.Add(panel8);
            Controls.Add(panel2);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(dgvPatientList);
            Controls.Add(label2);
            Controls.Add(panel4);
            Controls.Add(panel1);
            Name = "AdminDiagnosisUI";
            Text = "AdminDiagnosisUI";
            Panel.ResumeLayout(false);
            Panel.PerformLayout();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPatientList).EndInit();
            panel4.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel Panel;
        private TextBox textBox1;
        private Button btnAdd;
        private Label label6;
        private ComboBox cmbFrequency;
        private ComboBox cmbRoute;
        private ComboBox cmbDose;
        private Label label9;
        private Label label10;
        private Label label12;
        private Label label14;
        private Label Medications;
        private Panel panel8;
        private Label lblAllergies;
        private Label lblAttendingPhysician;
        private Label label21;
        private Label label18;
        private Label label20;
        private Label lblAdmissionDate;
        private Label label17;
        private Label lblRoomBed;
        private Label label19;
        private Panel panel2;
        private Label label11;
        private Label label4;
        private Label lblBirthdate;
        private Label lblFullName;
        private Label lblAgeSex;
        private Label lblAdmissionId;
        private Label label5;
        private Label label3;
        private Label label7;
        private Button btnSearch;
        private TextBox txtSearch;
        private DataGridView dgvPatientList;
        private Label label2;
        private Panel panel4;
        private Button btnDashboard;
        private Button btnLogout;
        private Panel panel5;
        private Label label16;
        private Panel panel6;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button btnPatient;
        private Panel panel1;
        private Label label1;
        private TextBox textBox2;
        private Button button1;
        private Button button2;
    }
}