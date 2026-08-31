using System.Windows;
using System.Windows.Input;
using ServiceDeskClient.ViewModels;

namespace ServiceDeskClient.Views
{
    public partial class RegisterWindow : Window
    {
        private RegisterViewModel _viewModel;

        public RegisterWindow()
        {
            InitializeComponent();
            _viewModel = new RegisterViewModel();
            DataContext = _viewModel;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null && PasswordBox != null)
            {
                _viewModel.Password = PasswordBox.Password;
            }
        }

        private void ConfirmPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null && ConfirmPasswordBox != null)
            {
                _viewModel.ConfirmPassword = ConfirmPasswordBox.Password;
            }
        }

        private void PasswordBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && _viewModel != null)
            {
                _viewModel.RegisterCommand.Execute(null);
            }
        }
    }
}