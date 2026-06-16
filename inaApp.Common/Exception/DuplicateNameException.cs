using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace inaApp.Common.Exception
{
    public class DuplicateNameException : System.Exception
    {

        public DuplicateNameException()
        {
        }

        public DuplicateNameException(string? message) : base(message)
        {
        }
    }
}
