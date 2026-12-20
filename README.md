# ПЗ 18: контроллеры API

Продолжение проекта записи на услуги. ASP.NET Core 8, Entity Framework Core и SQL Server LocalDB.

Откройте ServiceApiSqlServer.sln в Visual Studio и запустите ServiceApiPZ18. Swagger: http://localhost:5098/swagger. Используется база из ПЗ 17, настройки в appsettings.json. Для пустой базы примените миграцию из папки Migrations командой `dotnet ef database update`.

Ресурсы: clients, services, masters, appointments. Для каждого доступны GET, GET по ID, POST, PUT, DELETE. Удаление связанных записей возвращает 409.
