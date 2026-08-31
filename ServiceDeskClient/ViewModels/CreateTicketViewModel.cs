using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;  // ⬅️ ЭТО УЖЕ ЕСТЬ В .NET!
using ServiceDeskClient.Helpers;
using ServiceDeskClient.Models;
using ServiceDeskClient.Services;

namespace ServiceDeskClient.ViewModels
{
    public class CreateTicketViewModel : ViewModelBase
    {
        private readonly ApiService _apiService;
        private readonly AppNavigationService _navigation;
        private readonly User _currentUser;

        private string _title = "";
        private string _description = "";
        private Priority _selectedPriority;
        private DateTime? _deadline;
        private string _attachmentPath = "";
        private string _errorMessage = "";
        private ObservableCollection<Priority> _priorities;
        private bool _isLoading;
        private bool _hasError;

        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanCreate));
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                _description = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanCreate));
            }
        }

        public Priority SelectedPriority
        {
            get => _selectedPriority;
            set
            {
                _selectedPriority = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanCreate));
            }
        }

        public DateTime? Deadline
        {
            get => _deadline;
            set { _deadline = value; OnPropertyChanged(); }
        }

        public string AttachmentPath
        {
            get => _attachmentPath;
            set { _attachmentPath = value; OnPropertyChanged(); }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
                HasError = !string.IsNullOrEmpty(value);
            }
        }

        public bool HasError
        {
            get => _hasError;
            set { _hasError = value; OnPropertyChanged(); }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanCreate));
            }
        }

        public bool CanCreate
        {
            get
            {
                return !IsLoading &&
                       !string.IsNullOrWhiteSpace(Title) &&
                       !string.IsNullOrWhiteSpace(Description) &&
                       SelectedPriority != null;
            }
        }

        public ObservableCollection<Priority> Priorities
        {
            get => _priorities;
            set { _priorities = value; OnPropertyChanged(); }
        }

        public ICommand CreateCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand SelectFileCommand { get; }

        public CreateTicketViewModel(ApiService apiService, AppNavigationService navigation, User currentUser)
        {
            _apiService = apiService;
            _navigation = navigation;
            _currentUser = currentUser;
            _priorities = new ObservableCollection<Priority>();

            CreateCommand = new RelayCommand(ExecuteCreate, CanExecuteCreate);
            CancelCommand = new RelayCommand(ExecuteCancel);
            SelectFileCommand = new RelayCommand(ExecuteSelectFile);

            Deadline = DateTime.Now.AddDays(14);
            ExecuteLoadPriorities(null);
        }

        private bool CanExecuteCreate(object parameter) => CanCreate;

        private async void ExecuteLoadPriorities(object parameter)
        {
            try
            {
                IsLoading = true;
                var priorities = await _apiService.GetPriorities();

                Priorities.Clear();
                foreach (var p in priorities)
                {
                    Priorities.Add(p);
                }

                SelectedPriority = Priorities.FirstOrDefault(p => p.Level == 2) ?? Priorities.FirstOrDefault();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки приоритетов: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        // ⬇️ ИСПОЛЬЗУЕТ Microsoft.Win32 (встроено в .NET)
        private void ExecuteSelectFile(object parameter)
        {
            try
            {
                var openFileDialog = new OpenFileDialog();
                openFileDialog.Title = "Выберите файл для прикрепления";
                openFileDialog.Filter = "Все файлы (*.*)|*.*|Документы (*.docx;*.pdf;*.txt)|*.docx;*.pdf;*.txt|Изображения (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";

                if (openFileDialog.ShowDialog() == true)
                {
                    AttachmentPath = openFileDialog.FileName;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка выбора файла: {ex.Message}";
            }
        }

        private async void ExecuteCreate(object parameter)
        {
            try
            {
                ErrorMessage = "";
                IsLoading = true;

                if (string.IsNullOrWhiteSpace(Title))
                {
                    ErrorMessage = "Введите заголовок заявки";
                    return;
                }

                if (string.IsNullOrWhiteSpace(Description))
                {
                    ErrorMessage = "Введите описание заявки";
                    return;
                }

                if (SelectedPriority == null)
                {
                    ErrorMessage = "Выберите приоритет заявки";
                    return;
                }

                var ticket = await _apiService.CreateTicket(
                    Title.Trim(),
                    Description.Trim(),
                    SelectedPriority.Id,
                    Deadline
                );

                if (ticket != null)
                {
                    MessageBox.Show(
                        $"✅ Заявка #{ticket.Id} успешно создана!",
                        "Успех",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );

                    ExecuteCancel(null);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка создания заявки: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ExecuteCancel(object parameter)
        {
            try
            {
                var ticketListViewModel = new TicketListViewModel(_apiService, _navigation, _currentUser);
                _navigation.NavigateTo(ticketListViewModel);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при возврате: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}