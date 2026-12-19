using PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Infrastructure.CheckConnectionServices;
using PesAvevaAddin.Common.Files.CredentialsFileServices;
using PesAvevaAddin.Common.Logging.LoggingServices;
using PesAvevaAddin.Common.Messaging.DialogServices;
using PesAvevaAddin.Common.MVVM.Commands;
using PesAvevaAddin.Common.MVVM.ViewVisibleServices;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.ViewModels
{
    public class ConnectionStringSelectionViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #region Элементы интерфейса

        private ObservableCollection<string> _fileNameList = new ObservableCollection<string>();
        public ObservableCollection<string> FileNameList
        {
            get { return _fileNameList; }
            set 
            {
                if (_fileNameList == value) return;
                _fileNameList = value;
                OnPropertyChanged();
            }
        }
        private string _selectedFileName = null;
        public string SelectedFileName
        {
            get { return _selectedFileName; }
            set
            {
                if (_selectedFileName == value) return;
                _selectedFileName = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddNewFileCommand { get; }

        public ICommand RemoveSelectedFileCommand { get; }

        public ICommand ApplyFileCommand { get; }
        #endregion

        private string _commandName;
        private ILoggingService _loggingService;
        private IVisibleService _visibleService;
        private IDialogService _dialogService;

        private ICredentialsFileService _credentialsFileService;
        private ICheckConnectionService _checkConnectionService;
        
        public FileSelectionViewStatus FileSelectionViewStatus { get; private set; }


        public ConnectionStringSelectionViewModel(string commandName, ILoggingService loggingService, IVisibleService visibleService,
            IDialogService dialogService, ICredentialsFileService credentialsFileService, ICheckConnectionService checkConnectionService)
        {
            FileSelectionViewStatus = FileSelectionViewStatus.NotSelected;

            _commandName = commandName;

            _loggingService = loggingService;
            _visibleService = visibleService;
            _dialogService = dialogService;
            _credentialsFileService = credentialsFileService;
            _checkConnectionService = checkConnectionService;

            AddNewFileCommand = new ButtonCommand(OnCreateFile);
            RemoveSelectedFileCommand = new ButtonCommand(OnDeleteFile);
            ApplyFileCommand = new ButtonCommand(OnApplyFile);

            OnUpdate();
        }


        #region Методы

        public void OnUpdate()
        {
            SelectedFileName = null;

            _loggingService.Log("Загрузка файлов авторизации");
            var result = _credentialsFileService.GetCredentialFileNames(_commandName, out List<string> results, out string message);
            if (result == CredentialsResult.Error)
            {
                _loggingService.Log($"Не удалось загрузить файлы: {message}", LogLevel.Error);
                _dialogService.ShowErrorDialog("Ошибка", $"Не удалось загрузить способы авторизации\n{message}");
                FileNameList = new ObservableCollection<string>();
            }
            else
            {
                _loggingService.Log($"Файлы авторизации загружены: {message}");
                FileNameList = new ObservableCollection<string>(results);
            }

            FileSelectionViewStatus = FileSelectionViewStatus.NotSelected;
        }

        private void OnDeleteFile()
        {
            string errorTitle = "Ошибка";

            _loggingService.Log("Удаление файлов авторизации");
            if (string.IsNullOrWhiteSpace(SelectedFileName))
            {
                _loggingService.Log($"Не выбран файл авторизации", LogLevel.Warning);
                _dialogService.ShowErrorDialog(errorTitle, $"Вы не выбрали способ авторизации");
                return;
            }

            var result = _credentialsFileService.RemoveCredential(_commandName, SelectedFileName, out string message);
            if (result == CredentialsResult.Error)
            {
                _loggingService.Log($"Не удалось удалить файл авторизации: {message}", LogLevel.Error);
                _dialogService.ShowErrorDialog(errorTitle, $"Не удалось удалить файл авторизации\n{message}");
            }
            else
            {
                _loggingService.Log($"Файл авторизации удален: {message}");
            }


            OnUpdate();
        }


        private void OnCreateFile()
        {
            _loggingService.Log("Создание файла авторизации");
            FileSelectionViewStatus = FileSelectionViewStatus.OnCreateAuthFile;
            _visibleService.Hide();
        }


        private void OnApplyFile()
        {
            _loggingService.Log("Выбор файла авторизации");
            string errorTitle = "Ошибка";

            if (string.IsNullOrWhiteSpace(SelectedFileName))
            {
                _loggingService.Log($"Не выбран файл авторизации", LogLevel.Warning);
                _dialogService.ShowErrorDialog(errorTitle, $"Вы не выбрали способ авторизации");
                return;
            }
            _loggingService.Log("Файла авторизации выбран");


            _loggingService.Log("Извлечение данных авторизации");
            var fileResult = _credentialsFileService.GetCredentials(_commandName, SelectedFileName, out string connectionString, out string fileMessage);
            if (fileResult == CredentialsResult.Error)
            {
                _loggingService.Log($"Не удалось извлечь данные авторизации: {fileMessage}", LogLevel.Error);
                _dialogService.ShowErrorDialog(errorTitle, $"Не удалось извлечь данные авторизации\n{fileMessage}");
                return;
            }
            _loggingService.Log("Извлечение данные авторизации извлечены");



            _loggingService.Log("Проверка подключения к серверу");
            var connectionResult = _checkConnectionService.CheckConnection(connectionString, out string checkConnectionMessage);
            connectionString = string.Empty;

            if (!connectionResult)
            {
                _loggingService.Log($"Не удалось подключиться к серверу: {checkConnectionMessage}");
                _dialogService.ShowErrorDialog(errorTitle, $"Не удалось подключиться к серверу\n{checkConnectionMessage}");
                return;
            }
            _loggingService.Log("Проверка подключения выполнена");


            FileSelectionViewStatus = FileSelectionViewStatus.AuthFileSelected;
            _visibleService.Close();
            _loggingService.Log("Файл авторизации выбран");
        }
        #endregion
    }
}
