using API.Extensions;
using API.Hubs;
using Application.Extensions;
using Hangfire;
using Infrastructure.Extensions;
using Infrastructure.Persistence;
using Infrastructure.Seeders;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.AddPresentationServices();
builder.AddApplicationServices();
builder.AddInfrastructureServices(builder.Configuration);
var app = builder.Build();

app.UseForwardedHeaders();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();

    try
    {
        var dbContext = services.GetRequiredService<AppDbContext>();

        logger.LogInformation("Applying pending migrations (if any)...");
        await dbContext.Database.MigrateAsync();
        logger.LogInformation("Migrations applied successfully.");

        var seeder = services.GetRequiredService<ISeeder>();
        await seeder.SeedAsync();

        logger.LogInformation("Database seeding completed successfully!");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
        throw;
    }
}

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    //app.UseHangfireDashboard();
}
app.UseHangfireDashboard("/hangfire");
app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseCors();
app.UseHealthChecks("/health");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapHub<LocationHub>("/hubs/location");
app.MapHub<OrderHub>("/hubs/order");
app.MapControllers();
app.Run();