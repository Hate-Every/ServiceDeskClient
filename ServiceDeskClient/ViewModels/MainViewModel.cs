using System;
using System.Windows;
using System.Windows.Input;
using ServiceDeskClient.Helpers;
using ServiceDeskClient.Models;
using ServiceDeskClient.Services;

namespace ServiceDeskClient.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly ApiService _apiService;
        private readonly AppNavigationService _navigation;
        private readonly User _currentUser;

        private object _currentView;
        private string _userName;
        private string _userRole;
        private bool _isAdmin;

        public object CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        public string UserName
        {
            get => _userName;
            set { _userName = value; OnPropertyChanged(); }
        }

        public string UserRole
        {
            get => _userRole;
            set { _userRole = value; OnPropertyChanged(); }
        }

        public bool IsAdmin
        {
            get => _isAdmin;
            set { _isAdmin = value; OnPropertyChanged(); }
        }

        public ICommand ShowTicketsCommand { get; }
        public ICommand ShowCreateTicketCommand { get; }
        public ICommand ShowAdminCommand { get; }
        public ICommand LogoutCommand { get; }

        public event EventHandler LogoutRequested;

        public MainViewModel(User user, AppNavigationService navigation, ApiService apiService)
        {
            _currentUser = user;
            _navigation = navigation;
            _apiService = apiService;
            _currentView = new object();
            _userName = "";
            _userRole = "";

            UserName = user.FullName;
            UserRole = user.Role;
            IsAdmin = user.Role == "Администратор";

            ShowTicketsCommand = new RelayCommand(ShowTickets);
            ShowCreateTicketCommand = new RelayCommand(ShowCreateTicket);
            ShowAdminCommand = new RelayCommand(ShowAdmin, CanShowAdmin);
            LogoutCommand = new RelayCommand(ExecuteLogout);

            ShowTickets(null);
        }

        private void ShowTickets(object parameter)
        {
            var viewModel = new TicketListViewModel(_apiService, _navigation, _currentUser);
            CurrentView = viewModel;
        }

        private void ShowCreateTicket(object parameter)
        {
            var viewModel = new CreateTicketViewModel(_apiService, _navigation, _currentUser);  // ⬅️ ДОБАВЛЕН _currentUser
            CurrentView = viewModel;
        }

        private void ShowAdmin(object parameter)
        {
            MessageBox.Show("Функция администрирования в разработке", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private bool CanShowAdmin(object parameter)
        {
            return _currentUser.Role == "Администратор";
        }

        private void ExecuteLogout(object parameter)
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти?", "Выход", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _apiService.ClearAuthHeaders();
                LogoutRequested?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}