namespace Programa14;

class Program
{
   static void Main()
    {
        Saludar("Diego");
        SaludarNullable(null);

        Console.WriteLine("Fin ejemplo 12");
    }

    static void Saludar(string nombre)
    {
        Console.WriteLine(nombre);
    }

    static void SaludarNullable(string? nombre)
    {
        Console.WriteLine(nombre ?? "Invitado");
    }

}
