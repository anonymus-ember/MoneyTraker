using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace MoneyTracker
{
    public partial class MainForm : Form
    {
        private List<Transaction> _currentList;

        public MainForm()
        {
            InitializeComponent();
            InitializeDataGridViewColumns();
            Storage.Load();
            RefreshData();
        }

        private void InitializeDataGridViewColumns()
        {
            dgvTransactions.AutoGenerateColumns = false;
            dgvTransactions.Columns.Clear();

            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.Name = "colId";
            colId.HeaderText = "ID";
            colId.Width = 50;
            colId.ReadOnly = true;
            dgvTransactions.Columns.Add(colId);

            DataGridViewTextBoxColumn colDate = new DataGridViewTextBoxColumn();
            colDate.Name = "colDate";
            colDate.HeaderText = "Дата";
            colDate.Width = 100;
            colDate.ReadOnly = true;
            dgvTransactions.Columns.Add(colDate);

            DataGridViewTextBoxColumn colType = new DataGridViewTextBoxColumn();
            colType.Name = "colType";
            colType.HeaderText = "Тип";
            colType.Width = 80;
            colType.ReadOnly = true;
            dgvTransactions.Columns.Add(colType);

            DataGridViewTextBoxColumn colCategory = new DataGridViewTextBoxColumn();
            colCategory.Name = "colCategory";
            colCategory.HeaderText = "Категория";
            colCategory.Width = 120;
            colCategory.ReadOnly = true;
            dgvTransactions.Columns.Add(colCategory);

            DataGridViewTextBoxColumn colAmount = new DataGridViewTextBoxColumn();
            colAmount.Name = "colAmount";
            colAmount.HeaderText = "Сумма";
            colAmount.Width = 100;
            colAmount.DefaultCellStyle.Format = "N2";
            colAmount.ReadOnly = true;
            dgvTransactions.Columns.Add(colAmount);

            DataGridViewTextBoxColumn colNote = new DataGridViewTextBoxColumn();
            colNote.Name = "colNote";
            colNote.HeaderText = "Примечание";
            colNote.Width = 200;
            colNote.ReadOnly = true;
            dgvTransactions.Columns.Add(colNote);
        }

        private void RefreshData()
        {
            var all = Storage.GetAllTransactions();
            if (dateTimePickerFrom.Checked && dateTimePickerTo.Checked)
            {
                DateTime from = dateTimePickerFrom.Value.Date;
                DateTime to = dateTimePickerTo.Value.Date.AddDays(1);
                _currentList = all.Where(t => t.Date >= from && t.Date < to).ToList();
            }
            else
            {
                _currentList = all;
            }

            decimal displayedIncome = _currentList.Where(t => t.Type == "Доход").Sum(t => t.Amount);
            decimal displayedExpense = _currentList.Where(t => t.Type == "Расход").Sum(t => t.Amount);

            lblIncome.Text = displayedIncome.ToString("0.00 ₽");
            lblExpense.Text = displayedExpense.ToString("0.00 ₽");

            decimal totalBalance = Storage.GetBalance();
            lblBalance.Text = totalBalance.ToString("0.00 ₽");
            if (totalBalance >= 0) lblBalance.ForeColor = System.Drawing.Color.Green;
            else lblBalance.ForeColor = System.Drawing.Color.Red;

            dgvTransactions.Rows.Clear();
            foreach (var t in _currentList)
            {
                dgvTransactions.Rows.Add(t.Id, t.Date.ToShortDateString(), t.Type, t.Category, t.Amount.ToString("0.00"), t.Note);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new TransactionForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    Storage.AddTransaction(form.CurrentTransaction);
                    RefreshData();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvTransactions.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvTransactions.SelectedRows[0].Cells["colId"].Value);
            var trans = Storage.GetAllTransactions().FirstOrDefault(t => t.Id == id);
            if (trans == null) return;

            using (var form = new TransactionForm(trans))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    Storage.UpdateTransaction(form.CurrentTransaction);
                    RefreshData();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTransactions.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvTransactions.SelectedRows[0].Cells["colId"].Value);
            if (MessageBox.Show("Удалить транзакцию?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Storage.DeleteTransaction(id);
                RefreshData();
            }
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            dateTimePickerFrom.Checked = false;
            dateTimePickerTo.Checked = false;
            RefreshData();
        }
    }
}
