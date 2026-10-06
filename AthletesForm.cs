using System;
using System.Windows.Forms;

namespace KickBlastJudo
{
    public partial class AthletesForm : Form
    {
        public AthletesForm()
        {
            InitializeComponent();
            LoadAthletes();
        }

        private void LoadAthletes()
        {
            try
            {
                var athletes = DatabaseHelper.GetAllAthletes();
                dgvAthletes.DataSource = athletes;
                
                if (dgvAthletes.Columns.Contains("AthleteID"))
                    dgvAthletes.Columns["AthleteID"].HeaderText = "ID";
                if (dgvAthletes.Columns.Contains("Name"))
                    dgvAthletes.Columns["Name"].HeaderText = "Athlete Name";
                if (dgvAthletes.Columns.Contains("TrainingPlan"))
                    dgvAthletes.Columns["TrainingPlan"].HeaderText = "Training Plan";
                if (dgvAthletes.Columns.Contains("CurrentWeight"))
                {
                    dgvAthletes.Columns["CurrentWeight"].HeaderText = "Current Wt (kg)";
                    dgvAthletes.Columns["CurrentWeight"].DefaultCellStyle.Format = "N2";
                }
                if (dgvAthletes.Columns.Contains("CompetitionWeightCategory"))
                {
                    dgvAthletes.Columns["CompetitionWeightCategory"].HeaderText = "Comp Wt Category (kg)";
                    dgvAthletes.Columns["CompetitionWeightCategory"].DefaultCellStyle.Format = "N2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading athletes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAthleteName.Text))
            {
                MessageBox.Show("Please enter the athlete name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbTrainingPlan.SelectedItem == null)
            {
                MessageBox.Show("Please select a training plan.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nudCurrentWeight.Value <= 0)
            {
                MessageBox.Show("Current weight must be greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nudCompetitionWeightCategory.Value <= 0)
            {
                MessageBox.Show("Competition weight category must be greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var athlete = new Athlete
                {
                    Name = txtAthleteName.Text.Trim(),
                    TrainingPlan = cmbTrainingPlan.SelectedItem.ToString(),
                    CurrentWeight = nudCurrentWeight.Value,
                    CompetitionWeightCategory = nudCompetitionWeightCategory.Value
                };

                DatabaseHelper.SaveAthlete(athlete);
                MessageBox.Show("Athlete registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                ClearFields();
                LoadAthletes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving athlete: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtAthleteName.Clear();
            cmbTrainingPlan.SelectedIndex = -1;
            nudCurrentWeight.Value = 0;
            nudCompetitionWeightCategory.Value = 0;
            txtAthleteName.Focus();
        }
    }
}
