namespace Hospital2.UI
{
    partial class AdminDashBoard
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
            button1 = new Button();
            panel1 = new Panel();
            btnMedications = new Button();
            btnServices = new Button();
            btnDischarge = new Button();
            btnDiagnosis = new Button();
            btnLogout = new Button();
            panel4 = new Panel();
            label3 = new Label();
            panel2 = new Panel();
            btnRoom = new Button();
            btnPatient = new Button();
            panel3 = new Panel();
            lblAvailableRoomCount = new Label();
            dgvAvailableRooms = new DataGridView();
            panel8 = new Panel();
            lblER = new Label();
            label6 = new Label();
            panel7 = new Panel();
            lblICU = new Label();
            label5 = new Label();
            panel5 = new Panel();
            lblAdmitted = new Label();
            label4 = new Label();
            panel6 = new Panel();
            lblTotalPatients = new Label();
            label1 = new Label();
            label2 = new Label();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAvailableRooms).BeginInit();
            panel8.SuspendLayout();
            panel7.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            SuspendLayout();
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
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 0, 64);
            panel1.Controls.Add(btnMedications);
            panel1.Controls.Add(btnServices);
            panel1.Controls.Add(btnDischarge);
            panel1.Controls.Add(btnDiagnosis);
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(btnRoom);
            panel1.Controls.Add(btnPatient);
            panel1.Controls.Add(button1);
            panel1.Location = new Point(0, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(116, 759);
            panel1.TabIndex = 0;
            // 
            // btnMedications
            // 
            btnMedications.BackColor = Color.FromArgb(0, 0, 64);
            btnMedications.FlatStyle = FlatStyle.Popup;
            btnMedications.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMedications.ForeColor = Color.White;
            btnMedications.Location = new Point(0, 289);
            btnMedications.Name = "btnMedications";
            btnMedications.Size = new Size(116, 41);
            btnMedications.TabIndex = 7;
            btnMedications.Text = "Medications";
            btnMedications.UseVisualStyleBackColor = false;
            // 
            // btnServices
            // 
            btnServices.BackColor = Color.FromArgb(0, 0, 64);
            btnServices.FlatStyle = FlatStyle.Popup;
            btnServices.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnServices.ForeColor = Color.White;
            btnServices.Location = new Point(0, 252);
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
            btnDischarge.Location = new Point(0, 214);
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
            btnDiagnosis.Location = new Point(3, 175);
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
            panel4.Controls.Add(label3);
            panel4.Location = new Point(150, 116);
            panel4.Name = "panel4";
            panel4.Size = new Size(147, 104);
            panel4.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Narrow", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(21, 20);
            label3.Name = "label3";
            label3.Size = new Size(110, 29);
            label3.TabIndex = 0;
            label3.Text = "Hi, Admin!";
            // 
            // panel2
            // 
            panel2.Location = new Point(122, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(200, 79);
            panel2.TabIndex = 1;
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
            // panel3
            // 
            panel3.BackColor = SystemColors.ActiveBorder;
            panel3.Controls.Add(lblAvailableRoomCount);
            panel3.Location = new Point(115, -1);
            panel3.Name = "panel3";
            panel3.Size = new Size(1269, 66);
            panel3.TabIndex = 1;
            // 
            // lblAvailableRoomCount
            // 
            lblAvailableRoomCount.AutoSize = true;
            lblAvailableRoomCount.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAvailableRoomCount.Location = new Point(7, 10);
            lblAvailableRoomCount.Name = "lblAvailableRoomCount";
            lblAvailableRoomCount.Size = new Size(154, 37);
            lblAvailableRoomCount.TabIndex = 4;
            lblAvailableRoomCount.Text = "Hi, Admin!";
            // 
            // dgvAvailableRooms
            // 
            dgvAvailableRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAvailableRooms.Location = new Point(151, 415);
            dgvAvailableRooms.Name = "dgvAvailableRooms";
            dgvAvailableRooms.Size = new Size(1170, 250);
            dgvAvailableRooms.TabIndex = 36;
            // 
            // panel8
            // 
            panel8.BackColor = SystemColors.ActiveBorder;
            panel8.Controls.Add(lblER);
            panel8.Controls.Add(label6);
            panel8.Location = new Point(1015, 105);
            panel8.Name = "panel8";
            panel8.Size = new Size(209, 175);
            panel8.TabIndex = 35;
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
            // panel7
            // 
            panel7.BackColor = SystemColors.ActiveBorder;
            panel7.Controls.Add(lblICU);
            panel7.Controls.Add(label5);
            panel7.Location = new Point(728, 105);
            panel7.Name = "panel7";
            panel7.Size = new Size(209, 175);
            panel7.TabIndex = 34;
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
            label5.Location = new Point(44, 21);
            label5.Name = "label5";
            label5.Size = new Size(120, 25);
            label5.TabIndex = 2;
            label5.Text = "ICU Patients";
            // 
            // panel5
            // 
            panel5.BackColor = SystemColors.ActiveBorder;
            panel5.Controls.Add(lblAdmitted);
            panel5.Controls.Add(label4);
            panel5.Location = new Point(440, 105);
            panel5.Name = "panel5";
            panel5.Size = new Size(209, 175);
            panel5.TabIndex = 33;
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
            // panel6
            // 
            panel6.BackColor = SystemColors.ActiveBorder;
            panel6.Controls.Add(lblTotalPatients);
            panel6.Controls.Add(label1);
            panel6.Location = new Point(153, 105);
            panel6.Name = "panel6";
            panel6.Size = new Size(209, 175);
            panel6.TabIndex = 32;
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
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(34, 21);
            label1.Name = "label1";
            label1.Size = new Size(131, 25);
            label1.TabIndex = 0;
            label1.Text = "Total Patients";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(130, 371);
            label2.Name = "label2";
            label2.Size = new Size(192, 32);
            label2.TabIndex = 31;
            label2.Text = "Available Room";
            // 
            // AdminDashBoard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1370, 749);
            Controls.Add(dgvAvailableRooms);
            Controls.Add(panel8);
            Controls.Add(panel7);
            Controls.Add(panel5);
            Controls.Add(panel6);
            Controls.Add(label2);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Name = "AdminDashBoard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AdminDashBoard";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAvailableRooms).EndInit();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Panel panel1;
        private Panel panel2;
        private Button btnRoom;
        private Button btnPatient;
        private Panel panel3;
        private Panel panel4;
        private Label label3;
        private Label lblAvailableRoomCount;
        private Button btnLogout;
        private Button btnDiagnosis;
        private Button btnDischarge;
        private Button btnServices;
        private Button btnMedications;
        private DataGridView dgvAvailableRooms;
        private Panel panel8;
        private Label lblER;
        private Label label6;
        private Panel panel7;
        private Label lblICU;
        private Label label5;
        private Panel panel5;
        private Label lblAdmitted;
        private Label label4;
        private Panel panel6;
        private Label lblTotalPatients;
        private Label label1;
        private Label label2;
    }
}