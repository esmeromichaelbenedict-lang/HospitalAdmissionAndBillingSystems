using Hospital2;
using Hospital2.UI;
using HospitalPRAC.BusinessLogic.Controller;
using HospitalPRAC.Model;
using HospitalPRAC.UI.RoomUI;
using HospitalUI.UI.AdminDiagnosisUI;
using HospitalUI.UI.AdminDischargeUI;
using HospitalUI.UI.AdminMedications;
using HospitalUI.UI.AdminServicesUI;

namespace HospitalPRAC.UI.AdminPatient
{
    public partial class AdmitPatient : Form
    {
        private int selectedPatientID = 0;
        private readonly PatientController _controller = new PatientController();
        private readonly AdmissionController _admissionController = new AdmissionController();

        private bool _loadingDropdowns = false;

        private readonly Dictionary<Button, Color> _buttonColors = new Dictionary<Button, Color>();

        public AdmitPatient()
        {
            InitializeComponent();

            txtLastName.MaxLength = 50;
            txtFirstName.MaxLength = 50;
            txtMI.MaxLength = 50;
            txtSuffix.MaxLength = 10;
            txtCompanionName.MaxLength = 100;
            txtCompanionRelationship.MaxLength = 50;
            txtCompanionContact.MaxLength = 20;
            txtChiefComplaint.MaxLength = 255;
            txtAdmittingDiagnosis.MaxLength = 500;
            txtInsuranceCompany.MaxLength = 100;
            txtMemberID.MaxLength = 50;

            // ===== Name fields: bawal ang number =====
            txtLastName.KeyPress += NameField_KeyPress;
            txtFirstName.KeyPress += NameField_KeyPress;
            txtMI.KeyPress += NameField_KeyPress;
            txtSuffix.KeyPress += NameField_KeyPress;
            txtCompanionName.KeyPress += NameField_KeyPress;

            // ===== Date of Birth: 130 years ago hanggang ngayong araw lang =====
            dtpDOB.MinDate = DateTime.Today.AddYears(-130);
            dtpDOB.MaxDate = DateTime.Today;
            dtpDOB.ValueChanged += dtpDOB_ValueChanged;

            // Admission events
            cmbWard.SelectedIndexChanged += cmbWard_SelectedIndexChanged;
            cmbRoomType.SelectedIndexChanged += cmbRoomType_SelectedIndexChanged;
            cmbRoom.SelectedIndexChanged += cmbRoom_SelectedIndexChanged;
            cmbPayerType.SelectedIndexChanged += cmbPayerType_SelectedIndexChanged;
            btnAdmitPatient.Click += btnAdmitPatient_Click;

            SetupAdmissionControls();

            LoadPatients();
            LoadAdmissionDropdowns();
            SetEditMode(false);
            UpdateAge();
            ClearAdmissionForm();
        }

        private void SetEditMode(bool editing)
        {
            SetButton(btnEdit, !editing);
            SetButton(btnUpdate, editing);
            SetButton(btnDelete, editing);
            SetButton(btnCancel, editing);
        }

        private void SetButton(Button button, bool enabled)
        {
            if (!_buttonColors.ContainsKey(button))
                _buttonColors[button] = button.BackColor;

            button.Enabled = enabled;
            button.BackColor = enabled ? _buttonColors[button] : Color.Gainsboro;
        }

        // ===================== NAME INPUT FILTER =====================
        // Letters, space, tuldok (Jr., Ma.), gitling (Dela-Cruz), apostrophe (O'Neil) lang

        private void NameField_KeyPress(object? sender, KeyPressEventArgs e)
        {
            char c = e.KeyChar;

            if (char.IsControl(c)) return;   // Backspace, Ctrl+C/V, etc.

            if (!char.IsLetter(c) && c != ' ' && c != '.' && c != '-' && c != '\'')
                e.Handled = true;            // i-block ang number at ibang symbols
        }

        // ===================== AGE =====================

        private void dtpDOB_ValueChanged(object? sender, EventArgs e)
        {
            UpdateAge();
        }

        private void UpdateAge()
        {
            DateTime birth = dtpDOB.Value.Date;
            DateTime today = DateTime.Today;

            int age = today.Year - birth.Year;
            if (birth > today.AddYears(-age)) age--;

            lblAge.Text = Math.Max(age, 0).ToString();
        }

        private void LoadPatients(string search = "")
        {
            try
            {
                // Nasa taas ng list ang mga unknown (unconscious) patient
                dgvPatients.DataSource = _controller.GetPatients(search)
                    .OrderByDescending(p => p.IsUnconscious)
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load patients: " + ex.Message);
            }
        }

        private PatientInput ReadForm()
        {
            return new PatientInput
            {
                // Kumpleto na ang info na ilalagay ng admin dito,
                // kaya hindi na "unconscious/unknown" ang pasyente pagka-save.
                IsUnconscious = false,
                LastName = txtLastName.Text,
                FirstName = txtFirstName.Text,
                MiddleName = txtMI.Text,
                Suffix = txtSuffix.Text,
                DateOfBirth = dtpDOB.Value.Date,
                Sex = cmbSex.Text,
                CivilStatus = cmbCivilStatus.Text,
                Age = lblAge.Text,
                Address = txtAddress.Text,
                ContactNumber = txtContactNumber.Text,
                Weight = txtWeight.Text,
                Height = txtHeight.Text,
                CompanionName = txtCompanionName.Text,
                CompanionRelationship = txtCompanionRelationship.Text,
                CompanionContact = txtCompanionContact.Text
            };
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadPatients(txtSearch.Text.Trim());
        }

        // ===================== EDIT / UPDATE / DELETE =====================

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPatients.CurrentRow?.DataBoundItem is not PatientRecord p)
            {
                MessageBox.Show("Please select a patient from the list first.");
                return;
            }

            selectedPatientID = p.PatientID;

            txtLastName.Text = p.LastName;
            txtFirstName.Text = p.FirstName;
            txtMI.Text = p.MiddleName;
            txtSuffix.Text = p.Suffix;

            // I-clamp sa loob ng MinDate/MaxDate para hindi mag-error ang DateTimePicker
            DateTime dob = p.DateOfBirth;
            if (dob > dtpDOB.MaxDate) dob = dtpDOB.MaxDate;
            if (dob < dtpDOB.MinDate) dob = dtpDOB.MinDate;
            dtpDOB.Value = dob;

            cmbSex.Text = p.Sex;
            cmbCivilStatus.Text = p.CivilStatus;
            txtAddress.Text = p.Address;
            txtContactNumber.Text = p.ContactNumber;
            txtWeight.Text = p.Weight?.ToString();
            txtHeight.Text = p.Height?.ToString();

            txtCompanionName.Text = p.CompanionName;
            txtCompanionRelationship.Text = p.CompanionRelationship;
            txtCompanionContact.Text = p.CompanionContact;

            UpdateAge();
            SetEditMode(true);

            if (p.IsUnconscious)
            {
                MessageBox.Show(
                    "This patient was admitted unconscious and has no personal information yet.\n" +
                    "Please fill in the Personal Information, then click Update.",
                    "Unknown Patient", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedPatientID == 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to update this patient?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.No)
                return;

            OperationResult result = _controller.UpdatePatient(selectedPatientID, ReadForm());
            MessageBox.Show(result.Message);

            if (result.Success)
            {
                LoadPatients();
                ClearForm();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedPatientID == 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this patient?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.No)
                return;

            OperationResult result = _controller.DeletePatient(selectedPatientID);
            MessageBox.Show(result.Message);

            if (result.Success)
            {
                LoadPatients();
                ClearForm();
            }
        }

        // ===================== ADMISSION: SETUP =====================

        private void SetupAdmissionControls()
        {
            // Pili lang, bawal mag-type
            foreach (var cmb in new[] { cmbAdmissionType, cmbPriority, cmbWard, cmbRoomType, cmbRoom, cmbBed,
                                        cmbNurse, cmbResident, cmbAttending, cmbPayerType })
                cmb.DropDownStyle = ComboBoxStyle.DropDownList;

            dtpAdmissionDate.Format = DateTimePickerFormat.Custom;
            dtpAdmissionDate.CustomFormat = "MMM dd, yyyy hh:mm tt";

            SetAdmissionDateLimits();
        }

        // Admission Date: ilang araw pabalik lang (late encoding) hanggang ngayong araw.
        // Ang oras na lampas sa "ngayon" ay sasaluhin ng AdmissionController.
        private void SetAdmissionDateLimits()
        {
            DateTime min = DateTime.Today.AddDays(-AdmissionController.MaxAdmissionDaysBack);
            DateTime max = DateTime.Today.AddDays(1).AddSeconds(-1);   // hanggang 11:59:59 PM ngayon

            // Unahin ang MinDate para hindi mag-conflict sa lumang MaxDate
            dtpAdmissionDate.MinDate = DateTimePicker.MinimumDateTime;
            dtpAdmissionDate.MaxDate = max;
            dtpAdmissionDate.MinDate = min;
        }

        private void LoadAdmissionDropdowns()
        {
            try
            {
                _loadingDropdowns = true;

                cmbAdmissionType.DataSource = _admissionController.GetAdmissionTypes();
                cmbPriority.DataSource = _admissionController.GetPriorityLevels();
                cmbPayerType.DataSource = _admissionController.GetPayerTypes();
                cmbWard.DataSource = _admissionController.GetWards();
                cmbResident.DataSource = _admissionController.GetResidents();
                cmbAttending.DataSource = _admissionController.GetAttendingPhysicians();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load admission options: " + ex.Message);
            }
            finally
            {
                _loadingDropdowns = false;
            }
        }

        // ===================== ADMISSION: WARD → ROOM TYPE → ROOM → BED =====================

        // Pagpili ng Ward: room types at nurses ng ward na iyon lang ang lalabas
        private void cmbWard_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_loadingDropdowns) return;

            try
            {
                _loadingDropdowns = true;

                cmbRoom.DataSource = null;
                cmbBed.DataSource = null;

                if (cmbWard.SelectedItem is not WardItem ward)
                {
                    cmbRoomType.DataSource = null;
                    cmbNurse.DataSource = null;
                    return;
                }

                cmbRoomType.DataSource = _admissionController.GetRoomTypes(ward.WardID);
                cmbRoomType.SelectedIndex = -1;

                cmbNurse.DataSource = _admissionController.GetNurses(ward.WardID);
                cmbNurse.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load ward details: " + ex.Message);
            }
            finally
            {
                _loadingDropdowns = false;
            }
        }

        private void cmbRoomType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_loadingDropdowns) return;

            cmbBed.DataSource = null;

            if (cmbWard.SelectedItem is not WardItem ward || cmbRoomType.SelectedItem is not string roomType)
            {
                cmbRoom.DataSource = null;
                return;
            }

            try
            {
                _loadingDropdowns = true;
                cmbRoom.DataSource = _admissionController.GetRooms(ward.WardID, roomType);
                cmbRoom.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load rooms: " + ex.Message);
            }
            finally
            {
                _loadingDropdowns = false;
            }
        }

        private void cmbRoom_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_loadingDropdowns) return;

            if (cmbRoom.SelectedItem is not RoomOption room)
            {
                cmbBed.DataSource = null;
                return;
            }

            try
            {
                cmbBed.DataSource = _admissionController.GetBeds(room.RoomID);
                cmbBed.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load beds: " + ex.Message);
            }
        }

        // ===================== ADMISSION: PAYER =====================

        // Insurance fields: bukas lang kapag hindi Self-Pay
        private void cmbPayerType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bool insured = _admissionController.NeedsInsuranceDetails(cmbPayerType.Text);

            txtInsuranceCompany.Enabled = insured;
            txtMemberID.Enabled = insured;

            if (!insured)
            {
                txtInsuranceCompany.Clear();
                txtMemberID.Clear();
            }
        }

        // ===================== ADMISSION: ADMIT =====================

        private void btnAdmitPatient_Click(object? sender, EventArgs e)
        {
            if (dgvPatients.CurrentRow?.DataBoundItem is not PatientRecord p)
            {
                MessageBox.Show("Please select a patient from the list first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Admit {p.FullName}?",
                "Confirm Admission",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.No)
                return;

            var request = new AdmissionRequest
            {
                PatientID = p.PatientID,
                AdmissionDateTime = dtpAdmissionDate.Value,
                Reason = txtChiefComplaint.Text,
                AdmittingDiagnosis = txtAdmittingDiagnosis.Text,
                AdmissionType = cmbAdmissionType.SelectedItem as AdmissionTypeItem,
                PriorityLevel = cmbPriority.Text,
                Ward = cmbWard.SelectedItem as WardItem,
                Room = cmbRoom.SelectedItem as RoomOption,
                Bed = cmbBed.SelectedItem as BedOption,
                Nurse = cmbNurse.SelectedItem as NurseItem,
                Doctor = cmbResident.SelectedItem as DoctorItem,
                AttendingPhysician = cmbAttending.SelectedItem as DoctorItem,
                PayerType = cmbPayerType.Text,
                InsuranceCompany = txtInsuranceCompany.Text,
                MemberID = txtMemberID.Text
            };

            OperationResult result = _admissionController.AdmitPatient(request);

            MessageBox.Show(result.Message,
                result.Success ? "Success" : "Error",
                MessageBoxButtons.OK,
                result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (result.Success)
            {
                ClearAdmissionForm();
                ClearForm();
                LoadPatients();
            }
        }

        // ===================== CLEAR =====================

        private void ClearForm()
        {
            selectedPatientID = 0;
            SetEditMode(false);

            txtLastName.Clear();
            txtFirstName.Clear();
            txtMI.Clear();
            txtSuffix.Clear();
            txtAddress.Clear();
            txtContactNumber.Clear();
            txtWeight.Clear();
            txtHeight.Clear();

            txtCompanionName.Clear();
            txtCompanionRelationship.Clear();
            txtCompanionContact.Clear();

            cmbSex.SelectedIndex = -1;
            cmbCivilStatus.SelectedIndex = -1;

            dtpDOB.Value = DateTime.Today;
            UpdateAge();

            dgvPatients.ClearSelection();
        }

        private void ClearAdmissionForm()
        {
            _loadingDropdowns = true;

            // I-refresh ang limits (kung naiwang bukas ang form lampas hatinggabi)
            SetAdmissionDateLimits();
            dtpAdmissionDate.Value = DateTime.Now;

            txtChiefComplaint.Clear();
            txtAdmittingDiagnosis.Clear();

            cmbAdmissionType.SelectedIndex = -1;
            cmbPriority.SelectedIndex = -1;
            cmbResident.SelectedIndex = -1;
            cmbAttending.SelectedIndex = -1;

            cmbWard.SelectedIndex = -1;
            cmbRoomType.DataSource = null;
            cmbRoom.DataSource = null;
            cmbBed.DataSource = null;
            cmbNurse.DataSource = null;

            _loadingDropdowns = false;

            // Bumalik sa walang payer, sarado ang insurance fields
            cmbPayerType.SelectedIndex = -1;
            txtInsuranceCompany.Clear();
            txtMemberID.Clear();
            txtInsuranceCompany.Enabled = false;
            txtMemberID.Enabled = false;
        }

        // ===================== NAVIGATION =====================

        private void button1_Click(object sender, EventArgs e)
        {
            AdmitPatient admitPatient = new AdmitPatient();
            admitPatient.FormClosed += (s, args) => this.Close();
            admitPatient.Show();
            this.Hide();
        }

        private void btnRoom_Click(object sender, EventArgs e)
        {
            AdminRoomUI adminRoomUI = new AdminRoomUI();
            adminRoomUI.FormClosed += (s, args) => this.Close();
            adminRoomUI.Show();
            this.Hide();
        }

        private void btnRoom_Click_1(object sender, EventArgs e)
        {
            AdminRoomUI adminRoomUI = new AdminRoomUI();
            adminRoomUI.FormClosed += (s, args) => this.Close();
            adminRoomUI.Show();
            this.Hide();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            AdminDashBoard adminDashBoard = new AdminDashBoard();
            adminDashBoard.FormClosed += (s, args) => this.Close();
            adminDashBoard.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            AdmitPatient admitPatient = new AdmitPatient();
            admitPatient.FormClosed += (s, args) => this.Close();
            admitPatient.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.FormClosed += (s, args) => this.Close();
            loginForm.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            AdminMedications adminMedications = new AdminMedications();
            adminMedications.FormClosed += (s, args) => this.Close();
            adminMedications.Show();
            this.Hide();
        }

        private void btnDiagnosis_Click(object sender, EventArgs e)
        {
            AdminDiagnosisUI diagnosisForm = new AdminDiagnosisUI();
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
            AdminServicesUI servicesForm = new AdminServicesUI();
            servicesForm.FormClosed += (s, args) => this.Close();
            servicesForm.Show();
            this.Hide();
        }
    }
}