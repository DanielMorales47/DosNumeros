Console.Write("Ingrese el primer número: ");
int numero1 = int.Parse(Console.ReadLine());

Console.Write("Ingrese el segundo número: ");
int numero2 = int.Parse(Console.ReadLine());

int suma = numero1 + numero2;
int multiplicacion = numero1 * numero2;
int division = numero1 / numero2;
int residuo = numero1 % numero2;

Console.WriteLine();
Console.WriteLine("Resultados:");
Console.WriteLine(numero1 + " + " + numero2 + " = " + suma);
Console.WriteLine(numero1 + " * " + numero2 + " = " + multiplicacion);
Console.WriteLine(numero1 + " / " + numero2 + " = " + division);
Console.WriteLine(numero1 + " % " + numero2 + " = " + residuo);

Console.ReadKey();
