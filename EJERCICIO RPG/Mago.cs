using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_RPG
{
    internal class Mago : Personaje, ICurable
    {
        public Mago(string nombre) : base(nombre, 100)
        {
        }

        public override void Atacar(Personaje objetivo)
        {
            if (!EstaVivo())
            {
                Console.WriteLine(Nombre + " está muerto y no puede atacar.");
                return;
            }

            objetivo.RecibirDaño(75);

            Console.WriteLine(Nombre + " usa Bola de Fuego contra " + objetivo.Nombre + " Causa 75 de Daño");
                           
        }

        public void Curar(int cantidad)
        {
            Vida += cantidad;
        }
    }
}
