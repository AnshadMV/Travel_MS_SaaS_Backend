using ApiGateway.WebApi.Health;
using ApiGateway.WebApi.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json;


var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,           
            ValidateAudience = false,         
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = config["Jwt:Issuer"],            
            ValidAudience = config["Jwt:Audience"],
            ClockSkew = TimeSpan.Zero,       
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(config["Jwt:Key"]!))  
        };
    });
builder.Services.AddAuthorization();
//builder.Services.AddMemoryCache();
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration["Redis:ConnectionString"];
    options.InstanceName = builder.Configuration["Redis:InstanceName"];
});

builder.Services.AddCors(opt =>
    opt.AddPolicy("GatewayCors", policy =>
        policy
            .WithOrigins(config.GetSection("AllowedOrigins").Get<string[]>()
                         ?? ["http://localhost:3000"])
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()));


builder.Services.AddHttpClient("HealthCheck")
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    });

builder.Services.AddHealthChecks()
    .AddCheck<CoreServiceHealthCheck>("CoreService",
        failureStatus: HealthStatus.Unhealthy,
        tags: ["downstream"])
    .AddCheck<TenantServiceHealthCheck>("TenantService",
        failureStatus: HealthStatus.Unhealthy,
        tags: ["downstream"]);


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // Gateway's own endpoints
    c.SwaggerDoc("gateway", new()
    {
        Title = "API Gateway",
        Version = "v1",
        Description = "Gateway health & internal routes"
    });

    // CoreService docs (proxied)
    c.SwaggerDoc("core", new()
    {
        Title = "CoreService — Auth & Platform",
        Version = "v1",
        Description = "Routes: /api/auth · /api/platform · /api/tenant"
    });

    // TenantService docs (proxied)
    c.SwaggerDoc("tenant", new()
    {
        Title = "TenantService — ERP & Operations",
        Version = "v1",
        Description = "Routes: /api/packages · /api/employees · /api/trips · /api/travelers · /api/vendors · /api/finance"
    });
    // ? Tell Swagger UI to send requests through the Gateway
    c.AddServer(new() { Url = "http://localhost:5000", Description = "Via API Gateway" });
    c.AddServer(new() { Url = "https://localhost:7144", Description = "Via API Gateway (HTTPS)" });

    // Bearer auth for all docs
    c.AddSecurityDefinition("Bearer", new()
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Paste your JWT token here"
    });
    c.AddSecurityRequirement(new()
    {
        [new()
        {
            Reference = new()
            {
                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                Id = "Bearer"
            }
        }] = []
    });
});
builder.Services.AddHttpClient("NoSslValidation")
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    });

builder.Services
    .AddReverseProxy()
    .LoadFromConfig(config.GetSection("ReverseProxy"))
    .ConfigureHttpClient((_, handler) =>  //This is only done in development because:downstream services are running locally, use self-signed certificates, In production, I need to use valid, trusted certificates (e.g., from a CA or via tools like Let's Encrypt).

    {
        // method of YARP to customize HTTP client that YARP uses to forward requests to backend (downstream) services.
        // HTTP client will not check whether the SSL/TLS certificate of the downstream service is valid, trusted, or properly signed.
        handler.SslOptions.RemoteCertificateValidationCallback = (_, _, _, _) => true;
    });



builder.Services.AddSingleton<CoreServiceHealthCheck>();
builder.Services.AddSingleton<TenantServiceHealthCheck>();
var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseSwagger();
app.MapGet("/swagger-proxy/core/swagger.json", async (IHttpClientFactory factory) =>
{
    var client = factory.CreateClient("NoSslValidation");
    var json = await client.GetStringAsync($"{config["Downstream:CoreService"]}/swagger/v1/swagger.json");
    json = json.Replace("\"openapi\": \"3.0.4\"", "\"openapi\": \"3.0.1\"");
    return Results.Content(json, "application/json");
}).AllowAnonymous();

app.MapGet("/swagger-proxy/tenant/swagger.json", async (IHttpClientFactory factory) =>
{
    var client = factory.CreateClient("NoSslValidation");

    var json = await client.GetStringAsync($"{config["Downstream:TenantService"]}/swagger/v1/swagger.json");
    return Results.Content(json, "application/json");
}).AllowAnonymous();

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/gateway/swagger.json", "API Gateway");
    c.SwaggerEndpoint("/swagger-proxy/core/swagger.json", "CoreService");
    c.SwaggerEndpoint("/swagger-proxy/tenant/swagger.json", "TenantService");
    c.RoutePrefix = "swagger";
    c.DisplayRequestDuration();
    c.DefaultModelsExpandDepth(-1);
});

app.UseCors("GatewayCors");
app.UseMiddleware<RateLimitingMiddleware>();
app.UseAuthentication();
app.UseMiddleware<JwtForwardingMiddleware>();
app.UseMiddleware<TenantResolutionMiddleware>();
app.UseAuthorization();

app.MapReverseProxy(); //wires YARP into the ASP.NET Core request pipeline as a terminal middleware.

app.MapHealthChecks("/gateway/health", new HealthCheckOptions
{
    AllowCachingResponses = false,
    ResponseWriter = WriteHealthResponse
}).AllowAnonymous();

static async Task WriteHealthResponse(HttpContext context, HealthReport report)
{
    context.Response.ContentType = "application/json";
    context.Response.StatusCode = report.Status == HealthStatus.Healthy ? 200 : 503;

    var result = new
    {
        status = report.Status.ToString(),
        timestamp = DateTime.UtcNow,
        service = "API Gateway",
        totalDuration = report.TotalDuration.TotalMilliseconds + "ms",
        checks = report.Entries.Select(e => new
        {
            name = e.Key,
            status = e.Value.Status.ToString(),
            description = e.Value.Description,
            duration = e.Value.Duration.TotalMilliseconds + "ms",
            error = e.Value.Exception?.Message
        })
    };

    await context.Response.WriteAsync(
        JsonSerializer.Serialize(result, new JsonSerializerOptions
        {
            WriteIndented = true,
            DefaultIgnoreCondition =
                System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        }));
}




app.Run();