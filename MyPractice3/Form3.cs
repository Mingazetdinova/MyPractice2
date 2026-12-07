using MyPractice3.MyPracticeDataSetTableAdapters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyPractice3
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Application.OpenForms["Form1"].Show(); this.Close();
        }

        private void buttonSubmit_Click(object sender, EventArgs e)
        {
            // 1. Проверка на заполненность полей
            if (string.IsNullOrWhiteSpace(textBoxName.Text) ||
                string.IsNullOrWhiteSpace(textBoxText.Text))
            {
                MessageBox.Show("Заполните имя и текст отзыва!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Проверка оценки
            if (!int.TryParse(textBoxRating.Text, out int rating) || rating < 1 || rating > 5)
            {
                MessageBox.Show("Оценка должна быть числом от 1 до 5!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Получаем Id категории
            int categoryId = GetCategoryId(comboBoxCategory.Text);
            if (categoryId == -1)
            {
                MessageBox.Show("Выберите категорию из списка!", "Ошибка");
                return;
            }

            try
            {
                // 4. Создаем новую строку в DataSet (без SQL-запросов)
                var newRow = myPracticeDataSet.Reviews.NewReviewsRow();
                newRow.Author = textBoxName.Text;
                newRow.Date = dateTimePicker1.Value.Date;
                newRow.CategoryId = categoryId;
                newRow.Rating = rating;
                newRow.Text = textBoxText.Text;

                // 5. Добавляем строку и сохраняем в базу
                myPracticeDataSet.Reviews.Rows.Add(newRow);
                reviewsTableAdapter.Update(myPracticeDataSet.Reviews);

                MessageBox.Show("Отзыв успешно добавлен!");

                // 6. Очистка полей
                textBoxName.Clear();
                textBoxText.Clear();
                textBoxRating.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        // Вспомогательный метод: получает Id категории по её названию из базы
        private int GetCategoryId(string categoryName)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MyPractice3.Properties.Settings.MyPracticeConnectionString"].ConnectionString;
            string query = "SELECT Id FROM Category WHERE Category = @Category";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Category", categoryName.Trim()); // Убираем лишние пробелы
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
        }

        private void reviewsBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.reviewsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.myPracticeDataSet);

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "myPracticeDataSet.Reviews". При необходимости она может быть перемещена или удалена.
            this.reviewsTableAdapter.Fill(this.myPracticeDataSet.Reviews);

        }
    }
}
    

