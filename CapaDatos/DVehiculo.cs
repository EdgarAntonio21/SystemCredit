
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System.Data;
using System.Data.SqlClient;

namespace CapaDatos
{
  public  class DVehiculo
    {
        SqlCommand Sqlcmd;
        SqlConnection SqlCn;
        SqlTransaction Sqltra;
        DataTable tablaResultados;



        public string sp_Vehiculo_Registrar(string codigoTipoVehiculo,string matricula, string marca, string modelo, string color, string chasis, string precio, string descripcion)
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
                Sqlcmd.CommandText = "sp_Vehiculo_Registrar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@CodigoTipoVehiculo", codigoTipoVehiculo);
                Sqlcmd.Parameters.AddWithValue("@Matricula", matricula);
                Sqlcmd.Parameters.AddWithValue("@Marca", marca);
                Sqlcmd.Parameters.AddWithValue("@Modelo", modelo);
                Sqlcmd.Parameters.AddWithValue("@Color", color);
                Sqlcmd.Parameters.AddWithValue("@Chasis", chasis);
                Sqlcmd.Parameters.AddWithValue("Precio", precio);
                Sqlcmd.Parameters.AddWithValue("@Descripcion", descripcion);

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

        public string sp_Vehiculo_Editar(string codigoTipoVehiculo, string codigo,string matricula, string marca, string modelo, string color, string chasis, string precio, string descripcion)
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
                Sqlcmd.CommandText = "sp_Vehiculo_Editar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@CodigoTipoVehiculo", codigoTipoVehiculo);
                Sqlcmd.Parameters.AddWithValue("@Codigo", codigo);
                Sqlcmd.Parameters.AddWithValue("@Matricula", matricula);
                Sqlcmd.Parameters.AddWithValue("@Marca", marca);
                Sqlcmd.Parameters.AddWithValue("@Modelo", modelo);
                Sqlcmd.Parameters.AddWithValue("@Color", color);
                Sqlcmd.Parameters.AddWithValue("@Chasis", chasis);
                Sqlcmd.Parameters.AddWithValue("Precio", precio);
                Sqlcmd.Parameters.AddWithValue("@Descripcion", descripcion);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo editar";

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

        public string sp_Vehiculo_Eliminar(string codigo)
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
                Sqlcmd.CommandText = "sp_Vehiculo_Eliminar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigo", codigo);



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

        public string sp_Vehiculo_CambiarEstado(string codigo, string estado)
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
                Sqlcmd.CommandText = "sp_Vehiculo_CambiarEstado";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigo", codigo);
                Sqlcmd.Parameters.AddWithValue("@estado", estado);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo cambiar es estado";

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

        public DataTable sp_Vehiculo_Listar(string texto, string campo, string estado)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Vehiculo_Listar";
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



        public DataTable sp_Vehiculo_Reporte(string texto, string campo, string estado, DateTime fechaInicio, DateTime fechaFin)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Vehiculo_Reporte";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@campo", campo);
                Sqlcmd.Parameters.AddWithValue("@texto", texto);
                Sqlcmd.Parameters.AddWithValue("@estado", estado);
                Sqlcmd.Parameters.AddWithValue("@FechaIncial", fechaInicio);
                Sqlcmd.Parameters.AddWithValue("@FechaFinal", fechaFin);

                SqlDataAdapter SqlDat = new SqlDataAdapter(Sqlcmd);
                SqlDat.Fill(tablaResultados);
            }
            catch (Exception)
            {
                tablaResultados = null;
            }
            return tablaResultados;

        }




        /*##############################################################################*/

        public DataTable sp_Vehiculo_Listar_TipoVehiculo()
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Vehiculo_Listar_TipoVehiculo";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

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
