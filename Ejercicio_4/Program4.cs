using System;
using System.Linq;

class Ejercicio4
{
    public static void Run(double min = 0, double max = 10, double Aprobado = 6)
    {
        double[] calificaciones = new double[5];
        for (int i = 0; i < calificaciones.Length; i++)
        {
            Console.Write($"Calificación {i + 1} (entre {min} y {max}): ");
            double c = double.Parse(Console.ReadLine() ?? "0");
            if (c < min || c > max)
            {
                Console.WriteLine("Valor no valido, intenta nuevamente.");
                i--; continue;
            }
            calificaciones[i] = c;
        }

        double promedio = calificaciones.Average();
        int aprobados = calificaciones.Count(c => c >= Aprobado);
        double maxC = calificaciones.Max();
        double minC = calificaciones.Min();

        Console.WriteLine($"Promedio: {promedio:F2}");
        Console.WriteLine($"Total Aprobadas: {aprobados}");
        Console.WriteLine($"Máxima Calificación: {maxC} | Mínima Calificación: {minC}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Ejercicio4.Run();
    }
}
