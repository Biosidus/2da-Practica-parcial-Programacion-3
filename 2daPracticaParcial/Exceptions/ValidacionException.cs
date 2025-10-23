using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2daPracticaParcial.Exceptions
{
    public class ValidacionException : Exception
    {
        public ValidacionException(string msg) : base(msg) { }
    }
}
