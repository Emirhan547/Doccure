using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Areas.Admin.ViewComponents;

public sealed class _AdminLayoutTopbarComponentPartial : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View("~/Areas/Admin/Views/Shared/Components/_AdminLayoutTopbarComponentPartial/Default.cshtml");
    }
}
