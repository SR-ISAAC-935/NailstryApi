using CloudinaryDotNet;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using nails_trial_api.Data;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// 1. DbContext con Identity
builder.Services.AddDbContext<NailstryContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")).LogTo(
    Console.WriteLine,
    new[] { DbLoggerCategory.Database.Command.Name },
    LogLevel.Information
)
    );

// Cloudinary
var cloudinarySettings = new CloudinarySettings();
builder.Configuration.GetSection("Cloudinary").Bind(cloudinarySettings);
var account = new Account(
    cloudinarySettings.CloudName,
    cloudinarySettings.ApiKey,
    cloudinarySettings.ApiSecret);
builder.Services.AddSingleton<ICloudinary>(new Cloudinary(account));

// 2. ASP.NET IDENTITY
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<NailstryContext>()
.AddDefaultTokenProviders();

// 3. Authentication con Google + Cookies
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
})
.AddGoogle(options =>
{
    options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
    options.SaveTokens = true;
    options.Events = new OAuthEvents
    {
        OnCreatingTicket = async context =>
        {
            var userId = context.Principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            context.Principal?.Identities.First()?.AddClaim(new Claim("userId", userId ?? ""));
        }
    };
});

// 4. CORS - CORREGIDO
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("https://localhost:7217")  // ← Origen específico
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// 5. Authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AuthenticatedUser", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("userId"));
});

builder.Services.AddControllers();
builder.Services.AddRazorPages();

var app = builder.Build();

// Middlewares - ORDEN CORRECTO
//app.UseCors("AllowFrontend");  // ← PRIMERO CORS
app.UseCors(x => x
    .WithOrigins("https://localhost:7217")
    .AllowAnyMethod()
    .AllowAnyHeader()
    .AllowCredentials()
);  // ← PRIMERO CORS
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();       // ← Después autenticación
app.UseAuthorization();        // ← Después autorización

app.MapControllers();
app.MapRazorPages();

app.Run();