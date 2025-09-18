// En un banco se procesan datos de las cuentas corrientes de sus clientes. De cada cuenta corriente se conoce: 
// número de cuenta y saldo actual. El ingreso de datos debe finalizar al ingresar un valor negativo en el número de cuenta.
// Se pide confeccionar un programa que lea los datos de las cuentas corrientes e informe:
// a) De cada cuenta: número de cuenta y estado de la cuenta según su saldo, sabiendo que:
// Estado de la cuenta	'Acreedor' si el saldo es >0.
//                  	'Deudor' si el saldo es <0.
//	                    'Nulo' si el saldo es =0.
// b) La suma total de los saldos acreedores.


using System;

namespace banco_do_while
{
    class Program
    {
        static void Main(string[] args)
        {
            int num_cuenta, saldo, suma_total=0;


            do
            {
                Console.Write("Ingrese el numero de cuenta: ");
                num_cuenta = int.Parse(Console.ReadLine());
                Console.Write("Ingrese el saldo actual: ");
                saldo = int.Parse(Console.ReadLine());
                //suma_total = suma_total + saldo;
                if (num_cuenta > 0)
                {
                    Console.WriteLine($"El numero de cuenta ingresado es: {num_cuenta}");
                    if (saldo > 0)
                    {
                        Console.WriteLine("El estado de la cuenta es Acreedor");
                        suma_total = suma_total + saldo;
                    }
                    else if (saldo < 0)
                    {
                        Console.WriteLine("El estado de la cuenta es Deudor");
                    }
                    else
                    {
                        Console.WriteLine("El estado de la cuenta es Nulo");
                    }
                }

            } while (num_cuenta >= 0);

            Console.WriteLine($"El saldo total acreedores es: {suma_total}");
        }
    }
}