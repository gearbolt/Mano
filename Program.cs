using Mano.Components;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


builder.Services.AddDbContextFactory<ManoServerInventoryDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ManoDb") ?? throw new InvalidOperationException("Connection string 'ManoServerInventoryDbContext' not found.")));
builder.Services.AddScoped<ServerInventoryService>();
builder.Services.AddScoped<UserServerAssignmentService>();
builder.Services.AddScoped<UnixGroupService>();
builder.Services.AddScoped<UnixUserService>();

builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
