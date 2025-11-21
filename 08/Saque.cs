using System;

namespace Banco
{
   public class Saque
   {
    public double _saldoAtual;

    public void VerificacaoSaldo()
        {
            System.Console.WriteLine("Insira o saldo atual da conta: R$");
            _saldoAtual = double.Parse(Console.ReadLine());
            System.Console.WriteLine("Insira o saldo que deseja retirar: R$");
            double _saque = double.Parse(Console.ReadLine());

            if(_saque > _saldoAtual)
            {
                System.Console.WriteLine("Valor insuficiente");
            }
            else if(_saque < 0)
            {
                System.Console.WriteLine("Valor inválido !");
            }
            else
            {
                System.Console.WriteLine($"Saque de R${_saque} liberado");
            }

        }

    } 

}

