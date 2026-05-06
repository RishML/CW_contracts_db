namespace ContractsClients;

public partial class EditContractStageForm : Form
{
    public ContractStageRecord? ContractStage { get; private set; }

    public EditContractStageForm(IEnumerable<ExecutionStageRecord> availableStages, ContractStageRecord? stage = null)
    {
        InitializeComponent();
        ConfigureForm(availableStages, stage);
    }

    private void ConfigureForm(IEnumerable<ExecutionStageRecord> availableStages, ContractStageRecord? stage)
    {
        ContractStage = stage?.Clone();
        Text = stage is null ? "Новый этап договора" : $"Этап №{stage.StageNumber}";
        StartPosition = FormStartPosition.CenterParent;

        cmbStage.DisplayMember = nameof(ExecutionStageRecord.DisplayName);
        cmbStage.ValueMember = nameof(ExecutionStageRecord.ExecutionStageId);
        cmbStage.DataSource = availableStages.OrderBy(x => x.Name).ToList();

        if (stage is null)
        {
            numStageNumber.Value = 1;
            dtpPlannedDate.Value = DateTime.Today.AddDays(14);
            chkActualDate.Checked = false;
            dtpActualDate.Value = DateTime.Today;
            UpdateActualDateState();
            return;
        }

        numStageNumber.Value = stage.StageNumber;
        dtpPlannedDate.Value = stage.PlannedDate;
        chkActualDate.Checked = stage.ActualDate.HasValue;
        dtpActualDate.Value = stage.ActualDate ?? DateTime.Today;
        cmbStage.SelectedValue = stage.StageId;
        numAmount.Value = Math.Min(numAmount.Maximum, stage.Amount);
        numAdvanceAmount.Value = Math.Min(numAdvanceAmount.Maximum, stage.AdvanceAmount);
        txtTopic.Text = stage.Topic;
        txtNotes.Text = stage.Notes;
        UpdateActualDateState();
    }

    private void chkActualDate_CheckedChanged(object sender, EventArgs e)
    {
        UpdateActualDateState();
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (!ValidateForm()) return;

        ExecutionStageRecord selectedStage = (ExecutionStageRecord)cmbStage.SelectedItem!;
        ContractStage = new ContractStageRecord
        {
            StageNumber = (int)numStageNumber.Value,
            StageId = selectedStage.ExecutionStageId,
            StageName = selectedStage.Name,
            PlannedDate = dtpPlannedDate.Value.Date,
            ActualDate = chkActualDate.Checked ? dtpActualDate.Value.Date : null,
            Amount = numAmount.Value,
            AdvanceAmount = numAdvanceAmount.Value,
            Topic = txtTopic.Text.Trim(),
            Notes = txtNotes.Text.Trim()
        };

        DialogResult = DialogResult.OK;
        Close();
    }

    private void UpdateActualDateState()
    {
        dtpActualDate.Enabled = chkActualDate.Checked;
    }

    private bool ValidateForm()
    {
        if (cmbStage.SelectedItem is null || string.IsNullOrWhiteSpace(txtTopic.Text))
        {
            MessageBox.Show("Заполните обязательные поля этапа.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (numAdvanceAmount.Value > numAmount.Value)
        {
            MessageBox.Show("Аванс не может быть больше суммы этапа.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }
}
