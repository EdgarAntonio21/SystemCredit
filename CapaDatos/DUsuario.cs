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
   public class DUsuario
    {
        SqlCommand Sqlcmd;
        SqlConnection SqlCn;
        SqlTransaction Sqltra;
        DataTable tablaResultados;
        int codigoUsuario;

        public DataTable sp_Usuario_Login(string usuario, string password)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Usuario_Login";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@usuario", usuario);
                Sqlcmd.Parameters.AddWithValue("@password", password);

                SqlDataAdapter SqlDat = new SqlDataAdapter(Sqlcmd);
                SqlDat.Fill(tablaResultados);
            }
            catch (Exception)
            {
                tablaResultados = null;
            }
            return tablaResultados;

        }



        public string sp_Usuario_Registrar2(string usuario, string password, string descripcion, string codigoFuncionario, DataGridView dataDetalle)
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
                Sqlcmd.CommandText = "sp_Usuario_Registrar2";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                SqlParameter ParidPlan = new SqlParameter();
                ParidPlan.ParameterName = "@codigoUsuario";
                ParidPlan.SqlDbType = SqlDbType.Int;
                ParidPlan.Direction = ParameterDirection.Output;
                Sqlcmd.Parameters.Add(ParidPlan);

                Sqlcmd.Parameters.AddWithValue("@usuario", usuario);
                Sqlcmd.Parameters.AddWithValue("@Password", password);
                Sqlcmd.Parameters.AddWithValue("@descripcion", descripcion);
                Sqlcmd.Parameters.AddWithValue("@codigoFuncionario", codigoFuncionario);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo registrar";

                if (resp.Equals("ok"))
                {
                    this.codigoUsuario = Convert.ToInt32(Sqlcmd.Parameters["@codigoUsuario"].Value);

                    foreach (DataGridViewRow  fila in dataDetalle.Rows)
                    {
                        string valor = "";
                        if (Convert.ToBoolean(fila.Cells["DataPermiso"].Value))
                        {
                            valor = "S"; // Si tiene permiso
                        }
                        else
                        {
                            valor = "N";
                        }

                        resp =  sp_Usuario_Registrar_Funciones(codigoUsuario, fila.Cells["CodigoFuncion"].Value.ToString(), valor, ref SqlCn, ref Sqltra);

                        if (resp != "ok") 
                        {
                            break;
                        }
                    }

                    if (resp.Equals("ok"))
                    {
                        Sqltra.Commit();
                    }
                    else
                    {
                        Sqltra.Rollback();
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



        public string sp_Usuario_Registrar_Funciones(int codUsuario, string codFuncion, string estado, ref SqlConnection con, ref SqlTransaction tra)
        {
            string resp = "";
            try
            {

                //SqlCn = new SqlConnection();
                Sqlcmd = new SqlCommand();

                //SqlCn.ConnectionString = Conexion.cn;
                //SqlCn.Open();

               // Sqltra = SqlCn.BeginTransaction();

                Sqlcmd.Connection = con;
                Sqlcmd.Transaction = tra;
                Sqlcmd.CommandText = "sp_Usuario_Registrar_Funciones";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codUsuario", codUsuario);
                Sqlcmd.Parameters.AddWithValue("@codFuncion", codFuncion);
                Sqlcmd.Parameters.AddWithValue("@estado", estado);


                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo registrar";

                //if (resp.Equals("ok"))
                //{
                //    Sqltra.Commit();
                //}
                //else
                //{
                //    Sqltra.Rollback();
                //}
            }

            catch (Exception ex)
            {
                resp = ex.Message;

            }
            //finally
            //{
            //    if (SqlCn.State == ConnectionState.Open)
            //        SqlCn.Close();
            //}
            return resp;
        }


        public string sp_Usuario_Editar(string codigo,string usuario, string password, string descripcion, string codigoFuncionario, DataGridView dataDetalle)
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
                Sqlcmd.CommandText = "sp_Usuario_Editar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigo", codigo);//CodiogUsuario
                Sqlcmd.Parameters.AddWithValue("@usuario", usuario);
                Sqlcmd.Parameters.AddWithValue("@Password", password);
                Sqlcmd.Parameters.AddWithValue("@descripcion", descripcion);
                Sqlcmd.Parameters.AddWithValue("@codigoFuncionario", codigoFuncionario);

                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo editar";

                if (resp.Equals("ok"))
                {
                    foreach (DataGridViewRow fila in dataDetalle.Rows)
                    {
                        string valor = "";

                    // string o = fila.Cells["DataPermiso"].Value.ToString();

                        if (Convert.ToBoolean(fila.Cells["DataPermiso"].Value))
                        {
                            valor = "S";//Si tiene permiso
                        }
                        else
                        {
                            valor = "N";
                        }
                        resp = sp_Usuario_Editar_Funciones(codigo, fila.Cells["CodigoFuncion"].Value.ToString(), valor, ref SqlCn, ref Sqltra);

                        if (resp != "ok")
                        {
                            break;
                        }
                    }


                    if (resp.Equals("ok"))
                    {
                        Sqltra.Commit();
                    }
                    else
                    {
                        Sqltra.Rollback();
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



        public string sp_Usuario_Editar_Funciones(string codUsuario, string codFuncion, string estado, ref SqlConnection con, ref SqlTransaction tra)
        {
            string resp = "";
            try
            {

              //  SqlCn = new SqlConnection();
                Sqlcmd = new SqlCommand();

                //SqlCn.ConnectionString = Conexion.cn;
                //SqlCn.Open();

                //Sqltra = SqlCn.BeginTransaction();

                Sqlcmd.Connection = con;
                Sqlcmd.Transaction = tra;
                Sqlcmd.CommandText = "sp_Usuario_Editar_Funciones";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codUsuario", codUsuario);
                Sqlcmd.Parameters.AddWithValue("@codFuncion", codFuncion);
                Sqlcmd.Parameters.AddWithValue("@estado", estado);


                resp = Sqlcmd.ExecuteNonQuery() >= 1 ? "ok" : "No se pudo registrar";

            }

            catch (Exception ex)
            {
                resp = ex.Message;

            }
            //finally
            //{
            //    if (SqlCn.State == ConnectionState.Open)
            //        SqlCn.Close();
            //}
            return resp;
        }




        public string sp_Usuario_Eliminar(string codigo,string codigoFuncionario)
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
                Sqlcmd.CommandText = "sp_Usuario_Eliminar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;
                
                Sqlcmd.Parameters.AddWithValue("@codigo", codigo);
                Sqlcmd.Parameters.AddWithValue("@codigoFuncionario", codigoFuncionario);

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



        public string sp_Usuario_CambioEstado(string codigo, string estado)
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
                Sqlcmd.CommandText = "sp_Usuario_CambioEstado";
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



        public DataTable sp_Usuario_Listar(string texto, string campo, string estado)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Usuario_Listar";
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


        public DataTable sp_Usuario_ListarFunciones()
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Usuario_ListarFunciones";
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




        public DataTable sp_Usuario_ValidarFuncionario(string codigoFuncionario)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Usuario_ValidarFuncionario";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigoFuncionario", codigoFuncionario);

                SqlDataAdapter SqlDat = new SqlDataAdapter(Sqlcmd);
                SqlDat.Fill(tablaResultados);
            }
            catch (Exception)
            {
                tablaResultados = null;
            }
            return tablaResultados;

        }




        public DataTable sp_Usuario_Reporte(string texto, string campo, string estado)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Usuario_Reporte";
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

        /*##################################################################*/

        //public DataTable sp_Usuario_ListarPermisos(string cargo)
        //{
        //    tablaResultados = new DataTable();
        //    SqlCn = new SqlConnection();
        //    Sqlcmd = new SqlCommand();

        //    try
        //    {
        //        SqlCn.ConnectionString = Conexion.cn;

        //        Sqlcmd.Connection = SqlCn;
        //        Sqlcmd.CommandText = "sp_Usuario_ListarPermisos";
        //        Sqlcmd.CommandType = CommandType.StoredProcedure;

        //        Sqlcmd.Parameters.AddWithValue("@cargo", cargo);

        //        SqlDataAdapter SqlDat = new SqlDataAdapter(Sqlcmd);
        //        SqlDat.Fill(tablaResultados);
        //    }
        //    catch (Exception)
        //    {
        //        tablaResultados = null;
        //    }
        //    return tablaResultados;

        //}





     


        public DataTable sp_Usuario_ListarPermisos(string codUsuario)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Usuario_ListarPermisos";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codUsuario", codUsuario);

                SqlDataAdapter SqlDat = new SqlDataAdapter(Sqlcmd);
                SqlDat.Fill(tablaResultados);
            }
            catch (Exception)
            {
                tablaResultados = null;
            }
            return tablaResultados;

        }



        public DataTable sp_Empresa_Listar()
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Empresa_Listar";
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


        /*#####################################################################################*/
        public string sp_Usuario_CargarUsuario_Bitacora(string codigoUsuario, string Usuario, string Cargo, string ipPc)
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
                Sqlcmd.CommandText = "sp_UserLogin";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

                Sqlcmd.Parameters.AddWithValue("@codigoUsuario", codigoUsuario);
                Sqlcmd.Parameters.AddWithValue("@usuario", Usuario);
                Sqlcmd.Parameters.AddWithValue("@cargo", Cargo);
                Sqlcmd.Parameters.AddWithValue("@ip", ipPc);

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

        public string sp_Usuario_EliminarUsuario_Bitacora()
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
                Sqlcmd.CommandText = "sp_UserLogin_Deleted";
                Sqlcmd.CommandType = CommandType.StoredProcedure;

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

    }
}
