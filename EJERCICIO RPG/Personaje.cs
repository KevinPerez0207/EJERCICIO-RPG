
using System;

namespace EJERCICIO_RPG
{
    internal class Personaje
    {

        public string Nombre;
        public int Vida;

        public Personaje(string nombre, int vida)
        {
            this.Nombre = nombre;
            this.Vida = vida;
        }

        public bool EstaVivo()
        {
            return Vida > 0;
        }

        public void RecibirDaño(int daño)
        {
            if (EstaVivo())
            {
                Vida -= daño;

                if (Vida < 0)
                {
                    Vida = 0;
                }
            }
        }

        public virtual void Atacar(Personaje objetivo)
        {
            Console.WriteLine("Ataque básico.");
        }
    }

        
    
}
