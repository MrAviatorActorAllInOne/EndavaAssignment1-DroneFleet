using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Models
{
    public sealed class DroneCreateArgs
    {
        public string Id { get; init; } = "";
        public string Model { get; init; } = "";
        public double? MaxLoadCapacity { get; set; }
    }
}
