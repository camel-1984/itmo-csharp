using Itmo.ObjectOrientedProgramming.Lab5.Core.Application.Services;
using Itmo.ObjectOrientedProgramming.Lab5.Core.Ports.Left;
using Microsoft.Extensions.DependencyInjection;

namespace Itmo.ObjectOrientedProgramming.Lab5.Core.Extensions;

public static class CoreExtensions
{
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<ITransactionService, TransactionService>();

        return services;
    }
}