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

            // Привязка BindingSource к DataGridView
            this.reviewsDataGridView.DataSource = this.reviewsBindingSource;
            // нахожу колонку Category ( индекс 2)
            DataGridViewComboBoxColumn comboCol = (DataGridViewComboBoxColumn)reviewsDataGridView.Columns[2];

            // Установка источник данных из таблицы Category
            comboCol.DataSource = this.myPracticeDataSet.Category;
            comboCol.DisplayMember = "Category"; // че видит человек
            comboCol.ValueMember = "Id";         // это в базе
            comboCol.ValueType = typeof(int); // в базе значение - число

           

        }



        private void reviewsDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //это все для того чтоб колонка под отзыв вниз растягивалась
            reviewsDataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            reviewsDataGridView.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }

        private void reviewsDataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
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
            string filter = "";

            // 1. Проверяем фильтр по категории
            if (comboBoxCategory.SelectedValue != null && comboBoxCategory.Text != "Все")
            {
                filter += $"CategoryId = {comboBoxCategory.SelectedValue}";
            }

            // 2. Проверяем фильтр по оценке
            if (comboBoxRating.SelectedItem != null && comboBoxRating.Text != "Все")
            {
                // Если фильтр по категории уже есть, добавляем "И" (AND)
                if (!string.IsNullOrEmpty(filter))
                {
                    filter += " AND ";
                }
                filter += $"Rating = {comboBoxRating.SelectedItem}";
            }

            // 3. Применяем фильтр
            if (!string.IsNullOrEmpty(filter))
            {
                reviewsBindingSource.Filter = filter;
            }
            else
            {
                reviewsBindingSource.RemoveFilter(); // Если ничего не выбрано — показываем все
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            ApplyFilter();
        }

        private void button1_Click(object sender, EventArgs e)
        {
          
            // Сбрасываем выбранные значения
            comboBoxCategory.SelectedIndex = -1; // Или 0, если "Все" стоит первым
            comboBoxRating.SelectedIndex = -1;

            // Убираем фильтр
            reviewsBindingSource.RemoveFilter();
        }

        private void comboBoxRating_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void UpdateAnalytics()
        {
            // 1. Берем все отзывы из уже загруженной таблицы (через BindingSource)
            var allReviews = this.myPracticeDataSet.Reviews.ToList();

            if (allReviews.Count == 0)
            {
                labelAllRating.Text = "Общая средняя оценка: нет данных (отзывов: 0)";
                labelCategory.Text = "";
                dataGridViewCritical.DataSource = null;
                return;
            }

            // --- БЛОК 1: Общая средняя оценка ---
            double overallAvg = allReviews.Average(r => r.Rating);
            labelAllRating.Text = $"Общая средняя оценка: {overallAvg:F2} из 5 (отзывов: {allReviews.Count})";

            // --- БЛОК 2: Средние оценки по категориям ---
            // Группируем отзывы по CategoryId и считаем среднее
            var categoryAverages = allReviews
                .GroupBy(r => r.CategoryId)
                .Select(g => new
                {
                    CategoryId = g.Key,
                    Average = g.Average(r => r.Rating)
                }).ToList();

            string catText = "";
            foreach (var item in categoryAverages)
            {
                // Находим название категории по её Id
                var catName = myPracticeDataSet.Category.FindById(item.CategoryId)?.Category ?? "Неизвестно";
                catText += $"{catName}: {item.Average:F2}\n";
            }
            labelCategory.Text = catText;

            // --- БЛОК 3: Критические отзывы (Оценка 1 или 2) ---
            // Фильтруем отзывы и создаем анонимный тип для привязки к DataGridView
            var criticalReviews = allReviews
                .Where(r => r.Rating <= 2)
                .Select(r => new
                {
                    Дата = r.Date.ToShortDateString(),
                    Автор = r.Author,
                    // Ищем название категории для этого отзыва
                    Категория = myPracticeDataSet.Category.FindById(r.CategoryId)?.Category ?? "Неизвестно",
                    Оценка = r.Rating,
                    Отзыв = r.Text
                })
                .ToList();

            dataGridViewCritical.DataSource = criticalReviews;

            dataGridViewCritical.DefaultCellStyle.BackColor = Color.White; // Сброс

            foreach (DataGridViewRow row in dataGridViewCritical.Rows)
            {
                // Если оценка 2 или 1 — красим строку
                if (row.Cells["Оценка"].Value != null && Convert.ToInt32(row.Cells["Оценка"].Value) <= 2)
                {
                    row.DefaultCellStyle.BackColor = Color.MistyRose; // Светло-розовый (как на фото)
                }
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Если выбрана вкладка "Аналитика" (индекс 1)
            if (tabControl1.SelectedIndex == 1)
            {
                UpdateAnalytics();
            }
        }
    }
}
