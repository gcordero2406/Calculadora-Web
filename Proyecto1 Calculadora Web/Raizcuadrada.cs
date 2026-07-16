using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Proyecto1_Calculadora_Web
{
    public class Raizcuadrada
    {
        public static float raizcuadrada(float num)
        {
            if (num == 0)
            {
                return 0;
            }

            float aproximacion = num / 2;
            for (int i = 0; i < 20; i++)
            {
                aproximacion = (aproximacion + num / aproximacion) / 2;
            }

            return aproximacion;
        }
    }
}