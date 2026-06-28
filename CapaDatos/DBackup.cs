using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
namespace CapaDatos
{
   public class DBackup
    {
        SqlCommand Sqlcmd;
        SqlConnection SqlCn;
        DataTable tablaResultados;
        string resp;

        public string sp_Backup_Registrar(string codigousuario, string tipoAccion, string NombreBakcup, string descripcion)
        {
            //tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;
                SqlCn.Open();

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Backup_Registrar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@CodigoUsuario", codigousuario);
                Sqlcmd.Parameters.AddWithValue("@Tipo_Accion", tipoAccion);
                Sqlcmd.Parameters.AddWithValue("@Nombre_Backup", NombreBakcup);
                Sqlcmd.Parameters.AddWithValue("@Descripcion", descripcion);

                resp = GenerarBackUp(NombreBakcup);

                if (resp == "ok") 
                {
                    resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo registrar";
                }

               
            }

            catch (Exception ex)
            {
                resp = ex.Message;
            }
            return resp;

        }

        public string sp_Bakup_ObtenerNombreCopia()
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;
                SqlCn.Open();

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Bakup_ObtenerNombreCopia";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                SqlParameter ParidPlan = new SqlParameter();
                ParidPlan.ParameterName = "@nombreArchivo";
                ParidPlan.SqlDbType = SqlDbType.VarChar;
                ParidPlan.Size = 200;
                ParidPlan.Direction = ParameterDirection.Output;
                Sqlcmd.Parameters.Add(ParidPlan);

                Sqlcmd.ExecuteNonQuery();// >= 1 ? "ok" : "No se pudo registrar";

                //if (resp.Equals("ok"))
                //{
                resp = Sqlcmd.Parameters["@nombreArchivo"].Value.ToString();
                // }


            }
            catch (Exception ex)
            {
                resp = ex.Message;
            }
            return resp;
        }


        public string GenerarBackUp(string direccionn)
        {
            SqlConnection SqlConexion = new SqlConnection();
            SqlCommand SqlComando = new SqlCommand();
            try
            {
                SqlConexion.ConnectionString = Conexion.CnMaster;
                SqlConexion.Open();


                SqlComando.Connection = SqlConexion;
                SqlComando.CommandText = "GenerarBackUpCreditos";
                SqlComando.CommandType = CommandType.StoredProcedure;

                SqlParameter parDireccion = new SqlParameter();
                parDireccion.ParameterName = "@direccion";
                parDireccion.SqlDbType = SqlDbType.VarChar;
                parDireccion.Value = @direccionn;
                SqlComando.Parameters.Add(parDireccion);

                SqlParameter ParidPlan = new SqlParameter();
                ParidPlan.ParameterName = "@respuesta";
                ParidPlan.SqlDbType = SqlDbType.VarChar;
                ParidPlan.Size = 10;
                ParidPlan.Direction = ParameterDirection.Output;
                SqlComando.Parameters.Add(ParidPlan);

                SqlComando.ExecuteNonQuery();
                resp = SqlComando.Parameters["@respuesta"].Value.ToString();
            }

            catch (Exception ex)
            {
                resp = ex.Message;
            }

            finally
            {
                SqlConexion.Close();
            }

            return resp;
        }


        public DataTable sp_Backup_CargarRegistros(string TextoBuscar, string campo, string estado)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();
            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Backup_CargarRegistros";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@texto", TextoBuscar);
                Sqlcmd.Parameters.AddWithValue("@campo", campo);
                Sqlcmd.Parameters.AddWithValue("@estado", estado);

                SqlDataAdapter SqlDat = new SqlDataAdapter(Sqlcmd);
                SqlDat.Fill(tablaResultados);
            }
            catch (Exception)
            {
                tablaResultados = null;
            }
            return tablaResultados;

        }


        public DataTable sp_Backup_Reporte(string texto, string campo, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Backup_Reporte";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@campo", campo);
                Sqlcmd.Parameters.AddWithValue("@texto", texto);
                Sqlcmd.Parameters.AddWithValue("@estado", estado);
                Sqlcmd.Parameters.AddWithValue("@FechaIncial", fechainicial);
                Sqlcmd.Parameters.AddWithValue("@FechaFinal", fechaFinal);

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
