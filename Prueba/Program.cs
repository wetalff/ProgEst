// See https://aka.ms/new-console-template for more information
int num;
Console.WriteLine("Programa para saber si un numero es positivo o negativo");
Console.WriteLine("Digita un numero: ");
num = Convert.ToInt32(Console.ReadLine());
if (num > 0)
{
    Console.WriteLine("Numero positivo");

}
else if (num == 0)
{
    Console.WriteLine("El numero es 0");
}
else 
{
    Console.WriteLine("El numero es negativo");
}

