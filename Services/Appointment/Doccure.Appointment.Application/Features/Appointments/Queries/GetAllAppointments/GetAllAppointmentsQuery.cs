using Doccure.Appointment.Application.Dtos.AppointmentDtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Doccure.Appointment.Application.Features.Appointments.Queries.GetAllAppointments;
public sealed record GetAllAppointmentsQuery : IRequest<IReadOnlyList<ResultAppointmentDto>>;
