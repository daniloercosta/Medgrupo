using Medgrupo.Contacts.Domain.Entities;

namespace Medgrupo.Contacts.Application.Interfaces;

public interface IRepositorioContato
{
    Task<Contato?> ObterPorIdAsync(Guid id);
    Task<Contato?> ObterAtivoPorIdAsync(Guid id);
    Task<List<Contato>> ListarAtivosAsync();
    Task AdicionarAsync(Contato contato);
    void Atualizar(Contato contato);
    void Remover(Contato contato);
    Task SalvarAlteracoesAsync();
}
