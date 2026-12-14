# Estrutura de Pastas — API Loja Parceiros

## 1. Objetivo

Este documento apresenta a organização física da solução **API Loja Parceiros**, explica a responsabilidade de cada pasta e demonstra como os projetos se relacionam com o padrão MVC, com a arquitetura em camadas e com a separação CQRS.

A documentação prioriza a **estrutura de diretórios e suas responsabilidades**. Os arquivos individuais são citados apenas quando ajudam a identificar o papel de uma pasta.

## 2. Visão geral da solução

A solução está organizada em quatro projetos de produção e dois projetos de testes:

| Projeto | Responsabilidade principal |
|---|---|
| `ApiLojaParceiros.API` | Camada de apresentação HTTP: recebe requisições e devolve respostas. |
| `ApiLojaParceiros.Aplicacao` | Orquestra os casos de uso e define contratos utilizados pela aplicação. |
| `ApiLojaParceiros.Dominio` | Modelo de domínio: conceitos, estados e regras de negócio. |
| `ApiLojaParceiros.Infraestrutura` | Implementa persistência e detalhes técnicos. |
| `ApiLojaParceiros.TestesUnitarios` | Verifica isoladamente comportamentos de unidades da aplicação. |
| `ApiLojaParceiros.TestesIntegracao` | Verifica a integração entre componentes, exercitando a API e seus fluxos. |

A solução combina arquitetura em camadas com **CQRS**: operações que alteram dados são organizadas como Commands e operações de leitura como Queries. Os Handlers executam esses casos de uso sem utilização do MediatR.

## 3. Como o padrão MVC está representado

MVC significa **Model–View–Controller**. Como esta solução é uma API REST, ela não implementa o MVC tradicional de páginas HTML renderizadas no servidor. O padrão é aplicado da seguinte forma:

| Elemento | Onde está na solução | Papel nesta aplicação |
|---|---|---|
| **Model** | `ApiLojaParceiros.Dominio/Entidades` | Representa o modelo de negócio, seu estado e suas regras. As pastas `Enumeradores`, `Excecoes` e `Fabricas` dão suporte ao modelo. |
| **View** | Não há pasta/camada View tradicional | A API retorna dados serializados em JSON. A aplicação cliente (web, mobile ou outra integração) é responsável por apresentar esses dados ao usuário. |
| **Controller** | `ApiLojaParceiros.API/Controllers` | Recebe requisições HTTP, encaminha a operação para a Aplicação e produz a resposta HTTP. Não deve concentrar regras de negócio nem acessar diretamente o banco. |

Há componentes que complementam o MVC, mas **não são elementos do MVC clássico**:

- **DTOs** (`Aplicacao/Contratos/DTOs`): modelos de transporte para entrada e saída da API. Não são entidades do Model nem Views.
- **Commands, Queries e Handlers** (`Aplicacao/Features`): implementam a organização CQRS e coordenam os casos de uso acionados pelos Controllers.
- **Repositórios e EF Core** (`Infraestrutura/Persistencia`): realizam o acesso e a persistência do Model.
- **Middlewares e configuração** (`API/Middlewares`, `Program.cs`): dão suporte ao pipeline HTTP e à composição da aplicação.
- **Idempotência** (`Aplicacao/Idempotencia` e `Aplicacao/Contratos/Idempotencia`): capacidade transversal que evita reexecutar uma operação já concluída quando a mesma chave e o mesmo payload são enviados novamente; não é um elemento formal do MVC.

Em resumo: **Controller = API/Controllers; Model = Domínio/Entidades; View = não existe como camada server-side nesta API; JSON = formato de resposta; DTO = contrato de transporte; Handler = execução do caso de uso.**

## 4. Estrutura de pastas

A árvore abaixo consolida os diretórios visíveis nas capturas fornecidas. Os arquivos foram omitidos em sua maioria para destacar a organização por pastas. Diretórios internos que estavam recolhidos no Visual Studio não foram presumidos.

```text
ApiLojaParceiros/
├── src/
│   ├── ApiLojaParceiros.API/
│   │   ├── Connected Services/
│   │   ├── Properties/
│   │   ├── Controllers/
│   │   ├── logs/
│   │   └── Middlewares/
│   │
│   ├── ApiLojaParceiros.Aplicacao/
│   │   ├── Contratos/
│   │   │   ├── DTOs/
│   │   │   │   ├── Clientes/
│   │   │   │   ├── Pedidos/
│   │   │   │   └── Produtos/
│   │   │   ├── Idempotencia/
│   │   │   └── Persistencia/
│   │   ├── Features/
│   │   │   ├── Clientes/
│   │   │   ├── Pedidos/
│   │   │   └── Produtos/
│   │   └── Idempotencia/
│   │       ├── Clientes/
│   │       │   ├── Comandos/
│   │       │   └── Consultas/
│   │       ├── Pedidos/
│   │       │   ├── Comandos/
│   │       │   └── Consultas/
│   │       └── Produtos/
│   │           ├── Comandos/
│   │           └── Consultas/
│   │
│   ├── ApiLojaParceiros.Dominio/
│   │   ├── Entidades/
│   │   ├── Enumeradores/
│   │   ├── Excecoes/
│   │   └── Fabricas/
│   │       └── Pedido/
│   │
│   └── ApiLojaParceiros.Infraestrutura/
│       ├── Configuracao/
│       └── Persistencia/
│           ├── Contexto/
│           ├── Decoradores/
│           ├── Mapeamentos/
│           └── Repositorios/
│
└── tests/
    ├── ApiLojaParceiros.TestesIntegracao/
    │   ├── Clientes/
    │   ├── Infraestrutura/
    │   ├── Pedidos/
    │   └── Produtos/
    │
    └── ApiLojaParceiros.TestesUnitarios/
        ├── Aplicacao/
        ├── Dominio/
        └── Infraestrutura/
```

> **Observação sobre o Visual Studio:** o nó `Dependências` exibido sob os projetos é uma representação do ambiente de desenvolvimento, não uma pasta física do código-fonte. Os arquivos `*.csproj` e arquivos temporários `*.Backup.tmp` não são diretórios; os arquivos temporários de backup não devem ser tratados como parte da arquitetura da aplicação.

## 5. Responsabilidade das pastas de produção

### 5.1 `src/ApiLojaParceiros.API` — apresentação e Controllers

É a entrada HTTP do sistema. Seu papel, em relação ao MVC, é implementar o **Controller** e configurar o pipeline que recebe e responde às requisições.

| Pasta | Responsabilidade |
|---|---|
| `Controllers/` | Agrupa os Controllers por recurso de negócio: clientes, produtos e pedidos. Recebe as requisições, aciona os casos de uso e devolve respostas HTTP. É a implementação direta do componente **Controller** do MVC. |
| `Middlewares/` | Agrupa componentes transversais do pipeline HTTP, como o tratamento global de exceções. Não é parte do MVC, mas dá suporte ao processamento das requisições. |
| `Properties/` | Guarda configurações e metadados do projeto utilizados pelo ambiente de desenvolvimento e execução. |
| `Connected Services/` | Agrupa referências/configurações de serviços conectados pelo Visual Studio, quando aplicável. |
| `logs/` | Destino dos arquivos de log gerados durante a execução. É uma pasta operacional, não uma camada MVC. |

Arquivos de configuração e inicialização que ficam na raiz do projeto:
- `Program.cs`: registra dependências e configura o pipeline HTTP.
- `appsettings.json`: concentra configurações da aplicação.
- `ApiLojaParceiros.API.http`: contém chamadas HTTP úteis para testes manuais durante o desenvolvimento.

**Relação com MVC:** esta camada contém os Controllers. Ela não contém o Model de negócio nem Views HTML. Os Controllers devem permanecer enxutos, delegando o processamento à Aplicação.

### 5.2 `src/ApiLojaParceiros.Aplicacao` — casos de uso e contratos

Organiza as operações do sistema por funcionalidade. Esta camada não corresponde a um elemento formal do MVC clássico; ela complementa os Controllers, separando a coordenação dos casos de uso das responsabilidades HTTP.

| Pasta | Responsabilidade |
|---|---|
| `Contratos/` | Reúne os contratos utilizados pela Aplicação para comunicação com outras camadas e os modelos de transporte. |
| `Contratos/DTOs/` | Agrupa os DTOs por recurso (`Clientes`, `Pedidos` e `Produtos`). Define os dados recebidos e devolvidos pela API, sem expor diretamente as entidades de domínio. |
| `Contratos/Persistencia/` | Define as abstrações de repositórios e Unidade de Trabalho utilizadas pelos casos de uso. A Aplicação depende das interfaces, não das implementações concretas. |
| `Features/` | Agrupa os casos de uso por contexto funcional (`Clientes`, `Pedidos` e `Produtos`). |
| `Features/Clientes/` | Reúne operações e consultas relacionadas a clientes. |
| `Features/Pedidos/` | Reúne operações e consultas relacionadas a pedidos e seu ciclo de vida. |
| `Features/Produtos/` | Reúne operações e consultas relacionadas a produtos. |
| `Comandos/` | Em cada funcionalidade, organiza operações que alteram o estado do sistema (criação, atualização, desativação, confirmação, cancelamento etc.). |
| `Consultas/` | Em cada funcionalidade, organiza operações de leitura, como listagem, contagem, busca por nome e obtenção por identificador. |

Dentro de `Comandos/` e `Consultas/`, os **Commands/Queries** representam a intenção da operação e os **Handlers** executam o caso de uso. Essa separação é a aplicação de CQRS.

**Relação com MVC:** DTOs não são Views; são contratos de transporte. Handlers não são Controllers; executam a lógica de aplicação chamada pelos Controllers. A Aplicação coordena os casos de uso, enquanto o Model de negócio permanece no Domínio.

#### Idempotência na camada Aplicação

A solução também possui uma área dedicada ao controle de idempotência, distribuída entre contratos e implementação do serviço:

| Pasta / componente | Responsabilidade |
|---|---|
| `Contratos/Idempotencia/` | Define as abstrações de idempotência utilizadas pelos casos de uso. |
| `IServicoIdempotencia.cs` | Contrato para consultar um resultado já processado e registrar o resultado de uma nova operação. |
| `Idempotencia/` | Reúne os componentes que implementam e padronizam o mecanismo na camada Aplicação. |
| `CabecalhosIdempotencia.cs` | Centraliza o nome do cabeçalho HTTP `Idempotency-Key`. |
| `OperacoesIdempotencia.cs` | Centraliza os identificadores `criar-cliente`, `criar-produto` e `criar-pedido`. |
| `ServicoIdempotencia.cs` | Consulta resultados anteriores, calcula o hash SHA-256 do payload, valida a reutilização da chave e serializa o resultado para recuperação posterior. |

O serviço trabalha com quatro informações:
- **Operação:** identifica o caso de uso.
- **Chave:** identifica a tentativa lógica informada pelo consumidor no cabeçalho `Idempotency-Key`.
- **Payload:** conteúdo usado para calcular o hash e verificar se a chave está sendo reutilizada com os mesmos dados.
- **Resultado:** objeto retornado pelo caso de uso, serializado para ser recuperado em uma repetição.

O contrato `IServicoIdempotencia` fica em `Contratos/Idempotencia` porque representa uma abstração consumida pelos casos de uso. A implementação `ServicoIdempotencia` fica em `Aplicacao/Idempotencia`, junto das constantes de cabeçalho e de identificação das operações.

A persistência dos registros é delegada ao contrato `IRepositorioIdempotencia`, na área de contratos de persistência, e à sua implementação na Infraestrutura. O serviço adiciona o registro; o caso de uso deve confirmar essa inclusão junto com as demais alterações por meio da Unidade de Trabalho.

**Comportamento do serviço apresentado:**
1. Se a chave estiver ausente ou vazia, a consulta retorna o valor padrão e o registro não é realizado. Portanto, no código atual, a chave é opcional.
2. Se já existir registro para a combinação operação/chave, o serviço calcula o hash do payload recebido.
3. Se o hash for diferente, lança `ConflitoOperacaoException`, indicando que a chave foi reutilizada com outro conteúdo.
4. Se o hash for igual, desserializa e devolve o resultado anteriormente armazenado.
5. Se não houver registro, o caso de uso continua o processamento e pode registrar o resultado ao final.

**Relação com MVC:** idempotência não é um elemento do MVC clássico. É uma capacidade transversal que complementa o fluxo iniciado pelo Controller. O Controller obtém o cabeçalho HTTP; o serviço da Aplicação verifica a repetição; o Handler executa o caso de uso; e o repositório da Infraestrutura persiste o registro. O serviço de idempotência não é Model, View nem Controller.

**Limite técnico importante:** a sequência “consultar → executar → registrar” não elimina, sozinha, uma corrida entre duas requisições simultâneas com a mesma chave. Para uma garantia robusta em produção, o provider relacional deve impor unicidade para a combinação operação/chave, e o fluxo deve tratar conflito de inserção e transações. O provider InMemory permite testar o fluxo básico, mas não comprova essas garantias de concorrência.

### 5.3 `src/ApiLojaParceiros.Dominio` — Model de negócio

É o núcleo do negócio e representa o **Model** na arquitetura da solução. Deve manter as regras e invariantes independentemente de HTTP, banco de dados ou tecnologia de persistência.

| Pasta | Responsabilidade |
|---|---|
| `Entidades/` | Agrupa os objetos centrais do negócio, como Cliente, Produto, Pedido e ItemPedido. As entidades mantêm estado e comportamentos que protegem as regras de negócio. |
| `Enumeradores/` | Define conjuntos fechados de valores do domínio, como os estados possíveis de um pedido. |
| `Excecoes/` | Reúne exceções específicas para representar violações de regras ou conflitos de operação do negócio. |
| `Fabricas/` | Centraliza a criação de objetos de domínio quando essa criação precisa ser encapsulada ou possuir variações. |
| `Fabricas/Pedido/` | Especializa as fábricas relacionadas à criação de pedidos. |

**Relação com MVC:** esta é a representação principal do **Model**. Não é uma pasta de Models de apresentação: contém o modelo de domínio, com comportamento e regras, e não apenas estruturas de dados.

### 5.4 `src/ApiLojaParceiros.Infraestrutura` — implementações técnicas

Contém detalhes técnicos que dão suporte aos casos de uso, principalmente persistência. Implementa os contratos definidos pela Aplicação e mantém os detalhes do Entity Framework Core fora do Domínio.

| Pasta | Responsabilidade |
|---|---|
| `Configuracao/` | Agrupa a configuração técnica e o registro das implementações no contêiner de injeção de dependência. |
| `Persistencia/` | Reúne os componentes de acesso, mapeamento e gravação de dados. |
| `Persistencia/Contexto/` | Contém o contexto do Entity Framework Core, responsável por representar a sessão de persistência e expor os conjuntos de entidades. |
| `Persistencia/Decoradores/` | Agrupa Decorators que envolvem repositórios para adicionar comportamentos sem modificar a implementação principal. |
| `Persistencia/Mapeamentos/` | Define como as entidades e seus relacionamentos são mapeados pelo EF Core para o provider de dados. |
| `Persistencia/Repositorios/` | Implementa os contratos de repositório definidos na Aplicação, concentrando consultas e operações de persistência. |

O arquivo `UnidadeDeTrabalho.cs` fica diretamente em `Persistencia/` e implementa a confirmação das alterações por meio do contexto do EF Core.

**Relação com MVC:** Infraestrutura não é um componente do MVC clássico. Ela oferece os mecanismos técnicos para carregar e persistir o Model. Os Controllers não devem depender diretamente do contexto ou dos repositórios concretos.

## 6. Estrutura da camada de testes

Os testes estão separados em um diretório `tests/`, fora de `src/`. Essa separação mantém o código de produção independente do código de validação e deixa explícito o objetivo de cada projeto de teste.

### 6.1 `tests/ApiLojaParceiros.TestesUnitarios`

Projeto destinado a validar unidades de comportamento de forma isolada, com dependências controladas por mocks, fakes ou implementações em memória, conforme o teste.

| Pasta | Escopo |
|---|---|
| `Aplicacao/` | Testes dos casos de uso e comportamentos da camada Aplicação, incluindo Handlers e coordenação de operações. |
| `Dominio/` | Testes das entidades, regras de negócio, validações, transições de estado e fábricas do Domínio. |
| `Infraestrutura/` | Testes de componentes técnicos da Infraestrutura, como repositórios, Decorators e Unidade de Trabalho, quando aplicável. |

**Objetivo:** localizar falhas em uma unidade específica sem depender da execução completa da API ou de serviços externos.

### 6.2 `tests/ApiLojaParceiros.TestesIntegracao`

Projeto destinado a verificar se diferentes partes da solução funcionam corretamente em conjunto. Pela estrutura apresentada, os testes estão organizados por recurso e infraestrutura.

| Pasta | Escopo |
|---|---|
| `Clientes/` | Testes de integração dos fluxos relacionados a clientes, como operações expostas pela API e seus resultados. |
| `Pedidos/` | Testes dos fluxos de pedidos, incluindo operações e transições de status. |
| `Produtos/` | Testes de integração dos fluxos relacionados a produtos. |
| `Infraestrutura/` | Testes de integração de componentes técnicos ou da configuração de infraestrutura utilizada nos cenários de teste. |

**Objetivo:** validar a integração entre API, camada de Aplicação, Domínio e persistência configurada para os testes.

> A imagem apresenta os nomes das pastas, mas não mostra os arquivos internos. Portanto, a descrição acima explica o escopo indicado pela organização dos diretórios; não presume quais classes de teste existem dentro de cada pasta.

### 6.3 Diferença entre os dois tipos de teste

| Critério | Testes unitários | Testes de integração |
|---|---|---|
| Foco | Uma unidade ou comportamento isolado | Colaboração entre componentes |
| Organização observada | Por camada: `Aplicacao`, `Dominio`, `Infraestrutura` | Por recurso: `Clientes`, `Pedidos`, `Produtos`, além de `Infraestrutura` |
| Dependências | Preferencialmente controladas ou substituídas | Componentes reais integrados no escopo do teste |
| Objetivo | Encontrar rapidamente falhas localizadas | Verificar se os fluxos funcionam em conjunto |

## 7. Fluxo entre as camadas

Exemplo conceitual de uma operação de escrita, como confirmar um pedido:

1. O consumidor envia uma requisição HTTP para o Controller de pedidos.
2. O Controller encaminha a intenção ao Command/Handler correspondente.
3. O Handler coordena o caso de uso e utiliza as abstrações de persistência.
4. As regras de negócio são executadas pelas entidades do Domínio.
5. Os repositórios da Infraestrutura consultam ou atualizam o contexto do EF Core.
6. A Unidade de Trabalho confirma as alterações.
7. O Controller devolve a resposta HTTP, normalmente com conteúdo JSON.

```mermaid
flowchart LR
    A[Cliente HTTP] --> B[Controller]
    B --> C[Command / Query]
    C --> D[Handler]
    D --> E[Model de Domínio]
    D --> F[Contratos de Persistência]
    F --> G[Repositórios - Infraestrutura]
    G --> H[(EF Core / Provider)]
    D --> I[Unidade de Trabalho]
    I --> H
    D --> B
    B --> J[Resposta HTTP / JSON]
```

Em consultas, o Handler executa o caminho de leitura e não deve alterar o estado do sistema nem solicitar a gravação de alterações.

## 8. Direção das dependências

A separação de projetos procura manter o Domínio independente de detalhes externos:

- **Aplicação → Domínio:** os casos de uso utilizam as entidades e regras do negócio.
- **Infraestrutura → Aplicação e Domínio:** implementa os contratos de persistência e trabalha com as entidades.
- **API → Aplicação e Infraestrutura:** recebe requisições e registra as implementações concretas na composição da aplicação.
- **Domínio → nenhuma camada externa:** não deve depender de Controllers, EF Core ou detalhes de infraestrutura.
- **Testes → projetos sob teste:** os projetos de teste referenciam as camadas que precisam validar; não fazem parte do fluxo de execução da API em produção.

## 9. Resumo da organização

- `src/` contém os projetos que compõem a aplicação em produção.
- `API/` é a camada de apresentação e contém os **Controllers** do MVC.
- `Aplicacao/` organiza os contratos e os casos de uso por funcionalidade, usando CQRS.
- `Dominio/` contém o **Model de negócio**, com entidades e regras.
- `Infraestrutura/` implementa persistência e demais detalhes técnicos.
- `tests/` contém os projetos de validação, separados em testes unitários e de integração.
- A API não possui Views HTML tradicionais: o contrato de saída é HTTP/JSON e a apresentação visual cabe ao consumidor da API.
