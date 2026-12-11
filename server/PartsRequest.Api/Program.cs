using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using PartsRequest.Api.Data;
using PartsRequest.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<PartsDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Parts")));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IPartsRequestService, PartsRequestService>();
builder.Services.AddHealthChecks().AddDbContextCheck<PartsDbContext>();
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? ["http://localhost:4200"])
     .AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors();
app.MapControllers();
app.MapHealthChecks("/health");

if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<PartsDbContext>().Database.EnsureCreatedAsync();
}

app.Run();

public partial class Program;
