// Questão 5
// Uma empresa de transporte cobra o frete com base na distância percorrida e
// no tipo de veículo:
// • Carro: R$ 0,50 por km
// • Van: R$ 0,70 por km
// • Caminhão: R$ 1,20 por km

// O programa deve ler o tipo do veículo e a distância e calcular o valor to-
// tal.

// Utilize a estrutura switch-case

using System;

namespace AluguelDeAltomovel
{
    public class Veiculo
    {
        double distancia;

        double total;

        string op;

        public void Input()
        {
            System.Console.WriteLine("Qual tipo de veiculo deseja alugar?:\n1.Carro\n2.Van\n3.Caminhão ");

            System.Console.WriteLine("Opção: ");
            op = Console.ReadLine();
            
        }

        public void ValorPorKm()
        {
            Console.Write("Qual a distância em km? ");
            distancia = double.Parse(Console.ReadLine());

            switch (op)
            {
                case "1":
                    
                    total = distancia * 0.50;
                    Console.WriteLine("\n[Relatório]");
                    Console.WriteLine("Veículo: Carro");
                    Console.WriteLine($"Total a pagar: R$ {total:F2}");
                    break;

                case "2":
                    total = distancia * 0.70;
                    Console.WriteLine("\n[Relatório]");
                    Console.WriteLine("Veículo: Van");
                    Console.WriteLine($"Total a pagar: R$ {total:F2}");

                    break;
                case "3":
                    total = distancia * 1.20;
                    Console.WriteLine("\n[Relatório]");
                    Console.WriteLine("Veículo: Caminhão");
                    Console.WriteLine($"Total a pagar: R$ {total:F2}");
                    break;

                
                default:
                    Console.WriteLine("Opção inválida!");
                    break;    
            }
        }
    }

    class Program
    {
         static void Main()
        {
            Veiculo aluguel = new Veiculo();

            aluguel.Input();
            aluguel.ValorPorKm();
        }
    } 
}