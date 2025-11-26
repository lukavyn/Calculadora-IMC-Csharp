using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace imc
{
    public class Pessoa
    {
        public string Nome { get; set; }
        public double Peso { get; set; }
        public double Altura { get; set; }

        public Pessoa(string nome, double peso, double altura)
        {
            this.Nome = nome;
            this.Peso = peso;
            this.Altura = altura;
        }


    }
}
