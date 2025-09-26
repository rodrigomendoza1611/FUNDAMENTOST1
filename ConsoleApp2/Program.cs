using System;

namespace fundamentosT1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Elaborar un algoritmo que sume los pares
            // comprendidos entre 100 y 200 sin considerar
            // el rango de números comprendidos entre 150 y 176

            int suma = 0;
            Console.WriteLine("Suma de números pares entre 100 y 200");
            Console.WriteLine("Excluyendo los números entre 150 y 176");
            Console.WriteLine("--------------------------------------");

            for (int numero = 100; numero <= 200; numero++)
            {
                if (numero % 2 == 0 && (numero < 150 || numero > 176))
                {
                    suma += numero;
                    Console.WriteLine($"Número par incluido: {numero}");
                }
                else if (numero % 2 == 0)
                {
                    Console.WriteLine($"Número par excluido: {numero}");
                }
            }

            Console.WriteLine("=====================================");
            Console.WriteLine($"La suma total es: {suma}");
            Console.ReadKey();
        }
    }
}

