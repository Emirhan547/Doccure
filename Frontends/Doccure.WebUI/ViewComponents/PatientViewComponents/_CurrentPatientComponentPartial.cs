using Doccure.WebUI.Services.QueueServices;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.ViewComponents;

public sealed class _CurrentPatientComponentPartial(IQueueService queueService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(CancellationToken cancellationToken = default)
    {
        var currentPatient = await queueService.GetCurrentAsync(cancellationToken);
        return View(currentPatient);
    }
}
