try
{
        int pares = 0;
        while (true)
        {
            Console.Write("Ingresa un entero (0 para terminar): ");
            int n = int.Parse(Console.ReadLine() ?? "0");
            if (n == 0)
                break;
            if (n % 2 == 0)
                pares++;
        }
        Console.WriteLine($"Total de números pares: {pares}");
}
catch
{
    Console.WriteLine("Formato de un entero inválido");
}
