using System;

namespace Proyecto1_Calculadora_Web
{
    public class Division
    {
        public static float division()
        {
            if (Numeros.n2 == 0)
            {
                throw new DivideByZeroException("No se puede dividir por cero");
            }
            return Numeros.n1 / Numeros.n2;
        }
    }
}