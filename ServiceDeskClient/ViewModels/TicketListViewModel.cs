using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ServiceDeskClient.Helpers;
using ServiceDeskClient.Models;
using ServiceDeskClient.Services;

namespace ServiceDeskClient.ViewModels
{
    public class TicketListViewModel : ViewModelBase
    {
        private readonly ApiService _apiService;
        private readonly AppNavigationService _navigation;
        private readonly User _currentUser;

        private ObservableCollection<Ticket> _tickets;
        private Ticket _selectedTicket;
        private string _filterStatus = "Все";
        private string _searchText = "";

        public ObservableCollection<Ticket> Tickets
        {
            get => _tickets;
            set { _tickets = value; OnPropertyChanged(); }
        }

        public Ticket SelectedTicket
        {
            get => _selectedTicket;
            set { _selectedTicket = value; OnPropertyChanged(); }
        }

        public string FilterStatus
        {
            get => _filterStatus;
            set
            {
                _filterStatus = value;
                OnPropertyChanged();
                ExecuteLoadTickets(null);
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                ExecuteLoadTickets(null);
            }
        }

        public ObservableCollection<string> StatusFilters { get; } = new ObservableCollection<string>
        {
            "Все", "Новая", "На рассмотрении", "Утверждена", "В работе", "На проверке", "Завершена", "Отклонена"
        };

        public ICommand LoadTicketsCommand { get; }
        public ICommand ViewTicketCommand { get; }
        public ICommand RefreshCommand { get; }

        public TicketListViewModel(ApiService apiService, AppNavigationService navigation, User currentUser)
        {
            _apiService = apiService;
            _navigation = navigation;
            _currentUser = currentUser;
            _tickets = new ObservableCollection<Ticket>();

            LoadTicketsCommand = new RelayCommand(ExecuteLoadTickets);
            ViewTicketCommand = new RelayCommand(ExecuteViewTicket);
            RefreshCommand = new RelayCommand(ExecuteLoadTickets);

            ExecuteLoadTickets(null);
        }

        private async void ExecuteLoadTickets(object parameter)
        {
            try
            {
                var allTickets = await _apiService.GetTickets();

                // Фильтруем заявки по роли
                var filteredTickets = allTickets;

                // Если пользователь - Заявитель, показываем ТОЛЬКО его заявки
                if (_currentUser.Role == "Заявитель")
                {
                    filteredTickets = allTickets.Where(t => t.AuthorId == _currentUser.Id).ToList();
                }
                // Если Исполнитель - только назначенные ему
                else if (_currentUser.Role == "Исполнитель")
                {
                    filteredTickets = allTickets.Where(t => t.ExecutorId == _currentUser.Id).ToList();
                }

                // Фильтр по статусу
                if (FilterStatus != "Все")
                {
                    filteredTickets = filteredTickets.Where(t => t.StatusName == FilterStatus).ToList();
                }

                // Поиск
                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    filteredTickets = filteredTickets.Where(t =>
                        t.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                        t.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                Tickets.Clear();
                foreach (var ticket in filteredTickets.OrderByDescending(t => t.CreatedAt))
                {
                    Tickets.Add(ticket);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заявок: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExecuteViewTicket(object parameter)
        {
            if (SelectedTicket == null)
            {
                MessageBox.Show("Выберите заявку", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _navigation.NavigateTo(new TicketDetailViewModel(_apiService, _navigation, SelectedTicket.Id, _currentUser));
        }

        private void ExecuteRefresh(object parameter) => ExecuteLoadTickets(null);
    }
}