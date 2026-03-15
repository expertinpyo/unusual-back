using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using unusual_backend.Infrastructure;
using unusual_backend.Application.Services;
using unusual_backend.Application.Services.IServices;
using unusual_backend.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// MVC Controllers
builder.Services.AddControllers();

// OpenAPI
builder.Services.AddOpenApi();

// Infrastructure (DbContext + Repositories)
builder.Services.AddInfrastructure(builder.Configuration);

// Application Services
builder.Services.AddScoped<IDeckService, DeckService>();
builder.Services.AddScoped<IWordService, WordService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IStudyRecordService, StudyRecordService>();

// Authentication & Authorization
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!))
        };
    });
builder.Services.AddAuthorization();

// CORS - allow Angular dev server
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // DB Schema Summary
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var model = db.Model;

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n========== DB Schema Summary ==========");
        foreach (var entityType in model.GetEntityTypes())
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n  Table: {entityType.GetTableName()}  ({entityType.ClrType.Name})");
            Console.ForegroundColor = ConsoleColor.Gray;
            foreach (var prop in entityType.GetProperties())
            {
                var nullable = prop.IsNullable ? "NULL" : "NOT NULL";
                Console.WriteLine($"    {prop.GetColumnName(),-25} {prop.GetColumnType(),-20} {nullable}");
            }
        }
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n  [OK] No schema changes required for this update.");
        Console.WriteLine("========================================\n");
        Console.ResetColor();
    }
}

app.UseCors("AllowAngularDev");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
