using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment06.Interfaces
{
    internal interface IBookable
    {
        public bool Booked();

        public bool Canceled();
    }
}
