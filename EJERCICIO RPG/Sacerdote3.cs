using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_RPG
{
    internal class Sacerdote : Personaje
    {
        public Sacerdote(string nombre) : base(nombre, 150)
        {

        }

        public override void Atacar(Personaje objetivo)
        {
            if (!EstaVivo())
            {
                Console.WriteLine(Nombre + " está muerto y no puede atacar.");
                return;
            }

            objetivo.RecibirDaño(40);

            Console.WriteLine(Nombre + " usa Rayo de Luz contra " + objetivo.Nombre + " y causa 40 daño");                     
        }

        public void CurarPersonaje(Personaje objetivo, int cantidad)
        {
            if (!EstaVivo())
            {
                Console.WriteLine(Nombre + " está muerto y no puede curar.");
                return;
            }

            if (!objetivo.EstaVivo())
            {
                Console.WriteLine(objetivo.Nombre + " está muerto y no puede ser curado.");
                return;
            }

            if (objetivo is ICurable)
            {
                ((ICurable)objetivo).Curar(cantidad);

                Console.WriteLine(Nombre + " cura a " + objetivo.Nombre + " por" + cantidad + " HP");
            
                                 
            }
            else
            {
                Console.WriteLine(objetivo.Nombre + " no puede ser curado.");
            }
        }

    }
}
