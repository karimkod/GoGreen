using Microsoft.AspNetCore.Mvc;

namespace GoGreen.Trees.Api;

[ApiController]
[Route("api/v1/trees")]
public class TreesController: ControllerBase
{

    [HttpPost]
    public async Task<IActionResult> PlantTree([FromBody] PlantTreeRequestBody request, CancellationToken cancellationToken)
    {
        return Ok();
    }
}

public record PlantTreeRequestBody
{
    public string Name { get; init; }
    public Guid TypeId { get; init; }
    public DateTimeOffset PlantedAt { get; init; }
    public GeolocationApiModel Geolocation { get; init; }
}

public record GeolocationApiModel
{
    public double Longitude { get; init; }
    public double Latitude { get; init; }
}