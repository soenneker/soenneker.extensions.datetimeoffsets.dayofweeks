using System;
using System.Threading.Tasks;
using Soenneker.Tests.Unit;
using System.Threading;

namespace Soenneker.Extensions.DateTimeOffsets.DayOfWeeks.Tests;

public sealed class DateTimeOffsetsDayOfWeeksExtensionTests : UnitTest
{
    [Test]
    public async System.Threading.Tasks.ValueTask Same_weekday_moves_seven_days(CancellationToken cancellationToken)
    {
        var monday = new DateTimeOffset(2026, 8, 31, 15, 0, 0, TimeSpan.Zero);

        await Assert.That(monday.ToNextDayOfWeek(DayOfWeek.Monday)).IsEqualTo(monday.AddDays(7));
        await Assert.That(monday.ToPreviousDayOfWeek(DayOfWeek.Monday)).IsEqualTo(monday.AddDays(-7));
    }

    [Test]
    public async System.Threading.Tasks.ValueTask Time_zone_end_uses_next_local_boundary_across_spring_forward(CancellationToken cancellationToken)
    {
        TimeZoneInfo eastern = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
        var saturday = new DateTimeOffset(2024, 3, 9, 12, 0, 0, TimeSpan.Zero);

        DateTimeOffset result = saturday.ToEndOfNextTzDayOfWeek(DayOfWeek.Sunday, eastern);
        var expected = new DateTimeOffset(2024, 3, 11, 4, 0, 0, TimeSpan.Zero).AddTicks(-1);

        await Assert.That(result).IsEqualTo(expected);
    }

    [Test]
    public void Boundary_cache_distinguishes_zones_with_the_same_id()
    {
        var instant = new System.DateTimeOffset(2024, 1, 2, 12, 0, 0, System.TimeSpan.Zero);
        var first = System.TimeZoneInfo.CreateCustomTimeZone("Test", System.TimeSpan.FromHours(1), "Test", "Test");
        var second = System.TimeZoneInfo.CreateCustomTimeZone("Test", System.TimeSpan.FromHours(2), "Test", "Test");

        foreach (var zone in new[] { first, first, second, second, first })
        {
            var result = instant.ToStartOfPreviousTzDayOfWeek(System.DayOfWeek.Monday, zone);
            var midnight = new System.DateTime(2024, 1, 1);
            if (result.Ticks != midnight.Ticks - zone.BaseUtcOffset.Ticks || result.Offset != System.TimeSpan.Zero)
                throw new System.InvalidOperationException("Incorrect UTC boundary for the supplied zone.");
        }
    }
}
