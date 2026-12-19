using PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Infrastructure.CheckConnectionServices;
using PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Infrastructure.ConnectionStringServices;
using PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.ViewModels;
using PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Views;
using PesAvevaAddin.Common.Files.CredentialsFileServices;
using PesAvevaAddin.Common.Logging.LoggingServices;
using System;

namespace PesAvevaAddin.Common.Authentication.StringAuthenticationServices.MssqlAuthenticationServices
{
    public class MssqlAuthenticationService : IStringAuthenticationService
    {
        private const string ServiceName = "MssqlAuthorizationService";
        private readonly ILoggingService _loggingService;
        private readonly ICheckConnectionService _checkConnectionService;
        private readonly ICredentialsFileService _credentialsFileService;
        private readonly IConnectionStringService _connectionStringService;


        public MssqlAuthenticationService(ILoggingService externalLoggingService = null, ICheckConnectionService checkConnectionService = null,
            ICredentialsFileService credentialsFileService = null, IConnectionStringService connectionStringService = null)
        {
            _loggingService = externalLoggingService ?? new MsWindowsLocalLoggingService(ServiceName);
            _checkConnectionService = checkConnectionService ?? new MssqlCheckConnectionService();
            _credentialsFileService = credentialsFileService ?? new MsWindowsCredentialsFileService();
            _connectionStringService = connectionStringService ?? new MssqlConnectionStringService();
        }

        public bool GetFileAuthentication(string commandName, out string fileName, out string message)
        {
            _loggingService.Log($"запущен сервис авторизации для команды {commandName}");


            _loggingService.Log($"Создание основного окна для авторизации {commandName}");
            var mainWindow = new ConnectionStringSelectionView(commandName, _loggingService, _checkConnectionService, _credentialsFileService);

            _loggingService.Log($"Начало Flow авторизации {commandName}");
            while (true)
            {
                _loggingService.Log($"Открытие основного окна {commandName}");
                mainWindow.ShowDialog();

                if(mainWindow.ViewModel.FileSelectionViewStatus == FileSelectionViewStatus.NotSelected)
                {
                    message = "Пользователь ничего не выбрал";
                    fileName = string.Empty;

                    _loggingService.Log($"{message} {commandName}", LogLevel.Warning);
                    return false;
                }

                else if(mainWindow.ViewModel.FileSelectionViewStatus == FileSelectionViewStatus.AuthFileSelected)
                {
                    message = "файл авторизации выбран";
                    fileName = mainWindow.ViewModel.SelectedFileName;
                    _loggingService.Log($"{message} {commandName}");
                    return true;
                }

                else if (mainWindow.ViewModel.FileSelectionViewStatus == FileSelectionViewStatus.OnCreateAuthFile)
                {
                    _loggingService.Log($"Создание окна для добавления авторизации {commandName}");
                    var creationAuthWindow = new ConnectionStringCreationView(commandName, _loggingService, _checkConnectionService,
                        _connectionStringService, _credentialsFileService);

                    creationAuthWindow.ShowDialog();
                    _loggingService.Log($"Добавление завершено {commandName}");
                }

                _loggingService.Log($"Обновление основного окна для авторизации {commandName}");
                mainWindow.ViewModel.OnUpdate();
            }
        }
    }
}
