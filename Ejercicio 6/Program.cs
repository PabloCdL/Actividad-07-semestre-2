using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_6
{

    class Trasporte
    {
        private string codigo;

        public string Codigo
        {
            get { return codigo; }
            set { codigo = value; }
        }

        private string conductor;

        public string Conductor
        {
            get { return conductor; }
            set
            {
                conductor = value;
            }
        }

        private int capacidadMaxima;

        public int CapacidadMaxima
        {
            get { return capacidadMaxima; }
            set
            {
                capacidadMaxima = value;
            }
        }

        private int cantidadPasajeros;

        public int CantidadPasajeros
        {
            get { return cantidadPasajeros; }
            set { if (value < 0 || value > cantidadPasajeros)
                {
                    Console.WriteLine($"Dato no valido");
                }
                else
                {
                    cantidadPasajeros = value;
                } }
        }


        public Trasporte(string codigo , string conductor, int capacidadMaxima, int cantidadPasajeros)
        {
            Codigo = codigo;
            Conductor = conductor;
            CapacidadMaxima = capacidadMaxima;
            CantidadPasajeros = cantidadPasajeros;
        }

        public virtual void MostrarInfo()
        {
            Console.WriteLine($"codigo: {codigo}");
            Console.WriteLine($"Conductor: {conductor}");
            Console.WriteLine($"Capacidad maxima : {capacidadMaxima}");
            Console.WriteLine($"Cantidad de pasajeros: {cantidadPasajeros}");
        }
    }

    class Paciente : Persona
    {
        private int numeroExpediente;

        public int NumeroExpediente
        {
            get { return numeroExpediente; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine($"Dato no valido");
                }
                else
                {

                    numeroExpediente = value;

                }
            }
        }

        private string enfermedad;

        public string Enfermedad
        {
            get { return enfermedad; }
            set { enfermedad = value; }
        }

        public Paciente(string nombre, int edad, string dpi, int numeroExpediente, string enfermedad) : base(nombre, edad, dpi)
        {
            NumeroExpediente = numeroExpediente;
            Enfermedad = enfermedad;
        }

        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine($"Numero de expediente : {numeroExpediente}");
            Console.WriteLine($"Enfermedad:  {enfermedad}");
        }

    }

    class Medico : Persona
    {
        private string especialidad;

        public string Especialidad
        {
            get { return especialidad; }
            set { especialidad = value; }
        }

        private int numeroColegiado;

        public int NumeroColegiado
        {
            get { return numeroColegiado; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine($"Dato no valido");
                }
                else
                {
                    numeroColegiado = value;
                }
            }
        }

        public Medico(string nombre, int edad, string dpi, string especialidad, int numeroColegiado) : base(nombre, edad, dpi)
        {
            Especialidad = especialidad;
            NumeroColegiado = numeroColegiado;
        }


        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine($"Especialidad: {especialidad}");
            Console.WriteLine($"Numero de colegiado: {numeroColegiado}");
        }
    }

    class Enfermero : Persona
    {
        private string area;

        public string Area
        {
            get { return area; }
            set { area = value; }
        }

        private string turno;

        public string Turno
        {
            get { return turno; }
            set { turno = value; }
        }

        public Enfermero(string nombre, int edad, string dpi, string area, string turno) : base(nombre, edad, dpi)
        {
            Area = area;
            Turno = turno;

        }

        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine($"Area: {area}");
            Console.WriteLine($"Turno: {turno}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            int opciones;
            string nombre;
            int edad;
            string dpi;
            int numeroexpe;
            string enfermedad;
            string especialidad;
            int numeroColegiado;
            string area;
            string turno;


            Console.WriteLine($"---BIENVENIDO AL SISTEMA---");
            Console.WriteLine($"Ingrese su nombre");
            nombre = Console.ReadLine();
            Console.WriteLine($"Ingrese su Dpi");
            dpi = Console.ReadLine();
            do
            {
                Console.WriteLine($"Ingrese su edad");
                if (!int.TryParse(Console.ReadLine(), out edad) || edad < 0 || edad > 120)
                {
                    Console.WriteLine($"dato no valido");
                }
                else
                {
                    break;
                }
            } while (true);


            do
            {
                Console.WriteLine($"MENÚ DE OPCIONES");
                Console.WriteLine($"1. Paciente");
                Console.WriteLine($"2. Medico");
                Console.WriteLine($"3. Enfermo");
                Console.WriteLine($"4. Salir");

                if (!int.TryParse(Console.ReadLine(), out opciones))
                {
                    Console.WriteLine($"Error... No es un valor numerico");
                }
                else
                {
                    switch (opciones)
                    {
                        case 1:
                            Console.WriteLine($"Paciente");
                            do
                            {
                                Console.WriteLine($"Ingrese el numero de expediente");
                                if (!int.TryParse(Console.ReadLine(), out numeroexpe))
                                {
                                    Console.WriteLine($"Dato no valido");
                                }
                                else
                                {
                                    break;
                                }
                            } while (true);

                            Console.WriteLine($"Ingrese su enfermedad");
                            enfermedad = Console.ReadLine();

                            Paciente paciente = new Paciente(nombre, edad, dpi, numeroexpe, enfermedad);
                            paciente.MostrarInfo();
                            break;

                        case 2:
                            Console.WriteLine($"Medico");
                            Console.WriteLine($"Ingrese su especialidad");
                            especialidad = Console.ReadLine();
                            Console.WriteLine($"Ingrese el numero de colegiado");
                            numeroColegiado = Int32.Parse(Console.ReadLine());

                            Medico medico = new Medico(nombre, edad, dpi, especialidad, numeroColegiado);
                            medico.MostrarInfo();

                            break;
                        case 3:
                            Console.WriteLine($"Enfermero");
                            Console.WriteLine($"Ingrese su area");
                            area = Console.ReadLine();
                            Console.WriteLine($"Ingrese su turno");
                            turno = Console.ReadLine();

                            Enfermero enfermero = new Enfermero(nombre, edad, dpi, area, turno);
                            enfermero.MostrarInfo();
                            break;
                        case 4:
                            Console.WriteLine($"Saliendo...");
                            break;
                        default:
                            Console.WriteLine($"Opcion no valida");
                            break;
                    }
                }
            } while (opciones != 4);
        }
    }

}
