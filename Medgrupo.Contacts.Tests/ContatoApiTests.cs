using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Medgrupo.Contacts.Api;
using Medgrupo.Contacts.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace Medgrupo.Contacts.Tests;

public class TestesApiContato
{
    private static readonly InMemoryDatabaseRoot DatabaseRoot = new();

    [Fact]
    public async Task Crud_Completo_DeveFuncionarFimAFim()
    {
        await using var fabrica = CriarFabrica();
        var cliente = fabrica.CreateClient();

        var respostaCriacao = await cliente.PostAsJsonAsync("/api/contatos", new
        {
            nome = "Carlos Silva",
            dataNascimento = DateOnly.FromDateTime(DateTime.Today.AddYears(-28)),
            sexo = "Masculino"
        });

        respostaCriacao.EnsureSuccessStatusCode();

        var criado = await respostaCriacao.Content.ReadFromJsonAsync<JsonElement>();
        var id = criado.GetProperty("id").GetGuid();

        var respostaObter = await cliente.GetAsync($"/api/contatos/{id}");
        respostaObter.EnsureSuccessStatusCode();

        var respostaAtualizacao = await cliente.PutAsJsonAsync($"/api/contatos/{id}", new
        {
            nome = "Carlos Atualizado",
            dataNascimento = DateOnly.FromDateTime(DateTime.Today.AddYears(-29)),
            sexo = "Masculino"
        });

        respostaAtualizacao.EnsureSuccessStatusCode();

        var atualizado = await respostaAtualizacao.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Carlos Atualizado", atualizado.GetProperty("nome").GetString());

        var respostaExclusao = await cliente.DeleteAsync($"/api/contatos/{id}");
        Assert.Equal(HttpStatusCode.NoContent, respostaExclusao.StatusCode);

        var respostaAposExclusao = await cliente.GetAsync($"/api/contatos/{id}");
        Assert.Equal(HttpStatusCode.BadRequest, respostaAposExclusao.StatusCode);

        var payload = await respostaAposExclusao.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Contato ativo n\u00E3o encontrado.", payload.GetProperty("mensagem").GetString());
    }

    [Fact]
    public async Task Criar_DeveRetornarBadRequest_QuandoMenorDeIdade()
    {
        await using var fabrica = CriarFabrica();
        var cliente = fabrica.CreateClient();

        var resposta = await cliente.PostAsJsonAsync("/api/contatos", new
        {
            nome = "Joao Lima",
            dataNascimento = DateOnly.FromDateTime(DateTime.Today.AddYears(-10)),
            sexo = "Masculino"
        });

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);

        var payload = await resposta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("O contato deve ser maior de idade.", payload.GetProperty("mensagem").GetString());
    }

    private static WebApplicationFactory<Program> CriarFabrica()
    {
        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Development");
                builder.ConfigureAppConfiguration((_, config) =>
                {
                    var valores = new Dictionary<string, string?>
                    {
                        ["ApplyMigrations"] = "false"
                    };

                    config.AddInMemoryCollection(valores);
                });

                builder.ConfigureServices(services =>
                {
                    services.RemoveAll<DbContextOptions<ContextoBancoDados>>();
                    services.RemoveAll<ContextoBancoDados>();

                    services.AddDbContext<ContextoBancoDados>(options =>
                    {
                        options.UseInMemoryDatabase("ContatoApiTests", DatabaseRoot);
                    });
                });
            });
    }
}
