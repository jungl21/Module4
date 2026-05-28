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
    public partial class Auth : Form
    {
        public Auth()
        {
            InitializeComponent();
        }
        bool CaptchaFlag = false; 
        private void RefreshButton_Click(object sender, EventArgs e)
        {
            CaptchaFlag = !CaptchaFlag;
            var picture = LeftTPictureBox.Image;
            LeftTPictureBox.Image = RightTPictureBox.Image;
            RightTPictureBox.Image = picture;

            picture = LeftBPictureBox.Image;
            LeftBPictureBox.Image = RightBPictureBox.Image;
            RightBPictureBox.Image = picture;
        }

        string LoginUser = "";
        int ValueError = 0;
        private void LoginButton_Click(object sender, EventArgs e)
        {
            if (LoginTextBox.Text == "" || PasswordTextBox.Text == "")
            {
                MessageBox.Show("Не все поля заполнены", "Ошибка полноценности!",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var user = DemoTestEntities.GetContext().Users
                .FirstOrDefault(us => us.Login == LoginTextBox.Text);
            if (user == null)
            {
                MessageBox.Show("Вы ввели неверный логин или пароль. Пожалуйста, проверьте ещё раз введеные данные", "Ошибка авторизации!",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (user.IsBlocked == true)
            {
                MessageBox.Show("Вы заблокированы. Обратитесь к администратору", "Ошибка авторизации",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (user.Login == LoginUser && ValueError >= 3)
            {
                user.IsBlocked = true;
                DemoTestEntities.GetContext().SaveChanges();
                MessageBox.Show("Вы заблокированы. Обратитесь к администратору", "Ошибка авторизации",
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (user.Login != LoginUser)
            {
                LoginUser = user.Login;
                ValueError = 0;
            }


            if (CaptchaFlag == false)
            {
                ValueError++;
                MessageBox.Show("Капча собрана неправильно!", "Ошибка сбора!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if(user.Password != PasswordTextBox.Text)
            {
                ValueError++;
                MessageBox.Show("Вы ввели неверный логин или пароль. Пожалуйста, проверьте ещё раз введеные данные", "Ошибка авторизации!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if(user.Role_Id == 1)
            {
                MessageBox.Show("Вы успешно авторизовались", "Успешная авторизация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Admin admin = new Admin();
                admin.ShowDialog();
                return;

            }
            if(user.Role_Id == 2)
            {
                MessageBox.Show("Вы успешно авторизовались", "Успешная авторизация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }
    }
}
