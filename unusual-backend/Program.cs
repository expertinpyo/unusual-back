using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using NHibernate;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// CORS Setting
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader();
    });
});

// Setup NHibernate Session Factory as Singletone
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddSingleton<ISessionFactory>(sp =>
{
    return Fluently.Configure()
    .Database(PostgreSQLConfiguration.PostgreSQL82.ConnectionString(connectionString))
    .Mappings(m => m.FluentMappings.AddFromAssemblyOf<Program>())
    .BuildSessionFactory();
});

builder.Services.AddScoped<NHibernate.ISession>(sp => sp.GetRequiredService<ISessionFactory>().OpenSession());


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseCors("AllowAll");
app.MapControllers();
app.Run();
