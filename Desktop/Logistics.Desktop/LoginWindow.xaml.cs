using System.Windows;
using Logistics.Desktop.Services;

namespace Logistics.Desktop
{
    public partial class LoginWindow : Window
    {
        private readonly ApiService _apiService;

        public LoginWindow()
        {
            InitializeComponent();
            _apiService = new ApiService();
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            LoginButton.IsEnabled = false;
            ErrorText.Text = "Подключение...";

            var username = UsernameBox.Text;
            var password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ErrorText.Text = "Введите логин и пароль!";
                LoginButton.IsEnabled = true;
                return;
            }

            var user = await _apiService.LoginAsync(username, password);

            if (user != null)
            {
                if (user.Role == "Admin")
                {
                    MainWindow main = new MainWindow();
                    main.Show();
                    this.Close();
                }
                else
                {
                    ErrorText.Text = "Доступ разрешен только администраторам!";
                }
            }
            else
            {
                ErrorText.Text = "Ошибка входа. Проверьте данные или сервер.";
            }

            LoginButton.IsEnabled = true;
        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            new RegisterWindow().Show();
            this.Close();
        }
    }
}