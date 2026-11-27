using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ContactListBackend.Data;
using ContactListBackend.Entities;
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

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Aplikacja w kontenerach działa po HTTP do uruchomienia lokalnego
// na środowisku produkcyjnym to byłoby niedopuszczalne.

app.UseAuthorization();

app.MapControllers();

app.Run();
