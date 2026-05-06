namespace ContractsClients;

public partial class ContractTypesForm : Form
{
    private readonly InMemoryContractTypesRepository _repository = new();
    private readonly BindingSource _bindingSource = new();
    private List<ContractTypeRecord> _contractTypes = new();
    private int? _selectedContractTypeId;

    public ContractTypesForm()
    {
        InitializeComponent();
        ConfigureGrid();
        ConfigureFilters();
        LoadContractTypes();
    }

    private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilters();
    private void cmbSearchField_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();
    private void cmbFilterValue_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();
    private void cmbSort_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();

    private void cmbFilterField_SelectedIndexChanged(object sender, EventArgs e)
    {
        RefreshFilterValues();
        ApplyFilters();
    }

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
        using EditContractTypeForm editForm = new();
        if (editForm.ShowDialog(this) != DialogResult.OK || editForm.ContractType is null)
        {
            return;
        }

        int newId = _repository.Add(editForm.ContractType);
        LoadContractTypes(newId);
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        ContractTypeRecord? contractType = GetSelectedContractType();
        if (contractType is null)
        {
            MessageBox.Show("Сначала выберите тип договора в таблице.", "Изменение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using EditContractTypeForm editForm = new(contractType);
        if (editForm.ShowDialog(this) != DialogResult.OK || editForm.ContractType is null)
        {
            return;
        }

        _repository.Update(editForm.ContractType);
        LoadContractTypes(editForm.ContractType.ContractTypeId);
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        ContractTypeRecord? contractType = GetSelectedContractType();
        if (contractType is null)
        {
            MessageBox.Show("Сначала выберите тип договора для удаления.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show($"Удалить тип договора \"{contractType.Name}\"?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        _repository.Delete(contractType.ContractTypeId);
        LoadContractTypes();
    }

    private void btnRefresh_Click(object sender, EventArgs e) => LoadContractTypes(_selectedContractTypeId);
    private void btnFirst_Click(object sender, EventArgs e) => MoveSelection(0);
    private void btnLast_Click(object sender, EventArgs e) => MoveSelection(dataGridContractTypes.Rows.Count - 1);

    private void btnPrevious_Click(object sender, EventArgs e)
    {
        int currentIndex = dataGridContractTypes.CurrentCell?.RowIndex ?? 0;
        MoveSelection(currentIndex - 1);
    }

    private void btnNext_Click(object sender, EventArgs e)
    {
        int currentIndex = dataGridContractTypes.CurrentCell?.RowIndex ?? -1;
        MoveSelection(currentIndex + 1);
    }

    private void dataGridContractTypes_SelectionChanged(object sender, EventArgs e)
    {
        if (GetSelectedContractType() is { } contractType)
        {
            _selectedContractTypeId = contractType.ContractTypeId;
        }

        UpdateStatus();
    }

    private void ConfigureGrid()
    {
        dataGridContractTypes.AutoGenerateColumns = false;
        dataGridContractTypes.AllowUserToAddRows = false;
        dataGridContractTypes.AllowUserToDeleteRows = false;
        dataGridContractTypes.AllowUserToResizeRows = false;
        dataGridContractTypes.MultiSelect = false;
        dataGridContractTypes.ReadOnly = true;
        dataGridContractTypes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridContractTypes.RowHeadersVisible = false;
        dataGridContractTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridContractTypes.DataSource = _bindingSource;
        dataGridContractTypes.Columns.Clear();
        dataGridContractTypes.Columns.AddRange(
            CreateTextColumn(nameof(ContractTypeRecord.ContractTypeId), "Код", 70),
            CreateTextColumn(nameof(ContractTypeRecord.Name), "Тип договора", 180),
            CreateTextColumn(nameof(ContractTypeRecord.Description), "Описание", 320));
    }

    private void ConfigureFilters()
    {
        cmbSearchField.Items.AddRange(new object[] { "Все поля", "Тип договора", "Описание" });
        cmbFilterField.Items.AddRange(new object[] { "Без фильтра", "Тип договора" });
        cmbSort.Items.AddRange(new object[] { "Тип договора (А-Я)", "Тип договора (Я-А)", "Код" });
        cmbSearchField.SelectedIndex = 0;
        cmbFilterField.SelectedIndex = 0;
        cmbSort.SelectedIndex = 0;
    }

    private void LoadContractTypes(int? preferredContractTypeId = null)
    {
        _contractTypes = _repository.GetAll();
        RefreshFilterValues();
        ApplyFilters(preferredContractTypeId);
    }

    private void RefreshFilterValues()
    {
        string? previousValue = cmbFilterValue.SelectedItem?.ToString();
        cmbFilterValue.Items.Clear();
        cmbFilterValue.Enabled = cmbFilterField.SelectedIndex > 0;

        if (!cmbFilterValue.Enabled)
        {
            cmbFilterValue.Text = string.Empty;
            return;
        }

        cmbFilterValue.Items.Add("Все");
        foreach (string value in _contractTypes.Select(x => x.Name).Distinct().OrderBy(x => x))
        {
            cmbFilterValue.Items.Add(value);
        }

        int index = cmbFilterValue.Items.IndexOf(previousValue ?? "Все");
        cmbFilterValue.SelectedIndex = index >= 0 ? index : 0;
    }

    private void ApplyFilters(int? preferredContractTypeId = null)
    {
        IEnumerable<ContractTypeRecord> query = _contractTypes;

        string searchText = txtSearch.Text.Trim();
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            string lower = searchText.ToLowerInvariant();
            query = query.Where(x => MatchesSearch(x, lower));
        }

        string filterValue = cmbFilterValue.SelectedItem?.ToString() ?? "Все";
        if (cmbFilterField.SelectedItem?.ToString() == "Тип договора" && filterValue != "Все")
        {
            query = query.Where(x => x.Name == filterValue);
        }

        query = (cmbSort.SelectedItem?.ToString()) switch
        {
            "Тип договора (Я-А)" => query.OrderByDescending(x => x.Name),
            "Код" => query.OrderBy(x => x.ContractTypeId),
            _ => query.OrderBy(x => x.Name)
        };

        _bindingSource.DataSource = query.ToList();
        SelectPreferredRow(preferredContractTypeId ?? _selectedContractTypeId);
        UpdateStatus();
    }

    private bool MatchesSearch(ContractTypeRecord contractType, string lower)
    {
        return (cmbSearchField.SelectedItem?.ToString()) switch
        {
            "Тип договора" => contractType.Name.Contains(lower, StringComparison.CurrentCultureIgnoreCase),
            "Описание" => contractType.Description.Contains(lower, StringComparison.CurrentCultureIgnoreCase),
            _ => contractType.SearchBlob.Contains(lower, StringComparison.CurrentCultureIgnoreCase)
        };
    }

    private void SelectPreferredRow(int? preferredContractTypeId)
    {
        if (dataGridContractTypes.Rows.Count == 0)
        {
            return;
        }

        int rowIndex = 0;
        if (preferredContractTypeId.HasValue)
        {
            for (int i = 0; i < dataGridContractTypes.Rows.Count; i++)
            {
                if (dataGridContractTypes.Rows[i].DataBoundItem is ContractTypeRecord contractType &&
                    contractType.ContractTypeId == preferredContractTypeId.Value)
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
        if (dataGridContractTypes.Rows.Count == 0)
        {
            return;
        }

        int safeIndex = Math.Max(0, Math.Min(targetIndex, dataGridContractTypes.Rows.Count - 1));
        dataGridContractTypes.ClearSelection();
        dataGridContractTypes.Rows[safeIndex].Selected = true;
        dataGridContractTypes.CurrentCell = dataGridContractTypes.Rows[safeIndex].Cells[0];
    }

    private ContractTypeRecord? GetSelectedContractType()
    {
        return dataGridContractTypes.CurrentRow?.DataBoundItem as ContractTypeRecord;
    }

    private void UpdateStatus()
    {
        int total = _contractTypes.Count;
        int visible = _bindingSource.Count;
        ContractTypeRecord? selected = GetSelectedContractType();
        lblSummary.Text = selected is null
            ? $"Показано записей: {visible} из {total}"
            : $"Показано записей: {visible} из {total}. Выбран тип договора \"{selected.Name}\"";
    }

    private static DataGridViewTextBoxColumn CreateTextColumn(string propertyName, string header, int minWidth)
    {
        return new DataGridViewTextBoxColumn { DataPropertyName = propertyName, HeaderText = header, MinimumWidth = minWidth };
    }
}
