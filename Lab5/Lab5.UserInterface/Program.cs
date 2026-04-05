using Itmo.ObjectOrientedProgramming.Lab5.Core.Configuration;
using Itmo.ObjectOrientedProgramming.Lab5.Core.Extensions;
using Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.Extensions;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.Configure<AtmOptions>(
    builder.Configuration.GetSection("Atm"));

builder.Services.AddCore();
builder.Services.AddInfrastructure();

WebApplication app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
