# Система записи на услуги — ASP.NET Core Web API

Проект использует SQL Server LocalDB, ASP.NET Core 8 и EF Core. Подключение указано в appsettings.json. При запуске автоматически создаётся база PZ17_Api_20261220_2110 и применяется миграция. Тестовые данные заданы через HasData.

Откройте ServiceApiSqlServer.csproj в Visual Studio и запустите профиль ServiceApiSqlServer. В SSMS подключитесь к (localdb)\MSSQLLocalDB через проверку подлинности Windows.

Маршруты: /api/clients, /api/services, /api/masters, /api/appointments.

