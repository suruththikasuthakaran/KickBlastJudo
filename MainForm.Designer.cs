namespace KickBlastJudo
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            lblLogo = new Label();
            btnDashboard = new Button();
            btnFeeRecords = new Button();
            btnFeeCalculation = new Button();
            btnAthletes = new Button();
            btnExit = new Button();
            pnlContent = new Panel();
            lblDashboardTitle = new Label();
            lblWelcome = new Label();
            pnlTotalAthletes = new Panel();
            lblTotalAthletesNumber = new Label();
            lblTotalAthletesText = new Label();
            pnlEligibleAthletes = new Panel();
            lblEligibleAthletesText = new Label();
            lblEligibleAthletesNumber = new Label();
            pnlFeeRecords = new Panel();
            lblFeeRecordsText = new Label();
            lblFeeRecordsNumber = new Label();
            pnlSidebar.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlTotalAthletes.SuspendLayout();
            pnlEligibleAthletes.SuspendLayout();
            pnlFeeRecords.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.Controls.Add(btnExit);
            pnlSidebar.Controls.Add(btnAthletes);
            pnlSidebar.Controls.Add(btnFeeCalculation);
            pnlSidebar.Controls.Add(btnFeeRecords);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(220, 653);
            pnlSidebar.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(0, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(220, 80);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "KICKBLAST JUDO";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(45, 55, 72);
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(15, 100);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(190, 50);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // btnFeeRecords
            // 
            btnFeeRecords.BackColor = Color.FromArgb(45, 55, 72);
            btnFeeRecords.FlatAppearance.BorderSize = 0;
            btnFeeRecords.FlatStyle = FlatStyle.Flat;
            btnFeeRecords.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFeeRecords.ForeColor = Color.White;
            btnFeeRecords.Location = new Point(15, 265);
            btnFeeRecords.Name = "btnFeeRecords";
            btnFeeRecords.Size = new Size(190, 50);
            btnFeeRecords.TabIndex = 2;
            btnFeeRecords.Text = "Fee Records";
            btnFeeRecords.UseVisualStyleBackColor = false;
            // 
            // btnFeeCalculation
            // 
            btnFeeCalculation.BackColor = Color.FromArgb(45, 55, 72);
            btnFeeCalculation.FlatAppearance.BorderSize = 0;
            btnFeeCalculation.FlatStyle = FlatStyle.Flat;
            btnFeeCalculation.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFeeCalculation.ForeColor = Color.White;
            btnFeeCalculation.Location = new Point(15, 210);
            btnFeeCalculation.Name = "btnFeeCalculation";
            btnFeeCalculation.Size = new Size(190, 50);
            btnFeeCalculation.TabIndex = 3;
            btnFeeCalculation.Text = "Fee Calculation";
            btnFeeCalculation.UseVisualStyleBackColor = false;
            // 
            // btnAthletes
            // 
            btnAthletes.BackColor = Color.FromArgb(45, 55, 72);
            btnAthletes.FlatAppearance.BorderSize = 0;
            btnAthletes.FlatStyle = FlatStyle.Flat;
            btnAthletes.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAthletes.ForeColor = Color.White;
            btnAthletes.Location = new Point(15, 155);
            btnAthletes.Name = "btnAthletes";
            btnAthletes.Size = new Size(190, 50);
            btnAthletes.TabIndex = 4;
            btnAthletes.Text = "Athletes";
            btnAthletes.UseVisualStyleBackColor = false;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(45, 55, 72);
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(15, 320);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(190, 50);
            btnExit.TabIndex = 5;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(245, 247, 250);
            pnlContent.Controls.Add(pnlFeeRecords);
            pnlContent.Controls.Add(pnlEligibleAthletes);
            pnlContent.Controls.Add(pnlTotalAthletes);
            pnlContent.Controls.Add(lblWelcome);
            pnlContent.Controls.Add(lblDashboardTitle);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(220, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(862, 653);
            pnlContent.TabIndex = 1;
            // 
            // lblDashboardTitle
            // 
            lblDashboardTitle.AutoSize = true;
            lblDashboardTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDashboardTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblDashboardTitle.Location = new Point(35, 30);
            lblDashboardTitle.Name = "lblDashboardTitle";
            lblDashboardTitle.Size = new Size(211, 50);
            lblDashboardTitle.TabIndex = 0;
            lblDashboardTitle.Text = "Dashboard";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(100, 110, 120);
            lblWelcome.Location = new Point(38, 75);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(493, 25);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Welcome to KickBlast Judo Training Fee Management System";
            // 
            // pnlTotalAthletes
            // 
            pnlTotalAthletes.BackColor = Color.White;
            pnlTotalAthletes.Controls.Add(lblTotalAthletesText);
            pnlTotalAthletes.Controls.Add(lblTotalAthletesNumber);
            pnlTotalAthletes.Location = new Point(40, 130);
            pnlTotalAthletes.Name = "pnlTotalAthletes";
            pnlTotalAthletes.Size = new Size(240, 120);
            pnlTotalAthletes.TabIndex = 2;
            // 
            // lblTotalAthletesNumber
            // 
            lblTotalAthletesNumber.AutoSize = true;
            lblTotalAthletesNumber.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalAthletesNumber.ForeColor = Color.FromArgb(31, 41, 55);
            lblTotalAthletesNumber.Location = new Point(20, 20);
            lblTotalAthletesNumber.Name = "lblTotalAthletesNumber";
            lblTotalAthletesNumber.Size = new Size(46, 54);
            lblTotalAthletesNumber.TabIndex = 0;
            lblTotalAthletesNumber.Text = "0";
            lblTotalAthletesNumber.Click += label1_Click;
            // 
            // lblTotalAthletesText
            // 
            lblTotalAthletesText.AutoSize = true;
            lblTotalAthletesText.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalAthletesText.ForeColor = Color.FromArgb(100, 110, 120);
            lblTotalAthletesText.Location = new Point(20, 75);
            lblTotalAthletesText.Name = "lblTotalAthletesText";
            lblTotalAthletesText.Size = new Size(118, 25);
            lblTotalAthletesText.TabIndex = 1;
            lblTotalAthletesText.Text = "Total Athletes";
            // 
            // pnlEligibleAthletes
            // 
            pnlEligibleAthletes.BackColor = Color.White;
            pnlEligibleAthletes.Controls.Add(lblEligibleAthletesText);
            pnlEligibleAthletes.Controls.Add(lblEligibleAthletesNumber);
            pnlEligibleAthletes.Location = new Point(300, 130);
            pnlEligibleAthletes.Name = "pnlEligibleAthletes";
            pnlEligibleAthletes.Size = new Size(240, 120);
            pnlEligibleAthletes.TabIndex = 3;
            // 
            // lblEligibleAthletesText
            // 
            lblEligibleAthletesText.AutoSize = true;
            lblEligibleAthletesText.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEligibleAthletesText.ForeColor = Color.FromArgb(100, 110, 120);
            lblEligibleAthletesText.Location = new Point(20, 75);
            lblEligibleAthletesText.Name = "lblEligibleAthletesText";
            lblEligibleAthletesText.Size = new Size(172, 25);
            lblEligibleAthletesText.TabIndex = 1;
            lblEligibleAthletesText.Text = "Competition Eligible";
            // 
            // lblEligibleAthletesNumber
            // 
            lblEligibleAthletesNumber.AutoSize = true;
            lblEligibleAthletesNumber.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEligibleAthletesNumber.ForeColor = Color.FromArgb(31, 41, 55);
            lblEligibleAthletesNumber.Location = new Point(20, 20);
            lblEligibleAthletesNumber.Name = "lblEligibleAthletesNumber";
            lblEligibleAthletesNumber.Size = new Size(46, 54);
            lblEligibleAthletesNumber.TabIndex = 0;
            lblEligibleAthletesNumber.Text = "0";
            // 
            // pnlFeeRecords
            // 
            pnlFeeRecords.BackColor = Color.White;
            pnlFeeRecords.Controls.Add(lblFeeRecordsText);
            pnlFeeRecords.Controls.Add(lblFeeRecordsNumber);
            pnlFeeRecords.Location = new Point(560, 130);
            pnlFeeRecords.Name = "pnlFeeRecords";
            pnlFeeRecords.Size = new Size(240, 120);
            pnlFeeRecords.TabIndex = 4;
            // 
            // lblFeeRecordsText
            // 
            lblFeeRecordsText.AutoSize = true;
            lblFeeRecordsText.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFeeRecordsText.ForeColor = Color.FromArgb(100, 110, 120);
            lblFeeRecordsText.Location = new Point(20, 75);
            lblFeeRecordsText.Name = "lblFeeRecordsText";
            lblFeeRecordsText.Size = new Size(178, 25);
            lblFeeRecordsText.TabIndex = 1;
            lblFeeRecordsText.Text = "Monthly Fee Records";
            // 
            // lblFeeRecordsNumber
            // 
            lblFeeRecordsNumber.AutoSize = true;
            lblFeeRecordsNumber.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFeeRecordsNumber.ForeColor = Color.FromArgb(31, 41, 55);
            lblFeeRecordsNumber.Location = new Point(20, 20);
            lblFeeRecordsNumber.Name = "lblFeeRecordsNumber";
            lblFeeRecordsNumber.Size = new Size(46, 54);
            lblFeeRecordsNumber.TabIndex = 0;
            lblFeeRecordsNumber.Text = "0";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(31, 41, 55);
            ClientSize = new Size(1082, 653);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "KickBlast Judo - Training Fee Management System";
            pnlSidebar.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            pnlTotalAthletes.ResumeLayout(false);
            pnlTotalAthletes.PerformLayout();
            pnlEligibleAthletes.ResumeLayout(false);
            pnlEligibleAthletes.PerformLayout();
            pnlFeeRecords.ResumeLayout(false);
            pnlFeeRecords.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Label lblLogo;
        private Button btnDashboard;
        private Button btnExit;
        private Button btnAthletes;
        private Button btnFeeCalculation;
        private Button btnFeeRecords;
        private Panel pnlContent;
        private Panel pnlTotalAthletes;
        private Label lblWelcome;
        private Label lblDashboardTitle;
        private Label lblTotalAthletesNumber;
        private Label lblTotalAthletesText;
        private Panel pnlFeeRecords;
        private Label lblFeeRecordsText;
        private Label lblFeeRecordsNumber;
        private Panel pnlEligibleAthletes;
        private Label lblEligibleAthletesText;
        private Label lblEligibleAthletesNumber;
    }
}
