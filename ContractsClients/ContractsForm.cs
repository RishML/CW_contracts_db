namespace ContractsClients;

public partial class ContractsForm : Form
{
    private readonly InMemoryContractsRepository _repository = new();
    private readonly BindingSource _bindingSource = new();
    private List<ContractRecord> _contracts = [];
    private int? _selectedContractId;

    public ContractsForm()
    {
        InitializeComponent();
        ConfigureGrid();
        ConfigureFilters();
        LoadContracts();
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

    private void btnAdd_Click(object sender, EventArgs e)
    {
        using EditContractWithStagesForm editForm = new(_repository.GetReferenceData());
        if (editForm.ShowDialog(this) != DialogResult.OK || editForm.Contract is null)
        {
            return;
        }

        int newId = _repository.Add(editForm.Contract, editForm.Stages);
        LoadContracts(newId);
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        ContractRecord? contract = GetSelectedContract();
        if (contract is null)
        {
            MessageBox.Show("Сначала выберите договор в таблице.", "Изменение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using EditContractWithStagesForm editForm = new(_repository.GetReferenceData(), contract, _repository.GetStages(contract.ContractId));
        if (editForm.ShowDialog(this) != DialogResult.OK || editForm.Contract is null)
        {
            return;
        }

        _repository.Update(editForm.Contract, editForm.Stages);
        LoadContracts(editForm.Contract.ContractId);
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        ContractRecord? contract = GetSelectedContract();
        if (contract is null)
        {
            MessageBox.Show("Сначала выберите договор для удаления.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show(
                $"Удалить договор {contract.ContractNumber}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        _repository.Delete(contract.ContractId);
        LoadContracts();
    }

    private void btnRefresh_Click(object sender, EventArgs e) => LoadContracts(_selectedContractId);
    private void btnFirst_Click(object sender, EventArgs e) => MoveSelection(0);
    private void btnLast_Click(object sender, EventArgs e) => MoveSelection(dataGridContracts.Rows.Count - 1);

    private void btnPrevious_Click(object sender, EventArgs e)
    {
        int currentIndex = dataGridContracts.CurrentCell?.RowIndex ?? 0;
        MoveSelection(currentIndex - 1);
    }

    private void btnNext_Click(object sender, EventArgs e)
    {
        int currentIndex = dataGridContracts.CurrentCell?.RowIndex ?? -1;
        MoveSelection(currentIndex + 1);
    }

    private void btnClearFilters_Click(object sender, EventArgs e)
    {
        txtSearch.Clear();
        cmbSearchField.SelectedIndex = 0;
        cmbFilterField.SelectedIndex = 0;
        cmbSort.SelectedIndex = 0;
        ApplyFilters();
    }

    private void dataGridContracts_SelectionChanged(object sender, EventArgs e)
    {
        if (GetSelectedContract() is { } contract)
        {
            _selectedContractId = contract.ContractId;
        }

        UpdateStatus();
    }

    private void ConfigureGrid()
    {
        dataGridContracts.AutoGenerateColumns = false;
        dataGridContracts.AllowUserToAddRows = false;
        dataGridContracts.AllowUserToDeleteRows = false;
        dataGridContracts.AllowUserToResizeRows = false;
        dataGridContracts.AllowUserToResizeColumns = true;
        dataGridContracts.MultiSelect = false;
        dataGridContracts.ReadOnly = true;
        dataGridContracts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridContracts.RowHeadersVisible = false;
        dataGridContracts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        dataGridContracts.ScrollBars = ScrollBars.Both;
        dataGridContracts.DataSource = _bindingSource;
        dataGridContracts.Columns.Clear();
        dataGridContracts.Columns.AddRange(
            CreateTextColumn(nameof(ContractRecord.ContractId), "Код", 60),
            CreateTextColumn(nameof(ContractRecord.ContractNumber), "Номер", 120),
            CreateTextColumn(nameof(ContractRecord.ContractDate), "Дата", 105, "dd.MM.yyyy"),
            CreateTextColumn(nameof(ContractRecord.CustomerName), "Заказчик", 220),
            CreateTextColumn(nameof(ContractRecord.ExecutorName), "Исполнитель", 220),
            CreateTextColumn(nameof(ContractRecord.ContractTypeName), "Тип", 150),
            CreateTextColumn(nameof(ContractRecord.RoleName), "Роль", 140),
            CreateTextColumn(nameof(ContractRecord.StageName), "Стадия", 150),
            CreateTextColumn(nameof(ContractRecord.ExecutionDate), "Исполнить до", 115, "dd.MM.yyyy"),
            CreateTextColumn(nameof(ContractRecord.Amount), "Сумма", 120, "N2"),
            CreateTextColumn(nameof(ContractRecord.Topic), "Тема", 280));

        dataGridContracts.Columns[nameof(ContractRecord.Amount)].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
    }

    private void ConfigureFilters()
    {
        cmbSearchField.Items.AddRange(["Все поля", "Номер", "Тема", "Заказчик", "Исполнитель", "Стадия", "Тип договора", "Роль"]);
        cmbFilterField.Items.AddRange(["Без фильтра", "Стадия", "Тип договора", "Заказчик", "Исполнитель", "Роль", "Просроченные"]);
        cmbSort.Items.AddRange([
            "Дата договора (новые сверху)",
            "Дата договора (старые сверху)",
            "Сумма (по убыванию)",
            "Сумма (по возрастанию)",
            "Тема (А-Я)",
            "Номер договора"
        ]);

        cmbSearchField.SelectedIndex = 0;
        cmbFilterField.SelectedIndex = 0;
        cmbSort.SelectedIndex = 0;
    }

    private void LoadContracts(int? preferredContractId = null)
    {
        _contracts = _repository.GetAll();
        RefreshFilterValues();
        ApplyFilters(preferredContractId);
    }

    private void RefreshFilterValues()
    {
        string? previousValue = cmbFilterValue.SelectedItem?.ToString();
        cmbFilterValue.Items.Clear();
        cmbFilterValue.Enabled = cmbFilterField.SelectedIndex > 0 && cmbFilterField.SelectedItem?.ToString() != "Просроченные";

        IEnumerable<string> values = Enumerable.Empty<string>();
        switch (cmbFilterField.SelectedItem?.ToString())
        {
            case "Стадия":
                values = _contracts.Select(x => x.StageName).Distinct().OrderBy(x => x);
                break;
            case "Тип договора":
                values = _contracts.Select(x => x.ContractTypeName).Distinct().OrderBy(x => x);
                break;
            case "Заказчик":
                values = _contracts.Select(x => x.CustomerName).Distinct().OrderBy(x => x);
                break;
            case "Исполнитель":
                values = _contracts.Select(x => x.ExecutorName).Distinct().OrderBy(x => x);
                break;
            case "Роль":
                values = _contracts.Select(x => x.RoleName).Distinct().OrderBy(x => x);
                break;
        }

        if (!cmbFilterValue.Enabled)
        {
            cmbFilterValue.Text = string.Empty;
            return;
        }

        cmbFilterValue.Items.Add("Все");
        foreach (string value in values)
        {
            cmbFilterValue.Items.Add(value);
        }

        int index = cmbFilterValue.Items.IndexOf(previousValue ?? "Все");
        cmbFilterValue.SelectedIndex = index >= 0 ? index : 0;
    }

    private void ApplyFilters(int? preferredContractId = null)
    {
        IEnumerable<ContractRecord> query = _contracts;
        string searchText = txtSearch.Text.Trim();
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            string lower = searchText.ToLowerInvariant();
            query = query.Where(x => MatchesSearch(x, lower));
        }

        string filterField = cmbFilterField.SelectedItem?.ToString() ?? "Без фильтра";
        string filterValue = cmbFilterValue.SelectedItem?.ToString() ?? "Все";
        query = filterField switch
        {
            "Стадия" when filterValue != "Все" => query.Where(x => x.StageName == filterValue),
            "Тип договора" when filterValue != "Все" => query.Where(x => x.ContractTypeName == filterValue),
            "Заказчик" when filterValue != "Все" => query.Where(x => x.CustomerName == filterValue),
            "Исполнитель" when filterValue != "Все" => query.Where(x => x.ExecutorName == filterValue),
            "Роль" when filterValue != "Все" => query.Where(x => x.RoleName == filterValue),
            "Просроченные" => query.Where(x => x.IsOverdue),
            _ => query
        };

        query = (cmbSort.SelectedItem?.ToString()) switch
        {
            "Дата договора (старые сверху)" => query.OrderBy(x => x.ContractDate),
            "Сумма (по убыванию)" => query.OrderByDescending(x => x.Amount),
            "Сумма (по возрастанию)" => query.OrderBy(x => x.Amount),
            "Тема (А-Я)" => query.OrderBy(x => x.Topic),
            "Номер договора" => query.OrderBy(x => x.ContractNumber),
            _ => query.OrderByDescending(x => x.ContractDate)
        };

        _bindingSource.DataSource = query.ToList();
        SelectPreferredRow(preferredContractId ?? _selectedContractId);
        UpdateStatus();
    }

    private bool MatchesSearch(ContractRecord contract, string lower)
    {
        return (cmbSearchField.SelectedItem?.ToString()) switch
        {
            "Номер" => contract.ContractNumber.Contains(lower, StringComparison.CurrentCultureIgnoreCase),
            "Тема" => contract.Topic.Contains(lower, StringComparison.CurrentCultureIgnoreCase),
            "Заказчик" => contract.CustomerName.Contains(lower, StringComparison.CurrentCultureIgnoreCase),
            "Исполнитель" => contract.ExecutorName.Contains(lower, StringComparison.CurrentCultureIgnoreCase),
            "Стадия" => contract.StageName.Contains(lower, StringComparison.CurrentCultureIgnoreCase),
            "Тип договора" => contract.ContractTypeName.Contains(lower, StringComparison.CurrentCultureIgnoreCase),
            "Роль" => contract.RoleName.Contains(lower, StringComparison.CurrentCultureIgnoreCase),
            _ => contract.SearchBlob.Contains(lower, StringComparison.CurrentCultureIgnoreCase)
        };
    }

    private void SelectPreferredRow(int? preferredContractId)
    {
        if (dataGridContracts.Rows.Count == 0)
        {
            return;
        }

        int rowIndex = 0;
        if (preferredContractId.HasValue)
        {
            for (int i = 0; i < dataGridContracts.Rows.Count; i++)
            {
                if (dataGridContracts.Rows[i].DataBoundItem is ContractRecord contract &&
                    contract.ContractId == preferredContractId.Value)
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
        if (dataGridContracts.Rows.Count == 0)
        {
            return;
        }

        int safeIndex = Math.Max(0, Math.Min(targetIndex, dataGridContracts.Rows.Count - 1));
        dataGridContracts.ClearSelection();
        dataGridContracts.Rows[safeIndex].Selected = true;
        dataGridContracts.CurrentCell = dataGridContracts.Rows[safeIndex].Cells[0];
    }

    private ContractRecord? GetSelectedContract() => dataGridContracts.CurrentRow?.DataBoundItem as ContractRecord;

    private void UpdateStatus()
    {
        int total = _contracts.Count;
        int visible = _bindingSource.Count;
        ContractRecord? selected = GetSelectedContract();
        lblSummary.Text = selected is null
            ? $"Показано записей: {visible} из {total}"
            : $"Показано записей: {visible} из {total}. Выбран договор {selected.ContractNumber}, сумма {selected.Amount:N2}";
    }

    private static DataGridViewTextBoxColumn CreateTextColumn(string propertyName, string header, int width, string? format = null)
    {
        return new DataGridViewTextBoxColumn
        {
            Name = propertyName,
            DataPropertyName = propertyName,
            HeaderText = header,
            Width = width,
            MinimumWidth = Math.Min(width, 90),
            DefaultCellStyle = format is null ? new DataGridViewCellStyle() : new DataGridViewCellStyle { Format = format }
        };
    }
}
