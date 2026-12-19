namespace PesAvevaAddin.Common.Aveva.ElementSelectionServices
{
    public interface IElementSelectionService
    {
        SelectionResults PickElement(string prompt, out int[] selectedElementReference, out string message);
    }
}
