namespace PesAvevaAddin.Common.Aveva.ElementTreeServices
{
    public interface IElementTreeService
    {
        bool GetSite(int[] elementReference, out int[] siteReference, out string message);
    }
}
