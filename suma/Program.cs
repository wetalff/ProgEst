// See https://aka.ms/new-console-template for more information

int i, sumapar = 0, sumaimpar = 0;


for (i = 1; i <= 200; i++)
{
    if (i % 2 == 0)
    {
        sumapar += i;
    }
    else
    {
        sumaimpar += i;
    }
}
    Console.WriteLine($"La suma de pares es : {sumapar}");
    Console.WriteLine($"La suma de impares es : {sumaimpar}");

