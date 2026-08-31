using System;
using System.Windows;
using System.Windows.Input;
using ServiceDeskClient.Helpers;
using ServiceDeskClient.Services;
using ServiceDeskClient.Views;

namespace ServiceDeskClient.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly ApiService _api = new ApiService();
        private string _login = "";
        private string _password = "";

        public string Login
        {
            get => _login;
            set { _login = value; OnPropertyChanged(); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        public ICommand LoginCommand => new RelayCommand(ExecuteLogin);
        public ICommand ExitCommand => new RelayCommand(ExecuteExit);
        public ICommand RegisterCommand { get; }

        // ⬇️ ДОБАВЛЯЕМ КОНСТРУКТОР!
        public LoginViewModel()
        {
            RegisterCommand = new RelayCommand(ExecuteRegister);
        }

        private async void ExecuteLogin(object param)
        {
            try
            {
                // ⬇️ ПРОВЕРКА: доходит ли до этой точки
                MessageBox.Show("1. Начало ExecuteLogin", "Отладка");

                if (string.IsNullOrEmpty(Login))
                {
                    MessageBox.Show("Введите логин!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(Password))
                {
                    MessageBox.Show("Введите пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                MessageBox.Show($"2. Попытка входа: {Login}", "Отладка");

                var user = await _api.Login(Login, Password);

                MessageBox.Show($"3. Пользователь получен: {(user != null ? user.FullName : "null")}", "Отладка");

                if (user != null)
                {
                    var navigation = new AppNavigationService();
                    var mainViewModel = new MainViewModel(user, navigation, _api);
                    var mainWindow = new MainWindow();
                    mainWindow.DataContext = mainViewModel;
                    mainWindow.SetNavigationService(navigation);

                    Application.Current.MainWindow?.Close();
                    mainWindow.Show();
                    Application.Current.MainWindow = mainWindow;
                }
            }
            catch (Exception ex)
            {
                // ⬇️ ПОКАЗЫВАЕМ ВСЮ ОШИБКУ
                string errorMsg = $"Ошибка: {ex.Message}";
                if (ex.InnerException != null)
                {
                    errorMsg += $"\n\nВнутренняя: {ex.InnerException.Message}";
                }
                MessageBox.Show(errorMsg, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExecuteExit(object param)
        {
            Application.Current.Shutdown();
        }

        // ⬇️ ДОБАВЛЯЕМ МЕТОД РЕГИСТРАЦИИ
        private void ExecuteRegister(object param)
        {
            var registerWindow = new RegisterWindow();
            registerWindow.ShowDialog();
        }
    }
}