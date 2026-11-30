using Hospital2.UI.NurseDashboard;
using HospitalPRAC.BusinessLogic.Controller;
using HospitalPRAC.Model;
using HospitalUI.UI.NurseAddPatient;
using HospitalUI.UI.NursePatient;

// PALITAN ang namespace para tumugma sa NursesNotes.Designer.cs mo
namespace HospitalUI.UI.NursesNotes
{
    public partial class NursesNotes : Form
    {
        private readonly MedicationController _patientController = new MedicationController();   // search ng admitted patients
        private readonly NursingNoteController _noteController = new NursingNoteController();     // notes

        private List<AdmittedPatientRecord> _patients = new List<AdmittedPatientRecord>();
        private AdmittedPatientRecord? _selectedPatient;   // patient na naka-double-click

        public NursesNotes()
        {
            InitializeComponent();

            SetupControls();
            LoadDropdowns();

            btnSearch.Click += (s, e) => LoadPatients(txtSearch.Text);
            txtSearch.KeyDown += txtSearch_KeyDown;
            dgvPatients.CellDoubleClick += dgvPatients_CellDoubleClick;
            dtpFilterDate.ValueChanged += (s, e) => LoadNotes();
            btnAddNotes.Click += btnAddNotes_Click;     // button sa taas (bubuksan ang popup)
            btnAddNote.Click += btnAddNote_Click;       // button sa loob ng popup (save)
            btnCancel.Click += (s, e) => HidePopup();
            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape && pnlAddNote.Visible)
                    HidePopup();
            };

            HidePopup();
            ClearSelectedPatient();
            LoadPatients("");   // ipakita lahat ng admitted pagbukas ng form
        }

        // ===== Setup =====

        private void SetupControls()
        {
            foreach (DataGridView dgv in new[] { dgvPatients, dgvNotes })
            {
                dgv.ReadOnly = true;
                dgv.AllowUserToAddRows = false;
                dgv.AllowUserToDeleteRows = false;
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgv.MultiSelect = false;
                dgv.RowHeadersVisible = false;
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }

            // Buong text ng D/A/R sa notes
            dgvNotes.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvNotes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            dtpFilterDate.Format = DateTimePickerFormat.Long;
            dtpFilterDate.Value = DateTime.Today;

            dtpNoteDateTime.Format = DateTimePickerFormat.Custom;
            dtpNoteDateTime.CustomFormat = "MM/dd/yyyy  hh:mm tt";

            cmbNurse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            foreach (TextBox t in new[] { txtFocus, txtData, txtAction, txtResponse })
            {
                t.Multiline = true;
                t.ScrollBars = ScrollBars.Vertical;
            }
        }

        private void LoadDropdowns()
        {
            try
            {
                cmbNurse.DataSource = _noteController.GetActiveNurses();
                cmbNurse.DisplayMember = "NurseName";
                cmbNurse.ValueMember = "NurseId";
                cmbNurse.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load nurses: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Ongoing", "Improved", "Resolved", "Worsened" });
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
            btnAddNotes.Enabled = true;
            LoadNotes();
        }

        private void ClearSelectedPatient()
        {
            _selectedPatient = null;
            btnAddNotes.Enabled = false;   // bawal mag-add hangga't walang patient
            dgvNotes.DataSource = null;
            HidePopup();
        }

        // ===== Notes ng patient (baba na dgv) =====

        private void LoadNotes()
        {
            if (_selectedPatient == null)
            {
                dgvNotes.DataSource = null;
                return;
            }

            List<NursingNoteRecord> notes;

            try
            {
                notes = _noteController.GetNotes(_selectedPatient.AdmissionId, dtpFilterDate.Value.Date);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load notes: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dgvNotes.DataSource = notes.Select(n => new
            {
                DateTime = n.NoteDateTime.ToString("MM/dd/yyyy hh:mm tt"),
                Focus = n.FocusProblem,
                Data = n.Data,
                Action = n.Action,
                Response = n.Response,
                Status = n.Status,
                Nurse = n.NurseName
            }).ToList();

            if (dgvNotes.Columns.Count > 0)
            {
                dgvNotes.Columns["DateTime"].HeaderText = "Date / Time";
                dgvNotes.Columns["Focus"].HeaderText = "Focus / Problem";
                dgvNotes.Columns["Data"].HeaderText = "D - Data";
                dgvNotes.Columns["Action"].HeaderText = "A - Action";
                dgvNotes.Columns["Response"].HeaderText = "R - Response";
            }
        }

        // ===== Popup =====

        private void btnAddNotes_Click(object? sender, EventArgs e)
        {
            if (_selectedPatient == null)
            {
                MessageBox.Show("Please select a patient first (double-click a row).",
                    "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ClearPopup();

            // Igitna sa form
            pnlAddNote.Left = (ClientSize.Width - pnlAddNote.Width) / 2;
            pnlAddNote.Top = (ClientSize.Height - pnlAddNote.Height) / 2;
            pnlAddNote.Visible = true;
            pnlAddNote.BringToFront();
            txtFocus.Focus();
        }

        private void HidePopup()
        {
            pnlAddNote.Visible = false;
        }

        private void ClearPopup()
        {
            dtpNoteDateTime.MaxDate = DateTime.Now.AddMinutes(1);
            dtpNoteDateTime.Value = DateTime.Now;
            txtFocus.Clear();
            cmbNurse.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
            txtData.Clear();
            txtAction.Clear();
            txtResponse.Clear();
        }

        // ===== Save =====

        private void btnAddNote_Click(object? sender, EventArgs e)
        {
            if (_selectedPatient == null) return;

            var input = new NursingNoteInput
            {
                AdmissionId = _selectedPatient.AdmissionId,
                NurseId = cmbNurse.SelectedValue is int id ? id : 0,
                NoteDateTime = dtpNoteDateTime.Value,
                FocusProblem = txtFocus.Text,
                Data = txtData.Text,
                Action = txtAction.Text,
                Response = txtResponse.Text,
                Status = cmbStatus.Text
            };

            OperationResult result = _noteController.AddNote(input);

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(result.Message, "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            HidePopup();

            // Ipakita ang araw ng bagong note (kusa nang magre-refresh kapag nagbago ang petsa)
            if (dtpFilterDate.Value.Date != input.NoteDateTime.Date)
                dtpFilterDate.Value = input.NoteDateTime.Date;
            else
                LoadNotes();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            global::Hospital2.Form1 loginForm = new global::Hospital2.Form1();

            loginForm.FormClosed += (s, args) => this.Close();

            loginForm.Show();
            this.Hide();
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
            global::HospitalUI.UI.NursePatient.NursePatient patientForm =
         new global::HospitalUI.UI.NursePatient.NursePatient();

            patientForm.FormClosed += (s, args) => this.Close();
            patientForm.Show();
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

        private void button7_Click(object sender, EventArgs e)
        {
            global::HospitalUI.UI.NurseMedication.NurseMedication nurseMedicationForm =
         new global::HospitalUI.UI.NurseMedication.NurseMedication();

            nurseMedicationForm.FormClosed += (s, args) => this.Close();
            nurseMedicationForm.Show();
            this.Hide();
        }
    }
}