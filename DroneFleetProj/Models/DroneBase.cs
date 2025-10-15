using DroneFleetProj.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DroneFleetProj.Models
{
    internal abstract class DroneBase : IDrone
    {
        protected internal string Id {get; set;}
        protected internal string Model { get; set;}
        protected internal double BatteryPercentage { get; set;}
        protected internal bool IsAirborne { get; set;}
        protected internal Position Position { get; set;}

        protected internal static readonly double MinBatteryThreshold = 10.0;
        protected internal static readonly double MaxBatteryLevel = 100.0;
        protected internal static readonly double ChargingDurationSeconds = 5.0;

        protected internal static readonly double SafeTakeoffOffset = 0.001;
        protected internal static readonly double TakeoffDurationSeconds = 5.0;

        // might be changed later for faster drones
        protected internal static readonly double NavigationDurationSeconds = 5.0;
        public static bool PreFlightCheckStatus { get; private set; } = false;

        protected DroneBase(string id, string model)
        {
            Id = id;
            Model = model;
            BatteryPercentage = 0;
            IsAirborne = false;
            Position = new Position(0, 0);

            PreFlightCheckStatus = false;
        }
        public virtual void PreFlightCheck()
        {
            if (IsAirborne)
                throw new DroneAlreadyAirborneException();

            if (BatteryPercentage < MinBatteryThreshold)
                throw new LowBatteryException();

            PreFlightCheckStatus = true;
            Console.WriteLine($"Pre-flight check successful for {Id}. All systems go.");

        }

        public virtual async Task ChargeAsync()
        {
            if (IsAirborne)
                throw new DroneAirborneChargingException();

            Console.WriteLine($"Charging {Id}...");

            double startLevel = BatteryPercentage;
            double increment = (MaxBatteryLevel - startLevel) / ChargingDurationSeconds;

            for (int i = 1; i <= ChargingDurationSeconds; i++)
            {
                await Task.Delay(1000);
                BatteryPercentage += increment;

                if (BatteryPercentage > MaxBatteryLevel)
                    BatteryPercentage = MaxBatteryLevel;

                Console.WriteLine($"Battery: {BatteryPercentage:F1}%");
            }

            Console.WriteLine($"{Id} fully charged.");
        }

        public virtual async Task TakeOff()
        {
            if (!PreFlightCheckStatus)
                throw new PreFlightCheckNotCompletedException(Id);

            double startLatitude = Position.Latitude;
            double increment = SafeTakeoffOffset / TakeoffDurationSeconds;

            for (int i = 1; i <= TakeoffDurationSeconds; i++)
            {
                await Task.Delay(1000);
                Position = new Position(Position.Latitude + increment, Position.Longitude);
                Console.WriteLine($"[{i}s] Ascending... Current latitude: {Position.Latitude:F6}");
            }
            IsAirborne = true;

            Console.WriteLine($"{Id} is now airborne. Current position: {Position.Latitude:F6}, {Position.Longitude:F6}");
        }

        public virtual async Task Land()
        {
            if (!IsAirborne)
                throw new DroneNotAirborneException(Id);

            Console.WriteLine($"{Id} beginning landing sequence...");

            double durationSeconds = TakeoffDurationSeconds;
            double currentLatitude = Position.Latitude;
            double decrement = currentLatitude / durationSeconds;

            for (int i = 1; i <= durationSeconds; i++)
            {
                await Task.Delay(1000);
                currentLatitude -= decrement;
                if (currentLatitude < 0.0)
                    currentLatitude = 0.0;

                Position = new Position(currentLatitude, Position.Longitude);
                Console.WriteLine($"[{i}s] Descending... Current latitude: {Position.Latitude:F6}");
            }

            IsAirborne = false;
            PreFlightCheckStatus = false;
            Console.WriteLine($"{Id} has successfully landed at coordinates ({Position.Latitude:F6}, {Position.Longitude:F6}).");
        }
        public virtual async Task Navigate(float latitude, float longitude)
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

        protected internal async Task NavigateHorizontallyAsync(double longitude)
        {
            Console.WriteLine($"Navigating horizontally by {longitude:F6} degrees...");

            double start = Position.Longitude;
            double increment = longitude / NavigationDurationSeconds;

            for (int i = 1; i <= NavigationDurationSeconds; i++)
            {
                await Task.Delay(1000);
                Position = new Position(Position.Latitude, Position.Longitude + increment);
                Console.WriteLine($"[{i}s] Moving horizontally... Current position: ({Position.Latitude:F6}, {Position.Longitude:F6})");
            }

            Console.WriteLine($"Horizontal navigation complete. Final position: ({Position.Latitude:F6}, {Position.Longitude:F6})");
        }

        protected internal async Task NavigateVerticallyAsync(double latitude)
        {
            Console.WriteLine($"Navigating vertically by {latitude:F6} degrees...");

            double start = Position.Latitude;
            double increment = latitude / NavigationDurationSeconds;

            for (int i = 1; i <= NavigationDurationSeconds; i++)
            {
                await Task.Delay(1000);
                Position = new Position(Position.Latitude + increment, Position.Longitude);
                Console.WriteLine($"[{i}s] Moving vertically... Current position: ({Position.Latitude:F6}, {Position.Longitude:F6})");
            }

            Console.WriteLine($"Vertical navigation complete. Final position: ({Position.Latitude:F6}, {Position.Longitude:F6})");
        }

        protected internal async Task AscendOrDescendAsync(double latitude, double longitude)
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
