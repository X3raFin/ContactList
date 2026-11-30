using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ContactListBackend.Configuration;
using ContactListBackend.Data;
using ContactListBackend.Entities;
using ContactListBackend.Exceptions;
using ContactListBackend.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Rejestracja AppDbContext w kontenerze DI
// UseNpgsql ustawia dostawcę PostgreSQL i connection string „Default”.

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

// Zarejestrowanie obiektów, które zostaną utworzone raz na każde żądanie
// HTTP. Warunkuje to zapis AddScoped<> oraz wskazuje, że gdy ktoś poprosi o
// interfejs, ma zostać utworzony obiekt podany po przecinku.

builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IBusinessSubCategoryService, BusinessSubCategoryService>();
builder.Services.AddScoped<IContactService, ContactService>();

builder.Services.AddScoped<IPasswordHasher<Contact>, PasswordHasher<Contact>>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();

// Każemy frameworkowi wypełnić JwtOptions wartościami spod "Jwt" ze wszystkich źródeł konfiguracji
// (jak @ConfigurationProperties); bez tej rejestracji klasa byłaby pusta. Walidacja przy starcie.
builder.Services.AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(JwtOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateLifetime = true,
            // Tolerancja różnicy zegarów przy sprawdzaniu exp (domyślnie 5 minut).
            ClockSkew = TimeSpan.FromSeconds(30),
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key))
        };
        // Token czytamy z ciasteczka HttpOnly; bez ciasteczka zostaje domyślny nagłówek Authorization.
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                if (context.Request.Cookies.TryGetValue(AuthCookieService.CookieName, out var token))
                    context.Token = token;
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddScoped<IAuthCookieService, AuthCookieService>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy
        .WithOrigins(allowedOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()));

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(1) }));
    options.OnRejected = (context, _) =>
        context.HttpContext.RequestServices.GetRequiredService<IProblemDetailsService>()
            .WriteAsync(new ProblemDetailsContext
            {
                HttpContext = context.HttpContext,
                ProblemDetails = { Status = StatusCodes.Status429TooManyRequests, Title = "Zbyt wiele prób logowania. Spróbuj ponownie za minutę." }
            });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

// Middleware łapiący wyjątki z całej dalszej części potoku i przekazujący je do GlobalExceptionHandler.
// Musi być na początku, żeby obejmował wszystko, co jest za nim.
app.UseExceptionHandler();
// Puste odpowiedzi błędów (np. 401 z [Authorize]) dostają body ProblemDetails, jak reszta błędów.
app.UseStatusCodePages();
app.UseCors();
app.UseRateLimiter();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Aplikacja w kontenerach działa po HTTP do uruchomienia lokalnego
// na środowisku produkcyjnym to byłoby niedopuszczalne.

// Middleware to łańcuch kroków przed kontrolerem (jak SecurityFilterChain). Najpierw UseAuthentication
// odczytuje token i ustala użytkownika, potem UseAuthorization sprawdza [Authorize].
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
