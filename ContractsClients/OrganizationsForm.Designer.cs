namespace ContractsClients
{
    partial class OrganizationsForm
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
            dataGridOrganizations = new DataGridView();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            labelSearch = new Label();
            txtSearch = new TextBox();
            cmbSearchField = new ComboBox();
            labelSearchField = new Label();
            labelFilter = new Label();
            cmbFilterField = new ComboBox();
            cmbFilterValue = new ComboBox();
            labelSort = new Label();
            cmbSort = new ComboBox();
            btnClearFilters = new Button();
            lblSummary = new Label();
            btnFirst = new Button();
            btnPrevious = new Button();
            btnNext = new Button();
            btnLast = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridOrganizations).BeginInit();
            SuspendLayout();
            // 
            // dataGridOrganizations
            // 
            dataGridOrganizations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridOrganizations.Location = new Point(12, 82);
            dataGridOrganizations.Name = "dataGridOrganizations";
            dataGridOrganizations.RowHeadersWidth = 51;
            dataGridOrganizations.Size = new Size(1046, 425);
            dataGridOrganizations.TabIndex = 0;
            dataGridOrganizations.SelectionChanged += dataGridOrganizations_SelectionChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 557);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 34);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(128, 557);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(110, 34);
            btnEdit.TabIndex = 2;
            btnEdit.Text = "Изменить";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(244, 557);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 34);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(360, 557);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(110, 34);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Обновить";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // labelSearch
            // 
            labelSearch.AutoSize = true;
            labelSearch.Location = new Point(12, 13);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(55, 20);
            labelSearch.TabIndex = 5;
            labelSearch.Text = "Поиск:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(73, 10);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(214, 27);
            txtSearch.TabIndex = 6;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cmbSearchField
            // 
            cmbSearchField.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSearchField.FormattingEnabled = true;
            cmbSearchField.Location = new Point(408, 10);
            cmbSearchField.Name = "cmbSearchField";
            cmbSearchField.Size = new Size(179, 28);
            cmbSearchField.TabIndex = 7;
            cmbSearchField.SelectedIndexChanged += cmbSearchField_SelectedIndexChanged;
            // 
            // labelSearchField
            // 
            labelSearchField.AutoSize = true;
            labelSearchField.Location = new Point(293, 13);
            labelSearchField.Name = "labelSearchField";
            labelSearchField.Size = new Size(109, 20);
            labelSearchField.TabIndex = 8;
            labelSearchField.Text = "Искать в поле:";
            // 
            // labelFilter
            // 
            labelFilter.AutoSize = true;
            labelFilter.Location = new Point(12, 49);
            labelFilter.Name = "labelFilter";
            labelFilter.Size = new Size(63, 20);
            labelFilter.TabIndex = 9;
            labelFilter.Text = "Фильтр:";
            // 
            // cmbFilterField
            // 
            cmbFilterField.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterField.FormattingEnabled = true;
            cmbFilterField.Location = new Point(80, 46);
            cmbFilterField.Name = "cmbFilterField";
            cmbFilterField.Size = new Size(207, 28);
            cmbFilterField.TabIndex = 10;
            cmbFilterField.SelectedIndexChanged += cmbFilterField_SelectedIndexChanged;
            // 
            // cmbFilterValue
            // 
            cmbFilterValue.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterValue.FormattingEnabled = true;
            cmbFilterValue.Location = new Point(293, 46);
            cmbFilterValue.Name = "cmbFilterValue";
            cmbFilterValue.Size = new Size(294, 28);
            cmbFilterValue.TabIndex = 11;
            cmbFilterValue.SelectedIndexChanged += cmbFilterValue_SelectedIndexChanged;
            // 
            // labelSort
            // 
            labelSort.AutoSize = true;
            labelSort.Location = new Point(594, 13);
            labelSort.Name = "labelSort";
            labelSort.Size = new Size(92, 20);
            labelSort.TabIndex = 12;
            labelSort.Text = "Сортировка";
            // 
            // cmbSort
            // 
            cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSort.FormattingEnabled = true;
            cmbSort.Location = new Point(692, 10);
            cmbSort.Name = "cmbSort";
            cmbSort.Size = new Size(366, 28);
            cmbSort.TabIndex = 13;
            cmbSort.SelectedIndexChanged += cmbSort_SelectedIndexChanged;
            // 
            // btnClearFilters
            // 
            btnClearFilters.Location = new Point(603, 44);
            btnClearFilters.Name = "btnClearFilters";
            btnClearFilters.Size = new Size(150, 31);
            btnClearFilters.TabIndex = 14;
            btnClearFilters.Text = "Сбросить отбор";
            btnClearFilters.UseVisualStyleBackColor = true;
            btnClearFilters.Click += btnClearFilters_Click;
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Location = new Point(12, 519);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(153, 20);
            lblSummary.TabIndex = 15;
            lblSummary.Text = "Показано записей: 0";
            // 
            // btnFirst
            // 
            btnFirst.Location = new Point(682, 557);
            btnFirst.Name = "btnFirst";
            btnFirst.Size = new Size(85, 34);
            btnFirst.TabIndex = 16;
            btnFirst.Text = "|<";
            btnFirst.UseVisualStyleBackColor = true;
            btnFirst.Click += btnFirst_Click;
            // 
            // btnPrevious
            // 
            btnPrevious.Location = new Point(773, 557);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(85, 34);
            btnPrevious.TabIndex = 17;
            btnPrevious.Text = "<";
            btnPrevious.UseVisualStyleBackColor = true;
            btnPrevious.Click += btnPrevious_Click;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(864, 557);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(85, 34);
            btnNext.TabIndex = 18;
            btnNext.Text = ">";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // btnLast
            // 
            btnLast.Location = new Point(955, 557);
            btnLast.Name = "btnLast";
            btnLast.Size = new Size(103, 34);
            btnLast.TabIndex = 19;
            btnLast.Text = ">|";
            btnLast.UseVisualStyleBackColor = true;
            btnLast.Click += btnLast_Click;
            // 
            // OrganizationsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1070, 603);
            Controls.Add(btnLast);
            Controls.Add(btnNext);
            Controls.Add(btnPrevious);
            Controls.Add(btnFirst);
            Controls.Add(lblSummary);
            Controls.Add(btnClearFilters);
            Controls.Add(cmbSort);
            Controls.Add(labelSort);
            Controls.Add(cmbFilterValue);
            Controls.Add(cmbFilterField);
            Controls.Add(labelFilter);
            Controls.Add(labelSearchField);
            Controls.Add(cmbSearchField);
            Controls.Add(txtSearch);
            Controls.Add(labelSearch);
            Controls.Add(btnRefresh);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(dataGridOrganizations);
            Name = "OrganizationsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Организации";
            ((System.ComponentModel.ISupportInitialize)dataGridOrganizations).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridOrganizations;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;
        private Label labelSearch;
        private TextBox txtSearch;
        private ComboBox cmbSearchField;
        private Label labelSearchField;
        private Label labelFilter;
        private ComboBox cmbFilterField;
        private ComboBox cmbFilterValue;
        private Label labelSort;
        private ComboBox cmbSort;
        private Button btnClearFilters;
        private Label lblSummary;
        private Button btnFirst;
        private Button btnPrevious;
        private Button btnNext;
        private Button btnLast;
    }
}
