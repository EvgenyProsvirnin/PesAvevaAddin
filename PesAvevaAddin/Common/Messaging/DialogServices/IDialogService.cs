namespace PesAvevaAddin.Common.Messaging.DialogServices
{
    public interface IDialogService
    {
        void ShowErrorDialog(string title, string text);
        void ShowDialog(string title, string text);
        bool ShowDialogWithApprove(string title, string text);
    }
}
