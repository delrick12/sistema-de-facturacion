<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Detalles de facturas.aspx.cs" Inherits="sistema_de_facturacion.Detalles_de_facturas" %>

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
            <h1>Detalles de facturas</h1>
        </div>
        <br />
        <div>
             <asp:GridView ID="GridViewF2" runat="server"   ></asp:GridView>
        </div>
        <div>
              <asp:Label Text="ID" runat="server"></asp:Label>
              <asp:TextBox ID="TxtID" runat="server" Placeholder="detalle factura" ></asp:TextBox>
        <br />
              <asp:Label Text="articulo" runat="server"></asp:Label>
              <asp:TextBox ID="Txtarticulo" runat="server" Placeholder="articulo"></asp:TextBox>
        <br />
              <asp:Label Text="precio" runat="server"></asp:Label>
              <asp:TextBox ID="Txtprecio" runat="server" Placeholder="precio"></asp:TextBox>
        <br />
              <asp:Label Text="cantidad" runat="server"></asp:Label>
              <asp:TextBox ID="Txtcantidad" runat="server" Placeholder="cantidad"></asp:TextBox>
        <br />
              <asp:Label Text="subtotal" runat="server"></asp:Label>
              <asp:TextBox ID="Txtsubtotal" runat="server" Placeholder="subtotal"></asp:TextBox>
        </div>
        <div>  
        <br />
              <asp:Button ID="Bdagregar" runat="server" Text="Agregar detalle" OnClick="Bdagregar_Click" />
              <asp:Button ID="Bdmodificar" runat="server" Text="modificar detalle" OnClick="Bdmodificar_Click" />
              <asp:Button ID="Bdborrar" runat="server" Text="borrar detalle" OnClick="Bdborrar_Click" />
              <asp:Button ID="Bdsalir" runat="server" Text="salir" OnClick="Bdsalir_Click" />
        </div>
    </form>
</body>
</html>
