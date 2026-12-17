using AutoLog.Components;
using AutoLog.Data;
using AutoLog.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=autolog.db";

// Obični (scoped) AppDbContext za Identity; opcije su singleton da ih može koristiti i fabrika.
builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlite(connectionString),
    contextLifetime: ServiceLifetime.Scoped,
    optionsLifetime: ServiceLifetime.Singleton);

// Blazor komponente koriste fabriku (svaka operacija dobija svoj kratkotrajni DbContext).
builder.Services.AddSingleton<IDbContextFactory<AppDbContext>, AppDbContextFactory>();

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
    options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddRazorPages();                 // ostaje zbog Identity stranica (Login/Register)
builder.Services.AddRazorComponents()             // NOVO: Blazor Server
    .AddInteractiveServerComponents(options =>
        options.DetailedErrors = builder.Environment.IsDevelopment());
builder.Services.AddMudServices();                // NOVO: MudBlazor servisi (Snackbar, Dialog...)
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<VehicleTrackerService>();
builder.Services.AddScoped<StatsService>();           // NOVO: agregacije za grafike
builder.Services.AddScoped<LiveChartImageService>();  // NOVO: LiveCharts2 grafici kao slika

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();
app.UseAntiforgery();

app.MapRazorPages();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
