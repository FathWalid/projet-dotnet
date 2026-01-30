using Microsoft.EntityFrameworkCore;
using WebApplication1.EF;
using WebApplication1.Repositories;
using WebApplication1.Services;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Recuperation de la chaine de connexion dans appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("Connection string 'DefaultConnection' not found in configuration.");
}

// Enregistrement du DbContext
builder.Services.AddDbContext<ApplicationContext>(opts =>
    opts.UseSqlServer(connectionString));

// Enregistrement de l'UnitOfWork dans le conteneur d'injection de dependances
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Configuration HTTP Client pour communiquer avec WebApplication2
builder.Services.AddHttpClient<IPublicationService, PublicationService>(client =>
{
    var baseUrl = builder.Configuration["WebApplication2:BaseUrl"] ?? "https://localhost:7270";
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

// Enregistrement des services
builder.Services.AddScoped<ILaboratoireService, LaboratoireService>();
builder.Services.AddScoped<IEquipeService, EquipeService>();
builder.Services.AddScoped<IChercheurService, ChercheurService>();
builder.Services.AddScoped<IPeriodeService, PeriodeService>();

// Ajout des services pour les controleurs API avec options JSON pour eviter les cycles de reference
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
        options.JsonSerializerOptions.PropertyNamingPolicy = null; // Preserve PascalCase
    });

// Configuration CORS pour microservice architecture
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Ajout de Swagger pour la documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Research Management Microservice API",
        Version = "v1",
        Description = "API pour la gestion des laboratoires, equipes, chercheurs et periodes"
    });
});

// Health checks
builder.Services.AddHealthChecks();

// Eureka Client Registration
builder.Services.AddHttpClient();
builder.Services.AddSingleton<EurekaClientService>();
builder.Services.AddHostedService<EurekaClientService>(sp => sp.GetRequiredService<EurekaClientService>());

var app = builder.Build();

// Activation Swagger uniquement en environnement de developpement
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Research Management API V1");
        c.RoutePrefix = string.Empty; // Swagger UI at root
    });
}

app.UseHttpsRedirection();

// CORS middleware
app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

// Health check endpoint
app.MapHealthChecks("/health");

app.Run();
