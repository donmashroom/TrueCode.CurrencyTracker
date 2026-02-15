# TrueCode Currency Tracker

## Инструкция по запуску

```sh
git clone https://github.com/donmashroom/TrueCode.CurrencyTracker.git
cd TrueCode.CurrencyTracker
docker-compose up -d
```

# API
После запуска Сваггер можно найти по следующим ссылкам
 * UserService: `http://localhost:5001/swagger/index.html`
 * CurrencyService: `http://localhost:5002/swagger/index.html`

## Основные endpoints

### User Service (порт 5001)

| Method | Endpoint               | Description | Auth |
| --- |------------------------| --- | - |
| `POST` | `/api/auth/register`   | Регистрация пользователя | ❌ |
| `POST` | `/api/auth/login`      | Вход в систему | ❌ |
| `POST` | `/api/auth/logout`     | Выход из системы | ✅ |
| `GET` | `/api/user/currencies` | Получить ID избранных валют | ✅ |

### Currency Service (порт 5002)

| Method | Endpoint                  | Description                      | Auth |
| --- |---------------------------|----------------------------------| - |
| `GET` | `/api/currency/all`       | Все курсы валют                  | ❌ |
| `GET` | `/api/currency/favorites` | Получить курс валют пользователя | ✅ |


Что не сделано.
1. В проекте есть некоторые повторяющиеся классы соответствующие разным проектам, можно было бы вынести в Shared,
но мне было лень переносить.

2. В задании требовалось реализовать отдельный микросервис для миграций, но я сознательно отошел от этого требования.
Вот мои аргументы:
   * Одна база данных на сервис.
        В нашей архитектуре каждый микросервис имеет свою собственную базу данных:
     * User Service → своя БД (userdb)
     * Currency Service → своя БД (currencydb)

     Это фундаментальный принцип микросервисной архитектуры - сервисы не должны шарить базы данных.
   * Миграции - это неотъемлемая часть кода сервиса:
     * Они описывают структуру данных, которую требует сервис
     * Версионируются вместе с кодом сервиса
     * Запускаются при деплое сервиса
     * Откатываются вместе с сервисом 
3. Не реализовал GatewayApi, потому что по условиям сервис финансов должен выдавать информацию о пользователях.
   Получается дополнительный шлюз для агрегации данных не нужен. К тому же, jwt в сервисе пользователя(т.к. есть логин, логаут), прокидывание jwt в gateway считаю избыточным ввиду постановки требований к реализации.

## Migrations
```
dotnet ef migrations add MyChanges --startup-project TrueCode.UserService.Api --project TrueCode.UserService.Infrastructure --output-dir Migrations --context UserDbContext
dotnet ef migrations add MyChanges --startup-project TrueCode.CurrencyService.Api --project TrueCode.CurrencyService.Infrastructure --output-dir Migrations --context CurrencyDbContext
```