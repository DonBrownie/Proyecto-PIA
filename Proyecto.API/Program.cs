using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Proyecto.API;
using Proyecto.API.Services;
using Proyecto.Datos.Data;
using Proyecto.Datos.Models;
using Proyecto.Datos.Repositories;
using Proyecto.Datos.Repositories.Interfaces;
using Proyecto.API.Mapper;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Controladores
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Introduce tu token JWT"
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

// Configuración y repositorios de canciones
builder.Services.Configure<PersistenceOptions>(
    builder.Configuration.GetSection(PersistenceOptions.SectionName));
builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddSingleton<DataSetCancionRepository>();
builder.Services.AddSingleton<DataSetUsuarioRepository>();
builder.Services.AddSingleton(serviceProvider => new PersistenceState(
    serviceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<PersistenceOptions>>().Value.InitialMode));
builder.Services.AddScoped<MySqlCancionRepository>();
builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<ICancionRepository>(serviceProvider =>
    serviceProvider.GetRequiredService<PersistenceState>().Mode == "DataSet"
        ? serviceProvider.GetRequiredService<DataSetCancionRepository>()
        : serviceProvider.GetRequiredService<MySqlCancionRepository>());
builder.Services.AddScoped<IUsuarioRepository>(serviceProvider =>
    serviceProvider.GetRequiredService<PersistenceState>().Mode == "DataSet"
        ? serviceProvider.GetRequiredService<DataSetUsuarioRepository>()
        : serviceProvider.GetRequiredService<UsuarioRepository>());
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<CancionService>();
builder.Services.AddSingleton<CancionCsvImporter>();
builder.Services.AddSingleton<McpCancionesTools>();
builder.Services.AddHttpClient("llm", client => client.Timeout = TimeSpan.FromSeconds(60));
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

// Contraseñas de los usuarios
builder.Services.AddScoped<IPasswordHasher<Usuario>,
    PasswordHasher<Usuario>>();

// La clave debe configurarse fuera del repositorio y tener al menos 256 bits.
string jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Configura Jwt:Key mediante secretos de usuario o la variable Jwt__Key.");
if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException("Jwt:Key debe contener al menos 32 bytes.");
}

var parameters = new TokenValidationParameters
{
    ValidateIssuer = true,
    ValidateAudience = true,
    ValidateLifetime = true,
    ValidateIssuerSigningKey = true,

    ValidIssuer = builder.Configuration["Jwt:Issuer"],
    ValidAudience = builder.Configuration["Jwt:Audience"],

    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
};

// Autenticación JWT
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = parameters;
    });

// Servicio que genera los tokens
builder.Services.AddScoped<TokenService>();

// Autorización
builder.Services.AddAuthorization();

//Mapper
builder.Services.AddAutoMapper(cfg => { }, typeof(CancionMapper));

var app = builder.Build();

// Swagger en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Autenticación y autorización
app.UseAuthentication();
app.UseAuthorization();

// Rutas de la API y del servidor MCP
app.MapControllers();
app.MapMcp("/mcp").RequireAuthorization();

app.Run();
