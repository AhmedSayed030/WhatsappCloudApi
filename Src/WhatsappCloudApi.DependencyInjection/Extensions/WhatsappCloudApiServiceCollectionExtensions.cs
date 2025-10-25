using WhatsappCloudApi.DependencyInjection.Builders;
using WhatsappCloudApi.DependencyInjection.Builders.Contracts;
using WhatsappCloudApi.DependencyInjection.Configurers;
using WhatsappCloudApi.DependencyInjection.Configurers.Contracts;


// ReSharper disable once CheckNamespace
namespace Microsoft.Extensions.DependencyInjection
{
    /// <summary>
    /// Extension methods for configuring and adding WhatsApp Cloud API services to the service collection.
    /// </summary>
    public static class WhatsappCloudApiServiceCollectionExtensions
    {
        /// <summary>
        /// Adds WhatsApp Cloud API services to the specified <see cref="IServiceCollection"/>.
        /// </summary>
        /// <param name="services">The <see cref="IServiceCollection"/> to add the services to.</param>
        /// <returns>An <see cref="IWhatsappCloudApiBuilder"/> that can be used to further configure the WhatsApp Cloud API services.</returns>
        public static IWhatsappCloudApiBuilder AddWhatsappCloudApi(this IServiceCollection services)
        {
            services.AddHttpClient()
                .AddScoped<IWhatsappOptionsConfigurer, WhatsappOptionsConfigurer>()
                .AddTransient<IWhatsappServiceBuilder, WhatsappServiceBuilder>();

            return WhatsappCloudApiBuilder.Create(services);
        }
    }
}