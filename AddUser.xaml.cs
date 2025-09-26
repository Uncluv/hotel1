using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Hotel.Data;

namespace Hotel.Windows
{
    /// <summary>
    /// Interaction logic for AddUser.xaml
    /// </summary>
    public partial class AddUser : Window
    {
        public AlphaHotelContext db = new AlphaHotelContext();
        public AddUser()
        {
            InitializeComponent();
            CmbxRole.Items.Clear();
            CmbxRole.ItemsSource = db.Roles.ToList();
            CmbxRole.DisplayMemberPath = "RoleName";
            CmbxRole.SelectedValuePath = "RoleId";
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
                    db.Users.Add(new User 
                    { 
                        UserName = TbLogin.Text, 
                        Password = TbPassword.Text,
                        RoleId = Convert.ToInt32(CmbxRole.SelectedValue),
                        LastLoginDate = DtpLastLoginDate.DisplayDate,
                        PasswordChanged = (bool)ChkbxPasswordChanged.IsChecked,
                        Blocked = ChkbxPasswordChanged.IsChecked,
                    });
                    db.SaveChanges();
                }
                StaticObjects.dataGrid.ItemsSource = db.Users.ToList();
                this.Close();

            }
            catch(Exception ex)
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

        private void ChkbxPasswordChanged_Копировать_Checked(object sender, RoutedEventArgs e)
        {

        }
    }
}
