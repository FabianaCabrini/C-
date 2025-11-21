using System;
using System.Security.Cryptography.X509Certificates;

namespace SistemaLoja
{
    public class Produto
    {
        public string _nome;
        public int _quantidade;

        public double _preco;


        public void Input()
        {
            System.Console.WriteLine("[Registro de itens]\n");
            System.Console.WriteLine("Nome do produto: ");
            _nome = Console.ReadLine();
            System.Console.WriteLine("Quantidade: ");
            _quantidade = int.Parse(Console.ReadLine());
             System.Console.WriteLine("Preço: ");
            _preco = double.Parse(Console.ReadLine());
            
        }
        public double CalcularTotal()
        {
           return _preco*_quantidade;
           
        }
        public double CalcularDesconto()
        {
            double total = CalcularTotal();

            if(total > 1000) 
            {
               return total - (total * 0.15);
            }
            else if(total > 500)
            {
                return total - (total * 0.10);
            }
            else
            {
                 return total;
            }
        }
        public void Exibir()
        {
            double totalSemDesconto = CalcularTotal();
            double totalComDesconto = CalcularDesconto();

            System.Console.WriteLine("------ NOTA FISCAL ------");
            System.Console.WriteLine($"Nome do produto: {_nome}");
            System.Console.WriteLine($"Quantidade comprada: {_quantidade}");
            System.Console.WriteLine($"Preço unitário: R${_preco:F2}");
            Console.WriteLine($"Total bruto: R${totalSemDesconto:F2}");

           
            if (totalComDesconto < totalSemDesconto)
            {
                Console.WriteLine("Desconto aplicado!");
            }

            Console.WriteLine($"Total final: R${totalComDesconto:F2}");
        }

    }
}