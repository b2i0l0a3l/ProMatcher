using ProMatcher.Application;
using ProMatcher.Infrasturcture.Shared;
using ProMatcher.Middelwares;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddOpenApi();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

}
app.UseHttpsRedirection();
app.UseMiddleware<ExceptionMiddelware>();
app.UseAuthorization();
app.MapControllers();
app.Run();