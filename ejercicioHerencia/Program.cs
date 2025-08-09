using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicioHerencia
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Probando el avion");

            Avion miAvion = new Avion();

            miAvion.ArrancarMotor("tracatratracatra");

            miAvion.Despegar();
            miAvion.Conducir();
            miAvion.Aterrizar();
            miAvion.PararMotor("ploooof");

            Console.WriteLine();
            Console.WriteLine("Probando Coche");
            Coche miCoche = new Coche();
            miCoche.ArrancarMotor("grrrrum grrrrumm");
            miCoche.Acelerar();
            miCoche.Conducir();
            miCoche.Frenar();
            miCoche.PararMotor("BLLLUUUUFFF");

            Console.WriteLine();
            Console.WriteLine("Polimorfismo en accion");

            Vehiculo miVehiculo = miCoche;
            miVehiculo.Conducir();

            miVehiculo = miAvion;
            miVehiculo.Conducir();
        }
    }
}
