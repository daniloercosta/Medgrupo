using FluentAssertions;
using Medgrupo.Contacts.Application.DTOs;
using Medgrupo.Contacts.Application.Services;
using Medgrupo.Contacts.Domain.Enums;
using Medgrupo.Contacts.Domain.Exceptions;
using Medgrupo.Contacts.Tests.Fakes;
using Xunit;

namespace Medgrupo.Contacts.Tests;

public class TestesServicoContato
{
    [Fact]
    public async Task DeveCriarEListarContatosAtivos()
    {
        var repositorio = new RepositorioContatoFalso();
        var servico = new ServicoContato(repositorio);

        var contatoAtivo = await servico.CriarAsync(new RequisicaoCriarContato
        {
            Nome = "Contato Ativo",
            DataNascimento = DateOnly.FromDateTime(DateTime.Today.AddYears(-25)),
            Sexo = Sexo.Outro
        });

        var contatoInativo = await servico.CriarAsync(new RequisicaoCriarContato
        {
            Nome = "Contato Inativo",
            DataNascimento = DateOnly.FromDateTime(DateTime.Today.AddYears(-40)),
            Sexo = Sexo.Outro
        });

        await servico.DesativarAsync(contatoInativo.Id);

        var contatos = await servico.ListarAtivosAsync();

        contatos.Should().ContainSingle();
        contatos[0].Id.Should().Be(contatoAtivo.Id);
        repositorio.SaveChangesCalled.Should().BeTrue();
    }

    [Fact]
    public async Task DeveBloquearConsultaDeContatoInativo()
    {
        var repositorio = new RepositorioContatoFalso();
        var servico = new ServicoContato(repositorio);

        var contato = await servico.CriarAsync(new RequisicaoCriarContato
        {
            Nome = "Contato Inativo",
            DataNascimento = DateOnly.FromDateTime(DateTime.Today.AddYears(-40)),
            Sexo = Sexo.Outro
        });

        await servico.DesativarAsync(contato.Id);

        Func<Task> acao = async () => await servico.ObterAtivoPorIdAsync(contato.Id);

        await acao.Should()
            .ThrowAsync<ExcecaoDominio>()
            .WithMessage("Contato ativo n\u00E3o encontrado.");
    }
}
