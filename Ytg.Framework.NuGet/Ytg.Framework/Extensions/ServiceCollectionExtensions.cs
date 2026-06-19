using Microsoft.Extensions.DependencyInjection;
using Ytg.Framework.Rules.CheckExists;

namespace Ytg.Framework.Extensions;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddServicesFromMetadata(
            IEnumerable<(Type ServiceType, Type ImplementationType)> types)
        {
            foreach (var t in types)
            {
                services.AddTransient(t.ServiceType, t.ImplementationType);
            }

            return services;
        }

        public IServiceCollection AddFrameworkBusinessRules() =>
            services.AddTransient(typeof(ICheckExistsCommandFactory<,>), typeof(CheckExistsCommandFactory<,>));
    }
}
