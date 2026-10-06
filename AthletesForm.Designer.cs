namespace KickBlastJudo
{
    partial class AthletesForm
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
            lblSubtitle = new Label();
            pnlAthleteForm = new Panel();
            lblAthleteName = new Label();
            txtAthleteName = new TextBox();
            lblTrainingPlan = new Label();
            cmbTrainingPlan = new ComboBox();
            lblCurrentWeight = new Label();
            nudCurrentWeight = new NumericUpDown();
            lblCompetitionWeightCategory = new Label();
            nudCompetitionWeightCategory = new NumericUpDown();
            btnSave = new Button();
            btnClear = new Button();
            dgvAthletes = new DataGridView();
            
            pnlAthleteForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCurrentWeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCompetitionWeightCategory).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAthletes).BeginInit();
            SuspendLayout();
            
            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblTitle.Location = new Point(35, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(388, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Athlete Management";
            
            // lblSubtitle
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10.2F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 110, 120);
            lblSubtitle.Location = new Point(38, 75);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(349, 23);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Register and manage KickBlast Judo athletes";
            
            // pnlAthleteForm
            pnlAthleteForm.BackColor = Color.White;
            pnlAthleteForm.Controls.Add(lblAthleteName);
            pnlAthleteForm.Controls.Add(txtAthleteName);
            pnlAthleteForm.Controls.Add(lblTrainingPlan);
            pnlAthleteForm.Controls.Add(cmbTrainingPlan);
            pnlAthleteForm.Controls.Add(lblCurrentWeight);
            pnlAthleteForm.Controls.Add(nudCurrentWeight);
            pnlAthleteForm.Controls.Add(lblCompetitionWeightCategory);
            pnlAthleteForm.Controls.Add(nudCompetitionWeightCategory);
            pnlAthleteForm.Controls.Add(btnSave);
            pnlAthleteForm.Controls.Add(btnClear);
            pnlAthleteForm.Location = new Point(40, 120);
            pnlAthleteForm.Name = "pnlAthleteForm";
            pnlAthleteForm.Size = new Size(800, 210);
            pnlAthleteForm.TabIndex = 2;
            
            // lblAthleteName
            lblAthleteName.AutoSize = true;
            lblAthleteName.Location = new Point(20, 20);
            lblAthleteName.Name = "lblAthleteName";
            lblAthleteName.Size = new Size(101, 20);
            lblAthleteName.Text = "Athlete Name:";
            
            // txtAthleteName
            txtAthleteName.Location = new Point(20, 45);
            txtAthleteName.Name = "txtAthleteName";
            txtAthleteName.Size = new Size(250, 27);
            
            // lblTrainingPlan
            lblTrainingPlan.AutoSize = true;
            lblTrainingPlan.Location = new Point(300, 20);
            lblTrainingPlan.Name = "lblTrainingPlan";
            lblTrainingPlan.Size = new Size(95, 20);
            lblTrainingPlan.Text = "Training Plan:";
            
            // cmbTrainingPlan
            cmbTrainingPlan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTrainingPlan.FormattingEnabled = true;
            cmbTrainingPlan.Items.AddRange(new object[] { "Beginner", "Intermediate", "Elite" });
            cmbTrainingPlan.Location = new Point(300, 45);
            cmbTrainingPlan.Name = "cmbTrainingPlan";
            cmbTrainingPlan.Size = new Size(200, 28);
            
            // lblCurrentWeight
            lblCurrentWeight.AutoSize = true;
            lblCurrentWeight.Location = new Point(20, 90);
            lblCurrentWeight.Name = "lblCurrentWeight";
            lblCurrentWeight.Size = new Size(141, 20);
            lblCurrentWeight.Text = "Current Weight (kg):";
            
            // nudCurrentWeight
            nudCurrentWeight.DecimalPlaces = 2;
            nudCurrentWeight.Location = new Point(20, 115);
            nudCurrentWeight.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudCurrentWeight.Name = "nudCurrentWeight";
            nudCurrentWeight.Size = new Size(250, 27);
            
            // lblCompetitionWeightCategory
            lblCompetitionWeightCategory.AutoSize = true;
            lblCompetitionWeightCategory.Location = new Point(300, 90);
            lblCompetitionWeightCategory.Name = "lblCompetitionWeightCategory";
            lblCompetitionWeightCategory.Size = new Size(240, 20);
            lblCompetitionWeightCategory.Text = "Competition Weight Category (kg):";
            
            // nudCompetitionWeightCategory
            nudCompetitionWeightCategory.DecimalPlaces = 2;
            nudCompetitionWeightCategory.Location = new Point(300, 115);
            nudCompetitionWeightCategory.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudCompetitionWeightCategory.Name = "nudCompetitionWeightCategory";
            nudCompetitionWeightCategory.Size = new Size(200, 27);
            
            // btnSave
            btnSave.BackColor = Color.FromArgb(45, 55, 72);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(20, 160);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 40);
            btnSave.Text = "Save Athlete";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            
            // btnClear
            btnClear.Location = new Point(150, 160);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(120, 40);
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            
            // dgvAthletes
            dgvAthletes.AllowUserToAddRows = false;
            dgvAthletes.AllowUserToDeleteRows = false;
            dgvAthletes.BackgroundColor = Color.White;
            dgvAthletes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAthletes.Location = new Point(40, 350);
            dgvAthletes.Name = "dgvAthletes";
            dgvAthletes.ReadOnly = true;
            dgvAthletes.RowHeadersWidth = 51;
            dgvAthletes.RowTemplate.Height = 29;
            dgvAthletes.Size = new Size(800, 250);
            
            // AthletesForm
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(882, 653);
            Controls.Add(dgvAthletes);
            Controls.Add(pnlAthleteForm);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "AthletesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Athlete Management";
            
            pnlAthleteForm.ResumeLayout(false);
            pnlAthleteForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCurrentWeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCompetitionWeightCategory).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAthletes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlAthleteForm;
        private Label lblAthleteName;
        private TextBox txtAthleteName;
        private Label lblTrainingPlan;
        private ComboBox cmbTrainingPlan;
        private Label lblCurrentWeight;
        private NumericUpDown nudCurrentWeight;
        private Label lblCompetitionWeightCategory;
        private NumericUpDown nudCompetitionWeightCategory;
        private Button btnSave;
        private Button btnClear;
        private DataGridView dgvAthletes;
    }
}