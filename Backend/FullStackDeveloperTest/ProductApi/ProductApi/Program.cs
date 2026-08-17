using ProductApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Register controller support.
builder.Services.AddControllers();

// Register .NET 10 built-in OpenAPI support.
builder.Services.AddOpenApi();

// Register the in-memory service as Singleton.
// This preserves the products while the application is running.
builder.Services.AddSingleton<
    IProductService,
    ProductService>();

// Allow the Angular application to call this API.
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "AngularClient",
        policy =>
        {
            policy
                .WithOrigins("http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

var app = builder.Build();

// Expose the OpenAPI document only during development.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("AngularClient");

app.MapControllers();

app.Run();
public partial class Program
{
}