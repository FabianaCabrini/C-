using System;
using System.Runtime.ConstrainedExecution;
namespace Numeros
{
    public class Contagem
    {
        public void Executar()
        {
            int pares = 0;
            int impares = 0;
            int positivos = 0;
            int negativos = 0;


            for(int i = 1; i <= 10; i++)
            {
                System.Console.WriteLine($"Digite o {i} número: ");
                int num = int.Parse(Console.ReadLine());

                if(num % 2 == 0)
                {
                    pares++;
                }
                else
                    impares++;

                if(num > 0)
                {
                    positivos++;
                } 
                else
                    negativos++;   
            }
            System.Console.WriteLine("--- RESULTADO ---");
                Console.WriteLine("\n--- RESULTADO ---");
            Console.WriteLine($"Pares: {pares}");
            Console.WriteLine($"Ímpares: {impares}");
            Console.WriteLine($"Positivos: {positivos}");
            Console.WriteLine($"Negativos: {negativos}");
        }
    }
}