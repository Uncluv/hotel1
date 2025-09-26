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
using System.Data.Entity;
using Hotel.Data;
using Hotel.Pages;

namespace Hotel.Windows
{
    /// <summary>
    /// Interaction logic for Authorization.xaml
    /// </summary>
    public partial class Authorization : Window
    {
        AlphaHotelContext db = new AlphaHotelContext();
        int attempCount = 0;
        public Authorization()
        {
            InitializeComponent();
        }

      

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TbLogin.Text))
            {
                MessageBox.Show("Вы не ввели логин");
                TbLogin.Focus();
            }
            else if (string.IsNullOrEmpty(TbPassword.Text))
            {
                MessageBox.Show("Вы не ввели пароль");
                TbLogin.Focus();
            }
            else
            {
                User user = db.Users.Where(u => u.UserName == TbLogin.Text).FirstOrDefault();
                if (user == null)
                {
                    MessageBox.Show("Такого логина нет в системе");
                    return;
                }
                if (user.Blocked == true)

                {
                    MessageBox.Show("Пользователь заблокирован. Обратитесь к администратору");
                    return;
                }
                if ((DateTime.Now - (DateTime)user.LastLoginDate).Days > 31)
                {
                    MessageBox.Show("Слабая активность, пользователь заблокирован. Обратитесь к администратору");
                    return;
                }
                if (attempCount >= 3)
                {
                    user.Blocked = true;
                    db.SaveChanges();
                    MessageBox.Show("Попытки входа исчерпаны, пользователь заблокирован");
                    return;
                }
                if (user.Blocked == true)
                {
                    MessageBox.Show("Попытки входа исчерпаны, пользователь заблокирован");
                    return;
                }
                if (user.Password.Trim() == TbPassword.Text.Trim())
                {
                    StaticObjects.user = user;
                    if (!user.PasswordChanged)
                    {
                        ChangePassword changePassword = new ChangePassword();
                        changePassword.user = user;
                        changePassword.ShowDialog();
                    }
                    else
                    {
                        user.LastLoginDate = DateTime.Now;
                        db.SaveChanges();
                        MessageBox.Show("Вы успешно авторизовались");
                      
                        if (StaticObjects.user.RoleId == 1)
                        {
                            StaticObjects.desktopframe.Navigate(new AdminPage());
                            this.Close();
                        }
                        else if (StaticObjects.user.RoleId == 2)
                        {
                            StaticObjects.desktopframe.Navigate(new ManagerPage());
                            this.Close();
                        }
                    }
                }
                else
                {
                    attempCount++;
                    MessageBox.Show($"Вы ввели неверный пароль. Осталось попыток: {3 - attempCount}");
                }
            }
        }

        private void TbLogin_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void ComboBoxItem_Selected(object sender, RoutedEventArgs e)
        {

        }
    }
}
