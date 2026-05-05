namespace ContractsClients;

public partial class EditPaymentForm : Form
{
    private readonly PaymentReferenceData _referenceData;

    public PaymentRecord? Payment { get; private set; }

    public EditPaymentForm(PaymentReferenceData referenceData, PaymentRecord? payment = null)
    {
        _referenceData = referenceData;
        InitializeComponent();
        ConfigureForm(payment);
    }

    private void ConfigureForm(PaymentRecord? payment)
    {
        Payment = payment?.Clone();
        Text = payment is null ? "Новая оплата" : $"Оплата по договору {payment.ContractNumber}";
        StartPosition = FormStartPosition.CenterParent;

        cmbContract.DisplayMember = nameof(ContractRecord.DisplayName);
        cmbContract.ValueMember = nameof(ContractRecord.ContractId);
        cmbContract.DataSource = _referenceData.Contracts;

        cmbPaymentType.DisplayMember = nameof(PaymentTypeRecord.DisplayName);
        cmbPaymentType.ValueMember = nameof(PaymentTypeRecord.PaymentTypeId);
        cmbPaymentType.DataSource = _referenceData.PaymentTypes;

        if (payment is null)
        {
            if (cmbContract.Items.Count > 0)
            {
                cmbContract.SelectedIndex = 0;
            }

            if (cmbPaymentType.Items.Count > 0)
            {
                cmbPaymentType.SelectedIndex = 0;
            }

            dtpPaymentDate.Value = DateTime.Today;
            chkHasDocumentDate.Checked = false;
            dtpDocumentDate.Value = DateTime.Today;
            UpdateCustomer();
            UpdateDocumentDateState();
            return;
        }

        SelectContract(payment.ContractId);
        SelectPaymentType(payment.PaymentTypeId);
        dtpPaymentDate.Value = payment.PaymentDate;
        numAmount.Value = Math.Min(numAmount.Maximum, payment.Amount);
        txtDocumentNumber.Text = payment.DocumentNumber;
        chkHasDocumentDate.Checked = payment.DocumentDate.HasValue;
        dtpDocumentDate.Value = payment.DocumentDate ?? DateTime.Today;
        txtNotes.Text = payment.Notes;
        UpdateCustomer();
        UpdateDocumentDateState();
    }

    private void cmbContract_SelectedIndexChanged(object sender, EventArgs e) => UpdateCustomer();

    private void chkHasDocumentDate_CheckedChanged(object sender, EventArgs e) => UpdateDocumentDateState();

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (!ValidateForm())
        {
            return;
        }

        ContractRecord contract = (ContractRecord)cmbContract.SelectedItem!;
        PaymentTypeRecord paymentType = (PaymentTypeRecord)cmbPaymentType.SelectedItem!;

        Payment = new PaymentRecord
        {
            PaymentId = Payment?.PaymentId ?? 0,
            ContractId = contract.ContractId,
            ContractNumber = contract.ContractNumber,
            ContractTitle = contract.DisplayName,
            CustomerName = contract.CustomerName,
            PaymentTypeId = paymentType.PaymentTypeId,
            PaymentTypeName = paymentType.Name,
            PaymentDate = dtpPaymentDate.Value.Date,
            Amount = numAmount.Value,
            DocumentNumber = txtDocumentNumber.Text.Trim(),
            DocumentDate = chkHasDocumentDate.Checked ? dtpDocumentDate.Value.Date : null,
            Notes = txtNotes.Text.Trim()
        };

        DialogResult = DialogResult.OK;
        Close();
    }

    private void UpdateCustomer()
    {
        txtCustomer.Text = cmbContract.SelectedItem is ContractRecord contract ? contract.CustomerName : string.Empty;
    }

    private void UpdateDocumentDateState()
    {
        dtpDocumentDate.Enabled = chkHasDocumentDate.Checked;
    }

    private void SelectContract(int contractId)
    {
        for (int i = 0; i < cmbContract.Items.Count; i++)
        {
            if (cmbContract.Items[i] is ContractRecord contract && contract.ContractId == contractId)
            {
                cmbContract.SelectedIndex = i;
                return;
            }
        }
    }

    private void SelectPaymentType(int paymentTypeId)
    {
        for (int i = 0; i < cmbPaymentType.Items.Count; i++)
        {
            if (cmbPaymentType.Items[i] is PaymentTypeRecord paymentType && paymentType.PaymentTypeId == paymentTypeId)
            {
                cmbPaymentType.SelectedIndex = i;
                return;
            }
        }
    }

    private bool ValidateForm()
    {
        if (cmbContract.SelectedItem is null)
        {
            MessageBox.Show("Выберите договор.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (cmbPaymentType.SelectedItem is null)
        {
            MessageBox.Show("Выберите вид оплаты.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (numAmount.Value <= 0)
        {
            MessageBox.Show("Сумма оплаты должна быть больше нуля.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }
}
