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
    public class TicketDetailViewModel : ViewModelBase
    {
        private readonly ApiService _apiService;
        private readonly AppNavigationService _navigation;
        private readonly int _ticketId;
        private readonly User _currentUser;

        private Ticket _ticket;
        private string _newComment = "";
        private Status _selectedStatus;
        private User _selectedExecutor;

        public Ticket Ticket
        {
            get => _ticket;
            set { _ticket = value; OnPropertyChanged(); }
        }

        public string NewComment
        {
            get => _newComment;
            set { _newComment = value; OnPropertyChanged(); }
        }

        public Status SelectedStatus
        {
            get => _selectedStatus;
            set { _selectedStatus = value; OnPropertyChanged(); }
        }

        public User SelectedExecutor
        {
            get => _selectedExecutor;
            set { _selectedExecutor = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Status> AvailableStatuses { get; set; } = new ObservableCollection<Status>();
        public ObservableCollection<User> AvailableExecutors { get; set; } = new ObservableCollection<User>();
        public ObservableCollection<TicketHistory> History { get; set; } = new ObservableCollection<TicketHistory>();

        public bool CanManage => _currentUser.Role == "Руководитель" || _currentUser.Role == "Исполнитель";
        public bool IsManager => _currentUser.Role == "Руководитель";

        public ICommand BackCommand { get; }
        public ICommand SaveChangesCommand { get; }
        public ICommand AddCommentCommand { get; }

        public TicketDetailViewModel(ApiService apiService, AppNavigationService navigation, int ticketId, User currentUser)
        {
            _apiService = apiService;
            _navigation = navigation;
            _ticketId = ticketId;
            _currentUser = currentUser;
            _ticket = new Ticket();

            BackCommand = new RelayCommand(ExecuteBack);
            SaveChangesCommand = new RelayCommand(ExecuteSaveChanges);
            AddCommentCommand = new RelayCommand(ExecuteAddComment);

            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                Ticket = await _apiService.GetTicket(_ticketId);
                if (Ticket == null)
                {
                    MessageBox.Show("Заявка не найдена", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    ExecuteBack(null);
                    return;
                }

                // Загружаем историю
                // Загружаем статусы
                var statuses = await _apiService.GetStatuses();
                AvailableStatuses.Clear();
                foreach (var s in statuses)
                {
                    AvailableStatuses.Add(s);
                }

                // Загружаем исполнителей (для руководителя)
                if (_currentUser.Role == "Руководитель")
                {
                    var users = await _apiService.GetUsers();
                    AvailableExecutors.Clear();
                    foreach (var u in users.Where(u => u.Role == "Исполнитель" || u.Role == "Разработчик"))
                    {
                        AvailableExecutors.Add(u);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void ExecuteSaveChanges(object parameter)
        {
            try
            {
                bool updated = false;

                // Обновляем статус
                if (SelectedStatus != null && SelectedStatus.Id != Ticket.StatusId)
                {
                    await _apiService.UpdateTicket(Ticket.Id, SelectedStatus.Id, null, null, NewComment);
                    updated = true;
                }

                // Обновляем исполнителя (только для руководителя)
                if (IsManager && SelectedExecutor != null)
                {
                    await _apiService.UpdateTicket(Ticket.Id, null, SelectedExecutor.Id, null, NewComment);
                    updated = true;
                }

                if (updated)
                {
                    MessageBox.Show("Изменения сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Нет изменений для сохранения", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void ExecuteAddComment(object parameter)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NewComment))
                {
                    MessageBox.Show("Введите комментарий", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                await _apiService.UpdateTicket(Ticket.Id, null, null, null, NewComment);
                NewComment = "";
                MessageBox.Show("Комментарий добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExecuteBack(object parameter)
        {
            var mainViewModel = new MainViewModel(_currentUser, _navigation, _apiService);
            _navigation.NavigateTo(mainViewModel);
        }
    }
}