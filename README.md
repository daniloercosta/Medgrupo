# Medgrupo.Contacts

API REST para o desafio tecnico de contatos, com criacao, edicao, listagem, visualizacao, ativacao, desativacao e exclusao.

## Stack

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- xUnit

## Estrutura

- `Medgrupo.Contacts.Api`: Controllers, Swagger e configuracao da API
- `Medgrupo.Contacts.Application`: DTOs, interfaces e services
- `Medgrupo.Contacts.Domain`: Entidades, enums e regras de negocio
- `Medgrupo.Contacts.Infrastructure`: EF Core, DbContext e repositorios
- `Medgrupo.Contacts.Tests`: Testes unitarios e de integracao

## Regras implementadas

- Nome do contato obrigatorio.
- Data de nascimento obrigatoria.
- Sexo obrigatorio.
- Idade calculada em tempo de execucao.
- Idade nao e persistida no banco.
- Contato precisa ser maior de idade.
- Idade nao pode ser igual a zero.
- Data de nascimento nao pode ser maior que a data atual.
- Listagem, visualizacao e edicao consideram apenas contatos ativos.
- Desativacao e logica, usando a propriedade `Ativo`.
- Exclusao e fisica.
- O schema e aplicado automaticamente no startup com `MigrateAsync()`.

## Endpoints

| Metodo | Rota                           | Descricao                |
| ------ | ------------------------------ | ------------------------ |
| POST   | `/api/contatos`                | Criar contato            |
| GET    | `/api/contatos`                | Listar contatos ativos   |
| GET    | `/api/contatos/{id}`           | Visualizar contato ativo |
| PUT    | `/api/contatos/{id}`           | Editar contato ativo     |
| PATCH  | `/api/contatos/{id}/desativar` | Desativar contato        |
| PATCH  | `/api/contatos/{id}/ativar`    | Ativar contato           |
| DELETE | `/api/contatos/{id}`           | Excluir contato          |

## Como executar

1. Configure a connection string em `Medgrupo.Contacts.Api/appsettings.json`.
2. Certifique-se de que o SQL Server esteja disponivel.
3. Execute a API:

```bash
dotnet run --project Medgrupo.Contacts.Api
```

A aplicacao cria o banco e aplica as migrations automaticamente no startup.

## Testes

```bash
dotnet test Medgrupo.Contacts.Tests/Medgrupo.Contacts.Tests.csproj
```

## Exemplo de criacao

```json
{
  "nome": "Danilo",
  "dataNascimento": "1995-05-10",
  "sexo": "Masculino"
}
```

## Observacao tecnica

A idade e uma propriedade calculada na entidade `Contato`, baseada na data de nascimento e na data atual. Por isso, ela nao e armazenada no banco de dados.
