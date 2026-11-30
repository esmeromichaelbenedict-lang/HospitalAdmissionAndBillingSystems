using Hospital2;
using HospitalPRAC.BusinessLogic.Controller;
using HospitalPRAC.Model;
using HospitalUI.UI.NursesNotes;

namespace HospitalUI.UI.NursePatient
{
    public partial class NursePatient : Form
    {
        private readonly NurseCensusController _controller = new NurseCensusController();

        // BAGO: Admission ID ng patient na naka-open sa profile popup
        private int _currentAdmissionId;

        public NursePatient()
        {
            InitializeComponent();

            // Nakatago ang profile; lalabas lang sa popup window kapag dinouble click
            pnlProfile.Visible = false;

            // DataGridView Settings
            dgvPatients.ReadOnly = true;
            dgvPatients.AllowUserToAddRows = false;
            dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPatients.MultiSelect = false;
            dgvPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPatients.RowHeadersVisible = false;

            // Filter dropdowns: pili lang, bawal mag-type
            cmbWardFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;

            // Magre-refresh lang kapag ang user mismo ang pumili
            cmbWardFilter.SelectionChangeCommitted += Filter_Changed;
            cmbStatusFilter.SelectionChangeCommitted += Filter_Changed;

            Load += NursePatient_Load;
            btnSearch.Click += btnSearch_Click;
            dgvPatients.CellDoubleClick += dgvPatients_CellDoubleClick;
            btnMedication.Click += btnMedication_Click;   // BAGO
        }

        // FORM LOAD
        private void NursePatient_Load(object? sender, EventArgs e)
        {
            LoadFilters();
            LoadCensus();
        }

        // ALL WARDS / ALL STATUS
        private void LoadFilters()
        {
            try
            {
                cmbStatusFilter.Items.Clear();
                cmbStatusFilter.Items.AddRange(_controller.GetStatusFilters());
                cmbStatusFilter.SelectedIndex = 0;

                cmbWardFilter.DataSource = _controller.GetWardFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading the filters:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void Filter_Changed(object? sender, EventArgs e)
        {
            LoadCensus();
        }

        // SEARCH PATIENT
        private void btnSearch_Click(object? sender, EventArgs e)
        {
            LoadCensus();
        }

        // PATIENT CENSUS LIST
        private void LoadCensus()
        {
            try
            {
                int wardId = (cmbWardFilter.SelectedItem as CensusWardOption)?.WardID ?? 0;
                string status = cmbStatusFilter.SelectedItem?.ToString() ?? "";

                dgvPatients.DataSource = _controller.GetCensus(txtSearch.Text, wardId, status);
                dgvPatients.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading the patient list:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // DOUBLE CLICK PATIENT
        private void dgvPatients_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;   // header ang na-click

            if (dgvPatients.Rows[e.RowIndex].DataBoundItem is not NurseCensusItem item)
                return;

            try
            {
                CensusPatientProfile? profile = _controller.GetProfile(item.AdmissionID);

                if (profile == null)
                {
                    MessageBox.Show("Patient record not found.");
                    return;
                }

                ShowProfile(profile);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading the patient:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // PATIENT PROFILE PANEL
        private void ShowProfile(CensusPatientProfile profile)
        {
            _currentAdmissionId = profile.AdmissionID;   // BAGO

            // Patient Profile
            lblFullName.Text = profile.FullName;
            lblAdmissionID.Text = profile.AdmissionID.ToString();
            lblContactNo.Text = profile.ContactNumber;
            lblAgeSex.Text = profile.AgeSex;
            lblBirthdate.Text = profile.Birthdate?.ToString("MMM dd, yyyy") ?? "-";
            lblAddress.Text = profile.Address;

            // Room Information
            lblRoomBed.Text = profile.RoomBed;
            lblAdmissionDate.Text = profile.AdmissionDate?.ToString("MMM dd, yyyy hh:mm tt") ?? "-";
            lblAttending.Text = profile.AttendingPhysician;

            // Overview
            lblDiagnosis.Text = profile.Diagnosis;
            lblChiefComplaint.Text = profile.ChiefComplaint;
            lblStatus.Text = profile.Status;

            OpenProfileWindow();
        }

        // BAGO: MEDICATION BUTTON (nasa loob ng profile popup)
        private void btnMedication_Click(object? sender, EventArgs e)
        {
            if (_currentAdmissionId <= 0)
            {
                MessageBox.Show("No patient selected.");
                return;
            }

            try
            {
                // Ang may-ari ay ang profile popup, para lumabas ito sa ibabaw niya
                IWin32Window owner = pnlProfile.FindForm() ?? this;

                using var medicationForm = new global::HospitalUI.UI.NursePatientMedication.NursePatientMedication(_currentAdmissionId);
                medicationForm.StartPosition = FormStartPosition.CenterParent;
                medicationForm.ShowDialog(owner);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error opening Medication:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // POPUP WINDOW: nagagalaw (i-drag ang title bar) at may X button
        private void OpenProfileWindow()
        {
            // Tandaan ang dating ayos ng panel para maibalik pagkasara
            Control originalParent = pnlProfile.Parent ?? this;
            Point originalLocation = pnlProfile.Location;
            Size originalSize = pnlProfile.Size;
            DockStyle originalDock = pnlProfile.Dock;

            using var popup = new Form
            {
                Text = "Patient Information",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                KeyPreview = true,
                Font = originalParent.Font,
                BackColor = originalParent.BackColor,
                ClientSize = GetProfileWindowSize()
            };

            // Pwede ring isara gamit ang Esc
            popup.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                    popup.Close();
            };

            try
            {
                popup.Controls.Add(pnlProfile);
                pnlProfile.Dock = DockStyle.Fill;
                pnlProfile.AutoScroll = true;
                pnlProfile.Visible = true;

                popup.ShowDialog(this);
            }
            finally
            {
                // Ibalik ang panel bago ma-dispose ang popup, para hindi mabura ang mga label
                pnlProfile.Visible = false;
                originalParent.Controls.Add(pnlProfile);
                pnlProfile.Dock = originalDock;
                pnlProfile.Location = originalLocation;
                pnlProfile.Size = originalSize;
            }
        }

        // Sukat ng popup ayon sa laman ng panel, pero hindi lalampas sa screen
        private Size GetProfileWindowSize()
        {
            pnlProfile.AutoScrollPosition = Point.Empty;

            var parts = pnlProfile.Controls.Cast<Control>().ToList();

            if (parts.Count == 0)
                return pnlProfile.Size;

            // Parehong palugit sa kaliwa/kanan at taas/baba
            int width = parts.Max(c => c.Right) + Math.Max(parts.Min(c => c.Left), 0);
            int height = parts.Max(c => c.Bottom) + Math.Max(parts.Min(c => c.Top), 0);

            Rectangle screen = Screen.FromControl(this).WorkingArea;
            int maxWidth = screen.Width - 40;
            int maxHeight = screen.Height - 50;

            // Dagdag na lapad para sa scrollbar kapag mas mataas ang laman kaysa screen
            if (height > maxHeight)
                width += SystemInformation.VerticalScrollBarWidth;

            return new Size(Math.Min(width, maxWidth), Math.Min(height, maxHeight));
        }

        private void btnNursesNotes_Click(object sender, EventArgs e)
        {
            if (_currentAdmissionId <= 0)
            {
                MessageBox.Show("No patient selected.");
                return;
            }

            try
            {
                IWin32Window owner = pnlProfile.FindForm() ?? this;

                using var notesForm = new global::HospitalUI.UI.NursePatientNotes.NursePatientNotes(_currentAdmissionId);
                notesForm.StartPosition = FormStartPosition.CenterParent;
                notesForm.ShowDialog(owner);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Nurses Notes:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNursesNotess_Click(object sender, EventArgs e)
        {
            var nursesNotesForm = new global::HospitalUI.UI.NursesNotes.NursesNotes();
            nursesNotesForm.FormClosed += (s, args) => this.Show();
            nursesNotesForm.Show();
            this.Hide();
        }

        private void btnMedicationss_Click(object sender, EventArgs e)
        {
            var medicationForm = new global::HospitalUI.UI.NurseMedication.NurseMedication();
            medicationForm.FormClosed += (s, args) => this.Show();
            medicationForm.Show();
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