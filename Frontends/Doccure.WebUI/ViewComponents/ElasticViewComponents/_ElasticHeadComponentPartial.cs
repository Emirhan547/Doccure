using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.ViewComponents.ElasticViewComponents
{
    public class _ElasticHeadComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
