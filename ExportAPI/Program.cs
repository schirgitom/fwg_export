using FWGCentral;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using Service;
using Utilities.Logging;
using Utils;
using Utils.Consul;

var builder = WebApplication.CreateBuilder(args);

Console.WriteLine("Starting App");

// Add services to the container.
builder.Host.UseSerilog();
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "FWG Export API",
        Version = "v1"
    });
});

builder.Services.AddHealthChecks();

builder.Services.AddSingleton<ISettings, ExportSettings>();
builder.Services.AddSingleton<ISettingsHandler, ConsulSettingsHandler>();
builder.Services.AddSingleton<ICentralClient, CentralClient>();
builder.Services.AddSingleton<IPersistenceClient, FWGCentral.PersistenceClient>();
builder.Services.AddTransient<IExportService, ExportService>();

builder.Services.AddHttpContextAccessor();

builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy",
        builder => builder.WithOrigins("*").AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddEndpointsApiExplorer();

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});




builder.Services.AddSwaggerGenNewtonsoftSupport();

var app = builder.Build();


app.MapHealthChecks("/health");

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "FWG Export API V1");
});


// Configure the HTTP request pipeline.
using (var serviceScope = app.Services.CreateScope())
{
    var serviceProvider = serviceScope.ServiceProvider;

    ISettings Settings = serviceProvider.GetRequiredService<ISettings>();
    ISettingsHandler SettingsHandler = serviceProvider.GetRequiredService<ISettingsHandler>();
    await SettingsHandler.Load();

    ExportLogger exportLogger = new ExportLogger(Settings);
    await exportLogger.Init();

}


app.UseAuthorization();

app.MapControllers();

app.UseCors("CorsPolicy");

app.Run();
