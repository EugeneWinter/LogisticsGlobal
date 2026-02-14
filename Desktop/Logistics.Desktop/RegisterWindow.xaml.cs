using System.Windows;
using Logistics.Desktop.Services;

namespace Logistics.Desktop
{
    public partial class RegisterWindow : Window
    {
        private readonly ApiService _apiService;

        public RegisterWindow()
        {
            InitializeComponent();
            _apiService = new ApiService();
        }

        private async void Register_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsernameBox.Text) ||
                string.IsNullOrWhiteSpace(PasswordBox.Password) ||
                string.IsNullOrWhiteSpace(FullNameBox.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            bool success = await _apiService.RegisterAsync(UsernameBox.Text, PasswordBox.Password, FullNameBox.Text);

            if (success)
            {
                MessageBox.Show("Регистрация успешна! Теперь войдите.");
                new LoginWindow().Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Ошибка регистрации. Возможно, логин занят.");
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            this.Close();
        }
    }
}