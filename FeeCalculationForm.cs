using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace KickBlastJudo
{
    public partial class FeeCalculationForm : Form
    {
        private List<Athlete> athletes;
        private FeeRecord currentCalculation;

        public FeeCalculationForm()
        {
            InitializeComponent();
            LoadAthletes();
        }

        private void LoadAthletes()
        {
            try
            {
                athletes = DatabaseHelper.GetAllAthletes();
                cmbSelectAthlete.DataSource = athletes;
                cmbSelectAthlete.DisplayMember = "Name";
                cmbSelectAthlete.ValueMember = "AthleteID";
                cmbSelectAthlete.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading athletes: {ex.Message}");
            }
        }

        private void cmbSelectAthlete_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSelectAthlete.SelectedItem is Athlete athlete)
            {
                txtTrainingPlan.Text = athlete.TrainingPlan;
                txtCurrentWeight.Text = athlete.CurrentWeight.ToString("N2");
                txtCompetitionWeight.Text = athlete.CompetitionWeightCategory.ToString("N2");

                if (athlete.TrainingPlan == "Beginner")
                {
                    nudCompetitions.Value = 0;
                    nudCompetitions.Enabled = false;
                }
                else
                {
                    nudCompetitions.Enabled = true;
                }
            }
            btnSaveFee.Enabled = false;
            lblSummary.Text = "Calculate fee to see summary...";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (!(cmbSelectAthlete.SelectedItem is Athlete athlete))
            {
                MessageBox.Show("Please select an athlete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (athlete.TrainingPlan == "Beginner" && nudCompetitions.Value > 0)
            {
                MessageBox.Show("Beginner athletes cannot enter competitions.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudCompetitions.Value = 0;
                return;
            }

            if (nudPrivateCoachingHours.Value < 0 || nudPrivateCoachingHours.Value > FeeConstants.MaxPrivateCoachingHoursPerWeek)
            {
                MessageBox.Show($"Private coaching cannot exceed {FeeConstants.MaxPrivateCoachingHoursPerWeek} hours per week.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal trainingFee = FeeCalculator.CalculateTrainingFee(athlete.TrainingPlan);
            decimal competitionFee = FeeCalculator.CalculateCompetitionFee((int)nudCompetitions.Value);
            decimal coachingFee = FeeCalculator.CalculatePrivateCoachingFee(nudPrivateCoachingHours.Value);
            decimal totalFee = FeeCalculator.CalculateTotalFee(trainingFee, competitionFee, coachingFee);

            string weightStatus = FeeCalculator.CompareWeight(athlete.CurrentWeight, athlete.CompetitionWeightCategory);

            currentCalculation = new FeeRecord
            {
                AthleteID = athlete.AthleteID,
                CompetitionsEntered = (int)nudCompetitions.Value,
                PrivateCoachingHours = nudPrivateCoachingHours.Value,
                MonthlyTrainingFee = trainingFee,
                CompetitionFee = competitionFee,
                PrivateCoachingFee = coachingFee,
                TotalFee = totalFee,
                Month = dtpMonth.Value,
                AthleteName = athlete.Name,
                TrainingPlan = athlete.TrainingPlan,
                WeightStatus = weightStatus
            };

            lblSummary.Text = 
$@"Athlete: {athlete.Name}
Plan: {athlete.TrainingPlan}
-----------------------------
Monthly Fee:     {trainingFee:C2}
Competition Fee: {competitionFee:C2}
Private Coach:   {coachingFee:C2}
-----------------------------
TOTAL COST:      {totalFee:C2}
-----------------------------
Current Weight: {athlete.CurrentWeight:N2} kg
Comp Weight:    {athlete.CompetitionWeightCategory:N2} kg
Status: 
{weightStatus}";

            btnSaveFee.Enabled = true;
        }

        private void btnSaveFee_Click(object sender, EventArgs e)
        {
            if (currentCalculation != null)
            {
                try
                {
                    DatabaseHelper.SaveFeeRecord(currentCalculation);
                    MessageBox.Show("Fee record saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving fee record: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            cmbSelectAthlete.SelectedIndex = -1;
            txtTrainingPlan.Clear();
            txtCurrentWeight.Clear();
            txtCompetitionWeight.Clear();
            nudCompetitions.Value = 0;
            nudCompetitions.Enabled = true;
            nudPrivateCoachingHours.Value = 0;
            dtpMonth.Value = DateTime.Now;
            lblSummary.Text = "Calculate fee to see summary...";
            btnSaveFee.Enabled = false;
            currentCalculation = null;
        }
    }
}
