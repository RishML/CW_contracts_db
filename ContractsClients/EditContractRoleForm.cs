namespace ContractsClients;

public partial class EditContractRoleForm : Form
{
    public ContractRoleRecord? ContractRole { get; private set; }

    public EditContractRoleForm(ContractRoleRecord? contractRole = null)
    {
        InitializeComponent();
        ContractRole = contractRole?.Clone();
        Text = contractRole is null ? "Новая роль договора" : $"Роль договора \"{contractRole.Name}\"";
        StartPosition = FormStartPosition.CenterParent;
        if (contractRole is not null)
        {
            txtName.Text = contractRole.Name;
            txtDescription.Text = contractRole.Description;
        }
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("Укажите название роли договора.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        ContractRole = new ContractRoleRecord
        {
            ContractRoleId = ContractRole?.ContractRoleId ?? 0,
            Name = txtName.Text.Trim(),
            Description = txtDescription.Text.Trim()
        };
        DialogResult = DialogResult.OK;
        Close();
    }
}
