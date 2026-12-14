# API Loja Parceiros

API REST para gerenciamento de **clientes, produtos e pedidos**, desenvolvida em C# com ASP.NET Core/.NET 10. A solução utiliza arquitetura em camadas, Entity Framework Core e CQRS sem MediatR.

## Objetivo
Disponibilizar operações para administrar clientes e catálogo de produtos, além de controlar o ciclo de vida dos pedidos, mantendo as regras de negócio encapsuladas no Domínio.

## Funcionalidades

### Clientes
- Criar, consultar por ID, listar e buscar por nome.
- Contar clientes.
- Atualizar dados cadastrais e desativar clientes.

### Produtos
- Criar, consultar por ID, listar e buscar por nome.
- Contar produtos.
- Atualizar e desativar produtos.
- Controlar estoque.

### Pedidos
- Criar e consultar pedidos.
- Listar pedidos.
- Confirmar, enviar, entregar e cancelar pedidos.

> Consulte o Swagger/OpenAPI da aplicação em execução para conferir rotas, parâmetros, schemas e códigos HTTP exatos.

## Tecnologias e padrões
- C# / .NET 10 e ASP.NET Core Web API
- Entity Framework Core (provider InMemory na configuração atual)
- CQRS sem MediatR
- Repository Pattern e Unit of Work
- Decorator e Factory Method
- Injeção de Dependência
- Swagger / OpenAPI
- Serilog para logging
- xUnit para testes automatizados

## Arquitetura

| Projeto | Responsabilidade |
|---|---|
| `ApiLojaParceiros.API` | Controllers, middleware de exceções e composição HTTP. |
| `ApiLojaParceiros.Aplicacao` | DTOs, Commands, Queries, Handlers e contratos de persistência. |
| `ApiLojaParceiros.Dominio` | Entidades, regras de negócio, enums, exceções e fábricas. |
| `ApiLojaParceiros.Infraestrutura` | EF Core, DbContext, mapeamentos, repositórios, decoradores, UoW e DI. |

### Diagramas C4
O arquivo [`docs/diagramas/Arquitetura-C4.drawio`](docs/diagramas/Arquitetura-C4.drawio) contém páginas editáveis para:
1. **C1 — Contexto**: atores e sistema.
2. **C2 — Containers**: projetos/camadas e persistência.
3. **C3 — Componentes**: Controllers, Commands/Queries, Handlers, Domínio, contratos, repositórios e Unidade de Trabalho.

Edite e visualize o diagrama no [diagrams.net](https://app.diagrams.net/).

A descrição detalhada da árvore e dos componentes está em [`docs/ESTRUTURA_PROJETO.md`](docs/ESTRUTURA_PROJETO.md).

## Regras de negócio principais
- Um pedido nasce com status `Pendente`.
- Somente pedidos pendentes podem receber itens.
- A quantidade do item deve ser maior que zero.
- A confirmação exige ao menos um item e valida a disponibilidade do estoque.
- O estoque é baixado na confirmação, e não na criação do pedido.
- O preço unitário é registrado no item, preservando o valor histórico.
- Fluxo de status: `Pendente → Confirmado → Enviado → Entregue`.
- Pedidos pendentes ou confirmados podem ser cancelados conforme as regras do Domínio.
- O cancelamento de pedido confirmado restaura o estoque.
- Pedidos enviados ou entregues não podem ser cancelados pelo fluxo simples.

## Pré-requisitos
- SDK .NET 10.
- Git.
- Visual Studio com suporte ao .NET 10, VS Code ou Rider.

## Como executar

Clone o repositório:

```bash
git clone <URL_DO_REPOSITORIO>
cd <LojaParceiro>
```

Restaure e compile a solução na pasta que contém o `.sln`:

```bash
dotnet restore
dotnet build
```

Execute a API:

```bash
dotnet run --project src/ApiLojaParceiros.API/ApiLojaParceiros.API.csproj
```

Use o endereço HTTP/HTTPS exibido no terminal para acessar a interface Swagger (normalmente `/swagger`, se habilitada no ambiente).

## Testes

Execute todos os testes a partir da raiz da solução:

```bash
dotnet test
```

Última execução reportada durante o desenvolvimento:
- **58 testes unitários aprovados**
- **19 testes de integração aprovados**

Os totais podem mudar à medida que o projeto evoluir.

## Configuração e persistência
As configurações da API ficam em `src/ApiLojaParceiros.API/appsettings.json` e arquivos específicos de ambiente.

O provider InMemory facilita execução local e testes, mas não oferece persistência durável após o encerramento do processo. Para usar SQL Server ou PostgreSQL, será necessário configurar o provider, connection string e migrações correspondentes.

Não versione senhas, tokens ou credenciais. Utilize variáveis de ambiente ou Secret Manager para dados sensíveis.

## Logs e erros
O middleware `TratamentoExcecoesMiddleware` padroniza respostas de erro e evita expor detalhes internos. Os logs são gravados na pasta `logs/` conforme a configuração de logging. Recomenda-se não versionar arquivos de log gerados localmente.

## Evoluções possíveis
- Adicionar provider relacional e migrações.
- Automatizar build e testes em CI.
- Definir retenção e centralização dos logs.
- Documentar exemplos completos de requisições e respostas.
- Avaliar concorrência de estoque e transações no provider relacional.

## Licença
Defina e inclua aqui a licença escolhida antes de distribuir o projeto publicamente.
