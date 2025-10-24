using DroneFleetProj.Models;
using DroneFleetProj.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Adapters
{
    internal class NavigableAdapter : INavigable
    {
        private readonly IDrone _drone;
        private readonly INavigationService _nav;
        public NavigableAdapter(IDrone drone, INavigationService nav) { _drone = drone; _nav = nav; }

        public Task Navigate(float latitude, float longitude)
            => _nav.NavigateAsync(_drone, latitude, longitude);

        public Task NavigateHorizontallyAsync(double longitude)
            => _nav.NavigateHorizontallyAsync(_drone, longitude);

        public Task NavigateVerticallyAsync(double latitude)
            => _nav.NavigateVerticallyAsync(_drone, latitude);

        public Task AscendOrDescendAsync(double latitude, double longitude)
            => _nav.NavigateDiagonallyAsync(_drone, latitude, longitude);
    }
}
