using Microsoft.OpenApi.Models;
using Restaurants.API.Middleware;
using Serilog;
using System.Xml.Serialization;

namespace Restaurants.API.Extentions;

public static class WebApplicationBuilderExtentions
{
    public static void AddPresentation(this WebApplicationBuilder builder)
    {
        builder.Services.AddControllers();
        builder.Services.AddAuthentication();
        builder.Services.AddSwaggerGen(c =>
        {
            c.AddSecurityDefinition("bearerAuth", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",

            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference{ Type = ReferenceType.SecurityScheme, Id = "bearerAuth" }
            },
            []
        }
     });
        }
);

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddScoped<ErrorHandlingMiddleware>();
        builder.Services.AddScoped<TimeTrackingMiddleware>();
        builder.Host.UseSerilog((context, config) =>
    config.ReadFrom.Configuration(context.Configuration)
);
    }
}
