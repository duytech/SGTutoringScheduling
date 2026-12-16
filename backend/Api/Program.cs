using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TutoringScheduling.Application;
using TutoringScheduling.Infrastructure;
using TutoringScheduling.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db, AppContext.BaseDirectory);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Hide Scalar's hosted extras: the toolbar (with its deploy promo) and the AI chat, which sends the spec off-box.
    app.MapScalarApiReference(options =>
    {
        options.ShowDeveloperTools = DeveloperToolsVisibility.Never;
        options.Agent = new ScalarAgentOptions { Disabled = true };
    });
}

app.MapControllers();

app.Run();
