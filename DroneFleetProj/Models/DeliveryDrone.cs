using DroneFleetProj.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DroneFleetProj.Models
{
    internal class DeliveryDrone : DroneBase, IDrone
    {
        private Cargo? currentCargo;

        public Cargo? CurrentCargo
        {
            get => currentCargo;
            private set => currentCargo = value;
        }

        public DeliveryDrone(string id, string model) : base(id, model)
        {
            currentCargo = null;
        }

        public void LoadCargo(double weight, string description)
        {
            if (currentCargo != null)
                throw new CargoAlreadyLoadedException(Id);

            var cargoId = Guid.NewGuid();
            currentCargo = new Cargo(cargoId, weight, description);

            Console.WriteLine($"Cargo loaded onto drone '{Id}': {currentCargo}");
        }

        public void UnloadCargo()
        {
            if (currentCargo == null)
                throw new NoCargoLoadedException(Id);

            Console.WriteLine($"Cargo unloaded from drone '{Id}': {currentCargo}");
            currentCargo = null;
        }
    }
}
