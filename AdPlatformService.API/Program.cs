using AdPlatformService.Core.Interfaces.Repositories;
using AdPlatformService.Core.Interfaces.Services;
using AdPlatformService.Core.Repositories;
using AdPlatformService.Core.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register our services
builder.Services.AddSingleton<IAdRepository, AdRepository>();
builder.Services.AddScoped<IFileParser, FileParser>();
builder.Services.AddScoped<IAdService, AdService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Make the internal Program class visible to the test project
public partial class Program { }