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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonAdmin_Click(object sender, EventArgs e)
        {
            if (textBoxParol.Text == "123")
            {
                // Пароль верный 
                Form2 adminForm = new Form2();
                adminForm.Show(); // Показываем админку
                this.Hide();      // эту закрываем
            }
            else
            {
                // Пароль неверный и ты ошибся
                MessageBox.Show("Неверный пароль администратора!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // чистка
                textBoxParol.Clear();
            }
        }

        private void buttonUser_Click(object sender, EventArgs e)
        {
            Form3 reviewForm = new Form3();
            reviewForm.Show();
            this.Hide();
        }
    }
}
