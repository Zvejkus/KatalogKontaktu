using System.Runtime;
using KatalogKontaktu.Components;
using KatalogKontaktu.Repository;
using KatalogKontaktu.Models;
using Radzen;

var builder = WebApplication.CreateBuilder(args);

// 1. Radzen služby
builder.Services.AddRadzenComponents();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<DialogService>();
builder.Services.AddScoped<TooltipService>();

// 2. Razor / Blazor služby
builder.Services.AddRazorComponents()
       .AddInteractiveServerComponents();

// 3. SQLite DB settings s trvalou cestou
// Vytvoøíme složku "Data" ve složce projektu
var dataDir = Path.Combine(builder.Environment.ContentRootPath, "Data");
Directory.CreateDirectory(dataDir); // vytvoøí složku pokud neexistuje

// SQLite soubor bude v "Data/contacts.db"
var dbPath = Path.Combine(dataDir, "contacts.db");
builder.Services.AddSingleton(new DbSettings
{
    ConnectionString = "Data Source=" + dbPath
});

// 4. Repository
builder.Services.AddScoped<ContactRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 5. Build aplikace
var app = builder.Build();

// 6. HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

// Inicializace databaze pri startu
using (var scope = app.Services.CreateScope())
{
    var repo = scope.ServiceProvider.GetRequiredService<ContactRepository>();
    await repo.EnsureDatabaseAsync(); // vytvori tabulku pokud neexistuje
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapControllers();

app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode();

// 7. Spusteni aplikace
app.Run();
