using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBancario
{
    public abstract class cuenta
    {
        public int numeroCuenta { get; set; }
        public string nombreTitular { get; set; }

        public double saldo { get; set; }

        public int tipoCuenta { get; set; }

        public virtual void DepositarDinero()
        {
            Console.WriteLine("Ingrese un monto a depositar: ");
            float dineroDeposito = float.Parse(Console.ReadLine());

            
            if(dineroDeposito > 0)
            {
                saldo = saldo + dineroDeposito;
            }
            else
            {
                Console.WriteLine("Ingrese un monto positivo");
                
            }
            
        }
        public virtual void RetirarDinero()
        {
            Console.WriteLine("Ingrese un monto a retirar: ");
            float dineroRetiro = float.Parse(Console.ReadLine());

            if(dineroRetiro<saldo)
            {
                saldo = saldo - dineroRetiro;
            }
            else
            {
                Console.WriteLine("ingrese un monto valido");
            }
        }

        public virtual void MostrarCuenta()
        {
            Console.WriteLine($"Número: {numeroCuenta}");
            Console.WriteLine($"Titular: {nombreTitular}");
            Console.WriteLine($"Tipo: {tipoCuenta}");
            Console.WriteLine($"Saldo: {saldo}");
        }
        
    }
}
