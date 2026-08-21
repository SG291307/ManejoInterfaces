using System;
using System.Collections.Generic;
using System.Text;

namespace ManejoInterfaces
{
    public class Avion : IVolador, Imantenible
    {
        public string Modelo { get; set; }

        public void EjecutarMantenimiento()
        {
            Console.WriteLine("Revisar Motores");
        }

        public void Volar()
        {
            Console.WriteLine($"El avión {Modelo} está volando por la fuerza de su motor.");
        }
    }
}
