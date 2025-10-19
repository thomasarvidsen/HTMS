using HTMS.Application.Repository;
using HTMS.Domain.Entities;
using HTMS.Infrastructure;
using HTMS.Web.Components;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddMudServices();

builder.Services.AddCors(options =>
{
    options.AddPolicy("allow-all", policy =>
    {
        policy.AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(HTMS.Web.Client._Imports).Assembly);

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await context.Database.EnsureDeletedAsync();
    await context.Database.EnsureCreatedAsync();
}

app.MapGet("/api/tree", async (IRepository<Node> repository) =>
{
    var root = await repository.GetRootNodeAsync();
    return root;
});

app.MapGet("/api/tree/{id:guid}", async (Guid id, IRepository<Node> repository) =>
{
    return await repository.GetChildrenAsync(id);
});

app.MapPost("/api/tree", async (Node node, IRepository<Node> repository) =>
{
    await repository.CreateAsync(node);
});

app.MapDelete("/api/tree/{id:guid}", (Guid id, IRepository<Node> repository) => {
    
});

app.MapPatch("/api/tree/{id:guid}", async (Guid id, Node node, IRepository<Node> repository) =>
{
    await repository.UpdateAsync(id, node);
});

app.Run();