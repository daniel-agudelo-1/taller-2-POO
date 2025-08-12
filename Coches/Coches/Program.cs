using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coches
{
    public class Motor
    {
        public void Arrancar()
        {
            Console.WriteLine("El motor ha arrancado.");
        }

        public void Apagar()
        {
            Console.WriteLine("El motor se ha apagado.");
        }
    }
    public class Rueda
    {
        public void Inflar()
        {
            Console.WriteLine("La rueda se ha inflado.");
        }

        public void Desinflar()
        {
            Console.WriteLine("La rueda se ha desinflado.");
        }
    }
    public class Ventana
    {
        public void Abrir()
        {
            Console.WriteLine("La ventana está abierta.");
        }

        public void Cerrar()
        {
            Console.WriteLine("La ventana está cerrada.");
        }
    }
    public class Puerta
    {
        private Ventana ventana = new Ventana();

        public void AbrirPuerta()
        {
            Console.WriteLine("La puerta está abierta.");
        }

        public void CerrarPuerta()
        {
            Console.WriteLine("La puerta está cerrada.");
        }

        public Ventana GetVentana()
        {
            return ventana;
        }
    }
     public class Coche
    {
        private Motor motor = new Motor();
        private Rueda[] ruedas = new Rueda[4];
        private Puerta[] puertas = new Puerta[2];

        public Coche()
        {
            for (int i = 0; i < ruedas.Length; i++)
            {
                ruedas[i] = new Rueda();
            }
            for (int i = 0; i < puertas.Length; i++)
            {
                puertas[i] = new Puerta();
            }
        }
        public void ArrancarMotor()
        {
            motor.Arrancar();
        }

        public void ApagarMotor()
        {
            motor.Apagar();
        }

        public void InflarTodasLasRuedas()
        {
            foreach (var rueda in ruedas)
            {
                rueda.Inflar();
            }
        }

        public void DesinflarTodasLasRuedas()
        {
            foreach (var rueda in ruedas)
            {
                rueda.Desinflar();
            }
        }

        public void AbrirTodasLasPuertas()
        {
            foreach (var puerta in puertas)
            {
                puerta.AbrirPuerta();
            }
        }

        public void CerrarTodasLasPuertas()
        {
            foreach (var puerta in puertas)
            {
                puerta.CerrarPuerta();
            }
        }

        public void AbrirTodasLasVentanas()
        {
            foreach (var puerta in puertas)
            {
                puerta.GetVentana().Abrir();
            }
        }

        public void CerrarTodasLasVentanas()
        {
            foreach (var puerta in puertas)
            {
                puerta.GetVentana().Cerrar();
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Coche miCoche = new Coche();

            miCoche.ArrancarMotor();
            miCoche.InflarTodasLasRuedas();
            miCoche.AbrirTodasLasPuertas();
            miCoche.AbrirTodasLasVentanas();

            Console.WriteLine("\n--- Ahora cerramos todo ---\n");

            miCoche.CerrarTodasLasVentanas();
            miCoche.CerrarTodasLasPuertas();
            miCoche.ApagarMotor();
        }
    }
}

