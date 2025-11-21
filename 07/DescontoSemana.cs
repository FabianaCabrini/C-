using System;
using System.Runtime.ConstrainedExecution;

namespace Cinema
{
    public class PrecoSemana
    {
        public void Preco()
        {
            System.Console.WriteLine("Informe o dia da semana:\n\n[1] - Domingo\n[2] - Segunda\n[3] - Terça\n[4] - Quarta\n[5] - Quinta\n[6] - Sexta\n[7] - Sabado");
            
            System.Console.WriteLine("\nOpção: ");
            int op = int.Parse(Console.ReadLine());

            switch(op)
            {
                
                case 1: 
                case 7: 
                    Console.WriteLine("Total a pagar: R$30,00");
                    break;

                case 2: 
                case 3: 
                case 4: 
                case 5: 
                    Console.WriteLine("Total a pagar: R$20,00");
                    break;

                case 6: // Sexta
                    Console.WriteLine("Total a pagar: R$25,00");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;

            }
        }
    }
}