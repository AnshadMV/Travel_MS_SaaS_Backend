using AuthService.WebAPI.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerWithAuth();        
builder.Services.AddApplicationServices();     
builder.Services.AddJwtAuthentication(builder.Configuration);

var app = builder.Build();

app.UseSwaggerIfDev();                         
app.UseHttpsRedirection();
app.UseRouting();
app.UseCustomMiddlewares();                    
app.MapControllers();

app.Run();