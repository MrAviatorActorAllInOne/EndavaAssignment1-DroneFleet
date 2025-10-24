using DroneFleetProj.Options;
using DroneFleetProj.Services;
using Microsoft.Extensions.DependencyInjection;


namespace DroneFleetProj.Composition
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddDroneServices(
            this IServiceCollection services,
            Action<DroneOperationOptions>? configure = null)
        {
            var opts = new DroneOperationOptions();
            configure?.Invoke(opts);

            services.AddSingleton(opts);
            services.AddSingleton<IDronePreflightService, DronePreflightService>();
            services.AddSingleton<IDronePowerService, DronePowerService>();
            services.AddSingleton<IDroneFlightService, DroneFlightService>();
            services.AddSingleton<ISessionTracker, SurveyDroneSessionTracker>();
            services.AddSingleton<IPhotoCaptureService, PhotoCaptureService>();
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<ICargoService, CargoService>();
            services.AddSingleton<IDroneFactory, DroneFactory>();
            services.AddSingleton<ICapabilityResolver, CapabilityResolver>();
            return services;
        }
    }
}
