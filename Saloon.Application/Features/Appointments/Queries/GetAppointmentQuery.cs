using MediatR;
using Microsoft.EntityFrameworkCore;
using Saloon.Application.Common;
using Saloon.Application.DTOs;
using Saloon.Application.Interfaces;
using Saloon.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Saloon.Application.Features.Appointments.Queries;

public record GetAppointmentQuery : PagedQuery, IRequest<PagedResult<AppointmentDto>>
{
    public DateOnly? FromDate { get; init; }
    public DateOnly? ToDate { get; init; }
    public Guid? StylistId { get; init; }
    public Guid? ServiceId { get; init; }
    public AppointmentStatus? Status { get; init; }
    public string? Search { get; init; }
}
public class GetAppointmentsHandler(IApplicationDbContext db)
    : IRequestHandler<GetAppointmentQuery, PagedResult<AppointmentDto>>
{
    public async Task<PagedResult<AppointmentDto>> Handle(GetAppointmentQuery request, CancellationToken ct)
    {
        var query = db.Appointments.AsNoTracking().AsQueryable();
        if (request.FromDate is { } from) query = query.Where(a => a.AppointmentDate >= from);
        if (request.ToDate is { } to) query = query.Where(a => a.AppointmentDate <= to);
        if (request.StylistId is { } stylistId) query = query.Where(a => a.StylistId == stylistId);
        if (request.ServiceId is { } serviceId) query = query.Where(a => a.ServiceId == serviceId);
        if (request.Status is { } status) query = query.Where(a => a.Status == status);
        if(!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(a =>
            a.BookingReference.Contains(term) ||
            (a.Customer != null && a.Customer.Name.Contains(term)) || 
            (a.WalkInName != null && a.WalkInName.Contains(term)) ||
            (a.WalkInMobile != null && a.WalkInMobile.Contains(term)));
        }
        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(a => a.AppointmentDate).ThenBy(a => a.StartTime)
            .Skip(request.Skip).Take(request.PageSize)
            .Select(AppointmentProjection.Map)
            .ToListAsync(ct);
        return PagedResult<AppointmentDto>.Create(items, request.Page, request.PageSize, total);
    }
}
