namespace HospitalUI.UI.NursesNotes
{
    partial class NursesNotes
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
            label1 = new Label();
            btnDashboard = new Button();
            btnPatient = new Button();
            pnlNursesNotes = new Panel();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            dgvNursesNotes = new DataGridView();
            dgvPatientList = new DataGridView();
            btnAddNotes = new Button();
            dateTimePicker = new DateTimePicker();
            btnSearch = new Button();
            txtSearch = new TextBox();
            label2 = new Label();
            btnAddPatient = new Button();
            btnNotes = new Button();
            btnLogout = new Button();
            btnMedication = new Button();
            pnlNursesNotes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNursesNotes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPatientList).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(33, 25);
            label1.Name = "label1";
            label1.Size = new Size(445, 54);
            label1.TabIndex = 0;
            label1.Text = "Welcome back, Nurse!";
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.RoyalBlue;
            btnDashboard.FlatStyle = FlatStyle.Popup;
            btnDashboard.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.Black;
            btnDashboard.Location = new Point(0, 97);
            btnDashboard.Margin = new Padding(4, 5, 4, 5);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(175, 63);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Visible = false;
            // 
            // btnPatient
            // 
            btnPatient.BackColor = Color.DarkGray;
            btnPatient.FlatStyle = FlatStyle.Popup;
            btnPatient.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPatient.ForeColor = Color.Black;
            btnPatient.Location = new Point(0, 159);
            btnPatient.Margin = new Padding(4, 5, 4, 5);
            btnPatient.Name = "btnPatient";
            btnPatient.Size = new Size(175, 58);
            btnPatient.TabIndex = 2;
            btnPatient.Text = "Patient";
            btnPatient.UseVisualStyleBackColor = false;
            // 
            // pnlNursesNotes
            // 
            pnlNursesNotes.BackColor = SystemColors.Control;
            pnlNursesNotes.Controls.Add(label5);
            pnlNursesNotes.Controls.Add(label4);
            pnlNursesNotes.Controls.Add(label3);
            pnlNursesNotes.Controls.Add(dgvNursesNotes);
            pnlNursesNotes.Controls.Add(dgvPatientList);
            pnlNursesNotes.Controls.Add(btnAddNotes);
            pnlNursesNotes.Controls.Add(dateTimePicker);
            pnlNursesNotes.Controls.Add(btnSearch);
            pnlNursesNotes.Controls.Add(txtSearch);
            pnlNursesNotes.Controls.Add(label2);
            pnlNursesNotes.Location = new Point(176, 97);
            pnlNursesNotes.Name = "pnlNursesNotes";
            pnlNursesNotes.Size = new Size(1585, 958);
            pnlNursesNotes.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.ControlDark;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(1445, 445);
            label5.Name = "label5";
            label5.Size = new Size(63, 28);
            label5.TabIndex = 9;
            label5.Text = "Nurse";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.ControlDark;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(692, 445);
            label4.Name = "label4";
            label4.Size = new Size(64, 28);
            label4.TabIndex = 8;
            label4.Text = "Notes";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ControlDark;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(27, 445);
            label3.Name = "label3";
            label3.Size = new Size(54, 28);
            label3.TabIndex = 7;
            label3.Text = "Time";
            // 
            // dgvNursesNotes
            // 
            dgvNursesNotes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNursesNotes.Location = new Point(7, 426);
            dgvNursesNotes.Name = "dgvNursesNotes";
            dgvNursesNotes.RowHeadersWidth = 51;
            dgvNursesNotes.Size = new Size(1548, 494);
            dgvNursesNotes.TabIndex = 6;
            // 
            // dgvPatientList
            // 
            dgvPatientList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPatientList.Location = new Point(7, 156);
            dgvPatientList.Name = "dgvPatientList";
            dgvPatientList.RowHeadersWidth = 51;
            dgvPatientList.Size = new Size(1548, 249);
            dgvPatientList.TabIndex = 5;
            // 
            // btnAddNotes
            // 
            btnAddNotes.BackColor = Color.DarkGray;
            btnAddNotes.FlatStyle = FlatStyle.Popup;
            btnAddNotes.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddNotes.Location = new Point(1429, 87);
            btnAddNotes.Name = "btnAddNotes";
            btnAddNotes.Size = new Size(126, 34);
            btnAddNotes.TabIndex = 4;
            btnAddNotes.Text = "Add Notes";
            btnAddNotes.UseVisualStyleBackColor = false;
            // 
            // dateTimePicker
            // 
            dateTimePicker.CalendarMonthBackground = Color.DarkGray;
            dateTimePicker.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker.Location = new Point(1080, 87);
            dateTimePicker.Name = "dateTimePicker";
            dateTimePicker.Size = new Size(333, 34);
            dateTimePicker.TabIndex = 3;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.Silver;
            btnSearch.FlatStyle = FlatStyle.Popup;
            btnSearch.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(891, 70);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(126, 38);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(7, 70);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(878, 38);
            txtSearch.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(7, 4);
            label2.Name = "label2";
            label2.Size = new Size(205, 41);
            label2.TabIndex = 0;
            label2.Text = "Nurses Notes";
            // 
            // btnAddPatient
            // 
            btnAddPatient.BackColor = Color.DarkGray;
            btnAddPatient.FlatStyle = FlatStyle.Popup;
            btnAddPatient.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddPatient.ForeColor = Color.Black;
            btnAddPatient.Location = new Point(0, 216);
            btnAddPatient.Margin = new Padding(4, 5, 4, 5);
            btnAddPatient.Name = "btnAddPatient";
            btnAddPatient.Size = new Size(175, 58);
            btnAddPatient.TabIndex = 8;
            btnAddPatient.Text = "Add Patient";
            btnAddPatient.UseVisualStyleBackColor = false;
            // 
            // btnNotes
            // 
            btnNotes.BackColor = Color.DarkGray;
            btnNotes.FlatStyle = FlatStyle.Popup;
            btnNotes.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNotes.ForeColor = Color.Black;
            btnNotes.Location = new Point(0, 329);
            btnNotes.Margin = new Padding(4, 5, 4, 5);
            btnNotes.Name = "btnNotes";
            btnNotes.Size = new Size(175, 58);
            btnNotes.TabIndex = 10;
            btnNotes.Text = "NursesNotes";
            btnNotes.UseVisualStyleBackColor = false;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(192, 0, 0);
            btnLogout.FlatStyle = FlatStyle.Popup;
            btnLogout.Font = new Font("Arial Narrow", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(0, 831);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(175, 58);
            btnLogout.TabIndex = 12;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnMedication
            // 
            btnMedication.BackColor = Color.DarkGray;
            btnMedication.FlatStyle = FlatStyle.Popup;
            btnMedication.Font = new Font("Arial Narrow", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMedication.Location = new Point(0, 272);
            btnMedication.Name = "btnMedication";
            btnMedication.Size = new Size(175, 58);
            btnMedication.TabIndex = 13;
            btnMedication.Text = "Medication";
            btnMedication.UseVisualStyleBackColor = false;
            // 
            // NursesNotes
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(1761, 1055);
            Controls.Add(btnMedication);
            Controls.Add(btnLogout);
            Controls.Add(btnNotes);
            Controls.Add(btnAddPatient);
            Controls.Add(pnlNursesNotes);
            Controls.Add(btnPatient);
            Controls.Add(btnDashboard);
            Controls.Add(label1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "NursesNotes";
            Text = "NursesNotes";
            pnlNursesNotes.ResumeLayout(false);
            pnlNursesNotes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNursesNotes).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPatientList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnDashboard;
        private Button btnPatient;
        private Button button8;
        private Button button7;
        private Button button6;
        private Panel pnlNursesNotes;
        private Label label2;
        private TextBox txtSearch;
        private Button btnSearch;
        private DateTimePicker dateTimePicker;
        private DataGridView dgvPatientList;
        private Button btnAddNotes;
        private Label label5;
        private Label label4;
        private Label label3;
        private DataGridView dgvNursesNotes;
        private Button btnAddPatient;
        private Button button3;
        private Button btnNotes;
        private Button btnLogout;
        private Button btnMedication;
    }
}