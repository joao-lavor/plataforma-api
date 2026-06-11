# Plataforma API

API RESTful desenvolvida com **ASP.NET Core 8** seguindo uma arquitetura em camadas com separação clara entre apresentação, regras de negócio e acesso a dados.

---

## Funcionalidades

- ✅ Cadastro e gerenciamento de clientes
- ✅ Cadastro e gerenciamento de produtos
- ✅ Gestão completa de pedidos
- ✅ Consulta de endereço via BrasilAPI (CEP)
- ✅ Basic Authentication com validação no banco de dados
- ✅ Testes unitários com xUnit e Moq
- ✅ Documentação via Swagger

---

## Swagger

![Swagger](docs/images/swagger.png)

---

## Arquitetura

A solução é dividida em três projetos:

```
plataforma-api.slnx
├── Plataforma.Api        → Ponto de entrada: controllers, installers, authentication handler
├── Plataforma.Core       → Camada de negócio: services, repositories, DTOs, validators, entities
└── Plataforma.Tests      → Testes unitários: xUnit + Moq cobrindo controllers e services
```

O fluxo de dependência é estritamente unidirecional:

```
Plataforma.Api  →  Plataforma.Core
Plataforma.Tests  →  Plataforma.Core + Plataforma.Api
```

`Plataforma.Core` não tem nenhuma referência a `Plataforma.Api`, mantendo a lógica de negócio completamente desacoplada da camada web.

### Padrão de Installers

Em vez de concentrar todos os registros no `Program.cs`, as configurações são divididas em classes estáticas de installer:

| Installer | Responsabilidade |
|---|---|
| `ServicesInstallsers` | Registra todas as implementações de serviço (Scoped) |
| `RepositoriesInstallers` | Registra todos os repositórios + conexão com o banco |
| `SwaggersInstallers` | Configura o Swagger com a definição de segurança Basic Auth |
| `DbConnectionInstaller` | Lê a connection string e registra o `IMySqlDbConnection` |

---

## Tecnologias

| Tecnologia | Função |
|---|---|
| ASP.NET Core 8 | Framework web |
| Dapper | ORM leve para consultas SQL diretas |
| MySQL (MySqlConnector) | Banco de dados relacional |
| FluentValidation | Validação de requisições |
| DocumentValidator | Validação de CPF |
| EmailValidation | Validação de formato de e-mail |
| Swagger / Swashbuckle | Documentação da API |
| xUnit | Framework de testes unitários |
| Moq | Biblioteca de mocks para testes |

---

## Estrutura do Projeto

```
Plataforma.Api/
├── Authentication/
│   └── BasicAuthenticationHandler.cs   # Authentication Handler personalizado: decodifica Base64, valida no banco
├── Controllers/
│   ├── CustomerController.cs
│   ├── ProductController.cs
│   ├── OrderController.cs
│   └── AddressController.cs
├── Installers/
│   ├── DbConnectionInstaller.cs
│   ├── RepositoriesInstallers.cs
│   ├── ServicesInstallsers.cs
│   └── SwaggersInstallers.cs
└── Program.cs

Plataforma.Core/
├── DTO/                    # DTOs de Request e Response por domínio
├── Entities/               # Modelos de entidade do banco de dados
├── Enums/
│   ├── OrderEnum.cs        # Status do pedido: Aberto, Fechado, Cancelado
│   └── PlataformaErrors.cs # Mensagens de erro centralizadas via atributo [Description]
├── Exceptions/             # Exceções de domínio customizadas (CEP não encontrado, falha na API externa)
├── Extensions/
│   └── EnumExtensions.cs   # Helper GetDescription() para o enum PlataformaErrors
├── Infra/
│   ├── Data/Base/
│   │   └── MySqlDbConnection.cs  # Wrapper do Dapper: QueryAsync, ExecuteAsync, QueryFirstOrDefaultAsync
│   ├── Data/Interfaces/    # Interfaces de repositório por domínio
│   └── Data/Repositories/  # Implementações concretas dos repositórios com Dapper
├── Interfaces/             # Interfaces de serviço por domínio
├── Services/               # Implementações dos serviços com regras de negócio
└── Validators/             # Classes FluentValidation por DTO

Plataforma.Tests/
├── Controllers/            # Testes dos controllers (serviços mockados)
└── Services/               # Testes dos serviços (repositórios mockados)
```

---

## Endpoints

### Cliente — `v1/Customer` 🔒 *Requer Autenticação*

| Método | Rota | Descrição |
|---|---|---|
| GET | `/v1/Customer/by-id/{id}` | Busca cliente por ID |
| GET | `/v1/Customer/list` | Lista clientes com filtro |
| POST | `/v1/Customer/create` | Cadastra novo cliente |
| PUT | `/v1/Customer/update` | Atualiza dados do cliente |
| PUT | `/v1/Customer/{id}/address` | Atualiza endereço do cliente |
| DELETE | `/v1/Customer/{id}` | Remove cliente |

### Produto — `v1/Product`

| Método | Rota | Descrição |
|---|---|---|
| GET | `/v1/Product/by-id/{id}` | Busca produto por ID |
| GET | `/v1/Product/list` | Lista produtos com filtro |
| POST | `/v1/Product/create` | Cadastra novo produto |
| PUT | `/v1/Product/update` | Atualiza produto |
| DELETE | `/v1/Product/{id}` | Remove produto |

### Pedido — `v1/Order`

| Método | Rota | Descrição |
|---|---|---|
| GET | `/v1/Order/orders` | Lista pedidos com filtro |
| POST | `/v1/Order/create` | Abre novo pedido |
| PUT | `/v1/Order/add-item` | Adiciona item ao pedido |
| PUT | `/v1/Order/close/{orderId}` | Fecha pedido |
| PUT | `/v1/Order/cancel/{orderId}` | Cancela pedido |

### Endereço — `zipcode`

| Método | Rota | Descrição |
|---|---|---|
| GET | `/zipcode/{cep}` | Consulta endereço pelo CEP via BrasilAPI |

---

## Autenticação

A API utiliza **Basic Authentication** implementada através de um Authentication Handler personalizado (`BasicAuthenticationHandler`) baseado em Basic Authentication, integrado ao pipeline do ASP.NET Core.

**Como funciona:**

```
Cliente
   ↓
Authorization Header (Basic Base64)
   ↓
BasicAuthenticationHandler
   ↓
IApiClientService
   ↓
Banco de dados (api_clients)
   ↓
ClaimsPrincipal
   ↓
Controller
```

O `CustomerController` possui o atributo `[Authorize]`, exigindo autenticação em todas as operações de cliente. O Swagger está configurado com a definição de segurança Basic Auth para que a API possa ser testada diretamente pela interface de documentação.

---

## Validação

Todas as requisições passam pelo **FluentValidation** antes de chegar à lógica de negócio. Os validators são organizados por DTO:

- `CustomerPostRequestValidation` — nome, documento e e-mail obrigatórios
- `CustomerPutRequestValidation` — mesmas regras para atualização
- `CustomerPutAddressRequestValidation` — campos de endereço
- `ProductPostRequestValidation` / `ProductPutRequestValidation` — descrição, código e preço maior que zero
- `OrderPostRequestValidation` / `OrderItemPostRequestValidation` — campos do pedido e do item

Além do FluentValidation, a camada de serviço aplica regras de negócio adicionais:
- Validação de CPF via `DocumentValidator`
- Validação de formato de e-mail via `EmailValidation`
- Verificação de unicidade (documento, e-mail, código do produto) antes de qualquer insert ou update
- Verificação de existência da entidade antes de atualizações ou exclusões

Todas as mensagens de erro de negócio são centralizadas no enum `PlataformaErrors` com atributos `[Description]`, lidas via método de extensão `GetDescription()` — mantendo as strings de erro fora do código dos serviços.

---

## Integração Externa

O `AddressController` integra com a **[BrasilAPI](https://brasilapi.com.br/)** para retornar dados de endereço a partir de um CEP.

- `BrasilApiService` utiliza `IHttpClientFactory` (cliente nomeado `"BrasilApi"`) para fazer as requisições HTTP
- A URL base é configurada no `appsettings.json` em `ApiBrasil:url`
- Exceções customizadas (`CepNotFoundException`, `CepValidationException`, `ExternalApiException`) cobrem os possíveis cenários de falha

---

## Testes Unitários

O projeto possui uma suíte de testes unitários utilizando **xUnit** e **Moq**, cobrindo as duas camadas principais de forma independente:

**Testes de controller** — mockam a camada de serviço (`ICustomerService`, `IProductService`, `IOrderService`, `IBrasilApiService`) e verificam os códigos de resposta HTTP e os dados retornados pelo controller.

**Testes de serviço** — mockam a camada de repositório e verificam todas as regras de negócio: falhas de validação, verificações de duplicidade, entidade não encontrada, criação/atualização/exclusão com sucesso.

Os testes seguem a convenção de nomenclatura `NomeDoMetodo_RetornaX_QuandoY` e utilizam o padrão Arrange / Act / Assert de forma consistente.

| Domínio | Testes de Controller | Testes de Serviço |
|---|---|---|
| Cliente | ✅ | ✅ |
| Produto | ✅ | ✅ |
| Pedido | ✅ | ✅ |
| Endereço (CEP) | ✅ | — |

---

## Banco de Dados

Banco de dados MySQL com as seguintes tabelas:

| Tabela | Descrição |
|---|---|
| `customers` | Cadastro de clientes com campos de endereço e flag de ativo |
| `products` | Catálogo de produtos com código, preço e flag de ativo |
| `orders` | Cabeçalho do pedido com status (0=aberto, 1=fechado, 2=cancelado) |
| `orderItems` | Itens do pedido vinculados ao pedido e ao produto |
| `api_clients` | Credenciais dos clientes da API para autenticação Basic Auth |

O arquivo `ScriptDataBase.sql` na raiz do repositório cria todo o schema.

### Diagrama de Entidade e Relacionamento

![DER](docs/images/DER_plataforma-api.png)

---

## Como Executar

### Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8)
- MySQL Server rodando localmente

### 1. Clonar o repositório

```bash
git clone git@github.com:joao-lavor/plataforma-api.git
cd plataforma-api
```

### 2. Criar o banco de dados

Execute o script no seu cliente MySQL:

```bash
mysql -u root -p < ScriptDataBase.sql
```

### 3. Configurar a connection string

Copie o arquivo `appsettings.json.example` para `appsettings.json` e configure suas credenciais:

```json
{
  "ConnectionStrings": {
    "minhaConexao": "Server=localhost;Database=plataforma;Uid=SEU_USUARIO;Pwd=SUA_SENHA;"
  },
  "ApiBrasil": {
    "url": "https://brasilapi.com.br/"
  }
}
```

### 4. Inserir um cliente de API

Para autenticar em qualquer endpoint protegido, insira um registro na tabela `api_clients`:

```sql
INSERT INTO api_clients (id, client, secret, active)
VALUES (UUID(), 'seu-client', 'seu-secret', true);
```

### 5. Executar a API

```bash
cd Plataforma.Api
dotnet run
```

O Swagger estará disponível em `http://localhost:{porta}`. Clique em **Authorize** e informe suas credenciais no formato `client:secret`.

### 6. Executar os testes

```bash
cd Plataforma.Tests
dotnet test
```

---

## Autor

**João Lavor**
[GitHub](https://github.com/joao-lavor) · [LinkedIn](https://www.linkedin.com/in/joao-lavor) · [joaolavor.dev@gmail.com](mailto:joaolavor.dev@gmail.com)
