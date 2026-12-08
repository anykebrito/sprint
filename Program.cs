using backendbiblioteca.Data;
using backendbiblioteca.Repositories;
using backendbiblioteca.Services;

WebApplicationBuilder builder =
    WebApplication.CreateBuilder(args);

// Habilita o uso de Controllers.
builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Registra a classe de conexão para que o ASP.NET Core
// possa fornecê-la ao ConexaoController.
builder.Services.AddSingleton<ConexaoBanco>();
builder.Services.AddScoped<LivroRepository>();
builder.Services.AddScoped<LivroServices>();
builder.Services.AddScoped<AlunoRepository>();
builder.Services.AddScoped<AlunoService>();

WebApplication app = builder.Build();

app.UseCors("Frontend");

// Disponibiliza as rotas declaradas nos Controllers.
app.MapControllers();

// Inicia a aplicação.
app.Run();

