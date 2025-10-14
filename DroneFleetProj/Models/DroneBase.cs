using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DroneFleetProj.Models
{
    internal abstract class DroneBase : IDrone
    {
        protected internal string Id {get; set;}
        protected internal string Model { get; set;}
        protected internal float BatteryPercentage { get; set;}
        protected internal bool IsAirborne { get; set;}
        protected internal Position Position { get; set;}
        public void Charge()
        {
            throw new NotImplementedException();
        }

        public void Land()
        {
            throw new NotImplementedException();
        }

        public virtual void Navigate(float latitude, float longitude)
        {
            throw new NotImplementedException();
        }

        public bool PreFlightCheck()
        {
            throw new NotImplementedException();
        }

        public void TakeOff()
        {
            throw new NotImplementedException();
        }
    }
}
