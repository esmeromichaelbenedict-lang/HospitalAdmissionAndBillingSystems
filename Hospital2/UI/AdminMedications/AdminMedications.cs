using Hospital2;
using Hospital2.UI;
using HospitalPRAC.BusinessLogic.Controller;
using HospitalPRAC.Model;
using HospitalPRAC.UI.AdminPatient;
using HospitalPRAC.UI.RoomUI;
using HospitalUI.UI.AdminDischargeUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

// PALITAN ang namespace para tumugma sa AdminMedications.Designer.cs mo
namespace HospitalUI.UI.AdminMedications
{
    public partial class AdminMedications : Form
    {
        private readonly MedicationController _medicationController = new MedicationController();

        private List<AdmittedPatientRecord> _results = new List<AdmittedPatientRecord>();
        private AdmittedPatientRecord _selected;   // patient na naka-double-click

        public AdminMedications()
        {
            InitializeComponent();

            SetupControls();
            LoadDropdowns();
            ClearPatientDetails();
            ClearMedicationFields();

            btnSearch.Click += btnSearch_Click;
            txtSearch.KeyDown += txtSearch_KeyDown;
            dgvPatientList.CellDoubleClick += dgvPatientList_CellDoubleClick;
            btnAdd.Click += btnAdd_Click;
            cmbMedication.SelectedIndexChanged += cmbMedication_SelectedIndexChanged;

            LoadPatients("");   // ipakita lahat ng admitted pagbukas ng form
        }

        // ===== Setup =====

        private void SetupControls()
        {
            dgvPatientList.ReadOnly = true;
            dgvPatientList.AllowUserToAddRows = false;
            dgvPatientList.AllowUserToDeleteRows = false;
            dgvPatientList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPatientList.MultiSelect = false;
            dgvPatientList.RowHeadersVisible = false;
            dgvPatientList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            cmbMedication.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedication.MaxDropDownItems = 12;   // hindi na sobrang haba ang listahan
            cmbMedication.IntegralHeight = false;
            cmbRoute.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFrequency.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDose.DropDownStyle = ComboBoxStyle.DropDown;   // pwedeng mag-type ng sariling dose

            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpEndDate.Format = DateTimePickerFormat.Short;
            dtpTime.Format = DateTimePickerFormat.Custom;
            dtpTime.CustomFormat = "hh:mm tt";
            dtpTime.ShowUpDown = true;                       // spinner imbes na calendar
        }

        private void LoadDropdowns()
        {
            try
            {
                cmbMedication.DataSource = _medicationController.GetMedicines();
                cmbMedication.DisplayMember = "DisplayName";
                cmbMedication.ValueMember = "MedicineId";
                cmbMedication.SelectedIndex = -1;
                FitDropDownWidth(cmbMedication);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load medicines: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            UpdateDoseChoices(null);   // walang laman hangga't walang napipiling gamot

            cmbRoute.Items.Clear();
            cmbRoute.Items.AddRange(new object[]
            {
                "Oral (PO)", "Intravenous (IV)", "Intramuscular (IM)", "Subcutaneous (SC)",
                "Sublingual (SL)", "Topical", "Inhalation", "Rectal"
            });

            cmbFrequency.Items.Clear();
            cmbFrequency.Items.AddRange(new object[]
            {
                "Once a day (OD)", "Twice a day (BID)", "Three times a day (TID)",
                "Four times a day (QID)", "Every 4 hours (q4h)", "Every 6 hours (q6h)",
                "Every 8 hours (q8h)", "At bedtime (HS)", "As needed (PRN)", "Once only (STAT)"
            });
        }

        // ===== Dose at Route depende sa napiling gamot =====

        private void cmbMedication_SelectedIndexChanged(object sender, EventArgs e)
        {
            var med = cmbMedication.SelectedItem as MedicationOption;
            UpdateDoseChoices(med);
            SetDefaultRoute(med);
        }

        private enum MedForm { None, Tablet, Injection, IVFluid }

        private static MedForm GetForm(MedicationOption med)
        {
            if (med == null) return MedForm.None;

            string name = (med.Name ?? "").ToLower();
            string category = (med.Category ?? "").ToLower();

            if (category == "ivfluids") return MedForm.IVFluid;
            if (name.Contains("injection") || name.Contains("/ml")) return MedForm.Injection;
            return MedForm.Tablet;
        }

        private void UpdateDoseChoices(MedicationOption med)
        {
            cmbDose.Items.Clear();
            cmbDose.Text = "";

            switch (GetForm(med))
            {
                case MedForm.Tablet:
                    cmbDose.Items.AddRange(new object[] { "1/2 tab", "1 tab", "2 tabs" });
                    break;
                case MedForm.Injection:
                    cmbDose.Items.AddRange(new object[] { "1/2 ampule/vial", "1 ampule/vial", "2 ampules/vials" });
                    break;
                case MedForm.IVFluid:
                    cmbDose.Items.AddRange(new object[] { "1 bag/bottle", "2 bags/bottles" });
                    break;
            }

            cmbDose.Enabled = med != null;
            if (cmbDose.Items.Count > 0)
                cmbDose.SelectedIndex = 0;   // pinakakaraniwang dose agad
        }

        private void SetDefaultRoute(MedicationOption med)
        {
            switch (GetForm(med))
            {
                case MedForm.Tablet: cmbRoute.SelectedItem = "Oral (PO)"; break;
                case MedForm.Injection:
                case MedForm.IVFluid: cmbRoute.SelectedItem = "Intravenous (IV)"; break;
                default: cmbRoute.SelectedIndex = -1; break;
            }
        }

        // ===== Search =====

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadPatients(txtSearch.Text);
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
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
                _results = _medicationController.SearchAdmittedPatients(keyword);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dgvPatientList.DataSource = _results.Select(p => new
            {
                AdmissionID = p.AdmissionId,
                PatientID = p.PatientId,
                FullName = p.FullName,
                RoomBed = p.RoomBed,
                AdmissionDate = p.AdmissionDate?.ToString("MM/dd/yyyy") ?? ""
            }).ToList();

            if (dgvPatientList.Columns.Count > 0)
            {
                dgvPatientList.Columns["AdmissionID"].HeaderText = "Admission ID";
                dgvPatientList.Columns["PatientID"].HeaderText = "Patient ID";
                dgvPatientList.Columns["FullName"].HeaderText = "Full Name";
                dgvPatientList.Columns["RoomBed"].HeaderText = "Room/Bed";
                dgvPatientList.Columns["AdmissionDate"].HeaderText = "Admission Date";
            }

            ClearPatientDetails();

            if (_results.Count == 0 && !string.IsNullOrWhiteSpace(keyword))
            {
                MessageBox.Show("No admitted patient found.", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ===== Select patient =====

        private void dgvPatientList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _results.Count) return;

            _selected = _results[e.RowIndex];
            ShowPatientDetails(_selected);
        }

        private void ShowPatientDetails(AdmittedPatientRecord p)
        {
            lblFullName.Text = p.FullName;
            lblAdmissionId.Text = p.AdmissionId.ToString();
            lblAgeSex.Text = $"{(p.Age?.ToString() ?? "—")} / {(string.IsNullOrEmpty(p.Sex) ? "—" : p.Sex)}";
            lblBirthdate.Text = p.DateOfBirth?.ToString("MM/dd/yyyy") ?? "—";

            lblRoomBed.Text = Dash(p.RoomBed);
            lblAdmissionDate.Text = p.AdmissionDate?.ToString("MM/dd/yyyy") ?? "—";
            lblAttendingPhysician.Text = Dash(p.AttendingPhysician);
            lblAllergies.Text = string.IsNullOrWhiteSpace(p.Allergies) ? "None" : p.Allergies;
        }

        private void ClearPatientDetails()
        {
            _selected = null;

            lblFullName.Text = "—";
            lblAdmissionId.Text = "—";
            lblAgeSex.Text = "—";
            lblBirthdate.Text = "—";
            lblRoomBed.Text = "—";
            lblAdmissionDate.Text = "—";
            lblAttendingPhysician.Text = "—";
            lblAllergies.Text = "—";
        }

        // ===== Add medication =====

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (_selected == null)
            {
                MessageBox.Show("Please select a patient first (double-click a row).",
                    "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TimeSpan t = dtpTime.Value.TimeOfDay;

            var input = new MedicationInput
            {
                AdmissionId = _selected.AdmissionId,
                MedicineId = cmbMedication.SelectedValue is int id ? id : 0,
                Dose = cmbDose.Text.Trim(),
                Route = cmbRoute.Text,
                Frequency = cmbFrequency.Text,
                StartDate = dtpStartDate.Value.Date,
                EndDate = dtpEndDate.Value.Date,
                AdministrationTime = new TimeSpan(t.Hours, t.Minutes, 0)   // walang seconds
            };

            OperationResult result = _medicationController.AddMedication(input);

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(result.Message, "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearMedicationFields();   // naka-select pa rin ang patient, para makapag-add ulit
        }

        private void ClearMedicationFields()
        {
            cmbMedication.SelectedIndex = -1;
            UpdateDoseChoices(null);
            cmbRoute.SelectedIndex = -1;
            cmbFrequency.SelectedIndex = -1;
            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today;
            dtpTime.Value = DateTime.Now;
        }

        // Palaparin ang bukas na listahan para buo ang pangalan ng gamot
        private static void FitDropDownWidth(ComboBox cmb)
        {
            int width = cmb.Width;
            foreach (object item in cmb.Items)
            {
                int w = TextRenderer.MeasureText(cmb.GetItemText(item), cmb.Font).Width
                        + SystemInformation.VerticalScrollBarWidth + 10;
                if (w > width) width = w;
            }
            cmb.DropDownWidth = width;
        }

        private static string Dash(string s) => string.IsNullOrWhiteSpace(s) ? "—" : s;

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