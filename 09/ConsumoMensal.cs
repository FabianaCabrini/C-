using System;
using System.Security.Cryptography.X509Certificates;

namespace EmpresaEnergia
{
    public class Conta
    {
        public Double CalcularConsumo()
        {
            System.Console.WriteLine(
                "Qual o consumo em Kwh?: "
            );
            double _consumo = double.Parse(Console.ReadLine());

            double total = 0;

            if(_consumo <= 100)
            {
                System.Console.WriteLine("Consumo de 0,30 por kwh");

                total = _consumo*0.30;
                
                System.Console.WriteLine($"Total a pagar: R${total}");        
            }   
            else if( _consumo <= 200)
            {
                System.Console.WriteLine("Consumo de 0,50 por kwh");

                total = _consumo*0.50;

                System.Console.WriteLine($"Total a pagar: R${total}");   
            }
            else
            {
                
                System.Console.WriteLine("Consumo de 0,70 por kwh");

                total = _consumo*0.70;

                System.Console.WriteLine($"Total a pagar: R${total}");   
            }
              

            return total;
         }
         public void Desconto()
        {
            double total = CalcularConsumo();

            System.Console.WriteLine("O consumidor é residencial ?\n[1] - Sim\n[2] - Não");

            int op = int.Parse(Console.ReadLine());

            if(op == 1)
            {
                double valorDesconto = total -(total*0.05); 
                System.Console.WriteLine("Desconto de %5");
                System.Console.WriteLine($"Novo valor com desconto: R${valorDesconto}");

              
            }
            else if(op == 2)
            {
                System.Console.WriteLine("Sem desconto");
                Console.WriteLine($"Valor final: R${total}");
            }
            else
            {
                System.Console.WriteLine("Opção inválida");
            }
        }
    }
}