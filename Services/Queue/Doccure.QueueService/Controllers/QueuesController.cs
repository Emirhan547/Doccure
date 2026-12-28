using Doccure.QueueService.Context;
using Doccure.QueueService.Entities;
using Doccure.QueueService.Dtos;
using Doccure.QueueService.Hubs;
using Doccure.QueueService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;

namespace Doccure.QueueService.Controllers;

[Authorize(Policy = "AdminOrDoctor")]
[Route("api/[controller]")]
[ApiController]
public sealed class QueuesController(
    QueueContext context,
    IHubContext<QueueHub> hubContext,
    IDoctorMembershipResolver doctorMembershipResolver) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetQueueList(CancellationToken cancellationToken)
    {
        var query = context.PatientQueues.AsNoTracking().AsQueryable();
        if (User.IsInRole("Doctor") && !User.IsInRole("Admin"))
        {
            var membership = await GetDoctorMembershipAsync(cancellationToken);
            if (membership is null) return Forbid();
            query = query.Where(x => x.BranchId == membership.BranchId);
        }

        var values = await query.OrderBy(x => x.QueueNumber).ToListAsync(cancellationToken);
        return Ok(values);
    }

    [HttpPost]
    public async Task<IActionResult> CreateQueue(
        [FromBody] CreatePatientQueueRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.PatientName) || request.QueueNumber <= 0)
        {
            return BadRequest("PatientName and a positive QueueNumber are required.");
        }

        var branchId = request.BranchId;
        if (User.IsInRole("Doctor") && !User.IsInRole("Admin"))
        {
            var membership = await GetDoctorMembershipAsync(cancellationToken);
            if (membership is null) return Forbid();
            branchId = membership.BranchId;
        }

        var queue = new PatientQueue
        {
            PatientName = request.PatientName,
            PatientId = request.PatientId,
            BranchId = branchId,
            QueueNumber = request.QueueNumber,
            BranchName = request.BranchName,
            AppointmentTime = request.AppointmentTime,
            Status = "Waiting"
        };

        await context.PatientQueues.AddAsync(queue, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return Ok("Hasta sıraya eklendi");
    }

    [HttpPost("call/{id:int}")]
    public async Task<IActionResult> CallPatient(int id, CancellationToken cancellationToken)
    {
        var patient = await context.PatientQueues
            .SingleOrDefaultAsync(x => x.PatientQueueId == id, cancellationToken);

        if (patient is null) return NotFound();

        if (User.IsInRole("Doctor") && !User.IsInRole("Admin"))
        {
            var membership = await GetDoctorMembershipAsync(cancellationToken);
            if (membership is null) return Forbid();
            if (!string.Equals(patient.BranchId, membership.BranchId, StringComparison.Ordinal))
                return Forbid();
        }

        patient.Status = "Called";
        await context.SaveChangesAsync(cancellationToken);

        var notification = new
        {
            patient.PatientQueueId,
            patient.PatientId,
            patient.QueueNumber,
            patient.PatientName,
            patient.BranchId,
            patient.BranchName,
            patient.AppointmentTime
        };

        if (!string.IsNullOrWhiteSpace(patient.BranchId))
        {
            await hubContext.Clients
                .Group(QueueHubGroups.Branch(patient.BranchId))
                .SendAsync("PatientCalled", notification, cancellationToken);
        }

        if (!string.IsNullOrWhiteSpace(patient.PatientId))
        {
            await hubContext.Clients
                .Group(QueueHubGroups.Patient(patient.PatientId))
                .SendAsync("PatientCalled", notification, cancellationToken);
        }

        await hubContext.Clients
            .Group(QueueHubGroups.Admins)
            .SendAsync("PatientCalled", notification, cancellationToken);

        return Ok("Hasta çağrıldı");
    }

    [HttpGet("current")]
    public async Task<IActionResult> GetCurrentPatient(CancellationToken cancellationToken)
    {
        var query = context.PatientQueues
            .AsNoTracking()
            .Where(x => x.Status == "Called");

        if (User.IsInRole("Doctor") && !User.IsInRole("Admin"))
        {
            var membership = await GetDoctorMembershipAsync(cancellationToken);
            if (membership is null) return Forbid();
            query = query.Where(x => x.BranchId == membership.BranchId);
        }

        var value = await query.OrderBy(x => x.QueueNumber).FirstOrDefaultAsync(cancellationToken);
        return Ok(value);
    }

    private async Task<DoctorMembership?> GetDoctorMembershipAsync(
        CancellationToken cancellationToken)
    {
        var header = Request.Headers.Authorization.ToString();
        string? accessToken = null;
        if (AuthenticationHeaderValue.TryParse(header, out var authorization) &&
            string.Equals(authorization.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase))
        {
            accessToken = authorization.Parameter;
        }

        return await doctorMembershipResolver.ResolveAsync(accessToken, cancellationToken);
    }
}
