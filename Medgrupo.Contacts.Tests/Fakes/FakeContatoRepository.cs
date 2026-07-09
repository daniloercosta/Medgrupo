using Medgrupo.Contacts.Application.Interfaces;
using Medgrupo.Contacts.Domain.Entities;

namespace Medgrupo.Contacts.Tests.Fakes;

public class RepositorioContatoFalso : IRepositorioContato
{
    private readonly List<Contato> _contatos = [];

    public bool SaveChangesCalled { get; private set; }

    public Task<Contato?> ObterPorIdAsync(Guid id)
    {
        return Task.FromResult(_contatos.FirstOrDefault(contato => contato.Id == id));
    }

    public Task<Contato?> ObterAtivoPorIdAsync(Guid id)
    {
        return Task.FromResult(_contatos.FirstOrDefault(contato => contato.Id == id && contato.Ativo));
    }

    public Task<List<Contato>> ListarAtivosAsync()
    {
        var contatosAtivos = _contatos
            .Where(contato => contato.Ativo)
            .OrderBy(contato => contato.Nome)
            .ToList();

        return Task.FromResult(contatosAtivos);
    }

    public Task AdicionarAsync(Contato contato)
    {
        _contatos.Add(contato);
        return Task.CompletedTask;
    }

    public void Atualizar(Contato contato)
    {
    }

    public void Remover(Contato contato)
    {
        _contatos.Remove(contato);
    }

    public Task SalvarAlteracoesAsync()
    {
        SaveChangesCalled = true;
        return Task.CompletedTask;
    }
}
