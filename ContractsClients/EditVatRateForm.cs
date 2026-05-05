namespace ContractsClients;

public partial class EditVatRateForm : Form
{
    public VatRateRecord? VatRate { get; private set; }

    public EditVatRateForm(VatRateRecord? vatRate = null)
    {
        InitializeComponent();
        ConfigureForm(vatRate);
    }

    private void ConfigureForm(VatRateRecord? vatRate)
    {
        VatRate = vatRate?.Clone();
        Text = vatRate is null ? "Новая ставка НДС" : $"Ставка НДС {vatRate.Rate:N2}%";
        StartPosition = FormStartPosition.CenterParent;
        if (vatRate is null) return;
        numRate.Value = vatRate.Rate;
        txtDescription.Text = vatRate.Description;
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        VatRate = new VatRateRecord
        {
            VatRateId = VatRate?.VatRateId ?? 0,
            Rate = numRate.Value,
            Description = txtDescription.Text.Trim()
        };
        DialogResult = DialogResult.OK;
        Close();
    }
}
