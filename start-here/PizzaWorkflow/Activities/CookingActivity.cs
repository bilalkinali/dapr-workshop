using Dapr.Workflow;
using Dapr.Client;
using PizzaShared.Messages.Kitchen;
using PizzaWorkflow.Models;

namespace PizzaWorkflow.Activities
{
    public class CookingActivity : WorkflowActivity<Order, object?>
    {
        private readonly DaprClient _daprClient;
        private readonly ILogger<CookingActivity> _logger;

        public CookingActivity(DaprClient daprClient, ILogger<CookingActivity> logger)
        {
            _daprClient = daprClient;
            _logger = logger;
        }

        public override async Task<object?> RunAsync(WorkflowActivityContext context, Order order)
        {
            try
            {
                _logger.LogInformation("Starting cooking process for order {OrderId}", order.OrderId);

                var message = MessageHelper.FillMessage<CookMessage>(context, order);

                await _daprClient.PublishEventAsync("pizzapubsub", "kitchen", message);

                //var response = await _daprClient.InvokeMethodAsync<Order, Order>(
                //    HttpMethod.Post,
                //    "pizza-kitchen",
                //    "cook",
                //    order);

                //_logger.LogInformation("Order {OrderId} cooked with status {Status}",
                //    order.OrderId, response.Status);

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cooking order {OrderId}", order.OrderId);
                throw;
            }
        }
    }
}
