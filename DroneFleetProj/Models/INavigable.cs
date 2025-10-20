using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj
{
    internal interface INavigable
    {
        Task Navigate(float latitude, float longitude);
        Task NavigateHorizontallyAsync(double longitude);
        Task NavigateVerticallyAsync(double latitude);
        Task AscendOrDescendAsync(double latitude, double longitude);
    }
}
