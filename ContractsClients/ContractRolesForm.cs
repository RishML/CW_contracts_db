namespace ContractsClients;

public partial class ContractRolesForm : Form
{
    private readonly InMemoryContractRolesRepository _repository = new();
    private readonly BindingSource _bindingSource = new();
    private List<ContractRoleRecord> _roles = new();
    private int? _selectedRoleId;

    public ContractRolesForm()
    {
        InitializeComponent();
        ConfigureGrid();
        ConfigureFilters();
        LoadRoles();
    }

    private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilters();
    private void cmbSearchField_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();
    private void cmbFilterField_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();
    private void cmbFilterValue_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();
    private void cmbSort_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();

    private void btnClearFilters_Click(object sender, EventArgs e)
    {
        txtSearch.Clear();
        cmbSearchField.SelectedIndex = 0;
        cmbFilterField.SelectedIndex = 0;
        cmbSort.SelectedIndex = 0;
        ApplyFilters();
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        using EditContractRoleForm editForm = new();
        if (editForm.ShowDialog(this) != DialogResult.OK || editForm.ContractRole is null) return;
        int newId = _repository.Add(editForm.ContractRole);
        LoadRoles(newId);
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        ContractRoleRecord? role = GetSelectedRole();
        if (role is null)
        {
            MessageBox.Show("Сначала выберите роль договора в таблице.", "Изменение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using EditContractRoleForm editForm = new(role);
        if (editForm.ShowDialog(this) != DialogResult.OK || editForm.ContractRole is null) return;
        _repository.Update(editForm.ContractRole);
        LoadRoles(editForm.ContractRole.ContractRoleId);
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        ContractRoleRecord? role = GetSelectedRole();
        if (role is null)
        {
            MessageBox.Show("Сначала выберите роль договора для удаления.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show($"Удалить роль \"{role.Name}\"?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        _repository.Delete(role.ContractRoleId);
        LoadRoles();
    }

    private void btnRefresh_Click(object sender, EventArgs e) => LoadRoles(_selectedRoleId);
    private void btnFirst_Click(object sender, EventArgs e) => MoveSelection(0);
    private void btnLast_Click(object sender, EventArgs e) => MoveSelection(dataGridContractRoles.Rows.Count - 1);

    private void btnPrevious_Click(object sender, EventArgs e)
    {
        int currentIndex = dataGridContractRoles.CurrentCell?.RowIndex ?? 0;
        MoveSelection(currentIndex - 1);
    }

    private void btnNext_Click(object sender, EventArgs e)
    {
        int currentIndex = dataGridContractRoles.CurrentCell?.RowIndex ?? -1;
        MoveSelection(currentIndex + 1);
    }

    private void dataGridContractRoles_SelectionChanged(object sender, EventArgs e)
    {
        if (GetSelectedRole() is { } role)
        {
            _selectedRoleId = role.ContractRoleId;
        }
        UpdateStatus();
    }

    private void ConfigureGrid()
    {
        dataGridContractRoles.AutoGenerateColumns = false;
        dataGridContractRoles.AllowUserToAddRows = false;
        dataGridContractRoles.AllowUserToDeleteRows = false;
        dataGridContractRoles.AllowUserToResizeRows = false;
        dataGridContractRoles.MultiSelect = false;
        dataGridContractRoles.ReadOnly = true;
        dataGridContractRoles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridContractRoles.RowHeadersVisible = false;
        dataGridContractRoles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridContractRoles.DataSource = _bindingSource;
        dataGridContractRoles.Columns.Clear();
        dataGridContractRoles.Columns.AddRange(
            CreateTextColumn(nameof(ContractRoleRecord.ContractRoleId), "Код", 70),
            CreateTextColumn(nameof(ContractRoleRecord.Name), "Роль договора", 180),
            CreateTextColumn(nameof(ContractRoleRecord.Description), "Описание", 320));
    }

    private void ConfigureFilters()
    {
        cmbSearchField.Items.AddRange(new object[] { "Все поля", "Роль договора", "Описание" });
        cmbFilterField.Items.AddRange(new object[] { "Без фильтра" });
        cmbSort.Items.AddRange(new object[] { "Роль договора (А-Я)", "Роль договора (Я-А)", "Код" });
        cmbSearchField.SelectedIndex = 0;
        cmbFilterField.SelectedIndex = 0;
        cmbSort.SelectedIndex = 0;
    }

    private void LoadRoles(int? preferredRoleId = null)
    {
        _roles = _repository.GetAll();
        ApplyFilters(preferredRoleId);
    }

    private void ApplyFilters(int? preferredRoleId = null)
    {
        IEnumerable<ContractRoleRecord> query = _roles;
        string searchText = txtSearch.Text.Trim();
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            string lower = searchText.ToLowerInvariant();
            query = query.Where(x => x.SearchBlob.Contains(lower, StringComparison.CurrentCultureIgnoreCase));
        }

        query = (cmbSort.SelectedItem?.ToString()) switch
        {
            "Роль договора (Я-А)" => query.OrderByDescending(x => x.Name),
            "Код" => query.OrderBy(x => x.ContractRoleId),
            _ => query.OrderBy(x => x.Name)
        };

        _bindingSource.DataSource = query.ToList();
        SelectPreferredRow(preferredRoleId ?? _selectedRoleId);
        UpdateStatus();
    }

    private void SelectPreferredRow(int? preferredRoleId)
    {
        if (dataGridContractRoles.Rows.Count == 0) return;
        int rowIndex = 0;
        if (preferredRoleId.HasValue)
        {
            for (int i = 0; i < dataGridContractRoles.Rows.Count; i++)
            {
                if (dataGridContractRoles.Rows[i].DataBoundItem is ContractRoleRecord role && role.ContractRoleId == preferredRoleId.Value)
                {
                    rowIndex = i;
                    break;
                }
            }
        }
        MoveSelection(rowIndex);
    }

    private void MoveSelection(int targetIndex)
    {
        if (dataGridContractRoles.Rows.Count == 0) return;
        int safeIndex = Math.Max(0, Math.Min(targetIndex, dataGridContractRoles.Rows.Count - 1));
        dataGridContractRoles.ClearSelection();
        dataGridContractRoles.Rows[safeIndex].Selected = true;
        dataGridContractRoles.CurrentCell = dataGridContractRoles.Rows[safeIndex].Cells[0];
    }

    private ContractRoleRecord? GetSelectedRole() => dataGridContractRoles.CurrentRow?.DataBoundItem as ContractRoleRecord;

    private void UpdateStatus()
    {
        int total = _roles.Count;
        int visible = _bindingSource.Count;
        ContractRoleRecord? selected = GetSelectedRole();
        lblSummary.Text = selected is null
            ? $"Показано записей: {visible} из {total}"
            : $"Показано записей: {visible} из {total}. Выбрана роль \"{selected.Name}\"";
    }

    private static DataGridViewTextBoxColumn CreateTextColumn(string propertyName, string header, int minWidth)
    {
        return new DataGridViewTextBoxColumn { DataPropertyName = propertyName, HeaderText = header, MinimumWidth = minWidth };
    }
}
