
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_4
{
    class CuentaBancaria
    {
        private int numeroCuenta;

        public int NumeroCuenta
        {
            get { return numeroCuenta; }
            set { numeroCuenta = value; }
        }

        private string propietario;

        public string Propietario
        {
            get { return propietario; }
            set { propietario = value; }
        }

        private double saldo;

        public double Saldo
        {
            get { return saldo; }
            set 
            {
                if(value < 0)
                {
                    Console.WriteLine($"Error... dato negativo");
                }else
                {
                    saldo = value;
                }
            }
        }

        public CuentaBancaria (int numeroCuenta,  string propietario,  double saldo)
        {
            NumeroCuenta = numeroCuenta;
            Propietario = propietario;
            Saldo = saldo;
        }

        public virtual void VerInfo()
        {
            Console.WriteLine($"Numero de cuenta: {numeroCuenta}");
            Console.WriteLine($"Propietario: {propietario}");
            Console.WriteLine($"Saldo es: {saldo}");
        } 


    }


    class CuentaAhorro : CuentaBancaria
    {
        private double porcentajeInteres;

        public double PorcentajeInteres
        {
            get { return porcentajeInteres; }
            set { porcentajeInteres = value; }
        }

        public CuentaAhorro (int numeroCuenta, string propietario, double saldo, double porcentajeInteres) :base(numeroCuenta, propietario, saldo)
        {
            PorcentajeInteres = porcentajeInteres;
        }

        public override void VerInfo()
        {
            base.VerInfo();
            Console.WriteLine($"Porcentaje de interes: {porcentajeInteres}");
        }

    }

    class CuentaMonetaria : CuentaBancaria
    {
        private int limiteRetiro;

        public int LimiteRetiro
        {
            get { return limiteRetiro; }
            set { limiteRetiro = value; }
        }

        public CuentaMonetaria (int numeroCuenta, string propietario, double saldo, int limiteRetiro) :base(numeroCuenta, propietario, saldo)
        {
            LimiteRetiro = limiteRetiro;
        }

        public override void VerInfo()
        {
            base.VerInfo();
            Console.WriteLine($"Limite de retiro es de: {limiteRetiro}");
        }

    }

    class CuentaEmpresarial : CuentaBancaria
    {
        private string nombreEmpresa;

        public string NombreEmpresa
        {
            get { return nombreEmpresa; }
            set { nombreEmpresa = value; }
        }

        private int limiteTransferencia;

        public int LimiteTransferencia
        {
            get { return limiteTransferencia; }
            set { limiteTransferencia = value; ; }
        }

        public CuentaEmpresarial (int numeroCuenta, string propietario, double saldo, string nombreEmpresa, int limiteTransferencia) : base(numeroCuenta, propietario, saldo)
        {
            NombreEmpresa = nombreEmpresa;
            LimiteTransferencia = limiteTransferencia;
        }

        public override void VerInfo()
        {
            base.VerInfo();
            Console.WriteLine($"Nombre de la empresa: {nombreEmpresa}");
            Console.WriteLine($"Limite de transferencia: {limiteTransferencia}");
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int opciones;
            int numeroCuenta;
            string propietario;
            double saldo;
            int porcentajeInteres;
            
            int deposito;
            
            int limiteRetiro = 1000;
            string nombreEmpresa;
            int limiteTransferencia = 1000;

            do
            {  
            Console.WriteLine($"Ingrese su numero de cuenta");
                if(!int.TryParse(Console.ReadLine(), out numeroCuenta))
                {
                    Console.WriteLine($"Valor no valido");
                }else
                {
                    break;
                }
            }while(true);

            Console.WriteLine($"Ingrese el nombre del propietario");
            propietario = Console.ReadLine();

            do
            {
                Console.WriteLine($"Ingrese su saldo");
                if (!double.TryParse(Console.ReadLine(), out saldo) || saldo < 0)
                {
                    Console.WriteLine($"Valor no valido");
                }
                else
                {
                    break;
                }
            } while (true);


            do
            {
                Console.WriteLine($"Que cuenta desea crea:");
                Console.WriteLine($"1. Cuenta de Ahorro");
                Console.WriteLine($"2. Cuenta monetaria");
                Console.WriteLine($"3. Cuenta empresarial");
                Console.WriteLine($"No crear cuenta...");
                
                if(!int.TryParse(Console.ReadLine(), out opciones))
                {
                    Console.WriteLine($"Opcion no numerica");
                }
                else
                {
                    switch (opciones)
                    {
                        case 1:
                            Console.WriteLine($"CUENTA DE AHORRO");
                            
                            do
                            {
                                Console.WriteLine($"Ingrese el porcentaje de interes");
                                if(!int.TryParse(Console.ReadLine(), out porcentajeInteres) || porcentajeInteres < 0)
                                {
                                    Console.WriteLine($"Error... Dato no valido");
                                }
                                else
                                {
                                    break;
                                }
                            } while (true);

                                       CuentaAhorro cuentaAhorro = new CuentaAhorro(numeroCuenta, propietario, saldo, porcentajeInteres);
                                            Console.WriteLine($"Cuenta de Ahorro");
                                            Console.WriteLine($"Ingrese la cantidad a depositar");
                                            deposito = Int32.Parse(Console.ReadLine());
                                            cuentaAhorro.Saldo += deposito; 
                                            Console.WriteLine($"El porcentaje de interes es de: {cuentaAhorro.PorcentajeInteres}");
                                            Console.WriteLine($"El saldo es de: {cuentaAhorro.Saldo}");
                                            
                                        
                            break;
                        case 2:
                            Console.WriteLine($"CUENTA MONETARIA");
                            CuentaMonetaria cuentamonetaria = new CuentaMonetaria(numeroCuenta, propietario, saldo, limiteRetiro);
                            
                            Console.WriteLine($"Ingrese la cantidad a depositar");
                            deposito = Int32.Parse(Console.ReadLine());
                            cuentamonetaria.Saldo += deposito;
                            Console.WriteLine($"El limite de retiro diario es de: {cuentamonetaria.LimiteRetiro}");
                            Console.WriteLine($"El saldo es de: {cuentamonetaria.Saldo}");

                            break;
                        case 3:
                            Console.WriteLine($"CUENTA EMPRESARIAL");
                            Console.WriteLine($"Ingrese el nombre de la empresa");
                            nombreEmpresa = Console.ReadLine(); 
                            CuentaEmpresarial cuentaEmpresarial = new CuentaEmpresarial(numeroCuenta, propietario, saldo, nombreEmpresa, limiteTransferencia);
                            Console.WriteLine($"Cuenta de Ahorro");
                            Console.WriteLine($"Ingrese la cantidad a depositar");
                            deposito = Int32.Parse(Console.ReadLine());
                            cuentaEmpresarial.Saldo += deposito;
                            Console.WriteLine($"El limite de transferencia de: {cuentaEmpresarial.LimiteTransferencia}");
                            Console.WriteLine($"El saldo es de: {cuentaEmpresarial.Saldo}");
                            break;
                        case 4:
                            Console.WriteLine($"Saliendo");
                            break;
                        default:
                            break;
                    }
                }

            }while (true);

        }
    }
}
