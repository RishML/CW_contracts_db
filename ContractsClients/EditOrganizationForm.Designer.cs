namespace ContractsClients
{
    partial class EditOrganizationForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            lblName = new Label();
            txtName = new TextBox();
            lblInn = new Label();
            txtInn = new TextBox();
            lblKpp = new Label();
            txtKpp = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblFax = new Label();
            txtFax = new TextBox();
            lblBank = new Label();
            txtBank = new TextBox();
            lblSettlementAccount = new Label();
            txtSettlementAccount = new TextBox();
            lblCorrespondentAccount = new Label();
            txtCorrespondentAccount = new TextBox();
            lblBic = new Label();
            txtBic = new TextBox();
            lblOkpo = new Label();
            txtOkpo = new TextBox();
            lblOkonkh = new Label();
            txtOkonkh = new TextBox();
            pnlButtons = new FlowLayoutPanel();
            btnSave = new Button();
            btnCancel = new Button();
            tableLayoutPanel1.SuspendLayout();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(lblName, 0, 0);
            tableLayoutPanel1.Controls.Add(txtName, 1, 0);
            tableLayoutPanel1.Controls.Add(lblInn, 0, 1);
            tableLayoutPanel1.Controls.Add(txtInn, 1, 1);
            tableLayoutPanel1.Controls.Add(lblKpp, 0, 2);
            tableLayoutPanel1.Controls.Add(txtKpp, 1, 2);
            tableLayoutPanel1.Controls.Add(lblAddress, 0, 3);
            tableLayoutPanel1.Controls.Add(txtAddress, 1, 3);
            tableLayoutPanel1.Controls.Add(lblPhone, 0, 4);
            tableLayoutPanel1.Controls.Add(txtPhone, 1, 4);
            tableLayoutPanel1.Controls.Add(lblFax, 0, 5);
            tableLayoutPanel1.Controls.Add(txtFax, 1, 5);
            tableLayoutPanel1.Controls.Add(lblBank, 0, 6);
            tableLayoutPanel1.Controls.Add(txtBank, 1, 6);
            tableLayoutPanel1.Controls.Add(lblSettlementAccount, 0, 7);
            tableLayoutPanel1.Controls.Add(txtSettlementAccount, 1, 7);
            tableLayoutPanel1.Controls.Add(lblCorrespondentAccount, 0, 8);
            tableLayoutPanel1.Controls.Add(txtCorrespondentAccount, 1, 8);
            tableLayoutPanel1.Controls.Add(lblBic, 0, 9);
            tableLayoutPanel1.Controls.Add(txtBic, 1, 9);
            tableLayoutPanel1.Controls.Add(lblOkpo, 0, 10);
            tableLayoutPanel1.Controls.Add(txtOkpo, 1, 10);
            tableLayoutPanel1.Controls.Add(lblOkonkh, 0, 11);
            tableLayoutPanel1.Controls.Add(txtOkonkh, 1, 11);
            tableLayoutPanel1.Controls.Add(pnlButtons, 1, 12);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Padding = new Padding(16);
            tableLayoutPanel1.RowCount = 13;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tableLayoutPanel1.Size = new Size(754, 618);
            tableLayoutPanel1.TabIndex = 0;
            lblName.Anchor = AnchorStyles.Left;
            lblName.AutoSize = true;
            lblName.Text = "Наименование";
            txtName.Location = new Point(209, 24);
            txtName.Size = new Size(420, 27);
            lblInn.Anchor = AnchorStyles.Left;
            lblInn.AutoSize = true;
            lblInn.Text = "ИНН";
            txtInn.Location = new Point(209, 64);
            txtInn.Size = new Size(220, 27);
            lblKpp.Anchor = AnchorStyles.Left;
            lblKpp.AutoSize = true;
            lblKpp.Text = "КПП";
            txtKpp.Location = new Point(209, 104);
            txtKpp.Size = new Size(220, 27);
            lblAddress.Anchor = AnchorStyles.Left;
            lblAddress.AutoSize = true;
            lblAddress.Text = "Адрес";
            txtAddress.Location = new Point(209, 144);
            txtAddress.Multiline = true;
            txtAddress.Size = new Size(500, 46);
            lblPhone.Anchor = AnchorStyles.Left;
            lblPhone.AutoSize = true;
            lblPhone.Text = "Телефон";
            txtPhone.Location = new Point(209, 202);
            txtPhone.Size = new Size(220, 27);
            lblFax.Anchor = AnchorStyles.Left;
            lblFax.AutoSize = true;
            lblFax.Text = "Факс";
            txtFax.Location = new Point(209, 242);
            txtFax.Size = new Size(220, 27);
            lblBank.Anchor = AnchorStyles.Left;
            lblBank.AutoSize = true;
            lblBank.Text = "Банк";
            txtBank.Location = new Point(209, 282);
            txtBank.Size = new Size(420, 27);
            lblSettlementAccount.Anchor = AnchorStyles.Left;
            lblSettlementAccount.AutoSize = true;
            lblSettlementAccount.Text = "Расчетный счет";
            txtSettlementAccount.Location = new Point(209, 322);
            txtSettlementAccount.Size = new Size(300, 27);
            lblCorrespondentAccount.Anchor = AnchorStyles.Left;
            lblCorrespondentAccount.AutoSize = true;
            lblCorrespondentAccount.Text = "Корреспондентский счет";
            txtCorrespondentAccount.Location = new Point(209, 362);
            txtCorrespondentAccount.Size = new Size(300, 27);
            lblBic.Anchor = AnchorStyles.Left;
            lblBic.AutoSize = true;
            lblBic.Text = "БИК";
            txtBic.Location = new Point(209, 402);
            txtBic.Size = new Size(220, 27);
            lblOkpo.Anchor = AnchorStyles.Left;
            lblOkpo.AutoSize = true;
            lblOkpo.Text = "ОКПО";
            txtOkpo.Location = new Point(209, 442);
            txtOkpo.Size = new Size(220, 27);
            lblOkonkh.Anchor = AnchorStyles.Left;
            lblOkonkh.AutoSize = true;
            lblOkonkh.Text = "ОКОНХ";
            txtOkonkh.Location = new Point(209, 482);
            txtOkonkh.Size = new Size(220, 27);
            pnlButtons.Anchor = AnchorStyles.Right;
            pnlButtons.AutoSize = true;
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.FlowDirection = FlowDirection.LeftToRight;
            pnlButtons.Size = new Size(196, 37);
            btnSave.Size = new Size(92, 31);
            btnSave.Text = "Сохранить";
            btnSave.Click += btnSave_Click;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Size = new Size(92, 31);
            btnCancel.Text = "Отмена";
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(754, 618);
            Controls.Add(tableLayoutPanel1);
            MinimumSize = new Size(770, 665);
            Name = "EditOrganizationForm";
            Text = "Редактирование организации";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label lblName;
        private TextBox txtName;
        private Label lblInn;
        private TextBox txtInn;
        private Label lblKpp;
        private TextBox txtKpp;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblFax;
        private TextBox txtFax;
        private Label lblBank;
        private TextBox txtBank;
        private Label lblSettlementAccount;
        private TextBox txtSettlementAccount;
        private Label lblCorrespondentAccount;
        private TextBox txtCorrespondentAccount;
        private Label lblBic;
        private TextBox txtBic;
        private Label lblOkpo;
        private TextBox txtOkpo;
        private Label lblOkonkh;
        private TextBox txtOkonkh;
        private FlowLayoutPanel pnlButtons;
        private Button btnSave;
        private Button btnCancel;
    }
}
