using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PesAvevaAddin.Common.MVVM.ViewVisibleServices
{
    public class ModalViewVisibleService : IVisibleService
    {
        private readonly Window _window;
        private bool _isClosed;
        public ModalViewVisibleService(Window window)
        {
            _window = window ?? throw new ArgumentNullException(nameof(window));
            _window.Closed += (a, b) => _isClosed = true;
        }
        public void Close()
        {
            if (!CanInteract()) return;
            if (_isClosed) return;

            _window.Close();
        }

        public void Hide()
        {
            if (!CanInteract()) return;
            if (_isClosed) return;
            if (!_window.IsVisible) return;

            _window.Hide();
        }

        public void Show()
        {
            if (!CanInteract()) return;
            if (_isClosed) return;
            if (_window.IsVisible) return;

            _window.ShowDialog();
        }

        private bool CanInteract()
        {
            return !_window.Dispatcher.HasShutdownStarted &&
                   !_window.Dispatcher.HasShutdownFinished;
        }

    }
}
