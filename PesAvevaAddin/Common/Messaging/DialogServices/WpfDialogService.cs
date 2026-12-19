using System;
using System.Windows;

namespace PesAvevaAddin.Common.Messaging.DialogServices
{
    public class WpfDialogService : IDialogService
    {
        private readonly Window _window;

        /// <summary>
        /// Создает сервис для создания модальных диалогов при работе с WPF
        /// </summary>
        public WpfDialogService(Window window)
        {
            if (window == null)
                throw new ArgumentNullException(nameof(window));

            _window = window;
        }

        public void ShowDialog(string title, string text)
        {
            MessageBox.Show(_window, text, title, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public bool ShowDialogWithApprove(string title, string text)
        {
            return MessageBox.Show(_window, text, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
        }

        public void ShowErrorDialog(string title, string text)
        {
            MessageBox.Show(_window, text, title, MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
    
}
