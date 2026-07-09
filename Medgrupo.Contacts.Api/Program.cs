using Medgrupo.Contacts.Api.Middlewares;
using Medgrupo.Contacts.Application.Interfaces;
using Medgrupo.Contacts.Application.Services;
using Medgrupo.Contacts.Infrastructure.Data;
using Medgrupo.Contacts.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ContextoBancoDados>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<IRepositorioContato, RepositorioContato>();
builder.Services.AddScoped<IServicoContato, ServicoContato>();

var app = builder.Build();

app.UseMiddleware<MiddlewareTratamentoExcecao>();

using (var scope = app.Services.CreateScope())
{
    var aplicarMigracoes = builder.Configuration.GetValue<bool>("ApplyMigrations", true);

    if (aplicarMigracoes)
    {
        var bancoDados = scope.ServiceProvider.GetRequiredService<ContextoBancoDados>();
        await bancoDados.Database.MigrateAsync();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

public partial class Program;
