using Medgrupo.Contacts.Domain.Enums;

namespace Medgrupo.Contacts.Application.DTOs;

public class RespostaContato
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public DateOnly DataNascimento { get; set; }
    public Sexo Sexo { get; set; }
    public int Idade { get; set; }
    public bool Ativo { get; set; }
}
