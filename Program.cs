using MyBlazorApp.Components;
using MyBlazorApp.Plugins.InMemory;
using MyBlazorApp.UseCases;
using MyBlazorApp.UseCases.Inventories;
using MyBlazorApp.UseCases.Inventories.interfaces;
using MyBlazorApp.UseCases.PluginInterfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddSingleton<IInventoryRepository, InventoryRepository>();//add singleton - obj will be created first time its needed, and then it will be reused each time any obj needs it
builder.Services.AddTransient<IViewInventoriesByNameUseCase, ViewInventoriesByNameUseCase>(); //add transient - a new obj gets created whenever program requires it
//Add Scoped - lives as long as the singleR chanel. When browser is refreshed, the signalR chanel will be broken and created again.
//This is for interactive SSR, with manaul blazor.web.js. Remember WebAssembly interactivity does not use a signalR chanel. 
//So if you use AddScoped with a WebAssemblhy interactivity then its the same as AddSingleton

builder.Services.AddTransient<IAddInventoryUseCase, AddInventoryUseCase>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // app.UseExceptionHandler("/Error", ceateScopeForStatusCodePages: true);

    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
