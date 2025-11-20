<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="clientes.aspx.cs" Inherits="sistema_de_facturacion.clientes" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <link href="css/Style.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <ul>
                <li><a href="inicio.aspx">inicio</a></li>
                <li><a href="clientes.aspx">clientes</a></li>
                <li><a href="facturacion.aspx">facturaciones</a></li>
                <li><a href="Detalles de facturas.aspx">detalles de facturas</a></li>
            </ul>
            <h1>catalogo de clientes</h1>
        </div>
        <div>
            <asp:GridView ID="GridViewclientes" runat="server" ></asp:GridView>
            <br />
        </div>
        <div>
            <asp:Label Text="codigo" runat="server"></asp:Label>
            <asp:TextBox ID="txtcodigo" runat="server" Placeholder="codigo"></asp:TextBox>
            <br />
            <asp:Label Text="nombre" runat="server"></asp:Label>
            <asp:TextBox ID="txtnombre" runat="server" Placeholder="nombre"></asp:TextBox>
            <br />
            <asp:Label Text="direccion" runat="server"></asp:Label>
            <asp:TextBox ID="Txtdireccion" runat="server" Placeholder="direccion"></asp:TextBox>
            <br />
             <asp:Label Text="telefono" runat="server"></asp:Label>
            <asp:TextBox ID="TxtTelefono" runat="server" Placeholder="telefono"></asp:TextBox>

        </div>
        <div>  
            <asp:Button ID="bnagregar" runat="server" Text="Agregar Cliente" OnClick="btnAgregar_Click" />
            <asp:Button ID="bnmodificar" runat="server" Text="modificar Cliente" OnClick="btnmodificar_Click" />
            <asp:Button ID="bnborrar" runat="server" Text="borrar Cliente" OnClick="btnborrar_Click" />
            <asp:Button ID="bsalir" runat="server" Text="salir" OnClick="bsalir_Click" />
        </div>
       
    </form>
</body>
</html>
