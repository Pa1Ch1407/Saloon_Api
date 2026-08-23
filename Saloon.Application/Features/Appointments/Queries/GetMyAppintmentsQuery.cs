using MediatR;
using Microsoft.EntityFrameworkCore;
using Saloon.Application.Common;
using Saloon.Application.DTOs;
using Saloon.Application.Interfaces;
using Saloon.Domain.Entities;

namespace Saloon.Application.Features.Appointments.Queries;

/// <summary>Customer dashboard: upcoming bookings and past service history.</summary>
public record GetMyAppointmentsQuery : PagedQuery, IRequest<PagedResult<AppointmentDto>>
{
    /// <summary>true = upcoming, false = history, null = everything.</summary>
    public bool? Upcoming { get; init; }
}

public class GetMyAppointmentsHandler(IApplicationDbContext db, ICurrentUser currentUser, IDateTimeProvider clock)
    : IRequestHandler<GetMyAppointmentsQuery, PagedResult<AppointmentDto>>
{
    public async Task<PagedResult<AppointmentDto>> Handle(GetMyAppointmentsQuery request, CancellationToken ct)
    {
        var customerId = currentUser.CustomerId ?? throw new ForbiddenException("Please sign in to view your appointments.");
        var today = clock.Today;

        var query = db.Appointments.AsNoTracking().Where(a => a.CustomerId == customerId);

        query = request.Upcoming switch
        {
            true => query.Where(a => a.AppointmentDate >= today && Appointment.BlockingStatuses.Contains(a.Status)),
            false => query.Where(a => a.AppointmentDate < today || !Appointment.BlockingStatuses.Contains(a.Status)),
            null => query
        };

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(a => a.AppointmentDate).ThenByDescending(a => a.StartTime)
            .Skip(request.Skip).Take(request.PageSize)
            .Select(AppointmentProjection.Map)
            .ToListAsync(ct);

        return PagedResult<AppointmentDto>.Create(items, request.Page, request.PageSize, total);
    }
}
