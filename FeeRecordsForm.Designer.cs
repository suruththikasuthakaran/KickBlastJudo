using System;
using System.Drawing;
using System.Windows.Forms;

namespace KickBlastJudo
{
    partial class FeeRecordsForm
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
            dgvFeeRecords = new DataGridView();
            btnRefresh = new Button();
            btnDelete = new Button();

            ((System.ComponentModel.ISupportInitialize)dgvFeeRecords).BeginInit();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblTitle.Location = new Point(35, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(233, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Fee Records";

            // lblSubtitle
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10.2F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 110, 120);
            lblSubtitle.Location = new Point(38, 75);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(244, 23);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "View and manage fee records";

            // btnRefresh
            btnRefresh.Location = new Point(40, 120);
            btnRefresh.Size = new Size(120, 40);
            btnRefresh.Text = "Refresh";
            btnRefresh.Click += btnRefresh_Click;

            // btnDelete
            btnDelete.Location = new Point(170, 120);
            btnDelete.Size = new Size(120, 40);
            btnDelete.Text = "Delete Selected";
            btnDelete.Click += btnDelete_Click;

            // dgvFeeRecords
            dgvFeeRecords.AllowUserToAddRows = false;
            dgvFeeRecords.AllowUserToDeleteRows = false;
            dgvFeeRecords.BackgroundColor = Color.White;
            dgvFeeRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFeeRecords.Location = new Point(40, 180);
            dgvFeeRecords.Name = "dgvFeeRecords";
            dgvFeeRecords.ReadOnly = true;
            dgvFeeRecords.RowHeadersWidth = 51;
            dgvFeeRecords.RowTemplate.Height = 29;
            dgvFeeRecords.Size = new Size(800, 400);
            dgvFeeRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Form
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(882, 653);
            Controls.Add(btnDelete);
            Controls.Add(btnRefresh);
            Controls.Add(dgvFeeRecords);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "FeeRecordsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Fee Records";

            ((System.ComponentModel.ISupportInitialize)dgvFeeRecords).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private DataGridView dgvFeeRecords;
        private Button btnRefresh;
        private Button btnDelete;
    }
}
