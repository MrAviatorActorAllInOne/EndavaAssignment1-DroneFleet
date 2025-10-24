using DroneFleetProj.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Services
{
    public interface IDronePowerService
    {
        Task ChargeAsync(IDrone drone, CancellationToken ct = default);
    }
}
