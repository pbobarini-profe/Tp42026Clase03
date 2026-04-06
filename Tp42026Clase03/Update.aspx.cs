using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Tp42026Clase03
{
    public partial class Update : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarTiposUsuarios();
                CargarUsuarios();
            }
        }

        private void CargarTiposUsuarios()
        {
            string cadenaConexion = System.Configuration.ConfigurationManager.ConnectionStrings["cadena"].ConnectionString;
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                conexion.Open();
                string consulta = "SELECT Id, Descripcion FROM UsuarioTipos";
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        DropDownList1.DataSource = lector;
                        DropDownList1.DataTextField = "Descripcion";
                        DropDownList1.DataValueField = "Id";
                        DropDownList1.DataBind();
                    }
                }

            }
        }

        private void CargarUsuarios()
        {
            string cadenaConexion = System.Configuration.ConfigurationManager.ConnectionStrings["cadena"].ConnectionString;
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                conexion.Open();
                string consulta = "SELECT Id, Username FROM Usuarios";
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        ListBox1.DataSource = lector;
                        ListBox1.DataTextField = "Username";
                        ListBox1.DataValueField = "Id";
                        ListBox1.DataBind();
                    }
                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (TextBox1.Text != string.Empty && TextBox2.Text != string.Empty)
            {
                string cadenaConexion = System.Configuration.ConfigurationManager.ConnectionStrings["cadena"].ConnectionString;
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    int cantidadModificada = 0;
                    conexion.Open();
                    string consulta = $"update Usuarios set Username = '{TextBox1.Text}'" +
                        $", Password  = '{TextBox2.Text}', " +
                       $"IdUsuarioTipo  = '{DropDownList1.SelectedValue}' where id = '{ListBox1.SelectedValue}'";
                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    {
                        cantidadModificada = comando.ExecuteNonQuery();
                    }
                }
                CargarUsuarios();
            }
        }

        protected void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string cadenaConexion = System.Configuration.ConfigurationManager.ConnectionStrings["cadena"].ConnectionString;
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                conexion.Open();
                string consulta = $"SELECT Id, Username, Password FROM Usuarios where id = '{ListBox1.SelectedValue}'";
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    SqlDataReader lector = comando.ExecuteReader();
                    if(lector.Read())
                    {
                        string id = lector["Id"].ToString();
                        string username = lector["Username"].ToString();
                        string password = lector["Password"].ToString();

                        TextBox1.Text = username;
                        TextBox2.Text = password;
                    }
                }
            }
        }
    }
}