using AgenciaTurismoParte1.Data;
using AgenciaTurismoParte1.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
// Etapa 11: as páginas do CRUD recebem este contexto por injeção e usam a conexão SQL Server configurada.
builder.Services.AddDbContext<AgenciaTurismoContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Configure DefaultConnection.")));
builder.Services.AddScoped<ReservaService>();
// Parte 1.2: uma instância compartilhada preserva o log em memória entre requisições.
builder.Services.AddSingleton<RegistroOperacoes>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
