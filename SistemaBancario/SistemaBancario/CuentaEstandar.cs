using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBancario
{
    public class CuentaEstandar : cuenta
    {
        public CuentaEstandar(string nombreTitular, int numeroCuenta, double saldoInicial, int tipoCuenta)

        {
            this.nombreTitular = nombreTitular;
            this.numeroCuenta = numeroCuenta;
            this.saldo = saldoInicial;
            this.tipoCuenta = tipoCuenta;

        }

        public override void RetirarDinero()
        {
            Console.WriteLine("Ingrese un monto a retirar: ");
            float dineroRetiro = float.Parse(Console.ReadLine());



            if (dineroRetiro > 0 && dineroRetiro < saldo && dineroRetiro < 50.000)
            {
                saldo = saldo - dineroRetiro - (dineroRetiro * 0.5);
                Console.WriteLine($"Se retiron {dineroRetiro} pesos y te quedan {saldo}");
            }
            else
            {
                Console.WriteLine("ingrese un monto valido");
            }
        }
        public override void DepositarDinero()
        {
            Console.WriteLine("Ingrese un monto a depositar: ");
            float dineroDeposito = float.Parse(Console.ReadLine());


            if (dineroDeposito > 0)
            {
                saldo = saldo + dineroDeposito;
                Console.WriteLine($"Tenes {saldo}");
            }
            else
            {
                Console.WriteLine("Ingrese un monto positivo");

            }

        }
    }
    
}
