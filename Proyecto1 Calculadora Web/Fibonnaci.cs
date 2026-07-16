using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Proyecto1_Calculadora_Web
{
    public class Fibonnaci
    {
        public static int fibonnaci(int n)
        {
            if (n <= 1)
                return n;
            else
                return fibonnaci(n - 1) + fibonnaci(n - 2);
        }
    }
}