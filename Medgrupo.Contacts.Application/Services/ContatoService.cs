using Medgrupo.Contacts.Application.DTOs;
using Medgrupo.Contacts.Application.Interfaces;
using Medgrupo.Contacts.Domain.Entities;
using Medgrupo.Contacts.Domain.Exceptions;

namespace Medgrupo.Contacts.Application.Services;

public class ServicoContato : IServicoContato
{
    private readonly IRepositorioContato _repositorio;

    public ServicoContato(IRepositorioContato repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<RespostaContato> CriarAsync(RequisicaoCriarContato requisicao)
    {
        var contato = new Contato(requisicao.Nome, requisicao.DataNascimento, requisicao.Sexo);

        await _repositorio.AdicionarAsync(contato);
        await _repositorio.SalvarAlteracoesAsync();

        return Mapear(contato);
    }

    public async Task<List<RespostaContato>> ListarAtivosAsync()
    {
        var contatos = await _repositorio.ListarAtivosAsync();
        return contatos.Select(Mapear).ToList();
    }

    public async Task<RespostaContato> ObterAtivoPorIdAsync(Guid id)
    {
        var contato = await _repositorio.ObterAtivoPorIdAsync(id);

        if (contato is null)
            throw new ExcecaoDominio("Contato ativo n\u00E3o encontrado.");

        return Mapear(contato);
    }

    public async Task<RespostaContato> AtualizarAsync(Guid id, RequisicaoAtualizarContato requisicao)
    {
        var contato = await _repositorio.ObterAtivoPorIdAsync(id);

        if (contato is null)
            throw new ExcecaoDominio("Contato ativo n\u00E3o encontrado.");

        contato.Atualizar(requisicao.Nome, requisicao.DataNascimento, requisicao.Sexo);

        _repositorio.Atualizar(contato);
        await _repositorio.SalvarAlteracoesAsync();

        return Mapear(contato);
    }

    public async Task DesativarAsync(Guid id)
    {
        var contato = await _repositorio.ObterAtivoPorIdAsync(id);

        if (contato is null)
            throw new ExcecaoDominio("Contato ativo n\u00E3o encontrado.");

        contato.Desativar();

        _repositorio.Atualizar(contato);
        await _repositorio.SalvarAlteracoesAsync();
    }

    public async Task AtivarAsync(Guid id)
    {
        var contato = await _repositorio.ObterPorIdAsync(id);

        if (contato is null)
            throw new ExcecaoDominio("Contato n\u00E3o encontrado.");

        contato.Ativar();

        _repositorio.Atualizar(contato);
        await _repositorio.SalvarAlteracoesAsync();
    }

    public async Task ExcluirAsync(Guid id)
    {
        var contato = await _repositorio.ObterPorIdAsync(id);

        if (contato is null)
            throw new ExcecaoDominio("Contato n\u00E3o encontrado.");

        _repositorio.Remover(contato);
        await _repositorio.SalvarAlteracoesAsync();
    }

    private static RespostaContato Mapear(Contato contato)
    {
        return new RespostaContato
        {
            Id = contato.Id,
            Nome = contato.Nome,
            DataNascimento = contato.DataNascimento,
            Sexo = contato.Sexo,
            Idade = contato.Idade,
            Ativo = contato.Ativo
        };
    }
}
