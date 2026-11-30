using Hospital2;
using Hospital2.UI.NurseDashboard;
using HospitalPRAC.BusinessLogic.Controller;
using HospitalPRAC.Model;
using HospitalUI.UI.NurseAddPatient;
using HospitalUI.UI.NursePatient;
using HospitalUI.UI.NursesNotes;

// PALITAN ang namespace para tumugma sa NurseMedication.Designer.cs mo
namespace HospitalUI.UI.NurseMedication
{
    public partial class NurseMedication : Form
    {
        private readonly MedicationController _patientController = new MedicationController();          // search ng admitted patients
        private readonly NurseMedicationController _medController = new NurseMedicationController();     // gamot + Give

        private List<AdmittedPatientRecord> _patients = new List<AdmittedPatientRecord>();
        private List<MedicationOrderRecord> _orders = new List<MedicationOrderRecord>();

        private AdmittedPatientRecord? _selectedPatient;   // naka-double-click sa taas na dgv
        private MedicationOrderRecord? _selectedOrder;     // naka-double-click sa baba na dgv

        private Form? _giveDialog;     // window na lalagyan ng pnlGive habang nakabukas

        public NurseMedication()
        {
            InitializeComponent();

            SetupControls();
            LoadNurses();

            btnSearch.Click += (s, e) => LoadPatients(txtSearch.Text);
            txtSearch.KeyDown += txtSearch_KeyDown;
            dgvPatients.CellDoubleClick += dgvPatients_CellDoubleClick;
            dgvMedications.CellDoubleClick += dgvMedications_CellDoubleClick;
            dtpFilterDate.ValueChanged += (s, e) => LoadOrders();
            btnGive.Click += btnGive_Click;

            HideGivePopup();
            ClearSelectedPatient();
            LoadPatients("");   // ipakita lahat ng admitted pagbukas ng form
        }

        // ===== Setup =====

        private void SetupControls()
        {
            foreach (DataGridView dgv in new[] { dgvPatients, dgvMedications })
            {
                dgv.ReadOnly = true;
                dgv.AllowUserToAddRows = false;
                dgv.AllowUserToDeleteRows = false;
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgv.MultiSelect = false;
                dgv.RowHeadersVisible = false;
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }

            dtpFilterDate.Format = DateTimePickerFormat.Long;
            dtpFilterDate.Value = DateTime.Today;

            dtpGiveDateTime.Format = DateTimePickerFormat.Custom;
            dtpGiveDateTime.CustomFormat = "MM/dd/yyyy  hh:mm tt";   // may oras na

            cmbNurse.DropDownStyle = ComboBoxStyle.DropDownList;

            pnlGive.BorderStyle = BorderStyle.None;   // ang window na ang may border
        }

        private void LoadNurses()
        {
            try
            {
                cmbNurse.DataSource = _medController.GetActiveNurses();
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

        // ===== Search patient (taas na dgv) =====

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
                _patients = _patientController.SearchAdmittedPatients(keyword);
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
                AdmissionDate = p.AdmissionDate?.ToString("MM/dd/yyyy") ?? ""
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
            LoadOrders();
        }

        private void ClearSelectedPatient()
        {
            _selectedPatient = null;
            _orders = new List<MedicationOrderRecord>();
            dgvMedications.DataSource = null;
            HideGivePopup();
        }

        // ===== Gamot ng patient (baba na dgv) =====

        private void LoadOrders()
        {
            HideGivePopup();

            if (_selectedPatient == null)
            {
                dgvMedications.DataSource = null;
                return;
            }

            try
            {
                _orders = _medController.GetOrders(_selectedPatient.AdmissionId, dtpFilterDate.Value.Date);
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

            dgvMedications.ClearSelection();
        }

        // ===== Popup =====

        private void dgvMedications_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _orders.Count) return;

            _selectedOrder = _orders[e.RowIndex];
            ShowGivePopup();
        }

        // Totoong window: may title bar at X, at puwedeng hilahin
        private void ShowGivePopup()
        {
            dtpGiveDateTime.MaxDate = DateTime.Now.AddMinutes(1);
            dtpGiveDateTime.Value = DateTime.Now;

            using var dialog = new Form
            {
                Text = "Give Medication",
                FormBorderStyle = FormBorderStyle.FixedSingle,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowIcon = false,
                ShowInTaskbar = false,
                KeyPreview = true,
                Font = Font,
                ClientSize = pnlGive.Size
            };

            dialog.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                    dialog.Close();   // Esc para isara
            };

            dialog.Shown += (s, e) =>
            {
                cmbNurse.SelectedIndex = -1;   // walang naka-preselect na nurse
                cmbNurse.Focus();
            };

            // Ilipat ang pnlGive sa loob ng window
            dialog.Controls.Add(pnlGive);
            pnlGive.Dock = DockStyle.Fill;
            pnlGive.Visible = true;
            _giveDialog = dialog;

            try
            {
                dialog.ShowDialog(this);
            }
            finally
            {
                // Ibalik sa page para hindi ma-dispose kasama ng window
                pnlGive.Visible = false;
                pnlGive.Dock = DockStyle.None;
                Controls.Add(pnlGive);

                _giveDialog = null;
                _selectedOrder = null;
            }
        }

        private void HideGivePopup()
        {
            if (_giveDialog != null)
                _giveDialog.Close();
            else
                pnlGive.Visible = false;

            _selectedOrder = null;
        }

        // ===== Give =====

        private void btnGive_Click(object? sender, EventArgs e)
        {
            if (_selectedOrder == null) return;

            var input = new GiveMedicationInput
            {
                AdmissionMedicineId = _selectedOrder.AdmissionMedicineId,
                NurseId = cmbNurse.SelectedValue is int id ? id : 0,
                AdministeredDateTime = dtpGiveDateTime.Value
            };

            OperationResult result = _medController.GiveMedication(input);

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

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            NurseDashboard nurseDashboard = new NurseDashboard();
            nurseDashboard.FormClosed += (s, args) => this.Close();
            nurseDashboard.Show();
            this.Hide();
        }

        private void btnPatient_Click(object sender, EventArgs e)
        {
            global::HospitalUI.UI.NursePatient.NursePatient nursePatient =
        new global::HospitalUI.UI.NursePatient.NursePatient();

            nursePatient.FormClosed += (s, args) => this.Close();
            nursePatient.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            global::HospitalUI.UI.NurseAddPatient.NurseAddPatient nurseAddPatient =
         new global::HospitalUI.UI.NurseAddPatient.NurseAddPatient();

            nurseAddPatient.FormClosed += (s, args) => this.Close();
            nurseAddPatient.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            global::HospitalUI.UI.NursesNotes.NursesNotes notesForm =
        new global::HospitalUI.UI.NursesNotes.NursesNotes();

            notesForm.FormClosed += (s, args) => this.Close();
            notesForm.Show();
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