using System;
using System.Collections.Generic;
using System.Text;

namespace ManejoInterfaces
{
    public class Pajaro : IVolador
    {

        public string Tipo { get; set; }
        public void Volar()
        {
            Console.WriteLine($"El pájaro {Tipo} está volando con sus alas.");
        }
    }
}
