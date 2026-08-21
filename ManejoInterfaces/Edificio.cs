using System;
using System.Collections.Generic;
using System.Text;

namespace ManejoInterfaces
{
    internal class Edificio : Imantenible
    {
        public string Nombre { get; set; }

        public void EjecutarMantenimiento()
        {
            Console.WriteLine("Pintar fachada");
        }
    }
}
