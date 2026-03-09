using System;
using System.Collections.Generic;
using System.Windows;
using UserClient.Models;
using UserClient.Services;


namespace UserClient
{
    public partial class MainWindow : Window
    {
        private readonly UserService _userService;
        private List<User> _users;

        public MainWindow()
        {
            InitializeComponent();
            _userService = new UserService();
            _users = new List<User>();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadUsersAsync();
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                _users = await _userService.GetUsersAsync();
                UsersListView.ItemsSource = _users;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddUserWindow();
            if (addWindow.ShowDialog() == true)
            {
                try
                {
                    await _userService.AddUserAsync(addWindow.User);
                    await LoadUsersAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка добавления: {ex.Message}");
                }
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (UsersListView.SelectedItem is User selectedUser)
            {
                var result = MessageBox.Show($"Удалить {selectedUser.Name}?", "Подтверждение", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        await _userService.DeleteUserAsync(selectedUser.Id);
                        await LoadUsersAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}");
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя.");
            }
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadUsersAsync();
        }
    }
}