namespace ContractsClients;

public partial class Report3Form : Form
{
    private readonly InMemoryContractsRepository _contractsRepository = new();
    private readonly InMemoryOrganizationsRepository _organizationsRepository = new();
    private readonly BindingSource _bindingSource = new();
    private const string AllOrganizationsText = "Все организации";
    private const string AllStagesText = "Все стадии";
    private const string CustomerRoleText = "Заказчик";
    private const string ExecutorRoleText = "Исполнитель";

    public Report3Form()
    {
        InitializeComponent();
        ConfigureGrid();
        ConfigureFilters();
        BuildReport();
    }

    private void btnBuildReport_Click(object sender, EventArgs e) => BuildReport();
    private void cmbStage_SelectedIndexChanged(object sender, EventArgs e) => BuildReport();
    private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
    {
        RefreshOrganizationFilter();
        BuildReport();
    }

    private void cmbExecutor_SelectedIndexChanged(object? sender, EventArgs e) => BuildReport();
    private void cmbSort_SelectedIndexChanged(object sender, EventArgs e) => BuildReport();
    private void chkOnlyActive_CheckedChanged(object sender, EventArgs e) => BuildReport();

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
            CreateColumn(nameof(Report3ViewRow.GroupLabel), "Стадия / строка", 220),
            CreateColumn(nameof(Report3ViewRow.CounterpartyName), "Контрагент", 220),
            CreateColumn(nameof(Report3ViewRow.OrganizationInn), "ИНН", 120),
            CreateColumn(nameof(Report3ViewRow.OrganizationBank), "Банк", 180),
            CreateColumn(nameof(Report3ViewRow.VatRatesText), "Ставки НДС", 130),
            CreateColumn(nameof(Report3ViewRow.StagesCountText), "Этапов", 80),
            CreateColumn(nameof(Report3ViewRow.ContractsCountText), "Договоров", 90),
            CreateColumn(nameof(Report3ViewRow.AmountText), "Сумма", 120),
            CreateColumn(nameof(Report3ViewRow.AdvanceText), "Аванс", 110),
            CreateColumn(nameof(Report3ViewRow.VatText), "НДС", 110),
            CreateColumn(nameof(Report3ViewRow.AverageText), "Средняя сумма", 130),
            CreateColumn(nameof(Report3ViewRow.OverdueText), "Просрочено", 95),
            CreateColumn(nameof(Report3ViewRow.ClosestDueDateText), "Ближайший срок", 120),
            CreateColumn(nameof(Report3ViewRow.StatusText), "Комментарий", 220));

        dataGridReport.Columns[nameof(Report3ViewRow.GroupLabel)].Frozen = true;
        dataGridReport.Columns[nameof(Report3ViewRow.StagesCountText)].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridReport.Columns[nameof(Report3ViewRow.ContractsCountText)].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridReport.Columns[nameof(Report3ViewRow.AmountText)].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridReport.Columns[nameof(Report3ViewRow.AdvanceText)].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridReport.Columns[nameof(Report3ViewRow.VatText)].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridReport.Columns[nameof(Report3ViewRow.AverageText)].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridReport.Columns[nameof(Report3ViewRow.OverdueText)].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
    }

    private void ConfigureFilters()
    {
        List<ContractRecord> contracts = _contractsRepository.GetAll();
        List<Report3StageRow> stageRows = BuildStageRows(contracts);

        cmbStage.Items.Add(AllStagesText);
        foreach (string stage in stageRows.Select(x => x.Stage.StageName).Distinct().OrderBy(x => x))
        {
            cmbStage.Items.Add(stage);
        }

        cmbRole.Items.AddRange([CustomerRoleText, ExecutorRoleText]);

        cmbSort.Items.AddRange([
            "Стадия (А-Я)",
            "Сумма по убыванию",
            "Количество этапов",
            "Контрагент (А-Я)"
        ]);

        cmbStage.SelectedIndex = 0;
        cmbRole.SelectedIndex = 0;
        RefreshOrganizationFilter();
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
        List<ContractRecord> allContracts = _contractsRepository.GetAll();
        Dictionary<string, OrganizationRecord> organizations = _organizationsRepository
            .GetAll()
            .ToDictionary(x => x.Name, x => x);

        IEnumerable<ContractRecord> contractQuery = allContracts;
        string selectedRole = cmbRole.SelectedItem?.ToString() ?? CustomerRoleText;

        string organizationFilter = cmbExecutor.SelectedItem?.ToString() ?? AllOrganizationsText;
        if (organizationFilter != AllOrganizationsText)
        {
            contractQuery = selectedRole == ExecutorRoleText
                ? contractQuery.Where(x => x.ExecutorName == organizationFilter)
                : contractQuery.Where(x => x.CustomerName == organizationFilter);
        }

        List<Report3StageRow> stageRows = BuildStageRows(contractQuery);

        string selectedStage = cmbStage.SelectedItem?.ToString() ?? AllStagesText;
        if (selectedStage != AllStagesText)
        {
            stageRows = stageRows.Where(x => x.Stage.StageName == selectedStage).ToList();
        }

        if (chkOnlyActive.Checked)
        {
            stageRows = stageRows.Where(x => !IsCompletedStage(x.Stage)).ToList();
        }

        IEnumerable<IGrouping<string, Report3StageRow>> groups = stageRows.GroupBy(x => x.Stage.StageName);

        groups = (cmbSort.SelectedItem?.ToString()) switch
        {
            "Сумма по убыванию" => groups.OrderByDescending(g => g.Sum(x => x.Stage.Amount)),
            "Количество этапов" => groups.OrderByDescending(g => g.Count()),
            "Контрагент (А-Я)" => groups.OrderBy(g => g.Min(x => GetCounterpartyName(x.Contract, selectedRole))),
            _ => groups.OrderBy(g => g.Key)
        };

        List<Report3ViewRow> rows = [];

        foreach (IGrouping<string, Report3StageRow> stageGroup in groups)
        {
            rows.Add(Report3ViewRow.CreateHeader($"Стадия: {stageGroup.Key}"));

            foreach (IGrouping<string, Report3StageRow> counterpartyGroup in stageGroup
                         .GroupBy(x => GetCounterpartyName(x.Contract, selectedRole))
                         .OrderBy(x => x.Key))
            {
                decimal amount = counterpartyGroup.Sum(x => x.Stage.Amount);
                decimal advance = counterpartyGroup.Sum(x => x.Stage.AdvanceAmount);
                decimal vat = counterpartyGroup.Sum(x => CalculateVatAmount(x.Stage.Amount, x.Contract.VatRate));
                decimal average = counterpartyGroup.Average(x => x.Stage.Amount);
                int overdue = counterpartyGroup.Count(x => IsOverdue(x.Stage));
                DateTime closest = counterpartyGroup.Min(x => x.Stage.DueDate);
                string vatRates = BuildVatRatesLabel(counterpartyGroup.Select(x => x.Contract));

                organizations.TryGetValue(counterpartyGroup.Key, out OrganizationRecord? organization);

                string comment = organization is null
                    ? "Организация не найдена в справочнике"
                    : overdue > 0
                        ? $"Банк: {organization.Bank}. Есть просроченные этапы: {overdue}"
                        : $"Банк: {organization.Bank}. Просроченных этапов нет";

                rows.Add(new Report3ViewRow
                {
                    CounterpartyName = counterpartyGroup.Key,
                    OrganizationInn = organization?.Inn ?? "нет данных",
                    OrganizationBank = organization?.Bank ?? "нет данных",
                    VatRatesText = vatRates,
                    StagesCountText = counterpartyGroup.Count().ToString(),
                    ContractsCountText = counterpartyGroup.Select(x => x.Contract.ContractId).Distinct().Count().ToString(),
                    AmountText = amount.ToString("N2"),
                    AdvanceText = advance.ToString("N2"),
                    VatText = vat.ToString("N2"),
                    AverageText = average.ToString("N2"),
                    OverdueText = overdue.ToString(),
                    ClosestDueDateText = closest.ToString("dd.MM.yyyy"),
                    StatusText = comment
                });
            }

            rows.Add(Report3ViewRow.CreateFooter(
                $"Итого по стадии: {stageGroup.Key}",
                BuildOrganizationInfo(stageGroup, selectedRole, organizations),
                BuildVatRatesLabel(stageGroup.Select(x => x.Contract)),
                stageGroup.Count(),
                stageGroup.Select(x => x.Contract.ContractId).Distinct().Count(),
                stageGroup.Sum(x => x.Stage.Amount),
                stageGroup.Sum(x => x.Stage.AdvanceAmount),
                stageGroup.Sum(x => CalculateVatAmount(x.Stage.Amount, x.Contract.VatRate)),
                stageGroup.Average(x => x.Stage.Amount),
                stageGroup.Count(x => IsOverdue(x.Stage)),
                stageGroup.Min(x => x.Stage.DueDate)));
        }

        if (stageRows.Count > 0)
        {
            decimal totalAmount = stageRows.Sum(x => x.Stage.Amount);
            decimal totalAdvance = stageRows.Sum(x => x.Stage.AdvanceAmount);
            decimal totalVat = stageRows.Sum(x => CalculateVatAmount(x.Stage.Amount, x.Contract.VatRate));
            decimal averageAmount = stageRows.Average(x => x.Stage.Amount);
            int overdueCount = stageRows.Count(x => IsOverdue(x.Stage));
            DateTime closestDate = stageRows.Min(x => x.Stage.DueDate);
            int contractCount = stageRows.Select(x => x.Contract.ContractId).Distinct().Count();

            rows.Add(Report3ViewRow.CreateFooter(
                "Общий итог",
                $"Договоров: {contractCount}",
                BuildVatRatesLabel(stageRows.Select(x => x.Contract)),
                stageRows.Count,
                contractCount,
                totalAmount,
                totalAdvance,
                totalVat,
                averageAmount,
                overdueCount,
                closestDate));

            txtSummary.Text =
                $"Этапов: {stageRows.Count}. Договоров: {contractCount}. Сумма этапов: {totalAmount:N2}. Авансы: {totalAdvance:N2}. НДС внутри суммы: {totalVat:N2}. Просрочено этапов: {overdueCount}.";
        }
        else
        {
            txtSummary.Text = "По выбранным условиям этапы договоров не найдены.";
        }

        _bindingSource.DataSource = rows;
    }

    private List<Report3StageRow> BuildStageRows(IEnumerable<ContractRecord> contracts)
    {
        return contracts
            .SelectMany(contract => _contractsRepository.GetStages(contract.ContractId)
                .Select(stage => new Report3StageRow(contract, stage)))
            .ToList();
    }

    private static string GetCounterpartyName(ContractRecord contract, string selectedRole)
    {
        return selectedRole == ExecutorRoleText ? contract.CustomerName : contract.ExecutorName;
    }

    private static bool IsOverdue(ContractStageRecord stage)
    {
        return !stage.ActualDate.HasValue && stage.DueDate.Date < DateTime.Today;
    }

    private static bool IsCompletedStage(ContractStageRecord stage)
    {
        return stage.ActualDate.HasValue ||
            stage.StageName.Contains("заверш", StringComparison.CurrentCultureIgnoreCase) ||
            stage.StageName.Contains("исполн", StringComparison.CurrentCultureIgnoreCase);
    }

    private static string BuildOrganizationInfo(
        IEnumerable<Report3StageRow> stageRows,
        string selectedRole,
        Dictionary<string, OrganizationRecord> organizations)
    {
        string[] counterpartyNames = stageRows
            .Select(x => GetCounterpartyName(x.Contract, selectedRole))
            .Distinct()
            .ToArray();

        int knownOrganizations = counterpartyNames.Count(organizations.ContainsKey);
        return $"Контрагентов: {knownOrganizations} из {counterpartyNames.Length} найдены в справочнике";
    }

    private static decimal CalculateVatAmount(decimal amountIncludingVat, decimal vatRate)
    {
        return vatRate <= 0m
            ? 0m
            : Math.Round(amountIncludingVat * vatRate / (100m + vatRate), 2);
    }

    private static string BuildVatRatesLabel(IEnumerable<ContractRecord> contracts)
    {
        string[] rates = contracts
            .Select(FormatVatRate)
            .Distinct()
            .OrderBy(x => x)
            .ToArray();

        return string.Join(", ", rates);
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

public sealed class Report3ViewRow
{
    public string GroupLabel { get; set; } = string.Empty;
    public string CounterpartyName { get; set; } = string.Empty;
    public string OrganizationInn { get; set; } = string.Empty;
    public string OrganizationBank { get; set; } = string.Empty;
    public string VatRatesText { get; set; } = string.Empty;
    public string StagesCountText { get; set; } = string.Empty;
    public string ContractsCountText { get; set; } = string.Empty;
    public string AmountText { get; set; } = string.Empty;
    public string AdvanceText { get; set; } = string.Empty;
    public string VatText { get; set; } = string.Empty;
    public string AverageText { get; set; } = string.Empty;
    public string OverdueText { get; set; } = string.Empty;
    public string ClosestDueDateText { get; set; } = string.Empty;
    public string StatusText { get; set; } = string.Empty;

    public static Report3ViewRow CreateHeader(string title) => new() { GroupLabel = title };

    public static Report3ViewRow CreateFooter(
        string title,
        string organizationInfo,
        string vatRates,
        int stagesCount,
        int contractsCount,
        decimal amount,
        decimal advance,
        decimal vat,
        decimal average,
        int overdue,
        DateTime closestDate)
    {
        return new Report3ViewRow
        {
            GroupLabel = title,
            OrganizationBank = organizationInfo,
            VatRatesText = vatRates,
            StagesCountText = stagesCount.ToString(),
            ContractsCountText = contractsCount.ToString(),
            AmountText = amount.ToString("N2"),
            AdvanceText = advance.ToString("N2"),
            VatText = vat.ToString("N2"),
            AverageText = average.ToString("N2"),
            OverdueText = overdue.ToString(),
            ClosestDueDateText = closestDate.ToString("dd.MM.yyyy"),
            StatusText = overdue > 0 ? "Есть просроченные этапы" : "Просроченных этапов нет"
        };
    }
}

public sealed record Report3StageRow(ContractRecord Contract, ContractStageRecord Stage);
