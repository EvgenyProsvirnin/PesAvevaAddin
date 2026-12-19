using PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Models;
using System;
using System.Data.SqlClient;

namespace PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Infrastructure.ConnectionStringServices
{
    public class MssqlConnectionStringService : IConnectionStringService
    {
        public string GetConnectionString(DatabaseConnectionOptions options)
        {
            if (options == null)
                throw new ArgumentNullException(nameof(options));

            var password = options.TakePassword();

            if (string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException("Database password is not specified.");

            var builder = new SqlConnectionStringBuilder
            {
                DataSource = $"{options.IpDomainName},{options.Port}",
                InitialCatalog = options.Database,
                UserID = options.Username,
                Password = password,
                Encrypt = options.Encrypt,
                TrustServerCertificate = options.TrustServerCertificate,
                IntegratedSecurity = false
            };

            return builder.ConnectionString;
        }
    }
}
