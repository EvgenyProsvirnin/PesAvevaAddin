using PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Models;

namespace PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Infrastructure.ConnectionStringServices
{
    public interface IConnectionStringService
    {
        string GetConnectionString(DatabaseConnectionOptions databaseConnectionOptions);
    }
}
