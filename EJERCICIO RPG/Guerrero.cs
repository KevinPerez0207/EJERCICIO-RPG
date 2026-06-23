using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_RPG
{
    internal class Guerrero : Personaje, ICurable
    {
        public Guerrero(string nombre) : base(nombre, 200)
        {
        }

        public override void Atacar(Personaje objetivo)
        {
            if (!EstaVivo())
            {
                Console.WriteLine(Nombre + " está muerto y no puede atacar.");
                return;
            }

            objetivo.RecibirDaño(50);

            Console.WriteLine(Nombre + " usa Espadazo contra " + objetivo.Nombre + " y causa 50 de daño.");
        }

        public void Curar(int cantidad)
        {
            Vida += cantidad;
        }
    }
}