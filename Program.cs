using APITest.Data;
using APITest.Repositories;
using APITest.Services;
using Microsoft.EntityFrameworkCore;

// Configure the web application builder.
var builder = WebApplication.CreateBuilder(args);

// Register MVC controllers.
builder.Services.AddControllers();
// Register OpenAPI endpoint for development.
builder.Services.AddOpenApi();
// Register DbContext using an in-memory provider.
builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("orders-db"));
// Register repository layer.
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
// Register status evaluation service.
builder.Services.AddScoped<IStatusEvaluationService, StatusEvaluationService>();

// Build the application.
var app = builder.Build();

// Expose OpenAPI document only in development.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Enable HTTP to HTTPS redirection.
app.UseHttpsRedirection();
// Enable authorization middleware.
app.UseAuthorization();

// Map controller endpoints.
app.MapControllers();

// Start the application.
app.Run();

// Exposed to support WebApplicationFactory in integration tests.
public partial class Program;
