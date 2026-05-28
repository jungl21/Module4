using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoTest
{
    public partial class UserForm : Form
    {
        public UserForm()
        {
            InitializeComponent();
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (LoginTextBox.Text == "" || PasswordTextBox.Text ==  "" || AdminRadioButton.Checked == UserRadioButton.Checked)
            {
                MessageBox.Show("Не все поля заполнены", "Ошибка полноценности!",
                                     MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var userDB = DemoTestEntities.GetContext().Users
                .FirstOrDefault(us => us.Login == LoginTextBox.Text);
            if (userDB != null)
            {
                MessageBox.Show("Пользователь под таким логином зарегистрирован!", 
                    "Ошибка регистрации!",
                                     MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var user = new Users()
            {
                Login = LoginTextBox.Text,
                Password = PasswordTextBox.Text,
                IsBlocked = false,
                Role_Id = AdminRadioButton.Checked == true ? 1 : 2
            };
            DemoTestEntities.GetContext().Users.Add(user);
            DemoTestEntities.GetContext().SaveChanges();
            this.Close();
        }

        private void PasswordTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void AdminRadioButton_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void UserRadioButton_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void LoginTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
