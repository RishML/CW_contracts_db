namespace ContractsClients;

public partial class Report2Form : Form
{
    private readonly InMemoryContractsRepository _contractsRepository = new();
    private readonly InMemoryOrganizationsRepository _organizationsRepository = new();
    private readonly InMemoryPaymentsRepository _paymentsRepository = new();
    private readonly BindingSource _bindingSource = new();
    private const string AllOrganizationsText = "Все организации";
    private const string AllContractTypesText = "Все типы";
    private const string CustomerRoleText = "Заказчик";
    private const string ExecutorRoleText = "Исполнитель";

    public Report2Form()
    {
        InitializeComponent();
        ConfigureGrid();
        ConfigureFilters();
        BuildReport();
    }

    private void btnBuildReport_Click(object sender, EventArgs e) => BuildReport();
    private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
    {
        RefreshOrganizationFilter();
        BuildReport();
    }

    private void cmbExecutor_SelectedIndexChanged(object? sender, EventArgs e) => BuildReport();
    private void cmbContractType_SelectedIndexChanged(object sender, EventArgs e) => BuildReport();
    private void cmbSort_SelectedIndexChanged(object sender, EventArgs e) => BuildReport();
    private void chkCurrentMonthOnly_CheckedChanged(object sender, EventArgs e) => BuildReport();

    private void ConfigureGrid()
    {
        dataGridReport.AutoGenerateColumns = false;
        dataGridReport.AllowUserToAddRows = false;
        dataGridReport.AllowUserToDeleteRows = false;
        dataGridReport.AllowUserToOrderColumns = true;
        dataGridReport.AllowUserToResizeColumns = true;
        dataGridReport.AllowUserToResizeRows = false;
        dataGridReport.ReadOnly = true;
        dataGridReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridReport.RowHeadersVisible = false;
        dataGridReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        dataGridReport.ScrollBars = ScrollBars.Both;
        dataGridReport.DataSource = _bindingSource;
        dataGridReport.Columns.Clear();
        dataGridReport.Columns.AddRange(
            CreateColumn(nameof(Report2ViewRow.GroupLabel), "Месяц / строка", 210),
            CreateColumn(nameof(Report2ViewRow.ContractIdText), "Договор", 75),
            CreateColumn(nameof(Report2ViewRow.CounterpartyName), "Контрагент", 220),
            CreateColumn(nameof(Report2ViewRow.Topic), "Тема", 240),
            CreateColumn(nameof(Report2ViewRow.StageNumberText), "Этап", 70),
            CreateColumn(nameof(Report2ViewRow.StageName), "Стадия", 150),
            CreateColumn(nameof(Report2ViewRow.DueDateText), "План", 95),
            CreateColumn(nameof(Report2ViewRow.ActualDateText), "Факт", 95),
            CreateColumn(nameof(Report2ViewRow.AmountText), "Сумма", 110),
            CreateColumn(nameof(Report2ViewRow.AdvanceAmountText), "Аванс", 110),
            CreateColumn(nameof(Report2ViewRow.VatRateText), "Ставка НДС", 110),
            CreateColumn(nameof(Report2ViewRow.VatAmountText), "НДС", 110),
            CreateColumn(nameof(Report2ViewRow.PaymentTypesText), "Виды оплат", 190),
            CreateColumn(nameof(Report2ViewRow.StatusText), "Статус", 150));

        dataGridReport.Columns[nameof(Report2ViewRow.GroupLabel)].Frozen = true;
        dataGridReport.Columns[nameof(Report2ViewRow.ContractIdText)].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridReport.Columns[nameof(Report2ViewRow.StageNumberText)].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridReport.Columns[nameof(Report2ViewRow.AmountText)].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridReport.Columns[nameof(Report2ViewRow.AdvanceAmountText)].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridReport.Columns[nameof(Report2ViewRow.VatAmountText)].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
    }

    private void ConfigureFilters()
    {
        List<ContractRecord> contracts = _contractsRepository.GetAll();

        cmbRole.Items.AddRange([CustomerRoleText, ExecutorRoleText]);

        cmbContractType.Items.Add(AllContractTypesText);
        foreach (string contractType in contracts.Select(x => x.ContractTypeName).Distinct().OrderBy(x => x))
        {
            cmbContractType.Items.Add(contractType);
        }

        cmbSort.Items.AddRange([
            "Срок исполнения",
            "Сумма по убыванию",
            "Сумма по возрастанию",
            "Контрагент (А-Я)"
        ]);

        cmbRole.SelectedIndex = 0;
        RefreshOrganizationFilter();
        cmbContractType.SelectedIndex = 0;
        cmbSort.SelectedIndex = 0;
    }

    private void RefreshOrganizationFilter()
    {
        List<ContractRecord> contracts = _contractsRepository.GetAll();
        string previousSelection = cmbExecutor.SelectedItem?.ToString() ?? AllOrganizationsText;
        string selectedRole = cmbRole.SelectedItem?.ToString() ?? CustomerRoleText;

        cmbExecutor.SelectedIndexChanged -= cmbExecutor_SelectedIndexChanged;
        cmbExecutor.Items.Clear();
        cmbExecutor.Items.Add(AllOrganizationsText);

        IEnumerable<string> organizations = selectedRole == ExecutorRoleText
            ? contracts.Select(x => x.ExecutorName)
            : contracts.Select(x => x.CustomerName);

        foreach (string organization in organizations.Distinct().OrderBy(x => x))
        {
            cmbExecutor.Items.Add(organization);
        }

        int selectedIndex = cmbExecutor.Items.IndexOf(previousSelection);
        cmbExecutor.SelectedIndex = selectedIndex >= 0 ? selectedIndex : 0;
        cmbExecutor.SelectedIndexChanged += cmbExecutor_SelectedIndexChanged;
    }

    private void BuildReport()
    {
        List<ContractRecord> contracts = _contractsRepository.GetAll();
        Dictionary<int, string> paymentTypesByContract = _paymentsRepository
            .GetAll()
            .GroupBy(x => x.ContractId)
            .ToDictionary(
                x => x.Key,
                x => string.Join(", ", x.Select(p => p.PaymentTypeName).Distinct().OrderBy(p => p)));

        IEnumerable<ContractRecord> query = contracts;
        string selectedRole = cmbRole.SelectedItem?.ToString() ?? CustomerRoleText;

        string organizationFilter = cmbExecutor.SelectedItem?.ToString() ?? AllOrganizationsText;
        if (organizationFilter != AllOrganizationsText)
        {
            query = selectedRole == ExecutorRoleText
                ? query.Where(x => x.ExecutorName == organizationFilter)
                : query.Where(x => x.CustomerName == organizationFilter);
        }

        string contractTypeFilter = cmbContractType.SelectedItem?.ToString() ?? AllContractTypesText;
        if (contractTypeFilter != AllContractTypesText)
        {
            query = query.Where(x => x.ContractTypeName == contractTypeFilter);
        }

        List<Report2StageRow> stageRows = query
            .SelectMany(contract => _contractsRepository.GetStages(contract.ContractId)
                .Select(stage => new Report2StageRow(contract, stage)))
            .ToList();

        if (chkCurrentMonthOnly.Checked)
        {
            DateTime today = DateTime.Today;
            stageRows = stageRows
                .Where(x => x.Stage.DueDate.Year == today.Year && x.Stage.DueDate.Month == today.Month)
                .ToList();
        }

        stageRows = (cmbSort.SelectedItem?.ToString()) switch
        {
            "Сумма по убыванию" => stageRows.OrderByDescending(x => x.Stage.Amount).ToList(),
            "Сумма по возрастанию" => stageRows.OrderBy(x => x.Stage.Amount).ToList(),
            "Контрагент (А-Я)" => stageRows.OrderBy(x => GetCounterpartyName(x.Contract, selectedRole)).ToList(),
            _ => stageRows.OrderBy(x => x.Stage.DueDate).ThenBy(x => x.Contract.ContractId).ThenBy(x => x.Stage.StageNumber).ToList()
        };

        List<Report2ViewRow> rows = [];

        foreach (IGrouping<string, Report2StageRow> monthGroup in stageRows
                     .GroupBy(x => x.Stage.DueDate.ToString("MMMM yyyy"))
                     .OrderBy(x => x.Min(c => c.Stage.DueDate)))
        {
            rows.Add(Report2ViewRow.CreateHeader($"Период: {monthGroup.Key}"));

            decimal groupAmount = 0m;
            decimal groupVat = 0m;
            decimal groupAdvance = 0m;

            foreach (Report2StageRow item in monthGroup)
            {
                ContractRecord contract = item.Contract;
                ContractStageRecord stage = item.Stage;
                decimal vatAmount = CalculateVatAmount(stage.Amount, contract.VatRate);
                int days = (stage.DueDate.Date - DateTime.Today).Days;
                string status = BuildStatus(stage, days);

                groupAmount += stage.Amount;
                groupVat += vatAmount;
                groupAdvance += stage.AdvanceAmount;

                rows.Add(new Report2ViewRow
                {
                    ContractIdText = contract.ContractId.ToString(),
                    CounterpartyName = GetCounterpartyName(contract, selectedRole),
                    Topic = string.IsNullOrWhiteSpace(stage.Topic) ? contract.Topic : stage.Topic,
                    StageNumberText = stage.StageNumber.ToString(),
                    StageName = stage.StageName,
                    DueDateText = stage.DueDate.ToString("dd.MM.yyyy"),
                    ActualDateText = stage.ActualDate?.ToString("dd.MM.yyyy") ?? string.Empty,
                    AmountText = stage.Amount.ToString("N2"),
                    AdvanceAmountText = stage.AdvanceAmount.ToString("N2"),
                    VatRateText = FormatVatRate(contract),
                    VatAmountText = vatAmount.ToString("N2"),
                    PaymentTypesText = paymentTypesByContract.GetValueOrDefault(contract.ContractId, string.Empty),
                    StatusText = status
                });
            }

            rows.Add(Report2ViewRow.CreateFooter(
                $"Итого за {monthGroup.Key} | этапов: {monthGroup.Count()}",
                groupAmount,
                groupAdvance,
                groupVat));
        }

        decimal totalAmount = stageRows.Sum(x => x.Stage.Amount);
        decimal totalAdvance = stageRows.Sum(x => x.Stage.AdvanceAmount);
        decimal totalVat = stageRows.Sum(x => CalculateVatAmount(x.Stage.Amount, x.Contract.VatRate));

        if (stageRows.Count > 0)
        {
            rows.Add(Report2ViewRow.CreateFooter(
                $"Общий итог | этапов: {stageRows.Count}",
                totalAmount,
                totalAdvance,
                totalVat));
        }

        _bindingSource.DataSource = rows;
        txtSummary.Text = stageRows.Count == 0
            ? "По выбранным условиям этапы договоров не найдены."
            : $"Этапов: {stageRows.Count}. Сумма этапов: {totalAmount:N2}. Авансы: {totalAdvance:N2}. НДС внутри суммы: {totalVat:N2}.";
    }

    private static string GetCounterpartyName(ContractRecord contract, string selectedRole)
    {
        return selectedRole == ExecutorRoleText ? contract.CustomerName : contract.ExecutorName;
    }

    private static string BuildStatus(ContractStageRecord stage, int days)
    {
        if (stage.ActualDate.HasValue)
        {
            return "Исполнен";
        }

        return days < 0 ? $"Просрочен на {-days} дн." : $"До срока {days} дн.";
    }

    private static decimal CalculateVatAmount(decimal amountIncludingVat, decimal vatRate)
    {
        return vatRate <= 0m
            ? 0m
            : Math.Round(amountIncludingVat * vatRate / (100m + vatRate), 2);
    }

    private static string FormatVatRate(ContractRecord contract)
    {
        return contract.VatRate == 0m && !string.IsNullOrWhiteSpace(contract.VatRateDescription)
            ? contract.VatRateDescription
            : $"{contract.VatRate:N2}%";
    }

    private static DataGridViewTextBoxColumn CreateColumn(string propertyName, string header, int width)
    {
        return new DataGridViewTextBoxColumn
        {
            Name = propertyName,
            DataPropertyName = propertyName,
            HeaderText = header,
            MinimumWidth = width,
            Width = width,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
    }
}

public sealed class Report2ViewRow
{
    public string GroupLabel { get; set; } = string.Empty;
    public string ContractIdText { get; set; } = string.Empty;
    public string CounterpartyName { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string StageNumberText { get; set; } = string.Empty;
    public string StageName { get; set; } = string.Empty;
    public string DueDateText { get; set; } = string.Empty;
    public string ActualDateText { get; set; } = string.Empty;
    public string AmountText { get; set; } = string.Empty;
    public string AdvanceAmountText { get; set; } = string.Empty;
    public string VatRateText { get; set; } = string.Empty;
    public string VatAmountText { get; set; } = string.Empty;
    public string PaymentTypesText { get; set; } = string.Empty;
    public string StatusText { get; set; } = string.Empty;

    public static Report2ViewRow CreateHeader(string title) => new() { GroupLabel = title };

    public static Report2ViewRow CreateFooter(string title, decimal amount, decimal advance, decimal vat)
    {
        return new Report2ViewRow
        {
            GroupLabel = title,
            AmountText = amount.ToString("N2"),
            AdvanceAmountText = advance.ToString("N2"),
            VatAmountText = vat.ToString("N2")
        };
    }
}

public sealed record Report2StageRow(ContractRecord Contract, ContractStageRecord Stage);
