using Hospital2;
using Hospital2.UI.NurseDashboard;
using HospitalPRAC.BusinessLogic.Controller;
using HospitalPRAC.Model;
using HospitalUI.UI.NurseMedication;
using HospitalUI.UI.NursesNotes;
using System;
using System.Windows.Forms;

namespace HospitalUI.UI.NurseAddPatient
{
    public partial class NurseAddPatient : Form
    {
        private readonly PatientController _patientController = new PatientController();

        public NurseAddPatient()
        {
            InitializeComponent();

            LoadDropdowns();

            // ===== Birthdate limit: 130 years ago hanggang ngayong araw lang =====
            dtpBirthdate.MinDate = DateTime.Today.AddYears(-130);
            dtpBirthdate.MaxDate = DateTime.Today;
            dtpBirthdate.Value = DateTime.Today;

            // ===== Name fields: bawal ang number =====
            txtLastName.KeyPress += NameField_KeyPress;
            txtFirstName.KeyPress += NameField_KeyPress;
            txtMiddleName.KeyPress += NameField_KeyPress;
            txtSuffix.KeyPress += NameField_KeyPress;
            txtAccFullName.KeyPress += NameField_KeyPress;

            rbUnconscious.AutoCheck = false;
            rbUnconscious.Click += rbUnconscious_Click;
            rbUnconscious.CheckedChanged += rbUnconscious_CheckedChanged;
            dtpBirthdate.ValueChanged += dtpBirthdate_ValueChanged;
            btnAddPatient.Click += btnAddPatient_Click;

            ApplyUnconsciousState();
            UpdateAge();
        }

        // ===== Dropdowns =====

        private void LoadDropdowns()
        {
            cmbSex.DropDownStyle = ComboBoxStyle.DropDownList;   // bawal mag-type, pili lang
            cmbSex.Items.Clear();
            cmbSex.Items.AddRange(new object[] { "Male", "Female" });
            cmbSex.SelectedIndex = -1;

            cmbCivilStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCivilStatus.Items.Clear();
            cmbCivilStatus.Items.AddRange(new object[]
            {
                "Single", "Married", "Widowed", "Separated", "Divorced"
            });
            cmbCivilStatus.SelectedIndex = -1;
        }

        // ===== Name input filter =====
        // Letters, space, tuldok (Jr., Ma.), gitling (Dela-Cruz), apostrophe (O'Neil) lang

        private void NameField_KeyPress(object sender, KeyPressEventArgs e)
        {
            char c = e.KeyChar;

            if (char.IsControl(c)) return;   // Backspace, Ctrl+C/V, etc.

            if (!char.IsLetter(c) && c != ' ' && c != '.' && c != '-' && c != '\'')
                e.Handled = true;            // i-block ang number at ibang symbols
        }

        // ===== Unconscious =====

        private void rbUnconscious_Click(object sender, EventArgs e)
        {
            rbUnconscious.Checked = !rbUnconscious.Checked;
        }

        private void rbUnconscious_CheckedChanged(object sender, EventArgs e)
        {
            ApplyUnconsciousState();
        }

        private void ApplyUnconsciousState()
        {
            pnlPatientInfo.Enabled = !rbUnconscious.Checked;
            if (rbUnconscious.Checked)
                ClearPatientInfo();
        }

        // ===== Age =====

        private void dtpBirthdate_ValueChanged(object sender, EventArgs e)
        {
            UpdateAge();
        }

        private void UpdateAge()
        {
            DateTime birth = dtpBirthdate.Value.Date;
            DateTime today = DateTime.Today;

            int age = today.Year - birth.Year;
            if (birth > today.AddYears(-age)) age--;

            lblAge.Text = Math.Max(age, 0).ToString();
        }

        // ===== Clear =====

        private void ClearPatientInfo()
        {
            txtLastName.Clear();
            txtFirstName.Clear();
            txtSuffix.Clear();
            txtMiddleName.Clear();
            dtpBirthdate.Value = DateTime.Today;
            cmbSex.SelectedIndex = -1;
            cmbCivilStatus.SelectedIndex = -1;
            txtAddress.Clear();
            txtContactNo.Clear();
            UpdateAge();
        }

        private void ClearAccompanyingPerson()
        {
            txtAccFullName.Clear();
            txtAccRelationship.Clear();
            txtAccContactNo.Clear();
        }

        // ===== Validation (mabilis na feedback lang; ang main rules ay nasa PatientController) =====

        private bool ValidateForm()
        {
            if (!rbUnconscious.Checked)
            {
                if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                    string.IsNullOrWhiteSpace(txtFirstName.Text))
                {
                    MessageBox.Show("Please fill in the required patient fields (*).",
                        "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (cmbSex.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select Sex.",
                        "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbSex.Focus();
                    return false;
                }
            }

            if (string.IsNullOrWhiteSpace(txtAccFullName.Text))
            {
                MessageBox.Show("Please enter the accompanying person's full name.",
                    "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAccFullName.Focus();
                return false;
            }

            return true;
        }

        // ===== Add Patient =====

        private void btnAddPatient_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            bool unconscious = rbUnconscious.Checked;

            var input = new PatientInput
            {
                IsUnconscious = unconscious,
                LastName = unconscious ? "" : txtLastName.Text.Trim(),
                FirstName = unconscious ? "" : txtFirstName.Text.Trim(),
                MiddleName = unconscious ? "" : txtMiddleName.Text.Trim(),
                Suffix = unconscious ? "" : txtSuffix.Text.Trim(),
                DateOfBirth = dtpBirthdate.Value.Date,
                Age = unconscious ? "" : lblAge.Text,
                Sex = unconscious ? "" : cmbSex.Text,
                CivilStatus = unconscious ? "" : cmbCivilStatus.Text,
                Address = unconscious ? "" : txtAddress.Text.Trim(),
                ContactNumber = unconscious ? "" : txtContactNo.Text.Trim(),

                CompanionName = txtAccFullName.Text.Trim(),
                CompanionRelationship = txtAccRelationship.Text.Trim(),
                CompanionContact = txtAccContactNo.Text.Trim()
            };

            OperationResult result = _patientController.AddPatient(input);

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(result.Message, "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            rbUnconscious.Checked = false;
            ClearPatientInfo();
            ClearAccompanyingPerson();
        }

        // ===== Navigation =====

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            NurseDashboard nurseDashboard = new NurseDashboard();
            nurseDashboard.FormClosed += (s, args) => this.Close();
            nurseDashboard.Show();
        }

        private void btnPatient_Click(object sender, EventArgs e)
        {
            NurseAddPatient nurseAddPatient = new NurseAddPatient();
            nurseAddPatient.FormClosed += (s, args) => this.Close();
            nurseAddPatient.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            global::HospitalUI.UI.NurseMedication.NurseMedication nurseMedication =
                new global::HospitalUI.UI.NurseMedication.NurseMedication();

            nurseMedication.FormClosed += (s, args) => this.Close();

            nurseMedication.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            global::HospitalUI.UI.NursesNotes.NursesNotes nurseNotes =
                new global::HospitalUI.UI.NursesNotes.NursesNotes();

            nurseNotes.FormClosed += (s, args) => this.Close();

            nurseNotes.Show();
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