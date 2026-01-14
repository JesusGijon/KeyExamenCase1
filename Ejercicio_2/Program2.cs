Console.Write("Ingresa la edad: ");
try
{
    int edad = int.Parse(Console.ReadLine() ?? "0");

    if (edad < 0 || edad > 120)
    {
        Console.WriteLine("Edad inválida");
    }
    else if (edad < 18)
    {
        Console.WriteLine("Menor de edad");
    }
    else if (edad <= 35)
    {
        Console.WriteLine("Adulto joven");
    }
    else
    {
        Console.WriteLine("Adulto mayor");
    }
}
catch
{
    Console.WriteLine("Formato de Edad inválida");
}
