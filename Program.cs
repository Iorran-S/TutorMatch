using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TutorChat.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Adicionar SignalR
builder.Services.AddSignalR();

var app = builder.Build();

// Servir arquivos estáticos do wwwroot
app.UseStaticFiles();

app.UseRouting();

// Mapear o hub
app.MapHub<ChatHub>("/chathub");

// Redirecionar "/" para index.html
app.MapGet("/", async context =>
{
    context.Response.Redirect("/index.html");
});

app.Run();
