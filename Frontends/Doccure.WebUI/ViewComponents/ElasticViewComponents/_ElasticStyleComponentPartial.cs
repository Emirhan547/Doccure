using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.ViewComponents.ElasticViewComponents
{
    public class _ElasticStyleComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
