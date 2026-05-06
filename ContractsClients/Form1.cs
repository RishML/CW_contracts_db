namespace ContractsClients;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        ConfigureMainScreen();
    }

    private void menuContracts_Click(object sender, EventArgs e) => OpenContractsForm();

    private void btnOpenContracts_Click(object sender, EventArgs e) => OpenContractsForm();

    private void menuOrganizations_Click(object sender, EventArgs e)
    {
        using OrganizationsForm form = new();
        form.ShowDialog(this);
    }

    private void menuContractTypes_Click(object sender, EventArgs e)
    {
        using ContractTypesForm form = new();
        form.ShowDialog(this);
    }

    private void menuContractRoles_Click(object sender, EventArgs e)
    {
        using ContractRolesForm form = new();
        form.ShowDialog(this);
    }

    private void menuExecutionStages_Click(object sender, EventArgs e)
    {
        using ExecutionStagesForm form = new();
        form.ShowDialog(this);
    }

    private void menuVatRates_Click(object sender, EventArgs e)
    {
        using VatRatesForm form = new();
        form.ShowDialog(this);
    }

    private void menuPayments_Click(object sender, EventArgs e)
    {
        using PaymentsForm form = new();
        form.ShowDialog(this);
    }

    private void menuPaymentTypes_Click(object sender, EventArgs e)
    {
        using PaymentTypesForm form = new();
        form.ShowDialog(this);
    }

    private void menuReport1_Click(object sender, EventArgs e)
    {
        using Report1Form form = new();
        form.ShowDialog(this);
    }

    private void menuReport2_Click(object sender, EventArgs e)
    {
        using Report2Form form = new();
        form.ShowDialog(this);
    }

    private void menuReport3_Click(object sender, EventArgs e)
    {
        using Report3Form form = new();
        form.ShowDialog(this);
    }

    private void ConfigureMainScreen()
    {
        Text = "Клиент договорной системы";
        lblTitle.Text = "Автоматизация договоров";
    }

    private void OpenContractsForm()
    {
        using ContractsForm form = new();
        form.ShowDialog(this);
    }

    private void Form1_Load(object sender, EventArgs e)
    {
    }
}
