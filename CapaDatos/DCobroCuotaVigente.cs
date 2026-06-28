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
  public  class DCobroCuotaVigente
    {
        SqlCommand Sqlcmd;
        SqlConnection SqlCn;
        SqlTransaction Sqltra;
        DataTable tablaResultados;

        private string resp = "";

        //public int CodigoPagoCredito;
        
        public string CodigoContrato;
        public string CodigoAbrirCaja;
        public string CodigoUsuario;

        public decimal Apagar;
        public decimal PagoOCon;
        public decimal Cambio;
        public string nroRecibo;
        //public int CodigoAperturaCierre;
        //public int CodigoDetalle;

        public string ci;
        public string nombre;
        public string apellido;



        public DataTable sp_CobroCuotaVigente_CargarDetallePlanPago(string CodigoContrato)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_CobroCuotaVigente_CargarDetallePlanPago";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@CodigoContrato", CodigoContrato);

                SqlDataAdapter SqlDat = new SqlDataAdapter(Sqlcmd);
                SqlDat.Fill(tablaResultados);
            }
            catch (Exception)
            {
                tablaResultados = null;
            }
            return tablaResultados;

        }



        public string sp_PagoCredito_Registrar(DCobroCuotaVigente pago, DataGridView CuotasDetalle)
        {
            try
            {
                SqlCn = new SqlConnection();
                Sqlcmd = new SqlCommand();

                SqlCn.ConnectionString = Conexion.cn;
                SqlCn.Open();
                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Cobro_CuotaVig_Registrar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                SqlParameter ParidPlan = new SqlParameter();
                ParidPlan.ParameterName = "@codigoCobro";
                ParidPlan.SqlDbType = SqlDbType.Int;
                ParidPlan.Direction = ParameterDirection.Output;
                Sqlcmd.Parameters.Add(ParidPlan);

                Sqlcmd.Parameters.AddWithValue("@CodigoContrato", pago.CodigoContrato);
                Sqlcmd.Parameters.AddWithValue("@CodigoUsuario", pago.CodigoUsuario);
                Sqlcmd.Parameters.AddWithValue("@CodigoAbrirCaja", pago.CodigoAbrirCaja);
                Sqlcmd.Parameters.AddWithValue("@Nro_Recibo", pago.nroRecibo);
                Sqlcmd.Parameters.AddWithValue("@Monto_Cuota", pago.Apagar);// Toma el valor del campo "A_pagar" ya que no habra pagos de mora.
                Sqlcmd.Parameters.AddWithValue("@A_Pagar", pago.Apagar);
                Sqlcmd.Parameters.AddWithValue("@Pago_con", pago.PagoOCon);
                Sqlcmd.Parameters.AddWithValue("@Cambio", pago.Cambio);
                Sqlcmd.Parameters.AddWithValue("@Nro_Documento", pago.ci);
                Sqlcmd.Parameters.AddWithValue("@Nombre", pago.nombre);
                Sqlcmd.Parameters.AddWithValue("@Apellido", pago.apellido);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo registrar";


                if (resp.Equals("ok"))
                {
                    string codigoCobro = Sqlcmd.Parameters["@codigoCobro"].Value.ToString();
                    /*############################################################################*/

                    foreach (DataGridViewRow fila in CuotasDetalle.Rows)
                    {
                        string CodigoDetalle = fila.Cells["Codigo"].Value.ToString();//CodigoDetalle

                        resp = sp_PagoCredito_Detalle(codigoCobro, CodigoDetalle, pago.nroRecibo);

                        if (resp != "ok")
                            break;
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


        string sp_PagoCredito_Detalle(string CodigoCobro, string CodigoDetallePlanPago, string NroRecibo)
        {
            try
            {
                SqlCn = new SqlConnection();
                Sqlcmd = new SqlCommand();

                SqlCn.ConnectionString = Conexion.cn;
                SqlCn.Open();
                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Cobro_CuotaVig_Registrar_Detalle";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigoCobro", CodigoCobro);
                Sqlcmd.Parameters.AddWithValue("@CodigoDetallePlanPago", CodigoDetallePlanPago);
                Sqlcmd.Parameters.AddWithValue("@Nro_Recibo", NroRecibo);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo registrar";
            }
            catch (Exception ex)
            {

                resp = ex.Message;
            }
            return resp;
        }




        public DataTable sp_Cobro_CuotaVig_Listar(string texto, string campo, string estado)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Cobro_CuotaVig_Listar";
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


        public DataTable sp_Cobro_CuotaVig_Detalle_Listar(string CodigoCobro)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Cobro_CuotaVig_Detalle_Listar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@CodigoCobro", CodigoCobro);

                SqlDataAdapter SqlDat = new SqlDataAdapter(Sqlcmd);
                SqlDat.Fill(tablaResultados);
            }
            catch (Exception)
            {
                tablaResultados = null;
            }
            return tablaResultados;

        }







        public string sp_CobroCuotaVigente_Anular(string codigoCobro, DataGridView CuotasDetalle)
        {
            try
            {
                SqlCn = new SqlConnection();
                Sqlcmd = new SqlCommand();

                SqlCn.ConnectionString = Conexion.cn;
                SqlCn.Open();
                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_CobroCuotaVigente_Anular";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigoCobro", codigoCobro);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo registrar";

                if (resp.Equals("ok"))
                {             
                    foreach (DataGridViewRow fila in CuotasDetalle.Rows)
                    {
                        resp = sp_CobroCuotaVigente_Anular_Detalle(fila.Cells["Codigo"].Value.ToString());//CodigoDetalle.

                        if (resp != "ok")
                            break;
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


        string sp_CobroCuotaVigente_Anular_Detalle(string CodigoDetalle)
        {
            try
            {
                SqlCn = new SqlConnection();
                Sqlcmd = new SqlCommand();

                SqlCn.ConnectionString = Conexion.cn;
                SqlCn.Open();
                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_CobroCuotaVigente_Anular_Detalle";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigoDetalle", CodigoDetalle);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo registrar";
            }
            catch (Exception ex)
            {

                resp = ex.Message;
            }
            return resp;
        }




        public string sp_CobroCuotaVigente_Anular_Eliminar(string codigoCobro)
        {
            try
            {
                SqlCn = new SqlConnection();
                Sqlcmd = new SqlCommand();

                SqlCn.ConnectionString = Conexion.cn;
                SqlCn.Open();
                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_CobroCuotaVigente_Anular_Eliminar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigoCobro", codigoCobro);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo registrar";
            }
            catch (Exception ex)
            {

                resp = ex.Message;
            }
            return resp;
        }



        public DataTable sp_Cobro_CuotaVig_Reporte(string texto, string campo, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Cobro_CuotaVig_Reporte";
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
