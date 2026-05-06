namespace ContractsClients
{
    partial class ExecutionStagesForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) { components.Dispose(); } base.Dispose(disposing); }
        private void InitializeComponent()
        {
            dataGridExecutionStages = new DataGridView();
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
            ((System.ComponentModel.ISupportInitialize)dataGridExecutionStages).BeginInit();
            SuspendLayout();
            dataGridExecutionStages.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridExecutionStages.Location = new Point(12, 82);
            dataGridExecutionStages.Name = "dataGridExecutionStages";
            dataGridExecutionStages.Size = new Size(1046, 425);
            dataGridExecutionStages.SelectionChanged += dataGridExecutionStages_SelectionChanged;
            btnAdd.Location = new Point(12, 557); btnAdd.Size = new Size(110, 34); btnAdd.Text = "Добавить"; btnAdd.Click += btnAdd_Click;
            btnEdit.Location = new Point(128, 557); btnEdit.Size = new Size(110, 34); btnEdit.Text = "Изменить"; btnEdit.Click += btnEdit_Click;
            btnDelete.Location = new Point(244, 557); btnDelete.Size = new Size(110, 34); btnDelete.Text = "Удалить"; btnDelete.Click += btnDelete_Click;
            btnRefresh.Location = new Point(360, 557); btnRefresh.Size = new Size(110, 34); btnRefresh.Text = "Обновить"; btnRefresh.Click += btnRefresh_Click;
            labelSearch.AutoSize = true; labelSearch.Location = new Point(12, 13); labelSearch.Text = "Поиск:";
            txtSearch.Location = new Point(73, 10); txtSearch.Size = new Size(214, 27); txtSearch.TextChanged += txtSearch_TextChanged;
            cmbSearchField.DropDownStyle = ComboBoxStyle.DropDownList; cmbSearchField.Location = new Point(408, 10); cmbSearchField.Size = new Size(179, 28); cmbSearchField.SelectedIndexChanged += cmbSearchField_SelectedIndexChanged;
            labelSearchField.AutoSize = true; labelSearchField.Location = new Point(293, 13); labelSearchField.Text = "Искать в поле:";
            labelFilter.AutoSize = true; labelFilter.Location = new Point(12, 49); labelFilter.Text = "Фильтр:";
            cmbFilterField.DropDownStyle = ComboBoxStyle.DropDownList; cmbFilterField.Location = new Point(80, 46); cmbFilterField.Size = new Size(207, 28); cmbFilterField.SelectedIndexChanged += cmbFilterField_SelectedIndexChanged;
            cmbFilterValue.DropDownStyle = ComboBoxStyle.DropDownList; cmbFilterValue.Location = new Point(293, 46); cmbFilterValue.Size = new Size(294, 28); cmbFilterValue.SelectedIndexChanged += cmbFilterValue_SelectedIndexChanged;
            labelSort.AutoSize = true; labelSort.Location = new Point(603, 13); labelSort.Text = "Сортировка";
            cmbSort.DropDownStyle = ComboBoxStyle.DropDownList; cmbSort.Location = new Point(692, 10); cmbSort.Size = new Size(366, 28); cmbSort.SelectedIndexChanged += cmbSort_SelectedIndexChanged;
            btnClearFilters.Location = new Point(603, 44); btnClearFilters.Size = new Size(150, 31); btnClearFilters.Text = "Сбросить отбор"; btnClearFilters.Click += btnClearFilters_Click;
            lblSummary.AutoSize = true; lblSummary.Location = new Point(12, 519); lblSummary.Text = "Показано записей: 0";
            btnFirst.Location = new Point(682, 557); btnFirst.Size = new Size(85, 34); btnFirst.Text = "|<"; btnFirst.Click += btnFirst_Click;
            btnPrevious.Location = new Point(773, 557); btnPrevious.Size = new Size(85, 34); btnPrevious.Text = "<"; btnPrevious.Click += btnPrevious_Click;
            btnNext.Location = new Point(864, 557); btnNext.Size = new Size(85, 34); btnNext.Text = ">"; btnNext.Click += btnNext_Click;
            btnLast.Location = new Point(955, 557); btnLast.Size = new Size(103, 34); btnLast.Text = ">|"; btnLast.Click += btnLast_Click;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1070, 603);
            Controls.AddRange([btnLast, btnNext, btnPrevious, btnFirst, lblSummary, btnClearFilters, cmbSort, labelSort, cmbFilterValue, cmbFilterField, labelFilter, labelSearchField, cmbSearchField, txtSearch, labelSearch, btnRefresh, btnDelete, btnEdit, btnAdd, dataGridExecutionStages]);
            Name = "ExecutionStagesForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Стадии исполнения";
            ((System.ComponentModel.ISupportInitialize)dataGridExecutionStages).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private DataGridView dataGridExecutionStages;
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
