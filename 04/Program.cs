// Questão 4
// Uma escola deseja calcular a média de um aluno.
// O programa deve ler duas notas e exibir:
// • A média
// • A mensagem: “Aprovado” se média ≥ 7, “Recuperação” se entre 5 e 6.9,
// ou “Reprovado” se < 5.

using System;

namespace SistemaEscolar
{
    public class NostaEscolar
    {
        public double Nota1;
        public double Nota2;
        public double Nota3;
        public double Media;

        public void Input()
        {
            System.Console.WriteLine("Insira a primeira nota: ");
            Nota1 = double.Parse(Console.ReadLine());
            System.Console.WriteLine("Insira a segunda nota: ");
            Nota2 = double.Parse(Console.ReadLine());
            System.Console.WriteLine("Insira a terceira nota: ");
            Nota3 = double.Parse(Console.ReadLine());
        }
        public double CalcularMedia()
        {
            Media = (Nota1 + Nota2 + Nota3)/3;
           
            if(Media >= 7)
            {
                System.Console.WriteLine($"Aprovado !");
            }
            else if( Media > 5 && Media < 7)
            {
                System.Console.WriteLine("Recuperação");
            }
            else
            {
                System.Console.WriteLine("Reprovado");
            }

            return Media;

        }

        public void Exibir()
        {
            System.Console.WriteLine("[RESUMO NOTAS]");
            System.Console.WriteLine($"Nota 1: {Nota1:F2}");
            System.Console.WriteLine($"Nota 2: {Nota2:F2}");
            System.Console.WriteLine($"Nota 3: {Nota3:F2}");
            System.Console.WriteLine($"Média: {Media:F2}");
        }
    }

    class Program
    {
        static void Main()
        {
            NostaEscolar Nota = new NostaEscolar();

            Nota.Input();
            Nota.CalcularMedia();
            Nota.Exibir();
        }
    }
}