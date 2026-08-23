using Saloon.Application.DTOs;
using Saloon.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Saloon.Application.Features.Appointments.Queries
{
    public static class AppointmentProjection
    {
        public static readonly Expression<Func<Appointment, AppointmentDto>> Map = a => new AppointmentDto(
            a.id,
            a.BookingReference,
            a.CustomerId,
            a.Customer != null ? a.Customer.Name : (a.WalkInName ?? "Walk-in"),
            a.Customer != null ? a.Customer.user.Mobile : a.WalkInMobile,
            a.ServiceId,
            a.Service.Name,
            a.StylistId,
            a.Stylist.Name,
            a.IsStylistPreferred,
            a.AppointmentDate,
            a.StartTime,
            a.EndTime,
            a.Status,
            a.Source,
            a.Price,
            a.DiscountAmount,
            a.FinalAmount,
            a.Notes,
            a.CancellationReason,
            a.CreatedAt);
    }
}
