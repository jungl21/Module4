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
    public partial class Edit : Form
    {
        Users users;
        public Edit(Users users)
        {
            InitializeComponent();
            this.users = users;
            LoginTextBox.Text = users.Login;
            PasswordTextBox.Text = users.Password;
            if(users.Role_Id == 1)
            {
                AdminRadioButton.Checked = true;
            }
            else
            {
                UserRadioButton.Checked = true;
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (LoginTextBox.Text == "" || PasswordTextBox.Text == "" || AdminRadioButton.Checked == UserRadioButton.Checked)
            {
                MessageBox.Show("Не все поля заполнены", "Ошибка полноценности!",
                                     MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            users.Login = LoginTextBox.Text;
            users.Password = PasswordTextBox.Text;
            users.IsBlocked = false;
            users.Role_Id = AdminRadioButton.Checked == true ? 1 : 2;

            DemoTestEntities.GetContext().SaveChanges();
            this.Close();
        }
    }
}
