using DroneFleetProj.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DroneFleetProj.Models
{
    public abstract class DroneBase : IDrone
    {
        protected internal string Id { get; set; }
        protected internal string Model { get; set; }
        protected internal double BatteryPercentage { get; set; }
        protected internal bool IsAirborne { get; set; }
        protected internal Position Position { get; set; }
        protected internal bool PreFlightCheckCompleted { get; set; }

        string IDrone.Id => Id;

        string IDrone.Model => Model;

        double IDrone.BatteryPercentage => BatteryPercentage;

        bool IDrone.IsAirborne => IsAirborne;

        Position IDrone.Position => Position;

        bool IDrone.PreFlightCheckCompleted => PreFlightCheckCompleted;

        protected DroneBase(string id, string model)
        {
            Id = id;
            Model = model;
            BatteryPercentage = 0;
            IsAirborne = false;
            Position = new Position(0, 0);
            PreFlightCheckCompleted = false;
        }
    }
}
