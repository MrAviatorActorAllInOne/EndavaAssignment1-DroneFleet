using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Models
{
    internal interface IDrone
    {
        Task TakeOff();
        Task Land();
        Task Navigate(float latitude, float longitude);
        Task ChargeAsync();
        void PreFlightCheck();

    }
}
