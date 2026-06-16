using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace inaApp.Common.Exception
{
    public class InvalidPriceException: System.Exception
    {
        public InvalidPriceException()
        {
        }

        public InvalidPriceException (string? message) : base(message)
        {
        }
    }
}
