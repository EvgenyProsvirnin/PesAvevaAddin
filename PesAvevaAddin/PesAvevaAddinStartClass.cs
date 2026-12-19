using Aveva.ApplicationFramework;
using Aveva.ApplicationFramework.Presentation;
using PesAvevaAddin.Commands.Coordination.AvevaTaskManager;
using PesAvevaAddin.Commands.UiExamples;
using PesAvevaAddin.Common.Aveva.ElementSelectionServices;
using PesAvevaAddin.Common.Logging.LoggingServices;
using PesAvevaAddin.Common.Messaging.DialogServices;
using System;

namespace PesAvevaAddin
{
    public class PesAvevaAddinStartClass : IAddinInjected
    {
        //команды HelloWorld
        private Command _problemAndSolutionUi;



        //команды координации
        private Command _avevaTaskManagerCommand;




        //интерфейсы Aveva
        private IWindowManager _windowManager;
        private ICommandManager _commandManager;



        //интерфейсы PesAvevaAddin
        private ILoggingService _loggingService;
        private IDialogService _formDialogService;
        private IDialogService _dialogService;
        private IDialogService _nativeDialogService;



        //вкладка PesAvevaAddin
        private RibbonTab PesAvevaAddinTab = null;

        public string Name => "PesAvevaAddin";
        public string Description => "Кастомизация Aveva";

        public void Start(IDependencyResolver resolver)
        {
            try
            {
                _loggingService = new MsWindowsLocalLoggingService(Name);
                _loggingService.Log("Плагин запущен");



                _loggingService.Log("Извлечение интерфейсов Aveva");
                _windowManager = resolver.GetImplementationOf<IWindowManager>();
                _commandManager = resolver.GetImplementationOf<ICommandManager>();




                _loggingService.Log("Создание сервисов");
                _formDialogService = new FormAvevaDialogService(_windowManager);
                _dialogService = new AvevaDialogService(_windowManager);
                _nativeDialogService = new NativeAvevaDialogService(_windowManager);

                _loggingService.Log("Создание команд HelloWorld");
                _problemAndSolutionUi = new ProblemAndSolutionUiStartCommand(_formDialogService, _dialogService, _nativeDialogService);


                _loggingService.Log("Создание команд координации");
                _avevaTaskManagerCommand = new AvevaTaskManagerStartCommand(_dialogService);



                _loggingService.Log("Регистрация команд координации");
                _commandManager.Commands.Add(_avevaTaskManagerCommand);


                _windowManager.WindowLayoutLoaded += OnCreateUI;
            }
            catch (Exception ex)
            {
                _loggingService.Log(ex.Message, LogLevel.Error);
                throw;
            }
        }

        public void Start(ServiceManager serviceManager) { }

        public void Stop() { }


        private void OnCreateUI(object sender, EventArgs e)
        {
            _windowManager.WindowLayoutLoaded -= OnCreateUI;
            try
            {
                _loggingService.Log("Начало создание интерфейса");

                CreateTabUI();
                CreateProblemUI();
                CreateCoordinationUI();

                _loggingService.Log("Создание интерфейса завершено");
            }
            catch
            {
                _loggingService.Log("Создание интерфейса завершено с ошибкой", LogLevel.Error);
                throw;
            }
        }

        private void CreateTabUI()
        {
            try
            {
                _loggingService.Log("Добавление вкладки в UI");

                PesAvevaAddinTab = _windowManager.CommandBarManager.Ribbon.RibbonTabs.AddRibbonTab(Name);

                _loggingService.Log("Добавление вкладки в UI завершено");
            }
            catch (Exception ex)
            {
                _loggingService.Log(ex.Message, LogLevel.Error);
                throw;
            }
        }


        private void CreateProblemUI()
        {
            try
            {
                _loggingService.Log("Добавление команд UiProblem в UI");

                //создаем группу инструментов
                var uiProblemGroup = PesAvevaAddinTab.Groups.AddRibbonTabGroup("UiProblem");

                //создаем кнопки
                var problemInMessageBox = _windowManager.CommandBarManager.RootTools.
                    AddButtonTool("Button.PesAvevaAddin.ProblemInUi.ProblemInMessageBox", "Problem in MessageBox", null, _problemAndSolutionUi);

                //добавляем кнопки координации
                var problemTool = uiProblemGroup.Tools.AddTool(problemInMessageBox.Key);

                _loggingService.Log("Добавление команд UiProblem в UI завершено");
            }
            catch (Exception ex)
            {
                _loggingService.Log(ex.Message, LogLevel.Error);
                throw;
            }
        }


        private void CreateCoordinationUI()
        {
            try
            {
                _loggingService.Log("Добавление команд координации в UI");


                //создаем группу инструментов координации
                var coordinationGroup = PesAvevaAddinTab.Groups.AddRibbonTabGroup("Coordination");

                //создаем кнопки кооординации
                var avevaTaskManagerButton = _windowManager.CommandBarManager.RootTools.
                    AddButtonTool("Button.PesAvevaAddin.Coordination.AvevaTaskManager", "AvevaTaskManager", null, _avevaTaskManagerCommand);


                //добавляем кнопки координации
                var avevaTaskManagerTool = coordinationGroup.Tools.AddTool(avevaTaskManagerButton.Key);


                _loggingService.Log("Добавление команд координации в UI завершено");
            }
            catch (Exception ex)
            {
                _loggingService.Log(ex.Message, LogLevel.Error);
                throw;
            }
        }
    }
}
