using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;
using Microsoft.VisualBasic.Devices; // Recuerden agregar la referencia "Microsoft.VisualBasic".
using System.Drawing;

namespace CapaDatos
{
  public  class DSolicitudCredito
    {
        Computer mycomputer;// Así accederemos al "FileSystem"

        SqlCommand Sqlcmd;
        SqlConnection SqlCn;
        SqlTransaction Sqltra;
        DataTable tablaResultados;

        int codigoSolicitud;

        public string sp_Solicitud_Credito_Registrar(string codigoUsuario, string codigoCliente, string codigoVehiculo, string TipoCredito, string descripcion, DataGridView detalleRequisitos, DataGridView detalleGarentes)
        {
            PictureBox pictureBox = new PictureBox();
            string resp = "";
            try
            {
                SqlCn = new SqlConnection();
                Sqlcmd = new SqlCommand();

                SqlCn.ConnectionString = Conexion.cn;
                SqlCn.Open();

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Solicitud_Credito_Registrar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                SqlParameter ParidPlan = new SqlParameter();
                ParidPlan.ParameterName = "@codigoSolicitud";
                ParidPlan.SqlDbType = SqlDbType.Int;
                ParidPlan.Direction = ParameterDirection.Output;
                Sqlcmd.Parameters.Add(ParidPlan);


                Sqlcmd.Parameters.AddWithValue("@CodigoUsuario", codigoUsuario);
                Sqlcmd.Parameters.AddWithValue("@CodigoCliente", codigoCliente);
                Sqlcmd.Parameters.AddWithValue("@CodigoVehiculo", codigoVehiculo);
                Sqlcmd.Parameters.AddWithValue("@TipoCredito", TipoCredito);
                Sqlcmd.Parameters.AddWithValue("@Descripcion", descripcion);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo registrar";

                if (resp.Equals("ok"))
                {
                    this.codigoSolicitud = Convert.ToInt32(Sqlcmd.Parameters["@codigoSolicitud"].Value);

                    foreach (DataGridViewRow fila in detalleGarentes.Rows)
                    {                                             
                        resp = sp_Solicitud_Credito_Garantes_Registrar(this.codigoSolicitud, fila.Cells["DataCodigoGarante"].Value.ToString(), ref SqlCn);

                        if (resp != "ok")
                        {
                            break;
                        }
                        
                    }


                    foreach (DataGridViewRow fila2 in detalleRequisitos.Rows)
                    {
                        string codigoRequisito = fila2.Cells["DataCodigoRequisito"].Value.ToString();

                        string entrega = "";

                        if (Convert.ToBoolean(fila2.Cells["DataPresentado"].Value))
                        {
                            entrega = "S";
                        }
                        else
                        {
                            entrega = "N";
                        }
                   
                        resp = sp_Solicitud_Credito_Requisitos_Registrar(this.codigoSolicitud, codigoRequisito, entrega, ref SqlCn);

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


         string sp_Solicitud_Credito_Garantes_Registrar(int codigoSolicitud, string codigoGarante,ref  SqlConnection conex)
        {
            string resp = "";
            try
            {

                Sqlcmd = new SqlCommand();

                Sqlcmd.Connection = conex;
                Sqlcmd.CommandText = "sp_Solicitud_Credito_Garantes_Registrar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@CodigoSolicitud", codigoSolicitud);
                Sqlcmd.Parameters.AddWithValue("@codigoGarante", codigoGarante);              

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo registrar.";

            }

            catch (Exception ex)
            {
                resp = ex.Message;

            }

            return resp;
        }


         string sp_Solicitud_Credito_Requisitos_Registrar(int codigoSolicitud, string codigoRequisito, string entrega, ref SqlConnection conex)
        {
            string resp = "";
            try
            {

                Sqlcmd = new SqlCommand();

                Sqlcmd.Connection = conex;
                Sqlcmd.CommandText = "sp_Solicitud_Credito_Requisitos_Registrar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigoSolicitud", codigoSolicitud);
                Sqlcmd.Parameters.AddWithValue("@codigoRequisito", codigoRequisito);
                Sqlcmd.Parameters.AddWithValue("@entrega", entrega);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo editar";

            }

            catch (Exception ex)
            {
                resp = ex.Message;

            }

            return resp;
        }



        public string sp_Solicitud_Credito_Eliminar(string codigoSolicitud)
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
                Sqlcmd.CommandText = "sp_Solicitud_Credito_Eliminar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigoSolicitud", codigoSolicitud);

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



        public string sp_Solicitud_Credito_CambioEstado(string codigo, string estado)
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
                Sqlcmd.CommandText = "sp_Solicitud_Credito_CambioEstado";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigo", codigo);
                Sqlcmd.Parameters.AddWithValue("@estado", estado);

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



        public string sp_Solicitud_Credito_Aprobado_Registrar(string codigo, string estado)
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
                Sqlcmd.CommandText = "sp_Solicitud_Credito_Aprobado_Registrar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigo", codigo);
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

        public DataTable sp_Solicitud_Credito_Listar(string texto, string campo, string estado)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Solicitud_Credito_Listar";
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



        public DataTable sp_Solicitud_Credito_Reporte(string texto, string campo, string estado, DateTime fechainicial, DateTime fechafinal)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Solicitud_Credito_Reporte";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@campo", campo);
                Sqlcmd.Parameters.AddWithValue("@texto", texto);
                Sqlcmd.Parameters.AddWithValue("@estado", estado);
                Sqlcmd.Parameters.AddWithValue("@FechaIncial", fechainicial);
                Sqlcmd.Parameters.AddWithValue("@FechaFinal", fechafinal);

                SqlDataAdapter SqlDat = new SqlDataAdapter(Sqlcmd);
                SqlDat.Fill(tablaResultados);
            }
            catch (Exception)
            {
                tablaResultados = null;
            }
            return tablaResultados;

        }


        public DataTable sp_Solicitud_Credito_Aproabdo_Reporte(string texto, string campo, string estado, DateTime fechainicial, DateTime fechafinal)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Solicitud_Credito_Aproabdo_Reporte";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@campo", campo);
                Sqlcmd.Parameters.AddWithValue("@texto", texto);
                Sqlcmd.Parameters.AddWithValue("@estado", estado);
                Sqlcmd.Parameters.AddWithValue("@FechaIncial", fechainicial);
                Sqlcmd.Parameters.AddWithValue("@FechaFinal", fechafinal);

                SqlDataAdapter SqlDat = new SqlDataAdapter(Sqlcmd);
                SqlDat.Fill(tablaResultados);
            }
            catch (Exception)
            {
                tablaResultados = null;
            }
            return tablaResultados;

        }


        /*##########################################################################################*/

        public DataTable sp_Solicitud_Credito_Requisitos()
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Solicitud_Credito_Requisitos";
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


        public DataTable sp_Solicitud_Credito_DetalleRequisitosListar(string CodigoSolicitud)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();
            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Solicitud_Credito_DetalleRequisitosListar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigoSolicitud", CodigoSolicitud);

                SqlDataAdapter SqlDat = new SqlDataAdapter(Sqlcmd);
                SqlDat.Fill(tablaResultados);
            }
            catch (Exception)
            {
                tablaResultados = null;
            }
            return tablaResultados;
        }

        public DataTable sp_Solicitud_Credito_DetalleGaranteListar(string CodigoSolicitud)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();
            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Solicitud_Credito_DetalleGaranteListar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigoSolicitud", CodigoSolicitud);

                SqlDataAdapter SqlDat = new SqlDataAdapter(Sqlcmd);
                SqlDat.Fill(tablaResultados);
            }
            catch (Exception)
            {
                tablaResultados = null;
            }
            return tablaResultados;
        }






        public DataTable sp_Solicitud_Credito_Aprobado_Listar(string texto, string campo, string estado)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Solicitud_Credito_Aprobado_Listar";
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




    


        public string sp_Solicitud_Credito_ValidarCodigoInterno(string codigo)
        {
            string resp = "";
            try
            {

                SqlCn = new SqlConnection();
                Sqlcmd = new SqlCommand();

                SqlCn.ConnectionString = Conexion.cn;
                SqlCn.Open();

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Solicitud_Credito_ValidarCodigoInterno";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigo", codigo);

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


        /*#################################################################*/
        string  CrearCarpeta(string nombreCarpeta) 
        {
            string ruta = "";
            try
            {
                ruta = @"D:\# Solicitudes\" + nombreCarpeta;

                if (Directory.Exists(ruta))
                {
                    //Si existe.. No hace nada.
                }
                else 
                {
                    //No existe.. Creara la carpeta.
                    Directory.CreateDirectory(ruta);               
                } 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return ruta;
        }


        string CopiarArchivos(string rutaOrigen, string rutaDestino) 
        {
            string resp = "ok";
            try
            {
                // Copiamos el archivo.
                mycomputer.FileSystem.CopyFile(rutaOrigen, rutaDestino);
                
            }
            catch (Exception ex)
            {
                resp = ex.Message;
            }
            return resp;
        }


        /*##################################################################*/

        public DataTable sp_Solicitud_Credito_TipoCredito_Listar()
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Solicitud_Credito_TipoCredito_Listar";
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






        public DataTable sp_Solicitud_Credito_Aprobado_Reporte(string texto, string campo, string estado, DateTime fechainicial, DateTime fechafinal)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Solicitud_Credito_Aprobado_Reporte";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@campo", campo);
                Sqlcmd.Parameters.AddWithValue("@texto", texto);
                Sqlcmd.Parameters.AddWithValue("@estado", estado);
                Sqlcmd.Parameters.AddWithValue("@FechaIncial", fechainicial);
                Sqlcmd.Parameters.AddWithValue("@FechaFinal", fechafinal);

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
