using Medgrupo.Contacts.Application.Interfaces;
using Medgrupo.Contacts.Domain.Entities;
using Medgrupo.Contacts.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Medgrupo.Contacts.Infrastructure.Repositories;

public class RepositorioContato : IRepositorioContato
{
    private readonly ContextoBancoDados _contexto;

    public RepositorioContato(ContextoBancoDados contexto)
    {
        _contexto = contexto;
    }

    public async Task<Contato?> ObterPorIdAsync(Guid id)
    {
        return await _contexto.Contatos
            .FirstOrDefaultAsync(contato => contato.Id == id);
    }

    public async Task<Contato?> ObterAtivoPorIdAsync(Guid id)
    {
        return await _contexto.Contatos
            .FirstOrDefaultAsync(contato => contato.Id == id && contato.Ativo);
    }

    public async Task<List<Contato>> ListarAtivosAsync()
    {
        return await _contexto.Contatos
            .Where(contato => contato.Ativo)
            .OrderBy(contato => contato.Nome)
            .ToListAsync();
    }

    public async Task AdicionarAsync(Contato contato)
    {
        await _contexto.Contatos.AddAsync(contato);
    }

    public void Atualizar(Contato contato)
    {
        _contexto.Contatos.Update(contato);
    }

    public void Remover(Contato contato)
    {
        _contexto.Contatos.Remove(contato);
    }

    public async Task SalvarAlteracoesAsync()
    {
        await _contexto.SaveChangesAsync();
    }
}
