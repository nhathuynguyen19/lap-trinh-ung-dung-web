@echo off
set DB_PASSWORD=changeme
docker compose up -d db
timeout /t 5
set ConnectionStrings__DefaultConnection=Host=localhost;Port=5432;Database=LibraryManagementDB;Username=huy;Password=%DB_PASSWORD%
dotnet run --project SLib23T1080025.WebApp
