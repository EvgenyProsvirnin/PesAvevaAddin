using System.Collections.Generic;

namespace PesAvevaAddin.Common.Aveva.ElementShowServices
{
    public interface IElementShowService
    {
        bool ShowElement(int[] elementReference, bool zoomToFit, bool addSiteOnView, out string message);
        bool ZoomToFit(int[] elementReference, out string message);
    }
}
