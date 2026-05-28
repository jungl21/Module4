using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DemoTest
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
            RefreshUserList();
        }

        private void RefreshUserList()
        {
            UserListBox.Items.Clear();
            UserListBox.Items.AddRange(DemoTestEntities.GetContext().Users.ToArray());
        }

        private void AddUserButton_Click(object sender, EventArgs e)
        {
            UserForm userForm = new UserForm();
            userForm.ShowDialog();
            RefreshUserList();
        }

        private void EditUserButton_Click(object sender, EventArgs e)
        {
            Edit Edit = new Edit(UserListBox.SelectedItem as Users);
            Edit.ShowDialog();
            RefreshUserList();
        }

        private void UserListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ChangeStatusUserButton_Click(object sender, EventArgs e)
        {
            if (UserListBox.SelectedItem != null )
            {
                var user = UserListBox.SelectedItem as Users;
                user.IsBlocked = !user.IsBlocked;
                DemoTestEntities.GetContext().SaveChanges();
                RefreshUserList();
            }
            
        }

        private void DeleteUserButton_Click(object sender, EventArgs e)
        {
            if (UserListBox.SelectedItem != null)
            {
                var user = UserListBox.SelectedItem as Users;
                DemoTestEntities.GetContext().Users.Remove(user);
                DemoTestEntities.GetContext().SaveChanges();
                RefreshUserList();
            }

        }
    }
}
