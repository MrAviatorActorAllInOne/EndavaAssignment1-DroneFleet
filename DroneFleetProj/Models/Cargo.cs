using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Models
{
    internal class Cargo
    {
        public Guid CargoId { get; private set; }
        public double Weight { get; private set; }
        public string Description { get; private set; }

        public Cargo(Guid id, double weight, string description)
        {
            CargoId = id;
            Weight = weight;
            Description = description;
        }

        public override string ToString()
        {
            return $"Cargo ID: {CargoId}, Weight: {Weight}kg, Description: {Description}";
        }
    }
}
