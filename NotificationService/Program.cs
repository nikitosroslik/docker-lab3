using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Самостоятельное задание: подписка на очередь RabbitMQ
var factory = new ConnectionFactory { HostName = "rabbitmq", UserName = "guest", Password = "guest" };
var connection = factory.CreateConnection();
var channel = connection.CreateModel();
channel.QueueDeclare(queue: "orders", durable: false, exclusive: false, autoDelete: false);

var consumer = new EventingBasicConsumer(channel);
consumer.Received += (_, ea) =>
{
    var message = Encoding.UTF8.GetString(ea.Body.ToArray());
    Console.WriteLine($"[Notification] Received order: {message}");
};
channel.BasicConsume(queue: "orders", autoAck: true, consumer: consumer);

var app = builder.Build();

app.MapGet("/notify", () => Results.Ok(new { Message = "Notification service is running" }));

// Самостоятельное задание: healthcheck
app.MapGet("/health", () => Results.Ok(new { Status = "Healthy" }));

app.Run();
