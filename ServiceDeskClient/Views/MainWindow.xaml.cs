using System;
using System.Windows;
using ServiceDeskClient.Services;
using ServiceDeskClient.ViewModels;

namespace ServiceDeskClient.Views
{
    public partial class MainWindow : Window
    {
        private MainViewModel _viewModel;
        private AppNavigationService _navigation;

        public MainWindow()
        {
            InitializeComponent();
        }

        public void SetNavigationService(AppNavigationService navigation)
        {
            _navigation = navigation;
            if (_navigation != null)
            {
                _navigation.Navigated += OnNavigated;
            }
        }

        private void OnNavigated(object viewModel)
        {
            if (DataContext is MainViewModel mainViewModel)
            {
                mainViewModel.CurrentView = viewModel;
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                _viewModel = vm;
                _viewModel.LogoutRequested += OnLogoutRequested;
            }
        }

        private void OnLogoutRequested(object sender, EventArgs e)
        {
            Close();
            var loginWindow = new LoginWindow();
            loginWindow.Show();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            if (_navigation != null) _navigation.Navigated -= OnNavigated;
            if (_viewModel != null) _viewModel.LogoutRequested -= OnLogoutRequested;
        }
    }
}