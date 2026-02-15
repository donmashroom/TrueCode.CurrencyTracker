using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using TrueCode.CurrencyService.Api.Options;
using TrueCode.CurrencyService.Application;
using TrueCode.CurrencyService.Infrastructure.Extensions;

namespace TrueCode.CurrencyService.Api;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public static IConfiguration Configuration { get; private set; }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();
        services.AddCors();
        services.AddOptions();
        services.AddHttpClient();

        services.Configure<JwtOptions>(
            Configuration.GetSection(nameof(JwtOptions)));
        services.AddInfrastructure(Configuration);
        services.AddApplication();

        services
            .AddAuthentication("Bearer")
            .AddJwtBearer("Bearer", options =>
            {
                var jwtOptions = Configuration
                    .GetSection(nameof(JwtOptions))
                    .Get<JwtOptions>();

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtOptions!.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret))
                };
            });

        services.AddHealthChecks();
        services.AddSwaggerGen(c =>
        {
            c.CustomSchemaIds(type => type.ToString());

            c.SwaggerDoc(
                "v1",
                new OpenApiInfo
                {
                    Version = "v1",
                    Title = Program.ServiceName.Name,
                    Description = $"Api for information by {Program.ServiceName.Name}"
                });

            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        app.UseHealthChecks("/healthchecks");

        app.UseCors(builder => builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader()
        );

        app.UseRouting();

        app.UseAuthentication().UseAuthorization();

        app.UseSwagger();
        app.UseSwaggerUI(
            c => { c.SwaggerEndpoint($"/swagger/v1/swagger.json", $"{Program.ServiceName.Name} v1"); });

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapHealthChecks("/api/healthcheck");
            endpoints.MapControllers();
            endpoints.MapGet("/test", async context => { await context.Response.WriteAsJsonAsync("Test"); });
        });
    }
}