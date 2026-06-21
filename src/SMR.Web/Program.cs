using SMR.Application;
using SMR.Infrastructure;
using SMR.Infrastructure.Persistence;
using SMR.Infrastructure.Persistence.Seed;
using SMR.Web.Components;
using SMR.Web.State;

var builder = WebApplication.CreateBuilder(args);

// --- Onion architecture composition root ---
// Web (Presentation) wires up Application and Infrastructure. Feature code
// in the Razor pages talks to the Application layer exclusively through
// MediatR (IMediator) - it never references SMR.Infrastructure or EF Core
// directly. The only reason this project references Infrastructure at all
// is to register its services here and to run migrations/seeding below.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<AppState>();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// --- First-run database setup ---
// Applies any pending EF Core migrations (creating the database if it does
// not exist yet) and seeds reference/sample data, so the app is immediately
// usable with no manual setup step.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SmrDbContext>();
    await DbInitializer.InitialiseAsync(context);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
