using System.Diagnostics.CodeAnalysis;
using DistanceCalc.Application.Interfaces.Services;

namespace DistanceCalc.Infrastructure.Services;

[ExcludeFromCodeCoverage]
public class DateTimeService : IDateTimeService
{
    public DateTime UtcNow => DateTime.UtcNow;
}
