using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Models
{
    internal class DroneFleet
    {
        private List<IDrone> drones;
        public List<IDrone> Drones { get { return drones; } }

        public DroneFleet()
        {
            drones = new List<IDrone>();
        }

        public void RegisterDrone(IDrone _drone)
        {
            drones.Add(_drone);
        }

        public void RegisterMultipleDrones(IDrone _drones)
        {
            drones.AddRange(drones);
        }
    }
}
