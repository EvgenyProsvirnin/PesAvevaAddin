using System.Collections.Generic;
namespace PesAvevaAddin.Common.Files.CredentialsFileServices
{
    public interface ICredentialsFileService
    {
        CredentialsResult WriteCredentials(string commandName, string fileName, string content, out string message);
        CredentialsResult GetCredentials(string commandName, string fileName, out string result, out string message);
        CredentialsResult GetCredentialFileNames(string commandName, out List<string> results, out string message);
        CredentialsResult RemoveCredential(string commandName, string fileName, out string message);
    }
}
