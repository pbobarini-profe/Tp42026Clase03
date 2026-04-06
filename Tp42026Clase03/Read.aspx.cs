using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Tp42026Clase03
{
    public partial class Read : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            TableHeaderRow header = new TableHeaderRow();
            header.Cells.Add(new TableHeaderCell() { Text = "Id" });
            header.Cells.Add(new TableHeaderCell() { Text = "Username" });
            header.Cells.Add(new TableHeaderCell() { Text = "Password" });
            header.Cells.Add(new TableHeaderCell() { Text = "Tipo Usuario" });
            Table1.Rows.Add(header);

            string cadenaConexion = System.Configuration.ConfigurationManager.ConnectionStrings["cadena"].ConnectionString;
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                conexion.Open();
                string consulta = $@"select usuarios.id as idUsuario, username, password, idUsuarioTipo, descripcion from usuarios
                                    inner join UsuarioTipos on Usuarios.idUsuarioTipo = UsuarioTipos.id";
                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    SqlDataReader lector = comando.ExecuteReader();
                    while (lector.Read())
                    {
                        TableRow fila = new TableRow();

                        fila.Cells.Add(new TableCell() { Text = lector["idUsuario"].ToString() });
                        fila.Cells.Add(new TableCell() { Text = lector["username"].ToString() });
                        fila.Cells.Add(new TableCell() { Text = lector["password"].ToString() });
                        fila.Cells.Add(new TableCell() { Text = $"{lector["idUsuarioTipo"].ToString()} - {lector["descripcion"].ToString()}" });
                        Table1.Rows.Add(fila);
                    }
                }
            }


        }
    }
}