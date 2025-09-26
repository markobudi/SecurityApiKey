using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SecurityApiKey;
using SecurityApiKey.Configurations;
using SecurityApiKey.Interfaces;
using SecurityApiKey.Models;
using SecurityApiKey.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("InMemoryIdentityDb"));
builder.Services.AddIdentity<User, IdentityRole<Guid>>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// JWT configuration

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SECTION_NAME));
var jwtOptions = builder.Configuration.GetSection(JwtOptions.SECTION_NAME).Get<JwtOptions>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtOptions.Issuer,
        ValidAudience = jwtOptions.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey))
    };
});

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddAuthentication(ApiKeyAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(
        ApiKeyAuthenticationHandler.SchemeName, options => { });

builder.Services.AddScoped<IJwtProvider, JwtProvider>();

var app = builder.Build();

// Seed initial users and roles
using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

    // Seed roles
    var roles = new[] { "Admin", "User" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole<Guid>(role));
    }

    // Seed users
    var users = new[]
    {
        new { UserName = "admin@demo.com", Password = "Admin123$", Role = "Admin" },
        new { UserName = "user@demo.com", Password = "User123$", Role = "User" }
    };
    foreach (var u in users)
    {
        if (await userManager.FindByNameAsync(u.UserName) == null)
        {
            var user = new User { UserName = u.UserName, Email = u.UserName, EmailConfirmed = true };
            await userManager.CreateAsync(user, u.Password);
            await userManager.AddToRoleAsync(user, u.Role);
        }
    }
}

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
