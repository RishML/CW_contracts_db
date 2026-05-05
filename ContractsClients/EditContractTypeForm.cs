namespace ContractsClients;

public partial class EditContractTypeForm : Form
{
    public ContractTypeRecord? ContractType { get; private set; }

    public EditContractTypeForm(ContractTypeRecord? contractType = null)
    {
        InitializeComponent();
        ConfigureForm(contractType);
    }

    private void ConfigureForm(ContractTypeRecord? contractType)
    {
        ContractType = contractType?.Clone();
        Text = contractType is null ? "Новый тип договора" : $"Тип договора \"{contractType.Name}\"";
        StartPosition = FormStartPosition.CenterParent;

        if (contractType is null)
        {
            return;
        }

        txtName.Text = contractType.Name;
        txtDescription.Text = contractType.Description;
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("Укажите название типа договора.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        ContractType = new ContractTypeRecord
        {
            ContractTypeId = ContractType?.ContractTypeId ?? 0,
            Name = txtName.Text.Trim(),
            Description = txtDescription.Text.Trim()
        };

        DialogResult = DialogResult.OK;
        Close();
    }
}
