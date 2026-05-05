namespace ContractsClients
{
    partial class EditPaymentForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) { components.Dispose(); } base.Dispose(disposing); }
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            lblContract = new Label();
            cmbContract = new ComboBox();
            lblCustomer = new Label();
            txtCustomer = new TextBox();
            lblPaymentType = new Label();
            cmbPaymentType = new ComboBox();
            lblPaymentDate = new Label();
            dtpPaymentDate = new DateTimePicker();
            lblAmount = new Label();
            numAmount = new NumericUpDown();
            lblDocumentNumber = new Label();
            txtDocumentNumber = new TextBox();
            chkHasDocumentDate = new CheckBox();
            dtpDocumentDate = new DateTimePicker();
            lblNotes = new Label();
            txtNotes = new TextBox();
            pnlButtons = new FlowLayoutPanel();
            btnSave = new Button();
            btnCancel = new Button();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(lblContract, 0, 0);
            tableLayoutPanel1.Controls.Add(cmbContract, 1, 0);
            tableLayoutPanel1.Controls.Add(lblCustomer, 0, 1);
            tableLayoutPanel1.Controls.Add(txtCustomer, 1, 1);
            tableLayoutPanel1.Controls.Add(lblPaymentType, 0, 2);
            tableLayoutPanel1.Controls.Add(cmbPaymentType, 1, 2);
            tableLayoutPanel1.Controls.Add(lblPaymentDate, 0, 3);
            tableLayoutPanel1.Controls.Add(dtpPaymentDate, 1, 3);
            tableLayoutPanel1.Controls.Add(lblAmount, 0, 4);
            tableLayoutPanel1.Controls.Add(numAmount, 1, 4);
            tableLayoutPanel1.Controls.Add(lblDocumentNumber, 0, 5);
            tableLayoutPanel1.Controls.Add(txtDocumentNumber, 1, 5);
            tableLayoutPanel1.Controls.Add(chkHasDocumentDate, 0, 6);
            tableLayoutPanel1.Controls.Add(dtpDocumentDate, 1, 6);
            tableLayoutPanel1.Controls.Add(lblNotes, 0, 7);
            tableLayoutPanel1.Controls.Add(txtNotes, 1, 7);
            tableLayoutPanel1.Controls.Add(pnlButtons, 1, 8);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Padding = new Padding(16);
            tableLayoutPanel1.RowCount = 9;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            lblContract.Anchor = AnchorStyles.Left; lblContract.AutoSize = true; lblContract.Text = "Договор";
            cmbContract.DropDownStyle = ComboBoxStyle.DropDownList; cmbContract.Location = new Point(209, 24); cmbContract.Size = new Size(420, 28); cmbContract.SelectedIndexChanged += cmbContract_SelectedIndexChanged;
            lblCustomer.Anchor = AnchorStyles.Left; lblCustomer.AutoSize = true; lblCustomer.Text = "Заказчик";
            txtCustomer.Location = new Point(209, 64); txtCustomer.ReadOnly = true; txtCustomer.Size = new Size(420, 27);
            lblPaymentType.Anchor = AnchorStyles.Left; lblPaymentType.AutoSize = true; lblPaymentType.Text = "Вид оплаты";
            cmbPaymentType.DropDownStyle = ComboBoxStyle.DropDownList; cmbPaymentType.Location = new Point(209, 104); cmbPaymentType.Size = new Size(260, 28);
            lblPaymentDate.Anchor = AnchorStyles.Left; lblPaymentDate.AutoSize = true; lblPaymentDate.Text = "Дата оплаты";
            dtpPaymentDate.Format = DateTimePickerFormat.Short; dtpPaymentDate.Location = new Point(209, 144); dtpPaymentDate.Size = new Size(150, 27);
            lblAmount.Anchor = AnchorStyles.Left; lblAmount.AutoSize = true; lblAmount.Text = "Сумма";
            numAmount.DecimalPlaces = 2; numAmount.Location = new Point(209, 184); numAmount.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 }); numAmount.Size = new Size(180, 27);
            lblDocumentNumber.Anchor = AnchorStyles.Left; lblDocumentNumber.AutoSize = true; lblDocumentNumber.Text = "Номер документа";
            txtDocumentNumber.Location = new Point(209, 224); txtDocumentNumber.Size = new Size(220, 27);
            chkHasDocumentDate.Anchor = AnchorStyles.Left; chkHasDocumentDate.AutoSize = true; chkHasDocumentDate.Text = "Дата документа"; chkHasDocumentDate.CheckedChanged += chkHasDocumentDate_CheckedChanged;
            dtpDocumentDate.Format = DateTimePickerFormat.Short; dtpDocumentDate.Location = new Point(209, 264); dtpDocumentDate.Size = new Size(150, 27);
            lblNotes.Anchor = AnchorStyles.Left; lblNotes.AutoSize = true; lblNotes.Text = "Примечание";
            txtNotes.Location = new Point(209, 304); txtNotes.Multiline = true; txtNotes.Size = new Size(420, 90);
            pnlButtons.Anchor = AnchorStyles.Right; pnlButtons.AutoSize = true; pnlButtons.Controls.Add(btnSave); pnlButtons.Controls.Add(btnCancel);
            btnSave.Size = new Size(92, 31); btnSave.Text = "Сохранить"; btnSave.Click += btnSave_Click;
            btnCancel.DialogResult = DialogResult.Cancel; btnCancel.Size = new Size(92, 31); btnCancel.Text = "Отмена";
            AcceptButton = btnSave; CancelButton = btnCancel;
            ClientSize = new Size(714, 470); Controls.Add(tableLayoutPanel1); MinimumSize = new Size(730, 517); Name = "EditPaymentForm"; Text = "Редактирование оплаты";
            tableLayoutPanel1.ResumeLayout(false); tableLayoutPanel1.PerformLayout(); ((System.ComponentModel.ISupportInitialize)numAmount).EndInit(); pnlButtons.ResumeLayout(false); ResumeLayout(false);
        }
        private TableLayoutPanel tableLayoutPanel1;
        private Label lblContract;
        private ComboBox cmbContract;
        private Label lblCustomer;
        private TextBox txtCustomer;
        private Label lblPaymentType;
        private ComboBox cmbPaymentType;
        private Label lblPaymentDate;
        private DateTimePicker dtpPaymentDate;
        private Label lblAmount;
        private NumericUpDown numAmount;
        private Label lblDocumentNumber;
        private TextBox txtDocumentNumber;
        private CheckBox chkHasDocumentDate;
        private DateTimePicker dtpDocumentDate;
        private Label lblNotes;
        private TextBox txtNotes;
        private FlowLayoutPanel pnlButtons;
        private Button btnSave;
        private Button btnCancel;
    }
}
