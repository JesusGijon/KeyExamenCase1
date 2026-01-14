Console.Write("Ingresa el primer número: ");
double a = double.Parse(Console.ReadLine() ?? "0");

Console.Write("Ingresa el segundo número: ");
double b = double.Parse(Console.ReadLine() ?? "0");

double suma = a + b;
double producto = a * b;
double mayor = Math.Max(a, b);

Console.WriteLine($"La Suma es: {suma}, El Producto es: {producto} y el numero Mayor es: {mayor}");