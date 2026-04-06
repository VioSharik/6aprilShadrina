using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics.Eventing.Reader;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, Введите логин и пароль");
                return;
            }

            using (var context = new ssssEntities())
            {
                var user = await context.User
                .Where(u => u.UserName == username)
                .FirstOrDefaultAsync();

                if (user == null)
                {
                    MessageBox.Show("Неправильный логин или пароль","Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                if (user.IsLocked == true)
                {
                    MessageBox.Show("Вы заблокированы, обратитесь, пожалуйста к администратору","Доступ запрещён.", MessageBoxButton.OK, MessageBoxImage.Error);   
                }
                if (user.password == password)
                {
                    user.LastLoginDate = DateTime.Now;
                    user.FailedLoginAttempts = 0;
                    await context.SaveChangesAsync();
                    MessageBox.Show("Вы успешно авторизовались","Добро пожаловать",MessageBoxButton.OK, MessageBoxImage.Information);

                    if (user.IsFirstLogin.HasValue && user.IsFirstLogin.HasValue)
                    {
                        ChangePassword changePasswordWindow = new ChangePassword(user.id);
                        changePasswordWindow.Owner = this;
                        changePasswordWindow.ShowDialog();
                    }

                    else
                    {
                        if (user.role_id == 1)
                        {
                            Admin adminWindow = new Admin();
                            adminWindow.Show();
                        }
                        else
                        {
                            MainWindow mainWindow = new MainWindow();
                            mainWindow.Show();
                        }
                        this.Close();

                    }
                }
                else
                {
                    user.FailedLoginAttempts++;
                    if (user.FailedLoginAttempts == 3)
                    {
                        user.IsLocked = true;
                        MessageBox.Show("Вы заблокированы после 3 неудачных попыток входа.", "", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    else
                    {
                        int attemptsLeft = 3 - user.FailedLoginAttempts ?? 0);
                        MessageBox.Show($"Неправильный логин или пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error );
                    }
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
