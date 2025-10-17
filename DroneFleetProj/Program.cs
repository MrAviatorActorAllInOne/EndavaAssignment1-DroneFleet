using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DroneFleetProj.Models;
using DroneFleetProj.Exceptions;

internal static class Program
{
    private static readonly DroneFleet Fleet = new DroneFleet();

    public static async Task Main()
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
                    case "c": PreFlightAll(); break;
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
        Console.WriteLine("c) Pre-flight check (polymorphic self-test for all)");
        Console.WriteLine("d) Take off / land a selected drone");
        Console.WriteLine("e) Set waypoint (Δlat, Δlon) for a selected drone");
        Console.WriteLine("f) Capability actions");
        Console.WriteLine("     - SurveyDrone → take photo");
        Console.WriteLine("     - DeliveryDrone → load/unload cargo");
        Console.WriteLine("g) Charge battery of a selected drone");
        Console.WriteLine("h) Exit");
        Console.WriteLine();
    }

    private static void ListDrones()
    {
        if (Fleet.Drones.Count == 0)
        {
            Console.WriteLine("No drones registered yet.");
            return;
        }

        Console.WriteLine("Registered drones:");
        for (int i = 0; i < Fleet.Drones.Count; i++)
        {
            var d = Fleet.Drones[i];
            Console.WriteLine($"{i}) {Describe(d)}");
        }
    }

    private static void AddDrone()
    {
        Console.Write("Enter drone ID: ");
        var id = Console.ReadLine() ?? "";

        Console.Write("Model: ");
        var model = Console.ReadLine() ?? "";

        Console.Write("Type [survey/delivery/racing]: ");
        var type = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

        IDrone drone = type switch
        {
            "survey" => new SurveyDrone(id, model),
            "delivery" => new DeliveryDrone(id, model),
            "racing" => new RacingDrone(id, model),
            _ => throw new ArgumentException("Unknown type. Use survey/delivery/racing.")
        };

        Fleet.RegisterDrone(drone);
        Console.WriteLine("Drone added.");
    }

    private static void PreFlightAll()
    {
        if (Fleet.Drones.Count == 0) { Console.WriteLine("No drones to check."); return; }

        foreach (var d in Fleet.Drones)
        {
            try
            {
                d.PreFlightCheck();
                Console.WriteLine($"✓ {GetId(d)} pre-flight OK");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ {GetId(d)} pre-flight failed: {ex.Message}");
            }
        }
    }

    private static async Task TakeoffOrLand()
    {
        var d = ChooseDroneOrNull();
        if (d is null) return;

        Console.Write("Action [takeoff/land]: ");
        var action = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

        if (action == "takeoff")
            await d.TakeOff();
        else if (action == "land")
            await d.Land();
        else
            Console.WriteLine("Unknown action.");
    }

    private static async Task SetWaypoint()
    {
        var d = ChooseDroneOrNull();
        if (d is null) return;

        double dLat = ReadDouble("Δ Latitude (e.g., 0.001 or -0.001): ");
        double dLon = ReadDouble("Δ Longitude (e.g., 0.001 or -0.001): ");

        await d.Navigate((float)dLat, (float)dLon);
    }

    private static async Task CapabilityActions()
    {
        var d = ChooseDroneOrNull();
        if (d is null) return;

        switch (d)
        {
            case SurveyDrone s:
                s.TakePhoto();
                Console.WriteLine("Photo taken.");
                break;

            case DeliveryDrone del:
                Console.Write("Action [load/unload]: ");
                var a = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                if (a == "load")
                {
                    var w = ReadDouble("Cargo weight (kg): ");
                    Console.Write("Cargo description: ");
                    var desc = Console.ReadLine() ?? "";
                    del.LoadCargo(w, desc);
                }
                else if (a == "unload")
                {
                    del.UnloadCargo();
                }
                else
                {
                    Console.WriteLine("Unknown action.");
                }
                break;

            default:
                Console.WriteLine("This drone type has no special capability.");
                break;
        }

        await Task.CompletedTask;
    }

    private static async Task ChargeSelected()
    {
        var d = ChooseDroneOrNull();
        if (d is null) return;

        await d.ChargeAsync();
    }

    private static IDrone? ChooseDroneOrNull()
    {
        if (Fleet.Drones.Count == 0) { Console.WriteLine("No drones registered."); return null; }

        ListDrones();
        Console.Write("Select drone index: ");
        if (!int.TryParse(Console.ReadLine(), out int idx) || idx < 0 || idx >= Fleet.Drones.Count)
        {
            Console.WriteLine("Invalid index.");
            return null;
        }
        return Fleet.Drones[idx];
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

    private static string Describe(IDrone d)
    {
        string type = d switch
        {
            SurveyDrone => "Survey",
            DeliveryDrone => "Delivery",
            RacingDrone => "Racing",
            _ => d.GetType().Name
        };
        var baseInfo = $"[{type}] {GetId(d)}";
        return baseInfo;
    }

    private static string GetId(IDrone d)
    {
        if (d is DroneBase baseDrone) return baseDrone.Id;
        return d.GetType().Name;
    }
}

