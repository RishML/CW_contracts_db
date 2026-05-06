namespace ContractsClients;

public partial class EditExecutionStageForm : Form
{
    public ExecutionStageRecord? ExecutionStage { get; private set; }

    public EditExecutionStageForm(ExecutionStageRecord? executionStage = null)
    {
        InitializeComponent();
        ExecutionStage = executionStage?.Clone();
        Text = executionStage is null ? "Новая стадия исполнения" : $"Стадия \"{executionStage.Name}\"";
        StartPosition = FormStartPosition.CenterParent;
        if (executionStage is not null)
        {
            txtName.Text = executionStage.Name;
            txtDescription.Text = executionStage.Description;
        }
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("Укажите название стадии исполнения.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        ExecutionStage = new ExecutionStageRecord
        {
            ExecutionStageId = ExecutionStage?.ExecutionStageId ?? 0,
            Name = txtName.Text.Trim(),
            Description = txtDescription.Text.Trim()
        };
        DialogResult = DialogResult.OK;
        Close();
    }
}
