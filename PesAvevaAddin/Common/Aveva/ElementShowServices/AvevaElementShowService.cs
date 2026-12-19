using Aveva.Core.Database;
using PesAvevaAddin.Common.Aveva.ElementTreeServices;
using System;
using PmlCommand = Aveva.Core.Utilities.CommandLine.Command;

namespace PesAvevaAddin.Common.Aveva.ElementShowServices
{
    public class AvevaElementShowService : IElementShowService
    {
        private readonly IElementTreeService _elementTreeService;
        
        private const string SuccessMessage = "Success";
        private const string ElementNotFoundedMessage = "Элемента не существует в модели";

        private const string PmlAddElementOnView = "!!addelementthreedview";
        private const string PmlZoomElement= "!!lookthroughelement";


        public AvevaElementShowService(IElementTreeService elementTreeService)
        {
            _elementTreeService = elementTreeService;
        }


        public bool ShowElement(int[] elementReference, bool zoomToFit, bool addSiteOnView, out string message)
        {
            try
            {
                //получаем элемент
                DbElement element = null;
                try
                {
                    element = DbElement.GetElement(elementReference);
                }
                catch
                {
                    message = ElementNotFoundedMessage;
                    return false;
                }

                //показываем площадку
                if (addSiteOnView)
                {
                    var siteResult = _elementTreeService.GetSite(elementReference, out int[] siteReference, out string siteMessage);
                    if (!siteResult)
                    {
                        message = siteMessage;
                        return false;
                    }

                    var siteCommand = PmlCommand.CreateCommand($"{PmlAddElementOnView}('={siteReference[0]}/{siteReference[1]}')");
                    if (!siteCommand.RunInPdms())
                    {
                        message = $"{siteCommand.Error.MessageText()}";
                        return false;
                    }
                }

                //зуммируем элемент
                if (zoomToFit)
                {
                    var zoomResult = ZoomToFit(elementReference, out string zoomMessage);
                    if (!zoomResult)
                    {
                        message = zoomMessage;
                        return false;
                    }
                }

                //выбираем элемент
                CurrentElement.Element = element;

                message = SuccessMessage;
                return true;

            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }

        public bool ZoomToFit(int[] elementReference, out string message)
        {
            try
            {
                var zoomCommand = PmlCommand.CreateCommand($"{PmlZoomElement}('={elementReference[0]}/{elementReference[1]}')");
                if (!zoomCommand.RunInPdms())
                {
                    message = $"{zoomCommand.Error.MessageText()}";
                    return false;
                }

                message = SuccessMessage;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }
    }
}
