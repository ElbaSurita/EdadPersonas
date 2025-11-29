using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese la edad: ");
        int edad = Convert.ToInt32(Console.ReadLine());

        if (edad < 14)
        {
            Console.WriteLine("Es un niño.");
        }
        else if (edad >= 14 && edad <= 22)
        {
            Console.WriteLine("Es un adolescente.");
        }
        else if (edad >= 23 && edad <= 43)
        {
            Console.WriteLine("Es un joven.");
        }
        else if (edad >= 44 && edad <= 64)
        {
            Console.WriteLine("Es un adulto joven.");
        }
        else
        {
            Console.WriteLine("Es un adulto mayor.");
        }
    }
}
