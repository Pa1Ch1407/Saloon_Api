using MediatR;
using Microsoft.EntityFrameworkCore;
using Saloon.Application.DTOs;
using Saloon.Application.Interfaces;
using Saloon.Application.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Saloon.Application.Features.Appointments.Queries;

public record GetAppointmentByIdQuery(Guid Id) : IRequest<AppointmentDto>;

public class GetAppointmentByIdQuey(IApplicationDbContext db, ICurrentUser currentUser)
    : IRequestHandler<GetAppointmentByIdQuery, AppointmentDto>
{
    public async Task<AppointmentDto> Handle(GetAppointmentByIdQuery request, CancellationToken ct)
    {
        var dto = await db.Appointments.AsNoTracking().Where(a => a.id == request.Id)
            .Select(AppointmentProjection.Map).FirstOrDefaultAsync(ct)
        ?? throw new NotFoundException("Appointment", request.Id);

        if(!currentUser.IsAdmin && dto.CustomerId != currentUser.CustomerId)
            throw new ForbiddenException("You Can only view your Own Appointments");
        return dto;
    }
}