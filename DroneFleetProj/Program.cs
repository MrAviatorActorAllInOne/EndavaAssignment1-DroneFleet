using DroneFleetProj;
using DroneFleetProj.App;
using DroneFleetProj.Composition;
using DroneFleetProj.Exceptions;
using DroneFleetProj.Models;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

internal static class Program
{
    public static async Task Main()
    {
        var services = new ServiceCollection()
            .AddDroneServices()
            .AddSingleton<DroneFleet>()
            .AddSingleton<DroneFleetConsole>()
            .BuildServiceProvider();

        var app = services.GetRequiredService<DroneFleetConsole>();
        await app.RunAsync();
    }
}
