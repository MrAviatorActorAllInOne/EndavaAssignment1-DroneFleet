using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Exceptions
{
    internal class CargoAlreadyLoadedException : Exception
    {
        public CargoAlreadyLoadedException()
           : base("Cannot load new cargo. The drone is already carrying cargo.") { }

        public CargoAlreadyLoadedException(string droneName)
            : base($"Drone '{droneName}' already has cargo loaded. Unload before adding a new one.") { }
    }
}
