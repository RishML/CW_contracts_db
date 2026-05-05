namespace ContractsClients
{
    partial class Report1Form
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
            labelCustomer = new Label();
            cmbCustomer = new ComboBox();
            labelStage = new Label();
            cmbStage = new ComboBox();
            labelSort = new Label();
            cmbSort = new ComboBox();
            chkOverdueOnly = new CheckBox();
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
            // labelCustomer
            // 
            labelCustomer.AutoSize = true;
            labelCustomer.Location = new Point(226, 15);
            labelCustomer.Name = "labelCustomer";
            labelCustomer.Size = new Size(106, 20);
            labelCustomer.TabIndex = 2;
            labelCustomer.Text = "Организация:";
            // 
            // cmbCustomer
            // 
            cmbCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomer.FormattingEnabled = true;
            cmbCustomer.Location = new Point(338, 12);
            cmbCustomer.Name = "cmbCustomer";
            cmbCustomer.Size = new Size(245, 28);
            cmbCustomer.TabIndex = 3;
            cmbCustomer.SelectedIndexChanged += cmbCustomer_SelectedIndexChanged;
            // 
            // labelStage
            // 
            labelStage.AutoSize = true;
            labelStage.Location = new Point(596, 15);
            labelStage.Name = "labelStage";
            labelStage.Size = new Size(59, 20);
            labelStage.TabIndex = 4;
            labelStage.Text = "Стадия:";
            // 
            // cmbStage
            // 
            cmbStage.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            cmbStage.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStage.FormattingEnabled = true;
            cmbStage.Location = new Point(661, 12);
            cmbStage.Name = "cmbStage";
            cmbStage.Size = new Size(188, 28);
            cmbStage.TabIndex = 5;
            cmbStage.SelectedIndexChanged += cmbStage_SelectedIndexChanged;
            // 
            // labelSort
            // 
            labelSort.AutoSize = true;
            labelSort.Location = new Point(12, 55);
            labelSort.Name = "labelSort";
            labelSort.Size = new Size(83, 20);
            labelSort.TabIndex = 6;
            labelSort.Text = "Сортировка:";
            // 
            // cmbSort
            // 
            cmbSort.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSort.FormattingEnabled = true;
            cmbSort.Location = new Point(101, 52);
            cmbSort.Name = "cmbSort";
            cmbSort.Size = new Size(542, 28);
            cmbSort.TabIndex = 7;
            cmbSort.SelectedIndexChanged += cmbSort_SelectedIndexChanged;
            // 
            // chkOverdueOnly
            // 
            chkOverdueOnly.AutoSize = true;
            chkOverdueOnly.Location = new Point(661, 54);
            chkOverdueOnly.Name = "chkOverdueOnly";
            chkOverdueOnly.Size = new Size(196, 24);
            chkOverdueOnly.TabIndex = 8;
            chkOverdueOnly.Text = "Только просроченные";
            chkOverdueOnly.UseVisualStyleBackColor = true;
            chkOverdueOnly.CheckedChanged += chkOverdueOnly_CheckedChanged;
            // 
            // btnBuildReport
            // 
            btnBuildReport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBuildReport.Location = new Point(979, 48);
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
            dataGridReport.Size = new Size(1061, 472);
            dataGridReport.TabIndex = 10;
            // 
            // txtSummary
            // 
            txtSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtSummary.Location = new Point(12, 610);
            txtSummary.Multiline = true;
            txtSummary.Name = "txtSummary";
            txtSummary.ReadOnly = true;
            txtSummary.Size = new Size(1061, 54);
            txtSummary.TabIndex = 11;
            // 
            // lblSummary
            // 
            lblSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSummary.AutoSize = true;
            lblSummary.Location = new Point(12, 583);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(114, 20);
            lblSummary.TabIndex = 12;
            lblSummary.Text = "Итоги по отчету";
            // 
            // Report1Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1085, 676);
            Controls.Add(lblSummary);
            Controls.Add(txtSummary);
            Controls.Add(dataGridReport);
            Controls.Add(btnBuildReport);
            Controls.Add(chkOverdueOnly);
            Controls.Add(cmbSort);
            Controls.Add(labelSort);
            Controls.Add(cmbStage);
            Controls.Add(labelStage);
            Controls.Add(cmbCustomer);
            Controls.Add(labelCustomer);
            Controls.Add(cmbRole);
            Controls.Add(labelRole);
            MinimumSize = new Size(1103, 723);
            Name = "Report1Form";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчет 1. Сведения по договорам";
            ((System.ComponentModel.ISupportInitialize)dataGridReport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelCustomer;
        private ComboBox cmbCustomer;
        private Label labelRole;
        private ComboBox cmbRole;
        private Label labelStage;
        private ComboBox cmbStage;
        private Label labelSort;
        private ComboBox cmbSort;
        private CheckBox chkOverdueOnly;
        private Button btnBuildReport;
        private DataGridView dataGridReport;
        private TextBox txtSummary;
        private Label lblSummary;
    }
}
