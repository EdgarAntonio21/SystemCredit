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
   public class DTipoCredito
    {

        SqlCommand Sqlcmd;
        SqlConnection SqlCn;
        SqlTransaction Sqltra;
        DataTable tablaResultados;

        int codigoTipoCredito;
        int codigoRequisito;


        public string sp_TipoCredito_Registrar(string nombre, string descripcion, DataGridView detalle)
        {
            string resp = "";
            try
            {

                SqlCn = new SqlConnection();
                Sqlcmd = new SqlCommand();

                SqlCn.ConnectionString = Conexion.cn;
                SqlCn.Open();

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_TipoCredito_Registrar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                SqlParameter ParidPlan = new SqlParameter();
                ParidPlan.ParameterName = "@codigoTipoCredito";
                ParidPlan.SqlDbType = SqlDbType.Int;
                ParidPlan.Direction = ParameterDirection.Output;
                Sqlcmd.Parameters.Add(ParidPlan);

                Sqlcmd.Parameters.AddWithValue("@nombre", nombre);
                Sqlcmd.Parameters.AddWithValue("@Descripcion", descripcion);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo registrar";


                if (resp.Equals("ok"))
                {
                    this.codigoTipoCredito = Convert.ToInt32(Sqlcmd.Parameters["@codigoTipoCredito"].Value);

                    foreach (DataGridViewRow fila in detalle.Rows)
                    {

                        this.codigoRequisito = Convert.ToInt32(fila.Cells["DataCodigoRequisito"].Value.ToString());

                        resp = sp_TipoCredito_Detalle_Registrar(this.codigoTipoCredito, this.codigoRequisito, SqlCn);

                        if (resp != "ok")
                        {
                            break;
                        }
                    }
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


        public string sp_TipoCredito_Detalle_Registrar(int codigoTipocredito, int codigoRequisito, SqlConnection conex)
        {
            string resp = "";
            try
            {

                Sqlcmd = new SqlCommand();

                Sqlcmd.Connection = conex;
                Sqlcmd.CommandText = "sp_TipoCredito_Detalle_Registrar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigoTipoCredito", codigoTipocredito);
                Sqlcmd.Parameters.AddWithValue("@codigoRequisito", codigoRequisito);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo editar";
              
            }

            catch (Exception ex)
            {
                resp = ex.Message;

            }
           
            return resp;
        }

        public string sp_TipoCredito_Detalle_Editar(int codigoTipocredito, int codigoRequisito, SqlConnection conex)
        {
            string resp = "";
            try
            {

                Sqlcmd = new SqlCommand();

                Sqlcmd.Connection = conex;
                Sqlcmd.CommandText = "sp_TipoCredito_Detalle_Editar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigoTipoCredito", codigoTipocredito);
                Sqlcmd.Parameters.AddWithValue("@codigoRequisito", codigoRequisito);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo editar";

            }

            catch (Exception ex)
            {
                resp = ex.Message;

            }

            return resp;
        }

        public DataTable sp_TipoCredito_Detalle_Listar(string codigoTipoCredito)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_TipoCredito_Detalle_Listar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigoTipoCredito", codigoTipoCredito);

                SqlDataAdapter SqlDat = new SqlDataAdapter(Sqlcmd);
                SqlDat.Fill(tablaResultados);
            }
            catch (Exception)
            {
                tablaResultados = null;
            }
            return tablaResultados;

        }





        public string sp_TipoCredito_Editar( string codigo ,string nombre, string descripcion, DataGridView detalle)
        {
            string resp = "";
            try
            {

                SqlCn = new SqlConnection();
                Sqlcmd = new SqlCommand();

                SqlCn.ConnectionString = Conexion.cn;
                SqlCn.Open();

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_TipoCredito_Editar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigo", codigo);
                Sqlcmd.Parameters.AddWithValue("@nombre", nombre);
                Sqlcmd.Parameters.AddWithValue("@descripcion", descripcion);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo registrar";

                if (resp.Equals("ok"))
                {
                    int codigoTipoCredito = Convert.ToInt32(codigo);

                    foreach (DataGridViewRow fila in detalle.Rows)
                    {
                        this.codigoRequisito = Convert.ToInt32(fila.Cells["DataCodigoRequisito"].Value.ToString());
                       

                        resp = sp_TipoCredito_Detalle_Editar(codigoTipoCredito, this.codigoRequisito, SqlCn);

                        if (resp != "ok")
                        {
                            break;
                        }
                    }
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


        public string sp_TipoCredito_Eliminar(string codigo)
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
                Sqlcmd.CommandText = "sp_TipoCredito_Eliminar";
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



        public string sp_TipoCredito_CambioEstado(string codigo, string estado)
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
                Sqlcmd.CommandText = "sp_TipoCredito_CambioEstado";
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



        public DataTable sp_TipoCredito_Listar(string texto, string campo, string estado)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_TipoCredito_Listar";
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
    }
}
