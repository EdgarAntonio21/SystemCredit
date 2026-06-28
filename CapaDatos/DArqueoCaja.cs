using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;


namespace CapaDatos
{
   public class DArqueoCaja
    {
        SqlCommand Sqlcmd;
        SqlConnection SqlCn;
        SqlTransaction Sqltra;
        DataTable tablaResultados;
        private string resp = "";


        public string sp_ArqueoCaja_Cerrar(int CodigoAbrirCaja, string CodigoUsuario, decimal egreso, decimal cobroCuotas, decimal saldoInicial, decimal saldoTotal, string comentario, decimal pagosMora )
        {

            try
            {
                SqlCn = new SqlConnection();
                Sqlcmd = new SqlCommand();

                SqlCn.ConnectionString = Conexion.cn;
                SqlCn.Open();

                Sqltra = SqlCn.BeginTransaction();

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.Transaction = Sqltra;
                Sqlcmd.CommandText = "sp_ArqueoCaja_Cerrar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@CodigoAbrirCaja", CodigoAbrirCaja);
                Sqlcmd.Parameters.AddWithValue("@CodigoUsuario", CodigoUsuario);
                Sqlcmd.Parameters.AddWithValue("@egresoCaja", egreso);
                Sqlcmd.Parameters.AddWithValue("@CobrosMora_Caja", pagosMora);
                Sqlcmd.Parameters.AddWithValue("@saldoInicial", saldoInicial);
                Sqlcmd.Parameters.AddWithValue("@cobroCuotas", cobroCuotas);
                Sqlcmd.Parameters.AddWithValue("@Saldo_Total", saldoTotal);
                Sqlcmd.Parameters.AddWithValue("@Comentario", comentario);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo registrar";

                if (resp.Equals("ok"))
                {
                    Sqltra.Commit();
                }
                else
                {
                    Sqltra.Rollback();
                }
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


        public DataTable sp_ArqueoCaja_Listar(string texto, string campo, string estado)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_ArqueoCaja_Listar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@campo", campo);
                Sqlcmd.Parameters.AddWithValue("@texto", texto);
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


        public DataTable sp_ArqueoCaja_CajaAbierta(string codigoAperturaCierre)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_ArqueoCaja_CajaAbierta";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigoAbrirCaja", codigoAperturaCierre);

                SqlDataAdapter SqlDat = new SqlDataAdapter(Sqlcmd);
                SqlDat.Fill(tablaResultados);
            }
            catch (Exception)
            {
                tablaResultados = null;
            }
            return tablaResultados;

        }



        public DataTable sp_ArqueoCaja_Listar_Reporte(string texto, string campo, string estado, DateTime fechaInicial, DateTime fechaFinal)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_ArqueoCaja_Listar_Reporte";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@campo", campo);
                Sqlcmd.Parameters.AddWithValue("@texto", texto);
                Sqlcmd.Parameters.AddWithValue("@estado", estado);
                Sqlcmd.Parameters.AddWithValue("@FechaIncial", fechaInicial);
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
