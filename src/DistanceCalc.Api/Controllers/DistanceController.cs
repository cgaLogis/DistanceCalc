using DistanceCalc.Api.Extensions;
using DistanceCalc.Application.Endpoints.Distance.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DistanceCalc.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DistanceController : ControllerBase
{
    private readonly IMediator _mediator;
    public DistanceController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult> GetDistanceAsync([FromQuery] DistanceQuery request) =>
   (await _mediator.Send(request)).ToActionResult();
}
