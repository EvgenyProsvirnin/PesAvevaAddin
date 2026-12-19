using PesAvevaAddin.Commands.Coordination.AvevaTaskManager.Infrastructure.TaskServices;
using PesAvevaAddin.Commands.Coordination.AvevaTaskManager.ViewModels;
using PesAvevaAddin.Common.Aveva.ElementSelectionServices;
using PesAvevaAddin.Common.Aveva.ElementShowServices;
using PesAvevaAddin.Common.Logging.LoggingServices;
using PesAvevaAddin.Common.Messaging.DialogServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;


namespace PesAvevaAddin.Commands.Coordination.AvevaTaskManager.Views
{
    /// <summary>
    /// Логика взаимодействия для MainView.xaml
    /// </summary>
    public partial class MainView : Window
    {
        private readonly IDialogService wpfDialogService;
        public MainView(ILoggingService loggingService, ITaskService taskService,
            IElementSelectionService elementSelectionService, IElementShowService elementShowService,
            IDialogService wpfDialogService = null)
        {
            if (wpfDialogService == null) wpfDialogService = new WpfDialogService(this);

            InitializeComponent();
            DataContext = new MainViewModel(wpfDialogService, loggingService, taskService, elementSelectionService, elementShowService);
            this.wpfDialogService = wpfDialogService;
        }
    }
}
