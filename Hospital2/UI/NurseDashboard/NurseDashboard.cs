using HospitalPRAC.BusinessLogic.Controller;
using HospitalPRAC.Model;
using HospitalUI.UI.NurseAddPatient;
using NursePatientForm = HospitalUI.UI.NursePatient.NursePatient;

namespace Hospital2.UI.NurseDashboard
{
    public partial class NurseDashboard : Form
    {
        private readonly NurseDashboardController _controller = new NurseDashboardController();

        public NurseDashboard()
        {
            InitializeComponent();

            Load -= NurseDashboard_Load;
            Load += NurseDashboard_Load;
        }

        // FORM LOAD
        private void NurseDashboard_Load(object? sender, EventArgs e)
        {
            LoadCounts();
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
    }
}