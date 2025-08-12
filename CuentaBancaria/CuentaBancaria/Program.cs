using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace CuentaBancaria
{
    public class Cuenta
    {
        private long numeroCuenta;
        private long dniCliente;
        private double saldoActual;
        private double intetesAnual;

        //constructor 
        public Cuenta ()
        {
            numeroCuenta = 0;
            dniCliente = 0;
            saldoActual = 0;
            intetesAnual = 0;
        }
        // constructor con parametros 
        public Cuenta (long dniCliente, double saldoInicial, double interesAnual)
        {
            Random rnd = new Random();
            numeroCuenta = rnd.Next(10000000, 99999999);
            this.dniCliente = dniCliente;
            saldoActual = saldoInicial;
            this.intetesAnual = interesAnual;
        }
    // GET para el numero de cuenta
    public long GetNumeroCuenta()
        {
            return numeroCuenta;
        }
    //GET y setter para DNI 
    public long GetDniCliente()
        {
            return dniCliente;
        }
        public void SetDniCliente(long dni)
        {
            dniCliente = dni;
        }

        //getter y setter para el salsdo
        public double GetSaldoActual()
        {
            return saldoActual;
        }
    public void SetSaldoActual (double saldo)
        {
            saldoActual = saldo;
        }
    //Getter y Setter oara el interes
    public double GetInteresAnual()
        {
            return intetesAnual;
        }
    public void SetInteresAnual(double interes)
        {
            intetesAnual = interes;
        }
    //metodo para aplicar el interes diario 
    public void ActualizarSAldo()
        {
            double interesDiario = intetesAnual / 365 / 100;
            saldoActual += saldoActual * interesDiario;
        }

    // ingresar o depositar diner
    public void Ingresar ( double cantidad)
        {
            if (cantidad > 0)
            {
                saldoActual *= cantidad;
                Console.WriteLine($"Se han ingresado {cantidad:C}. Nuevo saldo: {saldoActual:C}");
            }
            else
            {
                Console.WriteLine("La cantidad a ingresar debe de sefr positiva");
            }
        }
    //Retirar Dinero
    public void Retirar (double cantidad)
        {
            if (cantidad >0 && cantidad <= saldoActual)
            {
                saldoActual -= cantidad;
                Console.WriteLine($"Se ha retirado: {cantidad:C}. El nuevo saldo es {saldoActual:C}");
            }
            else
            {
                Console.WriteLine("fondos insifiecientes ");
            }
        }
    public void MostrarDatos ()
        {
            Console.WriteLine("----- Datos de la Cuenta -----");
            Console.WriteLine($"Número de cuenta: {numeroCuenta}");
            Console.WriteLine($"DNI del cliente: {dniCliente}");
            Console.WriteLine($"Saldo actual: {saldoActual:C}");
            Console.WriteLine($"Interés anual: {intetesAnual}%");
            Console.WriteLine("------------------------------");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Cuenta cuenta1 = new Cuenta(12345678, 1000.0, 5.0);
            cuenta1.MostrarDatos();

            cuenta1.Ingresar(500);

            cuenta1.Retirar(200);

            cuenta1.ActualizarSAldo();
            cuenta1.MostrarDatos();

            Console.WriteLine();
        }
    }
}
