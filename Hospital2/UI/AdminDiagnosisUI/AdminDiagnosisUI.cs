using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Hospital2;
using Hospital2.UI;
using HospitalPRAC.BusinessLogic.Controller;
using HospitalPRAC.Model;
using HospitalPRAC.UI.AdminPatient;
using HospitalPRAC.UI.RoomUI;
using HospitalUI.UI.AdminDischargeUI;
using HospitalUI.UI.AdminMedications;

namespace HospitalUI.UI.AdminDiagnosisUI
{
    public partial class AdminDiagnosisUI : Form
    {
        private readonly DiagnosisController _controller = new DiagnosisController();

        private List<DiagnosisPatientRecord> _patients = new List<DiagnosisPatientRecord>();
        private DiagnosisPatientRecord? _selectedPatient;   // naka-double-click sa grid

        public AdminDiagnosisUI()
        {
            InitializeComponent();

            SetupControls();

            btnSearch.Click += (s, e) => LoadPatients(txtSearch.Text);
            txtSearch.KeyDown += txtSearch_KeyDown;
            dgvPatients.CellDoubleClick += dgvPatients_CellDoubleClick;
            btnAdd.Click += btnAdd_Click;

            Load += (s, e) =>
            {
                LoadDoctors();
                LoadPatients("");   // ipakita lahat ng admitted pagbukas ng page
            };
        }

        // ===== Setup =====

        private void SetupControls()
        {
            dgvPatients.ReadOnly = true;
            dgvPatients.AllowUserToAddRows = false;
            dgvPatients.AllowUserToDeleteRows = false;
            dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPatients.MultiSelect = false;
            dgvPatients.RowHeadersVisible = false;
            dgvPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            txtDiagnosis.Multiline = true;
            txtDiagnosis.MaxLength = 500;
            txtNotes.Multiline = true;
            txtNotes.MaxLength = 1000;

            cmbDiagnosisType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDiagnosisType.Items.Clear();
            cmbDiagnosisType.Items.AddRange(DiagnosisController.DiagnosisTypes);

            cmbSeverity.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSeverity.Items.Clear();
            cmbSeverity.Items.AddRange(DiagnosisController.Severities);

            cmbPhysician.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void LoadDoctors()
        {
            try
            {
                List<DiagnosisDoctorItem> doctors = _controller.GetAttendingDoctors();

                cmbPhysician.DisplayMember = "DoctorName";
                cmbPhysician.ValueMember = "DoctorId";
                cmbPhysician.DataSource = doctors;
                cmbPhysician.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load physicians: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===== Search patient =====

        private void txtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;   // walang "ding" sound
                LoadPatients(txtSearch.Text);
            }
        }

        private void LoadPatients(string keyword)
        {
            try
            {
                _patients = _controller.SearchAdmittedPatients(keyword);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dgvPatients.DataSource = _patients.Select(p => new
            {
                AdmissionID = p.AdmissionId,
                PatientID = p.PatientId,
                FullName = p.FullName,
                RoomBed = p.RoomBed,
                AdmissionDate = p.AdmissionDate.ToString("MM/dd/yyyy")
            }).ToList();

            if (dgvPatients.Columns.Count > 0)
            {
                dgvPatients.Columns["AdmissionID"].HeaderText = "Admission ID";
                dgvPatients.Columns["PatientID"].HeaderText = "Patient ID";
                dgvPatients.Columns["FullName"].HeaderText = "Full Name";
                dgvPatients.Columns["RoomBed"].HeaderText = "Room/Bed";
                dgvPatients.Columns["AdmissionDate"].HeaderText = "Admission Date";
            }

            dgvPatients.ClearSelection();
            ClearSelectedPatient();

            if (_patients.Count == 0 && !string.IsNullOrWhiteSpace(keyword))
            {
                MessageBox.Show("No admitted patient found.", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ===== Piliin ang patient =====

        private void dgvPatients_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _patients.Count) return;

            _selectedPatient = _patients[e.RowIndex];
            ClearForm();
            ShowPatient(_selectedPatient);
        }

        private void ShowPatient(DiagnosisPatientRecord p)
        {
            // Personal Information
            lblFullName.Text = p.FullName;
            lblAdmissionId.Text = p.AdmissionId.ToString();
            lblAgeSex.Text = (p.Age?.ToString() ?? "-") + " / " + OrDash(p.Sex);
            lblBirthdate.Text = p.BirthDate?.ToString("MMM dd, yyyy") ?? "-";

            // Room Information
            lblRoomBed.Text = OrDash(p.RoomBed);
            lblAdmissionDate.Text = p.AdmissionDate.ToString("MMM dd, yyyy hh:mm tt");
            lblPhysician.Text = OrDash(p.AttendingPhysician);
            lblAllergies.Text = string.IsNullOrWhiteSpace(p.Allergies) ? "None" : p.Allergies;

            // Naka-preselect ang attending physician ng patient (kung meron)
            if (p.AttendingPhysicianId.HasValue)
                cmbPhysician.SelectedValue = p.AttendingPhysicianId.Value;
        }

        private static string OrDash(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "-" : value;
        }

        private void ClearSelectedPatient()
        {
            _selectedPatient = null;

            foreach (Label label in new[] { lblFullName, lblAdmissionId, lblAgeSex, lblBirthdate,
                                            lblRoomBed, lblAdmissionDate, lblPhysician, lblAllergies })
            {
                label.Text = "-";
            }

            ClearForm();
        }

        private void ClearForm()
        {
            txtDiagnosis.Clear();
            txtNotes.Clear();
            cmbDiagnosisType.SelectedIndex = -1;
            cmbSeverity.SelectedIndex = -1;
            cmbPhysician.SelectedIndex = -1;
        }

        // ===== Add =====

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            var input = new DiagnosisInput
            {
                AdmissionId = _selectedPatient?.AdmissionId ?? 0,
                Diagnosis = txtDiagnosis.Text,
                DiagnosisType = cmbDiagnosisType.SelectedItem as string ?? "",
                DoctorId = cmbPhysician.SelectedValue is int id ? id : 0,
                Severity = cmbSeverity.SelectedItem as string ?? "",
                Notes = txtNotes.Text
            };

            OperationResult result = _controller.Add(input);

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(result.Message, "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearForm();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AdminDashBoard dashboardForm = new AdminDashBoard();
            dashboardForm.FormClosed += (s, args) => this.Close();
            dashboardForm.Show();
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
            AdminRoomUI adminRoomUI = new AdminRoomUI();
            adminRoomUI.FormClosed += (s, args) => this.Close();
            adminRoomUI.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            HospitalUI.UI.AdminMedications.AdminMedications adminMedicationsUI =
        new HospitalUI.UI.AdminMedications.AdminMedications();
            adminMedicationsUI.FormClosed += (s, args) => this.Close();
            adminMedicationsUI.Show();
            this.Hide();
        }

        private void btnDiagnosis_Click(object sender, EventArgs e)
        {
            AdminDiagnosisUI adminDiagnosisUI = new AdminDiagnosisUI();
            adminDiagnosisUI.FormClosed += (s, args) => this.Close();
            adminDiagnosisUI.Show();
            this.Hide();
        }

        private void btnDischarge_Click(object sender, EventArgs e)
        {
            AdminDischargePatientUI adminDischargeUI = new AdminDischargePatientUI();
            adminDischargeUI.FormClosed += (s, args) => this.Close();
            adminDischargeUI.Show();
            this.Hide();
        }

        private void btnServices_Click(object sender, EventArgs e)
        {
            global::HospitalUI.UI.AdminServicesUI.AdminServicesUI servicesForm =
        new global::HospitalUI.UI.AdminServicesUI.AdminServicesUI();
            servicesForm.FormClosed += (s, args) => this.Close();
            servicesForm.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.FormClosed += (s, args) => this.Close();
            loginForm.Show();
            this.Hide();
        }
    }
}