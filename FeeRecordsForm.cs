using System;
using System.Windows.Forms;

namespace KickBlastJudo
{
    public partial class FeeRecordsForm : Form
    {
        public FeeRecordsForm()
        {
            InitializeComponent();
            LoadRecords();
        }

        private void LoadRecords()
        {
            try
            {
                var records = DatabaseHelper.GetAllFeeRecords();
                dgvFeeRecords.DataSource = records;

                // Configure columns
                dgvFeeRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

                if (dgvFeeRecords.Columns.Contains("FeeID"))
                    dgvFeeRecords.Columns["FeeID"].HeaderText = "ID";
                
                if (dgvFeeRecords.Columns.Contains("AthleteID"))
                    dgvFeeRecords.Columns["AthleteID"].Visible = false;
                
                if (dgvFeeRecords.Columns.Contains("AthleteName"))
                    dgvFeeRecords.Columns["AthleteName"].HeaderText = "Athlete";
                
                if (dgvFeeRecords.Columns.Contains("Month"))
                {
                    dgvFeeRecords.Columns["Month"].HeaderText = "Month";
                    dgvFeeRecords.Columns["Month"].DefaultCellStyle.Format = "MMMM yyyy";
                }
                
                if (dgvFeeRecords.Columns.Contains("TrainingPlan"))
                    dgvFeeRecords.Columns["TrainingPlan"].HeaderText = "Plan";
                
                if (dgvFeeRecords.Columns.Contains("CompetitionsEntered"))
                    dgvFeeRecords.Columns["CompetitionsEntered"].HeaderText = "Competitions";

                if (dgvFeeRecords.Columns.Contains("PrivateCoachingHours"))
                {
                    dgvFeeRecords.Columns["PrivateCoachingHours"].HeaderText = "Coaching Hours";
                    dgvFeeRecords.Columns["PrivateCoachingHours"].DefaultCellStyle.Format = "N2";
                }

                if (dgvFeeRecords.Columns.Contains("MonthlyTrainingFee"))
                {
                    dgvFeeRecords.Columns["MonthlyTrainingFee"].HeaderText = "Training Fee";
                    dgvFeeRecords.Columns["MonthlyTrainingFee"].DefaultCellStyle.Format = "F2";
                }
                
                if (dgvFeeRecords.Columns.Contains("CompetitionFee"))
                {
                    dgvFeeRecords.Columns["CompetitionFee"].HeaderText = "Competition Fee";
                    dgvFeeRecords.Columns["CompetitionFee"].DefaultCellStyle.Format = "F2";
                }
                
                if (dgvFeeRecords.Columns.Contains("PrivateCoachingFee"))
                {
                    dgvFeeRecords.Columns["PrivateCoachingFee"].HeaderText = "Coaching Fee";
                    dgvFeeRecords.Columns["PrivateCoachingFee"].DefaultCellStyle.Format = "F2";
                }
                
                if (dgvFeeRecords.Columns.Contains("TotalFee"))
                {
                    dgvFeeRecords.Columns["TotalFee"].HeaderText = "Total Fee";
                    dgvFeeRecords.Columns["TotalFee"].DefaultCellStyle.Format = "F2";
                }
                
                if (dgvFeeRecords.Columns.Contains("WeightStatus"))
                    dgvFeeRecords.Columns["WeightStatus"].HeaderText = "Weight Status";

                // Ensure the last column fills the remaining space if needed
                if (dgvFeeRecords.Columns.Contains("WeightStatus"))
                    dgvFeeRecords.Columns["WeightStatus"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading records: {ex.Message}");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadRecords();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFeeRecords.SelectedRows.Count > 0)
            {
                var result = MessageBox.Show("Are you sure you want to delete the selected fee record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int feeId = (int)dgvFeeRecords.SelectedRows[0].Cells["FeeID"].Value;
                        DatabaseHelper.DeleteFeeRecord(feeId);
                        LoadRecords();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting record: {ex.Message}");
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a record to delete.");
            }
        }
    }
}
