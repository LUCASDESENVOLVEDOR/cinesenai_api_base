using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(o =>
    o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);

// Swagger com o botão Authorize (cadeado) para colar o token
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Cole só o token (sem a palavra Bearer)"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

// Banco: "Banco:Modo" no appsettings.json
//   Auto      -> tenta o SQL Server; se estiver fora, usa o SQLite local
//   SqlServer -> sempre SQL Server (connection string "CineSenai")
//   Sqlite    -> sempre o SQLite local (arquivo cinesenai-local.db, com dados de exemplo)
string connectionString = builder.Configuration.GetConnectionString("CineSenai")!;
string modoBanco = builder.Configuration["Banco:Modo"] ?? "Auto";
bool usarSqlite = modoBanco.Equals("Sqlite", StringComparison.OrdinalIgnoreCase)
    || (modoBanco.Equals("Auto", StringComparison.OrdinalIgnoreCase) && !SqlServerDisponivel(connectionString));
string caminhoSqlite = Path.Combine(builder.Environment.ContentRootPath, "cinesenai-local.db");

builder.Services.AddDbContext<CineSenaiContext>(options =>
{
    if (usarSqlite)
        options.UseSqlite($"Data Source={caminhoSqlite}");
    else
        options.UseSqlServer(connectionString);
});

// Repositórios (injeção de dependência)
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IFilmeRepository, FilmeRepository>();
builder.Services.AddScoped<ISalaRepository, SalaRepository>();
builder.Services.AddScoped<ISessaoRepository, SessaoRepository>();
builder.Services.AddScoped<IReservaRepository, ReservaRepository>();
builder.Services.AddScoped<IAvaliacaoRepository, AvaliacaoRepository>();

// JWT: ensina a API a conferir o token
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Chave"]!)),
            RoleClaimType = "tipo" // [Authorize(Roles = "Admin")] lê a claim "tipo"
        };
    });

var app = builder.Build();

// SQLite local: cria o arquivo e coloca os dados de exemplo na primeira vez
if (usarSqlite)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<CineSenaiContext>();
    db.Database.EnsureCreated();
    DadosIniciais.Popular(db);
    app.Logger.LogWarning("Banco: SQLite LOCAL ({Arquivo}). Os dados ficam só nesta máquina.", caminhoSqlite);
}
else
{
    app.Logger.LogInformation("Banco: SQL Server.");
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseStaticFiles(); // serve as imagens de wwwroot/imagens

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Testa se o SQL Server responde (espera no máximo 5 segundos)
static bool SqlServerDisponivel(string connectionString)
{
    try
    {
        var csb = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(connectionString) { ConnectTimeout = 5 };
        using var conexao = new Microsoft.Data.SqlClient.SqlConnection(csb.ConnectionString);
        conexao.Open();
        return true;
    }
    catch
    {
        return false;
    }
}
