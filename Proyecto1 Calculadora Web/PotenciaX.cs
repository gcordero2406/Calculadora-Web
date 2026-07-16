using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Proyecto1_Calculadora_Web
{
    public class PotenciaX
    {
        public static float potenciaX()
        {
            float exponente = Numeros.n2;
            float resultado = 1;
            if (exponente == 0)
            {
                return 1;
            }
            for (int i = 0; i < exponente; i++)
            {
                resultado *= Numeros.n1;
            }
            return resultado;
        }
    }
}
