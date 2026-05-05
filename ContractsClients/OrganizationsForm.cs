namespace ContractsClients;

public partial class OrganizationsForm : Form
{
    private readonly InMemoryOrganizationsRepository _repository = new();
    private readonly BindingSource _bindingSource = new();
    private List<OrganizationRecord> _organizations = new();
    private int? _selectedOrganizationId;

    public OrganizationsForm()
    {
        InitializeComponent();
        ConfigureGrid();
        ConfigureFilters();
        LoadOrganizations();
    }

    private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilters();
    private void cmbSearchField_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();

    private void cmbFilterField_SelectedIndexChanged(object sender, EventArgs e)
    {
        RefreshFilterValues();
        ApplyFilters();
    }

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
        using EditOrganizationForm editForm = new();
        if (editForm.ShowDialog(this) != DialogResult.OK || editForm.Organization is null)
        {
            return;
        }

        int newId = _repository.Add(editForm.Organization);
        LoadOrganizations(newId);
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        OrganizationRecord? organization = GetSelectedOrganization();
        if (organization is null)
        {
            MessageBox.Show("Сначала выберите организацию в таблице.", "Изменение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using EditOrganizationForm editForm = new(organization);
        if (editForm.ShowDialog(this) != DialogResult.OK || editForm.Organization is null)
        {
            return;
        }

        _repository.Update(editForm.Organization);
        LoadOrganizations(editForm.Organization.OrganizationId);
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        OrganizationRecord? organization = GetSelectedOrganization();
        if (organization is null)
        {
            MessageBox.Show("Сначала выберите организацию для удаления.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult result = MessageBox.Show(
            $"Удалить организацию \"{organization.Name}\"?",
            "Подтверждение удаления",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result != DialogResult.Yes)
        {
            return;
        }

        _repository.Delete(organization.OrganizationId);
        LoadOrganizations();
    }

    private void btnRefresh_Click(object sender, EventArgs e) => LoadOrganizations(_selectedOrganizationId);
    private void btnFirst_Click(object sender, EventArgs e) => MoveSelection(0);

    private void btnPrevious_Click(object sender, EventArgs e)
    {
        int currentIndex = dataGridOrganizations.CurrentCell?.RowIndex ?? 0;
        MoveSelection(currentIndex - 1);
    }

    private void btnNext_Click(object sender, EventArgs e)
    {
        int currentIndex = dataGridOrganizations.CurrentCell?.RowIndex ?? -1;
        MoveSelection(currentIndex + 1);
    }

    private void btnLast_Click(object sender, EventArgs e) => MoveSelection(dataGridOrganizations.Rows.Count - 1);

    private void dataGridOrganizations_SelectionChanged(object sender, EventArgs e)
    {
        if (GetSelectedOrganization() is { } organization)
        {
            _selectedOrganizationId = organization.OrganizationId;
        }

        UpdateStatus();
    }

    private void ConfigureGrid()
    {
        dataGridOrganizations.AutoGenerateColumns = false;
        dataGridOrganizations.AllowUserToAddRows = false;
        dataGridOrganizations.AllowUserToDeleteRows = false;
        dataGridOrganizations.AllowUserToResizeRows = false;
        dataGridOrganizations.MultiSelect = false;
        dataGridOrganizations.ReadOnly = true;
        dataGridOrganizations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridOrganizations.RowHeadersVisible = false;
        dataGridOrganizations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridOrganizations.DataSource = _bindingSource;
        dataGridOrganizations.Columns.Clear();
        dataGridOrganizations.Columns.AddRange(
            CreateTextColumn(nameof(OrganizationRecord.OrganizationId), "Код", 60),
            CreateTextColumn(nameof(OrganizationRecord.Name), "Наименование", 180),
            CreateTextColumn(nameof(OrganizationRecord.Inn), "ИНН", 100),
            CreateTextColumn(nameof(OrganizationRecord.Kpp), "КПП", 90),
            CreateTextColumn(nameof(OrganizationRecord.Address), "Адрес", 220),
            CreateTextColumn(nameof(OrganizationRecord.Phone), "Телефон", 110),
            CreateTextColumn(nameof(OrganizationRecord.Bank), "Банк", 150),
            CreateTextColumn(nameof(OrganizationRecord.Bic), "БИК", 90));
    }

    private void ConfigureFilters()
    {
        cmbSearchField.Items.AddRange(new object[] { "Все поля", "Наименование", "ИНН", "КПП", "Адрес", "Банк", "Телефон" });
        cmbFilterField.Items.AddRange(new object[] { "Без фильтра", "Банк", "Есть факс", "БИК" });
        cmbSort.Items.AddRange(new object[]
        {
            "Наименование (А-Я)",
            "Наименование (Я-А)",
            "ИНН",
            "Код"
        });

        cmbSearchField.SelectedIndex = 0;
        cmbFilterField.SelectedIndex = 0;
        cmbSort.SelectedIndex = 0;
    }

    private void LoadOrganizations(int? preferredOrganizationId = null)
    {
        _organizations = _repository.GetAll();
        RefreshFilterValues();
        ApplyFilters(preferredOrganizationId);
    }

    private void RefreshFilterValues()
    {
        string? previousValue = cmbFilterValue.SelectedItem?.ToString();
        cmbFilterValue.Items.Clear();
        cmbFilterValue.Enabled = cmbFilterField.SelectedIndex > 0 && cmbFilterField.SelectedItem?.ToString() != "Есть факс";

        IEnumerable<string> values = Enumerable.Empty<string>();
        switch (cmbFilterField.SelectedItem?.ToString())
        {
            case "Банк":
                values = _organizations.Select(x => x.Bank).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().OrderBy(x => x);
                break;
            case "БИК":
                values = _organizations.Select(x => x.Bic).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().OrderBy(x => x);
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

    private void ApplyFilters(int? preferredOrganizationId = null)
    {
        IEnumerable<OrganizationRecord> query = _organizations;

        string searchText = txtSearch.Text.Trim();
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            string lower = searchText.ToLowerInvariant();
            query = query.Where(organization => MatchesSearch(organization, lower));
        }

        string filterField = cmbFilterField.SelectedItem?.ToString() ?? "Без фильтра";
        string filterValue = cmbFilterValue.SelectedItem?.ToString() ?? "Все";

        query = filterField switch
        {
            "Банк" when filterValue != "Все" => query.Where(x => x.Bank == filterValue),
            "БИК" when filterValue != "Все" => query.Where(x => x.Bic == filterValue),
            "Есть факс" => query.Where(x => !string.IsNullOrWhiteSpace(x.Fax)),
            _ => query
        };

        query = (cmbSort.SelectedItem?.ToString()) switch
        {
            "Наименование (Я-А)" => query.OrderByDescending(x => x.Name),
            "ИНН" => query.OrderBy(x => x.Inn),
            "Код" => query.OrderBy(x => x.OrganizationId),
            _ => query.OrderBy(x => x.Name)
        };

        _bindingSource.DataSource = query.ToList();
        SelectPreferredRow(preferredOrganizationId ?? _selectedOrganizationId);
        UpdateStatus();
    }

    private bool MatchesSearch(OrganizationRecord organization, string lower)
    {
        string searchField = cmbSearchField.SelectedItem?.ToString() ?? "Все поля";
        return searchField switch
        {
            "Наименование" => organization.Name.Contains(lower, StringComparison.CurrentCultureIgnoreCase),
            "ИНН" => organization.Inn.Contains(lower, StringComparison.CurrentCultureIgnoreCase),
            "КПП" => organization.Kpp.Contains(lower, StringComparison.CurrentCultureIgnoreCase),
            "Адрес" => organization.Address.Contains(lower, StringComparison.CurrentCultureIgnoreCase),
            "Банк" => organization.Bank.Contains(lower, StringComparison.CurrentCultureIgnoreCase),
            "Телефон" => organization.Phone.Contains(lower, StringComparison.CurrentCultureIgnoreCase),
            _ => organization.SearchBlob.Contains(lower, StringComparison.CurrentCultureIgnoreCase)
        };
    }

    private void SelectPreferredRow(int? preferredOrganizationId)
    {
        if (dataGridOrganizations.Rows.Count == 0)
        {
            return;
        }

        int rowIndex = 0;
        if (preferredOrganizationId.HasValue)
        {
            for (int i = 0; i < dataGridOrganizations.Rows.Count; i++)
            {
                if (dataGridOrganizations.Rows[i].DataBoundItem is OrganizationRecord organization &&
                    organization.OrganizationId == preferredOrganizationId.Value)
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
        if (dataGridOrganizations.Rows.Count == 0)
        {
            return;
        }

        int safeIndex = Math.Max(0, Math.Min(targetIndex, dataGridOrganizations.Rows.Count - 1));
        dataGridOrganizations.ClearSelection();
        dataGridOrganizations.Rows[safeIndex].Selected = true;
        dataGridOrganizations.CurrentCell = dataGridOrganizations.Rows[safeIndex].Cells[0];
    }

    private OrganizationRecord? GetSelectedOrganization()
    {
        return dataGridOrganizations.CurrentRow?.DataBoundItem as OrganizationRecord;
    }

    private void UpdateStatus()
    {
        int total = _organizations.Count;
        int visible = _bindingSource.Count;
        OrganizationRecord? selected = GetSelectedOrganization();

        lblSummary.Text = selected is null
            ? $"Показано записей: {visible} из {total}"
            : $"Показано записей: {visible} из {total}. Выбрана организация \"{selected.Name}\"";
    }

    private static DataGridViewTextBoxColumn CreateTextColumn(string propertyName, string header, int minWidth)
    {
        return new DataGridViewTextBoxColumn
        {
            DataPropertyName = propertyName,
            HeaderText = header,
            MinimumWidth = minWidth
        };
    }
}
