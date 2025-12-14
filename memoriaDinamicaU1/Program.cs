using memoriaDinamicaU1;
using System;

class Program
{
    static void Main()
    {
        Console.Write("¿Cuántas personas desea registrar? ");
        int n = int.Parse(Console.ReadLine());

        // Memoria dinámica: creación de objetos en ejecución
        Persona[] personas = new Persona[n];

        for (int i = 0; i < n; i++)
        {
            personas[i] = new Persona(); // reserva dinámica

            Console.Write("Nombre: ");
            personas[i].Nombre = Console.ReadLine();

            Console.Write("Edad: ");
            personas[i].Edad = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("Personas registradas:");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"{personas[i].Nombre} - {personas[i].Edad} años");
        }

        Console.ReadKey();
    }
}
