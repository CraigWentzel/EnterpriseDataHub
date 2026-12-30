using EnterpriseDataHub.Data;
using EnterpriseDataHub.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configure SQL Server connection
string connectionString =
    builder.Configuration.GetConnectionString("EnterpriseDataHubDB")
    ?? throw new InvalidOperationException(
        "EnterpriseDataHubDB connection string is missing.");

// Register Entity Framework Core for dependency injection
builder.Services.AddDbContext<EnterpriseDataHubDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<TransactionImportService>();
builder.Services.AddScoped<WorkflowEngineService>();
builder.Services.AddHostedService<WorkflowEscalationWorker>();

// Add services to the container
builder.Services.AddControllers();

// Configure OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    await DatabaseInitializer.InitializeAsync(app.Services);
}

app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
