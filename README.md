# BpoTestTask

REST API для платформы оптовых закупок. Тестовое задание.

**Стек:** .NET 8, PostgreSQL, EF Core, MediatR, AutoMapper, FluentValidation, JWT.

## Структура решения

```
src/
  BpoTestTask.Api/            — HTTP, Swagger, middleware
  BpoTestTask.Application/    — команды/запросы, валидация, маппинг
  BpoTestTask.Domain/         — сущности, enums, доменная логика
  BpoTestTask.Infrastructure/ — EF Core, JWT, email, репозитории
```

## Требования

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- PostgreSQL 14+ (или Docker)

## Быстрый старт

### 1. База данных

Создай базу `bpo_test_task` в PostgreSQL или подними контейнер:

```bash
docker compose up -d
```

Параметры по умолчанию — в `src/BpoTestTask.Api/appsettings.json`:

```
Host=localhost;Port=5432;Database=bpo_test_task;Username=postgres;Password=password
```

При необходимости измени connection string под свою среду.

### 2. Миграции

Миграции накатываются **автоматически** при старте API.

Ручное применение (опционально):

```bash
dotnet ef database update --project src/BpoTestTask.Infrastructure --startup-project src/BpoTestTask.Api
```

### 3. Запуск

```bash
dotnet run --project src/BpoTestTask.Api
```

Swagger: `https://localhost:7236/swagger` или `http://localhost:5230/swagger`

### 4. Admin по умолчанию

| Поле | Значение |
|------|----------|
| Email | `admin@local` |
| Password | `Admin123!` |

Задаётся в секции `Seed` в `appsettings.json`.

## API

### Auth

| Метод | URL | Описание |
|-------|-----|----------|
| POST | `/api/auth/login` | Логин → JWT |
| GET | `/api/auth/me` | Текущий пользователь (Bearer) |

### Заказчики (admin)

| Метод | URL | Permission |
|-------|-----|------------|
| GET | `/api/users/customers` | `Users.Read` |
| GET | `/api/users/customers/{id}` | `Users.Read` |
| POST | `/api/users/customers` | `Users.Create` |
| PUT | `/api/users/customers/{id}` | `Users.Update` |
| DELETE | `/api/users/customers/{id}` | `Users.Delete` |

### Товары

| Метод | URL | Permission |
|-------|-----|------------|
| GET | `/api/products` | `Products.Read` |
| GET | `/api/products/{id}` | `Products.Read` |
| POST | `/api/products` | `Products.Create` |
| PUT | `/api/products/{id}` | `Products.Update` |
| DELETE | `/api/products/{id}` | `Products.Delete` |

Admin видит все товары, заказчик — только доступные (`isAvailable: true`).

### Заказы (заказчик)

| Метод | URL | Permission |
|-------|-----|------------|
| GET | `/api/orders` | `Orders.Read` |
| GET | `/api/orders/{id}` | `Orders.Read` |
| POST | `/api/orders` | `Orders.Create` |
| POST | `/api/orders/{id}/cancel` | `Orders.Cancel` |

## Email (SMTP)

При регистрации заказчика генерируется пароль и отправляется на почту.

**По умолчанию** (`Smtp:Enabled: false`) используется заглушка — пароль пишется в **лог** (уровень `Warning`):

```
NEW CUSTOMER CREDENTIALS | Email: ... | Password: ...
```

### Включить реальную отправку

В `appsettings.json` или через User Secrets:

```json
"Smtp": {
  "Enabled": true,
  "Host": "smtp.gmail.com",
  "Port": 587,
  "Username": "your@gmail.com",
  "Password": "app-password",
  "FromEmail": "your@gmail.com",
  "FromName": "BpoTestTask",
  "UseSsl": true
}
```

Примеры SMTP:

| Провайдер | Host | Port | UseSsl |
|-----------|------|------|--------|
| Gmail | `smtp.gmail.com` | 587 | true |
| Yandex | `smtp.yandex.ru` | 587 | true |
| Mail.ru | `smtp.mail.ru` | 587 | true |

Для Gmail нужен [App Password](https://support.google.com/accounts/answer/185833), не обычный пароль аккаунта.

Локально пароль SMTP лучше не коммитить — используй User Secrets:

```bash
cd src/BpoTestTask.Api
dotnet user-secrets set "Smtp:Password" "your-app-password"
dotnet user-secrets set "Smtp:Enabled" "true"
```

## Swagger + JWT

1. `POST /api/auth/login` → скопируй `accessToken`
2. Swagger → **Authorize** → `Bearer {token}`
3. Вызывай защищённые endpoint'ы

## Тестовые запросы

Файл `src/BpoTestTask.Api/BpoTestTask.Api.http` — примеры для REST Client (VS Code / Rider).

## Архитектурные решения

- **Clean Architecture** — Domain без зависимостей от инфраструктуры
- **Unit of Work** — один `IUnitOfWork` со всеми репозиториями
- **Audit + soft delete** — автоматически в `AppDbContext.SaveChangesAsync`
- **Permissions** — JWT claims + policy-based authorization
- **AutoMapper** — профиль `MappingProfile` в Application
- **Статусы заказа:** `PendingPayment` → `Paid` / `Cancelled` (отмена только из `PendingPayment`)
