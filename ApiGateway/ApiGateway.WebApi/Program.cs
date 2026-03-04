using ApiGateway.WebApi.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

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
            ClockSkew = TimeSpan.Zero,       
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(config["Jwt:Key"]!))  
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddMemoryCache();

builder.Services.AddCors(opt =>
    opt.AddPolicy("GatewayCors", policy =>
        policy
            .WithOrigins(config.GetSection("AllowedOrigins").Get<string[]>()
                         ?? ["http://localhost:3000"])
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()));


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
// In builder.Services section:
builder.Services.AddHttpClient("NoSslValidation")
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    });
builder.Services
    .AddReverseProxy()
    .LoadFromConfig(config.GetSection("ReverseProxy"))
    .ConfigureHttpClient((_, handler) =>
    {
        handler.SslOptions.RemoteCertificateValidationCallback = (_, _, _, _) => true;
    });


var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

// ?? Swagger UI with dropdown to switch between services ????????????????
app.UseSwagger();
app.MapGet("/swagger-proxy/core/swagger.json", async (IHttpClientFactory factory) =>
{
    var client = factory.CreateClient("NoSslValidation");
    var json = await client.GetStringAsync($"{config["Downstream:CoreService"]}/swagger/v1/swagger.json");
    // Normalize openapi version for Swagger UI compatibility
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

app.MapReverseProxy();

app.MapGet("/gateway/health", () => Results.Ok(new
{
    Status = "Healthy",
    Service = "API Gateway",
    Timestamp = DateTime.UtcNow
})).AllowAnonymous();

app.Run();