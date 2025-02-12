using Dapr;
using Dapr.Client;
using Microsoft.AspNetCore.Mvc;
using PizzaShared.Messages.StoreFront;
using PizzaStorefront.Services;

namespace PizzaStorefront.Controllers;

[ApiController]
[Route("[controller]")]
public class StorefrontController : ControllerBase
{
    private readonly DaprClient _daprClient;
    private readonly IStorefrontService _storefrontService;
    private readonly ILogger<StorefrontController> _logger;

    public StorefrontController(DaprClient daprClient, IStorefrontService storefrontService, ILogger<StorefrontController> logger)
    {
        _daprClient = daprClient;
        _storefrontService = storefrontService;
        _logger = logger;
    }


    [Topic("pizzapubsub", "storefront")]
    public async Task<ActionResult> CreateOrder(OrderMessage order)
    {
        _logger.LogInformation("Received new order: {OrderId}", order.OrderId);
        var result = await _storefrontService.ProcessOrderAsync(order);

        await _daprClient.PublishEventAsync("pizzapubsub", "workflow-storefront", result);
        return Ok();
    }
}