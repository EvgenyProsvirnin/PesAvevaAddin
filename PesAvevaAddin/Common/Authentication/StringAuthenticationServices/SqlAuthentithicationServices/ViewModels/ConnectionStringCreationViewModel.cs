using PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Infrastructure.CheckConnectionServices;
using PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Infrastructure.ConnectionStringServices;
using PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Infrastructure.UiPasswordServices;
using PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Models;
using PesAvevaAddin.Common.Files.CredentialsFileServices;
using PesAvevaAddin.Common.Logging.LoggingServices;
using PesAvevaAddin.Common.Messaging.DialogServices;
using PesAvevaAddin.Common.MVVM.Commands;
using PesAvevaAddin.Common.MVVM.ViewVisibleServices;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.ViewModels
{
    public class ConnectionStringCreationViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #region Элементы интерфейса

        private string _newNameConnectionString = string.Empty;
        public string NewNameConnectionString
        {
            get { return _newNameConnectionString; }
            set
            {
                if (_newNameConnectionString == value) return;

                _newNameConnectionString = value;
                OnPropertyChanged();
            }
        }

        private string _ipDomainName = string.Empty;
        public string IpDomainName
        {
            get { return _ipDomainName; }
            set
            {
                if (value == _ipDomainName) return;

                _ipDomainName = value;
                OnPropertyChanged();
            }
        }

        private int _portNumber = 0;
        public int PortNumber
        {
            get { return _portNumber; }
            set
            {
                if (value == _portNumber) return;
                _portNumber = value;
                OnPropertyChanged();
            }
        }

        private string _databaseName = string.Empty;
        public string DatabaseName
        {
            get { return _databaseName; }
            set
            {
                if (value == _databaseName) return;
                _databaseName = value;
                OnPropertyChanged();
            }
        }

        private string _sqlUsername = string.Empty;
        public string SqlUsername
        {
            get { return _sqlUsername; }
            set
            {
                if (value == _sqlUsername) return;
                _sqlUsername = value;
                OnPropertyChanged();
            }
        }

        private bool _encryptConnection = true;
        public bool EncryptConnection
        {
            get { return _encryptConnection; }
            set
            {
                if (value == _encryptConnection) return;
                _encryptConnection = value;
                OnPropertyChanged();
            }
        }

        private bool _trustServerCertificate = false;
        public bool TrustServerCertificate
        {
            get { return _trustServerCertificate; }
            set
            {
                if (_trustServerCertificate == value) return;
                _trustServerCertificate = value;
                OnPropertyChanged();
            }
        }

        public ICommand ApplyConnectionStringCommand { get; }

        #endregion

        private readonly string _commandName;

        private readonly IDialogService _dialogService;
        private readonly ILoggingService _loggingService;
        private readonly IPasswordService _passwordService;
        private readonly IVisibleService _visibleService;

        private readonly ICheckConnectionService _checkConnectionService;
        private readonly IConnectionStringService _connectionStringService;
        private readonly ICredentialsFileService _credentialsFileService;


        public ConnectionStringCreationViewModel(string commandName, 
            IDialogService dialogService, ILoggingService loggingService, IPasswordService passwordService, IVisibleService visibleService,
            ICheckConnectionService checkConnectionService, IConnectionStringService connectionStringService, ICredentialsFileService credentialsFileService)
        {
            _commandName = commandName;
            _dialogService = dialogService;
            _loggingService = loggingService;
            _passwordService = passwordService;
            _visibleService = visibleService;

            _checkConnectionService = checkConnectionService;
            _connectionStringService = connectionStringService;
            _credentialsFileService = credentialsFileService;

            ApplyConnectionStringCommand = new ButtonCommand(OnApply);

            OnReset();
        }


        #region Методы

        private void OnApply()
        {
            _loggingService.Log("Начата процедура добавления способа подключения");

            string infoTitle = "Сообщение";
            string errorTitle = "Ошибка";
            try
            {
                bool error = false;
                string message = string.Empty;

                //проверка исходных данных
                _loggingService.Log("Проверка исходных данных");
                if (error = string.IsNullOrWhiteSpace(NewNameConnectionString)) message = "Не заполнено имя способа подключения";
                else if (error = string.IsNullOrWhiteSpace(IpDomainName)) message = "Не заполнена ссылка на сервер";
                else if (error = PortNumber < 1 || PortNumber > 65535) message = "Неверно заполнен порт сервера";
                else if (error = string.IsNullOrWhiteSpace(DatabaseName)) message = "Имя базы данных не заполнено";
                else if (error = string.IsNullOrWhiteSpace(SqlUsername)) message = "Не заполнено имя пользователя";

                if (error)
                {
                    _loggingService.Log($"Проверка исходных данных не пройдена: {message}");
                    _dialogService.ShowErrorDialog(errorTitle, message);
                    return;
                }
                else _loggingService.Log($"Проверка исходных данных пройдена");




                //генерация ConnectionString
                _loggingService.Log($"Создание ConnectionString");
                var databaseConnectionOption = new DatabaseConnectionOptions()
                {
                    IpDomainName = IpDomainName,
                    Port = PortNumber,
                    Database = DatabaseName,
                    Username = SqlUsername,
                    Encrypt = EncryptConnection,
                    TrustServerCertificate = TrustServerCertificate
                };
                databaseConnectionOption.SetPassword(_passwordService.GetPassword());
                var connectionString = _connectionStringService.GetConnectionString(databaseConnectionOption);

                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    _loggingService.Log($"Не удалось создать ConnectionString", LogLevel.Warning);
                    _dialogService.ShowErrorDialog(errorTitle, "Не удалось создать строку подключения");
                    return;
                }
                else _loggingService.Log($"ConnectionString получен");




                //проверка подключения и запись способа авторизации
                bool checkConnection = _checkConnectionService.CheckConnection(connectionString, out string connectionMessage);
                if (!checkConnection)
                {
                    _loggingService.Log($"Не удалось выполнить подключение к серверу: {connectionMessage}", LogLevel.Warning);
                    _dialogService.ShowErrorDialog(errorTitle, $"Не удалось выполнить подключение к серверу\nMessage: {connectionMessage}");
                    return;
                }

                _loggingService.Log($"Подключение к серверу выполнено успешно");
                _loggingService.Log($"Запись файла авторизации");
                var writeAuthRes = _credentialsFileService.WriteCredentials(_commandName, NewNameConnectionString, connectionString, out string fileWriteMessage);

                if (writeAuthRes == CredentialsResult.Success)
                {
                    _loggingService.Log($"Файл авторизации записан");
                    OnReset();
                    _dialogService.ShowDialog(infoTitle, $"Файл авторизации успешно записан, соединение с сервером установлено\n{connectionMessage}");
                    _visibleService.Close();
                }
                else if (writeAuthRes == CredentialsResult.Error)
                {
                    _loggingService.Log($"Не удалось записать файл авторизации: {fileWriteMessage}", LogLevel.Error);
                    _dialogService.ShowErrorDialog(errorTitle, $"Не удалось записать файл авторизации\n{fileWriteMessage}");
                    return;
                }
                else
                {
                    _loggingService.Log($"Не удалось записать файл авторизации: {fileWriteMessage}", LogLevel.Warning);
                    _dialogService.ShowErrorDialog(errorTitle, $"Не удалось записать файл авторизации\n{fileWriteMessage}");
                    return;
                }

            }
            catch (Exception ex)
            {
                _loggingService.Log($"В ходе выполнения операции возникла критическая ошибка: {ex.Message}", LogLevel.Error);
                _dialogService.ShowErrorDialog(errorTitle, $"В ходе выполнения операции возникла критическая ошибка.\n{ex.Message}");
                return;
            }
        }

        private void OnReset()
        {
            try
            {
                _loggingService.Log("Начат сброс интерфейса");
                NewNameConnectionString = string.Empty;
                IpDomainName = string.Empty;
                PortNumber = 0;
                DatabaseName = string.Empty;
                SqlUsername = string.Empty;
                _passwordService.ClearPassword();
                EncryptConnection = true;
                TrustServerCertificate = false;
                _loggingService.Log("Интерфейс сброшен");
            }
            catch (Exception ex)
            {
                _loggingService.Log($"Не удалось сбросить интефрейс: {ex.Message}", LogLevel.Error);
                _dialogService.ShowErrorDialog("Ошибка", $"Не удалось сбросить интефрейс.\n{ex.Message}");
                return;
            }
        }

        #endregion

    }
}
