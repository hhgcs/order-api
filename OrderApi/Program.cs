var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.MapGet("/", () => "Order API is running!");

app.MapPost("/orders", (Order order) => {
	Console.WriteLine($"Received order for {order.ItemName} with ID {order.OrderId}");
	// In the future, this will publish to kafka. For now, it just returns a success message.

	return Results.Ok(new { Message = $"Order {order.OrderId} received." });
});

app.Run();



public record Order(string OrderId, string ItemName, int Quantity);




















