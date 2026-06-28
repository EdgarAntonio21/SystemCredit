using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;


namespace CapaDatos
{
  public  class DPermisos
    {

        SqlCommand Sqlcmd;
        SqlConnection SqlCn;
        SqlTransaction Sqltra;
        DataTable tablaResultados;

        public string sp_Permiso_Editar(DataTable permisos)
        {
            string resp = "";
            try
            {

                SqlCn = new SqlConnection();
                Sqlcmd = new SqlCommand();

                SqlCn.ConnectionString = Conexion.cn;
                SqlCn.Open();
                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Permiso_Editar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                foreach (DataRow fila in permisos.Rows)
                {
                    string f = fila["Codigo"].ToString();

                    Sqlcmd.Parameters.AddWithValue("@CodigoPermiso", fila["Codigo"].ToString());
                    Sqlcmd.Parameters.AddWithValue("@NombreGestion", fila["NombreGestion"].ToString());
                    Sqlcmd.Parameters.AddWithValue("@Valor", fila["Valor"].ToString());
                    Sqlcmd.Parameters.AddWithValue("@Registrar", fila["Registrar"].ToString());
                    Sqlcmd.Parameters.AddWithValue("@Editar", fila["Editar"].ToString());
                    Sqlcmd.Parameters.AddWithValue("@CambiarEstado", fila["CambiarEstado"].ToString());
                    Sqlcmd.Parameters.AddWithValue("@Eliminar", fila["Eliminar"].ToString());
                    Sqlcmd.Parameters.AddWithValue("@Consultar", fila["Consultar"].ToString());
                    Sqlcmd.Parameters.AddWithValue("@Informe", fila["Informe"].ToString());
                    Sqlcmd.Parameters.AddWithValue("@Anular", fila["Anular"].ToString());

                    resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo Modificar";

                    if (resp.Equals("ok"))
                    {
                        Sqlcmd.Parameters.Clear();//Limpia los objetos ya registrados en la BD.
                    }
                    else
                    {
                        break;
                    }

                }


                //foreach (TreeNode nodo in Paramtetros.Nodes[0].Nodes)
                //{

                //    //Sqlcmd.Parameters.AddWithValue("@CodigoCargo", CodigoCargo);
                //    //Sqlcmd.Parameters.AddWithValue("@NombreGestion", Paramtetros.Nodes[0].Text);
                //    //Sqlcmd.Parameters.AddWithValue("@Valor", (Paramtetros.Nodes[0].Checked == true) ? "1" : "0");
                //    //Sqlcmd.Parameters.AddWithValue("@Registrar", (nodo.Checked == true) ? "1" : "");
                //    //Sqlcmd.Parameters.AddWithValue("@Editar", (nodo.Checked == true) ? "1" : ""););
                //    //Sqlcmd.Parameters.AddWithValue("@CambiarEstado", (nodo.Checked == true) ? "1" : ""););
                //    //Sqlcmd.Parameters.AddWithValue("@Eliminar", (nodo.Checked == true) ? "1" : ""););
                //    //Sqlcmd.Parameters.AddWithValue("@Consultar", CodigoCargo);
                //    //Sqlcmd.Parameters.AddWithValue("@Informe", CodigoCargo);
                //    //Sqlcmd.Parameters.AddWithValue("@Anular", CodigoCargo);

                //    string nombre = nodo.Text;
                //    string valor = nodo.Checked.ToString();
                //}




            }

            catch (Exception ex)
            {
                resp = ex.Message;

            }
            finally
            {
                if (SqlCn.State == ConnectionState.Open)
                    SqlCn.Close();
            }
            return resp;
        }


        public DataTable sp_Permiso_Listar(string codCargo)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Permiso_Listar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@cargo", codCargo);

                SqlDataAdapter SqlDat = new SqlDataAdapter(Sqlcmd);
                SqlDat.Fill(tablaResultados);
            }
            catch (Exception)
            {
                tablaResultados = null;
            }
            return tablaResultados;

        }

    }
}
