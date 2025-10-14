using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Models
{
    internal interface IDrone
    {
        void TakeOff();
        void Land();
        void Navigate(float latitude, float longitude);
        void Charge();
        bool PreFlightCheck();

    }
}
