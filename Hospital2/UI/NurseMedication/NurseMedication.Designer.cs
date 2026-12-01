namespace HospitalUI.UI.NurseMedication
{
    partial class NurseMedication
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
            dgvMedications = new DataGridView();
            dtpFilterDate = new DateTimePicker();
            btnSearch = new Button();
            txtSearch = new TextBox();
            label1 = new Label();
            dgvPatients = new DataGridView();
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
            label3 = new Label();
            pnlGive = new Panel();
            panel3 = new Panel();
            btnGive = new Button();
            cmbNurse = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            dtpGiveDateTime = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)dgvMedications).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).BeginInit();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel1.SuspendLayout();
            pnlGive.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(23, 27);
            label2.Name = "label2";
            label2.Size = new Size(331, 41);
            label2.TabIndex = 0;
            label2.Text = "Welcome Back, Nurse!";
            // 
            // dgvMedications
            // 
            dgvMedications.BackgroundColor = Color.White;
            dgvMedications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMedications.Location = new Point(170, 435);
            dgvMedications.Name = "dgvMedications";
            dgvMedications.Size = new Size(1163, 250);
            dgvMedications.TabIndex = 85;
            // 
            // dtpFilterDate
            // 
            dtpFilterDate.Location = new Point(1105, 210);
            dtpFilterDate.Name = "dtpFilterDate";
            dtpFilterDate.Size = new Size(228, 23);
            dtpFilterDate.TabIndex = 83;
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
            btnSearch.TabIndex = 82;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(170, 149);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(408, 23);
            txtSearch.TabIndex = 81;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(141, 79);
            label1.Name = "label1";
            label1.Size = new Size(143, 32);
            label1.TabIndex = 80;
            label1.Text = "Medication";
            // 
            // dgvPatients
            // 
            dgvPatients.BackgroundColor = Color.White;
            dgvPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPatients.Location = new Point(170, 239);
            dgvPatients.Name = "dgvPatients";
            dgvPatients.Size = new Size(1163, 178);
            dgvPatients.TabIndex = 79;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(0, 0, 64);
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
            panel4.TabIndex = 78;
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
            // button6
            // 
            button6.BackColor = Color.FromArgb(0, 0, 64);
            button6.FlatStyle = FlatStyle.Popup;
            button6.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button6.ForeColor = Color.White;
            button6.Location = new Point(0, 217);
            button6.Name = "button6";
            button6.Size = new Size(136, 41);
            button6.TabIndex = 1;
            button6.Text = "Nurses Notes";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.MidnightBlue;
            button7.FlatStyle = FlatStyle.Popup;
            button7.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button7.ForeColor = Color.White;
            button7.Location = new Point(0, 179);
            button7.Name = "button7";
            button7.Size = new Size(136, 41);
            button7.TabIndex = 1;
            button7.Text = "Medication";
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
            button8.Click += button8_Click;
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
            btnPatient.Click += btnPatient_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveBorder;
            panel1.Controls.Add(label3);
            panel1.Location = new Point(121, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1250, 70);
            panel1.TabIndex = 77;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(20, 20);
            label3.Name = "label3";
            label3.Size = new Size(82, 32);
            label3.TabIndex = 0;
            label3.Text = "Nurse";
            // 
            // pnlGive
            // 
            pnlGive.Controls.Add(panel3);
            pnlGive.Location = new Point(579, 239);
            pnlGive.Name = "pnlGive";
            pnlGive.Size = new Size(346, 268);
            pnlGive.TabIndex = 86;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(btnGive);
            panel3.Controls.Add(cmbNurse);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(dtpGiveDateTime);
            panel3.Location = new Point(30, 19);
            panel3.Name = "panel3";
            panel3.Size = new Size(288, 229);
            panel3.TabIndex = 10;
            // 
            // btnGive
            // 
            btnGive.BackColor = Color.FromArgb(0, 0, 64);
            btnGive.FlatStyle = FlatStyle.Popup;
            btnGive.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGive.ForeColor = Color.White;
            btnGive.Location = new Point(72, 164);
            btnGive.Name = "btnGive";
            btnGive.Size = new Size(136, 41);
            btnGive.TabIndex = 87;
            btnGive.Text = "Give";
            btnGive.UseVisualStyleBackColor = false;
            // 
            // cmbNurse
            // 
            cmbNurse.FormattingEnabled = true;
            cmbNurse.Location = new Point(20, 116);
            cmbNurse.Name = "cmbNurse";
            cmbNurse.Size = new Size(254, 23);
            cmbNurse.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 98);
            label6.Name = "label6";
            label6.Size = new Size(43, 15);
            label6.TabIndex = 7;
            label6.Text = "Nurse*";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 14);
            label5.Name = "label5";
            label5.Size = new Size(73, 15);
            label5.TabIndex = 1;
            label5.Text = "Date / Time*";
            // 
            // dtpGiveDateTime
            // 
            dtpGiveDateTime.Location = new Point(20, 41);
            dtpGiveDateTime.Name = "dtpGiveDateTime";
            dtpGiveDateTime.Size = new Size(254, 23);
            dtpGiveDateTime.TabIndex = 2;
            // 
            // NurseMedication
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1370, 749);
            Controls.Add(pnlGive);
            Controls.Add(dgvMedications);
            Controls.Add(dtpFilterDate);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(label1);
            Controls.Add(dgvPatients);
            Controls.Add(panel4);
            Controls.Add(panel1);
            Name = "NurseMedication";
            Text = "NurseMedication";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dgvMedications).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).EndInit();
            panel4.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlGive.ResumeLayout(false);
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
        private Button btnPatient;
        private Panel panel1;
        private Label label2;
        private DataGridView dgvMedications;
        private DateTimePicker dtpFilterDate;
        private Button btnSearch;
        private TextBox txtSearch;
        private Label label1;
        private DataGridView dgvPatients;
        private Button button6;
        private Button button7;
        private Button button8;
        private Label label3;
        private Panel pnlGive;
        private Panel panel3;
        private Label label5;
        private DateTimePicker dtpGiveDateTime;
        private Button btnGive;
        private ComboBox cmbNurse;
        private Label label6;
    }
}