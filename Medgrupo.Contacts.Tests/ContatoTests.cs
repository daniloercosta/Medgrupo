using FluentAssertions;
using Medgrupo.Contacts.Domain.Entities;
using Medgrupo.Contacts.Domain.Enums;
using Medgrupo.Contacts.Domain.Exceptions;
using Xunit;

namespace Medgrupo.Contacts.Tests;

public class TestesContato
{
    [Fact]
    public void DeveCriarContatoValido()
    {
        var dataNascimento = DateOnly.FromDateTime(DateTime.Today.AddYears(-25));

        var contato = new Contato("Danilo Costa", dataNascimento, Sexo.Masculino);

        contato.Id.Should().NotBeEmpty();
        contato.Nome.Should().Be("Danilo Costa");
        contato.Ativo.Should().BeTrue();
        contato.Idade.Should().BeGreaterThanOrEqualTo(18);
    }

    [Fact]
    public void DeveValidarRegrasAoCriarEAtualizar()
    {
        Action nomeVazio = () => new Contato("", DateOnly.FromDateTime(DateTime.Today.AddYears(-25)), Sexo.Masculino);
        Action dataFutura = () => new Contato("Danilo Costa", DateOnly.FromDateTime(DateTime.Today.AddDays(1)), Sexo.Masculino);
        Action menorDeIdade = () => new Contato("João Silva", DateOnly.FromDateTime(DateTime.Today.AddYears(-17)), Sexo.Masculino);
        Action idadeZero = () => new Contato("Bebê Teste", DateOnly.FromDateTime(DateTime.Today), Sexo.Outro);

        nomeVazio.Should().Throw<ExcecaoDominio>().WithMessage("O nome do contato \u00E9 obrigat\u00F3rio.");
        dataFutura.Should().Throw<ExcecaoDominio>().WithMessage("A data de nascimento n\u00E3o pode ser maior que a data atual.");
        menorDeIdade.Should().Throw<ExcecaoDominio>().WithMessage("O contato deve ser maior de idade.");
        idadeZero.Should().Throw<ExcecaoDominio>().WithMessage("A idade n\u00E3o pode ser igual a zero.");

        var contato = new Contato("Maria Silva", DateOnly.FromDateTime(DateTime.Today.AddYears(-30)), Sexo.Feminino);
        contato.Desativar();

        var excecao = Assert.Throws<ExcecaoDominio>(() =>
            contato.Atualizar(
                "Maria Atualizada",
                DateOnly.FromDateTime(DateTime.Today.AddYears(-35)),
                Sexo.Feminino
            ));

        excecao.Message.Should().Be("N\u00E3o \u00E9 poss\u00EDvel editar um contato inativo.");
    }
}
