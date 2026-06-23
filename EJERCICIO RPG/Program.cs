using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_RPG
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Guerrero guerrero = new Guerrero("Guerrero");
            Mago mago = new Mago("Mago");
            Sacerdote sacerdote = new Sacerdote("Sacerdote");

            guerrero.Atacar(mago);
            mago.Atacar(guerrero);
            sacerdote.CurarPersonaje(mago, 30);
            guerrero.Atacar(mago);
            guerrero.Atacar(sacerdote);
            sacerdote.Atacar(guerrero);
            guerrero.Atacar(mago);
            mago.Atacar(guerrero);
            sacerdote.CurarPersonaje(sacerdote, 50);

            Console.WriteLine("\n=== VIDA FINAL ===");
            Console.WriteLine("Mago: " + mago.Vida);
            Console.WriteLine("Guerrero: " + guerrero.Vida);
            Console.WriteLine("Sacerdote: " + sacerdote.Vida);
        }
    }
}
