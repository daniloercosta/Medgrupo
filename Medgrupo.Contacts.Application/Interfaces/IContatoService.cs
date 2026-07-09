using Medgrupo.Contacts.Application.DTOs;

namespace Medgrupo.Contacts.Application.Interfaces;

public interface IServicoContato
{
    Task<RespostaContato> CriarAsync(RequisicaoCriarContato requisicao);
    Task<List<RespostaContato>> ListarAtivosAsync();
    Task<RespostaContato> ObterAtivoPorIdAsync(Guid id);
    Task<RespostaContato> AtualizarAsync(Guid id, RequisicaoAtualizarContato requisicao);
    Task DesativarAsync(Guid id);
    Task AtivarAsync(Guid id);
    Task ExcluirAsync(Guid id);
}
