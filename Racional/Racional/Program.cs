using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace NumerosRacionales
{
    public class Racional
    {
        private int numerador;
        private int denominador;

        public Racional()
        {
            numerador = 0;
            denominador = 1;
        }
        public Racional(int num, int den)
        {
            if (den == 0)
                throw new ArgumentException("El denominador debe de ser un número diferente a 0.");



            numerador = num;
            denominador = den;
        }

        public int Numerador
        {
            get { return numerador; }
            set { numerador = value; }
        }
        public int Denominador
        {
            get { return denominador; }
            set
            {
                if (value == 0)
                    throw new ArgumentException("El denominador debe de ser un número diferente a o");
                        denominador = value;

            }
        }
        public void Leer()
        {
            Console.WriteLine("ingrese el Numerador: ");
            numerador = int.Parse(Console.ReadLine());

            Console.WriteLine("ingrese el numero Denominador");
            int den = int.Parse(Console.ReadLine());

            if (den == 0)
                throw new ArgumentException("El denominador no puede ser 0");

            denominador = den;
        }

        public Racional Sumar(Racional otro)
        {
            int nuevoNum = (numerador * otro.denominador) + (otro.numerador * denominador);
            int nuevoDen = denominador * otro.denominador;

            return new Racional(nuevoNum, nuevoDen);
        }

        public Racional Restar(Racional otro)
        {
            int nuevoNum = (numerador * otro.denominador) - (otro.numerador * denominador);
            int nuevoDen = denominador * otro.denominador;

            return new Racional(nuevoNum, nuevoDen);
        }

        public Racional Multiplicar(Racional otro)
        {
            int nuevoNum = numerador * otro.numerador;
            int nuevoDen = denominador * otro.denominador;

            return new Racional(nuevoNum, nuevoDen);
        }
        public Racional Dividir(Racional otro)
        {
            if (otro.numerador == 0)
                throw new ArgumentException("No es posible dividir por 0");

            int nuevoNum = numerador * otro.denominador;
            int nuevoDen = denominador * otro.numerador;

            return new Racional(nuevoNum, nuevoDen);
        }

        public void Mostrar()
        {
            Console.WriteLine($"{numerador} / {denominador}");
        }

    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("FRacción 1: ");
            Racional fraccion1 = new Racional();
            fraccion1.Leer();

            Console.WriteLine("Fraccion 2: ");
            Racional fraccion2 = new Racional();
            fraccion2.Leer();

            Console.WriteLine("\n Suma:");
            fraccion1.Sumar(fraccion2).Mostrar();

            Console.WriteLine("Resta: ");
            fraccion1.Restar(fraccion2).Mostrar();

            Console.WriteLine("Multiplicación: ");
            fraccion1.Multiplicar(fraccion2).Mostrar();

            Console.WriteLine("Division: ");
            fraccion1.Dividir(fraccion2).Mostrar();
        }
    }
}
