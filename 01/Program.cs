using System;

namespace Restaurante
{
    public class Refeicao
    {
        public double Prato;
        public double Porcentagem;
        
        public Refeicao(double Prato, double Porcentagem)
        {
            this.Prato = Prato; 
            this.Porcentagem = Porcentagem;
        }

        public double CalcularValorFinal()
        {
            return Prato + (Prato*(Porcentagem/100));
        }

        public virtual void Exibir()
        {
            double total = CalcularValorFinal();

            Console.WriteLine("--- VALOR FINAL ---");
            Console.WriteLine($"Prato: R$ {Prato:F2}");
            Console.WriteLine($"Taxa de serviço: {Porcentagem:F2}%");
            Console.WriteLine($"Valor total: R$ {total:F2}");
        }

    }

   class Program
    {
        public static void Main(string[] args)
        {
            Refeicao ref1 = new Refeicao(22.23, 15);
            ref1.Exibir();
        }
    }
}