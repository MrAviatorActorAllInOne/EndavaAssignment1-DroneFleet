using DroneFleetProj.Models;
using DroneFleetProj.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Adapters
{
    internal class CargoCarrierAdapter : ICargoCarrier
    {
        private readonly DeliveryDrone _drone;
        private readonly ICargoService _svc;

        public CargoCarrierAdapter(DeliveryDrone drone, ICargoService svc) { _drone = drone; _svc = svc; }

        public double CurrentLoadWeight => _drone.CurrentLoadWeight;
        public double MaxLoadCapacity => _drone.MaxLoadCapacity;
        public IReadOnlyList<Cargo> CargoManifest => _drone.CargoManifest;

        public void LoadCargo(double weight, string description) =>
            _svc.LoadAsync(_drone, weight, description).GetAwaiter().GetResult();

        public void UnloadCargo() =>
            _svc.UnloadOneAsync(_drone).GetAwaiter().GetResult();
    }
}
