# School Courses – ASP.NET Core Web API (ADO.NET) + AngularJS

## 1. Database (SSMS)
Run `database/schema.sql` in SSMS. Edit `ConnectionStrings:Default` in `SchoolApi/appsettings.json` if your server isn't `localhost`.

## 2. Run (IIS Express)
Visual Studio: create a blank solution, add both projects (SchoolApi, SchoolApi.Tests), set **SchoolApi** as startup, profile **IIS Express**, press F5.
CLI alternative: `cd SchoolApi && dotnet run`. The AngularJS UI is served from `wwwroot`.
Register one Teacher and one Student, then sign in as each to see the role difference.

## 3. Backend tests (xUnit + Moq)
`cd SchoolApi.Tests && dotnet test`

## 4. Frontend tests (Jasmine + Karma)
`cd frontend-tests && npm install && npm test` (requires Chrome)

## 5. Git / GitHub
`git init && git add . && git commit -m "Initial full-stack app" && git remote add origin <url> && git push -u origin main`

## Security
Change `Jwt:Key` before real use. Passwords are BCrypt-hashed; all SQL is parameterized.
