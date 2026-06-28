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
  public  class DContrato
    {
        SqlCommand Sqlcmd;
        SqlConnection SqlCn;
        SqlTransaction Sqltra;
        DataTable tablaResultados;

        int codigoCredito;
        int codigoPlanPago;


        public string sp_Credito_Registrar(string CodigoSolicitud, string codigUsuario, string nroContrato, string monto,
            string cuotaInicial, string saldo, string formaPago, string cantidadCuotas,
            DateTime fechaInicio, DataGridView datadetalle)
        {
            string resp = "";
            try
            {

                SqlCn = new SqlConnection();
                Sqlcmd = new SqlCommand();

                SqlCn.ConnectionString = Conexion.cn;
                SqlCn.Open();


                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Contrato_Registrar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                SqlParameter ParidPlan = new SqlParameter();
                ParidPlan.ParameterName = "@codigContrato";
                ParidPlan.SqlDbType = SqlDbType.Int;
                ParidPlan.Direction = ParameterDirection.Output;
                Sqlcmd.Parameters.Add(ParidPlan);

                Sqlcmd.Parameters.AddWithValue("@codigoSolicitud", CodigoSolicitud);
                Sqlcmd.Parameters.AddWithValue("@CodigoUsuario", codigUsuario);
                Sqlcmd.Parameters.AddWithValue("@nroContrato", nroContrato);     
                Sqlcmd.Parameters.AddWithValue("@Monto_Total", monto);
                Sqlcmd.Parameters.AddWithValue("@Cuota_Inicial", cuotaInicial);
                Sqlcmd.Parameters.AddWithValue("@Saldo", saldo);
                Sqlcmd.Parameters.AddWithValue("@Forma_Pago", formaPago);
                Sqlcmd.Parameters.AddWithValue("@Cantidad_Cuotas", cantidadCuotas);
                Sqlcmd.Parameters.AddWithValue("@fechaInicio", fechaInicio);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo registrar el credito.";

                if (resp.Equals("ok"))
                {
                    this.codigoCredito = Convert.ToInt32(Sqlcmd.Parameters["@codigContrato"].Value);


                    foreach (DataGridViewRow fila in datadetalle.Rows)
                    {
                        resp = sp_PlanPagoDetalle_Registrar(
                             this.codigoCredito,
                             fila.Cells["Nro"].Value.ToString(),
                             fila.Cells["DataFecha"].Value.ToString(),
                             fila.Cells["DataCuota"].Value.ToString(),
                             fila.Cells["DataInteresPorcentaje"].Value.ToString(),
                             fila.Cells["DataInteresBolivianos"].Value.ToString(),
                             fila.Cells["DataCuotaTotal"].Value.ToString(),
                             fila.Cells["DataBalance"].Value.ToString(),
                             fila.Cells["DataEstado"].Value.ToString(),
                             ref SqlCn);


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



        public string sp_PlanPagoDetalle_Registrar(int codigoContrato, string nroCuota, string fecha, string cuota, string interes, string interesBs, string cuotaTotal, string balance, string estado, ref SqlConnection conex)
        {
            string resp = "";
            try
            {

                Sqlcmd = new SqlCommand();

                Sqlcmd.Connection = conex;
                Sqlcmd.CommandText = "sp_PlanPagoDetalle_Registrar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@CodigoContrato", codigoContrato);
                Sqlcmd.Parameters.AddWithValue("@Nro_Cuota", nroCuota);
                Sqlcmd.Parameters.AddWithValue("@Fecha_Pago", fecha);
                Sqlcmd.Parameters.AddWithValue("@Cuota", cuota);
                Sqlcmd.Parameters.AddWithValue("@Balance", balance);
                Sqlcmd.Parameters.AddWithValue("@Estado", estado);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo registrar el detalle del plan de pago.";


            }

            catch (Exception ex)
            {
                resp = ex.Message;

            }

            return resp;
        }






        string sp_PlanPago_Registrar(int codigoCredito, string codigUsuario, string monto, string cuotaInicial, string saldo, string formaPago, string cantidadCuotas, string mora, string interes,  DateTime fechaInicio, DataGridView dataDetalle ,ref SqlConnection conex)
        {
            string resp = "";
            try
            {

                Sqlcmd = new SqlCommand();

                Sqlcmd.Connection = conex;
                Sqlcmd.CommandText = "sp_PlanPago_Registrar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                SqlParameter ParidPlan = new SqlParameter();
                ParidPlan.ParameterName = "@codigoPlanPago";
                ParidPlan.SqlDbType = SqlDbType.Int;
                ParidPlan.Direction = ParameterDirection.Output;
                Sqlcmd.Parameters.Add(ParidPlan);

                Sqlcmd.Parameters.AddWithValue("@codigoContrato", codigoCredito);
                Sqlcmd.Parameters.AddWithValue("@codigoUsuario", codigUsuario);
                Sqlcmd.Parameters.AddWithValue("@Monto_Total", monto);
                Sqlcmd.Parameters.AddWithValue("@Cuota_Inicial", cuotaInicial);
                Sqlcmd.Parameters.AddWithValue("@Saldo", saldo);
                Sqlcmd.Parameters.AddWithValue("@Forma_Pago", formaPago);
                Sqlcmd.Parameters.AddWithValue("@Cantidad_Cuotas", cantidadCuotas);
                Sqlcmd.Parameters.AddWithValue("@Mora", mora);
                Sqlcmd.Parameters.AddWithValue("@interes", interes);
                Sqlcmd.Parameters.AddWithValue("@fechaInicio", fechaInicio);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo registrar el plan de pago.";

                if (resp.Equals("ok"))
                {
                    this.codigoPlanPago = Convert.ToInt32(Sqlcmd.Parameters["@codigoPlanPago"].Value);

                   
                }
                
            }

            catch (Exception ex)
            {
                resp = ex.Message;

            }

            return resp;
        }



        public string sp_Credito_Anular(string codigoContrato)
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
                Sqlcmd.CommandText = "sp_Contrato_Anular";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigContrato", codigoContrato);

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




        public string sp_Credito_Eliminar(string codigoContrato, string codigoSolicitud, string codigoVehiculo, string codiogCliente)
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
                Sqlcmd.CommandText = "sp_Contrato_Eliminar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigoContrato", codigoContrato);
                Sqlcmd.Parameters.AddWithValue("@codigoSolicitud", codigoSolicitud);
                Sqlcmd.Parameters.AddWithValue("@codigoVehiculo", codigoVehiculo);
                Sqlcmd.Parameters.AddWithValue("@codigoCliente", codiogCliente);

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


        public DataTable sp_Credito_Listar(string texto, string campo, string estado)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Contrato_Listar";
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



        public DataTable sp_Credito_CargarDetalle(string codigoPlanPago)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Contrato_CargarDetalle";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigoContrato", codigoPlanPago);

                SqlDataAdapter SqlDat = new SqlDataAdapter(Sqlcmd);
                SqlDat.Fill(tablaResultados);
            }
            catch (Exception)
            {
                tablaResultados = null;
            }
            return tablaResultados;

        }


        public string sp_Credito_Validar_NroContrato(string nrocontato)
        {
            string resp = "";
            try
            {

                SqlCn = new SqlConnection();
                Sqlcmd = new SqlCommand();

                SqlCn.ConnectionString = Conexion.cn;
                SqlCn.Open();

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Credito_Validar_NroContrato";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@nroContrato", nrocontato);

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


        public DataTable sp_Contrato_Reporte(string texto, string campo, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Contrato_Reporte";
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


        public DataTable sp_Contrato_Reporte_Detalle(string codigoContrato)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Contrato_Reporte_Detalle";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigoContrato", codigoContrato);

                SqlDataAdapter SqlDat = new SqlDataAdapter(Sqlcmd);
                SqlDat.Fill(tablaResultados);
            }
            catch (Exception)
            {
                tablaResultados = null;
            }
            return tablaResultados;

        }
        /*###########################################################################*/

        public DataTable sp_Credito_ValidarEntregaMotorizado(string codigoContrato)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Contrato_ValidarEntregaMotorizado";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@CodigoContrato", codigoContrato);

                SqlDataAdapter SqlDat = new SqlDataAdapter(Sqlcmd);
                SqlDat.Fill(tablaResultados);
            }
            catch (Exception)
            {
                tablaResultados = null;
            }
            return tablaResultados;

        }


        public DataTable sp_Credito_ValidarPagosCuota_Vigente(string codigoContrato)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Credito_ValidarPagosCuota_Vigente";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@CodigoContrato", codigoContrato);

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
