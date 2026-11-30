using HospitalPRAC.BusinessLogic.Controller;
using HospitalPRAC.Model;
using HospitalUI.UI.NurseAddPatient;
using HospitalUI.UI.NurseMedication;

// PALITAN ang namespace para tumugma sa NursePatientNotes.Designer.cs mo
namespace HospitalUI.UI.NursePatientNotes
{
    public partial class NursePatientNotes : Form
    {
        private readonly NursingNoteController _controller = new NursingNoteController();
        private readonly int _admissionId;

        // Tinatawag mula sa Patient Profile: new NursePatientNotes(admissionId)
        public NursePatientNotes(int admissionId)
        {
            InitializeComponent();
            _admissionId = admissionId;

            SetupControls();
            LoadDropdowns();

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
            LoadNotes();
        }

        // ===== Setup =====

        private void SetupControls()
        {
            dgvNotes.ReadOnly = true;
            dgvNotes.AllowUserToAddRows = false;
            dgvNotes.AllowUserToDeleteRows = false;
            dgvNotes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNotes.MultiSelect = false;
            dgvNotes.RowHeadersVisible = false;
            dgvNotes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNotes.DefaultCellStyle.WrapMode = DataGridViewTriState.True;   // buong text ng D/A/R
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

            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Ongoing", "Improved", "Resolved", "Worsened" });
        }

        // ===== Listahan ng notes =====

        private void LoadNotes()
        {
            List<NursingNoteRecord> notes;

            try
            {
                notes = _controller.GetNotes(_admissionId, dtpFilterDate.Value.Date);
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
            ClearPopup();

            // Igitna sa ibabaw ng dgv
            pnlAddNote.Left = dgvNotes.Left + (dgvNotes.Width - pnlAddNote.Width) / 2;
            pnlAddNote.Top = dgvNotes.Top + (dgvNotes.Height - pnlAddNote.Height) / 2;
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
            var input = new NursingNoteInput
            {
                AdmissionId = _admissionId,
                NurseId = cmbNurse.SelectedValue is int id ? id : 0,
                NoteDateTime = dtpNoteDateTime.Value,
                FocusProblem = txtFocus.Text,
                Data = txtData.Text,
                Action = txtAction.Text,
                Response = txtResponse.Text,
                Status = cmbStatus.Text
            };

            OperationResult result = _controller.AddNote(input);

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(result.Message, "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            HidePopup();
            dtpFilterDate.Value = input.NoteDateTime.Date;   // ipakita ang araw ng bagong note
            LoadNotes();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            global::HospitalUI.UI.NursePatient.NursePatient nurseAddPatient =
       new global::HospitalUI.UI.NursePatient.NursePatient();

            nurseAddPatient.FormClosed += (s, args) => this.Close();

            nurseAddPatient.Show();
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