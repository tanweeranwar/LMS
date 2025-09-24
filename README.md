# LibraryManagementApi (.NET 8 + EF Core + SQL Server + JWT)
- Roles: Librarian, Member
- Endpoints: Books, Members, Loans, Auth (JWT)
- Docs: Mermaid ER diagram in /docs
- Postman: /postman collection

## Run
1) Update connection string in src/LibraryManagementApi/appsettings.json
2) Run migrations:
   - PowerShell: ./scripts/migrate-sqlserver.ps1
   - Bash: ./scripts/migrate-sqlserver.sh
3) cd src/LibraryManagementApi && dotnet run
4) Swagger: https://localhost:7081/swagger

## Demo users
- librarian@demo.local / P@ssw0rd!
- member@demo.local / P@ssw0rd!
