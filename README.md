# AirportFlightsBaggageSystemWpf

WPF-приложение на C# для автоматизации работы справочной службы аэропорта: авторизация пользователей, просмотр и поиск рейсов, добавление пассажиров и формирование отчета по багажу.

## Возможности

- Авторизация под разными пользователями (таблица `Users`)
- Просмотр всех рейсов
- Поиск рейса по номеру
- Добавление нового пассажира на рейс
- Формирование отчета по багажу выбранного рейса

## Технологии

- .NET 8 (WPF)
- ADO.NET (`System.Data.SqlClient`)
- Microsoft SQL Server / LocalDB

## Структура БД

Приложение рассчитано на базу `AirportDB` со следующими таблицами:

- `Users (UserId, Username, Password, Role)`
- `Airline (airline_id, name, country)`
- `Status (status_id, status_name)`
- `Flight (flight_id, flight_number, destination, departure_dt, airline_id, status_id)`
- `Passenger (passenger_id, last_name, first_name, ticket_number, flight_id)`
- `Baggage (baggage_id, weight_kg, passenger_id)`

## Тестовые учетные записи

- `operator` / `Op12345`
- `admin` / `Admin789`

## Подготовка БД

1. Откройте SSMS.
2. Выполните SQL-скрипт создания и заполнения таблиц (ваш скрипт `CREATE TABLE ... INSERT ...`).
3. Проверьте, что база называется именно `AirportDB`.

## Параметры подключения

В проекте используется:

- Сервер: `(localdb)\MSSQLLocalDB`
- База: `AirportDB`
- Авторизация к SQL Server: Windows Integrated Security
- Проверка логина/пароля приложения: по таблице `Users`

## Использование приложения

1. Войдите под пользователем из таблицы `Users`.
2. На вкладке **Рейсы** просматривайте и ищите рейсы по номеру.
3. На вкладке **Пассажиры** укажите номер рейса и ФИО, затем добавьте пассажира.
4. На вкладке **Багаж** укажите номер рейса и сформируйте отчет.

## Примечание

Проект учебный: пароль в таблице `Users` хранится в открытом виде.
