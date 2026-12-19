using Aveva.ApplicationFramework.Presentation;
using PesAvevaAddin.Common.Aveva.ElementSelectionServices;
using PesAvevaAddin.Common.Logging.LoggingServices;
using PesAvevaAddin.Common.Messaging.DialogServices;
using System;

namespace PesAvevaAddin.Commands.UiExamples
{
    public class ProblemAndSolutionUiStartCommand : Command
    {
        private const string CommandName = "ProblemAndSolutionUi";
        private readonly IDialogService _formDialogService;
        private readonly IDialogService _workaroundDialogService;
        private readonly IDialogService _nativeDialogService;

        public ProblemAndSolutionUiStartCommand(IDialogService formDialogService, IDialogService workaroundDialogService, 
            IDialogService nativeDialogService)
        {
            this.Key = $"Command.PesAvevaAddin.{CommandName}";
            _formDialogService = formDialogService;
            _workaroundDialogService = workaroundDialogService;
            _nativeDialogService = nativeDialogService;
        }


        public override void Execute()
        {
            ILoggingService loggingService = new MsWindowsLocalLoggingService(CommandName);
            var selectionService = new AvevaSelectionService();

            try
            {
                loggingService.Log("Команда запущена");


                string messageIntro = "Для каждого приложения показ модального MessageBox является элементарной вещью.\n" +
                                      "Но именно в платформе Aveva e3d 2.1 тут начинаются проблемы.\n" +
                                      "Подход взаимодействия с UI заключается в вызове PML команд из кода C# и получения в C# результата работы PML-скрипта." +
                                      "И именно в этот момент в UI Aveva что-то ломается.\n" +
                                      "Сейчас будет вызван метод, который запустит интерактивный выбор элементов в Aveva.\n" +
                                      "Ничего выбирать не нужно просто нажмите esc.";
                _workaroundDialogService.ShowDialog("Сообщение", messageIntro);
                selectionService.PickElement("Выберите элемент", out _, out _);


                string messageGood = "Как вы видите в этом MessageBox курсор отображается.\n" +
                                     "Перед показом MessageBox необходимо поднять счетчик ShowCursor через win32 API.\n" +
                                     "И тогда курсор появится. За все это отвечает CursorGuard.\n" +
                                     "Сейчас выбор элементов будет запущен повторно, ничего не выбирайте и нажмите esc.";
                _workaroundDialogService.ShowDialog("Сообщение", messageGood);
                selectionService.PickElement("Выберите элемент", out _, out _);

                string messageNative = "Сейчас вы видите перед собой нативный для Aveva MessageBoxEx.\n" +
                                       "Как вы могли заметить, то ваш курсор исчез. Попробуйте закрыть его.\n" +
                                       "После закрытия окна будет вызван еще один интерактивный выбор, \n" +
                                       "где нужно просто нажать esc.";
                _nativeDialogService.ShowDialog("Сообщение", messageNative);
                selectionService.PickElement("Выберите элемент", out _, out _);


                string messageForm = "Сейчас вы видите MessageBox из Windows Forms.\n" +
                                     "Тут ситуация аналогичная. Мы не видим курсор.\n" +
                                     "И именно для решения всех перечисленных проблем был разработан CursorGuard.\n" +
                                     "Посмотреть его реализацию можно в этом пространстве имен:\n" +
                                     "PesAvevaAddin.Common.Messaging.DialogServices";
                _formDialogService.ShowDialog("Сообщение", messageForm);


                loggingService.Log("Команда завершена");
            }
            catch (Exception ex)
            {
                loggingService.Log($"Команда завершена с ошибкой: {ex.Message}", LogLevel.Error);
            }
        }
    }
}
