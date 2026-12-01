using HospitalPRAC.BusinessLogic.Controller;
using HospitalPRAC.Model;
using HospitalUI.UI.NurseAddPatient;
using HospitalUI.UI.NurseMedication;
using HospitalUI.UI.NursesNotes;
using NursePatientForm = HospitalUI.UI.NursePatient.NursePatient;

namespace Hospital2.UI.NurseDashboard
{
    public partial class NurseDashboard : Form
    {
        private readonly NurseDashboardController _controller = new NurseDashboardController();
        private readonly MedicationDueController _medicationController = new MedicationDueController();

        // Auto refresh ng Medication Due kada 1 minuto
        private readonly System.Windows.Forms.Timer _refreshTimer =
            new System.Windows.Forms.Timer { Interval = 60000 };

        private DataGridView? _dueGrid;

        public NurseDashboard()
        {
            InitializeComponent();

            Load -= NurseDashboard_Load;
            Load += NurseDashboard_Load;

            _refreshTimer.Tick += (s, e) =>
            {
                if (Visible) LoadMedicationDue();
            };
            FormClosed += (s, e) => _refreshTimer.Dispose();
        }

        // FORM LOAD
        private void NurseDashboard_Load(object? sender, EventArgs e)
        {
            LoadCounts();
            SetupMedicationGrid();
            _refreshTimer.Start();
            LoadMedicationDue();
        }

        // DASHBOARD CARDS
        private void LoadCounts()
        {
            try
            {
                NurseDashboardCountsModel counts = _controller.GetCounts();

                lblTotalPatients.Text = counts.TotalPatients.ToString();
                lblAdmitted.Text = counts.Admitted.ToString();
                lblICU.Text = counts.IcuPatients.ToString();
                lblER.Text = counts.ErPatients.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading the dashboard:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // MEDICATION DUE - SETUP NG GRID
        private void SetupMedicationGrid()
        {
            // Gagamitin ang existing DataGridView; kung wala, gagawa ng bago
            _dueGrid = dgvMedicationDue;

            if (_dueGrid == null)
            {
                _dueGrid = new DataGridView
                {
                    Location = new Point(168, 444),
                    Size = new Size(1170, 250)
                };
                Controls.Add(_dueGrid);
                _dueGrid.BringToFront();
            }

            _dueGrid.AutoGenerateColumns = false;
            _dueGrid.Columns.Clear();
            _dueGrid.ReadOnly = true;
            _dueGrid.AllowUserToAddRows = false;
            _dueGrid.AllowUserToDeleteRows = false;
            _dueGrid.AllowUserToResizeRows = false;
            _dueGrid.RowHeadersVisible = false;
            _dueGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _dueGrid.MultiSelect = false;
            _dueGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _dueGrid.BackgroundColor = Color.White;

            AddColumn("TimeText", "Time", 70);
            AddColumn("PatientName", "Patient", 150);
            AddColumn("RoomBed", "Room / Bed", 100);
            AddColumn("MedicineName", "Medicine", 130);
            AddColumn("Dose", "Dose", 70);
            AddColumn("Route", "Route", 70);
            AddColumn("Frequency", "Frequency", 90);
            AddColumn("Status", "Status", 70);

            _dueGrid.CellFormatting += DueGrid_CellFormatting;
            _dueGrid.DataBindingComplete += (s, e) => _dueGrid.ClearSelection();
        }

        private void AddColumn(string property, string header, int weight)
        {
            _dueGrid!.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "col" + property,
                DataPropertyName = property,
                HeaderText = header,
                FillWeight = weight
            });
        }

        private static DataGridView? FindGrid(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is DataGridView grid) return grid;

                DataGridView? inner = FindGrid(control);
                if (inner != null) return inner;
            }
            return null;
        }

        // MEDICATION DUE - LOAD DATA
        private void LoadMedicationDue()
        {
            if (_dueGrid == null) return;

            try
            {
                _dueGrid.DataSource = _medicationController.GetDueToday();
            }
            catch (Exception ex)
            {
                // Itigil ang timer para hindi paulit-ulit ang error message
                _refreshTimer.Stop();

                MessageBox.Show(
                    "Error loading Medication Due:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Pula ang row kapag overdue
        private void DueGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || _dueGrid == null || e.CellStyle == null) return;

            if (_dueGrid.Rows[e.RowIndex].DataBoundItem is MedicationDueModel item && item.IsOverdue)
            {
                e.CellStyle.BackColor = Color.MistyRose;
                e.CellStyle.ForeColor = Color.DarkRed;
            }
        }

        // LOGOUT
        private void btnLogout_Click(object? sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.FormClosed += (s, args) => this.Close();
            loginForm.Show();
            this.Hide();
        }

        // PATIENT PAGE
        private void btnPatient_Click(object? sender, EventArgs e)
        {
            NursePatientForm patientForm = new NursePatientForm();
            patientForm.FormClosed += (s, args) => this.Close();
            patientForm.Show();
            this.Hide();
        }

        private void btnAddPatient_Click(object sender, EventArgs e)
        {
            NurseAddPatient addPatientForm = new NurseAddPatient();
            addPatientForm.FormClosed += (s, args) => this.Close();
            addPatientForm.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            NurseMedication medicationForm = new NurseMedication();
            medicationForm.FormClosed += (s, args) => this.Close();
            medicationForm.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            NursesNotes notesForm = new NursesNotes();
            notesForm.FormClosed += (s, args) => this.Close();
            notesForm.Show();
            this.Hide();
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.FormClosed += (s, args) => this.Close();
            loginForm.Show();
            this.Hide();
        }
    }
}