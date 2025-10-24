using DroneFleetProj.Exceptions;
using DroneFleetProj.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Services
{
    internal class CargoService : ICargoService
    {
        public Task LoadAsync(DeliveryDrone d, double weight, string description, CancellationToken ct = default)
        {
            if (weight <= 0)
                throw new ArgumentOutOfRangeException(nameof(weight), "Cargo weight must be positive.");

            if (d.CurrentLoadWeight + weight > d.MaxLoadCapacity)
                throw new InvalidOperationException(
                    $"Drone '{d.Id}' cannot load {weight}kg — capacity exceeded ({d.CurrentLoadWeight}/{d.MaxLoadCapacity} kg).");

            var cargo = new Cargo(Guid.NewGuid(), weight, description);
            d.CargoManifestInternal.Add(cargo);
            d.CurrentLoadWeight += weight;

            Console.WriteLine($"📦 Cargo loaded onto '{d.Id}': {cargo}");
            Console.WriteLine($"   → Current load: {d.CurrentLoadWeight:F2}/{d.MaxLoadCapacity:F2} kg");
            return Task.CompletedTask;
        }

        public Task<Cargo> UnloadOneAsync(DeliveryDrone d, CancellationToken ct = default)
        {
            if (d.CargoManifestInternal.Count == 0)
                throw new NoCargoLoadedException(d.Id);

            var idx = d.CargoManifestInternal.Count - 1; // LIFO
            var cargo = d.CargoManifestInternal[idx];
            d.CargoManifestInternal.RemoveAt(idx);
            d.CurrentLoadWeight -= cargo.Weight;

            Console.WriteLine($"📦 Cargo unloaded from '{d.Id}': {cargo}");
            Console.WriteLine($"   → Remaining load: {d.CurrentLoadWeight:F2}/{d.MaxLoadCapacity:F2} kg");
            return Task.FromResult(cargo);
        }
    }
}
