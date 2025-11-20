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
    public partial class facturacion : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
      
            
          actualizar_f();
           

        }
        protected void actualizar_f()
        {
            string constr = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("select id, fecha, cajero, idCliente from Factura"))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter())
                    {
                        cmd.Connection = con;
                        sda.SelectCommand = cmd;
                        using (DataTable dt = new DataTable())
                        {
                            sda.Fill(dt);
                            GridViewF1.DataSource = dt;
                            GridViewF1.DataBind();
                        }
                    }
                }
            }
        }

        protected void bfAgregar_Click(object sender, EventArgs e)
        {
            String s = System.Configuration.ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conexion = new SqlConnection(s);
            conexion.Open();
            SqlCommand comando = new SqlCommand(" INSERT INTO Factura (cajero, idCliente) VALUES('" + txtcajero.Text + "','" + txtidcliente.Text + "')", conexion);
            comando.ExecuteNonQuery();
            conexion.Close();
            actualizar_f();
        }

        protected void bfborrar_Click(object sender, EventArgs e)
        {
            String s = System.Configuration.ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conexion = new SqlConnection(s);
            conexion.Open();
            SqlCommand comando = new SqlCommand(" delete Factura where id = '" + Txtfactura.Text + "'", conexion);
            comando.ExecuteNonQuery();
            conexion.Close();
            actualizar_f();
        }

        protected void bfmodificar_Click(object sender, EventArgs e)
        {
            String s = System.Configuration.ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conexion = new SqlConnection(s);
            conexion.Open();
            SqlCommand comando = new SqlCommand("UPDATE Factura SET cajero = '" + txtcajero.Text + "', idCliente = '" + txtidcliente.Text+ "' WHERE id = '" + Txtfactura.Text + "'", conexion);
            comando.ExecuteNonQuery();
            conexion.Close();
            actualizar_f();
        }

        protected void bfsalir_Click(object sender, EventArgs e)
        {
            Response.Redirect("inicio.aspx");
        }
    }

}