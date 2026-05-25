using BibliotecaPrestamos.API.Data;
using BibliotecaPrestamos.API.Middleware;
using BibliotecaPrestamos.API.Repositories;
using BibliotecaPrestamos.API.Services;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var connectionString = "Data Source=biblioteca.db";
builder.Services.AddSingleton(new DatabaseContext(connectionString));

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<ILibroRepository, LibroRepository>();
builder.Services.AddScoped<ISuscriptorRepository, SuscriptorRepository>();
builder.Services.AddScoped<IPrestamoRepository, PrestamoRepository>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ILibrosService, LibrosService>();
builder.Services.AddScoped<ISuscriptoresService, SuscriptoresService>();
builder.Services.AddScoped<IPrestamosService, PrestamosService>();
builder.Services.AddScoped<IInformesService, InformesService>();

var app = builder.Build();

var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger<DatabaseInitializer>();
var initializer = new DatabaseInitializer(connectionString, logger);
initializer.Initialize();

var lifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();
var dbContext = app.Services.GetRequiredService<DatabaseContext>();

lifetime.ApplicationStopping.Register(() =>
{
    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
    try
    {
        dbContext.CloseConnection(cts.Token);
    }
    catch (OperationCanceledException)
    {
        dbContext.ForceClose();
        logger.LogError("Database connection forced closed due to timeout.");
    }
});

app.UseMiddleware<ErrorHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.MapFallbackToFile("index.html");

app.Run();
