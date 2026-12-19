using Aveva.ApplicationFramework.Presentation;
using System;
using System.Windows.Forms;

namespace PesAvevaAddin.Common.Messaging.DialogServices
{
    public class AvevaDialogService : IDialogService
    {
        private readonly IWindowManager _windowManager;

        /// <summary>
        /// Создает сервис для создания модальных диалогов при работе с Aveva UI.
        /// </summary>
        public AvevaDialogService(IWindowManager windowManager)
        {
            if (windowManager == null)
                throw new ArgumentNullException(nameof(windowManager));

            _windowManager = windowManager;
        }

        public void ShowDialog(string title, string text)
        {
            using (new CursorGuard())
            {
                MessageBox.Show(_windowManager.MainForm, text, title,MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public bool ShowDialogWithApprove(string title, string text)
        {
            using (new CursorGuard())
            {
                var result = MessageBox.Show(_windowManager.MainForm, text, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                return result == DialogResult.Yes;
            }
        }

        public void ShowErrorDialog(string title, string text)
        {
            using (new CursorGuard())
            {
                MessageBox.Show(_windowManager.MainForm, text, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

}