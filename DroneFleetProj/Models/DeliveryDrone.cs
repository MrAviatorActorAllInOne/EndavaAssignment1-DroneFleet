using DroneFleetProj.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DroneFleetProj.Models
{
    public class DeliveryDrone : DroneBase, IDrone
    {
        internal readonly List<Cargo> CargoManifestInternal = new();
        public IReadOnlyList<Cargo> CargoManifest => CargoManifestInternal;

        public double CurrentLoadWeight { get; internal set; }
        public double MaxLoadCapacity { get; }

        public DeliveryDrone(string id, string model, double maxLoadCapacity = 100.0) : base(id, model)
        {
            if (maxLoadCapacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxLoadCapacity), "Max load capacity must be positive.");

            MaxLoadCapacity = maxLoadCapacity;
            CurrentLoadWeight = 0.0;
        }
    }
}
