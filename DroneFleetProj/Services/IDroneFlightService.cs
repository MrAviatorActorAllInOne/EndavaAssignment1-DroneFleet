using DroneFleetProj.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Services
{
    public interface IDroneFlightService
    {
        Task TakeOffAsync(IDrone drone, CancellationToken ct = default);
        Task LandAsync(IDrone drone, CancellationToken ct = default);
    }
}
