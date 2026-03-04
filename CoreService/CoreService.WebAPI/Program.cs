
using CoreService.Infrastructure.BackgroundJobs;
using CoreService.WebAPI.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerWithAuth();
builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddHostedService<SubscriptionRenewalJob>();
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
app.UseRouting();
app.UseCustomMiddlewares();
app.MapControllers();

app.Run();