namespace ContractsClients
{
    partial class Form1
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
            menuStrip1 = new MenuStrip();
            menuTables = new ToolStripMenuItem();
            menuContracts = new ToolStripMenuItem();
            menuOrganizations = new ToolStripMenuItem();
            menuContractTypes = new ToolStripMenuItem();
            menuContractRoles = new ToolStripMenuItem();
            menuExecutionStages = new ToolStripMenuItem();
            menuVatRates = new ToolStripMenuItem();
            menuPayments = new ToolStripMenuItem();
            menuPaymentTypes = new ToolStripMenuItem();
            menuReports = new ToolStripMenuItem();
            menuReport1 = new ToolStripMenuItem();
            menuReport2 = new ToolStripMenuItem();
            menuReport3 = new ToolStripMenuItem();
            pnlHero = new Panel();
            btnOpenContracts = new Button();
            lblTitle = new Label();
            menuStrip1.SuspendLayout();
            pnlHero.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuTables, menuReports });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(884, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuTables
            // 
            menuTables.DropDownItems.AddRange(new ToolStripItem[]
            {
                menuContracts,
                menuOrganizations,
                menuContractTypes,
                menuContractRoles,
                menuExecutionStages,
                menuVatRates,
                menuPayments,
                menuPaymentTypes
            });
            menuTables.Name = "menuTables";
            menuTables.Size = new Size(85, 24);
            menuTables.Text = "Таблицы";
            // 
            // menuContracts
            // 
            menuContracts.Name = "menuContracts";
            menuContracts.Size = new Size(245, 26);
            menuContracts.Text = "Договоры";
            menuContracts.Click += menuContracts_Click;
            // 
            // menuOrganizations
            // 
            menuOrganizations.Name = "menuOrganizations";
            menuOrganizations.Size = new Size(245, 26);
            menuOrganizations.Text = "Организации";
            menuOrganizations.Click += menuOrganizations_Click;
            // 
            // menuContractTypes
            // 
            menuContractTypes.Name = "menuContractTypes";
            menuContractTypes.Size = new Size(245, 26);
            menuContractTypes.Text = "Типы договоров";
            menuContractTypes.Click += menuContractTypes_Click;
            // 
            // menuContractRoles
            // 
            menuContractRoles.Name = "menuContractRoles";
            menuContractRoles.Size = new Size(245, 26);
            menuContractRoles.Text = "Роли договора";
            menuContractRoles.Click += menuContractRoles_Click;
            // 
            // menuExecutionStages
            // 
            menuExecutionStages.Name = "menuExecutionStages";
            menuExecutionStages.Size = new Size(245, 26);
            menuExecutionStages.Text = "Стадии исполнения";
            menuExecutionStages.Click += menuExecutionStages_Click;
            // 
            // menuVatRates
            // 
            menuVatRates.Name = "menuVatRates";
            menuVatRates.Size = new Size(245, 26);
            menuVatRates.Text = "Ставки НДС";
            menuVatRates.Click += menuVatRates_Click;
            // 
            // menuPayments
            // 
            menuPayments.Name = "menuPayments";
            menuPayments.Size = new Size(245, 26);
            menuPayments.Text = "Оплата";
            menuPayments.Click += menuPayments_Click;
            // 
            // menuPaymentTypes
            // 
            menuPaymentTypes.Name = "menuPaymentTypes";
            menuPaymentTypes.Size = new Size(245, 26);
            menuPaymentTypes.Text = "Виды оплат";
            menuPaymentTypes.Click += menuPaymentTypes_Click;
            // 
            // menuReports
            // 
            menuReports.DropDownItems.AddRange(new ToolStripItem[] { menuReport1, menuReport2, menuReport3 });
            menuReports.Name = "menuReports";
            menuReports.Size = new Size(73, 24);
            menuReports.Text = "Отчеты";
            // 
            // menuReport1
            // 
            menuReport1.Name = "menuReport1";
            menuReport1.Size = new Size(320, 26);
            menuReport1.Text = "Отчет 1. Сведения по договорам";
            menuReport1.Click += menuReport1_Click;
            // 
            // menuReport2
            // 
            menuReport2.Name = "menuReport2";
            menuReport2.Size = new Size(320, 26);
            menuReport2.Text = "Отчет 2. График исполнения";
            menuReport2.Click += menuReport2_Click;
            // 
            // menuReport3
            // 
            menuReport3.Name = "menuReport3";
            menuReport3.Size = new Size(320, 26);
            menuReport3.Text = "Отчет 3. Сводка по стадиям";
            menuReport3.Click += menuReport3_Click;
            // 
            // pnlHero
            // 
            pnlHero.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlHero.BackColor = Color.WhiteSmoke;
            pnlHero.BorderStyle = BorderStyle.FixedSingle;
            pnlHero.Controls.Add(btnOpenContracts);
            pnlHero.Controls.Add(lblTitle);
            pnlHero.Location = new Point(24, 47);
            pnlHero.Name = "pnlHero";
            pnlHero.Size = new Size(836, 397);
            pnlHero.TabIndex = 1;
            // 
            // btnOpenContracts
            // 
            btnOpenContracts.BackColor = Color.SteelBlue;
            btnOpenContracts.FlatAppearance.BorderSize = 0;
            btnOpenContracts.FlatStyle = FlatStyle.Flat;
            btnOpenContracts.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnOpenContracts.ForeColor = Color.White;
            btnOpenContracts.Location = new Point(31, 111);
            btnOpenContracts.Name = "btnOpenContracts";
            btnOpenContracts.Size = new Size(224, 44);
            btnOpenContracts.TabIndex = 1;
            btnOpenContracts.Text = "Открыть договоры";
            btnOpenContracts.UseVisualStyleBackColor = false;
            btnOpenContracts.Click += btnOpenContracts_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.Location = new Point(31, 31);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(446, 46);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Автоматизация договоров";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 474);
            Controls.Add(pnlHero);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Клиент договорной системы";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            pnlHero.ResumeLayout(false);
            pnlHero.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuTables;
        private ToolStripMenuItem menuContracts;
        private ToolStripMenuItem menuOrganizations;
        private ToolStripMenuItem menuContractTypes;
        private ToolStripMenuItem menuContractRoles;
        private ToolStripMenuItem menuExecutionStages;
        private ToolStripMenuItem menuVatRates;
        private ToolStripMenuItem menuPayments;
        private ToolStripMenuItem menuPaymentTypes;
        private ToolStripMenuItem menuReports;
        private ToolStripMenuItem menuReport1;
        private ToolStripMenuItem menuReport2;
        private ToolStripMenuItem menuReport3;
        private Panel pnlHero;
        private Label lblTitle;
        private Button btnOpenContracts;
    }
}
