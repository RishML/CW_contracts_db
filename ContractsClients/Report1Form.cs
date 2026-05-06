namespace ContractsClients;

public partial class Report1Form : Form
{
    private readonly InMemoryContractsRepository _contractsRepository = new();
    private readonly InMemoryOrganizationsRepository _organizationsRepository = new();
    private readonly BindingSource _bindingSource = new();
    private const string AllOrganizationsText = "Все организации";
    private const string AllStagesText = "Все стадии";
    private const string CustomerRoleText = "Заказчик";
    private const string ExecutorRoleText = "Исполнитель";

    public Report1Form()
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

    private void cmbCustomer_SelectedIndexChanged(object? sender, EventArgs e) => BuildReport();
    private void cmbStage_SelectedIndexChanged(object sender, EventArgs e) => BuildReport();
    private void cmbSort_SelectedIndexChanged(object sender, EventArgs e) => BuildReport();
    private void chkOverdueOnly_CheckedChanged(object sender, EventArgs e) => BuildReport();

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
            CreateColumn(nameof(Report1ViewRow.GroupLabel), "Группа / строка", 240),
            CreateColumn(nameof(Report1ViewRow.ContractIdText), "Договор", 75),
            CreateColumn(nameof(Report1ViewRow.Topic), "Тема", 260),
            CreateColumn(nameof(Report1ViewRow.CounterpartyName), "Контрагент", 220),
            CreateColumn(nameof(Report1ViewRow.SignDateText), "Дата", 95),
            CreateColumn(nameof(Report1ViewRow.DueDateText), "Исполнить до", 110),
            CreateColumn(nameof(Report1ViewRow.StageName), "Стадия", 130),
            CreateColumn(nameof(Report1ViewRow.AmountText), "Сумма", 110),
            CreateColumn(nameof(Report1ViewRow.VatRateText), "Ставка НДС", 110),
            CreateColumn(nameof(Report1ViewRow.VatAmountText), "НДС", 100),
            CreateColumn(nameof(Report1ViewRow.DaysToDueText), "Дней", 80));

        dataGridReport.Columns[nameof(Report1ViewRow.GroupLabel)].Frozen = true;
        dataGridReport.Columns[nameof(Report1ViewRow.ContractIdText)].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridReport.Columns[nameof(Report1ViewRow.AmountText)].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridReport.Columns[nameof(Report1ViewRow.VatAmountText)].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
    }

    private void ConfigureFilters()
    {
        List<ContractRecord> contracts = _contractsRepository.GetAll();

        cmbRole.Items.AddRange([CustomerRoleText, ExecutorRoleText]);

        cmbStage.Items.Add(AllStagesText);
        foreach (string stage in contracts.Select(x => x.StageName).Distinct().OrderBy(x => x))
        {
            cmbStage.Items.Add(stage);
        }

        cmbSort.Items.AddRange([
            "Дата заключения",
            "Сумма по убыванию",
            "Сумма по возрастанию",
            "Тема (А-Я)"
        ]);

        cmbRole.SelectedIndex = 0;
        RefreshOrganizationFilter();
        cmbStage.SelectedIndex = 0;
        cmbSort.SelectedIndex = 0;
    }

    private void RefreshOrganizationFilter()
    {
        List<ContractRecord> contracts = _contractsRepository.GetAll();
        string previousSelection = cmbCustomer.SelectedItem?.ToString() ?? AllOrganizationsText;
        string selectedRole = cmbRole.SelectedItem?.ToString() ?? CustomerRoleText;

        cmbCustomer.SelectedIndexChanged -= cmbCustomer_SelectedIndexChanged;
        cmbCustomer.Items.Clear();
        cmbCustomer.Items.Add(AllOrganizationsText);

        IEnumerable<string> organizations = selectedRole == ExecutorRoleText
            ? contracts.Select(x => x.ExecutorName)
            : contracts.Select(x => x.CustomerName);

        foreach (string organization in organizations.Distinct().OrderBy(x => x))
        {
            cmbCustomer.Items.Add(organization);
        }

        int selectedIndex = cmbCustomer.Items.IndexOf(previousSelection);
        cmbCustomer.SelectedIndex = selectedIndex >= 0 ? selectedIndex : 0;
        cmbCustomer.SelectedIndexChanged += cmbCustomer_SelectedIndexChanged;
    }

    private void BuildReport()
    {
        List<ContractRecord> contracts = _contractsRepository.GetAll();
        List<OrganizationRecord> organizations = _organizationsRepository.GetAll();

        IEnumerable<ContractRecord> query = contracts;
        string selectedRole = cmbRole.SelectedItem?.ToString() ?? CustomerRoleText;

        string organizationFilter = cmbCustomer.SelectedItem?.ToString() ?? AllOrganizationsText;
        if (organizationFilter != AllOrganizationsText)
        {
            query = selectedRole == ExecutorRoleText
                ? query.Where(x => x.ExecutorName == organizationFilter)
                : query.Where(x => x.CustomerName == organizationFilter);
        }

        string stageFilter = cmbStage.SelectedItem?.ToString() ?? AllStagesText;
        if (stageFilter != AllStagesText)
        {
            query = query.Where(x => x.StageName == stageFilter);
        }

        if (chkOverdueOnly.Checked)
        {
            query = query.Where(x => x.IsOverdue);
        }

        query = (cmbSort.SelectedItem?.ToString()) switch
        {
            "Сумма по убыванию" => query.OrderByDescending(x => x.Amount),
            "Сумма по возрастанию" => query.OrderBy(x => x.Amount),
            "Тема (А-Я)" => query.OrderBy(x => x.Topic),
            _ => query.OrderBy(x => x.SignDate)
        };

        List<ContractRecord> filtered = query.ToList();
        List<Report1ViewRow> rows = [];

        IEnumerable<IGrouping<string, ContractRecord>> groups = selectedRole == ExecutorRoleText
            ? filtered.GroupBy(x => x.ExecutorName).OrderBy(x => x.Key)
            : filtered.GroupBy(x => x.CustomerName).OrderBy(x => x.Key);

        foreach (IGrouping<string, ContractRecord> organizationGroup in groups)
        {
            OrganizationRecord? organization = organizations.FirstOrDefault(x => x.Name == organizationGroup.Key);
            string headerPrefix = selectedRole == ExecutorRoleText ? "Исполнитель" : "Заказчик";
            string footerPrefix = selectedRole == ExecutorRoleText ? "исполнителю" : "заказчику";
            string header = organization is null
                ? $"{headerPrefix}: {organizationGroup.Key}"
                : $"{headerPrefix}: {organizationGroup.Key} | ИНН: {organization.Inn} | Банк: {organization.Bank}";

            rows.Add(Report1ViewRow.CreateHeader(header));

            decimal groupAmount = 0m;
            decimal groupVat = 0m;

            foreach (ContractRecord contract in organizationGroup)
            {
                decimal vatAmount = CalculateVatAmount(contract.Amount, contract.VatRate);
                int daysToDue = (contract.DueDate.Date - DateTime.Today).Days;
                string counterpartyName = selectedRole == ExecutorRoleText ? contract.CustomerName : contract.ExecutorName;

                groupAmount += contract.Amount;
                groupVat += vatAmount;

                rows.Add(new Report1ViewRow
                {
                    ContractIdText = contract.ContractId.ToString(),
                    Topic = contract.Topic,
                    CounterpartyName = counterpartyName,
                    SignDateText = contract.SignDate.ToString("dd.MM.yyyy"),
                    DueDateText = contract.DueDate.ToString("dd.MM.yyyy"),
                    StageName = contract.StageName,
                    AmountText = contract.Amount.ToString("N2"),
                    VatRateText = FormatVatRate(contract),
                    VatAmountText = vatAmount.ToString("N2"),
                    DaysToDueText = daysToDue.ToString()
                });
            }

            rows.Add(Report1ViewRow.CreateFooter(
                $"Итого по {footerPrefix}: {organizationGroup.Key} | договоров: {organizationGroup.Count()}",
                groupAmount,
                groupVat));
        }

        decimal totalAmountAll = filtered.Sum(x => x.Amount);
        decimal totalVatAll = filtered.Sum(x => CalculateVatAmount(x.Amount, x.VatRate));

        if (filtered.Count > 0)
        {
            rows.Add(Report1ViewRow.CreateFooter(
                $"Общий итог | договоров: {filtered.Count}",
                totalAmountAll,
                totalVatAll));
        }

        _bindingSource.DataSource = rows;
        txtSummary.Text = filtered.Count == 0
            ? "По выбранным параметрам записи не найдены."
            : $"Договоров: {filtered.Count}. Сумма договоров: {totalAmountAll:N2}. НДС внутри суммы: {totalVatAll:N2}.";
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

public sealed class Report1ViewRow
{
    public string GroupLabel { get; set; } = string.Empty;
    public string ContractIdText { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string CounterpartyName { get; set; } = string.Empty;
    public string SignDateText { get; set; } = string.Empty;
    public string DueDateText { get; set; } = string.Empty;
    public string StageName { get; set; } = string.Empty;
    public string AmountText { get; set; } = string.Empty;
    public string VatRateText { get; set; } = string.Empty;
    public string VatAmountText { get; set; } = string.Empty;
    public string DaysToDueText { get; set; } = string.Empty;

    public static Report1ViewRow CreateHeader(string title) => new() { GroupLabel = title };

    public static Report1ViewRow CreateFooter(string title, decimal amount, decimal vat)
    {
        return new Report1ViewRow
        {
            GroupLabel = title,
            AmountText = amount.ToString("N2"),
            VatAmountText = vat.ToString("N2")
        };
    }
}
