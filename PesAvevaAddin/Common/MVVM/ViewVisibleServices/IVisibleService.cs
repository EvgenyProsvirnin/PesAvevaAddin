using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PesAvevaAddin.Common.MVVM.ViewVisibleServices
{
    public interface IVisibleService
    {
        void Hide();
        void Show();
        void Close();
    }
}
