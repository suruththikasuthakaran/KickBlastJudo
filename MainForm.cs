namespace KickBlastJudo
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadDashboardData();
            
            // Wire up navigation events
            btnDashboard.Click += BtnDashboard_Click;
            btnAthletes.Click += BtnAthletes_Click;
            btnFeeCalculation.Click += BtnFeeCalculation_Click;
            btnFeeRecords.Click += BtnFeeRecords_Click;
            btnExit.Click += BtnExit_Click;
        }

        private void LoadDashboardData()
        {
            try
            {
                lblTotalAthletesNumber.Text = DatabaseHelper.GetTotalAthletesCount().ToString();
                lblEligibleAthletesNumber.Text = DatabaseHelper.GetEligibleAthletesCount().ToString();
                lblFeeRecordsNumber.Text = DatabaseHelper.GetFeeRecordsCount().ToString();
            }
            catch
            {
                // Ignore if DB not ready yet
            }
        }

        private void BtnDashboard_Click(object? sender, EventArgs e)
        {
            LoadDashboardData();
            pnlContent.BringToFront();
        }

        private void BtnAthletes_Click(object? sender, EventArgs e)
        {
            var frm = new AthletesForm();
            frm.ShowDialog();
            LoadDashboardData();
        }

        private void BtnFeeCalculation_Click(object? sender, EventArgs e)
        {
            var frm = new FeeCalculationForm();
            frm.ShowDialog();
            LoadDashboardData();
        }

        private void BtnFeeRecords_Click(object? sender, EventArgs e)
        {
            var frm = new FeeRecordsForm();
            frm.ShowDialog();
            LoadDashboardData();
        }

        private void BtnExit_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
