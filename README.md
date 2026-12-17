# ProductClientHub

API REST em **C# e .NET 8** para cadastro e gestão de clientes e seus produtos vinculados.

Este projeto nasceu nos meus estudos de C#/.NET com foco em organizar o código além do básico de controller + banco: em vez de misturar regra de negócio, validação e tratamento de erro no mesmo arquivo, dividi a solução em projetos separados, usando o padrão **UseCases**, validação com **FluentValidation** e um filtro global de exceções.

## Tecnologias

- C# / .NET 8 (`net8.0`)
- ASP.NET Core Web API
- Entity Framework Core 9 + SQLite
- FluentValidation 12
- Swagger / OpenAPI (`Swashbuckle.AspNetCore`)

## Como executar

Pré-requisito: SDK do .NET 8 instalado.

```bash
git clone https://github.com/maspoxajoao/ProductClientHub.git
cd ProductClientHub
```

> **Atenção antes de rodar:** em `ProductClientHub.API/Infrastructure/ProductClientHubDbContext.cs`, o caminho do arquivo SQLite (`Data Source=...`) ainda aponta para um diretório local do meu ambiente de desenvolvimento. Ajuste esse caminho para um arquivo `.db` válido na sua máquina antes de subir a API.

Depois de ajustar o caminho do SQLite:

```bash
dotnet restore
dotnet run --project ProductClientHub.API
```

Em ambiente de desenvolvimento, a documentação interativa fica disponível no **Swagger** (`/swagger`).

## Endpoints

### Clientes (`/api/Clients`)

| Método | Rota | Descrição | Resposta |
|---|---|---|---|
| `POST` | `/api/Clients` | Cadastra um novo cliente | `201 Created` |
| `GET` | `/api/Clients` | Lista todos os clientes cadastrados | `200 OK` ou `204 No Content` |
| `GET` | `/api/Clients/{id}` | Busca um cliente por `Guid` com seus produtos (`Include`) | `200 OK` |
| `PUT` | `/api/Clients/{id}` | Atualiza os dados de um cliente | `204 No Content` |
| `DELETE` | `/api/Clients/{id}` | Remove um cliente pelo `id` | `204 No Content` |

### Produtos (`/api/Product`)

| Método | Rota | Descrição | Resposta |
|---|---|---|---|
| `POST` | `/api/Product/{clientId}` | Cadastra um produto vinculado a um cliente | `201 Created` |
| `DELETE` | `/api/Product/{id}` | Remove um produto pelo `id` | `204 No Content` |

### Tratamento de erros

Todas as exceções de domínio herdam de `ProductClientHubException` e são capturadas centralmente pelo `ExceptionFilter` (`IExceptionFilter`), devolvendo uma resposta padronizada:

| Situação | Resposta |
|---|---|
| Dados inválidos na requisição (FluentValidation) | `400 Bad Request` com lista de erros |
| Cliente ou produto não encontrado | `404 Not Found` |
| Erro inesperado no servidor | `500 Internal Server Error` |

### Exemplos de requisição

```http
POST /api/Clients
Content-Type: application/json

{
  "name": "Maria Souza",
  "email": "maria@email.com"
}
```

```http
POST /api/Product/{clientId}
Content-Type: application/json

{
  "name": "Notebook",
  "brand": "Lenovo",
  "price": 3500.00
}
```

## Estrutura da solução

A solução (`ProductClientHub.sln`) foi separada em 3 projetos para isolar responsabilidades:

```text
ProductClientHub/
├── ProductClientHub.API/
│   ├── Controllers/           # ClientsController e ProductController
│   ├── Entities/              # EntityBase (Guid), Client e Product (1:N)
│   ├── Filters/               # ExceptionFilter global
│   ├── Infrastructure/        # ProductClientHubDbContext (EF Core + SQLite)
│   ├── UseCases/              # Regras de negócio separadas por ação (Clients e Products)
│   └── Program.cs
├── ProductClientHub.Communication/
│   ├── Requests/              # DTOs de entrada (RequestClientJson, RequestProductJson)
│   └── Responses/             # DTOs de saída e payload padronizado de erros
└── ProductClientHub.Exceptions/
    └── ExceptionsBase/        # Hierarquia de exceções de domínio com HttpStatusCode
```

## O que aprendi construindo este projeto

- **Separar projetos na Solution (`.sln`):** deixar contratos de entrada/saída (`Communication`) e exceções (`Exceptions`) desacoplados da camada da API facilita manter o código organizado conforme cresce.
- **Padrão UseCases:** em vez de serviços gigantes com dezenas de métodos, cada ação (`Register`, `Update`, `GetById`, `Delete`) fica isolada com sua própria validação.
- **Filtro global de exceções:** centralizar o tratamento no `ExceptionFilter` tirou a necessidade de repetir `try/catch` em todos os endpoints.

## Limitações conhecidas e próximos passos

- [x] Separação em 3 projetos (`API`, `Communication`, `Exceptions`)
- [x] Validação com FluentValidation e tratamento global via `ExceptionFilter`
- [x] Relacionamento 1:N entre `Client` e `Product` com EF Core
- [ ] Mover a connection string do SQLite de `ProductClientHubDbContext.cs` para `appsettings.json` (e evoluir para PostgreSQL com Docker)
- [ ] Configurar Injeção de Dependência (`AddDbContext` e `UseCases`) no `Program.cs` em vez de instanciar com `new`
- [ ] Adicionar migrations do Entity Framework Core
- [ ] Escrever testes automatizados (unitários e de integração)
- [ ] Ajustar detalhes pendentes: adicionar `[ApiController]` em `ProductController`, corrigir anotações de `404` no Swagger em `ClientsController` e remover a redeclaração de `Id` em `Product.cs`

## Autor

**João Victor** · [LinkedIn](https://www.linkedin.com/in/joaovictorbragasoares/)
