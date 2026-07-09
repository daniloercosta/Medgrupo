using Medgrupo.Contacts.Application.DTOs;
using Medgrupo.Contacts.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Medgrupo.Contacts.Api.Controllers;

[ApiController]
[Route("api/contatos")]
public class ContatosController : ControllerBase
{
    private readonly IServicoContato _servico;

    public ContatosController(IServicoContato servico)
    {
        _servico = servico;
    }

    [HttpPost]
    [ProducesResponseType(typeof(RespostaContato), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar([FromBody] RequisicaoCriarContato requisicao)
    {
        var contato = await _servico.CriarAsync(requisicao);
        return CreatedAtAction(nameof(ObterPorId), new { id = contato.Id }, contato);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<RespostaContato>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar()
    {
        var contatos = await _servico.ListarAtivosAsync();
        return Ok(contatos);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(RespostaContato), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ObterPorId(Guid id)
    {
        var contato = await _servico.ObterAtivoPorIdAsync(id);
        return Ok(contato);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(RespostaContato), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] RequisicaoAtualizarContato requisicao)
    {
        var contato = await _servico.AtualizarAsync(id, requisicao);
        return Ok(contato);
    }

    [HttpPatch("{id:guid}/desativar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Desativar(Guid id)
    {
        await _servico.DesativarAsync(id);
        return NoContent();
    }

    [HttpPatch("{id:guid}/ativar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Ativar(Guid id)
    {
        await _servico.AtivarAsync(id);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Excluir(Guid id)
    {
        await _servico.ExcluirAsync(id);
        return NoContent();
    }
}
