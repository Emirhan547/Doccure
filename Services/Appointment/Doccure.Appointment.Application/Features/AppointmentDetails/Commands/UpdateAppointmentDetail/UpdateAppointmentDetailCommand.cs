using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doccure.Appointment.Application.Features.AppointmentDetails.Commands.UpdateAppointmentDetail;
public sealed record UpdateAppointmentDetailCommand(
    int AppointmentDetailId,
    string Complaint,
    string Notes,
    string Diagnosis,
    string Prescription) : IRequest;

