using DroneFleetProj.Models;

namespace DroneFleetProj.Services
{
    public interface IDronePreflightService
    {
        Task PreFlightCheckAsync(IDrone drone, CancellationToken ct = default);
    }
}
