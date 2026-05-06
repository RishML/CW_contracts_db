namespace ContractsClients
{
    partial class Report3Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelStage = new Label();
            cmbStage = new ComboBox();
            labelRole = new Label();
            cmbRole = new ComboBox();
            labelExecutor = new Label();
            cmbExecutor = new ComboBox();
            labelSort = new Label();
            cmbSort = new ComboBox();
            chkOnlyActive = new CheckBox();
            btnBuildReport = new Button();
            dataGridReport = new DataGridView();
            txtSummary = new TextBox();
            lblSummary = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridReport).BeginInit();
            SuspendLayout();
            // 
            // labelStage
            // 
            labelStage.AutoSize = true;
            labelStage.Location = new Point(12, 15);
            labelStage.Name = "labelStage";
            labelStage.Size = new Size(60, 20);
            labelStage.TabIndex = 0;
            labelStage.Text = "Стадия:";
            // 
            // cmbStage
            // 
            cmbStage.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStage.FormattingEnabled = true;
            cmbStage.Location = new Point(77, 12);
            cmbStage.Name = "cmbStage";
            cmbStage.Size = new Size(220, 28);
            cmbStage.TabIndex = 1;
            cmbStage.SelectedIndexChanged += cmbStage_SelectedIndexChanged;
            // 
            // labelRole
            // 
            labelRole.AutoSize = true;
            labelRole.Location = new Point(306, 15);
            labelRole.Name = "labelRole";
            labelRole.Size = new Size(45, 20);
            labelRole.TabIndex = 2;
            labelRole.Text = "Роль:";
            // 
            // cmbRole
            // 
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(357, 12);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(150, 28);
            cmbRole.TabIndex = 3;
            cmbRole.SelectedIndexChanged += cmbRole_SelectedIndexChanged;
            // 
            // labelExecutor
            // 
            labelExecutor.AutoSize = true;
            labelExecutor.Location = new Point(520, 15);
            labelExecutor.Name = "labelExecutor";
            labelExecutor.Size = new Size(106, 20);
            labelExecutor.TabIndex = 4;
            labelExecutor.Text = "Организация:";
            // 
            // cmbExecutor
            // 
            cmbExecutor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbExecutor.FormattingEnabled = true;
            cmbExecutor.Location = new Point(632, 12);
            cmbExecutor.Name = "cmbExecutor";
            cmbExecutor.Size = new Size(235, 28);
            cmbExecutor.TabIndex = 5;
            cmbExecutor.SelectedIndexChanged += cmbExecutor_SelectedIndexChanged;
            // 
            // labelSort
            // 
            labelSort.AutoSize = true;
            labelSort.Location = new Point(12, 55);
            labelSort.Name = "labelSort";
            labelSort.Size = new Size(95, 20);
            labelSort.TabIndex = 6;
            labelSort.Text = "Сортировка:";
            // 
            // cmbSort
            // 
            cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSort.FormattingEnabled = true;
            cmbSort.Location = new Point(113, 52);
            cmbSort.Name = "cmbSort";
            cmbSort.Size = new Size(287, 28);
            cmbSort.TabIndex = 7;
            cmbSort.SelectedIndexChanged += cmbSort_SelectedIndexChanged;
            // 
            // chkOnlyActive
            // 
            chkOnlyActive.AutoSize = true;
            chkOnlyActive.Location = new Point(416, 54);
            chkOnlyActive.Name = "chkOnlyActive";
            chkOnlyActive.Size = new Size(150, 24);
            chkOnlyActive.TabIndex = 8;
            chkOnlyActive.Text = "Только активные";
            chkOnlyActive.UseVisualStyleBackColor = true;
            chkOnlyActive.CheckedChanged += chkOnlyActive_CheckedChanged;
            // 
            // btnBuildReport
            // 
            btnBuildReport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBuildReport.Location = new Point(951, 48);
            btnBuildReport.Name = "btnBuildReport";
            btnBuildReport.Size = new Size(94, 29);
            btnBuildReport.TabIndex = 9;
            btnBuildReport.Text = "Построить";
            btnBuildReport.UseVisualStyleBackColor = true;
            btnBuildReport.Click += btnBuildReport_Click;
            // 
            // dataGridReport
            // 
            dataGridReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridReport.Location = new Point(12, 93);
            dataGridReport.Name = "dataGridReport";
            dataGridReport.RowHeadersWidth = 51;
            dataGridReport.Size = new Size(1033, 472);
            dataGridReport.TabIndex = 10;
            // 
            // txtSummary
            // 
            txtSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtSummary.Location = new Point(12, 610);
            txtSummary.Multiline = true;
            txtSummary.Name = "txtSummary";
            txtSummary.ReadOnly = true;
            txtSummary.Size = new Size(1033, 54);
            txtSummary.TabIndex = 11;
            // 
            // lblSummary
            // 
            lblSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSummary.AutoSize = true;
            lblSummary.Location = new Point(12, 583);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(120, 20);
            lblSummary.TabIndex = 12;
            lblSummary.Text = "Итоги по отчету";
            // 
            // Report3Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1057, 676);
            Controls.Add(lblSummary);
            Controls.Add(txtSummary);
            Controls.Add(dataGridReport);
            Controls.Add(btnBuildReport);
            Controls.Add(chkOnlyActive);
            Controls.Add(cmbSort);
            Controls.Add(labelSort);
            Controls.Add(cmbExecutor);
            Controls.Add(labelExecutor);
            Controls.Add(cmbRole);
            Controls.Add(labelRole);
            Controls.Add(cmbStage);
            Controls.Add(labelStage);
            MinimumSize = new Size(1075, 723);
            Name = "Report3Form";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчет 3. Сводка по стадиям и исполнителям";
            ((System.ComponentModel.ISupportInitialize)dataGridReport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelStage;
        private ComboBox cmbStage;
        private Label labelRole;
        private ComboBox cmbRole;
        private Label labelExecutor;
        private ComboBox cmbExecutor;
        private Label labelSort;
        private ComboBox cmbSort;
        private CheckBox chkOnlyActive;
        private Button btnBuildReport;
        private DataGridView dataGridReport;
        private TextBox txtSummary;
        private Label lblSummary;
    }
}
