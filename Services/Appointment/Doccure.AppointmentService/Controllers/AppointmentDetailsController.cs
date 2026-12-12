using Doccure.Appointment.Application.Features.AppointmentDetails.Commands.CreateAppointmentDetail;
using Doccure.Appointment.Application.Features.AppointmentDetails.Commands.UpdateAppointmentDetail;
using Doccure.Appointment.Application.Features.AppointmentDetails.Queries.GetAppointmentDetail;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.AppointmentService.Controllers;

[Authorize(Policy = "AdminOrDoctor")]
[Route("api/[controller]")]
[ApiController]
public sealed class AppointmentDetailsController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateAppointmentDetail(
        [FromBody] CreateAppointmentDetailCommand command,
        CancellationToken cancellationToken)
    {
        await sender.Send(command, cancellationToken);
        return Ok("Ekleme başarılı");
    }

    [HttpGet]
    public async Task<IActionResult> GetAppointmentDetail(
        [FromQuery] int id,
        CancellationToken cancellationToken)
    {
        var detail = await sender.Send(new GetAppointmentDetailQuery(id), cancellationToken);
        return detail is null ? NotFound() : Ok(detail);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateAppointmentDetail(
        [FromBody] UpdateAppointmentDetailCommand command,
        CancellationToken cancellationToken)
    {
        await sender.Send(command, cancellationToken);
        return Ok("Güncelleme başarılı");
    }
}
