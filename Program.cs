using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Circulo circulo = new Circulo(5);
        Rectangulo rectangulo = new Rectangulo(4, 6);

        List<Forma> formas = new List<Forma>();
        formas.Add(circulo);
        formas.Add(rectangulo);

        foreach (Forma forma in formas)
        {
            Console.WriteLine("Forma: {forma.Nombre}");
            Console.WriteLine("Área: {forma.CalcularArea()}\n");
        }

        Console.ReadLine();
    }
}
