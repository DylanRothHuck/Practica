using Presentation.Components;
using Core.Domain.Interfaces;
using Infrastructure.Repositories;
using Core.Application.Interfaces; // Nuevo using
using Core.Application.Services;  // Nuevo using

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 2. Agregar controladores para los endpoints JSON
builder.Services.AddControllers();

// 3. Registrar HttpClient y el Repositorio
builder.Services.AddHttpClient<ICatRepository, CatRepository>();

// REGISTRAMOS EL SERVICIO
builder.Services.AddScoped<ICatService, CatService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// 4. Mapear los controladores de API
app.MapControllers();

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(typeof(Shared.Pages.CatFact).Assembly);

app.Run();
