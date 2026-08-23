using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Saloon.Application.Common;
using Saloon.Application.DTOs;
using Saloon.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Saloon.Application.Features.Appointments.Queries;

public record GetAvailabilityQuery(Guid ServiceId, DateOnly Date, Guid? StylistId) : IRequest<AvailabilityDto>;

public class GetAvailabilityValidator : AbstractValidator<GetAvailabilityQuery>
{
    public GetAvailabilityValidator()
    {
        RuleFor(x => x.ServiceId).NotEmpty();
        RuleFor(x => x.Date).NotEmpty();
    }
}
public class  GetAvailabilityHandaler(
    IApplicationDbContext db,
    IAvailabilityService availability,
    IDateTimeProvider clock) : IRequestHandler<GetAvailabilityQuery, AvailabilityDto>
{
    public async Task<AvailabilityDto> Handle(GetAvailabilityQuery request, CancellationToken ct)
    {
        var service = await db.Services.AsNoTracking()
            .FirstOrDefaultAsync(s=>s.id == request.ServiceId && s.IsActive, ct)
            ?? throw new NotFoundException("Service", request.ServiceId);
        var results = new List<StylistSlotsDto>();
        if(request.StylistId is { } stylistId)
        {
            var stylist = await db.Stylists.AsNoTracking().FirstOrDefaultAsync(s=>s.id == stylistId, ct)
                ?? throw new NotFoundException("Stylist", stylistId);
            var slots = await availability.GetSlotsForStylistAsync(stylistId, service.id, request.Date, ct);
            results.Add(new StylistSlotsDto(stylist.id, stylist.Name, stylist.ImageUrl,
                slots.Select(s => new SlotDto(s.Start, s.End)).ToList()));
        }
        else
        {
            var perStylist = await availability.GetSlotsForServiceAsync(service.id, request.Date, ct);
            var images = await db.Stylists.AsNoTracking()
                .Where(s => perStylist.Select(p => p.StylistId).Contains(s.id))
                .ToDictionaryAsync(s => s.id, s => s.ImageUrl, ct);

            results.AddRange(perStylist.Select(p => new StylistSlotsDto(p.StylistId, p.StylistName, images.GetValueOrDefault(p.StylistId),
                p.Slots.Select(s => new SlotDto(s.Start, s.End)).ToList())));
        }

        return new AvailabilityDto(service.id, service.Name, request.Date, results);
    }
}
