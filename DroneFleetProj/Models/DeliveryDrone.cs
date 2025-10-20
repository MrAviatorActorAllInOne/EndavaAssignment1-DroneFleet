using DroneFleetProj.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DroneFleetProj.Models
{
    internal class DeliveryDrone : DroneBase, IDrone, INavigable, ICargoCarrier
    {
        private readonly List<Cargo> cargoManifest = new List<Cargo>();

        public double CurrentLoadWeight { get; private set; }
        public double MaxLoadCapacity { get; }
        public IReadOnlyList<Cargo> CargoManifest => cargoManifest;

        public DeliveryDrone(string id, string model, double maxLoadCapacity = 100.0) : base(id, model)
        {
            if (maxLoadCapacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxLoadCapacity), "Max load capacity must be positive.");

            MaxLoadCapacity = maxLoadCapacity;
            CurrentLoadWeight = 0.0;
        }

        public void LoadCargo(double weight, string description)
        {
            if (weight <= 0)
                throw new ArgumentOutOfRangeException(nameof(weight), "Cargo weight must be positive.");

            if (CurrentLoadWeight + weight > MaxLoadCapacity)
                throw new InvalidOperationException(
                    $"Drone '{Id}' cannot load {weight}kg — capacity exceeded ({CurrentLoadWeight}/{MaxLoadCapacity} kg).");

            var cargoId = Guid.NewGuid();
            var cargo = new Cargo(cargoId, weight, description);
            cargoManifest.Add(cargo);
            CurrentLoadWeight += weight;

            Console.WriteLine($"📦 Cargo loaded onto '{Id}': {cargo}");
            Console.WriteLine($"   → Current load: {CurrentLoadWeight:F2}/{MaxLoadCapacity:F2} kg");
        }

        public void UnloadCargo()
        {
            if (cargoManifest.Count == 0)
                throw new NoCargoLoadedException(Id);

            // LIFO unload: remove last cargo
            var cargo = cargoManifest[^1];
            cargoManifest.RemoveAt(cargoManifest.Count - 1);
            CurrentLoadWeight -= cargo.Weight;

            Console.WriteLine($"📦 Cargo unloaded from '{Id}': {cargo}");
            Console.WriteLine($"   → Remaining load: {CurrentLoadWeight:F2}/{MaxLoadCapacity:F2} kg");
        }

        public async Task Navigate(float latitude, float longitude)
        {
            Console.WriteLine($"{Id} initiating navigation sequence...");

            if (!IsAirborne)
                throw new DroneNotAirborneException(Id);

            if (latitude != 0 && longitude != 0)
            {
                await AscendOrDescendAsync(latitude, longitude);
            }
            else if (latitude != 0)
            {
                await NavigateVerticallyAsync(latitude);
            }
            else if (longitude != 0)
            {
                await NavigateHorizontallyAsync(longitude);
            }
            else
            {
                Console.WriteLine($"{Id} is already at the current coordinates. No navigation needed.");
            }

            Console.WriteLine($"{Id} navigation complete.");
        }

        public async Task NavigateHorizontallyAsync(double longitude)
        {
            Console.WriteLine($"Navigating horizontally by {longitude:F6} degrees...");

            double increment = longitude / NavigationDurationSeconds;

            for (int i = 1; i <= NavigationDurationSeconds; i++)
            {
                await Task.Delay(1000);
                Position = new Position(Position.Latitude, Position.Longitude + increment);
                Console.WriteLine($"[{i}s] Moving horizontally... Current position: ({Position.Latitude:F6}, {Position.Longitude:F6})");
            }

            Console.WriteLine($"Horizontal navigation complete. Final position: ({Position.Latitude:F6}, {Position.Longitude:F6})");
        }

        public async Task NavigateVerticallyAsync(double latitude)
        {
            Console.WriteLine($"Navigating vertically by {latitude:F6} degrees...");

            double increment = latitude / NavigationDurationSeconds;

            for (int i = 1; i <= NavigationDurationSeconds; i++)
            {
                await Task.Delay(1000);
                Position = new Position(Position.Latitude + increment, Position.Longitude);
                Console.WriteLine($"[{i}s] Moving vertically... Current position: ({Position.Latitude:F6}, {Position.Longitude:F6})");
            }

            Console.WriteLine($"Vertical navigation complete. Final position: ({Position.Latitude:F6}, {Position.Longitude:F6})");
        }

        public async Task AscendOrDescendAsync(double latitude, double longitude)
        {
            Console.WriteLine($"Navigating diagonally (lat {latitude:F6}, long {longitude:F6})...");

            double pathLength = Math.Sqrt(latitude * latitude + longitude * longitude);
            double latIncrement = latitude / NavigationDurationSeconds;
            double longIncrement = longitude / NavigationDurationSeconds;

            for (int i = 1; i <= NavigationDurationSeconds; i++)
            {
                await Task.Delay(1000);
                Position = new Position(Position.Latitude + latIncrement, Position.Longitude + longIncrement);
                Console.WriteLine($"[{i}s] Moving diagonally... Current position: ({Position.Latitude:F6}, {Position.Longitude:F6})");
            }

            Console.WriteLine($"Diagonal navigation complete. Traveled {pathLength:F6}° total distance.");
        }
    }
}
