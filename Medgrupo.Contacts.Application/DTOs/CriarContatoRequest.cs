using Medgrupo.Contacts.Domain.Enums;

namespace Medgrupo.Contacts.Application.DTOs;

public class RequisicaoCriarContato
{
    public string Nome { get; set; } = string.Empty;
    public DateOnly DataNascimento { get; set; }
    public Sexo Sexo { get; set; }
}
