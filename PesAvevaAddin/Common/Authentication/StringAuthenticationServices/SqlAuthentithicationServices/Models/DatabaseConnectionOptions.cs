using PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Infrastructure.UiPasswordServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Models
{
    public class DatabaseConnectionOptions
    {

        public string IpDomainName { get; set; }
        public int Port { get; set; }
        public string Database { get; set; }
        public string Username { get; set; }
        
        private string _password;
        public void SetPassword(string password)
        {
            Interlocked.Exchange(ref _password, password);
        }

        public string TakePassword()
        {
            return Interlocked.Exchange(ref _password, null);
        }

        public bool Encrypt { get; set; }
        public bool TrustServerCertificate { get; set; }
    }
}
