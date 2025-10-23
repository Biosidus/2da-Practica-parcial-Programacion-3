using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2daPracticaParcial.Exceptions
{
    public class LegajoExistenteException : Exception
    {
        public LegajoExistenteException(int legajo, string msg) : base(msg)
        {
            this.legajo = legajo;
        }

        public int legajo { get;}
    }
}
