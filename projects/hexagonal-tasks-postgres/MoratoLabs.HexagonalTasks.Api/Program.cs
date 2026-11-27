using Microsoft.EntityFrameworkCore;
using MoratoLabs.HexagonalTasks.Application.Ports;
using MoratoLabs.HexagonalTasks.Application.UseCases;
using MoratoLabs.HexagonalTasks.Infrastructure.Persistence;
using MoratoLabs.HexagonalTasks.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text.Json;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Keycloak", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.OAuth2,
        Flows = new Microsoft.OpenApi.Models.OpenApiOAuthFlows
        {
            AuthorizationCode = new Microsoft.OpenApi.Models.OpenApiOAuthFlow
            {
                AuthorizationUrl = new Uri("http://localhost:8081/realms/hexagonal-tasks/protocol/openid-connect/auth"),
                TokenUrl = new Uri("http://localhost:8081/realms/hexagonal-tasks/protocol/openid-connect/token"),
                Scopes = new Dictionary<string, string>
                {
                    ["openid"] = "Autenticação OpenID"
                }
            }
        }
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Keycloak"
                }
            },

            new[] { "openid" }
        }
    });

});



builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = "http://localhost:8081/realms/hexagonal-tasks";
        options.Audience = "hexagonal-tasks-api";
        options.RequireHttpsMetadata = false;

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = context =>
            {
                var resourceAccess = context.Principal?
                    .FindFirst("resource_access")?.Value;

                if (resourceAccess is not null)
                {
                    using var document = JsonDocument.Parse(resourceAccess);

                    if (document.RootElement.TryGetProperty(
                            "hexagonal-tasks-api", out var apiClient) &&
                        apiClient.TryGetProperty("roles", out var roles))
                    {
                        var identity = context.Principal?.Identity as ClaimsIdentity;

                        if (identity is not null)
                        {
                            foreach (var role in roles.EnumerateArray())
                            {
                                identity.AddClaim(
                                    new Claim(ClaimTypes.Role, role.GetString()!));
                            }
                        }
                    }
                }

                return Task.CompletedTask;
            }
        };

    });

//builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();

builder.Services.AddDbContext<TasksDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("TasksDatabase")));

builder.Services.AddScoped<ITaskRepository, PostgresTaskRepository>();

builder.Services.AddScoped<CreateTask>();
builder.Services.AddScoped<ListTasks>();
builder.Services.AddScoped<CompleteTask>();
builder.Services.AddScoped<DeleteTask>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    //app.UseSwaggerUI();
    app.UseSwaggerUI(options =>
    {
        options.OAuthClientId("hexagonal-tasks-swagger");
        options.OAuthUsePkce();
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
