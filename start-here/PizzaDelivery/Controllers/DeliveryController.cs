using Dapr;
using Dapr.Client;
using Microsoft.AspNetCore.Mvc;
using PizzaDelivery.Services;
using PizzaShared.Messages.Delivery;

namespace PizzaDelivery.Controllers;

[ApiController]
[Route("[controller]")]
public class DeliveryController : ControllerBase
{
    private readonly DaprClient _daprClient;
    private readonly IDeliveryService _deliveryService;
    private readonly ILogger<DeliveryController> _logger;

    public DeliveryController(DaprClient daprClient, IDeliveryService deliveryService, ILogger<DeliveryController> logger)
    {
        _daprClient = daprClient;
        _deliveryService = deliveryService;
        _logger = logger;
    }

    [Topic("pizzapubsub", "delivery")]
    public async Task<ActionResult> Deliver(DeliveryMessage orderMessage)
    {
        _logger.LogInformation("Starting delivery for order: {OrderId}", orderMessage.OrderId);
        var result = await _deliveryService.DeliverPizzaAsync(orderMessage);

        await _daprClient.PublishEventAsync("pizzapubsub", "workflow-delivery", result);

        return Ok();
    }
}