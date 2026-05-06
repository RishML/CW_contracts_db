namespace ContractsClients;

public partial class VatRatesForm : Form
{
    private readonly InMemoryVatRatesRepository _repository = new();
    private readonly BindingSource _bindingSource = new();
    private List<VatRateRecord> _vatRates = new();
    private int? _selectedVatRateId;

    public VatRatesForm()
    {
        InitializeComponent();
        ConfigureGrid();
        ConfigureFilters();
        LoadVatRates();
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
        using EditVatRateForm editForm = new();
        if (editForm.ShowDialog(this) != DialogResult.OK || editForm.VatRate is null) return;
        int newId = _repository.Add(editForm.VatRate);
        LoadVatRates(newId);
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        VatRateRecord? vatRate = GetSelectedVatRate();
        if (vatRate is null)
        {
            MessageBox.Show("Сначала выберите ставку НДС в таблице.", "Изменение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using EditVatRateForm editForm = new(vatRate);
        if (editForm.ShowDialog(this) != DialogResult.OK || editForm.VatRate is null) return;
        _repository.Update(editForm.VatRate);
        LoadVatRates(editForm.VatRate.VatRateId);
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        VatRateRecord? vatRate = GetSelectedVatRate();
        if (vatRate is null)
        {
            MessageBox.Show("Сначала выберите ставку НДС для удаления.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show($"Удалить ставку НДС {vatRate.Rate:N2}%?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        _repository.Delete(vatRate.VatRateId);
        LoadVatRates();
    }

    private void btnRefresh_Click(object sender, EventArgs e) => LoadVatRates(_selectedVatRateId);
    private void btnFirst_Click(object sender, EventArgs e) => MoveSelection(0);
    private void btnLast_Click(object sender, EventArgs e) => MoveSelection(dataGridVatRates.Rows.Count - 1);

    private void btnPrevious_Click(object sender, EventArgs e)
    {
        int currentIndex = dataGridVatRates.CurrentCell?.RowIndex ?? 0;
        MoveSelection(currentIndex - 1);
    }

    private void btnNext_Click(object sender, EventArgs e)
    {
        int currentIndex = dataGridVatRates.CurrentCell?.RowIndex ?? -1;
        MoveSelection(currentIndex + 1);
    }

    private void dataGridVatRates_SelectionChanged(object sender, EventArgs e)
    {
        if (GetSelectedVatRate() is { } vatRate)
        {
            _selectedVatRateId = vatRate.VatRateId;
        }
        UpdateStatus();
    }

    private void ConfigureGrid()
    {
        dataGridVatRates.AutoGenerateColumns = false;
        dataGridVatRates.AllowUserToAddRows = false;
        dataGridVatRates.AllowUserToDeleteRows = false;
        dataGridVatRates.AllowUserToResizeRows = false;
        dataGridVatRates.MultiSelect = false;
        dataGridVatRates.ReadOnly = true;
        dataGridVatRates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridVatRates.RowHeadersVisible = false;
        dataGridVatRates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridVatRates.DataSource = _bindingSource;
        dataGridVatRates.Columns.Clear();
        dataGridVatRates.Columns.AddRange(
            CreateTextColumn(nameof(VatRateRecord.VatRateId), "Код", 70),
            CreateTextColumn(nameof(VatRateRecord.Rate), "Процент", 100, "N2"),
            CreateTextColumn(nameof(VatRateRecord.Description), "Описание", 320));
    }

    private void ConfigureFilters()
    {
        cmbSearchField.Items.AddRange(new object[] { "Все поля", "Процент", "Описание" });
        cmbFilterField.Items.AddRange(new object[] { "Без фильтра", "Процент" });
        cmbSort.Items.AddRange(new object[] { "Процент", "Процент (по убыванию)", "Код" });
        cmbSearchField.SelectedIndex = 0;
        cmbFilterField.SelectedIndex = 0;
        cmbSort.SelectedIndex = 0;
    }

    private void LoadVatRates(int? preferredVatRateId = null)
    {
        _vatRates = _repository.GetAll();
        RefreshFilterValues();
        ApplyFilters(preferredVatRateId);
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
        foreach (string value in _vatRates.Select(x => x.Rate.ToString("N2")).Distinct().OrderBy(x => x))
        {
            cmbFilterValue.Items.Add(value);
        }

        int index = cmbFilterValue.Items.IndexOf(previousValue ?? "Все");
        cmbFilterValue.SelectedIndex = index >= 0 ? index : 0;
    }

    private void ApplyFilters(int? preferredVatRateId = null)
    {
        IEnumerable<VatRateRecord> query = _vatRates;
        string searchText = txtSearch.Text.Trim();
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            string lower = searchText.ToLowerInvariant();
            query = query.Where(x => MatchesSearch(x, lower));
        }

        string filterValue = cmbFilterValue.SelectedItem?.ToString() ?? "Все";
        if (cmbFilterField.SelectedItem?.ToString() == "Процент" && filterValue != "Все" && decimal.TryParse(filterValue, out decimal rate))
        {
            query = query.Where(x => x.Rate == rate);
        }

        query = (cmbSort.SelectedItem?.ToString()) switch
        {
            "Процент (по убыванию)" => query.OrderByDescending(x => x.Rate),
            "Код" => query.OrderBy(x => x.VatRateId),
            _ => query.OrderBy(x => x.Rate)
        };

        _bindingSource.DataSource = query.ToList();
        SelectPreferredRow(preferredVatRateId ?? _selectedVatRateId);
        UpdateStatus();
    }

    private bool MatchesSearch(VatRateRecord vatRate, string lower)
    {
        return (cmbSearchField.SelectedItem?.ToString()) switch
        {
            "Процент" => vatRate.Rate.ToString("N2").Contains(lower, StringComparison.CurrentCultureIgnoreCase),
            "Описание" => vatRate.Description.Contains(lower, StringComparison.CurrentCultureIgnoreCase),
            _ => vatRate.SearchBlob.Contains(lower, StringComparison.CurrentCultureIgnoreCase)
        };
    }

    private void SelectPreferredRow(int? preferredVatRateId)
    {
        if (dataGridVatRates.Rows.Count == 0) return;
        int rowIndex = 0;
        if (preferredVatRateId.HasValue)
        {
            for (int i = 0; i < dataGridVatRates.Rows.Count; i++)
            {
                if (dataGridVatRates.Rows[i].DataBoundItem is VatRateRecord vatRate && vatRate.VatRateId == preferredVatRateId.Value)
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
        if (dataGridVatRates.Rows.Count == 0) return;
        int safeIndex = Math.Max(0, Math.Min(targetIndex, dataGridVatRates.Rows.Count - 1));
        dataGridVatRates.ClearSelection();
        dataGridVatRates.Rows[safeIndex].Selected = true;
        dataGridVatRates.CurrentCell = dataGridVatRates.Rows[safeIndex].Cells[0];
    }

    private VatRateRecord? GetSelectedVatRate() => dataGridVatRates.CurrentRow?.DataBoundItem as VatRateRecord;

    private void UpdateStatus()
    {
        int total = _vatRates.Count;
        int visible = _bindingSource.Count;
        VatRateRecord? selected = GetSelectedVatRate();
        lblSummary.Text = selected is null
            ? $"Показано записей: {visible} из {total}"
            : $"Показано записей: {visible} из {total}. Выбрана ставка {selected.Rate:N2}%";
    }

    private static DataGridViewTextBoxColumn CreateTextColumn(string propertyName, string header, int minWidth, string? format = null)
    {
        return new DataGridViewTextBoxColumn
        {
            DataPropertyName = propertyName,
            HeaderText = header,
            MinimumWidth = minWidth,
            DefaultCellStyle = format is null ? new DataGridViewCellStyle() : new DataGridViewCellStyle { Format = format }
        };
    }
}
