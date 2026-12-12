using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doccure.Appointment.Application.Features.AppointmentDetails.Commands.CreateAppointmentDetail;
public sealed record CreateAppointmentDetailCommand(
    int AppointmentId,
    string Complaint,
    string Notes,
    string Diagnosis,
    string Prescription,
    bool IsFirstVisit) : IRequest<int>;
