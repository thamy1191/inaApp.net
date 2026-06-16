using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace inaApp.Common.Exception
{
    public class InvalidStockException : System.Exception
    {
        public InvalidStockException()
        {
        }
        public InvalidStockException(string? message) : base(message)
        {
        }
    }
}
