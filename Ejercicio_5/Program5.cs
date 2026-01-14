Console.Write("Ingresa un número del 1 al 10 para generar su tabla de multiplicar: ");
try
{
    int n = int.Parse(Console.ReadLine() ?? "1");
    if (n < 1 || n > 10) { Console.WriteLine("Fuera de rango."); return; }
    for (int i = 1; i <= 10; i++)
    {
        Console.WriteLine($"{n} x {i} = {n * i}");
    }
}
catch
{
    Console.WriteLine("Formato de número incorrecto");
}


