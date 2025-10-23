using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2daPracticaParcial.Modelos
{
    public class Estudiante
    {
        public int legajo { get; set; }
        public int cantMaterias { get; set; }
        public string condicion { get; set; }

        public ModeloCarrera carrera { get; set; }

        public double cuotaMensual { get => this.getPrecioCuotaFinal(); }
        public double getPrecioCuotaFinal()
        {
            char inic = this.condicion.ToLower()[0];
            double resultado = 0;
            switch (inic)
            {
                case 'b':
                    resultado = 0;
                    break;
                case 's':
                    if(this.carrera.getPrecioCuota(this.cantMaterias) < 10000)
                    {
                        resultado = this.carrera.getPrecioCuota(this.cantMaterias);
                    }
                    else
                    {
                        resultado = 10000;
                    }
                    break;
                case 'n':
                    resultado = this.carrera.getPrecioCuota(this.cantMaterias);
                    break;
                default:
                    break;
                
            }
            return resultado;    
        }
    }
}
