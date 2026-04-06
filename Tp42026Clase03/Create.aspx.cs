using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Tp42026Clase03
{
    public partial class Create : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) {
                CargarTiposUsuarios();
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

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (TextBox1.Text != string.Empty && TextBox2.Text != string.Empty) {
                string cadenaConexion = System.Configuration.ConfigurationManager.ConnectionStrings["cadena"].ConnectionString;
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    int cantidadAgregada = 0;
                    conexion.Open();
                    string consulta = "INSERT INTO Usuarios (Username, Password, IdUsuarioTipo) VALUES (@Nombre, @Contraseña, @UsuarioTipoId)";
                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@Nombre", TextBox1.Text);
                        comando.Parameters.AddWithValue("@Contraseña", TextBox2.Text);
                        comando.Parameters.AddWithValue("@UsuarioTipoId", DropDownList1.SelectedValue);
                        cantidadAgregada = comando.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}