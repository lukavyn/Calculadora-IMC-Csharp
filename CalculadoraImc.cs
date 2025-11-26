using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace imc
{
    public class CalculadoraImc
    {
        public double Calcular(Pessoa pessoa)
        {
            return  pessoa.Peso / (pessoa.Altura * pessoa.Altura);

        }

        public string Classificar(double imc)
        {
            if (imc < 16)
                return "Muito abaixo do peso";

            else if (imc < 18.5)
                return "Um pouco abaixo do peso ideal";

            else if (imc < 25)
                return "Peso ideal";

            else if (imc < 30)
                return "Um pouco acima do peso ideal";

            else
                return "Muito acima do peso ideal";
        }


    }
}
