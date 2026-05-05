namespace ContractsClients;

public partial class ExecutionStagesForm : Form
{
    private readonly InMemoryExecutionStagesRepository _repository = new();
    private readonly BindingSource _bindingSource = new();
    private List<ExecutionStageRecord> _stages = new();
    private int? _selectedStageId;

    public ExecutionStagesForm()
    {
        InitializeComponent();
        ConfigureGrid();
        ConfigureFilters();
        LoadStages();
    }

    private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilters();
    private void cmbSearchField_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();
    private void cmbFilterField_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();
    private void cmbFilterValue_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();
    private void cmbSort_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();

    private void btnClearFilters_Click(object sender, EventArgs e)
    {
        txtSearch.Clear();
        cmbSearchField.SelectedIndex = 0;
        cmbFilterField.SelectedIndex = 0;
        cmbSort.SelectedIndex = 0;
        ApplyFilters();
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        using EditExecutionStageForm editForm = new();
        if (editForm.ShowDialog(this) != DialogResult.OK || editForm.ExecutionStage is null) return;
        int newId = _repository.Add(editForm.ExecutionStage);
        LoadStages(newId);
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        ExecutionStageRecord? stage = GetSelectedStage();
        if (stage is null)
        {
            MessageBox.Show("Сначала выберите стадию исполнения в таблице.", "Изменение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using EditExecutionStageForm editForm = new(stage);
        if (editForm.ShowDialog(this) != DialogResult.OK || editForm.ExecutionStage is null) return;
        _repository.Update(editForm.ExecutionStage);
        LoadStages(editForm.ExecutionStage.ExecutionStageId);
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        ExecutionStageRecord? stage = GetSelectedStage();
        if (stage is null)
        {
            MessageBox.Show("Сначала выберите стадию исполнения для удаления.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show($"Удалить стадию \"{stage.Name}\"?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        _repository.Delete(stage.ExecutionStageId);
        LoadStages();
    }

    private void btnRefresh_Click(object sender, EventArgs e) => LoadStages(_selectedStageId);
    private void btnFirst_Click(object sender, EventArgs e) => MoveSelection(0);
    private void btnLast_Click(object sender, EventArgs e) => MoveSelection(dataGridExecutionStages.Rows.Count - 1);

    private void btnPrevious_Click(object sender, EventArgs e)
    {
        int currentIndex = dataGridExecutionStages.CurrentCell?.RowIndex ?? 0;
        MoveSelection(currentIndex - 1);
    }

    private void btnNext_Click(object sender, EventArgs e)
    {
        int currentIndex = dataGridExecutionStages.CurrentCell?.RowIndex ?? -1;
        MoveSelection(currentIndex + 1);
    }

    private void dataGridExecutionStages_SelectionChanged(object sender, EventArgs e)
    {
        if (GetSelectedStage() is { } stage)
        {
            _selectedStageId = stage.ExecutionStageId;
        }
        UpdateStatus();
    }

    private void ConfigureGrid()
    {
        dataGridExecutionStages.AutoGenerateColumns = false;
        dataGridExecutionStages.AllowUserToAddRows = false;
        dataGridExecutionStages.AllowUserToDeleteRows = false;
        dataGridExecutionStages.AllowUserToResizeRows = false;
        dataGridExecutionStages.MultiSelect = false;
        dataGridExecutionStages.ReadOnly = true;
        dataGridExecutionStages.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridExecutionStages.RowHeadersVisible = false;
        dataGridExecutionStages.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridExecutionStages.DataSource = _bindingSource;
        dataGridExecutionStages.Columns.Clear();
        dataGridExecutionStages.Columns.AddRange(
            CreateTextColumn(nameof(ExecutionStageRecord.ExecutionStageId), "Код", 70),
            CreateTextColumn(nameof(ExecutionStageRecord.Name), "Стадия исполнения", 180),
            CreateTextColumn(nameof(ExecutionStageRecord.Description), "Описание", 320));
    }

    private void ConfigureFilters()
    {
        cmbSearchField.Items.AddRange(new object[] { "Все поля", "Стадия исполнения", "Описание" });
        cmbFilterField.Items.AddRange(new object[] { "Без фильтра" });
        cmbSort.Items.AddRange(new object[] { "Стадия исполнения (А-Я)", "Стадия исполнения (Я-А)", "Код" });
        cmbSearchField.SelectedIndex = 0;
        cmbFilterField.SelectedIndex = 0;
        cmbSort.SelectedIndex = 0;
    }

    private void LoadStages(int? preferredStageId = null)
    {
        _stages = _repository.GetAll();
        ApplyFilters(preferredStageId);
    }

    private void ApplyFilters(int? preferredStageId = null)
    {
        IEnumerable<ExecutionStageRecord> query = _stages;
        string searchText = txtSearch.Text.Trim();
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            string lower = searchText.ToLowerInvariant();
            query = query.Where(x => x.SearchBlob.Contains(lower, StringComparison.CurrentCultureIgnoreCase));
        }

        query = (cmbSort.SelectedItem?.ToString()) switch
        {
            "Стадия исполнения (Я-А)" => query.OrderByDescending(x => x.Name),
            "Код" => query.OrderBy(x => x.ExecutionStageId),
            _ => query.OrderBy(x => x.Name)
        };

        _bindingSource.DataSource = query.ToList();
        SelectPreferredRow(preferredStageId ?? _selectedStageId);
        UpdateStatus();
    }

    private void SelectPreferredRow(int? preferredStageId)
    {
        if (dataGridExecutionStages.Rows.Count == 0) return;
        int rowIndex = 0;
        if (preferredStageId.HasValue)
        {
            for (int i = 0; i < dataGridExecutionStages.Rows.Count; i++)
            {
                if (dataGridExecutionStages.Rows[i].DataBoundItem is ExecutionStageRecord stage && stage.ExecutionStageId == preferredStageId.Value)
                {
                    rowIndex = i;
                    break;
                }
            }
        }
        MoveSelection(rowIndex);
    }

    private void MoveSelection(int targetIndex)
    {
        if (dataGridExecutionStages.Rows.Count == 0) return;
        int safeIndex = Math.Max(0, Math.Min(targetIndex, dataGridExecutionStages.Rows.Count - 1));
        dataGridExecutionStages.ClearSelection();
        dataGridExecutionStages.Rows[safeIndex].Selected = true;
        dataGridExecutionStages.CurrentCell = dataGridExecutionStages.Rows[safeIndex].Cells[0];
    }

    private ExecutionStageRecord? GetSelectedStage() => dataGridExecutionStages.CurrentRow?.DataBoundItem as ExecutionStageRecord;

    private void UpdateStatus()
    {
        int total = _stages.Count;
        int visible = _bindingSource.Count;
        ExecutionStageRecord? selected = GetSelectedStage();
        lblSummary.Text = selected is null
            ? $"Показано записей: {visible} из {total}"
            : $"Показано записей: {visible} из {total}. Выбрана стадия \"{selected.Name}\"";
    }

    private static DataGridViewTextBoxColumn CreateTextColumn(string propertyName, string header, int minWidth)
    {
        return new DataGridViewTextBoxColumn { DataPropertyName = propertyName, HeaderText = header, MinimumWidth = minWidth };
    }
}
