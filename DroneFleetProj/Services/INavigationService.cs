using DroneFleetProj.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Services
{
    public interface INavigationService
    {
        Task NavigateAsync(IDrone drone, double latitude, double longitude, CancellationToken ct = default);
        Task NavigateHorizontallyAsync(IDrone drone, double longitude, CancellationToken ct = default);
        Task NavigateVerticallyAsync(IDrone drone, double latitude, CancellationToken ct = default);
        Task NavigateDiagonallyAsync(IDrone drone, double latitude, double longitude, CancellationToken ct = default);
    }
}
