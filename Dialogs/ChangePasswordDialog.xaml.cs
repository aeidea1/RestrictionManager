using System.Windows;
using RestrictionManager.Localization;

namespace RestrictionManager.Dialogs
{
    public partial class ChangePasswordDialog : Window
    {
        public string UserName { get; set; } = "";
        public string NewPassword => NewPassBox.Password;

        public ChangePasswordDialog()
        {
            InitializeComponent();
        }

        protected override void OnContentRendered(System.EventArgs e)
        {
            base.OnContentRendered(e);
            LblUser.Text    = $"Учётная запись: {UserName}";
            LblNew.Text     = Strings.DlgNewPassword;
            LblConfirm.Text = Strings.DlgConfirm;
            BtnSave.Content = Strings.DlgSave;
            BtnCancel.Content = Strings.DlgCancel;
            Title = $"{Strings.ChangePassword} — {UserName}";
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(NewPassBox.Password))
            { MessageBox.Show(Strings.DlgPassEmpty, "Restriction Manager", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (NewPassBox.Password != ConfirmBox.Password)
            { MessageBox.Show(Strings.DlgPassMismatch, "Restriction Manager", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
