using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyPractice3
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void reviewsBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.reviewsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.myPracticeDataSet);

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "myPracticeDataSet.Category". При необходимости она может быть перемещена или удалена.
            this.categoryTableAdapter.Fill(this.myPracticeDataSet.Category);
          
            // TODO: данная строка кода позволяет загрузить данные в таблицу "myPracticeDataSet.Reviews". При необходимости она может быть перемещена или удалена.
            this.reviewsTableAdapter.Fill(this.myPracticeDataSet.Reviews);

            // Привязываем BindingSource к DataGridView
            this.reviewsDataGridView.DataSource = this.reviewsBindingSource;
            // Находим колонку "Категория" в DataGridView (индекс 2, как вы говорили ранее)
            DataGridViewComboBoxColumn comboCol = (DataGridViewComboBoxColumn)reviewsDataGridView.Columns[2];

            // Устанавливаем источник данных из таблицы Category
            comboCol.DataSource = this.myPracticeDataSet.Category;
            comboCol.DisplayMember = "Category"; // Пользователь видит название
            comboCol.ValueMember = "Id";         // В базе хранится Id
            comboCol.ValueType = typeof(int); // Указываем, что значения в базе — это числа

        }



        private void reviewsDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            reviewsDataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            reviewsDataGridView.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }

        private void reviewsDataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            if (e.ColumnIndex == 2) // Индекс вашего столбца "Категория"
            {
                e.ThrowException = false;
            }
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Application.OpenForms["Form1"].Show(); this.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
