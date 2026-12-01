using HospitalPRAC.BusinessLogic.Controller;
using HospitalPRAC.Model;
using HospitalPRAC.UI.AdminPatient;
using HospitalPRAC.UI.RoomUI;
using HospitalUI.UI.AdminDiagnosisUI;
using HospitalUI.UI.AdminDischargeUI;
using HospitalUI.UI.AdminServicesUI;

namespace Hospital2.UI
{
    public partial class AdminDashBoard : Form
    {
    
        private readonly NurseDashboardController _countsController = new NurseDashboardController();
        private readonly AvailableRoomController _roomController = new AvailableRoomController();

        public AdminDashBoard()
        {
            InitializeComponent();
            SetupRoomGrid();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible) RefreshDashboard();
        }

        private void RefreshDashboard()
        {
            try
            {
                LoadDashboardCounts();
                LoadAvailableRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the dashboard.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // DASHBOARD CARDS
        private void LoadDashboardCounts()
        {
            NurseDashboardCountsModel counts = _countsController.GetCounts();

            lblTotalPatients.Text = counts.TotalPatients.ToString();
            lblAdmitted.Text = counts.Admitted.ToString();
            lblICU.Text = counts.IcuPatients.ToString();
            lblER.Text = counts.ErPatients.ToString();
        }

        // AVAILABLE ROOM - SETUP NG GRID
        private void SetupRoomGrid()
        {
            dgvAvailableRooms.AutoGenerateColumns = false;
            dgvAvailableRooms.Columns.Clear();
            dgvAvailableRooms.ReadOnly = true;
            dgvAvailableRooms.AllowUserToAddRows = false;
            dgvAvailableRooms.AllowUserToDeleteRows = false;
            dgvAvailableRooms.AllowUserToResizeRows = false;
            dgvAvailableRooms.RowHeadersVisible = false;
            dgvAvailableRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAvailableRooms.MultiSelect = false;
            dgvAvailableRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAvailableRooms.BackgroundColor = Color.White;

            AddRoomColumn(nameof(AvailableRoomModel.RoomNumber), "Room", 80);
            AddRoomColumn(nameof(AvailableRoomModel.TotalBeds), "Total Beds", 70);
            AddRoomColumn(nameof(AvailableRoomModel.OccupiedBeds), "Occupied", 70);
            AddRoomColumn(nameof(AvailableRoomModel.AvailableBeds), "Available", 70);
            AddRoomColumn(nameof(AvailableRoomModel.AvailableBedNumbers), "Available Bed No.", 160);

            dgvAvailableRooms.DataBindingComplete +=
                (s, e) => dgvAvailableRooms.ClearSelection();
        }

        private void AddRoomColumn(string property, string header, int weight)
        {
            dgvAvailableRooms.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "col" + property,
                DataPropertyName = property,
                HeaderText = header,
                FillWeight = weight
            });
        }

        // AVAILABLE ROOM - LOAD DATA
        private void LoadAvailableRooms()
        {
            dgvAvailableRooms.DataSource = _roomController.GetAvailableRooms();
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

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.FormClosed += (s, args) => this.Close();
            loginForm.Show();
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

        private void btnMedications_Click(object sender, EventArgs e)
        {
            var medicationsForm = new global::HospitalUI.UI.AdminMedications.AdminMedications();
            medicationsForm.FormClosed += (s, args) => this.Close();
            medicationsForm.Show();
            this.Hide();
        }
    }
}