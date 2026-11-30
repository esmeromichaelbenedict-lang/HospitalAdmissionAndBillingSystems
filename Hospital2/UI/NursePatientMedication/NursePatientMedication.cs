using HospitalPRAC.BusinessLogic.Controller;
using HospitalPRAC.Model;
using HospitalUI.UI.NurseAddPatient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

// PALITAN ang namespace para tumugma sa NursePatientMedication.Designer.cs mo
namespace HospitalUI.UI.NursePatientMedication
{
    public partial class NursePatientMedication : Form
    {
        private readonly NurseMedicationController _controller = new NurseMedicationController();

        private readonly int _admissionId;
        private List<MedicationOrderRecord> _orders = new List<MedicationOrderRecord>();
        private MedicationOrderRecord _selectedOrder;   // order na naka-double-click

        // Tinatawag mula sa Patient Profile: new NursePatientMedication(admissionId)
        public NursePatientMedication(int admissionId)
        {
            InitializeComponent();
            _admissionId = admissionId;

            SetupControls();
            LoadNurses();

            dtpFilterDate.ValueChanged += (s, e) => LoadOrders();
            dgvMedications.CellDoubleClick += dgvMedications_CellDoubleClick;
            btnGive.Click += btnGive_Click;
            KeyPreview = true;
            KeyDown += NursePatientMedication_KeyDown;

            HideGivePopup();
            LoadOrders();
        }

        // ===== Setup =====

        private void SetupControls()
        {
            dgvMedications.ReadOnly = true;
            dgvMedications.AllowUserToAddRows = false;
            dgvMedications.AllowUserToDeleteRows = false;
            dgvMedications.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMedications.MultiSelect = false;
            dgvMedications.RowHeadersVisible = false;
            dgvMedications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dtpFilterDate.Format = DateTimePickerFormat.Long;
            dtpFilterDate.Value = DateTime.Today;

            dtpGiveDateTime.Format = DateTimePickerFormat.Custom;
            dtpGiveDateTime.CustomFormat = "MM/dd/yyyy  hh:mm tt";   // may oras na

            cmbNurse.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void LoadNurses()
        {
            try
            {
                cmbNurse.DataSource = _controller.GetActiveNurses();
                cmbNurse.DisplayMember = "NurseName";
                cmbNurse.ValueMember = "NurseId";
                cmbNurse.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load nurses: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===== Listahan ng gamot =====

        private void LoadOrders()
        {
            try
            {
                _orders = _controller.GetOrders(_admissionId, dtpFilterDate.Value.Date);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load medications: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dgvMedications.DataSource = _orders.Select(o => new
            {
                Medication = o.MedicineName,
                Dose = o.Dose,
                Route = o.Route,
                Frequency = o.Frequency,
                Time = o.AdministrationTime.HasValue
                    ? DateTime.Today.Add(o.AdministrationTime.Value).ToString("hh:mm tt") : "",
                LastGiven = o.LastGiven.HasValue
                    ? o.LastGiven.Value.ToString("MM/dd/yyyy hh:mm tt") + " (" + o.LastGivenBy + ")" : "Not yet given"
            }).ToList();

            if (dgvMedications.Columns.Count > 0)
                dgvMedications.Columns["LastGiven"].HeaderText = "Last Given";

            HideGivePopup();
        }

        // ===== Popup =====

        private void dgvMedications_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _orders.Count) return;

            _selectedOrder = _orders[e.RowIndex];
            ShowGivePopup();
        }

        private void ShowGivePopup()
        {
            dtpGiveDateTime.MaxDate = DateTime.Now.AddMinutes(1);
            dtpGiveDateTime.Value = DateTime.Now;
            cmbNurse.SelectedIndex = -1;

            // Igitna sa ibabaw ng dgv
            pnlGive.Left = dgvMedications.Left + (dgvMedications.Width - pnlGive.Width) / 2;
            pnlGive.Top = dgvMedications.Top + (dgvMedications.Height - pnlGive.Height) / 2;
            pnlGive.Visible = true;
            pnlGive.BringToFront();
            cmbNurse.Focus();
        }

        private void HideGivePopup()
        {
            pnlGive.Visible = false;
            _selectedOrder = null;
        }

        private void NursePatientMedication_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && pnlGive.Visible)
                HideGivePopup();   // Esc para isara ang popup
        }

        // ===== Give =====

        private void btnGive_Click(object sender, EventArgs e)
        {
            if (_selectedOrder == null) return;

            var input = new GiveMedicationInput
            {
                AdmissionMedicineId = _selectedOrder.AdmissionMedicineId,
                NurseId = cmbNurse.SelectedValue is int id ? id : 0,
                AdministeredDateTime = dtpGiveDateTime.Value
            };

            OperationResult result = _controller.GiveMedication(input);

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(result.Message, "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadOrders();   // ma-update ang "Last Given" at sasara ang popup
        }

        private void button1_Click(object sender, EventArgs e)
        {
            global::HospitalUI.UI.NursePatient.NursePatient nurseAddPatient =
         new global::HospitalUI.UI.NursePatient.NursePatient();

            nurseAddPatient.FormClosed += (s, args) => this.Close();

            nurseAddPatient.Show();
            this.Hide();
        }
    }
}