using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.ViewComponents.ElasticViewComponents
{
    public class _ElasticScriptComponentPartial: ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    
    }
}
