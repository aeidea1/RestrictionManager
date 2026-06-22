using System.Windows;

namespace RestrictionManager
{
    public partial class CreateUserDialog : Window
    {
        public string UserName => NameBox.Text.Trim();
        public string Password => PasswordBox.Password;
        public bool IsAdministrator => AdminCheckBox.IsChecked == true;

        public CreateUserDialog()
        {
            InitializeComponent();
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrEmpty(Password))
            {
                MessageBox.Show("Укажите имя пользователя и пароль.", "Restriction Manager",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
