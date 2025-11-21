using System;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;

namespace Empresa
{
    public class Funcionarios
    {
        public string Nome;

        public int Tarefas;
    

    public  Funcionarios(string nome, int tarefas)
        {
            this.Nome = nome;
            this.Tarefas = tarefas;
        }
    }
    public class RelatorioProdutividade ()
        {
            List<Funcionarios> funcionarios = new List<Funcionarios>();
            int total = int.Parse(Console.ReadLine());

            public void Executar()
            {
                
                Console.Write("Quantos funcionários há na empresa? ");
                int total = int.Parse(Console.ReadLine());

                 for(int i = 1; i <= total; i++)
            {
                System.Console.WriteLine($"Funcionário {i}: ");

                System.Console.WriteLine("Nome: ");
                string nome = Console.ReadLine();

                System.Console.WriteLine("Tarefas concluidas: ");
                int tarefas = int.Parse(Console.ReadLine());

                funcionarios.Add(new Funcionarios(nome,tarefas));
            }

            int soma = 0;

            foreach(Funcionarios f in funcionarios)
            {
                soma += f.Tarefas;
            }

            double media = soma / (double) total;

            System.Console.WriteLine($"\n📌 Média geral de tarefas: {media:F2}");

            Console.WriteLine("\n📌 Funcionários acima da média:");

             foreach (Funcionarios f in funcionarios)
            {
                if (f.Tarefas > media)
                {
                    Console.WriteLine($"- {f.Nome} (Tarefas: {f.Tarefas})");
                }
            }
        }
      }
}