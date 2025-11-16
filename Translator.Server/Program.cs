
var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddHttpClient();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Configure URLs
builder.WebHost.UseUrls("http://localhost:5000");

var app = builder.Build();

// Enable CORS (must be before MapControllers)
app.UseCors("AllowAll");

// Enable routing
app.UseRouting();

// Map controllers
app.MapControllers();

Console.WriteLine("==============================================");
Console.WriteLine("Server started on http://localhost:5000");
Console.WriteLine("API endpoint: http://localhost:5000/api/translate");
Console.WriteLine("==============================================");

app.Run();
