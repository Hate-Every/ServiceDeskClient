using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using ServiceDeskClient.Helpers;
using ServiceDeskClient.Services;

namespace ServiceDeskClient.ViewModels
{
    public class RegisterViewModel : ViewModelBase
    {
        private readonly ApiService _apiService = new ApiService();

        private string _login = "";
        private string _password = "";
        private string _confirmPassword = "";
        private string _fullName = "";
        private string _department = "";
        private string _selectedRole = "Заявитель";
        private string _errorMessage = "";

        public ObservableCollection<string> Roles { get; } = new ObservableCollection<string>
        {
            "Заявитель",
            "Исполнитель",
            "Руководитель"
        };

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

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set { _confirmPassword = value; OnPropertyChanged(); }
        }

        public string FullName
        {
            get => _fullName;
            set { _fullName = value; OnPropertyChanged(); }
        }

        public string Department
        {
            get => _department;
            set { _department = value; OnPropertyChanged(); }
        }

        public string SelectedRole
        {
            get => _selectedRole;
            set { _selectedRole = value; OnPropertyChanged(); }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        public ICommand RegisterCommand { get; }
        public ICommand BackCommand { get; }

        public RegisterViewModel()
        {
            RegisterCommand = new RelayCommand(ExecuteRegister);
            BackCommand = new RelayCommand(ExecuteBack);
        }

        private async void ExecuteRegister(object parameter)
        {
            try
            {
                // Проверка заполнения полей
                if (string.IsNullOrWhiteSpace(Login))
                {
                    ErrorMessage = "Введите логин";
                    return;
                }

                if (string.IsNullOrWhiteSpace(Password))
                {
                    ErrorMessage = "Введите пароль";
                    return;
                }

                if (Password != ConfirmPassword)
                {
                    ErrorMessage = "Пароли не совпадают";
                    return;
                }

                if (Password.Length < 3)
                {
                    ErrorMessage = "Пароль должен содержать минимум 3 символа";
                    return;
                }

                if (string.IsNullOrWhiteSpace(FullName))
                {
                    ErrorMessage = "Введите ФИО";
                    return;
                }

                ErrorMessage = "";

                // Отправка запроса на регистрацию
                var user = await _apiService.Register(Login, Password, FullName, Department, SelectedRole);

                if (user != null)
                {
                    MessageBox.Show(
                        $"Пользователь {user.FullName} успешно зарегистрирован!\n\nЛогин: {user.Login}\nРоль: {user.Role}",
                        "Регистрация завершена",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    // Закрываем окно регистрации
                    Application.Current.Windows[0]?.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private void ExecuteBack(object parameter)
        {
            // Закрываем окно регистрации
            Application.Current.Windows[0]?.Close();
        }
    }
}