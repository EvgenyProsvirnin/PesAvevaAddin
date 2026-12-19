namespace PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Infrastructure.UiPasswordServices
{
    public interface IPasswordService
    {
        string GetPassword();
        void ClearPassword();
    }
}
