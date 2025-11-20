using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace sistema_de_facturacion
{
    public partial class Detalles_de_facturas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            actualizar_Df();
        }
        protected void actualizar_Df()
        {
            string constr = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("select id, articulo, precio, cantidad, subtotal from DetalleFactura"))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter())
                    {
                        cmd.Connection = con;
                        sda.SelectCommand = cmd;
                        using (DataTable dt = new DataTable())
                        {
                            sda.Fill(dt);
                            GridViewF2.DataSource = dt;
                            GridViewF2.DataBind();
                        }
                    }
                }
            }
        }

        protected void Bdagregar_Click(object sender, EventArgs e)
        {
            String s = System.Configuration.ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conexion = new SqlConnection(s);
            conexion.Open();
            SqlCommand comando = new SqlCommand(" INSERT INTO DetalleFactura (id, articulo, precio, cantidad, subtotal) VALUES('" + TxtID.Text+ "','" + Txtarticulo.Text + "'," + Txtprecio.Text + "," + Txtcantidad.Text + "," + Txtsubtotal.Text + " )", conexion);
            comando.ExecuteNonQuery();
            conexion.Close();
            actualizar_Df();
        }

        protected void Bdmodificar_Click(object sender, EventArgs e)
        {
            String s = System.Configuration.ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conexion = new SqlConnection(s);
            conexion.Open();
            SqlCommand comando = new SqlCommand("UPDATE DetalleFactura SET articulo = '" + Txtarticulo.Text + "', precio = " + Txtprecio.Text + ", cantidad = " + Txtcantidad.Text + ", subtotal = " + Txtsubtotal.Text + " WHERE id = '" + TxtID.Text + "'", conexion);
            comando.ExecuteNonQuery();
            conexion.Close();
            actualizar_Df();
        }

        protected void Bdborrar_Click(object sender, EventArgs e)
        {
            String s = System.Configuration.ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conexion = new SqlConnection(s);
            conexion.Open();
            SqlCommand comando = new SqlCommand(" delete from DetalleFactura where id = '" + TxtID.Text + "'", conexion);
            comando.ExecuteNonQuery();
            conexion.Close();
            actualizar_Df();
        }

        protected void Bdsalir_Click(object sender, EventArgs e)
        {
            Response.Redirect("inicio.aspx");
        }

    }
}