# Курсовая работа — Ведение базы данных клиентов и учет взаимодействий

Backend-приложение на ASP.NET Core Web API для ведения базы данных клиентов, учета взаимодействий с клиентами, авторизации пользователей по JWT и работы с файлами.

## Назначение проекта

Проект предназначен для ведения базы данных клиентов и учета взаимодействий с ними. Система позволяет хранить карточки клиентов, фиксировать звонки, встречи, письма и другие контакты, а также прикреплять файлы к клиентам и взаимодействиям.

## Стек проекта

- ASP.NET Core Web API (.NET 7)
- PostgreSQL
- Entity Framework Core
- JWT Bearer Authentication
- Swagger / OpenAPI
- Docker Compose

## Основной функционал

- Регистрация и авторизация пользователей
- Ролевая модель:
  - `admin` — полный доступ
  - `manager` — добавление и изменение клиентов/взаимодействий
  - `viewer` — только просмотр
- CRUD-операции для клиентов
- CRUD-операции для взаимодействий с клиентами
- Загрузка, скачивание и удаление файлов 
- Привязка файлов к клиентам и взаимодействиям
- Swagger-интерфейс для тестирования API

---

# Запуск через Docker Compose

Этот способ рекомендуется для быстрого развертывания на другом компьютере.

## Требования

- Docker Desktop
- Доступ к интернету

## Структура файлов для запуска

В корне проекта должны находиться:

```text
backend.csproj
Program.cs
Dockerfile
docker-compose.yml
appsettings.json
Controllers/
DbContexts/
Models/
Migrations/
Utils/
```

## Команда запуска

Открыть терминал в папке проекта и выполнить:

```bash
docker compose up --build
```

После успешного запуска Swagger будет доступен по адресу:

```text
http://localhost:8080/swagger
```

## Остановка проекта

```bash
docker compose down
```

## Полная очистка базы данных Docker

Если нужно удалить контейнеры и данные PostgreSQL:

```bash
docker compose down -v
```

После этого при следующем запуске база будет создана заново.

---

# Локальный запуск через Visual Studio

Этот способ подходит для разработки.

## Требования

Нужно установить:

- Visual Studio 2022
- .NET 7 SDK
- PostgreSQL
- pgAdmin

## Строка подключения

В `appsettings.json` должна быть строка подключения:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=client_interactions_db;Username=postgres;Password=ВАШ_ПАРОЛЬ"
  }
}
```

## Создание базы

В pgAdmin создать базу данных:

```text
client_interactions_db
```

## Применение миграций

В Visual Studio открыть:

```text
Сервис → Диспетчер пакетов NuGet → Консоль диспетчера пакетов
```

Выполнить:

```powershell
Update-Database
```

## Запуск

Запустить проект кнопкой запуска в Visual Studio.

Swagger обычно открывается по адресу вида:

```text
https://localhost:7271/swagger
```

Порт может отличаться.

---

# Проверка API через Swagger

## 1. Регистрация пользователя

Метод:

```text
POST /api/Auth/register
```

Пример тела запроса:

```json
{
  "login": "admin",
  "password": "12345",
  "role": "admin"
}
```

Можно также создать пользователей:

```json
{
  "login": "manager",
  "password": "12345",
  "role": "manager"
}
```

```json
{
  "login": "viewer",
  "password": "12345",
  "role": "viewer"
}
```

## 2. Авторизация

Метод:

```text
POST /api/Auth/login
```

Тело запроса:

```json
{
  "login": "admin",
  "password": "12345"
}
```

В ответе придет `access_token`.

## 3. Вставка токена в Swagger

Нажать кнопку `Authorize` и вставить токен в формате:

```text
Bearer access_token
```

Пример:

```text
Bearer eyJhbGciOiJIUzI1NiIsInR5cCI...
```

Важно: слово `Bearer` и пробел перед токеном обязательны.

## 4. Добавление клиента

Метод:

```text
POST /api/Clients
```

Тело запроса:

```json
{
  "fullName": "Иванов Иван Сергеевич",
  "phone": "+7 900 111-22-33",
  "email": "ivanov@mail.ru",
  "companyName": "ООО Альфа"
}
```

## 5. Получение списка клиентов

Метод:

```text
GET /api/Clients
```

## 6. Добавление взаимодействия

Метод:

```text
POST /api/Interactions
```

Тело запроса:

```json
{
  "clientId": 1,
  "type": "Звонок",
  "description": "Первичный звонок клиенту, обсуждение условий сотрудничества",
  "result": "Назначена встреча",
  "interactionDate": "2026-05-04T18:40:00Z"
}
```

## 7. Получение истории взаимодействий клиента

Метод:

```text
GET /api/Interactions/client/1
```

## 8. Загрузка файла

Метод:

```text
POST /api/Files/upload
```

Тело запроса:

```json
{
  "clientId": 1,
  "interactionId": null,
  "fileName": "test.txt",
  "base64Data": "SGVsbG8gd29ybGQ="
}
```

`SGVsbG8gd29ybGQ=` — это строка `Hello world` в формате Base64.

## 8.1. Загрузка файла через форму

Метод:

```text
POST /api/Files/upload-form
```

clientId — идентификатор клиента
interactionId — идентификатор взаимодействия, можно оставить пустым
file — загружаемый файл

Пример заполнения формы:

```text
clientId: 1
interactionId: 2
file: test.pdf
```

## 9. Получение списка файлов

Метод:

```text
GET /api/Files
```

## 10. Скачивание файла

Метод:

```text
POST /api/Files/download
```

Тело запроса:

```json
{
  "fileId": 1
}
```

## 11. Удаление файла

Метод:

```text
POST /api/Files/delete
```

Тело запроса:

```json
{
  "fileId": 1
}
```



