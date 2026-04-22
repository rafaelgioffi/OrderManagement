using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using RabbitMQ.Client;

namespace OrderManager.Infrastructure.Messaging
{
    public class RabbitMQService
    {
        public void Publish(string queue, object message)
        {
            var factory = new ConnectionFactory() {
                HostName = "localhost"
            };

            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.QueueDeclare(queue, false, false, false, null);

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

            channel.BasicPublish("", queue, null, body);
        }
    }
}
