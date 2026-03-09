using System.Windows;
using UserClient.Models;
using UserClient.Services;

namespace UserClient
{
    public partial class AddUserWindow : Window
    {
        public User User { get; private set; }

        public AddUserWindow()
        {
            InitializeComponent();
            User = new User();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text) || string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            User.Name = NameTextBox.Text.Trim();
            User.Email = EmailTextBox.Text.Trim();
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}