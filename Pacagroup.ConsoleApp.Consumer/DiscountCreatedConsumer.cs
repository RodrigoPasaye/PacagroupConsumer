using MassTransit;
using Pacagroup.Domain.Events;
using System.Text.Json;

namespace Pacagroup.ConsoleApp.Consumer
{
    public class DiscountCreatedConsumer : IConsumer<DiscountCreatedEvent>
    {
        public async Task Consume(ConsumeContext<DiscountCreatedEvent> context)
        {
            var jsonMessage = JsonSerializer.Serialize(context.Message);
            await Console.Out.WriteLineAsync($"Message from producer : {jsonMessage}");
        }
    }
}
