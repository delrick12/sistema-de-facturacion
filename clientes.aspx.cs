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
    public partial class clientes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           actualizar();
        }

        protected void actualizar()
        {
            string constr = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("select id, nombre, direccion, telefono from Cliente"))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter())
                    {
                        cmd.Connection = con;
                        sda.SelectCommand = cmd;
                        using (DataTable dt = new DataTable())
                        {
                            sda.Fill(dt);
                            GridViewclientes.DataSource = dt;
                            GridViewclientes.DataBind();
                           
                        }
                    }
                }
            }
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            String s = System.Configuration.ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conexion = new SqlConnection(s);
            conexion.Open();
            SqlCommand comando = new SqlCommand(" INSERT INTO Cliente (nombre, direccion, telefono) VALUES('" + txtnombre.Text + "', '" + Txtdireccion.Text + "','" + TxtTelefono.Text + "')", conexion);
            comando.ExecuteNonQuery();
            conexion.Close();
            actualizar();
        }

        protected void btnborrar_Click(object sender, EventArgs e)
        {
            String s = System.Configuration.ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conexion = new SqlConnection(s);
            conexion.Open();
            SqlCommand comando = new SqlCommand(" delete Cliente where id = '" + txtcodigo.Text + "'", conexion);
            comando.ExecuteNonQuery();
            conexion.Close();
            actualizar();
        }

        protected void btnmodificar_Click(object sender, EventArgs e)
        {

            String s = System.Configuration.ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conexion = new SqlConnection(s);
            conexion.Open();
            SqlCommand comando = new SqlCommand("UPDATE Cliente SET nombre = '" + txtnombre.Text + "', direccion = '" + Txtdireccion.Text + "', telefono = '" + TxtTelefono.Text + "' WHERE id = '" + txtcodigo.Text + "'", conexion);
            comando.ExecuteNonQuery();
            conexion.Close();
            actualizar();
        }

        protected void bsalir_Click(object sender, EventArgs e)
        {
            Response.Redirect("inicio.aspx");
        }
    }
}