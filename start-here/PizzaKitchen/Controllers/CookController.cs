using Dapr;
using Microsoft.AspNetCore.Mvc;
using Dapr.Client;
using PizzaKitchen.Services;
using PizzaShared.Messages.Kitchen;

namespace PizzaKitchen.Controllers;

[ApiController]
[Route("[controller]")]
public class CookController : ControllerBase
{
    private readonly DaprClient _daprClient;
    private readonly ICookService _cookService;
    private readonly ILogger<CookController> _logger;

    public CookController(DaprClient daprClient, ICookService cookService, ILogger<CookController> logger)
    {
        _daprClient = daprClient;
        _cookService = cookService;
        _logger = logger;
    }

    [Topic("pizzapubsub", "kitchen")]
    public async Task<ActionResult> Cook(CookMessage cookMessage)
    {
        _logger.LogInformation("Starting cooking for order: {OrderId}", cookMessage.OrderId);
        var result = await _cookService.CookPizzaAsync(cookMessage);

        await _daprClient.PublishEventAsync("pizzapubsub", "workflow-kitchen", result);
        return Ok();
    }
}