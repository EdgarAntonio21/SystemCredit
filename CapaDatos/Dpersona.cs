using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
namespace CapaDatos
{
   public class Dpersona
    {

        SqlCommand Sqlcmd;
        SqlConnection SqlCn;
        SqlTransaction Sqltra;
        DataTable tablaResultados;

        private int _Codigo;
        private string _CodigoUsuario;
        private string _Nombres;
        private string _Apellidos;
        private string _Tipo_Documento;
        private string _Documento_Identidad;
        private string _Departamento_cedula;
        private string _Nacionalidad;
        private string _Sexo;
        private string _Estado_Civil;
        private DateTime _Fecha_Nacimiento;
        private string _Direccion;
        private string _Zona;
        private string _Telefono;
        private string _Celular;
        private string _Email;
        private string _Estado;
        private string _Extencion;
        private string _Observacion;
        private string _Wasap;
        private string resp = "";


        #region propiedades
        public int Codigo
        {
            get { return _Codigo; }
            set { _Codigo = value; }
        }
        public string Nombres
        {
            get { return _Nombres; }
            set { _Nombres = value; }
        }

        public string Apellidos
        {
            get { return _Apellidos; }
            set { _Apellidos = value; }
        }


        public string Tipo_Documento
        {
            get { return _Tipo_Documento; }
            set { _Tipo_Documento = value; }
        }


        public string Documento_Identidad
        {
            get { return _Documento_Identidad; }
            set { _Documento_Identidad = value; }
        }

        public string Departamento_cedula
        {
            get { return _Departamento_cedula; }
            set { _Departamento_cedula = value; }
        }


        public string Nacionalidad
        {
            get { return _Nacionalidad; }
            set { _Nacionalidad = value; }
        }

        public string Sexo
        {
            get { return _Sexo; }
            set { _Sexo = value; }
        }

        public string Estado_Civil
        {
            get { return _Estado_Civil; }
            set { _Estado_Civil = value; }
        }

        public DateTime Fecha_Nacimiento
        {
            get { return _Fecha_Nacimiento; }
            set { _Fecha_Nacimiento = value; }
        }

        public string Direccion
        {
            get { return _Direccion; }
            set { _Direccion = value; }
        }

        public string Zona
        {
            get { return _Zona; }
            set { _Zona = value; }
        }
        public string Telefono
        {
            get { return _Telefono; }
            set { _Telefono = value; }
        }
        public string Celular
        {
            get { return _Celular; }
            set { _Celular = value; }
        }
        public string Email
        {
            get { return _Email; }
            set { _Email = value; }
        }


        public string Estado
        {
            get { return _Estado; }
            set { _Estado = value; }
        }

        public string CodigoUsuario { get => _CodigoUsuario; set => _CodigoUsuario = value; }
        public string Extencion { get => _Extencion; set => _Extencion = value; }
        public string Observacion { get => _Observacion; set => _Observacion = value; }
        public string Wasap { get => _Wasap; set => _Wasap = value; }
        #endregion




        public string sp_Persona_Registrar(Dpersona cate)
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
                Sqlcmd.CommandText = "sp_Persona_Registrar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;


                Sqlcmd.Parameters.AddWithValue("@Nombres", cate.Nombres);
                Sqlcmd.Parameters.AddWithValue("@Apellidos", cate.Apellidos);
                Sqlcmd.Parameters.AddWithValue("@Documento_Identidad", cate.Documento_Identidad);
                Sqlcmd.Parameters.AddWithValue("@Departamento_cedula", cate.Departamento_cedula);
                Sqlcmd.Parameters.AddWithValue("@extencion", cate.Extencion);
                Sqlcmd.Parameters.AddWithValue("@Direccion", cate.Direccion);
                Sqlcmd.Parameters.AddWithValue("@Celular", cate.Celular);
                Sqlcmd.Parameters.AddWithValue("@Wasap", cate.Wasap);
                Sqlcmd.Parameters.AddWithValue("@codigoUsuario", cate.CodigoUsuario);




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

        public DataTable sp_Persona_Listar(string texto, string campo, string estado)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Persona_Listar";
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


        public string sp_Persona_Editar(Dpersona cate)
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
                Sqlcmd.CommandText = "sp_Persona_Editar";
                Sqlcmd.CommandType = CommandType.StoredProcedure;


                Sqlcmd.Parameters.AddWithValue("@codigo", cate.Codigo);
                Sqlcmd.Parameters.AddWithValue("@codigoUsuario", cate.CodigoUsuario);
                Sqlcmd.Parameters.AddWithValue("@Nombres", cate.Nombres);
                Sqlcmd.Parameters.AddWithValue("@Apellidos", cate.Apellidos);
                
                Sqlcmd.Parameters.AddWithValue("@Documento_Identidad", cate.Documento_Identidad);
                Sqlcmd.Parameters.AddWithValue("@Departamento_cedula", cate.Departamento_cedula);
                Sqlcmd.Parameters.AddWithValue("@extencion", cate.Extencion);
               
                Sqlcmd.Parameters.AddWithValue("@Direccion", cate.Direccion);
                Sqlcmd.Parameters.AddWithValue("@Celular", cate.Celular);
                Sqlcmd.Parameters.AddWithValue("@wasap", cate.Wasap);
               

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


        public string sp_Persona_Eliminar(string codigo)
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
                Sqlcmd.CommandText = "sp_Persona_Eliminar";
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


        public string sp_Persona_CambioEstado(string codigo, string estado)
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
                Sqlcmd.CommandText = "sp_Persona_CambioEstado";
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




        public DataTable sp_Persona_Reporte(string texto, string campo, string estado, DateTime fechainicial, DateTime fechafinal)
        {
            tablaResultados = new DataTable();
            SqlCn = new SqlConnection();
            Sqlcmd = new SqlCommand();

            try
            {
                SqlCn.ConnectionString = Conexion.cn;

                Sqlcmd.Connection = SqlCn;
                Sqlcmd.CommandText = "sp_Persona_Reporte";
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
