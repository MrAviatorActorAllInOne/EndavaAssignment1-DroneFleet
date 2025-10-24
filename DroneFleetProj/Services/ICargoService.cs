using DroneFleetProj.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Services
{
    public interface ICargoService
    {
        Task LoadAsync(DeliveryDrone drone, double weight, string description, CancellationToken ct = default);
        Task<Cargo> UnloadOneAsync(DeliveryDrone drone, CancellationToken ct = default);
    }
}
