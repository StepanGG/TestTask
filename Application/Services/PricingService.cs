using Domain.Models;
using Application.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class PricingService
    {
        private readonly IConferenceRepository _repo;

        public PricingService(IConferenceRepository repo)
        {
            _repo = repo;
        }

        // Calculate total price for a booking, applying time-based modifiers and selected services
        public decimal CalculatePrice(Room room, DateTime start, DateTime end, IEnumerable<Guid> serviceIds)
        {
            if (end <= start) return 0;

            var total = 0.0M;

            // Splitting into 30-minute intervals to apply modifiers precisely
            var span = end - start;
            var interval = TimeSpan.FromMinutes(30);
            var segments = (int)Math.Ceiling(span.TotalMinutes / interval.TotalMinutes);

            for (int i = 0; i < segments; i++)
            {
                var segStart = start + TimeSpan.FromMinutes(i * interval.TotalMinutes);
                var segEnd = segStart + interval;
                if (segEnd > end) segEnd = end;
                var hoursFraction = (decimal)(segEnd - segStart).TotalHours;

                var modifier = GetTimeModifier(segStart);
                total += room.HourlyRate * modifier * hoursFraction;
            }

            // Add services prices
            foreach (var sid in serviceIds)
            {
                var s = _repo.GetService(sid);
                if (s != null) total += s.Price;
            }

            return Math.Round(total, 2);
        }

        private decimal GetTimeModifier(DateTime time)
        {
            // Standard 09:00-18:00 -> 1.0
            // Evening 18:00-23:00 -> -20%
            // Morning 06:00-09:00 -> -10%
            // Peak 12:00-14:00 -> +15%

            var t = time.TimeOfDay;

            var peakStart = new TimeSpan(12, 0, 0);
            var peakEnd = new TimeSpan(14, 0, 0);
            if (t >= peakStart && t < peakEnd) return 1.15M;

            var eveningStart = new TimeSpan(18, 0, 0);
            var eveningEnd = new TimeSpan(23, 0, 0);
            if (t >= eveningStart && t < eveningEnd) return 0.8M;

            var morningStart = new TimeSpan(6, 0, 0);
            var morningEnd = new TimeSpan(9, 0, 0);
            if (t >= morningStart && t < morningEnd) return 0.9M;

            return 1.0M;
        }
    }
}
