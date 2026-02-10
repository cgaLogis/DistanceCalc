using DistanceCalc.Application.Interfaces.Persistence.DataServices.Distance.Queries;
using DistanceCalc.Application.Models;
using MediatR;

namespace DistanceCalc.Application.Endpoints.Distance.Queries
{
    public class DistanceQueryHandler : IRequestHandler<DistanceQuery, EndpointResult<DistanceViewModel>>
    {
        public readonly IDistanceCalculatorDataService _distanceCalculatorService;

        public DistanceQueryHandler(IDistanceCalculatorDataService distanceCalculatorService)
        {
            _distanceCalculatorService = distanceCalculatorService;
        }
        public async Task<EndpointResult<DistanceViewModel>> Handle(DistanceQuery request, CancellationToken cancellationToken)
        {
            var result = await _distanceCalculatorService.ExecuteAsync(request.Point1, request.Point2, cancellationToken);
            return new EndpointResult<DistanceViewModel>(new DistanceViewModel
            {
                Distance = result
            });
        }
    }
}
