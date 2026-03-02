using SportCalendar.Data;
using SportCalendar.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ── EF Core → MS SQL Server ──────────────────────────────
builder.Services.AddDbContext<CalendarDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Sport"),
        sql => sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null)));

// Scoped: один DbContext/сервис на SignalR-сессию
builder.Services.AddScoped<ExerciseService>();

var app = builder.Build();

// Авто-миграция при старте
/*using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}*/

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<SportCalendar.Components.App>()
    .AddInteractiveServerRenderMode();

app.Run();
