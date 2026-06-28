using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
namespace CapaDatos
{
   public class DAbrirCaja
    {

        SqlCommand Sqlcmd;
        SqlConnection SqlCn;
        SqlTransaction Sqltra;
        DataTable tablaResultados;

        private int _Codigo;
        // private string _Nombre;
        private string _Descripcion;
        private string _Estado;
        private string resp = "";

        public int Codigo_AperturaCierre;
        public DateTime Fecha_Cierre;
        public string Hora;
        public decimal Adicionar_Caja;
        public decimal Egresos_Caja;
        public decimal Desembolso_Caja;
        public decimal CobrosCuotas_Caja;
        public decimal Saldo_Total;

        public string NombrePc;


        public int CodigoUsuario;
        public decimal SaldoInicialCaja;
        public string Comentario;

        public string[] Billetes;


        #region propiedades
        public int Codigo
        {
            get { return _Codigo; }
            set { _Codigo = value; }
        }
        //public string Nombre
        //{
        //    get { return _Nombre; }
        //    set { _Nombre = value; }
        //}
        public string Descripcion
        {
            get { return _Descripcion; }
            set { _Descripcion = value; }
        }
        public string Estado
        {
            get { return _Estado; }
            set { _Estado = value; }
        }
        #endregion





        public string sp_AbrirCaja_Registrar(DAbrirCaja obj)
        {
            string CodigoAbrirCaja = "";
            try
            {

                SqlCn = new SqlConnection();
                Sqlcmd = new SqlCommand();

                SqlCn.ConnectionString = Conexion.cn;
                SqlCn.Open();

                Sqltra = SqlCn.BeginTransaction();

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.Transaction = Sqltra;
                Sqlcmd.CommandText = "sp_Caja_Abrir";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                SqlParameter ParidPlan = new SqlParameter();
                ParidPlan.ParameterName = "@CodigoAbrirCaja";
                ParidPlan.SqlDbType = SqlDbType.Int;
                ParidPlan.Direction = ParameterDirection.Output;
                Sqlcmd.Parameters.Add(ParidPlan);

                Sqlcmd.Parameters.AddWithValue("@CodigoCaja", obj.Codigo);
                Sqlcmd.Parameters.AddWithValue("@CodigoUsuario", obj.CodigoUsuario);
                Sqlcmd.Parameters.AddWithValue("@Monto", obj.SaldoInicialCaja);
                Sqlcmd.Parameters.AddWithValue("@comentario", obj.Comentario);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo registrar";

                if (resp.Equals("ok"))
                {
                    CodigoAbrirCaja = Sqlcmd.Parameters["@CodigoAbrirCaja"].Value.ToString();// devolvemos el "CodigoAbrirCaja"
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
            return CodigoAbrirCaja;
        }


        public DataTable sp_AbrirCaja_Listar(string texto, string campo, string estado)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_AbrirCaja_Listar";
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


        public string sp_AbrirCaja_Eliminar(string codigoAbrirCaja)
        {
            string resp = "";
            try
            {

                SqlCn = new SqlConnection();
                Sqlcmd = new SqlCommand();

                SqlCn.ConnectionString = Conexion.cn;
                SqlCn.Open();

                Sqltra = SqlCn.BeginTransaction();

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.Transaction = Sqltra;
                Sqlcmd.CommandText = "sp_AbrirCaja_Eliminar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigoAbrirCaja", codigoAbrirCaja);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo eliminar";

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

        public string sp_AbrirCaja_CambioEstado(string codigoAbrirCaja, string estado)
        {
            string resp = "";
            try
            {

                SqlCn = new SqlConnection();
                Sqlcmd = new SqlCommand();

                SqlCn.ConnectionString = Conexion.cn;
                SqlCn.Open();

                Sqltra = SqlCn.BeginTransaction();

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.Transaction = Sqltra;
                Sqlcmd.CommandText = "sp_AbrirCaja_CambioEstado";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigo", codigoAbrirCaja);
                Sqlcmd.Parameters.AddWithValue("@estado", estado);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo cambiar el estado.";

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



        /*########################################################################################*/

            //Metodo que verifica si hay una caja abierta con el usuario logeado.
        public string sp_Apertura_Cierre_Comprobar(string codigoUsuario)
        {
          
            try
            {
                resp = "";
                SqlCn = new SqlConnection();
                Sqlcmd = new SqlCommand();

                SqlCn.ConnectionString = Conexion.cn;
                SqlCn.Open();

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Apertura_Cierre_Comprobar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigoUsuario", codigoUsuario);

                resp = Sqlcmd.ExecuteScalar().ToString();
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

        public DataTable sp_AbrirCaja_ComprobarEgresosCobrosCuotas(string CodigoAbrirCaja)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_AbrirCaja_ComprobarEgresosCobrosCuotas";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@CodigoAbrirCaja", CodigoAbrirCaja);

                SqlDataAdapter SqlDat = new SqlDataAdapter(Sqlcmd);
                SqlDat.Fill(tablaResultados);
            }
            catch (Exception)
            {
                tablaResultados = null;
            }
            return tablaResultados;

        }



        public DataTable sp_AbrirCaja_Reporte(string texto, string campo, string estado, DateTime fechaInicial, DateTime fechaFinal)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_AbrirCaja_Reportes";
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
