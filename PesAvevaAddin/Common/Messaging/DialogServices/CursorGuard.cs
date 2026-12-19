using System;
using System.Runtime.InteropServices;

namespace PesAvevaAddin.Common.Messaging.DialogServices
{
    /// <remarks>
    /// Описание решения:
    /// WPF-окна работают как обычно.Там вызываются MessageBox из System.Windows с передачей туда Window
    /// С работой с Aveva все гораздо сложнее:
    /// Во первых там нужно использовать MessageBox из System.Windows.Forms, чтобы модальное окно знало свой хост.
    /// Во-вторых если просто так вызвать MessageBox, то курсор исчезнет и попасть по кнопкам будет крайне проблематично.
    /// Если попробовать назначить дефолтный курсор в _windowManager.MainForm (это обычная WindowsForm), то ничего не сработает.
    /// Поэтому был сделан CursorGuard, который работает через api win32.
    /// Он при создании показывает курсор, а при вызове Dispose() возвращает все как было, чтобы не ломать логику Aveva
    /// </remarks>
    internal sealed class CursorGuard : IDisposable
    {
        [DllImport("user32.dll")] private static extern int ShowCursor(bool bShow);

        private const int MaxCursorIncrements = 100;

        private int _increments;

        private bool _isDisposed = false;

        public CursorGuard()
        {
            int count = ShowCursor(true);
            _increments = 1;

            while (count < 0 && _increments < MaxCursorIncrements)
            {
                count = ShowCursor(true);
                _increments++;
            }
        }

        public void Dispose()
        {
            if (_isDisposed) return;

            for (int i = 0; i < _increments; i++)
                ShowCursor(false);

            _isDisposed = true;
        }
    }
}