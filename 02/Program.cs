/*Questão 2
Uma loja de materiais de construção precisa de um programa que leia a altura
e a largura de uma parede e o rendimento da tinta (em m2 por litro).
O programa deve calcular e exibir quantos litros de tinta serão necessários
para pintá-la.*/

using System;

namespace ConversorDeMedidas
{
    public class Parede
    {
        public double altura;
        public double largura;

        public double rendimento;

        public void LerInputs()
        {
            Console.Write("Insira a altura da parede: ");
            altura = double.Parse(Console.ReadLine());

            Console.Write("Insira a largura da parede: ");
            largura = double.Parse(Console.ReadLine());

            Console.Write("Rendimento da tinta (m² por litro): ");
            rendimento = double.Parse(Console.ReadLine()); 
            
            
        }

        public double CalcularArea()
        {
            return altura * largura;
        }
        public double CalcularLitros()
        {
            double area = CalcularArea();
            return area / rendimento;
        }



        public void Exibir()
        {
            double area = CalcularArea();
            double litros = CalcularLitros();

            Console.WriteLine($"\nÁrea da parede: {area:F2} m²");
            Console.WriteLine($"Litros necessários: {litros:F2} L");
        }
    }

    class Program
    {
        static void Main()
        {
            Parede p = new Parede();

            p.LerInputs();
            p.Exibir();
        }
    }
}
