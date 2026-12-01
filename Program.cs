
using Baltec.Components;
using Baltec.configs;
using Baltec.DAO;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<DatabaseConnection>();

builder.Services.AddScoped<UsuarioDAO>();
builder.Services.AddScoped<CertificadoCalibracaoDAO>();
builder.Services.AddScoped<ClienteDAO>();
builder.Services.AddScoped<FornecedorDAO>();
builder.Services.AddScoped<EquipamentoDAO>();

// DAO para requisições de peças das Ordens de Serviço
builder.Services.AddScoped<OrdemServicoPecaDAO>();
builder.Services.AddScoped<OrdemServicoDAO>();

// DAOs do Módulo Financeiro e Dashboard
builder.Services.AddScoped<FinanceiroDAO>();
builder.Services.AddScoped<DashboardDAO>();

// DAOs para componentes e controle de estoque
builder.Services.AddScoped<ComponenteDAO>();
builder.Services.AddScoped<MovimentacaoEstoqueDAO>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Endpoints REST básicos para integração externa e healthcheck
var api = app.MapGroup("/api");
api.MapGet("/health", () => Results.Ok(new { status = "ok", timestamp = DateTime.UtcNow }));
api.MapGet("/clientes", async (ClienteDAO dao) => Results.Ok(await dao.ListarTodosAsync()));
api.MapGet("/fornecedores", async (FornecedorDAO dao) => Results.Ok(await dao.ListarTodosAsync()));
api.MapDelete("/fornecedores/{id:int}", async (int id, FornecedorDAO dao) =>
    await dao.InativarAsync(id) ? Results.NoContent() : Results.NotFound());
api.MapGet("/equipamentos", async (EquipamentoDAO dao) => Results.Ok(await dao.ListarTodosAsync()));
api.MapGet("/componentes", async (ComponenteDAO dao) => Results.Ok(await dao.ListarTodosAsync()));
api.MapGet("/os", async (OrdemServicoDAO dao) => Results.Ok(await dao.ListarTodasAsync()));
api.MapGet("/certificados", async (CertificadoCalibracaoDAO dao) => Results.Ok(await dao.ListarTodosAsync()));
api.MapGet("/financeiro", async (FinanceiroDAO dao) => Results.Ok(await dao.ListarTransacoesAsync()));

app.Run();
