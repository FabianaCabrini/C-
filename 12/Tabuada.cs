using System;

namespace TabuadaSistema
{
    public class Tabuada
    {
        public void GerarTabuada()
        {
          int numero = -1;

          while(numero != 0)
            {
                System.Console.WriteLine("Digite um número para ver a tabuada (0 para sair): ");
                numero = int.Parse(Console.ReadLine());


                if(numero == 0)
                {
                    System.Console.WriteLine("Programa encerrado.");
                    break;
                }
                 
                 Console.WriteLine($"\n--- Tabuada de {numero} ---");

                for (int i = 1; i <= 10; i++)
                {
                    Console.WriteLine($"{numero} x {i} = {numero * i}");
                }

                Console.WriteLine();

            }
        }
    }
}