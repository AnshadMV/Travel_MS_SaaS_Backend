using CoreService.Infrastructure.BackgroundJobs;
using CoreService.WebAPI.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerWithAuth();        
builder.Services.AddApplicationServices(builder.Configuration);     
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddHostedService<SubscriptionRenewalJob>();

var app = builder.Build();
app.UseSwaggerIfDev();                         
app.UseHttpsRedirection();
app.UseRouting();
app.UseCustomMiddlewares();                    
app.MapControllers();

app.Run();