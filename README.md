# Tudo Pronto

Aplicacao fullstack para uma pequena familia organizar tarefas e compras com listas compartilhadas.

## Funcionalidades

- Login usando `username`, sem e-mail.
- Registro com nome, username, senha e selecao de pergunta secreta.
- Senhas protegidas com Argon2.
- Recuperacao de senha por selecao de pergunta e resposta secreta.
- Listas de tarefas e listas de compras.
- Compartilhamento de listas com visualizadores.
- Visualizadores podem comentar e alterar status dos itens.
- Toast global, confirm dialog global e interface mobile-first.
- PWA com Vue 3, Vite e Tailwind CSS 4.
- Backend .NET 10 organizado em Clean Architecture.

## Estrutura

```text
backend/src/TudoPronto.Domain          Entidades e enums do dominio
backend/src/TudoPronto.Application     Casos de uso, DTOs e contratos
backend/src/TudoPronto.Infrastructure  MySQL, Argon2 e JWT
backend/src/TudoPronto.Api             Endpoints HTTP
frontend/src/core                      Components, shared, config, models e services
frontend/src/pages                     Paginas da aplicacao
```

## Stack

- Vue 3
- Vite
- Tailwind CSS 4
- PWA
- .NET 10
- EF Core
- MySQL 8
- Argon2
- JWT

## Banco de dados

O projeto nao usa migrations. O MySQL e iniciado pelo `docker-compose.yml`, e as tabelas devem ser criadas manualmente via MySQL Workbench usando o script deste README.

Como o banco e mantido por SQL manual, quando a estrutura mudar em desenvolvimento voce pode recriar o banco pelo Workbench antes de rodar o script. Se ja houver dados importantes, faca backup antes.

Dados padrao do banco local:

```text
Host: localhost
Porta: 3306
Database: tudo_pronto
Usuario: root
Senha: root
```

A connection string usada pela API esta em `backend/src/TudoPronto.Api/appsettings.json`:

```json
"DefaultConnection": "Server=localhost;Port=3306;Database=tudo_pronto;User=root;Password=root;"
```

## Script SQL

Conecte no MySQL pelo Workbench e execute. Em ambiente de desenvolvimento, se quiser recriar tudo do zero, rode primeiro `DROP DATABASE IF EXISTS tudo_pronto;`.

```sql
CREATE DATABASE IF NOT EXISTS tudo_pronto
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_ai_ci;

USE tudo_pronto;

CREATE TABLE IF NOT EXISTS Users (
  Id CHAR(36) NOT NULL,
  Name VARCHAR(120) NOT NULL,
  UserName VARCHAR(40) NOT NULL,
  PasswordHash VARCHAR(512) NOT NULL,
  SecretQuestion VARCHAR(160) NOT NULL,
  SecretAnswerHash VARCHAR(512) NOT NULL,
  CreatedAtUtc DATETIME(6) NOT NULL,
  CONSTRAINT PK_Users PRIMARY KEY (Id),
  CONSTRAINT UX_Users_UserName UNIQUE (UserName)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS Lists (
  Id CHAR(36) NOT NULL,
  Title VARCHAR(90) NOT NULL,
  Type INT NOT NULL,
  OwnerId CHAR(36) NOT NULL,
  CreatedAtUtc DATETIME(6) NOT NULL,
  CONSTRAINT PK_Lists PRIMARY KEY (Id),
  CONSTRAINT FK_Lists_Users_OwnerId FOREIGN KEY (OwnerId)
    REFERENCES Users (Id)
    ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS Shares (
  Id CHAR(36) NOT NULL,
  ListId CHAR(36) NOT NULL,
  ViewerId CHAR(36) NOT NULL,
  CreatedAtUtc DATETIME(6) NOT NULL,
  CONSTRAINT PK_Shares PRIMARY KEY (Id),
  CONSTRAINT UX_Shares_ListId_ViewerId UNIQUE (ListId, ViewerId),
  CONSTRAINT FK_Shares_Lists_ListId FOREIGN KEY (ListId)
    REFERENCES Lists (Id)
    ON DELETE CASCADE,
  CONSTRAINT FK_Shares_Users_ViewerId FOREIGN KEY (ViewerId)
    REFERENCES Users (Id)
    ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS Items (
  Id CHAR(36) NOT NULL,
  ListId CHAR(36) NOT NULL,
  Title VARCHAR(120) NOT NULL,
  Notes VARCHAR(280) NULL,
  Quantity INT NOT NULL,
  Status INT NOT NULL,
  CreatedById CHAR(36) NOT NULL,
  CreatedAtUtc DATETIME(6) NOT NULL,
  CONSTRAINT PK_Items PRIMARY KEY (Id),
  CONSTRAINT FK_Items_Lists_ListId FOREIGN KEY (ListId)
    REFERENCES Lists (Id)
    ON DELETE CASCADE,
  CONSTRAINT FK_Items_Users_CreatedById FOREIGN KEY (CreatedById)
    REFERENCES Users (Id)
    ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS Comments (
  Id CHAR(36) NOT NULL,
  ItemId CHAR(36) NOT NULL,
  AuthorId CHAR(36) NOT NULL,
  Text VARCHAR(360) NOT NULL,
  CreatedAtUtc DATETIME(6) NOT NULL,
  CONSTRAINT PK_Comments PRIMARY KEY (Id),
  CONSTRAINT FK_Comments_Items_ItemId FOREIGN KEY (ItemId)
    REFERENCES Items (Id)
    ON DELETE CASCADE,
  CONSTRAINT FK_Comments_Users_AuthorId FOREIGN KEY (AuthorId)
    REFERENCES Users (Id)
    ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE INDEX IX_Lists_OwnerId ON Lists (OwnerId);
CREATE INDEX IX_Shares_ViewerId ON Shares (ViewerId);
CREATE INDEX IX_Items_ListId ON Items (ListId);
CREATE INDEX IX_Items_CreatedById ON Items (CreatedById);
CREATE INDEX IX_Comments_ItemId ON Comments (ItemId);
CREATE INDEX IX_Comments_AuthorId ON Comments (AuthorId);
```

## Valores dos enums

Tipo da lista, coluna `Lists.Type`:

```text
1 = Todo
2 = Buy
```

Status do item, coluna `Items.Status`:

```text
1 = Pending
2 = InProgress
3 = Done
4 = Bought
5 = Canceled
```

## Rodar localmente

Suba o MySQL:

```bash
docker compose up -d
```

Crie as tabelas pelo MySQL Workbench usando o script SQL acima.

Instale as dependencias do frontend:

```bash
cd frontend
npm install
```

Rode a API:

```bash
dotnet run --project backend/src/TudoPronto.Api
```

Rode o frontend:

```bash
cd frontend
npm run dev
```

URLs locais:

```text
API: http://localhost:5025/api
Frontend: http://localhost:5173
```

## Build

Backend:

```bash
dotnet build TudoPronto.slnx
```

Frontend:

```bash
cd frontend
npm run build
```

## Observacoes

- Em producao, altere a chave JWT em `appsettings.json`.
- O SQL acima deve ser mantido em sincronia com `backend/src/TudoPronto.Infrastructure/Persistence/AppDbContext.cs`.
- Como nao usamos migrations, qualquer nova coluna ou tabela precisa ser adicionada manualmente no banco.
