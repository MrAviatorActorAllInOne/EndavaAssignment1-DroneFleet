using DroneFleetProj.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Services
{
    internal class DroneFactory : IDroneFactory
    {
        private readonly Dictionary<DroneKind, Func<DroneCreateArgs, IDrone>> _makers;

        public DroneFactory()
        {
            _makers = new()
            {
                [DroneKind.Survey] = a => new SurveyDrone(a.Id, a.Model),
                [DroneKind.Delivery] = a => new DeliveryDrone(a.Id, a.Model, a.MaxLoadCapacity ?? 100.0),
                [DroneKind.Racing] = a => new RacingDrone(a.Id, a.Model)
            };
        }

        public IDrone Create(DroneKind kind, DroneCreateArgs args)
        {
            if (!_makers.TryGetValue(kind, out var make))
                throw new ArgumentOutOfRangeException(nameof(kind), $"No factory for {kind}.");

            if (string.IsNullOrWhiteSpace(args.Id)) throw new ArgumentException("Id required.", nameof(args));
            if (string.IsNullOrWhiteSpace(args.Model)) throw new ArgumentException("Model required.", nameof(args));

            return make(args);
        }
    }
}
