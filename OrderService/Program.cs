using StackExchange.Redis;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Redis
var redis = ConnectionMultiplexer.Connect("redis:6379");
builder.Services.AddSingleton(redis.GetDatabase());

// RabbitMQ — самостоятельное задание: реальная отправка сообщений
var factory = new ConnectionFactory { HostName = "rabbitmq", UserName = "guest", Password = "guest" };
builder.Services.AddSingleton<IConnectionFactory>(factory);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapPost("/orders", async (Order order, IDatabase redisDb, IConnectionFactory rabbitFactory) =>
{
    var orderId = Guid.NewGuid().ToString();

    // Сохранить заказ в Redis
    await redisDb.StringSetAsync($"order:{orderId}", JsonSerializer.Serialize(order));

    // Самостоятельное задание: отправить сообщение в RabbitMQ
    using var connection = rabbitFactory.CreateConnection();
    using var channel = connection.CreateModel();
    channel.QueueDeclare(queue: "orders", durable: false, exclusive: false, autoDelete: false);
    var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new { OrderId = orderId, order.ProductName, order.Quantity }));
    channel.BasicPublish(exchange: "", routingKey: "orders", body: body);

    return Results.Ok(new { OrderId = orderId, Status = "Created" });
});

app.Run();

record Order(string ProductName, int Quantity);
