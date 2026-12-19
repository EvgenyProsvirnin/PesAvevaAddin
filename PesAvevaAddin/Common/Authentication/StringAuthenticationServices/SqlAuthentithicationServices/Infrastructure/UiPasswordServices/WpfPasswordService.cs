using System;
using System.Windows.Controls;

namespace PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Infrastructure.UiPasswordServices
{
    public class WpfPasswordService : IPasswordService
    {
        private readonly PasswordBox _passwordBox;
        public WpfPasswordService(PasswordBox passwordBox)
        {
            _passwordBox = passwordBox ?? throw new ArgumentNullException(nameof(passwordBox));
        }

        public void ClearPassword()
        {
            _passwordBox.Clear();
        }

        public string GetPassword()
        {
            return _passwordBox.Password;
        }
    }
}
