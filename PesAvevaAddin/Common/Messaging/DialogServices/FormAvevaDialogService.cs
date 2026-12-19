using Aveva.ApplicationFramework.Presentation;
using System;
using System.Windows.Forms;

namespace PesAvevaAddin.Common.Messaging.DialogServices
{
    [Obsolete("Это демонстрационный сервис. Используйте AvevaDialogService.")]
    public class FormAvevaDialogService : IDialogService
    {
        private readonly IWindowManager _windowManager;

        /// <summary>
        /// Создает сервис для создания модальных диалогов при работе с Aveva UI.
        /// Данная реализация необходима для демонстрации неправильной работы MessageBox.
        /// Используйте вместо нее AvevaDialogService.
        /// </summary>
        public FormAvevaDialogService(IWindowManager windowManager)
        {
            if (windowManager == null)
                throw new ArgumentNullException(nameof(windowManager));

            
            _windowManager = windowManager;
        }

        public void ShowDialog(string title, string text)
        {
            MessageBox.Show(_windowManager.MainForm, text, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public bool ShowDialogWithApprove(string title, string text)
        {
            var result = MessageBox.Show(_windowManager.MainForm, text, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            return result == DialogResult.Yes;
        }

        public void ShowErrorDialog(string title, string text)
        {
            MessageBox.Show(_windowManager.MainForm, text, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
