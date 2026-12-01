using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

using HospitalPRAC.Model;
using HospitalPRAC.BusinessLogic.Repository;
using Hospital2;
using Hospital2.UI;
using Hospital2.UI.NurseDashboard;
using HospitalPRAC.UI.AdminPatient;
using HospitalPRAC.UI.RoomUI;
using HospitalUI.UI.AdminMedications;
using HospitalUI.UI.AdminServicesUI;

namespace HospitalUI.UI.AdminDischargeUI
{
    public partial class AdminDischargePatientUI : Form
    {
        private readonly DischargeRepository _repository =
            new DischargeRepository();

        private Panel overlayPanel;
        private Button btnPopupClose;

        private bool draggingPanel = false;
        private Point dragStartPoint;

        public AdminDischargePatientUI()
        {
            InitializeComponent();

            // SEARCH EVENTS
            btnSearch.Click += btnSearch_Click;
            txtSearch.KeyDown += txtSearch_KeyDown;

            // PATIENT ROW DOUBLE CLICK
            dgvDischargedPatients.CellDoubleClick +=
                dgvDischargedPatients_CellDoubleClick;

            // ESCAPE KEY
            KeyPreview = true;
            KeyDown += AdminDischargePatientUI_KeyDown;

            // RESIZE
            Resize += AdminDischargePatientUI_Resize;

            // DATA GRID SETTINGS
            dgvDischargedPatients.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvDischargedPatients.MultiSelect = false;
            dgvDischargedPatients.ReadOnly = true;
            dgvDischargedPatients.AllowUserToAddRows = false;
            dgvDischargedPatients.AllowUserToDeleteRows = false;
            dgvDischargedPatients.RowHeadersVisible = false;
            dgvDischargedPatients.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvDiagnoses.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvDiagnoses.MultiSelect = false;
            dgvDiagnoses.ReadOnly = true;
            dgvDiagnoses.AllowUserToAddRows = false;
            dgvDiagnoses.AllowUserToDeleteRows = false;
            dgvDiagnoses.RowHeadersVisible = false;
            dgvDiagnoses.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // DIAGNOSIS COLUMN LANG ANG IPAPAKITA
            dgvDiagnoses.DataBindingComplete +=
                dgvDiagnoses_DataBindingComplete;

            // CREATE FLOATING POPUP
            CreateOverlay();

            // LOAD PATIENTS
            LoadDischargedPatients();
        }

        // CREATE OVERLAY AND POPUP
        private void CreateOverlay()
        {
            overlayPanel = new Panel();

            overlayPanel.Dock = DockStyle.Fill;
            overlayPanel.BackColor = Color.FromArgb(45, 45, 45);
            overlayPanel.Visible = false;

            this.Controls.Add(overlayPanel);
            overlayPanel.BringToFront();

            // MOVE PROFILE PANEL TO OVERLAY
            pnlPatientProfile.Parent = overlayPanel;
            pnlPatientProfile.Anchor = AnchorStyles.None;
            pnlPatientProfile.Visible = false;

            // CREATE X BUTTON
            btnPopupClose = new Button();

            btnPopupClose.Text = "X";
            btnPopupClose.Size = new Size(40, 40);
            btnPopupClose.Font =
                new Font("Arial", 12, FontStyle.Bold);

            btnPopupClose.BackColor = Color.Firebrick;
            btnPopupClose.ForeColor = Color.White;
            btnPopupClose.FlatStyle = FlatStyle.Flat;
            btnPopupClose.FlatAppearance.BorderSize = 0;
            btnPopupClose.Cursor = Cursors.Hand;

            btnPopupClose.Click +=
                (s, e) => HidePatientPopup();

            pnlPatientProfile.Controls.Add(btnPopupClose);

            btnPopupClose.Location = new Point(
                pnlPatientProfile.Width - btnPopupClose.Width - 10,
                10
            );

            btnPopupClose.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;

            btnPopupClose.BringToFront();

            // PANEL DRAGGING
            pnlPatientProfile.MouseDown +=
                pnlPatientProfile_MouseDown;

            pnlPatientProfile.MouseMove +=
                pnlPatientProfile_MouseMove;

            pnlPatientProfile.MouseUp +=
                pnlPatientProfile_MouseUp;
        }

        // LOAD DISCHARGED PATIENTS
        private void LoadDischargedPatients()
        {
            try
            {
                var patients =
                    _repository.SearchDischargedPatients("");

                dgvDischargedPatients.DataSource = patients;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load discharged patients.\n\n" +
                    ex.Message,
                    "Discharge",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // SEARCH BUTTON
        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchPatients();
        }

        // ENTER KEY SEARCH
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SearchPatients();
                e.SuppressKeyPress = true;
            }
        }

        // SEARCH PATIENTS
        private void SearchPatients()
        {
            try
            {
                string keyword = txtSearch.Text.Trim();

                var patients =
                    _repository.SearchDischargedPatients(keyword);

                dgvDischargedPatients.DataSource = patients;

                HidePatientPopup();

                if (patients.Count == 0)
                {
                    MessageBox.Show(
                        "No discharged patient found.",
                        "Search",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Search failed.\n\n" + ex.Message,
                    "Search",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // DOUBLE CLICK PATIENT
        private void dgvDischargedPatients_CellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                var patient =
                    dgvDischargedPatients.Rows[e.RowIndex]
                    .DataBoundItem as DischargedPatientRecord;

                if (patient == null)
                    return;

                DisplayPatient(patient);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to display patient information.\n\n" +
                    ex.Message,
                    "Patient Profile",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // DISPLAY PATIENT INFORMATION
        private void DisplayPatient(
            DischargedPatientRecord patient)
        {
            lblFullName.Text = patient.FullName;
            lblAdmissionId.Text = patient.AdmissionId.ToString();
            lblContactNumber.Text = patient.ContactNumber;

            lblAgeSex.Text =
                (patient.Age?.ToString() ?? "N/A") +
                " / " +
                (patient.Sex ?? "N/A");

            lblBirthdate.Text =
                patient.BirthDate?.ToString("MMMM dd, yyyy")
                ?? "N/A";

            lblAddress.Text = patient.Address ?? "N/A";
            lblRoomBed.Text = patient.RoomBed ?? "N/A";

            lblAdmissionDate.Text =
                patient.AdmissionDate == DateTime.MinValue
                ? "N/A"
                : patient.AdmissionDate.ToString("MMMM dd, yyyy");

            lblAttendingPhysician.Text =
                patient.AttendingPhysician ?? "N/A";

            lblAllergies.Text =
                string.IsNullOrWhiteSpace(patient.Allergies)
                ? "None"
                : patient.Allergies;

            lblChiefComplaint.Text =
                patient.ChiefComplaint ?? "N/A";

            lblStatus.Text =
                patient.Status ?? "N/A";

            // LOAD DIAGNOSES
            LoadDiagnoses(patient.AdmissionId);

            // SHOW POPUP
            ShowPatientPopup();
        }

        // SHOW POPUP
        private void ShowPatientPopup()
        {
            overlayPanel.Visible = true;
            overlayPanel.BringToFront();

            pnlPatientProfile.Visible = true;

            CenterPopup();

            pnlPatientProfile.BringToFront();
            btnPopupClose.BringToFront();
        }

        // CENTER PANEL
        private void CenterPopup()
        {
            pnlPatientProfile.Left =
                (overlayPanel.ClientSize.Width -
                 pnlPatientProfile.Width) / 2;

            pnlPatientProfile.Top =
                (overlayPanel.ClientSize.Height -
                 pnlPatientProfile.Height) / 2;
        }

        // LOAD DIAGNOSES
        private void LoadDiagnoses(int admissionId)
        {
            try
            {
                List<PatientDiagnosisRecord> diagnoses =
                    _repository.GetDiagnoses(admissionId);

                dgvDiagnoses.DataSource = null;
                dgvDiagnoses.DataSource = diagnoses;

                dgvDiagnoses.ReadOnly = true;
                dgvDiagnoses.AllowUserToAddRows = false;
                dgvDiagnoses.AllowUserToDeleteRows = false;

                dgvDiagnoses.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load diagnoses.\n\n" +
                    ex.Message,
                    "Diagnosis",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // DIAGNOSIS ONLY
        private void dgvDiagnoses_DataBindingComplete(
            object sender,
            DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvDiagnoses.Columns.Count == 0)
                return;

            // Unang column (diagnosis) lang ang visible, nakatago ang iba
            foreach (DataGridViewColumn column in dgvDiagnoses.Columns)
            {
                column.Visible = column.Index == 0;
            }

            dgvDiagnoses.Columns[0].HeaderText = "Diagnosis";
            dgvDiagnoses.ClearSelection();
        }

        // CLOSE POPUP
        private void HidePatientPopup()
        {
            if (overlayPanel != null)
            {
                overlayPanel.Visible = false;
            }
        }

        // ESCAPE KEY
        private void AdminDischargePatientUI_KeyDown(
            object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape &&
                overlayPanel != null &&
                overlayPanel.Visible)
            {
                HidePatientPopup();
                e.SuppressKeyPress = true;
            }
        }

        // CENTER WHEN FORM RESIZES
        private void AdminDischargePatientUI_Resize(
            object sender, EventArgs e)
        {
            if (overlayPanel != null &&
                overlayPanel.Visible)
            {
                CenterPopup();
            }
        }

        // DRAG PANEL - START
        private void pnlPatientProfile_MouseDown(
            object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                draggingPanel = true;
                dragStartPoint = e.Location;
            }
        }

        // DRAG PANEL - MOVE
        private void pnlPatientProfile_MouseMove(
            object sender, MouseEventArgs e)
        {
            if (draggingPanel)
            {
                pnlPatientProfile.Left +=
                    e.X - dragStartPoint.X;

                pnlPatientProfile.Top +=
                    e.Y - dragStartPoint.Y;
            }
        }

        // DRAG PANEL - STOP
        private void pnlPatientProfile_MouseUp(
            object sender, MouseEventArgs e)
        {
            draggingPanel = false;
        }

        // LOGOUT
        private void btnLogout_Click(
            object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();

            loginForm.FormClosed +=
                (s, args) => this.Close();

            loginForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AdminDashBoard adminDashboard = new AdminDashBoard();
            adminDashboard.FormClosed += (s, args) => this.Close();
            adminDashboard.Show();
            this.Hide();
        }

        private void btnPatient_Click(object sender, EventArgs e)
        {
            AdmitPatient patientForm = new AdmitPatient();
            patientForm.FormClosed += (s, args) => this.Close();
            patientForm.Show();
            this.Hide();
        }

        private void btnRoom_Click(object sender, EventArgs e)
        {
            AdminRoomUI roomForm = new AdminRoomUI();
            roomForm.FormClosed += (s, args) => this.Close();
            roomForm.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            HospitalUI.UI.AdminMedications.AdminMedications medicationsForm =
        new HospitalUI.UI.AdminMedications.AdminMedications();

            medicationsForm.FormClosed += (s, args) => this.Close();

            medicationsForm.Show();
            this.Hide();

        }

        private void btnDiagnosis_Click(object sender, EventArgs e)
        {
            HospitalUI.UI.AdminServicesUI.AdminServicesUI servicesForm =
        new HospitalUI.UI.AdminServicesUI.AdminServicesUI();

            servicesForm.FormClosed += (s, args) => this.Close();

            servicesForm.Show();
            this.Hide();
        }

        private void btnServices_Click(object sender, EventArgs e)
        {
            var servicesForm = new global::HospitalUI.UI.AdminServicesUI.AdminServicesUI();
            servicesForm.FormClosed += (s, args) => this.Close();
            servicesForm.Show();
            this.Hide();
        }
    }
}