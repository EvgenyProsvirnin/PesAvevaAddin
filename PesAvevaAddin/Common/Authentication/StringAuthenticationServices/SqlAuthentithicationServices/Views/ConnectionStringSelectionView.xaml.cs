using PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Infrastructure.CheckConnectionServices;
using PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Infrastructure.ConnectionStringServices;
using PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Infrastructure.UiPasswordServices;
using PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.ViewModels;
using PesAvevaAddin.Common.Files.CredentialsFileServices;
using PesAvevaAddin.Common.Logging.LoggingServices;
using PesAvevaAddin.Common.Messaging.DialogServices;
using PesAvevaAddin.Common.MVVM.ViewVisibleServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Views
{
    /// <summary>
    /// Логика взаимодействия для ConnectionStringSelectionView.xaml
    /// </summary>
    public partial class ConnectionStringSelectionView : Window
    {
        public ConnectionStringSelectionViewModel ViewModel { get; private set; }

        public ConnectionStringSelectionView(string commandName, ILoggingService loggingService,
            ICheckConnectionService checkConnectionService, ICredentialsFileService credentialsFileService,
            IDialogService dialogService = null, IVisibleService visibleService = null)
        {
            InitializeComponent();
            if (dialogService == null) dialogService = new WpfDialogService(this);
            if (visibleService == null) visibleService = new ModalViewVisibleService(this);
            
            ViewModel = new ConnectionStringSelectionViewModel(commandName, loggingService, visibleService, dialogService, credentialsFileService, checkConnectionService);
            DataContext = ViewModel;
        }
    }
}
