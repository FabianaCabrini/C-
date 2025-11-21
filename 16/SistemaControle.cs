using System;
using System.Numerics;

namespace Turma
{
    public class SistemaNotas
    {
        public void CalculoMedia()
        {
            System.Console.WriteLine("--- Sistema Média ---\n");

           List<string> nomes = new List<string>();
           List<double>medias = new List<double>();


            System.Console.WriteLine("Informe o numero de alunos em sala: ");
            int quantidadeAlunos = int.Parse(Console.ReadLine());


            for(int i = 1; i <= quantidadeAlunos; i++)
            {
                System.Console.WriteLine($"Alunos {i}");

                System.Console.WriteLine("Nome do aluno: ");

                string nome = Console.ReadLine();

                System.Console.WriteLine("Insira a nota 1: ");
                double nota1 = double.Parse(Console.ReadLine());

                System.Console.WriteLine("Insira a nota 2: ");
                double nota2 = double.Parse(Console.ReadLine());

                double media = (nota1 + nota2)/2;

                System.Console.WriteLine($"A média é: {media}");

                nomes.Add(nome);
                medias.Add(media);

            }
            System.Console.WriteLine("\n--- Resultado ---");

            for(int i = 0; i <= quantidadeAlunos; i++)
            {
                System.Console.WriteLine($"\nAluno: {nomes[i]}");
                System.Console.WriteLine($"Média: {medias[i]}");;

                if(medias[i] >= 7)
                {
                    System.Console.WriteLine("Aprovado");
                }
                else if(medias[i] >= 5)
                {
                    System.Console.WriteLine("Recuperação");
                }
                else
                    System.Console.WriteLine("Reprovado");
            }
        }
    }


}