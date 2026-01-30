using Microsoft.EntityFrameworkCore;
using WebApplication2.EF;
using WebApplication2.Repositories;
using WebApplication2.Middleware;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Recuperation de la chaine de connexion dans appsettings.json
var connectionString = builder.Configuration.GetConnectionString("myconn");

if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("Connection string 'myconn' not found in configuration.");
}

// Enregistrement du DbContext avec la bonne classe
builder.Services.AddDbContext<ApplicationDbContext>(opts =>
    opts.UseSqlServer(connectionString));

// Enregistrement de l'UnitOfWork dans le conteneur d'injection de dependances
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Configuration HTTP Client pour communiquer avec WebApplication1
builder.Services.AddHttpClient<WebApplication2.Services.IChercheurService, WebApplication2.Services.ChercheurService>(client =>
{
    var baseUrl = builder.Configuration["WebApplication1:BaseUrl"] ?? "https://localhost:7001";
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

// Enregistrement des services
builder.Services.AddScoped<WebApplication2.Services.IPublicationService, WebApplication2.Services.PublicationService>();
builder.Services.AddScoped<WebApplication2.Services.IArticleService, WebApplication2.Services.ArticleService>();
builder.Services.AddScoped<WebApplication2.Services.IChapitreService, WebApplication2.Services.ChapitreService>();
builder.Services.AddScoped<WebApplication2.Services.ICommunicationService, WebApplication2.Services.CommunicationService>();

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
        Title = "Publications Microservice API",
        Version = "v1",
        Description = "API pour la gestion des publications (Articles, Chapitres, Communications)"
    });
});

// Health checks
builder.Services.AddHealthChecks();

// Eureka Client Registration
builder.Services.AddHttpClient();
builder.Services.AddSingleton<WebApplication2.Services.EurekaClientService>();
builder.Services.AddHostedService<WebApplication2.Services.EurekaClientService>(sp => sp.GetRequiredService<WebApplication2.Services.EurekaClientService>());

var app = builder.Build();

// Activation Swagger uniquement en environnement de developpement
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Publications API V1");
        c.RoutePrefix = string.Empty; // Swagger UI at root
    });
}

app.UseHttpsRedirection();

// CORS middleware
app.UseCors("AllowAll");

// Global exception handler middleware
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

app.UseAuthorization();

app.MapControllers();

// Health check endpoint
app.MapHealthChecks("/health");

app.Run();
