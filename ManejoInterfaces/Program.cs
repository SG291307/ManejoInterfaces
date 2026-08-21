namespace ManejoInterfaces
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Avion a1 = new Avion() { Modelo = "Boeing 747" };
            Pajaro p1 = new Pajaro() {Tipo = "Loro" };
            Edificio e1 = new Edificio() { Nombre = "Edificio 1" };
            MandarAvolar(p1);
            RealizarMantenimiento(a1);
        }

        private static void MandarAvolar(IVolador x)
        {
            x.Volar();
        }

        private static void RealizarMantenimiento(Imantenible x)
        {
            x.EjecutarMantenimiento();
        }

    }
}