using Aveva.ApplicationFramework.Presentation;
using PesAvevaAddin.Commands.Coordination.AvevaTaskManager.Infrastructure.TaskServices;
using PesAvevaAddin.Commands.Coordination.AvevaTaskManager.Views;
using PesAvevaAddin.Common.Authentication.StringAuthenticationServices.MssqlAuthenticationServices;
using PesAvevaAddin.Common.Aveva.ElementSelectionServices;
using PesAvevaAddin.Common.Aveva.ElementShowServices;
using PesAvevaAddin.Common.Aveva.ElementTreeServices;
using PesAvevaAddin.Common.Files.CredentialsFileServices;
using PesAvevaAddin.Common.Logging.LoggingServices;
using PesAvevaAddin.Common.Messaging.DialogServices;
using System;
using System.Windows.Forms.Integration;

namespace PesAvevaAddin.Commands.Coordination.AvevaTaskManager
{
    public class AvevaTaskManagerStartCommand : Command
    {
        private const string CommandName = "AvevaTaskManager";
        private readonly IDialogService _dialogService;

        public AvevaTaskManagerStartCommand(IDialogService avevaDialogSevice)
        {
            _dialogService = avevaDialogSevice;
            this.Key = $"Command.PesAvevaAddin.{CommandName}";
        }

        public override void Execute()
        {
            ILoggingService loggingService = new MsWindowsLocalLoggingService(CommandName);
            try
            {
                loggingService.Log("Команда запущена");


                loggingService.Log("Получение данных авторизации");
                MssqlAuthenticationService auth = new MssqlAuthenticationService(loggingService);
                var authResult = auth.GetFileAuthentication(CommandName, out string authFileName, out string authMessage);

                if (!authResult)
                {
                    loggingService.Log("Авторизация была завершена с ошибкой или пользователь не авторизовался", LogLevel.Warning);
                    return;
                }

                IElementSelectionService selectionService = new AvevaSelectionService();
                ICredentialsFileService credentialsFileService = new MsWindowsCredentialsFileService();
                ITaskService taskService = new MssqlTaskService(CommandName, authFileName, credentialsFileService);
                IElementSelectionService elementSelectionService = new AvevaSelectionService();
                IElementTreeService elementTreeService = new AvevaTreeService();
                IElementShowService elementShowService = new AvevaElementShowService(elementTreeService);

                loggingService.Log("Логирование и управление передается в немодальное окно");
                var mainView = new MainView(loggingService, taskService, elementSelectionService, elementShowService, null);


                //без этого вводить значения с клавиатуры в немодальные окна не получится
                ElementHost.EnableModelessKeyboardInterop(mainView);


                mainView.Show();
            }
            catch (Exception ex)
            {
                loggingService.Log($"Команда завершена с ошибкой: {ex.Message}");
                _dialogService.ShowErrorDialog("Ошибка", $"В ходе выполнения команды возникла критическая ошибка\n{ex.Message}");
            }
        }
    }
}
