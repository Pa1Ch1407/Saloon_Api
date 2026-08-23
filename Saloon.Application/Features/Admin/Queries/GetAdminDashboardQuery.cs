using MediatR;
using Microsoft.EntityFrameworkCore;
using Saloon.Application.DTOs;
using Saloon.Application.Features.Appointments.Queries;
using Saloon.Application.Interfaces;
using Saloon.Domain.Entities;
using Saloon.Domain.Enums;

namespace Saloon.Application.Features.Admin.Queries;

public record GetAdminDashboardQuery(DateOnly? Date = null) : IRequest<AdminDashboardDto>;
public class GetAdminDashboardHandler(IApplicationDbContext db, IDateTimeProvider clock)
    : IRequestHandler<GetAdminDashboardQuery, AdminDashboardDto>
{
    public async Task<AdminDashboardDto> Handle(GetAdminDashboardQuery request, CancellationToken ct)
    {
        //Date
        var date = request.Date ?? clock.Today; //Todays Date

        //Todays appointments
        var dayQuery = db.Appointments.AsNoTracking().Where(a => a.AppointmentDate == date);

        //Count of Completed, Pending, Cancelled
        var counts = await dayQuery.GroupBy(a => a.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        int CountOf(params AppointmentStatus[] statuses)=> 
            counts.Where(c=>statuses.Contains(c.Status)).Sum(c=>c.Count);

        //Todays revenue
        var revenue = await dayQuery.
            Where(a => a.Status == AppointmentStatus.Completed)
            .SumAsync(a => (decimal?)a.FinalAmount, ct) ?? 0m;

        //Today's walkins
        var walkIns = await dayQuery.CountAsync(a=>a.Source == BookingSource.Walkin, ct);

        //Upcoming sevendays data
        var upcoming = await db.Appointments.AsNoTracking().CountAsync(
            a=>a.AppointmentDate > date && a.AppointmentDate <= date.AddDays(7)
            && Appointment.BlockingStatuses.Contains(a.Status), ct);

        //TodaysSchedule complete data
        var schedule = await dayQuery.OrderBy(a=>a.StartTime)
                        .Select(AppointmentProjection.Map)
                        .ToListAsync(ct);

        return new AdminDashboardDto(
            date,
            counts.Sum(c => c.Count),
            CountOf(AppointmentStatus.Completed),
            CountOf(AppointmentStatus.Pending, AppointmentStatus.Confirmed, AppointmentStatus.InProgress),
            CountOf(AppointmentStatus.CancelledByAdmin, AppointmentStatus.CancelledByCustomer),
            walkIns,
            revenue,
            upcoming,
            schedule);

    }
}
    
