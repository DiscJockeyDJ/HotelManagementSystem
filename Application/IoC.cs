using Application.Services;
using Application.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    /// <summary>
    /// Provides extension methods for registering application-level services
    /// into the dependency injection (DI) container.
    /// </summary>
    public static class IoC
    {
        /// <summary>
        /// Registers the application services
        /// into the specified <paramref name="services"/>.
        /// </summary>
        /// <param name="services">The service collection to add the application services to.</param>
        /// <returns>The updated <see cref="IServiceCollection"/> instance, enabling fluent chaining.</returns>
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IBookingService, BookingService>();
            services.AddScoped<IHotelService, HotelService>();
            return services;
        }
    }
}
