using System.Windows;
using System.Windows.Input;
using ServiceDeskClient.ViewModels;

namespace ServiceDeskClient.Views
{
    public partial class LoginWindow : Window
    {
        private LoginViewModel _viewModel;

        public LoginWindow()
        {
            InitializeComponent();
            _viewModel = new LoginViewModel();
            DataContext = _viewModel;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null && PasswordBox != null)
            {
                _viewModel.Password = PasswordBox.Password;
            }
        }

        private void PasswordBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && _viewModel != null)
            {
                _viewModel.LoginCommand.Execute(null);
            }
        }
    }
}