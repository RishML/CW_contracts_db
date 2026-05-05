namespace ContractsClients;

public partial class EditContractWithStagesForm : Form
{
    private readonly ContractReferenceData _referenceData;
    private readonly BindingSource _stagesBindingSource = new();
    private readonly List<ContractStageRecord> _stages = [];

    public ContractRecord? Contract { get; private set; }
    public List<ContractStageRecord> Stages => _stages.Select(x => x.Clone()).ToList();

    public EditContractWithStagesForm(
        ContractReferenceData referenceData,
        ContractRecord? contract = null,
        IEnumerable<ContractStageRecord>? stages = null)
    {
        _referenceData = referenceData;
        InitializeComponent();
        ConfigureForm(contract, stages);
        ConfigureStagesGrid();
    }

    private void ConfigureForm(ContractRecord? contract, IEnumerable<ContractStageRecord>? stages)
    {
        Contract = contract?.Clone();
        Text = contract is null ? "Договор с этапами" : $"Договор {contract.ContractNumber}";
        StartPosition = FormStartPosition.CenterParent;

        BindCombo(cmbCustomer, _referenceData.Organizations, nameof(OrganizationRecord.DisplayName), nameof(OrganizationRecord.OrganizationId));
        BindCombo(cmbExecutor, _referenceData.Organizations, nameof(OrganizationRecord.DisplayName), nameof(OrganizationRecord.OrganizationId));
        BindCombo(cmbContractType, _referenceData.ContractTypes, nameof(ContractTypeRecord.DisplayName), nameof(ContractTypeRecord.ContractTypeId));
        BindCombo(cmbStage, _referenceData.ExecutionStages, nameof(ExecutionStageRecord.DisplayName), nameof(ExecutionStageRecord.ExecutionStageId));
        BindCombo(cmbVatRate, _referenceData.VatRates, nameof(VatRateRecord.DisplayName), nameof(VatRateRecord.VatRateId));
        BindCombo(cmbRole, _referenceData.ContractRoles, nameof(ContractRoleRecord.DisplayName), nameof(ContractRoleRecord.ContractRoleId));

        if (contract is null)
        {
            dtpContractDate.Value = DateTime.Today;
            dtpExecutionDate.Value = DateTime.Today.AddMonths(1);
            if (cmbCustomer.Items.Count > 0) cmbCustomer.SelectedIndex = 0;
            if (cmbExecutor.Items.Count > 0) cmbExecutor.SelectedIndex = 0;
            if (cmbContractType.Items.Count > 0) cmbContractType.SelectedIndex = 0;
            if (cmbStage.Items.Count > 0) cmbStage.SelectedIndex = 0;
            if (cmbVatRate.Items.Count > 0) cmbVatRate.SelectedIndex = 0;
            if (cmbRole.Items.Count > 0) cmbRole.SelectedIndex = 0;
            _stages.Clear();
            return;
        }

        txtContractNumber.Text = contract.ContractNumber;
        dtpContractDate.Value = contract.ContractDate;
        dtpExecutionDate.Value = contract.ExecutionDate ?? contract.ContractDate;
        SelectComboValue(cmbCustomer, contract.CustomerId);
        SelectComboValue(cmbExecutor, contract.ExecutorId);
        SelectComboValue(cmbContractType, contract.ContractTypeId);
        SelectComboValue(cmbStage, contract.StageId);
        SelectComboValue(cmbVatRate, contract.VatRateId);
        SelectComboValue(cmbRole, contract.RoleId);
        txtTopic.Text = contract.Topic;
        txtNotes.Text = contract.Notes;
        numAmount.Value = Math.Min(numAmount.Maximum, contract.Amount);

        _stages.Clear();
        if (stages is not null)
        {
            _stages.AddRange(stages.Select(x => x.Clone()));
        }
    }

    private void ConfigureStagesGrid()
    {
        dataGridStages.AutoGenerateColumns = false;
        dataGridStages.AllowUserToAddRows = false;
        dataGridStages.AllowUserToDeleteRows = false;
        dataGridStages.AllowUserToResizeColumns = true;
        dataGridStages.AllowUserToResizeRows = false;
        dataGridStages.MultiSelect = false;
        dataGridStages.ReadOnly = true;
        dataGridStages.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridStages.RowHeadersVisible = false;
        dataGridStages.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        dataGridStages.ScrollBars = ScrollBars.Both;
        dataGridStages.DataSource = _stagesBindingSource;
        dataGridStages.Columns.Clear();
        dataGridStages.Columns.AddRange(
            CreateStageColumn(nameof(ContractStageRecord.StageNumber), "№ этапа", 90),
            CreateStageColumn(nameof(ContractStageRecord.StageName), "Стадия", 180),
            CreateStageColumn(nameof(ContractStageRecord.PlannedDate), "Плановая дата", 120, "dd.MM.yyyy"),
            CreateStageColumn(nameof(ContractStageRecord.ActualDate), "Фактическая дата", 130, "dd.MM.yyyy"),
            CreateStageColumn(nameof(ContractStageRecord.Amount), "Сумма", 120, "N2"),
            CreateStageColumn(nameof(ContractStageRecord.AdvanceAmount), "Аванс", 120, "N2"),
            CreateStageColumn(nameof(ContractStageRecord.Topic), "Тема этапа", 260),
            CreateStageColumn(nameof(ContractStageRecord.Notes), "Примечание", 260));

        dataGridStages.Columns[nameof(ContractStageRecord.Amount)].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridStages.Columns[nameof(ContractStageRecord.AdvanceAmount)].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

        RefreshStagesGrid();
    }

    private void btnAddStage_Click(object sender, EventArgs e)
    {
        using EditContractStageForm stageForm = new(_referenceData.ExecutionStages);
        if (stageForm.ShowDialog(this) != DialogResult.OK || stageForm.ContractStage is null)
        {
            return;
        }

        _stages.Add(stageForm.ContractStage);
        RefreshStagesGrid();
    }

    private void btnEditStage_Click(object sender, EventArgs e)
    {
        ContractStageRecord? selectedStage = GetSelectedStage();
        if (selectedStage is null)
        {
            MessageBox.Show("Сначала выберите этап.", "Изменение этапа", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using EditContractStageForm stageForm = new(_referenceData.ExecutionStages, selectedStage);
        if (stageForm.ShowDialog(this) != DialogResult.OK || stageForm.ContractStage is null)
        {
            return;
        }

        int index = _stages.FindIndex(x => x.StageNumber == selectedStage.StageNumber);
        if (index >= 0)
        {
            _stages[index] = stageForm.ContractStage;
            RefreshStagesGrid();
        }
    }

    private void btnDeleteStage_Click(object sender, EventArgs e)
    {
        ContractStageRecord? selectedStage = GetSelectedStage();
        if (selectedStage is null)
        {
            MessageBox.Show("Сначала выберите этап для удаления.", "Удаление этапа", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show(
                $"Удалить этап №{selectedStage.StageNumber}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        _stages.Remove(selectedStage);
        RefreshStagesGrid();
    }

    private void btnSaveContract_Click(object sender, EventArgs e)
    {
        if (!ValidateContract())
        {
            return;
        }

        OrganizationRecord customer = (OrganizationRecord)cmbCustomer.SelectedItem!;
        OrganizationRecord executor = (OrganizationRecord)cmbExecutor.SelectedItem!;
        ContractTypeRecord contractType = (ContractTypeRecord)cmbContractType.SelectedItem!;
        ExecutionStageRecord stage = (ExecutionStageRecord)cmbStage.SelectedItem!;
        VatRateRecord vatRate = (VatRateRecord)cmbVatRate.SelectedItem!;
        ContractRoleRecord role = (ContractRoleRecord)cmbRole.SelectedItem!;

        Contract = new ContractRecord
        {
            ContractId = Contract?.ContractId ?? 0,
            ContractNumber = txtContractNumber.Text.Trim(),
            ContractDate = dtpContractDate.Value.Date,
            CustomerId = customer.OrganizationId,
            CustomerName = customer.Name,
            ExecutorId = executor.OrganizationId,
            ExecutorName = executor.Name,
            ContractTypeId = contractType.ContractTypeId,
            ContractTypeName = contractType.Name,
            StageId = stage.ExecutionStageId,
            StageName = stage.Name,
            VatRateId = vatRate.VatRateId,
            VatRate = vatRate.Rate,
            VatRateDescription = vatRate.Description,
            RoleId = role.ContractRoleId,
            RoleName = role.Name,
            ExecutionDate = dtpExecutionDate.Value.Date,
            Topic = txtTopic.Text.Trim(),
            Notes = txtNotes.Text.Trim(),
            Amount = numAmount.Value
        };

        DialogResult = DialogResult.OK;
        Close();
    }

    private bool ValidateContract()
    {
        if (string.IsNullOrWhiteSpace(txtContractNumber.Text) ||
            cmbCustomer.SelectedItem is null ||
            cmbExecutor.SelectedItem is null ||
            cmbContractType.SelectedItem is null ||
            cmbStage.SelectedItem is null ||
            cmbVatRate.SelectedItem is null ||
            cmbRole.SelectedItem is null)
        {
            MessageBox.Show("Заполните обязательные поля договора.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (cmbCustomer.SelectedValue?.ToString() == cmbExecutor.SelectedValue?.ToString())
        {
            MessageBox.Show("Заказчик и исполнитель должны быть разными организациями.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (numAmount.Value <= 0)
        {
            MessageBox.Show("Сумма договора должна быть больше нуля.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (_stages.Count == 0)
        {
            MessageBox.Show("Добавьте хотя бы один этап договора.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (_stages.Select(x => x.StageNumber).Distinct().Count() != _stages.Count)
        {
            MessageBox.Show("Номера этапов должны быть уникальными.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }

    private void RefreshStagesGrid()
    {
        _stagesBindingSource.DataSource = null;
        _stagesBindingSource.DataSource = _stages
            .OrderBy(x => x.StageNumber)
            .Select(x => x.Clone())
            .ToList();

        lblStagesSummary.Text = _stages.Count == 0
            ? "Этапы не добавлены"
            : $"Этапов: {_stages.Count}. Сумма этапов: {_stages.Sum(x => x.Amount):N2}. Авансы: {_stages.Sum(x => x.AdvanceAmount):N2}";
    }

    private ContractStageRecord? GetSelectedStage() => dataGridStages.CurrentRow?.DataBoundItem as ContractStageRecord;

    private static void BindCombo<T>(ComboBox comboBox, List<T> dataSource, string displayMember, string valueMember)
    {
        comboBox.DisplayMember = displayMember;
        comboBox.ValueMember = valueMember;
        comboBox.DataSource = dataSource.ToList();
    }

    private static void SelectComboValue(ComboBox comboBox, int value)
    {
        comboBox.SelectedValue = value;
    }

    private static DataGridViewTextBoxColumn CreateStageColumn(string propertyName, string header, int width, string? format = null)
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
