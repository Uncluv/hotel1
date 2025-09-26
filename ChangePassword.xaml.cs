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
using Microsoft.SqlServer.Server;

namespace Hotel.Windows
{
    /// <summary>
    /// Interaction logic for ChangePassword.xaml
    /// </summary>
    public partial class ChangePassword : Window
    {
        AlphaHotelContext db = new AlphaHotelContext();
        public User user = new User();
        public ChangePassword()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrEmpty(TbOldPassword.Text))
            {
                MessageBox.Show("Введите старый пароль");
                TbOldPassword.Focus();
                return;
            }
            if (string.IsNullOrEmpty(TbNewPassword.Text))
            {
                MessageBox.Show("Введите новый пароль");
                TbNewPassword.Focus();
                return;
            }
            if (string.IsNullOrEmpty(TbConfirmPssword.Text))
            {
                MessageBox.Show("Подтвердите пароль");
                TbConfirmPssword.Focus();
                return;
            }
            if(TbOldPassword.Text.Trim() != user.Password.Trim())
            {
                MessageBox.Show("Введён неверный пароль");
                TbOldPassword.Focus();
                return;
            }
            if (TbNewPassword.Text.Trim() != TbConfirmPssword.Text.Trim())
            {
                MessageBox.Show("Пароли не совпадают");
                TbNewPassword.Focus();
            }
            else
            {
                user.Password = TbNewPassword.Text;
                user.PasswordChanged = true;
                db.SaveChanges();
                MessageBox.Show("Пароль изменён! Теперь вы можете войти с новым паролем");
                this.Close();   
            }

        }

        private void TbOldPassword_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

      
    }
}
