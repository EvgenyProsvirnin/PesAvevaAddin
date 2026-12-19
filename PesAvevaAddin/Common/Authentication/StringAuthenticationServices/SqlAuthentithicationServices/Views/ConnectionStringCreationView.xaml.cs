using PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Infrastructure.CheckConnectionServices;
using PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Infrastructure.ConnectionStringServices;
using PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Infrastructure.UiPasswordServices;
using PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.ViewModels;
using PesAvevaAddin.Common.Files.CredentialsFileServices;
using PesAvevaAddin.Common.Logging.LoggingServices;
using PesAvevaAddin.Common.Messaging.DialogServices;
using PesAvevaAddin.Common.MVVM.ViewVisibleServices;
using System.Windows;

namespace PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Views
{
    /// <summary>
    /// Логика взаимодействия для ConnectionStringCreationView.xaml
    /// </summary>
    public partial class ConnectionStringCreationView : Window
    {
        public ConnectionStringCreationView(string commandName, ILoggingService loggingService,
            ICheckConnectionService checkConnectionService, IConnectionStringService connectionStringService, ICredentialsFileService credentialsFileService,
            IDialogService dialogService = null, IPasswordService passwordService = null, IVisibleService visibleService = null)
        {
            InitializeComponent();

            if (dialogService == null) dialogService = new WpfDialogService(this);
            if (passwordService == null) passwordService = new WpfPasswordService(UserPassword);
            if (visibleService == null) visibleService = new ModalViewVisibleService(this);

            var viewModel = new ConnectionStringCreationViewModel(commandName, dialogService, loggingService, passwordService, visibleService,
                checkConnectionService, connectionStringService, credentialsFileService);

            DataContext = viewModel;
        }
    }
}
