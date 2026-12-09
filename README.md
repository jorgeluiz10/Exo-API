# ExoApi

API REST para gerenciamento de projetos, desenvolvida em **ASP.NET Core (.NET 10)** com **SQL Server**, **Entity Framework Core**, autenticação **JWT** e documentação **Swagger**.

## Arquitetura em camadas

```
Controllers   -> recebem as requisições HTTP e devolvem os status codes
Services      -> regras de negócio
Repositories  -> acesso a dados (EF Core)
Models / DTOs -> entidades e contratos de entrada e saída
Contexts      -> DbContext e criação do administrador inicial
Middleware    -> tratamento global de exceções
Exceptions    -> exceções de negócio (404, 409, 400, 401)
```

## Pré-requisitos

- [.NET SDK](https://dotnet.microsoft.com/download) (10 ou mais recente)
- SQL Server (Express, Developer ou LocalDB) e SSMS ou Azure Data Studio
- VS Code com a extensão C# Dev Kit
- Insomnia ou Postman (opcional, o Swagger já permite testar)

## Como executar

1. Execute o script `Database/db.sql` no SQL Server (cria o banco `ExoApi`, as tabelas `Projetos` e `Usuarios` e um projeto de exemplo).
2. Ajuste a connection string em `appsettings.json` se necessário (padrão: `Server=localhost;Database=ExoApi;Trusted_Connection=True;TrustServerCertificate=True;`).
3. Troque `Jwt:Key` por uma chave sua, com 32 caracteres ou mais.
4. No terminal, dentro da pasta do projeto:

```bash
dotnet restore
dotnet run
```

5. Abra o Swagger na URL exibida no terminal, por exemplo `https://localhost:7000/swagger`.

Na primeira execução a API cria o administrador inicial (senha salva com hash BCrypt):

| E-mail | Senha |
|---|---|
| admin@exoapi.com | Admin@123 |

Altere esses valores em `appsettings.json` (`AdminInicial`) antes de usar fora de um ambiente de estudo.

## Endpoints

| Método | Rota | Acesso | Status |
|---|---|---|---|
| POST | /api/auth/login | Público | 200, 400, 401 |
| POST | /api/auth/registrar | Público (cria perfil Comum) | 201, 400, 409 |
| GET | /api/projetos | Público | 200 |
| GET | /api/projetos/{id} | Público | 200, 404 |
| POST | /api/projetos | Autenticado | 201, 400, 401, 409 |
| PUT | /api/projetos/{id} | Autenticado | 200, 400, 401, 404, 409 |
| DELETE | /api/projetos/{id} | Somente Administrador | 204, 401, 403, 404 |

Erros inesperados retornam 500 com resposta padronizada (`ProblemDetails`), sem expor detalhes internos.

## Como testar a autorização

1. `POST /api/auth/login` com o administrador e copie o `token`.
2. No Swagger, clique em **Authorize** e cole o token.
3. `DELETE /api/projetos/1` retorna **204**.
4. Registre outro usuário em `/api/auth/registrar`, faça login com ele e tente o DELETE: retorna **403**. Sem token, retorna **401**.

## Exemplo de corpo para POST/PUT

```json
{
  "nome": "Meu projeto",
  "descricao": "Descrição opcional",
  "dataInicio": "2026-02-01",
  "status": "EmAndamento"
}
```

Valores de `status`: `Planejado`, `EmAndamento`, `Concluido`, `Cancelado`.
