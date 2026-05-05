namespace ContractsClients;

public partial class PaymentTypesForm : Form
{
    private readonly InMemoryPaymentTypesRepository _repository = new();
    private readonly BindingSource _bindingSource = new();
    private List<PaymentTypeRecord> _paymentTypes = new();
    private int? _selectedPaymentTypeId;

    public PaymentTypesForm()
    {
        InitializeComponent();
        ConfigureGrid();
        ConfigureFilters();
        LoadPaymentTypes();
    }

    private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilters();
    private void cmbSearchField_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();
    private void cmbSort_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();
    private void cmbFilterField_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();
    private void cmbFilterValue_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();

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
        using EditPaymentTypeForm editForm = new();
        if (editForm.ShowDialog(this) != DialogResult.OK || editForm.PaymentType is null) return;
        int newId = _repository.Add(editForm.PaymentType);
        LoadPaymentTypes(newId);
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        PaymentTypeRecord? paymentType = GetSelectedPaymentType();
        if (paymentType is null)
        {
            MessageBox.Show("Сначала выберите вид оплаты в таблице.", "Изменение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using EditPaymentTypeForm editForm = new(paymentType);
        if (editForm.ShowDialog(this) != DialogResult.OK || editForm.PaymentType is null) return;
        _repository.Update(editForm.PaymentType);
        LoadPaymentTypes(editForm.PaymentType.PaymentTypeId);
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        PaymentTypeRecord? paymentType = GetSelectedPaymentType();
        if (paymentType is null)
        {
            MessageBox.Show("Сначала выберите вид оплаты для удаления.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show($"Удалить вид оплаты \"{paymentType.Name}\"?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        _repository.Delete(paymentType.PaymentTypeId);
        LoadPaymentTypes();
    }

    private void btnRefresh_Click(object sender, EventArgs e) => LoadPaymentTypes(_selectedPaymentTypeId);
    private void btnFirst_Click(object sender, EventArgs e) => MoveSelection(0);
    private void btnLast_Click(object sender, EventArgs e) => MoveSelection(dataGridPaymentTypes.Rows.Count - 1);

    private void btnPrevious_Click(object sender, EventArgs e)
    {
        int currentIndex = dataGridPaymentTypes.CurrentCell?.RowIndex ?? 0;
        MoveSelection(currentIndex - 1);
    }

    private void btnNext_Click(object sender, EventArgs e)
    {
        int currentIndex = dataGridPaymentTypes.CurrentCell?.RowIndex ?? -1;
        MoveSelection(currentIndex + 1);
    }

    private void dataGridPaymentTypes_SelectionChanged(object sender, EventArgs e)
    {
        if (GetSelectedPaymentType() is { } paymentType)
        {
            _selectedPaymentTypeId = paymentType.PaymentTypeId;
        }
        UpdateStatus();
    }

    private void ConfigureGrid()
    {
        dataGridPaymentTypes.AutoGenerateColumns = false;
        dataGridPaymentTypes.AllowUserToAddRows = false;
        dataGridPaymentTypes.AllowUserToDeleteRows = false;
        dataGridPaymentTypes.AllowUserToResizeRows = false;
        dataGridPaymentTypes.MultiSelect = false;
        dataGridPaymentTypes.ReadOnly = true;
        dataGridPaymentTypes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridPaymentTypes.RowHeadersVisible = false;
        dataGridPaymentTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridPaymentTypes.DataSource = _bindingSource;
        dataGridPaymentTypes.Columns.Clear();
        dataGridPaymentTypes.Columns.AddRange(
            CreateTextColumn(nameof(PaymentTypeRecord.PaymentTypeId), "Код", 80),
            CreateTextColumn(nameof(PaymentTypeRecord.Name), "Вид оплаты", 240));
    }

    private void ConfigureFilters()
    {
        cmbSearchField.Items.AddRange(new object[] { "Все поля", "Вид оплаты" });
        cmbFilterField.Items.AddRange(new object[] { "Без фильтра" });
        cmbSort.Items.AddRange(new object[] { "Вид оплаты (А-Я)", "Вид оплаты (Я-А)", "Код" });
        cmbSearchField.SelectedIndex = 0;
        cmbFilterField.SelectedIndex = 0;
        cmbSort.SelectedIndex = 0;
    }

    private void LoadPaymentTypes(int? preferredPaymentTypeId = null)
    {
        _paymentTypes = _repository.GetAll();
        ApplyFilters(preferredPaymentTypeId);
    }

    private void ApplyFilters(int? preferredPaymentTypeId = null)
    {
        IEnumerable<PaymentTypeRecord> query = _paymentTypes;
        string searchText = txtSearch.Text.Trim();
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            string lower = searchText.ToLowerInvariant();
            query = query.Where(x => x.SearchBlob.Contains(lower, StringComparison.CurrentCultureIgnoreCase));
        }

        query = (cmbSort.SelectedItem?.ToString()) switch
        {
            "Вид оплаты (Я-А)" => query.OrderByDescending(x => x.Name),
            "Код" => query.OrderBy(x => x.PaymentTypeId),
            _ => query.OrderBy(x => x.Name)
        };

        _bindingSource.DataSource = query.ToList();
        SelectPreferredRow(preferredPaymentTypeId ?? _selectedPaymentTypeId);
        UpdateStatus();
    }

    private void SelectPreferredRow(int? preferredPaymentTypeId)
    {
        if (dataGridPaymentTypes.Rows.Count == 0) return;
        int rowIndex = 0;
        if (preferredPaymentTypeId.HasValue)
        {
            for (int i = 0; i < dataGridPaymentTypes.Rows.Count; i++)
            {
                if (dataGridPaymentTypes.Rows[i].DataBoundItem is PaymentTypeRecord paymentType && paymentType.PaymentTypeId == preferredPaymentTypeId.Value)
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
        if (dataGridPaymentTypes.Rows.Count == 0) return;
        int safeIndex = Math.Max(0, Math.Min(targetIndex, dataGridPaymentTypes.Rows.Count - 1));
        dataGridPaymentTypes.ClearSelection();
        dataGridPaymentTypes.Rows[safeIndex].Selected = true;
        dataGridPaymentTypes.CurrentCell = dataGridPaymentTypes.Rows[safeIndex].Cells[0];
    }

    private PaymentTypeRecord? GetSelectedPaymentType() => dataGridPaymentTypes.CurrentRow?.DataBoundItem as PaymentTypeRecord;

    private void UpdateStatus()
    {
        int total = _paymentTypes.Count;
        int visible = _bindingSource.Count;
        PaymentTypeRecord? selected = GetSelectedPaymentType();
        lblSummary.Text = selected is null
            ? $"Показано записей: {visible} из {total}"
            : $"Показано записей: {visible} из {total}. Выбран вид оплаты \"{selected.Name}\"";
    }

    private static DataGridViewTextBoxColumn CreateTextColumn(string propertyName, string header, int minWidth)
    {
        return new DataGridViewTextBoxColumn { DataPropertyName = propertyName, HeaderText = header, MinimumWidth = minWidth };
    }
}
