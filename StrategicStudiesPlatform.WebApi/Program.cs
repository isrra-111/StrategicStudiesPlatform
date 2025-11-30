using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using StrategicStudiesPlatform.Application.DependencyInjection;
using StrategicStudiesPlatform.Domain.Interfaces;
using StrategicStudiesPlatform.Infarstructure.DatabaseContext;
using StrategicStudiesPlatform.Infarstructure.DependencyInjection;
using StrategicStudiesPlatform.Infarstructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddScoped<IFileService, FileService>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader()
        );
});


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();

        context.Database.Migrate();

        SeedData.Initialize(context);

    }
    catch (Exception ex)
    {
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseHttpsRedirection();
app.UseCors("AllowAll");


app.UseAuthorization(); 

app.MapControllers();

app.Run();
