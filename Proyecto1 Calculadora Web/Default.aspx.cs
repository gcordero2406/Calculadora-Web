using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Proyecto1_Calculadora_Web
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }
        protected bool Error()
        {
            return lresultado.Text == "" || lresultado.Text.StartsWith("Error");
        }
        protected void b1_Click(object sender, EventArgs e)
        {
            if (Error())
            {
                lresultado.Text = "";
            }
            lresultado.Text = lresultado.Text + b1.Text;
        }
        protected void b2_Click(object sender, EventArgs e)
        {
            if (Error())
            {
                lresultado.Text = "";
            }
            lresultado.Text = lresultado.Text + b2.Text;
        }
        protected void b3_Click(object sender, EventArgs e)
        {
            if (Error())
            {
                lresultado.Text = "";
            }
            lresultado.Text = lresultado.Text + b3.Text;
        }
        protected void b4_Click(object sender, EventArgs e)
        {
            if (Error())
            {
                lresultado.Text = "";
            }
            lresultado.Text = lresultado.Text + b4.Text;
        }
        protected void b5_Click(object sender, EventArgs e)
        {
            if (Error())
            {
                lresultado.Text = "";
            }
            lresultado.Text = lresultado.Text + b5.Text;
        }
        protected void b6_Click(object sender, EventArgs e)
        {
            if (Error())
            {
                lresultado.Text = "";
            }
            lresultado.Text = lresultado.Text + b6.Text;
        }
        protected void b7_Click(object sender, EventArgs e)
        {
            if (Error())
            {
                lresultado.Text = "";
            }
            lresultado.Text = lresultado.Text + b7.Text;
        }
        protected void b8_Click(object sender, EventArgs e)
        {
            if (Error())
            {
                lresultado.Text = "";
            }
            lresultado.Text = lresultado.Text + b8.Text;
        }
        protected void b9_Click(object sender, EventArgs e)
        {
            if (Error())
            {
                lresultado.Text = "";
            }
            lresultado.Text = lresultado.Text + b9.Text;
        }
        protected void b0_Click(object sender, EventArgs e)
        {
            if (Error())
            {
                lresultado.Text = "";
            }
            lresultado.Text = lresultado.Text + b0.Text;
        }

        protected void bdecimal_Click(object sender, EventArgs e)
        {
            if (Error())
            {
                lresultado.Text = "Error: ingrese un número";
                return;
            }
            lresultado.Text = lresultado.Text + bdecimal.Text;
        }
        protected void bsuma_Click(object sender, EventArgs e)
        {
            if (Error())
            {
                lresultado.Text = "Error: ingrese un número";
                return;
            }
            Numeros.SetNum1(float.Parse(lresultado.Text));
            lresultado.Text = "";
            Operadores.suma = true;
            Operadores.resta = false;
            Operadores.multiplicacion = false;
            Operadores.division = false;
            Operadores.potenciax= false;
        }
        protected void bresta_Click(object sender, EventArgs e)
        {
            if (Error())
            {
                lresultado.Text = "Error: ingrese un número";
                return;
            }
            Numeros.SetNum1(float.Parse(lresultado.Text));
            lresultado.Text = "";
            Operadores.resta = true;
            Operadores.suma = false;
            Operadores.multiplicacion = false;
            Operadores.division = false;
            Operadores.potenciax = false;
        }
        protected void bmultiplicacion_Click(object sender, EventArgs e)
        {
            if (Error())
            {
                lresultado.Text = "Error: ingrese un número";
                return;
            }
            Numeros.SetNum1(float.Parse(lresultado.Text));
            lresultado.Text = "";
            Operadores.multiplicacion = true;
            Operadores.suma = false;
            Operadores.resta = false;
            Operadores.division = false;
            Operadores.potenciax = false;
        }   
        protected void bdivision_Click(object sender, EventArgs e)
        {
            if (Error())
            {
                lresultado.Text = "Error: ingrese un número";
                return;
            }
            Numeros.SetNum1(float.Parse(lresultado.Text));
            lresultado.Text = "";
            Operadores.division = true;
            Operadores.suma = false;
            Operadores.multiplicacion = false;
            Operadores.resta = false;
            Operadores.potenciax = false;
        }
        protected void bpotenciax_Click(object sender, EventArgs e)
        {
            if (Error())
            {
                lresultado.Text = "Error: ingrese un número";
                return;
            }
            Numeros.SetNum1(float.Parse(lresultado.Text));
            lresultado.Text = "";
            Operadores.potenciax = true;
            Operadores.division = false;
            Operadores.suma = false;
            Operadores.multiplicacion = false;
            Operadores.resta = false;
        }

        protected void bigual_Click(object sender, EventArgs e)
        {
            //validar si se le da solo igual sin haber seleccionado un operador
            try
            {
                Numeros.SetNum2(float.Parse(lresultado.Text));
                if (Operadores.suma == true)
                {
                    lresultado.Text = Suma.sumatoria().ToString("N2");
                }
                else if (Operadores.resta == true)
                {
                    lresultado.Text = Resta.restar().ToString("N2");
                }
                else if (Operadores.multiplicacion == true)
                {
                    lresultado.Text = Multiplicacion.multiplicacion().ToString("N2");
                }
                else if (Operadores.division == true)
                {
                    lresultado.Text = Division.division().ToString("N2");
                }
                else if (Operadores.potenciax == true)
                {
                    int exponentePotencia = (int)Numeros.n2;
                    if (Numeros.n2 < 0)
                    {
                        lresultado.Text = "Error: el exponente no puede ser negativo";
                    }
                    else if (Numeros.n2 != exponentePotencia)
                    {
                        lresultado.Text = "Error: el exponente debe ser un número entero";
                    }
                    else
                    {
                        lresultado.Text = PotenciaX.potenciaX().ToString("N2");
                    }
                }
                else
                {
                    lresultado.Text = "Error, no se ha seleccionado un operador";
                }
            }
            catch (DivideByZeroException)
            {
                lresultado.Text = "Error: no se puede dividir por cero";
            }
            catch (FormatException)
            {
                lresultado.Text = "Error: ingrese un número";
            }
        }

        protected void blimpiar_Click(object sender, EventArgs e)
        {
            lresultado.Text = String.Empty;
            Numeros.n1 = 0; Numeros.n2 = 0;
            Operadores.suma = false;
            Operadores.resta = false;
            Operadores.multiplicacion = false;
            Operadores.division = false;
            Operadores.potenciax = false;
        }

        protected void bfactorial_Click(object sender, EventArgs e)
        {
            if (Error())
            {
                lresultado.Text = "Error: ingrese un número";
                return;
            }
            decimal num = decimal.Parse(lresultado.Text);
            int numEntero = (int)num;
            if (num < 0)
            {
                lresultado.Text = "Error: no existe factorial de un número negativo";
            }
            else if (num != numEntero)
            {
                lresultado.Text = "Error: el factorial requiere un número entero";
            }
            else if (num > 27)
            {
                lresultado.Text = "Error: número demasiado grande para factorial";
            }
            else
            {
                lresultado.Text = "";
                lresultado.Text = Factorial.factorial(num).ToString("N2");
            }
        }

        protected void bfibonnaci_Click(object sender, EventArgs e)
        {
            if (Error())
            {
                lresultado.Text = "Error: ingrese un número";
                return;
            }
            float num = float.Parse(lresultado.Text);
            int numEntero = (int)num;
            if (num < 0)
            {
                lresultado.Text = "Error: no existe fibonacci de un número negativo";
            }
            else if (num != numEntero)
            {
                lresultado.Text = "Error: fibonacci requiere un número entero";
            }
            else
            {
                lresultado.Text = "";
                lresultado.Text = Fibonnaci.fibonnaci(numEntero).ToString("N2");
            }
        }

        protected void beliminar_Click(object sender, EventArgs e)
        {
            if (lresultado.Text.Length > 0)
            {
                char[] caracteres = lresultado.Text.ToCharArray();
                lresultado.Text = new string(caracteres, 0, caracteres.Length - 1);
            }
        }

        protected void bpotencia2_Click(object sender, EventArgs e)
        {
            if (Error())
            {
                lresultado.Text = "Error: ingrese un número";
                return;
            }
            float num = float.Parse(lresultado.Text);
            lresultado.Text = "";
            lresultado.Text = Potencia2.potencia2(num).ToString("N2");
        }

        protected void bpotencia3_Click(object sender, EventArgs e)
        {
            if (Error())
            {
                lresultado.Text = "Error: ingrese un número";
                return;
            }
            float num = float.Parse(lresultado.Text);
            lresultado.Text = "";
            lresultado.Text = Potencia3.potencia3(num).ToString("N2");
        }

        protected void braizcuadrada_Click(object sender, EventArgs e)
        {
            if (Error())
            {
                lresultado.Text = "Error: ingrese un número";
                return;
            }
            float num = float.Parse(lresultado.Text);
            if (num < 0)
            {
                lresultado.Text = "Error: no se puede calcular la raíz cuadrada de un número negativo";
            }
            else
            {
                lresultado.Text = "";
                lresultado.Text = Raizcuadrada.raizcuadrada(num).ToString("N2");
            }
            
        }
    }
}