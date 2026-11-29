[![Deployment](https://github.com/Olgasn/FuelStationBlazor/actions/workflows/deployment.yml/badge.svg)](https://github.com/Olgasn/FuelStationBlazor/actions/workflows/deployment.yml)

# FuelStationBlazor

Учебное приложение «Топливная база»: учёт прихода и расхода топлива по видам топлива и емкостям.
Клиент на Blazor WebAssembly, сервер на ASP.NET Core Web API с базой SQLite, платформа .NET 10.

**Демо:** https://olgasn.github.io/FuelStationBlazor/ — работает без сервера на встроенных тестовых данных;
изменения в демо хранятся только до перезагрузки страницы.

## Состав решения

- `FuelStationBlazor/Client` — Blazor WebAssembly: страницы «Операции» (добавление, правка, удаление, фильтр), «Емкости», «Топливо».
- `FuelStationBlazor/Server` — Web API `/api/operations`, EF Core + SQLite (`fuels.db`), Swagger.
- `FuelStationBlazor/Shared` — общие модели `Fuel`, `Tank`, `Operation`.

## Запуск

Нужен [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```
dotnet run --project FuelStationBlazor/Server
```

Приложение откроется на http://localhost:5000 (клиент + API + база), Swagger — http://localhost:5000/swagger.

## Откуда клиент берёт данные

Определяет параметр `WebAPIURL` в `Client/wwwroot/appsettings*.json`:

- `http://localhost:5000/` (`appsettings.Development.json`) — API сервера и база данных;
- `/` — API на том же сервере, где размещён клиент;
- пусто (`appsettings.json`) — демо-режим: данные из `Client/wwwroot/data/*.json`. Так работает GitHub Pages, где нет сервера.

Файлы `data/*.json` — это ответы API (`/api/operations`, `/api/operations/fuels`, `/api/operations/tanks`);
после изменения базы их можно выгрузить заново.

## Публикация на GitHub Pages

При пуше в `master` workflow [deployment.yml](.github/workflows/deployment.yml) публикует клиент в ветку `gh-pages`
(Settings → Pages → Source: ветка `gh-pages`). Для адреса `/FuelStationBlazor/` он меняет `<base href>`
и добавляет `404.html` (копию `index.html`), чтобы работали прямые ссылки вроде `/operations`.
