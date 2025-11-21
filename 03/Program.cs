/*Questão 3
Crie um programa que receba o salário bruto de um funcionário e calcule o
salário líquido, considerando:
• INSS = 8%
• Desconto de plano de saúde = R$ 150,00
Mostre o valor final com duas casas decimais e uma mensagem explicativa.*/

using System;

namespace Salario
{
    public class Salario
    {
        public double SalBruto;
        public double SalLiquido;

        public void Input()
        {
            System.Console.WriteLine("Insira o valor do salário bruto: R$");
            SalBruto = Double.Parse(Console.ReadLine());
        }
        public double CalSalLiquido()
        {
           
            double descontoINSS = SalBruto * 0.08;
            double planoSaude = 150;
           
            SalLiquido = SalBruto - descontoINSS - planoSaude;

            return SalLiquido;
        }
        
        public void Exibir()
        {
            double descontoINSS = SalBruto * 0.08;

            Console.WriteLine("\n--- RELATÓRIO ---");
            Console.WriteLine($"Salário bruto: R$ {SalBruto:F2}");
            Console.WriteLine($"Desconto INSS (8%): R$ {descontoINSS:F2}");
            Console.WriteLine("Plano de saúde: R$ 150.00");
            Console.WriteLine($"Salário líquido: R$ {CalSalLiquido():F2}");
           
        }
    }

    class Program
    {
         static void Main()
        {
            Salario salario = new Salario();

            salario.Input();
            salario.Exibir();
        }
    }
}