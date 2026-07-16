<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Proyecto1_Calculadora_Web.Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Calculadora Web</title>
    <link rel="stylesheet" type="text/css" href="css/estilo1.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="titulo">
            <h1>Calculadora Web</h1>
        </div>
        <div class="cuerpo">
            <asp:Label ID="lresultado" runat="server"></asp:Label>
            <table>
                <tr>
                    <td>
                        <asp:Button ID="bfactorial" runat="server" Text="x!" OnClick="bfactorial_Click" />
                    </td>
                    <td>
                        <asp:Button ID="bfibonnaci" runat="server" Text="Fₙ" OnClick="bfibonnaci_Click" />
                    </td>
                    <td>
                        <asp:Button ID="bdivision" runat="server" Text="÷" OnClick="bdivision_Click" />
                    </td>
                    <td>
                        <asp:Button ID="beliminar" runat="server" Text="←" OnClick="beliminar_Click" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="bpotenciax" runat="server" Text="xˣ" OnClick="bpotenciax_Click" />
                    </td>
                    <td>
                        <asp:Button ID="bpotencia2" runat="server" Text="x²" OnClick="bpotencia2_Click" />
                    </td>
                    <td>
                        <asp:Button ID="bpotencia3" runat="server" Text="x³" OnClick="bpotencia3_Click" />
                    </td>
                    <td>
                        <asp:Button ID="braizcuadrada" runat="server" Text="√" OnClick="braizcuadrada_Click" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="b7" runat="server" Text="7" OnClick="b7_Click" />
                    </td>
                    <td>
                        <asp:Button ID="b8" runat="server" Text="8" OnClick="b8_Click" />
                    </td>
                    <td>
                        <asp:Button ID="b9" runat="server" Text="9" OnClick="b9_Click" />
                    </td>
                    
                    <td>
                        <asp:Button ID="bmultiplicacion" runat="server" Text="x" OnClick="bmultiplicacion_Click" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="b4" runat="server" Text="4" OnClick="b4_Click" />
                    </td>
                    <td>
                        <asp:Button ID="b5" runat="server" Text="5" OnClick="b5_Click" />
                    </td>
                    <td>
                        <asp:Button ID="b6" runat="server" Text="6" OnClick="b6_Click" />
                    </td>
                    <td>
                        <asp:Button ID="bresta" runat="server" Text="-" OnClick="bresta_Click"/>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="b1" runat="server" Text="1" OnClick="b1_Click" />
                    </td>
                    <td>
                        <asp:Button ID="b2" runat="server" Text="2" OnClick="b2_Click" />
                    </td>
                    <td>
                        <asp:Button ID="b3" runat="server" Text="3" OnClick="b3_Click" />
                    </td>
                    <td>
                        <asp:Button ID="bsuma" runat="server" Text="+" OnClick="bsuma_Click" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="blimpiar" runat="server" Text="C" OnClick="blimpiar_Click" />
                    </td>
                    <td>
                        <asp:Button ID="b0" runat="server" Text="0" OnClick="b0_Click" />
                    </td>
                    <td>
                        <asp:Button ID="bdecimal" runat="server" Text="," OnClick="bdecimal_Click" />
                    </td>
                    <td>
                        <asp:Button ID="bigual" runat="server" Text="=" OnClick="bigual_Click" />
                    </td>
                </tr>  
            </table>
        </div>
        <footer>
            @2026 Calculadora Web. Programacion II. Eddy Gabriel Cordero Chacon..
        </footer>
    </form>
</body>
</html>
