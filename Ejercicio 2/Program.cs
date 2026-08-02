using Microsoft.Win32;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Ejercicio_2
{
    class Vehiculo
    {
        private string placa;

        public string Placa
        {
            get { return placa; }
            set { placa = value; }
        }

        private string marca;

        public string Marca
        {
            get { return marca; }
            set { marca = value; }
        }

        private string modelo;

        public string Modelo
        {
            get { return modelo; }
            set { modelo = value; }
        }

        private int velocidad;

        public int Velocidad
        {
            get { return velocidad; }
            set
            {
                if (value < 0 || value > 200)
                {
                    Console.WriteLine($"Error...Velovidad no valida");
                }
                else
                {
                    velocidad = value;
                }
            }
        }

        public Vehiculo(string placa, string marca, string modelo, int velocidad)
        {
            Placa = placa;
            Marca = marca;
            Modelo = modelo;
            Velocidad = velocidad;
        }

        public virtual void MostrarInfo()
        {
            Console.WriteLine($"Placa: {placa}");
            Console.WriteLine($"Marca: {marca}");
            Console.WriteLine($"Modelo: {modelo}");
            Console.WriteLine($"Velocidad: {velocidad}");
        }
    }

    class Automovil : Vehiculo
    {
        private int cantidadPuertas;

        public int CantidadPuertas
        {
            get { return cantidadPuertas; }
            set
            {
                if (value < 0 || value > 6)
                {
                    Console.WriteLine($"Error... dato no valido");
                }
                else
                {
                    cantidadPuertas = value;
                }
            }
        }

        private string tipoCombustible;

        public string TipoCombustible
        {
            get { return tipoCombustible; }
            set { tipoCombustible = value; }
        }

        public Automovil(string placa, string marca, string modelo, int velocidad, int cantidadPuertas, string tipoCombustible) : base(placa, marca, modelo, velocidad)
        {
            CantidadPuertas = cantidadPuertas;
            TipoCombustible = tipoCombustible;
        }

        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine($"Cantidad de puertas: {cantidadPuertas}");
            Console.WriteLine($"Tipo de combustible: {tipoCombustible}");
        }

    }

    class Motocicleta : Vehiculo
    {
        private int cilindraje;

        public int Cilindraje
        {
            get { return cilindraje; }
            set { cilindraje = value; }
        }

        private string tipoMotocicleta;

        public string TipoMotocicleta
        {
            get { return tipoMotocicleta; }
            set { tipoMotocicleta = value; }
        }

        public Motocicleta(string placa, string marca, string modelo, int velocidad, int cilindraje, string tipoMotocicleta) : base(placa, marca, modelo, velocidad)
        {
            Cilindraje = cilindraje;
            TipoMotocicleta = tipoMotocicleta;
        }


        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine($"Cilindraje: {cilindraje}");
            Console.WriteLine($"Tipo de motoccicleta: {tipoMotocicleta}");
        }
    }

    class Camion : Vehiculo
    {
        private int capacidadCarga;

        public int CapacidadCarga
        {
            get { return capacidadCarga; }
            set { capacidadCarga = value; }
        }

        private int cantidadEjes;

        public int CantidadEjes
        {
            get { return cantidadEjes; }
            set { cantidadEjes = value; }
        }

        public Camion(string placa, string marca, string modelo, int velocidad, int capacidadCarga, int catidadEjes) : base(placa, marca, modelo, velocidad)
        {
            CapacidadCarga = capacidadCarga;
            cantidadEjes = catidadEjes;
        }

        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine($"Capacidad de carga: {CapacidadCarga}");
            Console.WriteLine($"Cantidad de ejes: {CantidadEjes}");
        }


    }

    internal class Program
    {
        static void Main(string[] args)
        {
            string placa;
            string marca;
            string modelo;
            int velocidad;
            int opciones;
            int cantidadPuertas;
            string tipoCombustible;
            int cilindraje;
            string tipoMotocicleta;
            int capacidadCarga;
            int cantidadEjes;

            Console.WriteLine($"---BIENVENIDO AL SISTEMA---");
            Console.WriteLine($"Ingrese la placa del vehiculo");
            placa = Console.ReadLine();
            Console.WriteLine($"Ingrese la marca del vehiculo");
            marca = Console.ReadLine();
            Console.WriteLine($"Ingrese el modelo del vehiculo");
            modelo = Console.ReadLine();

            do
            {
                Console.WriteLine($"Ingrese la velocidad del vehiculo");
                if (!int.TryParse(Console.ReadLine(), out velocidad) || velocidad < 0 || velocidad > 200)
                {
                    Console.WriteLine($"Error... Dato no valido");
                }
                else
                {
                    break;
                }
            } while (true);

            do
            {
                Console.WriteLine($"MENÚ DE OPCIONES");
                Console.WriteLine($"1. Automovil");
                Console.WriteLine($"2. Motocicleta");
                Console.WriteLine($"3. Camion");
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
                            Console.WriteLine($"Automovil");

                            do
                            {
                                Console.WriteLine($"Ingrese la cantidad de puertas: ");
                                if (!int.TryParse(Console.ReadLine(), out cantidadPuertas) || cantidadPuertas < 0 || cantidadPuertas > 6)
                                {
                                    Console.WriteLine($"Error valor no numerico");
                                }
                                else
                                {
                                    break;
                                }
                            } while (true);

                            Console.WriteLine($"Ingrese el tipo de combustible");
                            tipoCombustible = Console.ReadLine();
                            Automovil auto = new Automovil(placa, marca, modelo, velocidad, cantidadPuertas, tipoCombustible);
                            auto.MostrarInfo();
                            break;
                        case 2:
                            Console.WriteLine($"Motocicleta");
                            do
                            {
                                Console.WriteLine($"Ingrese el cilindraje");
                                if (!int.TryParse(Console.ReadLine(), out cilindraje) || cilindraje < 0)
                                {
                                    Console.WriteLine($"Error... dato no valido");
                                }
                                else
                                {
                                    break;
                                }
                            } while (true);

                            Console.WriteLine($"Ingrese el tipo de motocicleta");
                            tipoMotocicleta = Console.ReadLine();

                            Motocicleta moto = new Motocicleta(placa, marca, modelo, velocidad, cilindraje, tipoMotocicleta);
                            moto.MostrarInfo();
                            break;
                        case 3:
                            Console.WriteLine($"Camion");
                            do
                            {
                                Console.WriteLine($"Ingrese la capacidad de carga");
                                if (!int.TryParse(Console.ReadLine(), out capacidadCarga) || capacidadCarga < 0)
                                {
                                    Console.WriteLine($"Error... dato no valido");
                                }
                                else
                                {
                                    break;
                                }
                            } while (true);

                            do
                            {
                                Console.WriteLine($"Ingrese la cantidad de ejes");
                                if (!int.TryParse(Console.ReadLine(), out cantidadEjes) || cantidadEjes < 0)
                                {
                                    Console.WriteLine($"Error... dato no valido");
                                }
                                else
                                { break; }
                            } while (true);

                            Camion camion = new Camion(placa, marca, modelo, velocidad, cantidadEjes, cantidadEjes);
                            camion.MostrarInfo();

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
