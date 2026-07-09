using Medgrupo.Contacts.Domain.Enums;
using Medgrupo.Contacts.Domain.Exceptions;

namespace Medgrupo.Contacts.Domain.Entities;

public class Contato
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public DateOnly DataNascimento { get; private set; }
    public Sexo Sexo { get; private set; }
    public bool Ativo { get; private set; }
    public DateTime CriadoEm { get; private set; }
    public DateTime? AtualizadoEm { get; private set; }

    public int Idade => CalcularIdade(DataNascimento, DateOnly.FromDateTime(DateTime.Today));

    private Contato()
    {
    }

    public Contato(string nome, DateOnly dataNascimento, Sexo sexo)
    {
        Id = Guid.NewGuid();
        Ativo = true;
        CriadoEm = DateTime.UtcNow;

        DefinirNome(nome);
        DefinirDataNascimento(dataNascimento);
        DefinirSexo(sexo);
    }

    public void Atualizar(string nome, DateOnly dataNascimento, Sexo sexo)
    {
        if (!Ativo)
            throw new ExcecaoDominio("N\u00E3o \u00E9 poss\u00EDvel editar um contato inativo.");

        DefinirNome(nome);
        DefinirDataNascimento(dataNascimento);
        DefinirSexo(sexo);

        AtualizadoEm = DateTime.UtcNow;
    }

    public void Ativar()
    {
        Ativo = true;
        AtualizadoEm = DateTime.UtcNow;
    }

    public void Desativar()
    {
        Ativo = false;
        AtualizadoEm = DateTime.UtcNow;
    }

    private void DefinirNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoDominio("O nome do contato \u00E9 obrigat\u00F3rio.");

        if (nome.Trim().Length < 3)
            throw new ExcecaoDominio("O nome do contato deve possuir pelo menos 3 caracteres.");

        Nome = nome.Trim();
    }

    private void DefinirDataNascimento(DateOnly dataNascimento)
    {
        var hoje = DateOnly.FromDateTime(DateTime.Today);

        if (dataNascimento > hoje)
            throw new ExcecaoDominio("A data de nascimento n\u00E3o pode ser maior que a data atual.");

        var idade = CalcularIdade(dataNascimento, hoje);

        if (idade == 0)
            throw new ExcecaoDominio("A idade n\u00E3o pode ser igual a zero.");

        if (idade < 18)
            throw new ExcecaoDominio("O contato deve ser maior de idade.");

        DataNascimento = dataNascimento;
    }

    private void DefinirSexo(Sexo sexo)
    {
        if (!Enum.IsDefined(typeof(Sexo), sexo))
            throw new ExcecaoDominio("Sexo inv\u00E1lido.");

        Sexo = sexo;
    }

    public static int CalcularIdade(DateOnly dataNascimento, DateOnly hoje)
    {
        var idade = hoje.Year - dataNascimento.Year;

        if (dataNascimento > hoje.AddYears(-idade))
            idade--;

        return idade;
    }
}
