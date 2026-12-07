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

        }



        private void reviewsDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //это все для того чтоб колонка под отзыв вниз растягивалась
            reviewsDataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            reviewsDataGridView.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }

        private void reviewsDataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            //ошибку проробатываю
            if (e.ColumnIndex == 2) // индекс столбца Категория
            {
                e.ThrowException = false;
            }
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Application.OpenForms["Form1"].Show(); this.Close();
        }

        private void ApplyFilter()
        {
            var filters = new List<string>(); //открыаем пустой лист

            //если не ноль и не Все то фильтруем по КатегориId
            if (comboBoxCategory.SelectedValue != null && comboBoxCategory.Text != "Все")
                filters.Add($"CategoryId = {comboBoxCategory.SelectedValue}");

            if (comboBoxRating.SelectedItem != null && comboBoxRating.Text != "Все")
                filters.Add($"Rating = {comboBoxRating.SelectedItem}");

            // Если фильтров нет — убираем, если есть — объединяем через AND
            reviewsBindingSource.Filter = filters.Count > 0 ? string.Join(" AND ", filters) : null;
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            ApplyFilter();
        }

        private void button1_Click(object sender, EventArgs e)
        {
          
            // все сбрасывается
            comboBoxCategory.SelectedIndex = 0; // Или 0, если "Все" стоит первым
            comboBoxRating.SelectedIndex = 0;

            // убираются фильтры
            reviewsBindingSource.RemoveFilter();
        }

        private void comboBoxRating_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void UpdateAnalytics()
        {
            var allReviews = this.myPracticeDataSet.Reviews.ToList();
            if (allReviews.Count == 0) return;

            // 1. Общая средняя
            labelAllRating.Text = $"Общая средняя оценка: {allReviews.Average(r => r.Rating):F2} из 5 (отзывов: {allReviews.Count})";

            // 2. Средние по категориям (одной строкой)
            labelCategory.Text = string.Join("\n", allReviews
                .GroupBy(r => r.CategoryId)
                .Select(g => $"{myPracticeDataSet.Category.FindById(g.Key)?.Category}: {g.Average(r => r.Rating):F2}"));

            // 3. Критические отзывы (DataGridView сам покрасит строки через событие)
            dataGridViewCritical.DataSource = allReviews
                .Where(r => r.Rating <= 2)
                .Select(r => new {
                    Дата = r.Date.ToShortDateString(),
                    Автор = r.Author,
                    Категория = myPracticeDataSet.Category.FindById(r.CategoryId)?.Category,
                    Оценка = r.Rating,
                    Отзыв = r.Text
                }).ToList();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Если выбрана вкладка "Аналитика" (индекс 1)
            if (tabControl1.SelectedIndex == 1)
            {
                UpdateAnalytics();
            }
        }

        private void dataGridViewCritical_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == dataGridViewCritical.Columns["Оценка"].Index && e.Value != null)
            {
                if (Convert.ToInt32(e.Value) <= 2)
                    e.CellStyle.BackColor = Color.MistyRose;
            }
        }
    }
}
