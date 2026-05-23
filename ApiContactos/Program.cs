using ApiContactos.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("ApiKey",
        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Description = "Api Key",
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
            Name = "ApiKey",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Scheme = "ApiKeyScheme"
        });

    var scheme = new Microsoft.OpenApi.Models.OpenApiSecurityScheme()
    {
        Reference = new Microsoft.OpenApi.Models.OpenApiReference
        {
            Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
            Id = "ApiKey"
        },
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
    };

    var requirement = new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        { scheme, new List<string>() }
    };

    options.AddSecurityRequirement(requirement);
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("Permitir",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

app.UseSwagger();

app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseCors("Permitir");

app.UseMiddleware<ApiKeyMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();