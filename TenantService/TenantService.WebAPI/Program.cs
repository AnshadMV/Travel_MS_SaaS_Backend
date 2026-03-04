using TenantService.WebAPI.Extensions;
using TenantService.WebAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

builder.Services.AddControllers();
builder.Services.AddSwaggerWithAuth();
builder.Services.AddApplicationServices(builder.Configuration);

// Add CORS policy
builder.Services.AddCors(opt =>
    opt.AddPolicy("ServiceCors", policy =>
        policy
            .WithOrigins(
                "http://localhost:3000",
                "https://localhost:7144",
                "http://localhost:5000",
                "http://localhost:5001",
                "http://localhost:5002",
                "https://localhost:7050",
                "https://localhost:7068"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()));

var app = builder.Build();

app.UseSwaggerIfDev();                        
app.UseHttpsRedirection();                   
app.UseCors("ServiceCors");                
app.UseMiddleware<GlobalExceptionMiddleware>(); 
app.UseRouting();                           
app.UseMiddleware<GatewayAuthMiddleware>();     
app.UseAuthorization();                        
app.MapControllers();                           

app.Run();
