using System;
using System.Drawing;
using System.Windows.Forms;

namespace KickBlastJudo
{
    partial class FeeCalculationForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            pnlForm = new Panel();
            lblSelectAthlete = new Label();
            cmbSelectAthlete = new ComboBox();
            lblMonth = new Label();
            dtpMonth = new DateTimePicker();
            lblTrainingPlan = new Label();
            txtTrainingPlan = new TextBox();
            lblCurrentWeight = new Label();
            txtCurrentWeight = new TextBox();
            lblCompetitionWeight = new Label();
            txtCompetitionWeight = new TextBox();
            lblCompetitions = new Label();
            nudCompetitions = new NumericUpDown();
            lblPrivateCoaching = new Label();
            nudPrivateCoachingHours = new NumericUpDown();
            btnCalculate = new Button();
            btnSaveFee = new Button();
            btnClear = new Button();
            
            pnlSummary = new Panel();
            lblSummaryTitle = new Label();
            lblSummary = new Label();

            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCompetitions).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrivateCoachingHours).BeginInit();
            pnlSummary.SuspendLayout();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblTitle.Location = new Point(35, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(295, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Fee Calculation";

            // pnlForm
            pnlForm.BackColor = Color.White;
            pnlForm.Controls.Add(lblSelectAthlete);
            pnlForm.Controls.Add(cmbSelectAthlete);
            pnlForm.Controls.Add(lblMonth);
            pnlForm.Controls.Add(dtpMonth);
            pnlForm.Controls.Add(lblTrainingPlan);
            pnlForm.Controls.Add(txtTrainingPlan);
            pnlForm.Controls.Add(lblCurrentWeight);
            pnlForm.Controls.Add(txtCurrentWeight);
            pnlForm.Controls.Add(lblCompetitionWeight);
            pnlForm.Controls.Add(txtCompetitionWeight);
            pnlForm.Controls.Add(lblCompetitions);
            pnlForm.Controls.Add(nudCompetitions);
            pnlForm.Controls.Add(lblPrivateCoaching);
            pnlForm.Controls.Add(nudPrivateCoachingHours);
            pnlForm.Controls.Add(btnCalculate);
            pnlForm.Controls.Add(btnSaveFee);
            pnlForm.Controls.Add(btnClear);
            pnlForm.Location = new Point(40, 100);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(450, 480);
            pnlForm.TabIndex = 1;

            // Labels and Inputs
            int startY = 20;
            int stepY = 60;

            lblSelectAthlete.Location = new Point(20, startY);
            lblSelectAthlete.Text = "Select Athlete:";
            cmbSelectAthlete.Location = new Point(20, startY + 20);
            cmbSelectAthlete.Size = new Size(400, 28);
            cmbSelectAthlete.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSelectAthlete.SelectedIndexChanged += cmbSelectAthlete_SelectedIndexChanged;

            startY += stepY;
            lblMonth.Location = new Point(20, startY);
            lblMonth.Text = "Month:";
            dtpMonth.Location = new Point(20, startY + 20);
            dtpMonth.Size = new Size(400, 27);
            dtpMonth.Format = DateTimePickerFormat.Custom;
            dtpMonth.CustomFormat = "MMMM yyyy";

            startY += stepY;
            lblTrainingPlan.Location = new Point(20, startY);
            lblTrainingPlan.Text = "Training Plan:";
            txtTrainingPlan.Location = new Point(20, startY + 20);
            txtTrainingPlan.Size = new Size(190, 27);
            txtTrainingPlan.ReadOnly = true;

            lblCurrentWeight.Location = new Point(230, startY);
            lblCurrentWeight.Text = "Current Wt (kg):";
            txtCurrentWeight.Location = new Point(230, startY + 20);
            txtCurrentWeight.Size = new Size(90, 27);
            txtCurrentWeight.ReadOnly = true;

            lblCompetitionWeight.Location = new Point(330, startY);
            lblCompetitionWeight.Text = "Comp Wt:";
            txtCompetitionWeight.Location = new Point(330, startY + 20);
            txtCompetitionWeight.Size = new Size(90, 27);
            txtCompetitionWeight.ReadOnly = true;

            startY += stepY;
            lblCompetitions.Location = new Point(20, startY);
            lblCompetitions.Text = "Competitions Entered:";
            nudCompetitions.Location = new Point(20, startY + 20);
            nudCompetitions.Size = new Size(190, 27);

            lblPrivateCoaching.Location = new Point(230, startY);
            lblPrivateCoaching.Text = "Private Coaching (hrs/wk):";
            lblPrivateCoaching.Size = new Size(200, 20);
            nudPrivateCoachingHours.Location = new Point(230, startY + 20);
            nudPrivateCoachingHours.Size = new Size(190, 27);
            nudPrivateCoachingHours.DecimalPlaces = 2;
            nudPrivateCoachingHours.Maximum = new decimal(new int[] { 5, 0, 0, 0 }); // Max 5 hours per week

            startY += stepY + 20;
            btnCalculate.Location = new Point(20, startY);
            btnCalculate.Size = new Size(120, 40);
            btnCalculate.Text = "Calculate Fee";
            btnCalculate.BackColor = Color.FromArgb(45, 55, 72);
            btnCalculate.ForeColor = Color.White;
            btnCalculate.Click += btnCalculate_Click;

            btnSaveFee.Location = new Point(150, startY);
            btnSaveFee.Size = new Size(120, 40);
            btnSaveFee.Text = "Save Fee";
            btnSaveFee.BackColor = Color.FromArgb(45, 55, 72);
            btnSaveFee.ForeColor = Color.White;
            btnSaveFee.Enabled = false;
            btnSaveFee.Click += btnSaveFee_Click;

            btnClear.Location = new Point(280, startY);
            btnClear.Size = new Size(120, 40);
            btnClear.Text = "Clear";
            btnClear.Click += btnClear_Click;

            // pnlSummary
            pnlSummary.BackColor = Color.White;
            pnlSummary.Controls.Add(lblSummaryTitle);
            pnlSummary.Controls.Add(lblSummary);
            pnlSummary.Location = new Point(520, 100);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Size = new Size(320, 480);
            pnlSummary.TabIndex = 2;

            lblSummaryTitle.AutoSize = true;
            lblSummaryTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            lblSummaryTitle.Location = new Point(20, 20);
            lblSummaryTitle.Text = "Itemised Cost Summary";

            lblSummary.Location = new Point(20, 60);
            lblSummary.Size = new Size(280, 400);
            lblSummary.Font = new Font("Consolas", 10F);
            lblSummary.Text = "Calculate fee to see summary...";

            // Form
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(882, 653);
            Controls.Add(pnlSummary);
            Controls.Add(pnlForm);
            Controls.Add(lblTitle);
            Name = "FeeCalculationForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Fee Calculation";

            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCompetitions).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrivateCoachingHours).EndInit();
            pnlSummary.ResumeLayout(false);
            pnlSummary.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Panel pnlForm;
        private Label lblSelectAthlete;
        private ComboBox cmbSelectAthlete;
        private Label lblMonth;
        private DateTimePicker dtpMonth;
        private Label lblTrainingPlan;
        private TextBox txtTrainingPlan;
        private Label lblCurrentWeight;
        private TextBox txtCurrentWeight;
        private Label lblCompetitionWeight;
        private TextBox txtCompetitionWeight;
        private Label lblCompetitions;
        private NumericUpDown nudCompetitions;
        private Label lblPrivateCoaching;
        private NumericUpDown nudPrivateCoachingHours;
        private Button btnCalculate;
        private Button btnSaveFee;
        private Button btnClear;
        private Panel pnlSummary;
        private Label lblSummaryTitle;
        private Label lblSummary;
    }
}
