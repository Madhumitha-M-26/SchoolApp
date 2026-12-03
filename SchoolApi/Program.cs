using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var b = WebApplication.CreateBuilder(args);
b.Services.AddControllers();
b.Services.AddScoped<ICourseRepository, CourseRepository>();
b.Services.AddScoped<IUserRepository, UserRepository>();
b.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
    o.TokenValidationParameters = new TokenValidationParameters {
        ValidateIssuer = false, ValidateAudience = false, ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(b.Configuration["Jwt:Key"]!)) });
b.Services.AddAuthorization();

var app = b.Build();
app.UseDefaultFiles();   // serves wwwroot/index.html (AngularJS app)
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
