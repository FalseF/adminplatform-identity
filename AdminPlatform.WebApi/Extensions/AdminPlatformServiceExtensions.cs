using AdminPlatform.Identity.Infrastructure;
using AdminPlatform.Identity.WebApi.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdminPlatform.Identity.WebApi.Extensions;

public static class AdminPlatformServiceExtensions
{
    public static IServiceCollection AddAdminPlatform(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddInfrastructure(configuration); // db context here;

        services.AddApplicationServices(configuration);
        services.AddJwtAuthentication(configuration);
        services.AddCustomCors();

        return services;
    }
}
