using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using PracticaAPI_03.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Mi API",
        Version = "v1",
        Description = "API de ejemplo en .NET 10"
    });
});

var conexionBD = builder.Configuration.GetConnectionString("MySQLDB");
var serverVersion = ServerVersion.AutoDetect(conexionBD);
builder.Services.AddDbContext<ModelContext>(options =>
    options.UseMySql(conexionBD, serverVersion, mysqlOptions =>
    {
        mysqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null
        );
    })
);

// Enable Cors
builder.Services.AddCors(options => {
    options.AddPolicy(name: "withoutCors",
        builder => {
            builder.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
}

app.MapOpenApi();

app.UseSwagger();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Mi API v1");
    options.RoutePrefix = string.Empty; // Swagger en la raíz
});

app.UseCors("withoutCors");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
