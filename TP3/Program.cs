using Microsoft.EntityFrameworkCore;
using TP3.Models.DataManager;
using TP3.Models.EntityFramework;
using TP3.Models.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IDataRepository<Utilisateur>, UtilisateurManager>();

builder.Services.AddDbContext<SeriesDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ================== C O R S ==================
const string AllowBlazorClient = "AllowBlazorClient";

// REMPLACE les origins ci-dessous par l'origin réel de ton client WASM (window.location.origin).
// Ajoute la variante http si besoin (en DEV uniquement).
builder.Services.AddCors(options =>
{
    options.AddPolicy(AllowBlazorClient, policy =>
    {
        policy
            .WithOrigins(
                "https://localhost:7203", // <-- origin EXACT du client (exemple, à ajuster)
                "http://localhost:7203",  // (optionnel) variante http
                "https://localhost:5173", // ports alternatifs possibles
                "http://localhost:5173",
                "https://localhost:7013",
                "http://localhost:7013",
                "http://localhost:5226",
                "https://localhost:5226",
                "http://localhost:5054",
                "https://localhost:5054"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
            // .AllowCredentials(); // seulement si tu utilises cookies / auth (sinon laisse commenté)
    });

    // Variante "large" de secours (DEV uniquement, à NE PAS laisser en prod) :
    // options.AddPolicy("DevAll", p => p.SetIsOriginAllowed(_ => true).AllowAnyHeader().AllowAnyMethod());
});
// ==============================================

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Appliquer CORS AVANT MapControllers
app.UseCors(AllowBlazorClient);

app.UseAuthorization();

app.MapControllers();

app.Run();
