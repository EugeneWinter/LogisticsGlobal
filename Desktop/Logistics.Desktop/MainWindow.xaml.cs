using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Logistics.Desktop.DTOs;
using Logistics.Desktop.Services;

namespace Logistics.Desktop
{
    public partial class MainWindow : Window
    {
        private readonly ApiService _apiService;

        public MainWindow()
        {
            InitializeComponent();
            _apiService = new ApiService();

            CurrentDateText.Text = DateTime.Now.ToString("dd MMMM yyyy, dddd");

            LoadData();
        }

        private async void LoadData()
        {
            var orders = await _apiService.GetOrdersAsync();
            OrdersGrid.ItemsSource = orders;

            if (StatTotalOrders != null) StatTotalOrders.Text = orders.Count.ToString();
            if (StatTotalRevenue != null) StatTotalRevenue.Text = orders.Sum(o => o.TotalPrice).ToString("C0");

            var tariffs = await _apiService.GetTariffsAsync();
            TariffsGrid.ItemsSource = tariffs;

            if (StatActiveTariffs != null) StatActiveTariffs.Text = tariffs.Count.ToString();
        }

        private void Menu_Orders_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersGrid != null) OrdersGrid.Visibility = Visibility.Visible;
            if (TariffsPanel != null) TariffsPanel.Visibility = Visibility.Collapsed;
            if (UsersPanel != null) UsersPanel.Visibility = Visibility.Collapsed;
        }

        private void Menu_Tariffs_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersGrid != null) OrdersGrid.Visibility = Visibility.Collapsed;
            if (TariffsPanel != null) TariffsPanel.Visibility = Visibility.Visible;
            if (UsersPanel != null) UsersPanel.Visibility = Visibility.Collapsed;
        }

        private void Menu_Users_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersGrid != null) OrdersGrid.Visibility = Visibility.Collapsed;
            if (TariffsPanel != null) TariffsPanel.Visibility = Visibility.Collapsed;
            if (UsersPanel != null) UsersPanel.Visibility = Visibility.Visible;

            LoadUsers();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
            if (UsersPanel.Visibility == Visibility.Visible) LoadUsers();
        }

        private async void AddTariff_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TariffNameBox.Text) ||
                string.IsNullOrWhiteSpace(PriceKmBox.Text) ||
                string.IsNullOrWhiteSpace(PriceKgBox.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (!decimal.TryParse(PriceKmBox.Text.Replace(".", ","), out decimal priceKm) ||
                !decimal.TryParse(PriceKgBox.Text.Replace(".", ","), out decimal priceKg))
            {
                MessageBox.Show("Цены должны быть числами!");
                return;
            }

            var newTariff = new TariffDto
            {
                Name = TariffNameBox.Text,
                PricePerKm = priceKm,
                PricePerKg = priceKg
            };

            var success = await _apiService.CreateTariffAsync(newTariff);
            if (success)
            {
                TariffNameBox.Clear();
                PriceKmBox.Clear();
                PriceKgBox.Clear();
                LoadData();
            }
            else
            {
                MessageBox.Show("Ошибка при создании тарифа.");
            }
        }

        private async void DeleteTariff_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var tariff = button?.DataContext as TariffDto;

            if (tariff != null)
            {
                var result = MessageBox.Show($"Удалить тариф '{tariff.Name}'?", "Подтверждение", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    await _apiService.DeleteTariffAsync(tariff.Id);
                    LoadData();
                }
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }

        private void Window_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.ButtonState == System.Windows.Input.MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        private void BtnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void BtnMaximize_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Maximized)
                this.WindowState = WindowState.Normal;
            else
                this.WindowState = WindowState.Maximized;
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }


        private async void DeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var order = button?.DataContext as OrderDto;

            if (order != null)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить заказ #{order.Id}?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    await _apiService.DeleteOrderAsync(order.Id);
                    LoadData();
                }
            }
        }

        private async void ChangeStatus(object sender, int newStatus)
        {
            var menuItem = sender as MenuItem;
            var menu = menuItem?.Parent as ContextMenu;
            var row = menu?.PlacementTarget as DataGridRow;
            var order = row?.DataContext as OrderDto;

            if (order != null)
            {
                await _apiService.UpdateOrderStatusAsync(order.Id, newStatus);
                LoadData();
            }
        }

        private void MenuStatus_Process_Click(object sender, RoutedEventArgs e)
        {
            ChangeStatus(sender, 1); // 1 = InProcess
        }

        private void MenuStatus_Done_Click(object sender, RoutedEventArgs e)
        {
            ChangeStatus(sender, 2); // 2 = Completed
        }

        private void MenuStatus_Cancel_Click(object sender, RoutedEventArgs e)
        {
            ChangeStatus(sender, 3); // 3 = Canceled
        }


        private async void LoadUsers()
        {
            var users = await _apiService.GetUsersAsync();
            UsersGrid.ItemsSource = users;
        }

        private async void SwitchRole_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var user = button?.DataContext as UserDto;

            if (user != null)
            {
                int newRole = user.Role == 1 ? 0 : 1;
                string roleName = newRole == 1 ? "Администратором" : "Клиентом";

                var result = MessageBox.Show($"Сделать пользователя '{user.FullName}' {roleName}?", "Смена прав", MessageBoxButton.YesNo);

                if (result == MessageBoxResult.Yes)
                {
                    await _apiService.ChangeUserRoleAsync(user.Id, newRole);
                    LoadUsers();
                }
            }
        }
        private void OrdersGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            var row = e.Row;
            var contextMenu = new ContextMenu();

            var item1 = new MenuItem { Header = "Взять в работу" };
            item1.Click += MenuStatus_Process_Click;
            contextMenu.Items.Add(item1);

            var item2 = new MenuItem { Header = "Заказ Доставлен" };
            item2.Click += MenuStatus_Done_Click;
            contextMenu.Items.Add(item2);

            contextMenu.Items.Add(new Separator());

            var item3 = new MenuItem { Header = "Отменить заказ", Foreground = System.Windows.Media.Brushes.Red };
            item3.Click += MenuStatus_Cancel_Click;
            contextMenu.Items.Add(item3);

            row.ContextMenu = contextMenu;
        }
    }
}