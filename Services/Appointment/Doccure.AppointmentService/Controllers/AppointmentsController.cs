using System.Net.Http.Headers;
using System.Security.Claims;
using Doccure.Appointment.Application.Abstractions.Doctors;
using Doccure.Appointment.Application.Abstractions.Patients;
using Doccure.AppointmentService.Dtos;
using Doccure.Appointment.Application.Features.Appointments.Commands.CreateAppointment;
using Doccure.Appointment.Application.Features.Appointments.Commands.DeleteAppointment;
using Doccure.Appointment.Application.Features.Appointments.Commands.UpdateAppointment;
using Doccure.Appointment.Application.Features.Appointments.Queries.GetAllAppointments;
using Doccure.Appointment.Application.Features.Appointments.Queries.GetAppointmentById;
using Doccure.Appointment.Application.Features.Appointments.Queries.GetDoctorAppointments;
using Doccure.Appointment.Application.Features.Appointments.Queries.GetLastAppointmentByPatientId;
using Doccure.Appointment.Application.Features.Appointments.Queries.GetPatientAppointments;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.AppointmentService.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public sealed class AppointmentsController(
    ISender sender,
    IAppointmentDoctorDirectory doctorDirectory,
    IAppointmentPatientDirectory patientDirectory,
    ILogger<AppointmentsController> logger) : ControllerBase
{
    [Authorize(Policy = "AdminOnly")]
    [HttpGet]
    public async Task<IActionResult> GetAllAppointments(CancellationToken cancellationToken)
    {
        var appointments = await sender.Send(new GetAllAppointmentsQuery(), cancellationToken);
        return Ok(appointments);
    }

    [HttpGet("mine")]
    public async Task<IActionResult> GetMyAppointments(CancellationToken cancellationToken)
    {
        if (User.IsInRole("Doctor"))
        {
            var membership = await GetCurrentDoctorMembershipAsync(cancellationToken);
            if (membership is null) return Forbid();

            var doctorAppointments = await sender.Send(new GetDoctorAppointmentsQuery(membership.DoctorId), cancellationToken);
            return Ok(doctorAppointments);
        }

        if (User.IsInRole("Patient"))
        {
            var patientId = GetCurrentUserId();
            if (patientId is null) return Unauthorized();
            var patientAppointments = await sender.Send(new GetPatientAppointmentsQuery(patientId), cancellationToken);
            return Ok(patientAppointments);
        }

        return Forbid();
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAppointment(int id, CancellationToken cancellationToken)
    {
        var appointment = await sender.Send(new GetAppointmentByIdQuery(id), cancellationToken);
        if (appointment is null) return NotFound();

        if (User.IsInRole("Admin")) return Ok(appointment);

        if (User.IsInRole("Doctor"))
        {
            var membership = await GetCurrentDoctorMembershipAsync(cancellationToken);
            if (membership is null || !SameIdentifier(membership.DoctorId, appointment.DoctorId))
            {
                logger.LogWarning(
                    "Doctor appointment access denied. AppointmentId: {AppointmentId}; membership found: {MembershipFound}; owner matched: {OwnerMatched}; appointment DoctorId: {AppointmentDoctorId}; authenticated DoctorId: {AuthenticatedDoctorId}.",
                    id,
                    membership is not null,
                    membership is not null && SameIdentifier(membership.DoctorId, appointment.DoctorId),
                    appointment.DoctorId,
                    membership?.DoctorId);
                return Forbid();
            }

            return Ok(appointment);
        }
        if (User.IsInRole("Patient") && SameIdentifier(GetCurrentUserId(), appointment.PatientId))
        {
            return Ok(appointment);
        }
        return Forbid();
    }
    [HttpPost]
    public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentRequest request, CancellationToken cancellationToken)
    {
        string patientId;

        if (User.IsInRole("Patient"))
        {
            patientId = GetCurrentUserId() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(patientId)) return Unauthorized();
        }
        else if (User.IsInRole("Doctor") || User.IsInRole("Admin"))
        {
            patientId = request.PatientId ?? string.Empty;
            if (string.IsNullOrWhiteSpace(patientId))
                return BadRequest(new { message = "PatientId is required for Admin and Doctor appointment creation." });
        }
        else
        {
            return Forbid();
        }

        var accessToken = GetAccessToken();
        if (accessToken is null) return Unauthorized();

        var patientExists = await patientDirectory.ExistsAsync(patientId, accessToken, cancellationToken);
        if (!patientExists)
            return BadRequest(new { message = "The selected patient profile does not exist." });

        if (User.IsInRole("Doctor") &&
            !await CurrentDoctorOwnsDoctorIdAsync(request.DoctorId, cancellationToken))
        {
            return Forbid();
        }

        var command = new CreateAppointmentCommand(request.DoctorId, patientId, request.AppointmentDate);
        var appointmentId = await sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetAppointment), new { id = appointmentId },
            new { appointmentId, message = "Randevu başarıyla oluşturuldu." });
    }

    [Authorize(Policy = "AdminOrDoctor")]
    [HttpPut]
    public async Task<IActionResult> UpdateAppointment(
        [FromBody] UpdateAppointmentCommand command,
        CancellationToken cancellationToken)
    {
        var appointment = await sender.Send(
            new GetAppointmentByIdQuery(command.AppointmentId), cancellationToken);
        if (appointment is null) return NotFound();

        if (User.IsInRole("Doctor"))
        {
            var membership = await GetCurrentDoctorMembershipAsync(cancellationToken);
            if (membership is null || !SameIdentifier(membership.DoctorId, appointment.DoctorId))
            {
                logger.LogWarning(
                    "Doctor appointment update denied. AppointmentId: {AppointmentId}; membership found: {MembershipFound}.",
                    command.AppointmentId,
                    membership is not null);
                return Forbid();
            }
        }

        await sender.Send(command, cancellationToken);
        return Ok(new { message = "Randevu başarıyla güncellendi." });
    }

    [Authorize(Policy = "AdminOrDoctor")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAppointment(int id, CancellationToken cancellationToken)
    {
        var appointment = await sender.Send(new GetAppointmentByIdQuery(id), cancellationToken);
        if (appointment is null) return NotFound();

        if (User.IsInRole("Doctor"))
        {
            var membership = await GetCurrentDoctorMembershipAsync(cancellationToken);
            if (membership is null || !SameIdentifier(membership.DoctorId, appointment.DoctorId))
            {
                logger.LogWarning(
                    "Doctor appointment cancellation denied. AppointmentId: {AppointmentId}; membership found: {MembershipFound}.",
                    id,
                    membership is not null);
                return Forbid();
            }
        }

        await sender.Send(new DeleteAppointmentCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpGet("patient/{patientId}/last")]
    public async Task<IActionResult> GetLastAppointmentByPatientId(string patientId, CancellationToken cancellationToken)
    {
        if (User.IsInRole("Patient") &&
            !string.Equals(GetCurrentUserId(), patientId, StringComparison.Ordinal))
        {
            return Forbid();
        }

        if (!User.IsInRole("Admin") && !User.IsInRole("Patient"))
            return Forbid();
        var appointment = await sender.Send(new GetLastAppointmentByPatientIdQuery(patientId), cancellationToken);
        return appointment is null ? NotFound() : Ok(appointment);
    }

    private static bool SameIdentifier(string? left, string? right) =>
        !string.IsNullOrWhiteSpace(left) &&
        !string.IsNullOrWhiteSpace(right) &&
        string.Equals(left.Trim(), right.Trim(), StringComparison.OrdinalIgnoreCase);

    private string? GetCurrentUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");

    private string? GetAccessToken()
    {
        var header = Request.Headers.Authorization.ToString();
        return AuthenticationHeaderValue.TryParse(header, out var authorization) && string.Equals(authorization.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase) ? authorization.Parameter : null;
    }

    private async Task<bool> CurrentDoctorOwnsDoctorIdAsync(
        string requestedDoctorId,
        CancellationToken cancellationToken)
    {
        var membership = await GetCurrentDoctorMembershipAsync(cancellationToken);
        return membership is not null &&
            string.Equals(
                membership.DoctorId?.Trim(),
                requestedDoctorId?.Trim(),
                StringComparison.OrdinalIgnoreCase);
    }

    private async Task<AppointmentDoctorMembership?> GetCurrentDoctorMembershipAsync(CancellationToken cancellationToken)
    {
        var header = Request.Headers.Authorization.ToString();
        if (!AuthenticationHeaderValue.TryParse(header, out var authorization) || !string.Equals(authorization.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase) || string.IsNullOrWhiteSpace(authorization.Parameter))
        {
            return null;
        }
        return await doctorDirectory.GetCurrentDoctorMembershipAsync(authorization.Parameter, cancellationToken);
    }
}
