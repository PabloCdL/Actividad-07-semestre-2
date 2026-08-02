using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_1
{
    class Empleado
    {

        public Empleado(string nombre, int edad, int salario) 
        {
            Nombre= nombre;
            Edad = edad;
            Salario = salario;
        }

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
            set
            {
                if (value < 18 || value > 70)
                {
                    Console.WriteLine($"Error...Edad no valida.");
                }
                else
                {
                    edad = value;
                }
            }
        }

        private int salario;

        public int Salario
        {
            get { return salario; }
            set
            {
                if (value < 0 || value < 3000)
                {
                    Console.WriteLine($"Error...Salario no valido");
                }
                else
                {
                    salario = value;
                }
            }
        }

        public void MostrarInfor()
        {
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Edad: {Edad}");
            Console.WriteLine($"Salario: Q.{Salario}");
        }
                
 
         
         
    }
    class Gerente : Empleado
    {
        public Gerente(string nombre, int edad, int salario, string departamento, int bono) : base(nombre, edad, salario) 
        {
            Departamento = departamento;
            Bono = bono;
        } 
        private string departamento;

        public string Departamento
        {
            get { return departamento; }
            set { departamento = value; }
        }

        private int bono;

        public int Bono
        {
            get { return bono; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine($"Error...Bono no valido");
                }
                else
                {
                    bono = value;
                }
            }
        }
        public void MostrarInfoGerente()
        {
            MostrarInfor();
            Console.WriteLine($"Departamento: {Departamento}");
            Console.WriteLine($"Bono: Q.{Bono}");
        }

    }

    class Programador : Empleado
    {

        public Programador(string nombre, int edad, int salario, string lenguaje , int años) : base(nombre, edad, salario)
        {
            Lenguaje = lenguaje;
            Años = años;
        }
        private string lenguaje;

        public string Lenguaje
        {
            get { return lenguaje; }
            set { lenguaje = value; }
        }

        private int años;

        public int Años
        {
            get { return años; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine($"Error...Año no valido");
                }
                else
                {
                    años = value;
                }
            }
        }

        public void MostrarInfoProgramados()
        {
            MostrarInfor();
            Console.WriteLine($"Lenguaje: {Lenguaje}");
            Console.WriteLine($"Años: {Años}");
        }
    }

    class Vendedor : Empleado
    {
        public Vendedor(string nombre, int edad, int salario, int cantidadVentas, int comision) : base(nombre, edad, salario)
        {
            CantidadVentas = cantidadVentas;
            Comision = comision;
        }
        private int cantidadVentas;

        public int CantidadVentas
        {
            get { return cantidadVentas; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine($"Error...Dato no valido");
                }
                else
                {
                    cantidadVentas = value;
                }
            }
        }

        private int comision;

        public int Comision
        {
            get { return comision; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine($"Error...Dato no valido");
                }
                else
                {
                    comision = value;
                }
            }
        }

        public void MostrarInfoVendedor()
        {
            MostrarInfor();
            Console.WriteLine($"Ventas: {CantidadVentas}");
            Console.WriteLine($"Comision: {Comision}");
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
             
            int opciones;
            string nom;
            int edad;
            int salario;
            string departamento;
            int bono;
            string lenguaje;
            int años;
            int ventas;
            int comision;

            Console.WriteLine($"Ingrese su nombre:");
            nom = Console.ReadLine();
            do
            {
                Console.WriteLine($"Ingrese su edad:");
                if(!int.TryParse(Console.ReadLine(), out edad) || edad < 18 || edad > 70)
                { Console.WriteLine($"Error... Edad no valida"); }
                else
                {
                    break;
                }
            } while (true);

            do
            {
                Console.WriteLine($"Ingrese su salario:");
                if (!int.TryParse(Console.ReadLine(), out salario) || salario < 3000 || salario < 0)
                { Console.WriteLine($"Error... Salario no valida"); }
                else
                {
                    break;
                }
            } while (true);

            do
            {
                Console.WriteLine($"MENÚ DE REGISTRO");
                Console.WriteLine($"1. Gerente");
                Console.WriteLine($"2. Programador");
                Console.WriteLine($"3. Vendedor");
                Console.WriteLine($"4. Salir");

                if(!int.TryParse( Console.ReadLine(), out opciones))
                {
                    Console.WriteLine($"Error... Opcion no valida");
                }
                else
                {
                    switch (opciones)
                    {
                        case 1:
                            Console.WriteLine($"Gerente");
                            Console.WriteLine($"Ingrese el departamento");
                            departamento = Console.ReadLine();
                            Console.WriteLine($"Ingrese el bono:");
                            bono = Int32.Parse(Console.ReadLine()); 
                            Gerente gerente = new Gerente(nom, edad, salario,departamento,bono);
                            gerente.MostrarInfoGerente();
                            break;
                        case 2:
                            Console.WriteLine($"Programador");
                            Console.WriteLine($"Ingrese el lenguaje:");
                            lenguaje = Console.ReadLine();
                            Console.WriteLine($"Ingrese los años de experiencia:");
                            años = Int32.Parse (Console.ReadLine());
                            Programador programador = new Programador(nom, edad, salario, lenguaje, años);
                            programador.MostrarInfoProgramados();
                            break;
                        case 3:
                            Console.WriteLine($"Vendedor");
                            Console.WriteLine($"Ingrese la cantidad de ventas: ");
                            ventas = Int32.Parse(Console.ReadLine());
                            Console.WriteLine($"Ingrese la comision");
                            comision = Int32.Parse(Console.ReadLine());
                            Vendedor vendedor = new Vendedor(nom, edad, salario, ventas, comision);
                            vendedor.MostrarInfoVendedor();
                            break;
                        case 4:
                            Console.WriteLine($"Saliendo...");
                            break;
                        default:
                            Console.WriteLine($"Opcion no encontrada...");
                            break;
                    }
                }
            }while (opciones != 4);
        }
    }
}