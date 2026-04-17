# 🏥 BR Plantão

Sistema completo de gerenciamento de plantões e ativos patrimoniais.

## 📋 Sobre o Projeto

BR Plantão é uma aplicação enterprise para gestão de plantões. O sistema utiliza autenticação via Keycloak e oferece uma interface moderna e responsiva.

## 🏗️ Arquitetura do Projeto

```
brplantao-api/
├── Source/                          # Código-fonte principal
│   ├── Applications/                # Aplicações frontend
│   │   └── Branef.BRPlantao.Institution/  # Frontend React + Vite
│   ├── Services/                    # Backend .NET
│   │   ├── Branef.BRPlantao.API/           # API REST
│   │   ├── Branef.BRPlantao.Application/   # Handlers (Commands/Queries)
│   │   ├── Branef.BRPlantao.Contracts/     # DTOs e Contratos
│   │   ├── Branef.BRPlantao.Domain/        # Modelos de Domínio
│   │   ├── Branef.BRPlantao.Infrastructure/# Repositórios e Serviços
│   │   └── Branef.BRPlantao.Worker/        # Worker Services
│   ├── Core/                        # Núcleo compartilhado
│   │   └── Branef.BRPlantao.SharedKernel/  # Utilitários e extensões
│   ├── Migrations/                  # Migrations de banco de dados
│   │   └── Branef.BRPlantao/
│   │       └── Branef.BRPlantao.Migrations/
│   └── Tests/                       # Testes unitários
│       └── UnitTests/
├── Libraries/                       # Bibliotecas Conecti
├── docker-compose-dev.yaml          # Docker para desenvolvimento
├── readme.md                        # Documentação do projeto
└── Branef.BRPlantao.sln            # Solution do projeto

```

## 🛠️ Tecnologias Utilizadas

### Backend (.NET 8)

- **.NET 8** - Framework principal
- **NHibernate** - ORM para acesso a dados
- **FluentMigrator** - Migrations de banco de dados
- **MassTransit** - Mensageria e eventos
- **Keycloak** - Autenticação e autorização
- **Swagger/OpenAPI** - Documentação da API
- **NLog** - Sistema de logs

### Frontend (React + TypeScript)

- **React 19** - Biblioteca UI
- **TypeScript** - Tipagem estática
- **Vite** - Build tool
- **TanStack Router** - Roteamento
- **TanStack Query** - Gerenciamento de estado servidor
- **React Hook Form** - Formulários
- **Tailwind CSS 4** - Estilização
- **ShadcnUI** - Componentes acessíveis

## 📦 Pré-requisitos

### Desenvolvimento Local

- **.NET 8 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Node.js 18+** - [Download](https://nodejs.org/)
- **Docker Desktop** - [Download](https://www.docker.com/products/docker-desktop)
- **Git** - [Download](https://git-scm.com/)

## 🚀 Começando

### 1️⃣ Clonar o Repositório

```bash
git clone <repository-url>
cd brplantao-api
```

### 2️⃣ Configurar Variáveis de Ambiente

Crie um arquivo `.env` na raiz do projeto (opcional, valores padrão já estão configurados):

```env
# Database
SA_PASSWORD=Bla@12345
DB_HOST=localhost,1433
DB_NAME=BR_PLANTAO_DEV
DB_USER=sa
DB_PASSWORD=Bla@12345

# Keycloak
KEYCLOAK_ADMIN=admin
KEYCLOAK_ADMIN_PASSWORD=admin123
```

## 🐳 Executando com Docker (Recomendado)

### Windows

Execute manualmente:

```powershell
docker-compose -f docker-compose-dev.yaml up --build
```

### Linux/Mac

```bash
docker-compose -f docker-compose-dev.yaml up --build
```

### Serviços Disponíveis

Após iniciar o Docker, os seguintes serviços estarão disponíveis:

| Serviço      | URL                   | Descrição                |
| ------------ | --------------------- | ------------------------ |
| **Keycloak** | http://localhost:8082 | Servidor de autenticação |

### Credenciais Padrão

**Keycloak Admin Console** (http://localhost:8082)

- Username: `admin`
- Password: `admin123`

## 💻 Desenvolvimento Local

### Backend (.NET API)

1. **Configurar o banco de dados**

Certifique-se de ter um SQL Server rodando e atualize o `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnectionString": {
      "ConnectionString": "Data Source=localhost,1433;Initial Catalog=BR_PLANTAO_DEV;UID=sa;PWD=Bla@12345;TrustServerCertificate=True;MultipleActiveResultSets=True;"
    }
  }
}
```

2. **Executar as migrations**

```bash
cd Source/Migrations/Branef.BRPlantao/Branef.BRPlantao.Migrations
dotnet restore
dotnet run --task:up --environment:local
```

3. **Executar a API**

```bash
cd Source/Services/Branef.BRPlantao.API
dotnet restore
dotnet run
```

A API estará disponível em: http://localhost:5151

### Frontend (React)

1. **Instalar dependências**

```bash
cd Source/Applications/Branef.BRPlantao.Institution
npm install
```

2. **Executar em modo desenvolvimento**

```bash
npm run dev
```

Ou usar o comando alternativo:

```bash
npm start
```

O frontend estará disponível em: http://localhost:3000

3. **Build para produção**

```bash
npm run build
```

## 📚 Scripts Úteis

### Docker

```bash
# Iniciar todos os serviços
docker-compose -f docker-compose-dev.yaml up -d

# Iniciar com rebuild
docker-compose -f docker-compose-dev.yaml up --build

# Ver logs
docker-compose -f docker-compose-dev.yaml logs -f

# Ver logs de um serviço específico
docker-compose -f docker-compose-dev.yaml logs -f api

# Parar todos os serviços
docker-compose -f docker-compose-dev.yaml down

# Parar e remover volumes (limpa o banco)
docker-compose -f docker-compose-dev.yaml down -v

```

### Backend

```bash
# Restaurar dependências
dotnet restore

# Compilar
dotnet build

# Executar
dotnet run

# Executar testes
dotnet test

# Limpar artefatos de build
./Source/clean.bat  # Windows
```

### Frontend

```bash
# Desenvolvimento
npm run dev

# Build de produção
npm run build

# Preview do build
npm run serve

# Linting
npm run lint
npm run lint:fix

# Formatação
npm run format
npm run format:check

# Type checking
npm run typecheck
```

### Migrations

```bash
cd Source/Migrations/Branef.BRPlantao/Branef.BRPlantao.Migrations

# Criar banco e aplicar migrations
dotnet run --task:up --environment:local

# Reverter última migration
dotnet run --task:down --environment:local

# Reverter todas as migrations
dotnet run --task:down --version:0 --environment:local
```

## 🔐 Autenticação

O sistema usa **Keycloak** para autenticação:

1. **Realm**: `branef-brplantao-dev` (desenvolvimento)
2. **Client ID**: `branef-brplantao-frontend`
3. **Client Secret**: `branef-brplantao-frontend-secret-123`

### Configurar Keycloak

O Keycloak é configurado via Docker. Para acessar o console admin: http://localhost:8082

## 🔧 Configurações Adicionais

### Configurar URL do Frontend na API

Edite `Source/Services/Branef.BRPlantao.API/appsettings.json`:

```json
{
  "Cors": {
    "AllowedOrigins": ["http://localhost:3000"]
  }
}
```

### Configurar Keycloak no Frontend

As configurações do Keycloak ficam em variáveis de ambiente ou arquivo de configuração do frontend.
