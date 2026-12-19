using Aveva.Core.Database;
using System;

namespace PesAvevaAddin.Common.Aveva.ElementTreeServices
{
    public class AvevaTreeService : IElementTreeService
    {
        private const string ElementNotFoundedMessage = "Элемента не существует в модели";
        private const string SiteNotFoundedMessage = "SITE не найден";
        private const string SuccessMessage = "Success";

        private const string WorldShortNameType = "WORL";
        private const string SiteShortNameType = "SITE";

        public bool GetSite(int[] elementReference, out int[] siteReference, out string message)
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
                    siteReference = null;
                    message = ElementNotFoundedMessage;
                    return false;
                }

                //получаем SITE
                DbElement currentElement = element;
                while (true)
                {
                    if (currentElement.ElementType.ShortName == SiteShortNameType)
                    {
                        siteReference = currentElement.Ref;
                        message = SuccessMessage;
                        return true;
                    }

                    if (currentElement.ElementType.ShortName == WorldShortNameType)
                    {
                        siteReference = null;
                        message = SiteNotFoundedMessage;
                        return false;
                    }

                    currentElement = currentElement.Owner;
                }

            }
            catch (Exception ex)
            {
                siteReference = null;
                message = ex.Message;
                return false;
            }
        }
    }
}
