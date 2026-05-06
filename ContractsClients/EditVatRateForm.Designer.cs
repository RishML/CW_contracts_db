namespace ContractsClients
{
    partial class EditVatRateForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) { components.Dispose(); } base.Dispose(disposing); }
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            lblRate = new Label();
            numRate = new NumericUpDown();
            lblDescription = new Label();
            txtDescription = new TextBox();
            pnlButtons = new FlowLayoutPanel();
            btnSave = new Button();
            btnCancel = new Button();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numRate).BeginInit();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(lblRate, 0, 0);
            tableLayoutPanel1.Controls.Add(numRate, 1, 0);
            tableLayoutPanel1.Controls.Add(lblDescription, 0, 1);
            tableLayoutPanel1.Controls.Add(txtDescription, 1, 1);
            tableLayoutPanel1.Controls.Add(pnlButtons, 1, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Padding = new Padding(16);
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            lblRate.Anchor = AnchorStyles.Left;
            lblRate.AutoSize = true;
            lblRate.Text = "Процент";
            numRate.DecimalPlaces = 2;
            numRate.Location = new Point(199, 24);
            numRate.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numRate.Size = new Size(120, 27);
            lblDescription.Anchor = AnchorStyles.Left;
            lblDescription.AutoSize = true;
            lblDescription.Text = "Описание";
            txtDescription.Location = new Point(199, 64);
            txtDescription.Multiline = true;
            txtDescription.Size = new Size(420, 90);
            pnlButtons.Anchor = AnchorStyles.Right;
            pnlButtons.AutoSize = true;
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Controls.Add(btnCancel);
            btnSave.Size = new Size(92, 31);
            btnSave.Text = "Сохранить";
            btnSave.Click += btnSave_Click;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Size = new Size(92, 31);
            btnCancel.Text = "Отмена";
            AcceptButton = btnSave;
            CancelButton = btnCancel;
            ClientSize = new Size(674, 250);
            Controls.Add(tableLayoutPanel1);
            MinimumSize = new Size(690, 297);
            Name = "EditVatRateForm";
            Text = "Редактирование ставки НДС";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numRate).EndInit();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }
        private TableLayoutPanel tableLayoutPanel1;
        private Label lblRate;
        private NumericUpDown numRate;
        private Label lblDescription;
        private TextBox txtDescription;
        private FlowLayoutPanel pnlButtons;
        private Button btnSave;
        private Button btnCancel;
    }
}
