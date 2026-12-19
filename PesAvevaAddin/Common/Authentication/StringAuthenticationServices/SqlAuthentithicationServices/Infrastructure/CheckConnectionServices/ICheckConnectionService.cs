using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Infrastructure.CheckConnectionServices
{
    public interface ICheckConnectionService
    {
        bool CheckConnection(string connectionString, out string message);
    }
}
