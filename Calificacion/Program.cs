// See https://aka.ms/new-console-template for more information
int calificacion;
Console.WriteLine("Evaluar la calificación de un estudiante");
Console.WriteLine("Digita tu nota: ");
calificacion = Convert.ToInt32(Console.ReadLine());

if (calificacion >= 70 && calificacion <= 100)
{
    Console.WriteLine("Aprobó");
}
else if (calificacion > 50 && calificacion < 69)
{
    Console.WriteLine("Recuperacion");
}
else if (calificacion < 50 && calificacion >= 0)
{
    Console.WriteLine("Reprobo");
}
else
{
    Console.WriteLine("Valor invalido");
}
