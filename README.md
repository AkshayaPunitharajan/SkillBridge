# SkillBridge — EF Core Database First
Windows ASP.NET Core 8 + React + SQL Server LocalDB assignment. Student catalogue is read-only; teachers manage courses and categories. Swagger, JWT, hashed passwords, xUnit/Moq and Jest included.

## 1. Database first (mandatory)
In SSMS connect to `(localdb)\MSSQLLocalDB`, open `Database/CreateDatabase.sql` and Execute. This creates SkillBridgeDb, tables, relationships and sample courses. Do not use Add-Migration, Update-Database or EnsureCreated.

## 2. Reverse engineer
Open `Backend/SkillBridge.Api/SkillBridge.Api.csproj` in Visual Studio. In Package Manager Console select SkillBridge.Api as default project. Delete the two bootstrap mapping files `Models/Entities.cs` and `Models/SkillBridgeContext.cs` from the project, then run:

```powershell
Scaffold-DbContext "Name=ConnectionStrings:Default" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context SkillBridgeContext -Namespace SkillBridge -ContextNamespace SkillBridge -NoOnConfiguring -Force
```

If named connection lookup fails, use the LocalDB connection string from appsettings.json instead. The included bootstrap mappings are handwritten compatibility mappings, not claimed scaffold output. The command above generates the actual DB-first models. Keep generated files in Git. Schema changes originate in SQL Server, then re-scaffold. No migrations are needed.

## 3. JWT and run
Right-click API project > Manage User Secrets. Set `Jwt:Key` to a new random secret of at least 32 bytes (never commit it). Select IIS Express and F5. Swagger: https://localhost:44362/swagger/index.html. Register a Teacher and Student using the UI; no default passwords are supplied. Teacher self-registration is an assignment requirement, not a production authorization policy.

## 4. Frontend
In PowerShell from project root:
```powershell
cd Frontend
npm.cmd install
npm.cmd start -- --port 5173 --strictPort
```
Open http://localhost:5173. Keep API running. For single-origin IIS Express hosting:
```powershell
npm.cmd run build
cd ..
New-Item -ItemType Directory -Force Backend/SkillBridge.Api/wwwroot
Copy-Item Frontend/dist/* Backend/SkillBridge.Api/wwwroot/ -Recurse -Force
```
Restart IIS Express and open https://localhost:44362. No Vite needed after build.

## 5. Tests
From root: `dotnet test Backend/SkillBridge.Tests/SkillBridge.Tests.csproj` (13 test cases including role attribute checks). From Frontend: `npm.cmd test` (6 cases across Auth and Dashboard). These are supplied tests, not a claim of execution. Role attribute checks are not full HTTP authorization tests. Verify actual 401/403 behavior in Swagger. Selenium is not required by this assignment.

## 6. Git
After scaffolding, testing and deployment, run git init, git branch -M main, git add ., git commit -m "Complete SkillBridge DB First assignment". Create an empty GitHub repo, add its actual URL as origin, then git push -u origin main. Check staged files for secrets before committing.
