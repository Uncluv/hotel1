using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.TextFormatting;
using System.Windows.Shapes;
using Hotel.Data;


namespace Hotel.Windows
{
    /// <summary>
    /// Interaction logic for EditUser.xaml
    /// </summary>
    public partial class EditUser : Window
    {
        AlphaHotelContext db = new AlphaHotelContext();
        public User user;
        public EditUser(User user)
        {
            this.user = user;
            InitializeComponent();


            CmbxRole.ItemsSource = db.Roles.ToList();
            CmbxRole.DisplayMemberPath = "RoleName";
            CmbxRole.SelectedValuePath = "RoleId";

            TbLogin.Text = user.UserName.Trim();
            TbPassword.Text = user.Password.Trim();
            CmbxRole.Text = db.Roles.Find(user.RoleId).RoleName;
            DtpLastLoginDate.Text = user.LastLoginDate.ToString();
            ChkbxPasswordChanged.IsChecked = user.PasswordChanged;
            ChkbxUserBlocked.IsChecked = user.Blocked;

        }


        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(TbLogin.Text) || string.IsNullOrEmpty(TbPassword.Text) || string.IsNullOrEmpty(CmbxRole.Text))
                {
                    MessageBox.Show("Одно или несколько полей не заполнены");
                }
                else if (db.Users.Where(u => u.UserName == TbLogin.Text).ToList().Count > 0)
                {
                    MessageBox.Show("Пользователь с таким лолгином уже существует");
                    return;
                }

                else
                {
                    User editUser = db.Users.Find(this.user.UserId);
                    editUser.UserName = TbLogin.Text;
                    editUser.Password = TbPassword.Text;
                    editUser.RoleId = Convert.ToInt32(CmbxRole.SelectedValue);
                    editUser.LastLoginDate = DtpLastLoginDate.DisplayDate;

                    db.SaveChanges();
                }
                StaticObjects.dataGrid.ItemsSource = db.Users.ToList();
                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void TbLogin_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void CmbxRole_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
