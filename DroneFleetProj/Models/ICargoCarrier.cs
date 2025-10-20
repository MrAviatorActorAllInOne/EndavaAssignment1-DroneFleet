using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Models
{
    internal interface ICargoCarrier
    {
        double CurrentLoadWeight { get; }
        double MaxLoadCapacity { get; }

        IReadOnlyList<Cargo> CargoManifest { get; }

        void LoadCargo(double weight, string description);
        void UnloadCargo();
    }
}
