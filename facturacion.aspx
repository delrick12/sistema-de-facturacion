<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="facturacion.aspx.cs" Inherits="sistema_de_facturacion.facturacion" %>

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
            <h1>catalogos de facturacion</h1> 
        </div>
        <div>
            <asp:GridView ID="GridViewF1" runat="server"></asp:GridView>
            <br />
        </div>
        <div>
            <asp:Label Text="factura" runat="server"></asp:Label>
            <asp:TextBox ID="Txtfactura" runat="server" Placeholder="factura"></asp:TextBox>
            <br />
            <asp:Label Text="cliente" runat="server"></asp:Label>
            <asp:TextBox ID="txtidcliente" runat="server" Placeholder="ID Cliente"></asp:TextBox>
            <br />
            <asp:Label Text="fecha" runat="server"></asp:Label>
            <asp:TextBox ID="txtfecha" runat="server" Placeholder="fecha"></asp:TextBox>
            <br />
            <asp:Label Text="cajero" runat="server"></asp:Label>
            <asp:TextBox ID="txtcajero" runat="server" Placeholder="cajero"></asp:TextBox>
            <br />
         </div>
         <div>  
             <br />
             <asp:Button ID="bfagregar" runat="server" Text="Agregar factura" OnClick="bfAgregar_Click" />
             <asp:Button ID="bfmodificar" runat="server" Text="modificar factura" OnClick="bfmodificar_Click" />
             <asp:Button ID="bfborrar" runat="server" Text="borrar factura" OnClick="bfborrar_Click" />
             <asp:Button ID="bfsalir" runat="server" Text="salir" OnClick="bfsalir_Click" />
        </div>
           
          
    </form>
</body>
</html>
