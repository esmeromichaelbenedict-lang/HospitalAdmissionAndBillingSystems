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
            btnSearch = new Button();
            txtSearch = new TextBox();
            label2 = new Label();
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
            label1 = new Label();
            dtpFilterDate = new DateTimePicker();
            btnAddNotes = new Button();
            dgvNotes = new DataGridView();
            pnlAddNote = new Panel();
            btnAddNote = new Button();
            btnCancel = new Button();
            panel7 = new Panel();
            txtResponse = new TextBox();
            txtAction = new TextBox();
            txtData = new TextBox();
            label9 = new Label();
            label11 = new Label();
            label12 = new Label();
            panel3 = new Panel();
            label3 = new Label();
            cmbStatus = new ComboBox();
            label4 = new Label();
            cmbNurse = new ComboBox();
            label7 = new Label();
            dtpNoteDateTime = new DateTimePicker();
            txtFocus = new TextBox();
            label6 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).BeginInit();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNotes).BeginInit();
            pnlAddNote.SuspendLayout();
            panel7.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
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
            label2.Size = new Size(167, 32);
            label2.TabIndex = 71;
            label2.Text = "Nurses Notes";
            // 
            // dgvPatients
            // 
            dgvPatients.BackgroundColor = Color.White;
            dgvPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPatients.Location = new Point(170, 239);
            dgvPatients.Name = "dgvPatients";
            dgvPatients.Size = new Size(1163, 178);
            dgvPatients.TabIndex = 70;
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
            panel4.TabIndex = 69;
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
            button6.BackColor = Color.MidnightBlue;
            button6.FlatStyle = FlatStyle.Popup;
            button6.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button6.ForeColor = Color.White;
            button6.Location = new Point(0, 217);
            button6.Name = "button6";
            button6.Size = new Size(136, 41);
            button6.TabIndex = 1;
            button6.Text = "Nurses Notes";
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
            button7.Text = "Medication";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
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
            panel1.Controls.Add(label1);
            panel1.Location = new Point(121, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1250, 70);
            panel1.TabIndex = 68;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 20);
            label1.Name = "label1";
            label1.Size = new Size(82, 32);
            label1.TabIndex = 0;
            label1.Text = "Nurse";
            // 
            // dtpFilterDate
            // 
            dtpFilterDate.Location = new Point(945, 210);
            dtpFilterDate.Name = "dtpFilterDate";
            dtpFilterDate.Size = new Size(200, 23);
            dtpFilterDate.TabIndex = 74;
            // 
            // btnAddNotes
            // 
            btnAddNotes.BackColor = Color.FromArgb(0, 192, 0);
            btnAddNotes.FlatStyle = FlatStyle.Popup;
            btnAddNotes.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddNotes.ForeColor = Color.White;
            btnAddNotes.Location = new Point(1164, 196);
            btnAddNotes.Name = "btnAddNotes";
            btnAddNotes.Size = new Size(136, 37);
            btnAddNotes.TabIndex = 75;
            btnAddNotes.Text = "Add Notes";
            btnAddNotes.UseVisualStyleBackColor = false;
            // 
            // dgvNotes
            // 
            dgvNotes.BackgroundColor = Color.White;
            dgvNotes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNotes.Location = new Point(170, 451);
            dgvNotes.Name = "dgvNotes";
            dgvNotes.Size = new Size(1163, 234);
            dgvNotes.TabIndex = 76;
            // 
            // pnlAddNote
            // 
            pnlAddNote.Controls.Add(btnAddNote);
            pnlAddNote.Controls.Add(btnCancel);
            pnlAddNote.Controls.Add(panel7);
            pnlAddNote.Controls.Add(panel3);
            pnlAddNote.Location = new Point(273, 196);
            pnlAddNote.Name = "pnlAddNote";
            pnlAddNote.Size = new Size(800, 444);
            pnlAddNote.TabIndex = 77;
            // 
            // btnAddNote
            // 
            btnAddNote.BackColor = Color.FromArgb(0, 192, 0);
            btnAddNote.FlatStyle = FlatStyle.Popup;
            btnAddNote.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddNote.ForeColor = Color.White;
            btnAddNote.Location = new Point(659, 393);
            btnAddNote.Name = "btnAddNote";
            btnAddNote.Size = new Size(123, 36);
            btnAddNote.TabIndex = 5;
            btnAddNote.Text = "Add Note";
            btnAddNote.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Gray;
            btnCancel.FlatStyle = FlatStyle.Popup;
            btnCancel.Font = new Font("Arial Narrow", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(511, 393);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(123, 36);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // panel7
            // 
            panel7.BackColor = Color.White;
            panel7.Controls.Add(txtResponse);
            panel7.Controls.Add(txtAction);
            panel7.Controls.Add(txtData);
            panel7.Controls.Add(label9);
            panel7.Controls.Add(label11);
            panel7.Controls.Add(label12);
            panel7.Location = new Point(325, 37);
            panel7.Name = "panel7";
            panel7.Size = new Size(457, 341);
            panel7.TabIndex = 10;
            // 
            // txtResponse
            // 
            txtResponse.Location = new Point(20, 231);
            txtResponse.Multiline = true;
            txtResponse.Name = "txtResponse";
            txtResponse.Size = new Size(401, 65);
            txtResponse.TabIndex = 10;
            // 
            // txtAction
            // 
            txtAction.Location = new Point(20, 122);
            txtAction.Multiline = true;
            txtAction.Name = "txtAction";
            txtAction.Size = new Size(401, 62);
            txtAction.TabIndex = 9;
            // 
            // txtData
            // 
            txtData.Location = new Point(20, 33);
            txtData.Multiline = true;
            txtData.Name = "txtData";
            txtData.Size = new Size(401, 57);
            txtData.TabIndex = 8;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(20, 14);
            label9.Name = "label9";
            label9.Size = new Size(50, 15);
            label9.TabIndex = 1;
            label9.Text = "D - Data";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(20, 213);
            label11.Name = "label11";
            label11.Size = new Size(75, 15);
            label11.TabIndex = 5;
            label11.Text = "R - Response";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(20, 104);
            label12.Name = "label12";
            label12.Size = new Size(61, 15);
            label12.TabIndex = 3;
            label12.Text = "A - Action";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(label3);
            panel3.Controls.Add(cmbStatus);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(cmbNurse);
            panel3.Controls.Add(label7);
            panel3.Controls.Add(dtpNoteDateTime);
            panel3.Controls.Add(txtFocus);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(label5);
            panel3.Location = new Point(20, 38);
            panel3.Name = "panel3";
            panel3.Size = new Size(288, 341);
            panel3.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(3, 5);
            label3.Name = "label3";
            label3.Size = new Size(183, 25);
            label3.TabIndex = 0;
            label3.Text = "Add Nursing Notes";
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(20, 266);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(254, 23);
            cmbStatus.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 48);
            label4.Name = "label4";
            label4.Size = new Size(73, 15);
            label4.TabIndex = 1;
            label4.Text = "Date / Time*";
            // 
            // cmbNurse
            // 
            cmbNurse.FormattingEnabled = true;
            cmbNurse.Location = new Point(20, 212);
            cmbNurse.Name = "cmbNurse";
            cmbNurse.Size = new Size(254, 23);
            cmbNurse.TabIndex = 6;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(20, 248);
            label7.Name = "label7";
            label7.Size = new Size(39, 15);
            label7.TabIndex = 7;
            label7.Text = "Status";
            // 
            // dtpNoteDateTime
            // 
            dtpNoteDateTime.Location = new Point(20, 66);
            dtpNoteDateTime.Name = "dtpNoteDateTime";
            dtpNoteDateTime.Size = new Size(254, 23);
            dtpNoteDateTime.TabIndex = 2;
            // 
            // txtFocus
            // 
            txtFocus.Location = new Point(20, 133);
            txtFocus.Multiline = true;
            txtFocus.Name = "txtFocus";
            txtFocus.Size = new Size(254, 45);
            txtFocus.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 194);
            label6.Name = "label6";
            label6.Size = new Size(43, 15);
            label6.TabIndex = 5;
            label6.Text = "Nurse*";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 115);
            label5.Name = "label5";
            label5.Size = new Size(94, 15);
            label5.TabIndex = 3;
            label5.Text = "Focus / Problem";
            // 
            // NursesNotes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1370, 749);
            Controls.Add(pnlAddNote);
            Controls.Add(dgvNotes);
            Controls.Add(btnAddNotes);
            Controls.Add(dtpFilterDate);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(label2);
            Controls.Add(dgvPatients);
            Controls.Add(panel4);
            Controls.Add(panel1);
            Name = "NursesNotes";
            Text = "NursesNotes";
            ((System.ComponentModel.ISupportInitialize)dgvPatients).EndInit();
            panel4.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNotes).EndInit();
            pnlAddNote.ResumeLayout(false);
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnAddNote;
        private Button btnSearch;
        private TextBox txtSearch;
        private Label label2;
        private DataGridView dgvPatients;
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
        private DateTimePicker dtpFilterDate;
        private Button btnAddNotes;
        private DataGridView dgvNotes;
        private Panel pnlAddNote;
        private ComboBox cmbStatus;
        private Label label7;
        private ComboBox cmbNurse;
        private Label label6;
        private TextBox txtFocus;
        private Label label5;
        private DateTimePicker dtpNoteDateTime;
        private Label label4;
        private Label label3;
        private Panel panel7;
        private Label label9;
        private Label label11;
        private Label label12;
        private Panel panel3;
        private Button btnCancel;
        private TextBox txtResponse;
        private TextBox txtAction;
        private TextBox txtData;
    }
}