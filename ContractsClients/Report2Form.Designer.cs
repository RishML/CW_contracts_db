namespace ContractsClients
{
    partial class Report2Form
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
            labelRole = new Label();
            cmbRole = new ComboBox();
            labelExecutor = new Label();
            cmbExecutor = new ComboBox();
            labelContractType = new Label();
            cmbContractType = new ComboBox();
            labelSort = new Label();
            cmbSort = new ComboBox();
            chkCurrentMonthOnly = new CheckBox();
            btnBuildReport = new Button();
            dataGridReport = new DataGridView();
            txtSummary = new TextBox();
            lblSummary = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridReport).BeginInit();
            SuspendLayout();
            // 
            // 
            // labelRole
            // 
            labelRole.AutoSize = true;
            labelRole.Location = new Point(12, 15);
            labelRole.Name = "labelRole";
            labelRole.Size = new Size(45, 20);
            labelRole.TabIndex = 0;
            labelRole.Text = "Роль:";
            // 
            // cmbRole
            // 
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(63, 12);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(150, 28);
            cmbRole.TabIndex = 1;
            cmbRole.SelectedIndexChanged += cmbRole_SelectedIndexChanged;
            // 
            // labelExecutor
            // 
            labelExecutor.AutoSize = true;
            labelExecutor.Location = new Point(226, 15);
            labelExecutor.Name = "labelExecutor";
            labelExecutor.Size = new Size(106, 20);
            labelExecutor.TabIndex = 2;
            labelExecutor.Text = "Организация:";
            // 
            // cmbExecutor
            // 
            cmbExecutor.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            cmbExecutor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbExecutor.FormattingEnabled = true;
            cmbExecutor.Location = new Point(338, 12);
            cmbExecutor.Name = "cmbExecutor";
            cmbExecutor.Size = new Size(245, 28);
            cmbExecutor.TabIndex = 3;
            cmbExecutor.SelectedIndexChanged += cmbExecutor_SelectedIndexChanged;
            // 
            // labelContractType
            // 
            labelContractType.AutoSize = true;
            labelContractType.Location = new Point(596, 15);
            labelContractType.Name = "labelContractType";
            labelContractType.Size = new Size(108, 20);
            labelContractType.TabIndex = 4;
            labelContractType.Text = "Тип договора:";
            // 
            // cmbContractType
            // 
            cmbContractType.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            cmbContractType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbContractType.FormattingEnabled = true;
            cmbContractType.Location = new Point(711, 12);
            cmbContractType.Name = "cmbContractType";
            cmbContractType.Size = new Size(190, 28);
            cmbContractType.TabIndex = 5;
            cmbContractType.SelectedIndexChanged += cmbContractType_SelectedIndexChanged;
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
            cmbSort.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSort.FormattingEnabled = true;
            cmbSort.Location = new Point(113, 52);
            cmbSort.Name = "cmbSort";
            cmbSort.Size = new Size(530, 28);
            cmbSort.TabIndex = 7;
            cmbSort.SelectedIndexChanged += cmbSort_SelectedIndexChanged;
            // 
            // chkCurrentMonthOnly
            // 
            chkCurrentMonthOnly.AutoSize = true;
            chkCurrentMonthOnly.Location = new Point(661, 54);
            chkCurrentMonthOnly.Name = "chkCurrentMonthOnly";
            chkCurrentMonthOnly.Size = new Size(159, 24);
            chkCurrentMonthOnly.TabIndex = 8;
            chkCurrentMonthOnly.Text = "Только этот месяц";
            chkCurrentMonthOnly.UseVisualStyleBackColor = true;
            chkCurrentMonthOnly.CheckedChanged += chkCurrentMonthOnly_CheckedChanged;
            // 
            // btnBuildReport
            // 
            btnBuildReport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBuildReport.Location = new Point(1001, 48);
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
            dataGridReport.Size = new Size(1083, 472);
            dataGridReport.TabIndex = 10;
            // 
            // txtSummary
            // 
            txtSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtSummary.Location = new Point(12, 610);
            txtSummary.Multiline = true;
            txtSummary.Name = "txtSummary";
            txtSummary.ReadOnly = true;
            txtSummary.Size = new Size(1083, 54);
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
            // Report2Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1107, 676);
            Controls.Add(lblSummary);
            Controls.Add(txtSummary);
            Controls.Add(dataGridReport);
            Controls.Add(btnBuildReport);
            Controls.Add(chkCurrentMonthOnly);
            Controls.Add(cmbSort);
            Controls.Add(labelSort);
            Controls.Add(cmbContractType);
            Controls.Add(labelContractType);
            Controls.Add(cmbExecutor);
            Controls.Add(labelExecutor);
            Controls.Add(cmbRole);
            Controls.Add(labelRole);
            MinimumSize = new Size(1125, 723);
            Name = "Report2Form";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчет 2. График исполнения договоров";
            ((System.ComponentModel.ISupportInitialize)dataGridReport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelExecutor;
        private ComboBox cmbExecutor;
        private Label labelRole;
        private ComboBox cmbRole;
        private Label labelContractType;
        private ComboBox cmbContractType;
        private Label labelSort;
        private ComboBox cmbSort;
        private CheckBox chkCurrentMonthOnly;
        private Button btnBuildReport;
        private DataGridView dataGridReport;
        private TextBox txtSummary;
        private Label lblSummary;
    }
}
