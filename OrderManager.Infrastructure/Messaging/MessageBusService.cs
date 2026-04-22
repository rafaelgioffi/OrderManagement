using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace OrderManager.Infrastructure.Messaging
{
    public class MessageBusService
    {
        private readonly string _hostname;

        public MessageBusService(IConfiguration config)
        {
            _hostname = config["RabbitMQ:Host"] ?? "localhost";
        }

        public async Task PublishOrderCreated(object message)
        {
            var factory = new ConnectionFactory() { HostName = _hostname };

            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

           await channel.QueueDeclareAsync(queue: "order.created",
                                 durable: true,
                                 exclusive: false,
                                 autoDelete: false
                                 );

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

            channel.BasicPublishAsync(exchange: "",
                                 routingKey: "order.created",
                                 body: body);
        }
    }
}
