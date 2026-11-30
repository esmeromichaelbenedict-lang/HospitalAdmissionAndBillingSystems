
using BusinessLogic.Controller;
using Model;

using System;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;
using Hospital2.UI;
using HospitalPRAC.UI.AdminPatient;
using HospitalPRAC.UI.RoomUI;
using HospitalUI.UI.AdminMedications;
using HospitalUI.UI.AdminDischargeUI;
using Hospital2;

namespace HospitalUI.UI.AdminServicesUI
{
    public partial class AdminServicesUI : Form
    {
        private readonly ServiceController _controller = new ServiceController();

        public AdminServicesUI()
        {
            InitializeComponent();
            SetupServices();
        }
        private void SetupServices()
        {
            dgvPatients.Columns.Clear();
            dgvPatients.ReadOnly = true;
            dgvPatients.AllowUserToAddRows = false;
            dgvPatients.MultiSelect = false;
            dgvPatients.RowHeadersVisible = false;
            dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPatients.Columns.Add("colId", "Admission ID");
            dgvPatients.Columns.Add("colName", "Full Name");
            dgvPatients.Columns.Add("colRoom", "Room/Bed");

            btnSearch.Click += (s, e) => Run(SearchPatients);
            btnAdd.Click += (s, e) => Run(AddServices);
            dgvPatients.SelectionChanged += (s, e) => ShowPatient();
            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                Run(SearchPatients);
            };

            Run(() =>
            {
                LoadCombo(cmbLaboratory, "Laboratory");
                LoadCombo(cmbRadiology, "Radiology");
                LoadCombo(cmbTreatment, "Treatment");
                LoadCombo(cmbSurgical, "Surgical");
                SearchPatients();
            });
        }

        private void Run(Action action)
        {
            try { action(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error"); }
        }

        private void LoadCombo(ComboBox combo, string category)
        {
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Items.Clear();
            combo.Items.Add("-- None --");
            foreach (var service in _controller.GetServices(category))
                combo.Items.Add(service);
            combo.SelectedIndex = 0;
        }

        private void SearchPatients()
        {
            var results = _controller.SearchPatients(txtSearch.Text);
            dgvPatients.Rows.Clear();
            foreach (var p in results)
            {
                int i = dgvPatients.Rows.Add(p.AdmissionId, p.FullName, p.RoomBed);
                dgvPatients.Rows[i].Tag = p;
            }
            ShowPatient();
            if (results.Count == 0) MessageBox.Show("No patient found.");
        }

        private ServicePatientModel SelectedPatient() =>
            dgvPatients.SelectedRows.Count == 0
                ? null
                : dgvPatients.SelectedRows[0].Tag as ServicePatientModel;

        private void ShowPatient()
        {
            var p = SelectedPatient();
            btnAdd.Enabled = p != null;

            DateTime? birth = p?.BirthDate;
            string age = birth.HasValue ? GetAge(birth.Value).ToString() : "-";

            lblFullName.Text = p?.FullName ?? "-";
            lblAdmissionId.Text = p?.AdmissionId.ToString() ?? "-";
            lblAgeSex.Text = p == null ? "-" : age + " / " + (p.Sex ?? "-");
            lblBirthdate.Text = birth?.ToString("MMM dd, yyyy") ?? "-";
            lblRoomBed.Text = p?.RoomBed ?? "-";
            lblAdmissionDate.Text = p?.AdmissionDate?.ToString("MMM dd, yyyy") ?? "-";
            lblPhysician.Text = p?.Physician ?? "-";
            lblAllergies.Text = p?.Allergies ?? "-";
        }

        private int GetAge(DateTime birthDate)
        {
            int age = DateTime.Today.Year - birthDate.Year;
            if (birthDate.Date > DateTime.Today.AddYears(-age)) age--;
            return age;
        }

        private void AddServices()
        {
            var patient = SelectedPatient();
            if (patient == null) return;

            ComboBox[] combos = { cmbLaboratory, cmbRadiology, cmbTreatment, cmbSurgical };
            var chosen = combos.Select(c => c.SelectedItem).OfType<ServiceModel>().ToList();

            _controller.AddServices(patient.AdmissionId, chosen.Select(s => s.ServiceId).ToList());

            foreach (var combo in combos) combo.SelectedIndex = 0;
            MessageBox.Show("Services added for " + patient.FullName + ".");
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
            AdminRoomUI roomForm = new AdminRoomUI();
            roomForm.FormClosed += (s, args) => this.Close();
            roomForm.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            global::HospitalUI.UI.AdminMedications.AdminMedications medicationsForm =
        new global::HospitalUI.UI.AdminMedications.AdminMedications();

            medicationsForm.FormClosed += (s, args) => this.Close();

            medicationsForm.Show();
            this.Hide();
        }

        private void btnDiagnosis_Click(object sender, EventArgs e)
        {
            global::HospitalUI.UI.AdminDiagnosisUI.AdminDiagnosisUI diagnosisForm =
        new global::HospitalUI.UI.AdminDiagnosisUI.AdminDiagnosisUI();

            diagnosisForm.FormClosed += (s, args) => this.Close();

            diagnosisForm.Show();
            this.Hide();
        }

        private void btnDischarge_Click(object sender, EventArgs e)
        {
            AdminDischargePatientUI dischargeForm = new AdminDischargePatientUI();
            dischargeForm.FormClosed += (s, args) => this.Close();
            dischargeForm.Show();
            this.Hide();
        }

        private void btnServices_Click(object sender, EventArgs e)
        {
            AdminServicesUI adminServicesUI = new AdminServicesUI();
            adminServicesUI.FormClosed += (s, args) => this.Close();
            adminServicesUI.Show();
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