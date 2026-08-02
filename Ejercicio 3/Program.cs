using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_3
{
    class Persona
    {
        private string nombre;

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        private int edad;

        public int Edad
        {
            get { return edad; }
            set { if (value < 15 || value > 100)
                {
                    Console.WriteLine($"Error... Fuera del limite");
                }
                else
                {
                    edad = value;   
                }
                }
        }

        private int numeroIde;

        public int NumeroIde 
        {
            get { return numeroIde; }
            set { numeroIde = value; }
        }


        public Persona(string nombre, int edad, int numeroIde)
        {
            Nombre = nombre;
            Edad = edad;
            NumeroIde = numeroIde;
        }

        public virtual void MostrarInfo()
        {
            Console.WriteLine($"Nombre: {nombre}");
            Console.WriteLine($"Edad: {edad}");
            Console.WriteLine($"Ide: {numeroIde}"); 
        }
    }

    class Estudiante : Persona
    {
        private int carnet;

        public int Carnet
        {
            get { return carnet; }
            set
            { 
                carnet = value;
            }
        }

        private string carrera;

        public string Carrera
        {
            get { return carrera; }
            set { carrera = value; }
        }

        private double promedio;

        public double Promedio
        {
            get { return promedio; }
            set { if (value < 0 || value > 100)
                {
                    Console.WriteLine($"Error... fuera de rango");
                }
            else
                {
                    promedio = value;
                }
            }
        }


        public Estudiante(string nombre, int edad, int numeroIde, int carnet, string carrera, double promedio) : base(nombre, edad, numeroIde)
        {
            Carrera = carrera;
            Promedio = promedio; 
        }

        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine($"Carrera: {carrera}");
            Console.WriteLine($"Promedio: {promedio}");
        }

    }

    class Docente : Persona
    {
        private int codigo;

        public int Codigo
        {
            get { return codigo; }
            set { codigo = value; }
        }

        private string especialidad;

        public string Especialidad
        {
            get { return especialidad; }
            set { especialidad = value; }
        }

        private int salario;

        public int Salario
        {
            get { return salario; }
            set {
                if(value  < 0)
                {
                    Console.WriteLine($"Error... Dato no valido");
                }else
                {
                    salario = value; 
                }
            }
        }


        public Docente(string nombre, int edad, int numeroIde, int codigo, string especialidad, int salario) : base(nombre, edad, numeroIde)
        {
            Codigo = codigo;
            Especialidad = especialidad;
            Salario = salario;
        }


        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine($"Codigo: {codigo}");
            Console.WriteLine($"Especialidad: {especialidad}");
            Console.WriteLine($"Salario: {salario}");
        }
    }

    class Administrativo : Persona
    {
        private string puesto;

        public string Puesto
        {
            get { return puesto; }
            set { puesto = value; }
        }

        private string departamento;

        public string Departamento
        {
            get { return departamento; }
            set { departamento = value; }
        }

        public Administrativo(string nombre, int edad, int numeroIde, string puesto, string departamento) : base(nombre, edad, numeroIde)
        {
            Puesto = puesto;
            Departamento = departamento;
        }

        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine($"Puesto: {puesto}");
            Console.WriteLine($"Departamento: {departamento}");
        } 
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            int opciones;
            string nombre;
            int edad;
            int numeroIde;
            int carnet;
            string carrera;
            double promedio;
            int codigo;
            string especialidad;
            int salario;
            string puesto;
            string departamento;

            Console.WriteLine($"---BIENVENIDO AL SISTEMA---");
            Console.WriteLine($"Ingrese su nombre");
            nombre = Console.ReadLine();
            do
            {
                Console.WriteLine($"Ingrese su edad");
                if(!int.TryParse(Console.ReadLine(), out edad) || edad < 0)
                {
                    Console.WriteLine($"Dato no valido");
                }else
                {
                    break;
                }
            } while (true);

            do
            {
                Console.WriteLine($"Ingrese su IDE");
                if(!int.TryParse(Console.ReadLine(), out numeroIde))
                {
                    Console.WriteLine($"dato no valido");
                }else
                {
                    break;
                }
            } while (true);
             
            do
            {
                Console.WriteLine($"MENÚ DE OPCIONES");
                Console.WriteLine($"1. Estudiante");
                Console.WriteLine($"2. Docente");
                Console.WriteLine($"3. Administrativo");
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
                            Console.WriteLine($"Estudiante");

                            do
                            {
                                Console.WriteLine($"Ingrese su carnet");
                                if(!int.TryParse(Console.ReadLine(), out carnet))
                                {
                                    Console.WriteLine($"Carnet no valido");
                                }
                                else
                                {
                                    break;
                                }
                            } while (true);

                            Console.WriteLine($"Ingrese su carrera");
                            carrera = Console.ReadLine();

                            do
                            {
                                Console.WriteLine($"Ingrese su promedio");
                                if (!double.TryParse(Console.ReadLine(), out promedio))
                                {
                                    Console.WriteLine($"Promedio no valido");
                                }
                                else
                                {
                                    break;
                                }
                            } while (true);

                            Estudiante estudiante = new Estudiante(nombre,edad, numeroIde, carnet, carrera, promedio);
                            estudiante.MostrarInfo(); 
                            break;

                        case 2:
                            Console.WriteLine($"Docente");
                            Console.WriteLine($"Ingrese su codigo ");
                            codigo = Int32.Parse(Console.ReadLine());
                            Console.WriteLine($"Ingrese su especialidad");
                            especialidad = Console.ReadLine();

                            do
                            {
                                Console.WriteLine($"Ingrese su salario");
                                if(!int.TryParse(Console.ReadLine(), out salario))
                                {
                                    Console.WriteLine($"Salario no valido");
                                }
                                else
                                {
                                    break;
                                }
                            } while (true);

                            Docente docente = new Docente(nombre, edad, numeroIde, codigo, especialidad, salario);
                            docente.MostrarInfo();

                            break;
                        case 3:
                            Console.WriteLine($"Administrativo");
                            Console.WriteLine($"Ingrese su puesto");
                            puesto = Console.ReadLine();
                            Console.WriteLine($"Ingrese su departamnto");
                            departamento = Console.ReadLine();

                            Administrativo admin = new Administrativo(nombre, edad, numeroIde, puesto, departamento);
                            admin.MostrarInfo();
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
