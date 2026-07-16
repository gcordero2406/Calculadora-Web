using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Proyecto1_Calculadora_Web
{
    public class Factorial
    {
        public static decimal factorial(decimal n)
        {
            if (n <= 0)
                return 1;
            else
                return n * factorial(n - 1);
        }
    }
}