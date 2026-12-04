using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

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
            // 1. Проверяем, что поля заполнены
            if (string.IsNullOrWhiteSpace(textBoxName.Text) ||
                string.IsNullOrWhiteSpace(textBoxText.Text))
            {
                MessageBox.Show("Заполните имя и текст отзыва!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Проверяем, что оценка — это число от 1 до 5
            int rating;
            if (!int.TryParse(textBoxRating.Text, out rating) || rating < 1 || rating > 5)
            {
                MessageBox.Show("Оценка должна быть числом от 1 до 5!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Получаем Id категории (в вашей базе CategoryId, а в ComboBox — текст)
            // Нам нужно найти Id в таблице Category по выбранному тексту
            int categoryId = GetCategoryId(comboBoxCategory.SelectedItem.ToString());

            if (categoryId == -1)
            {
                MessageBox.Show("Не удалось определить категорию.", "Ошибка");
                return;
            }

            // 4. Подключение к базе и запись
            string connectionString = ConfigurationManager.ConnectionStrings["MyPractice3.Properties.Settings.MyPracticeConnectionString"].ConnectionString;
            string query = "INSERT INTO Reviews (Author, Date, CategoryId, Rating, Text) VALUES (@Author, @Date, @CategoryId, @Rating, @Text)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Author", textBoxName.Text);
                    command.Parameters.AddWithValue("@Date", dateTimePicker1.Value.Date);
                    command.Parameters.AddWithValue("@CategoryId", categoryId);
                    command.Parameters.AddWithValue("@Rating", rating);
                    command.Parameters.AddWithValue("@Text", textBoxText.Text);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();
                        MessageBox.Show("Отзыв успешно добавлен!");

                        // Очищаем поля после отправки
                        textBoxName.Clear();
                        textBoxText.Clear();
                        textBoxRating.Clear();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при сохранении: " + ex.Message);
                    }
                }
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
    }
}
    

