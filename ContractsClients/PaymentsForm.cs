namespace ContractsClients;

public partial class PaymentsForm : Form
{
    private readonly InMemoryPaymentsRepository _repository = new();
    private readonly BindingSource _bindingSource = new();
    private List<PaymentRecord> _payments = [];
    private int? _selectedPaymentId;

    public PaymentsForm()
    {
        InitializeComponent();
        ConfigureGrid();
        ConfigureFilters();
        LoadPayments();
    }

    private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilters();
    private void cmbSearchField_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();
    private void cmbSort_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();
    private void cmbFilterValue_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();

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
        using EditPaymentForm editForm = new(_repository.GetReferenceData());
        if (editForm.ShowDialog(this) != DialogResult.OK || editForm.Payment is null)
        {
            return;
        }

        int newId = _repository.Add(editForm.Payment);
        LoadPayments(newId);
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        PaymentRecord? payment = GetSelectedPayment();
        if (payment is null)
        {
            MessageBox.Show("Сначала выберите оплату в таблице.", "Изменение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using EditPaymentForm editForm = new(_repository.GetReferenceData(), payment);
        if (editForm.ShowDialog(this) != DialogResult.OK || editForm.Payment is null)
        {
            return;
        }

        _repository.Update(editForm.Payment);
        LoadPayments(editForm.Payment.PaymentId);
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        PaymentRecord? payment = GetSelectedPayment();
        if (payment is null)
        {
            MessageBox.Show("Сначала выберите оплату для удаления.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show(
                $"Удалить оплату №{payment.PaymentId} по договору {payment.ContractNumber}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        _repository.Delete(payment.PaymentId);
        LoadPayments();
    }

    private void btnRefresh_Click(object sender, EventArgs e) => LoadPayments(_selectedPaymentId);
    private void btnFirst_Click(object sender, EventArgs e) => MoveSelection(0);
    private void btnLast_Click(object sender, EventArgs e) => MoveSelection(dataGridPayments.Rows.Count - 1);

    private void btnPrevious_Click(object sender, EventArgs e)
    {
        int currentIndex = dataGridPayments.CurrentCell?.RowIndex ?? 0;
        MoveSelection(currentIndex - 1);
    }

    private void btnNext_Click(object sender, EventArgs e)
    {
        int currentIndex = dataGridPayments.CurrentCell?.RowIndex ?? -1;
        MoveSelection(currentIndex + 1);
    }

    private void dataGridPayments_SelectionChanged(object sender, EventArgs e)
    {
        if (GetSelectedPayment() is { } payment)
        {
            _selectedPaymentId = payment.PaymentId;
        }

        UpdateStatus();
    }

    private void ConfigureGrid()
    {
        dataGridPayments.AutoGenerateColumns = false;
        dataGridPayments.AllowUserToAddRows = false;
        dataGridPayments.AllowUserToDeleteRows = false;
        dataGridPayments.AllowUserToResizeRows = false;
        dataGridPayments.AllowUserToResizeColumns = true;
        dataGridPayments.MultiSelect = false;
        dataGridPayments.ReadOnly = true;
        dataGridPayments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridPayments.RowHeadersVisible = false;
        dataGridPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        dataGridPayments.ScrollBars = ScrollBars.Both;
        dataGridPayments.DataSource = _bindingSource;
        dataGridPayments.Columns.Clear();
        dataGridPayments.Columns.AddRange(
            CreateTextColumn(nameof(PaymentRecord.PaymentId), "Код", 60),
            CreateTextColumn(nameof(PaymentRecord.ContractNumber), "Договор", 130),
            CreateTextColumn(nameof(PaymentRecord.CustomerName), "Заказчик", 220),
            CreateTextColumn(nameof(PaymentRecord.PaymentTypeName), "Вид оплаты", 180),
            CreateTextColumn(nameof(PaymentRecord.PaymentDate), "Дата оплаты", 110, "dd.MM.yyyy"),
            CreateTextColumn(nameof(PaymentRecord.Amount), "Сумма", 120, "N2"),
            CreateTextColumn(nameof(PaymentRecord.DocumentNumber), "Документ", 140),
            CreateTextColumn(nameof(PaymentRecord.DocumentDate), "Дата документа", 125, "dd.MM.yyyy"),
            CreateTextColumn(nameof(PaymentRecord.Notes), "Примечание", 280));

        dataGridPayments.Columns[nameof(PaymentRecord.Amount)].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
    }

    private void ConfigureFilters()
    {
        cmbSearchField.Items.AddRange(["Все поля", "Договор", "Заказчик", "Вид оплаты", "Документ"]);
        cmbFilterField.Items.AddRange(["Без фильтра", "Вид оплаты", "Договор", "Заказчик"]);
        cmbSort.Items.AddRange([
            "Дата оплаты (новые сверху)",
            "Дата оплаты (старые сверху)",
            "Сумма (по убыванию)",
            "Сумма (по возрастанию)",
            "Код"
        ]);

        cmbSearchField.SelectedIndex = 0;
        cmbFilterField.SelectedIndex = 0;
        cmbSort.SelectedIndex = 0;
    }

    private void LoadPayments(int? preferredPaymentId = null)
    {
        _payments = _repository.GetAll();
        RefreshFilterValues();
        ApplyFilters(preferredPaymentId);
    }

    private void RefreshFilterValues()
    {
        string? previousValue = cmbFilterValue.SelectedItem?.ToString();
        cmbFilterValue.Items.Clear();
        cmbFilterValue.Enabled = cmbFilterField.SelectedIndex > 0;

        IEnumerable<string> values = Enumerable.Empty<string>();
        switch (cmbFilterField.SelectedItem?.ToString())
        {
            case "Вид оплаты":
                values = _payments.Select(x => x.PaymentTypeName).Distinct().OrderBy(x => x);
                break;
            case "Договор":
                values = _payments.Select(x => x.ContractNumber).Distinct().OrderBy(x => x);
                break;
            case "Заказчик":
                values = _payments.Select(x => x.CustomerName).Distinct().OrderBy(x => x);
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

    private void ApplyFilters(int? preferredPaymentId = null)
    {
        IEnumerable<PaymentRecord> query = _payments;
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
            "Вид оплаты" when filterValue != "Все" => query.Where(x => x.PaymentTypeName == filterValue),
            "Договор" when filterValue != "Все" => query.Where(x => x.ContractNumber == filterValue),
            "Заказчик" when filterValue != "Все" => query.Where(x => x.CustomerName == filterValue),
            _ => query
        };

        query = (cmbSort.SelectedItem?.ToString()) switch
        {
            "Дата оплаты (старые сверху)" => query.OrderBy(x => x.PaymentDate),
            "Сумма (по убыванию)" => query.OrderByDescending(x => x.Amount),
            "Сумма (по возрастанию)" => query.OrderBy(x => x.Amount),
            "Код" => query.OrderBy(x => x.PaymentId),
            _ => query.OrderByDescending(x => x.PaymentDate).ThenByDescending(x => x.PaymentId)
        };

        _bindingSource.DataSource = query.ToList();
        SelectPreferredRow(preferredPaymentId ?? _selectedPaymentId);
        UpdateStatus();
    }

    private bool MatchesSearch(PaymentRecord payment, string lower)
    {
        return (cmbSearchField.SelectedItem?.ToString()) switch
        {
            "Договор" => payment.ContractNumber.Contains(lower, StringComparison.CurrentCultureIgnoreCase) ||
                         payment.ContractTitle.Contains(lower, StringComparison.CurrentCultureIgnoreCase),
            "Заказчик" => payment.CustomerName.Contains(lower, StringComparison.CurrentCultureIgnoreCase),
            "Вид оплаты" => payment.PaymentTypeName.Contains(lower, StringComparison.CurrentCultureIgnoreCase),
            "Документ" => payment.DocumentNumber.Contains(lower, StringComparison.CurrentCultureIgnoreCase),
            _ => payment.SearchBlob.Contains(lower, StringComparison.CurrentCultureIgnoreCase)
        };
    }

    private void SelectPreferredRow(int? preferredPaymentId)
    {
        if (dataGridPayments.Rows.Count == 0)
        {
            return;
        }

        int rowIndex = 0;
        if (preferredPaymentId.HasValue)
        {
            for (int i = 0; i < dataGridPayments.Rows.Count; i++)
            {
                if (dataGridPayments.Rows[i].DataBoundItem is PaymentRecord payment &&
                    payment.PaymentId == preferredPaymentId.Value)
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
        if (dataGridPayments.Rows.Count == 0)
        {
            return;
        }

        int safeIndex = Math.Max(0, Math.Min(targetIndex, dataGridPayments.Rows.Count - 1));
        dataGridPayments.ClearSelection();
        dataGridPayments.Rows[safeIndex].Selected = true;
        dataGridPayments.CurrentCell = dataGridPayments.Rows[safeIndex].Cells[0];
    }

    private PaymentRecord? GetSelectedPayment() => dataGridPayments.CurrentRow?.DataBoundItem as PaymentRecord;

    private void UpdateStatus()
    {
        int total = _payments.Count;
        int visible = _bindingSource.Count;
        PaymentRecord? selected = GetSelectedPayment();
        lblSummary.Text = selected is null
            ? $"Показано записей: {visible} из {total}"
            : $"Показано записей: {visible} из {total}. Выбрана оплата по договору {selected.ContractNumber}";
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
