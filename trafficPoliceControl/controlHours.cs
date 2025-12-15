using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace trafficPoliceControl
{
    internal class controlHours
    {
        public controlHours(short hours)
        {
            this.hours = hours;
        }

        public short hours {  get; set; }

        public short controlCount
        {
            get
            {
                return (short)(hours * 4);
            }
        }
    }
}
