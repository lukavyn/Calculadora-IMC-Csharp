using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace imc
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.Write("Digite o seu nome: ");
            string nome = Console.ReadLine();

            Console.Write("Digite o seu peso em Kgs: ");
            double peso = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite a sua altura em metros: ");
            double altura = Convert.ToDouble(Console.ReadLine());

            Pessoa pessoa = new Pessoa(nome, peso, altura);

            CalculadoraImc calculadora = new CalculadoraImc();

            double imc = calculadora.Calcular(pessoa);

            string classificacao = calculadora.Classificar(imc);

            Console.WriteLine($"{nome} seu imc é de {imc:F3}.");

            Console.Write($"A sua classificação é: {classificacao}");

        }
    }
}
