using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using DroneFleetProj;
using DroneFleetProj.Models;
using DroneFleetProj.Services;
using DroneFleetProj.Exceptions;

namespace DroneFleetProj.App
{
    public sealed class DroneFleetConsole
    {
        private readonly DroneFleet _fleet;

        private readonly IDronePreflightService _preflight;
        private readonly IDroneFlightService _flight;
        private readonly IDronePowerService _power;
        private readonly INavigationService _nav;
        private readonly IPhotoCaptureService _photo;
        private readonly ICargoService _cargo;
        private readonly IDroneFactory _factory;
        private readonly ICapabilityResolver _caps;

        public DroneFleetConsole(
            DroneFleet fleet,
            IDronePreflightService preflight,
            IDroneFlightService flight,
            IDronePowerService power,
            INavigationService nav,
            IPhotoCaptureService photo,
            ICargoService cargo,
            IDroneFactory factory,
            ICapabilityResolver caps)
        {
            _fleet = fleet;
            _preflight = preflight;
            _flight = flight;
            _power = power;
            _nav = nav;
            _photo = photo;
            _cargo = cargo;
            _factory = factory;
            _caps = caps;
        }

        public async Task RunAsync()
        {
            Console.WriteLine("=== DroneFleet Console ===");

            bool exit = false;
            while (!exit)
            {
                PrintMenu();
                Console.Write("Select option: ");
                var key = Console.ReadLine()?.Trim().ToLowerInvariant();

                try
                {
                    switch (key)
                    {
                        case "a": ListDrones(); break;
                        case "b": AddDrone(); break;
                        case "c": await PreFlightAll(); break;
                        case "d": await TakeoffOrLand(); break;
                        case "e": await SetWaypoint(); break;
                        case "f": await CapabilityActions(); break;
                        case "g": await ChargeSelected(); break;
                        case "h": exit = true; break;
                        default:
                            Console.WriteLine("Unknown option. Try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ {ex.Message}");
                }

                if (!exit)
                {
                    Console.WriteLine();
                    Console.Write("Press ENTER to continue...");
                    Console.ReadLine();
                    Console.Clear();
                }
            }

            Console.WriteLine("Goodbye!");
        }

        private static void PrintMenu()
        {
            Console.WriteLine();
            Console.WriteLine("Menu:");
            Console.WriteLine("a) List drones");
            Console.WriteLine("b) Add drone (choose type + name)");
            Console.WriteLine("c) Pre-flight check (for all)");
            Console.WriteLine("d) Take off / land a selected drone");
            Console.WriteLine("e) Set waypoint (Δlat, Δlon) for a selected drone");
            Console.WriteLine("f) Capability actions (Photo / Cargo)");
            Console.WriteLine("g) Charge battery of a selected drone");
            Console.WriteLine("h) Exit");
            Console.WriteLine();
        }

        // ========== Menu actions ==========

        private void ListDrones()
        {
            if (_fleet.Drones.Count == 0)
            {
                Console.WriteLine("No drones registered yet.");
                return;
            }

            Console.WriteLine("Registered drones:");
            for (int i = 0; i < _fleet.Drones.Count; i++)
            {
                var d = _fleet.Drones[i];
                Console.WriteLine($"{i}) {Describe(d)}");
            }
        }

        private void AddDrone()
        {
            Console.Write("Enter drone ID: ");
            var id = Console.ReadLine() ?? "";

            Console.Write("Model: ");
            var model = Console.ReadLine() ?? "";

            Console.Write("Type [survey/delivery/racing]: ");
            var typeText = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

            if (!Enum.TryParse<DroneKind>(typeText, ignoreCase: true, out var kind))
            {
                Console.WriteLine("Unknown type. Use survey/delivery/racing.");
                return;
            }

            var args = new DroneCreateArgs { Id = id, Model = model };

            if (kind == DroneKind.Delivery)
            {
                args.MaxLoadCapacity = ReadDouble("Max load capacity (kg) [default 100]: ");
                if (args.MaxLoadCapacity <= 0) args.MaxLoadCapacity = 100;
            }

            var drone = _factory.Create(kind, args);
            _fleet.RegisterDrone(drone);
            Console.WriteLine("Drone added.");
        }

        private async Task PreFlightAll()
        {
            if (_fleet.Drones.Count == 0) { Console.WriteLine("No drones to check."); return; }

            foreach (var d in _fleet.Drones)
            {
                try
                {
                    await _preflight.PreFlightCheckAsync(d);
                    Console.WriteLine($"✓ {GetId(d)} pre-flight OK");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"✗ {GetId(d)} pre-flight failed: {ex.Message}");
                }
            }
        }

        private async Task TakeoffOrLand()
        {
            var d = ChooseDroneOrNull();
            if (d is null) return;

            Console.Write("Action [takeoff/land]: ");
            var action = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

            if (action == "takeoff")
                await _flight.TakeOffAsync(d);
            else if (action == "land")
                await _flight.LandAsync(d);
            else
                Console.WriteLine("Unknown action.");
        }

        private async Task SetWaypoint()
        {
            var d = ChooseDroneOrNull();
            if (d is null) return;

            var navigable = new Adapters.NavigableAdapter(d, _nav);

            double dLat = ReadDouble("Δ Latitude (e.g., 0.001 or -0.001): ");
            double dLon = ReadDouble("Δ Longitude (e.g., 0.001 or -0.001): ");

            await navigable.Navigate((float)dLat, (float)dLon);
        }

        private async Task CapabilityActions()
        {
            var d = ChooseDroneOrNull();
            if (d is null) return;

            var photoCap = _caps.GetPhotoCapture(d);
            if (photoCap is not null)
            {
                Console.Write("Action [take/gallery]: ");
                var a = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

                if (a == "take")
                {
                    photoCap.TakePhoto();
                }
                else if (a == "gallery")
                {
                    Console.Write("Gallery action [summary/between/session]: ");
                    var action = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

                    switch (action)
                    {
                        case "summary":
                            photoCap.GetPhotoGalleryCountsBySession();
                            break;
                        case "between":
                            {
                                var start = ReadDateTimeOffset("Start (ISO-8601): ");
                                var end = ReadDateTimeOffset("End   (ISO-8601): ");
                                photoCap.GetPhotoIdsBetween(start, end);
                                break;
                            }
                        case "session":
                            {
                                var takeoff = ReadDateTimeOffset("Takeoff time (ISO-8601): ");
                                var landing = ReadDateTimeOffset("Landing time (ISO-8601): ");
                                photoCap.GetPhotoCountForSession(takeoff, landing);
                                break;
                            }
                        default:
                            Console.WriteLine("Unknown gallery action.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Unknown action.");
                }
                return;
            }

            var cargoCap = _caps.GetCargoCarrier(d);
            if (cargoCap is not null)
            {
                Console.Write("Action [load/unload]: ");
                var a = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                if (a == "load")
                {
                    var w = ReadDouble("Cargo weight (kg): ");
                    Console.Write("Cargo description: ");
                    var desc = Console.ReadLine() ?? "";
                    cargoCap.LoadCargo(w, desc);
                }
                else if (a == "unload")
                {
                    cargoCap.UnloadCargo();
                }
                else
                {
                    Console.WriteLine("Unknown action.");
                }
                return;
            }

            Console.WriteLine("This drone does not expose a supported capability (Photo/Cargo).");
            await Task.CompletedTask;
        }

        private async Task ChargeSelected()
        {
            var d = ChooseDroneOrNull();
            if (d is null) return;

            await _power.ChargeAsync(d);
        }

        private IDrone? ChooseDroneOrNull()
        {
            if (_fleet.Drones.Count == 0) { Console.WriteLine("No drones registered."); return null; }

            ListDrones();
            Console.Write("Select drone index: ");
            if (!int.TryParse(Console.ReadLine(), out int idx) || idx < 0 || idx >= _fleet.Drones.Count)
            {
                Console.WriteLine("Invalid index.");
                return null;
            }
            return _fleet.Drones[idx];
        }

        private static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (double.TryParse(s, out var val)) return val;
                Console.WriteLine("Not a number, try again.");
            }
        }

        private static DateTimeOffset ReadDateTimeOffset(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (DateTimeOffset.TryParse(s, out var val)) return val;
                Console.WriteLine("Invalid date/time format. Use ISO-8601 (e.g., 2025-01-31T14:05:00Z).");
            }
        }

        private static string Describe(IDrone d)
        {
            var caps = new List<string>();
            if (d is SurveyDrone) caps.Add("Photo");
            if (d is DeliveryDrone) caps.Add("Cargo");
            caps.Add("Nav");

            var capsText = caps.Count > 0 ? $" ({string.Join(", ", caps)})" : "";
            return $"[{d.GetType().Name}] {GetId(d)}{capsText}";
        }

        private static string GetId(IDrone d)
        {
            if (d is DroneBase baseDrone) return baseDrone.Id;
            return d.GetType().Name;
        }
    }
}
