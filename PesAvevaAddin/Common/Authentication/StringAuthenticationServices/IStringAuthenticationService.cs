namespace PesAvevaAddin.Common.Authentication.StringAuthenticationServices
{
    public interface IStringAuthenticationService
    {
        bool GetFileAuthentication(string commandName, out string fileName, out string message);
    }
}
