using Doccure.Appointment.Application.Features.Appointments.Commands.CreateAppointment;
using Doccure.Appointment.Application.Features.Appointments.Commands.DeleteAppointment;
using Doccure.Appointment.Application.Features.Appointments.Commands.UpdateAppointment;
using Doccure.Appointment.Application.Features.Appointments.Queries.GetAllAppointments;
using Doccure.Appointment.Application.Features.Appointments.Queries.GetAppointmentById;
using Doccure.Appointment.Application.Features.Appointments.Queries.GetLastAppointmentByPatientId;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.AppointmentService.Controllers;

[Authorize(Policy = "AdminOrDoctor")]
[Route("api/[controller]")]
[ApiController]
public sealed class AppointmentsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllAppointments(CancellationToken cancellationToken)
    {
        var appointments = await sender.Send(new GetAllAppointmentsQuery(), cancellationToken);
        return Ok(appointments);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAppointment(int id, CancellationToken cancellationToken)
    {
        var appointment = await sender.Send(new GetAppointmentByIdQuery(id), cancellationToken);
        return appointment is null ? NotFound() : Ok(appointment);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAppointment(
        [FromBody] CreateAppointmentCommand command,
        CancellationToken cancellationToken)
    {
        await sender.Send(command, cancellationToken);
        return Ok("Randevu başarıyla oluşturuldu");
    }

    [HttpPut]
    public async Task<IActionResult> UpdateAppointment(
        [FromBody] UpdateAppointmentCommand command,
        CancellationToken cancellationToken)
    {
        await sender.Send(command, cancellationToken);
        return Ok("Randevu başarıyla güncellendi");
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteAppointment(
        [FromQuery] int id,
        CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteAppointmentCommand(id), cancellationToken);
        return Ok("Randevu başarıyla silindi");
    }

    [HttpGet("patient/{patientId}/last")]
    public async Task<IActionResult> GetLastAppointmentByPatientId(
        string patientId,
        CancellationToken cancellationToken)
    {
        var appointment = await sender.Send(
            new GetLastAppointmentByPatientIdQuery(patientId), cancellationToken);

        return appointment is null ? NotFound() : Ok(appointment);
    }
}
