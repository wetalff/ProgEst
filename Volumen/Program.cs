// See https://aka.ms/new-console-template for more information


int Longitud, Ancho, Altura, VolumenTotal;

Console.WriteLine("A continuacion calculare el volumen total de agua recolectada de un tanque solo me tienes que indicar la longitud, la anchura y la altura del mismo");

Console.WriteLine("Ingrese la longitud: ");
Longitud = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Ingrese la anchura: ");
Ancho = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Ingrese la altura: ");
Altura = Convert.ToInt32(Console.ReadLine());

{
    VolumenTotal = Longitud * Ancho * Altura;
}

Console.WriteLine($"El volumen total de agua recolectada del tanque es de {VolumenTotal} metros cubicos");
