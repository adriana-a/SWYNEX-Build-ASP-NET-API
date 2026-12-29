using ServiceOrder.Models;
using ServiceOrder.Data;
using System.Text.Json;
using System.Text.Json.Serialization;



// Create the web application builder.
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Register controllers and configure JSON serialization.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy =
            JsonNamingPolicy.SnakeCaseLower;

        options.JsonSerializerOptions.Converters.Add(
           new JsonStringEnumConverter(
               JsonNamingPolicy.CamelCase,
               allowIntegerValues: false
               )
           );
    });

// Locate the working CSV file.
string filePath = Path.Combine(
    builder.Environment.ContentRootPath,
    "Data",
    "practice-data-working.csv");

// Load and validate orders from the working CSV file.
List<Order> orders = OrderCsvLoader.Load(filePath);

// Register a shared in-memory store for all HTTP requests.
builder.Services.AddSingleton(new OrderStore(orders));

// Build the web application.
WebApplication app = builder.Build();

// Map controller endpoints.
app.MapControllers();

// Start the web application.
app.Run();
