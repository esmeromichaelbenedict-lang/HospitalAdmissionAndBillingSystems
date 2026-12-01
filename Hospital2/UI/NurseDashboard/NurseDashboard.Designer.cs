namespace Hospital2.UI.NurseDashboard
{
    partial class NurseDashboard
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
            panel4 = new Panel();
            btnDashboard = new Button();
            btnLogout = new Button();
            panel5 = new Panel();
            label16 = new Label();
            panel6 = new Panel();
            button6 = new Button();
            button7 = new Button();
            btnAddPatient = new Button();
            btnPatient = new Button();
            panel1 = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            lblTotalPatients = new Label();
            label3 = new Label();
            panel3 = new Panel();
            lblAdmitted = new Label();
            label4 = new Label();
            panel7 = new Panel();
            lblICU = new Label();
            label5 = new Label();
            panel8 = new Panel();
            lblER = new Label();
            label6 = new Label();
            dgvMedicationDue = new DataGridView();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel7.SuspendLayout();
            panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicationDue).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(149, 409);
            label2.Name = "label2";
            label2.Size = new Size(196, 32);
            label2.TabIndex = 25;
            label2.Text = "Medication Due";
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
            panel4.Controls.Add(btnAddPatient);
            panel4.Controls.Add(btnPatient);
            panel4.Location = new Point(-1, -2);
            panel4.Name = "panel4";
            panel4.Size = new Size(136, 752);
            panel4.TabIndex = 24;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.MidnightBlue;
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
            btnLogout.Click += btnLogout_Click_1;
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
            button7.BackColor = Color.FromArgb(0, 0, 64);
            button7.FlatStyle = FlatStyle.Popup;
            button7.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button7.ForeColor = Color.White;
            button7.Location = new Point(0, 179);
            button7.Name = "button7";
            button7.Size = new Size(136, 41);
            button7.TabIndex = 1;
            button7.Text = "Medication";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // btnAddPatient
            // 
            btnAddPatient.BackColor = Color.FromArgb(0, 0, 64);
            btnAddPatient.FlatStyle = FlatStyle.Popup;
            btnAddPatient.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddPatient.ForeColor = Color.White;
            btnAddPatient.Location = new Point(0, 141);
            btnAddPatient.Name = "btnAddPatient";
            btnAddPatient.Size = new Size(136, 41);
            btnAddPatient.TabIndex = 1;
            btnAddPatient.Text = "Add Patient";
            btnAddPatient.UseVisualStyleBackColor = false;
            btnAddPatient.Click += btnAddPatient_Click;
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
            panel1.Controls.Add(label1);
            panel1.Location = new Point(121, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1250, 70);
            panel1.TabIndex = 23;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 20);
            label1.Name = "label1";
            label1.Size = new Size(138, 32);
            label1.TabIndex = 0;
            label1.Text = "Dashboard";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ActiveBorder;
            panel2.Controls.Add(lblTotalPatients);
            panel2.Controls.Add(label3);
            panel2.Location = new Point(170, 134);
            panel2.Name = "panel2";
            panel2.Size = new Size(209, 175);
            panel2.TabIndex = 26;
            // 
            // lblTotalPatients
            // 
            lblTotalPatients.AutoSize = true;
            lblTotalPatients.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalPatients.Location = new Point(88, 75);
            lblTotalPatients.Name = "lblTotalPatients";
            lblTotalPatients.Size = new Size(19, 21);
            lblTotalPatients.TabIndex = 1;
            lblTotalPatients.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(34, 21);
            label3.Name = "label3";
            label3.Size = new Size(131, 25);
            label3.TabIndex = 0;
            label3.Text = "Total Patients";
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ActiveBorder;
            panel3.Controls.Add(lblAdmitted);
            panel3.Controls.Add(label4);
            panel3.Location = new Point(457, 134);
            panel3.Name = "panel3";
            panel3.Size = new Size(209, 175);
            panel3.TabIndex = 27;
            // 
            // lblAdmitted
            // 
            lblAdmitted.AutoSize = true;
            lblAdmitted.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAdmitted.Location = new Point(93, 76);
            lblAdmitted.Name = "lblAdmitted";
            lblAdmitted.Size = new Size(19, 21);
            lblAdmitted.TabIndex = 2;
            lblAdmitted.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(50, 21);
            label4.Name = "label4";
            label4.Size = new Size(95, 25);
            label4.TabIndex = 1;
            label4.Text = "Admitted";
            // 
            // panel7
            // 
            panel7.BackColor = SystemColors.ActiveBorder;
            panel7.Controls.Add(lblICU);
            panel7.Controls.Add(label5);
            panel7.Location = new Point(745, 134);
            panel7.Name = "panel7";
            panel7.Size = new Size(209, 175);
            panel7.TabIndex = 28;
            // 
            // lblICU
            // 
            lblICU.AutoSize = true;
            lblICU.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblICU.Location = new Point(98, 75);
            lblICU.Name = "lblICU";
            lblICU.Size = new Size(19, 21);
            lblICU.TabIndex = 3;
            lblICU.Text = "0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(43, 21);
            label5.Name = "label5";
            label5.Size = new Size(120, 25);
            label5.TabIndex = 2;
            label5.Text = "ICU Patients";
            // 
            // panel8
            // 
            panel8.BackColor = SystemColors.ActiveBorder;
            panel8.Controls.Add(lblER);
            panel8.Controls.Add(label6);
            panel8.Location = new Point(1032, 134);
            panel8.Name = "panel8";
            panel8.Size = new Size(209, 175);
            panel8.TabIndex = 29;
            // 
            // lblER
            // 
            lblER.AutoSize = true;
            lblER.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblER.Location = new Point(100, 75);
            lblER.Name = "lblER";
            lblER.Size = new Size(19, 21);
            lblER.TabIndex = 4;
            lblER.Text = "0";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(48, 21);
            label6.Name = "label6";
            label6.Size = new Size(110, 25);
            label6.TabIndex = 3;
            label6.Text = "ER Patients";
            // 
            // dgvMedicationDue
            // 
            dgvMedicationDue.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMedicationDue.Location = new Point(168, 444);
            dgvMedicationDue.Name = "dgvMedicationDue";
            dgvMedicationDue.Size = new Size(1170, 250);
            dgvMedicationDue.TabIndex = 30;
            // 
            // NurseDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1370, 749);
            Controls.Add(dgvMedicationDue);
            Controls.Add(panel8);
            Controls.Add(panel7);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(label2);
            Controls.Add(panel4);
            Controls.Add(panel1);
            Name = "NurseDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NurseDashboard";
            WindowState = FormWindowState.Maximized;
            panel4.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicationDue).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Panel panel4;
        private Button btnDashboard;
        private Button btnLogout;
        private Panel panel5;
        private Label label16;
        private Panel panel6;
        private Button button6;
        private Button button7;
        private Button btnAddPatient;
        private Button btnPatient;
        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private Panel panel3;
        private Label lblTotalPatients;
        private Label label3;
        private Label label4;
        private Panel panel7;
        private Label label5;
        private Panel panel8;
        private Label label6;
        private DataGridView dgvMedicationDue;
        private Label lblAdmitted;
        private Label lblICU;
        private Label lblER;
    }
}