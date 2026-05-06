namespace ContractsClients;

public partial class EditPaymentTypeForm : Form
{
    public PaymentTypeRecord? PaymentType { get; private set; }

    public EditPaymentTypeForm(PaymentTypeRecord? paymentType = null)
    {
        InitializeComponent();
        PaymentType = paymentType?.Clone();
        Text = paymentType is null ? "Новый вид оплаты" : $"Вид оплаты \"{paymentType.Name}\"";
        StartPosition = FormStartPosition.CenterParent;
        if (paymentType is not null)
        {
            txtName.Text = paymentType.Name;
        }
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("Укажите название вида оплаты.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        PaymentType = new PaymentTypeRecord
        {
            PaymentTypeId = PaymentType?.PaymentTypeId ?? 0,
            Name = txtName.Text.Trim()
        };

        DialogResult = DialogResult.OK;
        Close();
    }
}
