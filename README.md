# **Тестовое задание для стажёра Backend**
### Тема: **Сервис назначения ревьюеров для Pull Request’ов**
**Выполнил:** Насрулаев Шарапудин Махадович

---
Внутри команды требуется единый микросервис, который автоматически назначает ревьюеров на Pull Request’ы (PR), а также позволяет управлять командами и участниками. Взаимодействие происходит исключительно через HTTP API.

## **Описание задачи**

Необходимо реализовать сервис, который назначает ревьюеров на PR из команды автора, позволяет выполнять переназначение ревьюверов и получать список PR’ов, назначенных конкретному пользователю, а также управлять командами и активностью пользователей. После merge PR изменение состава ревьюверов запрещено.

---
## 1. Общая структура и назначение проекта

Данный проект реализует сервис для управления Pull Requests, пользователей и команд.  
Используется **микросервисная архитектура** с отдельным API (PrReviewerSystem.Api) и базой данных **PostgreSQL**.  
Все компоненты запускаются с помощью **Docker Compose**, а взаимодействие между сервисом и базой данных происходит через Entity Framework Core (EF Core) и PostgreSQL.


## 2. Структура проекта

```
PrReviewerSystem/
├── PrReviewerSystem.Api/              # Основной API сервис
├── PrReviewerSystem.Application/      # Слой бизнес-логики
├── PrReviewerSystem.Domain/           # Доменные сущности и объекты
├── PrReviewerSystem.Infrastructure/   # Репозитории, EF Core, конфигурации БД
├── docker-compose.yml                 # Поднимает API и БД
└── README.md                          # Описание проекта и инструкции
```
## 3. Используемый стек

- `C#`, `.NET 7`, `ASP.NET Core`
- `Entity Framework Core 7`
- `PostgreSQL 15 (Docker)`
- `Swagger`
- `Docker Compose`

## 4. Назначение компонентов

###  PrReviewerSystem.Api
- Основной сервис, предоставляющий REST API для работы с:
  - Пользователями
  - Командами
  - Pull Requests
- Использует **Entity Framework Core** для работы с базой данных
- Автоматически применяет миграции при старте через `db.Database.Migrate()`
- Swagger UI доступен по порту `5000`
- Содержит контроллеры:
  - `UsersController` — операции с пользователями
  - `TeamsController` — операции с командами
  - `PullRequestsController` — операции с Pull Requests

###  Application (Сервисный слой)
- Содержит **интерфейсы сервисов**:
  - `IUserService`
  - `ITeamService`
  - `IPullRequestService`
- Содержит **интерфейсы репозиториев**:
  - `IUserRepository`
  - `ITeamRepository`
  - `IPullRequestRepository`
- Содержит **реализации сервисов**:
  - `UserService`
  - `TeamService`
  - `PullRequestService`
- Отвечает за бизнес-логику:
  - Валидация данных
  - Вызовы репозиториев
  - Формирование результатов для контроллеров

###  Infrastructure (Слой инфраструктуры)
- Настройки подключения к базе данных через `DbContext`:
  - `AppDbContext` с DbSet’ами `Users`, `Teams`, `PullRequests`
- Конфигурации EF Core:
  - `UserConfiguration`
  - `TeamConfiguration`
  - `PullRequestConfiguration`
- Репозитории для доступа к данным:
  - `UserRepository`
  - `TeamRepository`
  - `PullRequestRepository`
- Отвечает за хранение и извлечение данных из PostgreSQL
- Поддерживает миграции и создание базы данных

###  Domain (Слой домена)
- Сущности:
  - `User`
  - `Team`
  - `PullRequest`
- Хранят структуру данных и базовую логику (например, статус Pull Request)
- Используются во всех слоях (Application, Infrastructure, API)

###  Startup / Configuration
- `Program.cs`:
  - Настройка DI контейнера (`AddScoped` сервисов и репозиториев)
  - Подключение EF Core к PostgreSQL через `UseNpgsql`
  - Swagger для документации API
  - Применение миграций при старте
- Настройки подключения через `appsettings.json` и переменные окружения Docker

## 4. Запуск проекта

### Команды запуска:

1. Поднять контейнеры API и БД:
```bash
docker-compose up --build
```

2. После запуска доступны интерфейсы:

Swagger API: `http://localhost:5000/swagger`

3. Открытие интерфейса в браузере
    
Пользователь открывает:

```bash
http://localhost:5000/swagger
```
И видит интерфейс Swagger UI

Это главное окно, откуда он взаимодействует с системой

## 5. Настройка подключения к базе
### PostgreSQL (Docker)

- Хост: db (имя контейнера)
- Порт: 5432
- База данных: prreviewerdb
- Пользователь: postgres
- Пароль: postgres

### Важное

В docker-compose.yml и appsettings.json должны совпадать настройки подключения.
Пример строки подключения для API через Docker:
```
Host=db;Port=5432;Database=prreviewerdb;Username=postgres;Password=postgres
```

### EF Core миграции

Если база данных пуста, необходимо применить миграции
```
dotnet ef migrations add InitialCreate --project PrReviewerSystem.Infrastructure --startup-project PrReviewerSystem.Api
dotnet ef database update --project PrReviewerSystem.Infrastructure --startup-project PrReviewerSystem.Api
```

`В контейнере API миграции применяются автоматически через db.Database.Migrate() при старте сервиса.`

## 6. Взаимодействие компонентов

```text
[Client / Swagger UI]
       │
       ▼
[PrReviewerSystem.Api]  — основной REST API сервис
       │
       ├─> [Application Layer]  — бизнес-логика и сервисы
       │        ├─ IUserService
       │        ├─ ITeamService
       │        └─ IPullRequestService
       │
       ├─> [Infrastructure Layer]  — доступ к данным и конфигурации
       │        ├─ UserRepository
       │        ├─ TeamRepository
       │        └─ PullRequestRepository
       │
       └─> [PostgreSQL]  — хранение пользователей, команд и Pull Requests
```
### Пояснение:

1. Client / Swagger UI — пользователь делает HTTP-запрос к API.

2. PrReviewerSystem.Api — контроллеры принимают запрос и передают его в сервисный слой.

3. Application Layer — проверяет бизнес-правила, вызывает репозитории.

4. Infrastructure Layer — работает с базой данных через Entity Framework Core, применяет миграции при необходимости.

5. PostgreSQL — хранит всю информацию о пользователях, командах и Pull Requests.

---
## Проблемы, с которыми столкнулись, и их решения

### 1. EF Core Tools требовали Microsoft.EntityFrameworkCore.Design
**Проблема:**
EF не видел пакет в startup-проекте и выдавал ошибку:
```
Your startup project doesn't reference Microsoft.EntityFrameworkCore.Design
```

**Решение:**
Добавлен пакет в PrReviewerSystem.Api.csproj:
```
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="7.0.0">
  <PrivateAssets>all</PrivateAssets>
</PackageReference>
```

### 2. Миграции не создавались — EF говорил “No project was found”
**Проблема**
Запуск выполнялся не из корня решения.
**Решение:**
Использовать флаг --project и --startup-project:
```
dotnet ef migrations add InitialCreate --project PrReviewerSystem.Infrastructure --startup-project PrReviewerSystem.Api
```

### 3. API пытался подключаться к localhost:5432 вместо Docker
**Причина:**
При запуске dotnet ef database update EF использует локальный appsettings.json, а в нём строка подключения:
```
Host=localhost;Port=5432;
```

**Решение:**
Во время исполнения в Docker контейнер получает переменную:
```
Host=db
```
Контейнер api видит БД по имени сервиса db
