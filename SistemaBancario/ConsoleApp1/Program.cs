using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaBancario;

namespace ConsoleApp1
{
    public class Program
    {
        static void Main(string[] args)
        {
            List<cuenta> cuentas = new List<cuenta>();

            Console.WriteLine("¡Bienvenido!");
            int opcion = 0;

            while (true)
            {
                Console.WriteLine("\n--- SISTEMA BANCARIO ---");
                Console.WriteLine("1. Crear una cuenta");
                Console.WriteLine("2. Realizar una operación");
                Console.WriteLine("3. Consultar una cuenta");
                Console.WriteLine("4. Mostrar todas las cuentas");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                opcion = int.Parse(Console.ReadLine());
                Console.Clear();

                // Si elige la opción de salida, salir.
                if (opcion == 5)
                {
                    break;
                }

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Elige el tipo de cuenta: 1 / Estandar o 2/ Plus");
                        int tipo = int.Parse(Console.ReadLine());

                        if(tipo == 1 || tipo ==2)
                        {
                            Console.WriteLine("Ingrese un numero de cuenta:");
                            int numeroCta = int.Parse(Console.ReadLine());

                            bool existe = false;

                            foreach (cuenta c in cuentas)
                            {
                                if (c.numeroCuenta == numeroCta)
                                {
                                    existe = true;
                                    break;
                                }
                            }

                            if (existe == true)
                            {
                                Console.WriteLine("error, ya existe una cuenta con este num");
                                break;
                            }

                            Console.WriteLine("Escribe el nombre el titular");
                            string nombreTitular = Console.ReadLine();

                            Console.WriteLine("Cual es el saldo que tienes?");
                            double saldo = double.Parse(Console.ReadLine());

                            if (saldo < 0)
                            {
                                Console.WriteLine("El saldo inicial no puede ser negativo.");
                                break;
                            }

                            if (tipo == 1)
                            {
                                CuentaEstandar ctaEstandar = new CuentaEstandar(nombreTitular, numeroCta, saldo, tipo);
                                cuentas.Add(ctaEstandar);
                            }

                            else if (tipo == 2)
                            {
                                CuentaPlus cuenta = new CuentaPlus(nombreTitular, numeroCta, saldo, tipo);
                                cuentas.Add(cuenta);
                            }


                        }
                        else
                        {
                            Console.WriteLine("Ingrese un numero valido: ");
                                break;
                        }




                        break;
                    case 2:
                        Console.WriteLine("Ingrese el numero de cuenta");
                        int numeroDeCuenta = int.Parse(Console.ReadLine());

                        cuenta cuentaEncontrada = null;

                        foreach (cuenta c in cuentas)
                        {
                            if (c.numeroCuenta == numeroDeCuenta)
                            {
                                cuentaEncontrada = c;
                                break;
                            }
                        }

                        if (cuentaEncontrada == null)
                        {
                            Console.WriteLine("ERROR: La cuenta no existe.");
                            break;
                        }


                        Console.WriteLine("Que operacion desea hacer: 1. Deposito dinero 2. Retiro de dinero");
                        int numOperacion = int.Parse(Console.ReadLine());

                        
                        if(numOperacion == 1 || numOperacion ==2)
                        {
                            if (numOperacion == 1)
                            {
                                cuentaEncontrada.DepositarDinero();
                            }
                            else if (numOperacion == 2)
                            {
                                cuentaEncontrada.RetirarDinero();
                            }
                        }

                        else
                        {
                            Console.WriteLine("ERROR: elije una operacion valida!!");
                            break;
                        }




                        break;
                    case 3:

                        Console.WriteLine("Ingrese numero de cuenta: ");
                        int numeroCuentaMostrar = int.Parse(Console.ReadLine());

                        cuenta cuentaEncontradaMostrar = null;

                        foreach (cuenta c in cuentas)
                        {
                            if (c.numeroCuenta == numeroCuentaMostrar)
                            {
                                cuentaEncontradaMostrar = c;
                                c.MostrarCuenta();
                                break;
                            }
                        }

                        if (cuentaEncontradaMostrar == null)
                        {
                            Console.WriteLine("ERROR: La cuenta no existe.");
                            break;
                        }

                        break;
                    case 4:
                        foreach(cuenta c in cuentas)
                        {
                            c.MostrarCuenta();
                        }


                        break;
                }
            }

            Console.WriteLine("Cierre SISTEMA BANCARIO");
        }

    }
}
