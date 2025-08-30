// See https://aka.ms/new-console-template for more information


int Ancho = 5, Longitud, AreaVaras;
float AreaManzanas;

Console.WriteLine("Ingrese la longitud del rectangulo en varas para calcular su area en manzanas:  ");

Longitud = Convert.ToInt32(Console.ReadLine());

{
    AreaVaras = Ancho * Longitud;

    AreaManzanas = AreaVaras / 1428.8f;
}

Console.WriteLine($"El area total de el rectangulo de 5 varas de ancho y {Longitud} varas de longitud es de {AreaVaras} varas y de {AreaManzanas} en manzanas");