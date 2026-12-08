
using API_PAW_Proyecto2_MauricioSolorzano.Data;
using API_PAW_Proyecto2_MauricioSolorzano.Models;
using API_PAW_Proyecto2_MauricioSolorzano.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

var claveJwt = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("No se encontro la clave JWT.");

var emisor = builder.Configuration["Jwt:Issuer"];
var audiencia = builder.Configuration["Jwt:Audience"];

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

        ValidIssuer = emisor,
        ValidAudience = audiencia,

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(claveJwt)
        ),

        ClockSkew = TimeSpan.Zero
    };
});

// Autorizacion
builder.Services.AddAuthorization();

// Controladores
builder.Services.AddControllers();

builder.Services.AddOpenApi();
//Services creados
builder.Services.AddScoped<ServicioAutenticacion>();
builder.Services.AddScoped<ServicioUsuarios>();
builder.Services.AddScoped<ServicioProyectos>();
builder.Services.AddScoped<ServicioTareas>();
builder.Services.AddScoped<ServicioDashboard>();



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Crear administrador inicial si todavía no existe
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    var configuration = scope.ServiceProvider
        .GetRequiredService<IConfiguration>();

    await InicializadorDatos.CrearAdministradorAsync(
        context,
        configuration
    );
}


app.Run();