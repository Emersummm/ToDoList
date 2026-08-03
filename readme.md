# ToDoList API

API REST para gerenciamento de tarefas desenvolvida em **.NET 10**, utilizando **Dapper** para persistência de dados, arquitetura em camadas e autenticação por **API Key**.

## Tecnologias

- .NET 10
- ASP.NET Core Web API
- Dapper
- SQL Server
- Entity Framework Core (Migrations)
- FluentValidation
- Docker / Docker Compose
- Swagger (OpenAPI)

## Arquitetura

O projeto segue uma arquitetura em camadas, separando as responsabilidades entre:

- **API**: Controllers, configuração da aplicação e autenticação.
- **Application**: Casos de uso, validações, DTOs e regras de negócio.
- **Domain**: Entidades, enums e exceções.
- **Infrastructure**: Repositórios, acesso a dados com Dapper e leitura da planilha Excel.

## Como executar

### Pré-requisitos

- Docker Desktop
- .NET SDK 10 (caso deseje executar sem Docker)

### Executando

Na raiz da solução execute:

```bash
docker compose up --build
```

A aplicação ficará disponível em:

- API: http://localhost:4652
- Swagger: http://localhost:4652/swagger

## Banco de Dados

A API e o SQL Server são executados através do **Docker Compose**.

Embora a persistência da aplicação utilize **Dapper** para todas as consultas e comandos SQL, o **Entity Framework Core** foi utilizado exclusivamente para o gerenciamento das migrations durante o desenvolvimento.

Conforme solicitado no desafio, também foi disponibilizado um **script SQL** para criação da estrutura do banco de dados (`create_database.sql`), permitindo a criação da base sem depender das migrations.

## Autenticação

Toda a API é protegida por **API Key**.

Foi escolhida essa estratégia por se tratar de uma API de integração entre sistemas, onde:

- possui implementação simples e segura;
- não exige gerenciamento de usuários ou autenticação interativa;
- elimina a necessidade de emissão e renovação de tokens JWT;
- atende adequadamente ao cenário proposto pelo desafio.

### Gerando uma API Key

Antes de consumir os endpoints protegidos, gere uma chave através do endpoint:

```http
POST http://localhost:4652/api/integrations
```

A chave retornada deverá ser enviada em todas as requisições através do header (O tempo de expiração é passado no momento da geração):

```http
X-API-Key: {sua-api-key}
```


## Importação em Massa

A API disponibiliza um endpoint para importação de tarefas a partir de um arquivo Excel (`.xlsx`).

Durante a importação:

- linhas válidas são importadas normalmente;
- linhas inválidas não interrompem o processamento;
- ao final é retornado um relatório contendo as linhas rejeitadas e seus respectivos motivos.

Para otimizar a inserção de grandes volumes de dados foi utilizado **SqlBulkCopy**, reduzindo significativamente o tempo de importação.


## Observações

A entidade principal da aplicação foi nomeada como **ToDo** em vez de **Task** por dois motivos:

- O projeto foi desenvolvido utilizando nomenclatura em inglês para manter consistência entre entidades, DTOs, serviços e demais componentes.
- Em C#, **Task** é um tipo nativo amplamente utilizado para programação assíncrona (`System.Threading.Tasks.Task`). Utilizar esse mesmo nome para a entidade poderia gerar ambiguidades no código, necessidade de aliases e perda de legibilidade.

Por esse motivo, a nomenclatura **ToDo** foi adotada para representar as tarefas da aplicação.

No projeto existe mais duas branchs além da main. Uma com com repositorio implementado com ef core, que depois foi descartado para usar dapper, e uma chamada tests, onde foi implementado alguns testes, mas possui erros no xUnit.