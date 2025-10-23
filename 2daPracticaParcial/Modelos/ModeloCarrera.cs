using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2daPracticaParcial.Modelos
{
    public class ModeloCarrera
    {
        public string nombre {  get; set; }
        public double precioPorMateria {  get; set; }
        public double precioMatricula { get; set; }

        public double getPrecioCuota(int cantMaterias)
        {
            return (this.precioPorMateria * cantMaterias)+this.precioMatricula;
        }

        public override string ToString()
        {
            return $"{this.nombre} (${this.precioMatricula})";
        }
    }
}
