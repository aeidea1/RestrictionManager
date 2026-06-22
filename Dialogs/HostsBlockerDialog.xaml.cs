using System.Collections.ObjectModel;
using System.Windows;
using RestrictionManager.Services;

namespace RestrictionManager.Dialogs
{
    public partial class HostsBlockerDialog : Window
    {
        private readonly ObservableCollection<string> _domains = new();

        public HostsBlockerDialog()
        {
            InitializeComponent();
            DomainsList.ItemsSource = _domains;
            foreach (var d in HostsService.GetBlockedDomains())
                _domains.Add(d);
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var d = DomainBox.Text.Trim()
                               .Replace("https://", "").Replace("http://", "").TrimEnd('/');
            if (string.IsNullOrWhiteSpace(d)) return;
            if (!_domains.Contains(d)) _domains.Add(d);
            DomainBox.Clear();
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            if (DomainsList.SelectedItem is string s) _domains.Remove(s);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                HostsService.SetBlockedDomains(new System.Collections.Generic.List<string>(_domains));
                DialogResult = true;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка записи в hosts:\n" + ex.Message,
                    "Restriction Manager", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
