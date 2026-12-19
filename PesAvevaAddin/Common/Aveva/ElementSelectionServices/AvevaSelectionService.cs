using Aveva.Core.Database;
using System;
using PmlCommand = Aveva.Core.Utilities.CommandLine.Command;

namespace PesAvevaAddin.Common.Aveva.ElementSelectionServices
{
    public class AvevaSelectionService : IElementSelectionService
    {
        private const string PrintErrorMessage = "Не удалось вывести в командную строку сообщение.";
        private const string PmlErrorMessage = "Не выполнить pml скрипт";
        private const string CurrentElementInvalidNullMessage = "Текущий элемент является null или является невалидным";
        private const string UserCancelOperationMessage = "Пользователь отменил выполнение операции";
        private const string SuccessMessage = "Success";

        private const string PmlElementPick = "!!customelementpick()";
        private const string DefaultEndPickPmlCommand = "$p end selection";
        private const string WorldShortNameType = "WORL"; //в случае отмены пользователем PML скрипт ставит выбранный элемент в WORL

        public SelectionResults PickElement(string prompt, out int[] selectedElementReference, out string message)
        {
            try
            {
                var printPromptCmd = PmlCommand.CreateCommand($"$p {prompt}");
                if (!printPromptCmd.RunInPdms())
                {
                    message = $"{PrintErrorMessage}: {printPromptCmd.Error.MessageText()}";
                    selectedElementReference = null;
                    return SelectionResults.Error;
                }


                var pickCmd = PmlCommand.CreateCommand(PmlElementPick);

                //пикаем элемент
                if (!pickCmd.RunInPdms())
                {
                    message = $"{PmlErrorMessage}: {pickCmd.Error.MessageText()}";
                    selectedElementReference = null;
                    return SelectionResults.Error;
                }


                PmlCommand printEndCmd = PmlCommand.CreateCommand(DefaultEndPickPmlCommand);
                if (!printEndCmd.RunInPdms())
                {
                    message = $"{PrintErrorMessage}: {printEndCmd.Error.MessageText()}";
                    selectedElementReference = null;
                    return SelectionResults.Error;
                }

                //получаем элемент
                DbElement picked = CurrentElement.Element;
                if (picked == null || !picked.IsValid)
                {
                    message = $"{CurrentElementInvalidNullMessage}";
                    selectedElementReference = null;
                    return SelectionResults.Error;
                }

                //PML скрипт сбрасывает !!CE на WORL (если пользователь отменил выбор, то выбранный элемент будет WORL)
                if (picked.ElementType.ShortName == WorldShortNameType)
                {
                    message = UserCancelOperationMessage;
                    selectedElementReference = null;
                    return SelectionResults.Canceled;
                }

                message = SuccessMessage;
                selectedElementReference = picked.Ref;
                return SelectionResults.Success;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                selectedElementReference = null;
                return SelectionResults.Error;
            }
        }
    }
}
