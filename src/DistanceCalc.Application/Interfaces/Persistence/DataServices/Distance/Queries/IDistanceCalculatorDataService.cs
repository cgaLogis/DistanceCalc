using DistanceCalc.Domain;

namespace DistanceCalc.Application.Interfaces.Persistence.DataServices.Distance.Queries
{
    public interface IDistanceCalculatorDataService
    {
        Task<double> ExecuteAsync(Point point1, Point point2, CancellationToken cancellationToken = default);
    }
}
