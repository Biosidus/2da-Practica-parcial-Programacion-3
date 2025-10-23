using _2daPracticaParcial.Exceptions;
using _2daPracticaParcial.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2daPracticaParcial.Containers
{
    public class EstudiantesContainer
    {
        private List<Estudiante> _listado;
        public EstudiantesContainer()
        {
            _listado = new List<Estudiante>();
        }

        public void cargarEstudiante(Estudiante alumno)
        {
            if(alumno == null)
            {
                string msg = "El estudiante no puede ser nulo";
                ValidacionException ex = new ValidacionException(msg);
                throw ex;
            }

            if (alumno.legajo < 0 && this.existeLegajo(alumno.legajo))
            {
                string msg = "Este legajo ya existe";
                LegajoExistenteException ex = new LegajoExistenteException(alumno.legajo, msg);
                throw ex;
            }

            if (alumno.cantMaterias < 0)
            {
                string msg = "La cantidad de materias no puede ser negativa";
                ValidacionException ex = new ValidacionException(msg);
                throw ex;

            }

            if (alumno.carrera == null)
            {
                string msg = "La carrera no puede ser nula";
                ValidacionException ex = new ValidacionException(msg);
                throw ex;
            }
            char condAComparar = alumno.condicion.ToLower()[0];
            if(condAComparar != 'b' && condAComparar != 's' && condAComparar != 'n')
            {
                string msg = "Debe seleccionar una opcion valida";
                ValidacionException ex = new ValidacionException(msg);
                throw ex;
            }

            _listado.Add(alumno);
        }

        public List<Estudiante> getTodos()
        {
            return new List<Estudiante>(_listado);
        }

        public Estudiante findByLegajo(int legajo)
        {
            if (legajo < 0) return null;
            Estudiante estudianteBuscado = null;
            foreach(Estudiante estu in _listado)
            {
                bool iguales = int.Equals(estu.legajo, legajo);
                if (iguales)
                {
                    estudianteBuscado = estu;
                    break;
                }
            }
            return estudianteBuscado;
        }

        public bool existeLegajo(int legajo)
        {
            return this.findByLegajo(legajo) != null;
        }

        public string getEstudianteMayCuota()
        {
            Estudiante estudianteBuscado = null;
            
            foreach(Estudiante estu in _listado)
            {
                if(estudianteBuscado == null || estudianteBuscado.cuotaMensual < estu.cuotaMensual)
                {
                    estudianteBuscado = estu;
                }
            }
            string resultado = estudianteBuscado.legajo.ToString();
            return resultado;
        }

        public double totalCuotaPagadoPorSubsidiados()
        {
            double total = 0;
            foreach(Estudiante estu in _listado)
            {
                if (estu.condicion.ToLower()[0] == 's')
                {
                    total += estu.cuotaMensual;
                }
            }
            return total;
        }

        public List<Estudiante> getEstudiantes4Materias()
        {
            List<Estudiante> resultado = new List<Estudiante>();

            foreach(Estudiante estu in _listado)
            {
                if(estu.cantMaterias >= 4)
                {
                    resultado.Add(estu);
                }
            }
            return resultado;
        }
    }
}
