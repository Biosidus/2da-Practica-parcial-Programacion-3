using _2daPracticaParcial.Containers;
using _2daPracticaParcial.Exceptions;
using _2daPracticaParcial.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2daPracticaParcial
{
    public partial class Form1 : Form
    {
        private EstudiantesContainer _estudiantesContainer;
        public Form1()
        {
            InitializeComponent();
            _estudiantesContainer = new EstudiantesContainer();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                string sLegajo = txtIngresoLegajo.Text;
                int legajo = int.Parse(sLegajo);
                string sCantMaterias = txtIngresoCantMaterias.Text;
                int cantMaterias = int.Parse(sCantMaterias);
                string condicion = txtIngresoCondicion.Text;
                ModeloCarrera carrera = (ModeloCarrera)cmbSeleccionCarrera.SelectedValue;

                Estudiante nuevoEstudiante = new Estudiante
                {
                    legajo = legajo,
                    cantMaterias = cantMaterias,
                    condicion = condicion,
                    carrera = carrera
                };
                _estudiantesContainer.cargarEstudiante(nuevoEstudiante);
                MessageBox.Show("Estudiante Cargado!");
                ActualizarInformes();


            }
            catch (LegajoExistenteException lex)
            {
                MessageBox.Show(lex.Message);
                MessageBox.Show(lex.legajo.ToString());
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void ActualizarInformes()
        {
            dgvTodos.DataSource = _estudiantesContainer.getTodos();
            dgvFiltrada.DataSource = _estudiantesContainer.getEstudiantes4Materias();
            lblEstudianteMayCuota.Text = _estudiantesContainer.getEstudianteMayCuota();
            lblTotalCuotaSubsidiados.Text = _estudiantesContainer.totalCuotaPagadoPorSubsidiados().ToString();
            txtIngresoCantMaterias.Clear();
            txtIngresoCondicion.Clear();
            txtIngresoLegajo.Clear();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            List<ModeloCarrera> carreras = new List<ModeloCarrera>();
            carreras.Add(new ModeloCarrera { nombre = "Informatica", precioMatricula = 10000, precioPorMateria = 400 });
            carreras.Add(new ModeloCarrera { nombre = "Abogacia", precioMatricula = 7000, precioPorMateria = 600 });
            carreras.Add(new ModeloCarrera { nombre = "Enfermeria", precioMatricula = 12000, precioPorMateria = 350 });

            cmbSeleccionCarrera.DataSource = carreras;
        }
    }
}
