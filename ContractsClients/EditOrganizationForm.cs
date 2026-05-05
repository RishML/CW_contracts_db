namespace ContractsClients;

public partial class EditOrganizationForm : Form
{
    public OrganizationRecord? Organization { get; private set; }

    public EditOrganizationForm(OrganizationRecord? organization = null)
    {
        InitializeComponent();
        ConfigureForm(organization);
    }

    private void ConfigureForm(OrganizationRecord? organization)
    {
        Organization = organization?.Clone();
        Text = organization is null ? "Новая организация" : $"Организация \"{organization.Name}\"";
        StartPosition = FormStartPosition.CenterParent;

        if (organization is null)
        {
            return;
        }

        txtName.Text = organization.Name;
        txtInn.Text = organization.Inn;
        txtKpp.Text = organization.Kpp;
        txtAddress.Text = organization.Address;
        txtPhone.Text = organization.Phone;
        txtFax.Text = organization.Fax;
        txtBank.Text = organization.Bank;
        txtSettlementAccount.Text = organization.SettlementAccount;
        txtCorrespondentAccount.Text = organization.CorrespondentAccount;
        txtBic.Text = organization.Bic;
        txtOkpo.Text = organization.Okpo;
        txtOkonkh.Text = organization.Okonkh;
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (!ValidateForm())
        {
            return;
        }

        Organization = new OrganizationRecord
        {
            OrganizationId = Organization?.OrganizationId ?? 0,
            Name = txtName.Text.Trim(),
            Inn = txtInn.Text.Trim(),
            Kpp = txtKpp.Text.Trim(),
            Address = txtAddress.Text.Trim(),
            Phone = txtPhone.Text.Trim(),
            Fax = txtFax.Text.Trim(),
            Bank = txtBank.Text.Trim(),
            SettlementAccount = txtSettlementAccount.Text.Trim(),
            CorrespondentAccount = txtCorrespondentAccount.Text.Trim(),
            Bic = txtBic.Text.Trim(),
            Okpo = txtOkpo.Text.Trim(),
            Okonkh = txtOkonkh.Text.Trim()
        };

        DialogResult = DialogResult.OK;
        Close();
    }

    private bool ValidateForm()
    {
        if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtInn.Text))
        {
            MessageBox.Show("Заполните обязательные поля организации: наименование и ИНН.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (txtInn.Text.Length is not (10 or 12))
        {
            MessageBox.Show("ИНН должен содержать 10 или 12 символов.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }
}
