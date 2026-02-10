using DistanceCalc.Application.Models;
using DistanceCalc.Domain;
using MediatR;

namespace DistanceCalc.Application.Endpoints.Distance.Queries;

/// <summary>
/// Запрос расстояния
/// </summary>
public class DistanceQuery : IRequest<EndpointResult<DistanceViewModel>>
{
    public Point Point1 { get; set; }
    public Point Point2 { get; set; }
}

