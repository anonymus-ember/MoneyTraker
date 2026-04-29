using System;
using System.Windows.Forms;

namespace MoneyTracker
{
    public partial class TransactionForm : Form
    {
        public Transaction CurrentTransaction { get; private set; }

        public TransactionForm()
        {
            InitializeComponent();
            CurrentTransaction = new Transaction { Date = DateTime.Today };
            cmbType.SelectedIndex = 0;
            LoadCategories();
        }

        public TransactionForm(Transaction transaction)
        {
            InitializeComponent();
            CurrentTransaction = transaction.Clone();
            LoadDataToForm();
            cmbType.SelectedItem = CurrentTransaction.Type;
            LoadCategories();
        }

        private void LoadDataToForm()
        {
            dtpDate.Value = CurrentTransaction.Date;
            cmbType.SelectedItem = CurrentTransaction.Type;
            cmbCategory.Text = CurrentTransaction.Category;
            txtAmount.Text = CurrentTransaction.Amount.ToString();
            txtNote.Text = CurrentTransaction.Note;
        }

        private void LoadCategories()
        {
            cmbCategory.Items.Clear();
            if (cmbType.SelectedItem?.ToString() == "Доход")
            {
                cmbCategory.Items.AddRange(new[] { "Зарплата", "Фриланс", "Подарок", "Проценты", "Прочее" });
            }
            else
            {
                cmbCategory.Items.AddRange(new[] { "Еда", "Транспорт", "Кафе", "Развлечения", "Коммунальные", "Здоровье", "Одежда", "Прочее" });
            }
            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;
        }

        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Введите корректную сумму (больше 0).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CurrentTransaction.Date = dtpDate.Value;
            CurrentTransaction.Type = cmbType.SelectedItem.ToString();
            CurrentTransaction.Category = cmbCategory.Text;
            CurrentTransaction.Amount = amount;
            CurrentTransaction.Note = txtNote.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }

    public static class TransactionExtensions
    {
        public static Transaction Clone(this Transaction t)
        {
            return new Transaction
            {
                Id = t.Id,
                Date = t.Date,
                Amount = t.Amount,
                Type = t.Type,
                Category = t.Category,
                Note = t.Note
            };
        }
    }
}
