using ClinicFlow.Api.Middleware;
using ClinicFlow.Application;
using ClinicFlow.Infrastructure.DependencyInjection;
using ClinicFlow.Infrastructure.Persistence;
using ClinicFlow.Infrastructure.Persistence.Seed;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;

var builder = WebApplication.CreateBuilder(args);

const string PoliticaCorsClient = "ClientPolicy";

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
})
.AddCookie()
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var origensPermitidas = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy(PoliticaCorsClient, policy =>
    {
        if (origensPermitidas.Length > 0)
            policy.WithOrigins(origensPermitidas).AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

// Aplica as migrations pendentes e popula o banco com dados de teste, se necessário (Fase 1).
using (var scope = app.Services.CreateScope())
{
    var contexto = scope.ServiceProvider.GetRequiredService<ClinicFlowDbContext>();
    await ClinicFlowDbSeeder.SeedAsync(contexto);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseCors(PoliticaCorsClient);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
