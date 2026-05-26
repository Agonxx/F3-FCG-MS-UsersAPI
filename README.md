# FCG-MS-UsersAPI

Microsserviço responsável pelo cadastro, autenticação e gerenciamento de usuários da plataforma **FIAP Cloud Games**.

## Responsabilidades

- Cadastro de novos usuários
- Autenticação via JWT
- Gerenciamento de perfil
- Publicação do evento `UserCreatedEvent` após cadastro bem-sucedido

## Fluxo de eventos

```
UsersAPI → [UserCreatedEvent] → NotificationsAPI (e-mail de boas-vindas)
```

---

## Pré-requisitos

| Ferramenta | Versão mínima |
|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download/dotnet/9.0) | 9.0 |
| [Docker Desktop](https://www.docker.com/products/docker-desktop/) | 24+ |
| SQL Server | 2019+ (via Docker) |
| RabbitMQ | 3.13+ (via Docker) |

---

## Variáveis de ambiente

| Variável | Descrição | Valor padrão (dev) |
|---|---|---|
| `ConnectionStrings__UsersDB` | Connection string do SQL Server | `Server=localhost,1433;Database=UsersDB;User Id=sa;Password=Sa12345678!;TrustServerCertificate=True` |
| `JwtSettings__SecretKey` | Chave secreta JWT | `S3cr3tK3y!@#_JWT_FCG_2024$%^` |
| `JwtSettings__ExpiracaoHoras` | Validade do token em horas | `2` |
| `RabbitMQ__Host` | Host do RabbitMQ | `localhost` |
| `RabbitMQ__VHost` | Virtual host | `/` |
| `RabbitMQ__Username` | Usuário | `guest` |
| `RabbitMQ__Password` | Senha | `guest` |
| `ASPNETCORE_ENVIRONMENT` | Ambiente | `Development` |

> `JwtSettings__SecretKey` deve ser **idêntica** em todos os serviços que validam tokens (UsersAPI, CatalogAPI).

---

## Como executar

### 1. Subir infraestrutura (SQL Server + RabbitMQ)

```bash
# SQL Server
docker run -d --name sqlserver \
  -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=Sa12345678!" \
  -p 1433:1433 \
  mcr.microsoft.com/mssql/server:2019-latest

# RabbitMQ com painel de gestão (acesso em http://localhost:15672)
docker run -d --name rabbitmq \
  -p 5672:5672 -p 15672:15672 \
  rabbitmq:3-management
```

### 2. Executar via .NET CLI (desenvolvimento)

```bash
cd UsersAPI.Api
dotnet run
```

- API: `http://localhost:5001`
- Swagger: `http://localhost:5001/swagger`

### 3. Executar via Docker (imagem isolada)

```bash
# Build a partir da raiz do repositório
docker build -t fcg-usersapi:latest .

# Run
docker run -d --name usersapi -p 5001:8080 \
  -e "ConnectionStrings__UsersDB=Server=host.docker.internal,1433;Database=UsersDB;User Id=sa;Password=Sa12345678!;TrustServerCertificate=True" \
  -e "JwtSettings__SecretKey=S3cr3tK3y!@#_JWT_FCG_2024$%^" \
  -e "JwtSettings__ExpiracaoHoras=2" \
  -e "RabbitMQ__Host=host.docker.internal" \
  -e "RabbitMQ__Username=guest" \
  -e "RabbitMQ__Password=guest" \
  fcg-usersapi:latest
```

- Swagger: `http://localhost:5001/swagger`

### 4. Executar via Kubernetes

```bash
kubectl apply -f k8s/
kubectl get pods -n fiapcloudgames
kubectl logs -l app=usersapi -n fiapcloudgames
```

---

## Endpoints

| Método | Rota | Descrição | Auth |
|---|---|---|---|
| POST | `/api/usuarios` | Cadastrar usuário | Não |
| POST | `/api/auth/login` | Autenticar e obter token JWT | Não |
| GET | `/api/usuarios` | Listar todos os usuários | Admin |
| GET | `/api/usuarios/me` | Dados do usuário logado | Sim |
| PUT | `/api/usuarios/me` | Atualizar dados | Sim |
| DELETE | `/api/usuarios/{id}` | Remover usuário | Admin |

### Exemplo: Login

```bash
curl -X POST http://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@fcg.com","senha":"A123"}'
```

### Exemplo: Cadastro

```bash
curl -X POST http://localhost:5001/api/usuarios \
  -H "Content-Type: application/json" \
  -d '{"nome":"João Silva","email":"joao@email.com","senha":"Senha123!","nivel":1}'
```

---

## Usuários seed

| Email | Senha | Nível |
|---|---|---|
| `admin@fcg.com` | `A123` | Administrador |
| `user@fcg.com` | `U123` | Usuário |

---

## Executar testes

```bash
cd UsersAPI.Tests
dotnet test
```

---

## Estrutura do projeto

```
FCG-MS-UsersAPI/
├── Dockerfile
├── k8s/
├── UsersAPI.Api/           # Controllers, Program.cs, Extensions
├── UsersAPI.Application/   # Services, Use Cases
├── UsersAPI.Domain/        # Entities, Interfaces, Events
├── UsersAPI.Infrastructure/ # EF Core, Repositories, JWT
└── UsersAPI.Tests/         # xUnit + Moq
```

---

## Tecnologias

- .NET 9 / ASP.NET Core 9
- Entity Framework Core 9 + SQL Server
- MassTransit 8.3.6 + RabbitMQ
- JWT Bearer Authentication
- xUnit + Moq
