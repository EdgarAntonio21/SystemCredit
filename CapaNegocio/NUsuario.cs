using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using System.Data;
using System.Windows.Forms;
namespace CapaNegocio
{
    public class NUsuario
    {
        public static DataTable sp_Usuario_Login(string usuario, string password)
        {
            return new DUsuario().sp_Usuario_Login(usuario, password);
        }



        public static string sp_Usuario_Registrar2(string usuario, string password, string descripcion, string CodigoFuncionario, DataGridView dataDetalle)
        {

            return new DUsuario().sp_Usuario_Registrar2(usuario, password, descripcion, CodigoFuncionario, dataDetalle);
        }

        public static string sp_Usuario_CambioEstado(string codigo, string estado)
        {
            return new DUsuario().sp_Usuario_CambioEstado(codigo, estado);
        }

        public static string sp_Usuario_Eliminar(string codigo, string codigoFuncionario)
        {
            return new DUsuario().sp_Usuario_Eliminar(codigo, codigoFuncionario);
        }

        public static string sp_Usuario_Editar(string codigo, string usuario, string password, string descripcion, string codigoFuncionario, DataGridView dataDetalle)
        {

            return new DUsuario().sp_Usuario_Editar(codigo, usuario, password, descripcion, codigoFuncionario, dataDetalle);
        }

        public static DataTable sp_Usuario_Listar(string texto, string campo, string estado)
        {
            return new DUsuario().sp_Usuario_Listar(texto, campo, estado);
        }



        public static DataTable sp_Usuario_ValidarFuncionario(string codigoFuncionario)
        {
            return new DUsuario().sp_Usuario_ValidarFuncionario(codigoFuncionario);
        }


        public static DataTable sp_Usuario_Reporte(string texto, string campo, string estado)
        {
            return new DUsuario().sp_Usuario_Reporte(texto, campo, estado);
        }

        

        //Metodo que carga todas las funciones.
        public static DataTable sp_Usuario_ListarFunciones()
        {
            return new DUsuario().sp_Usuario_ListarFunciones();
        }

        /*#####################################################################################*/


         //Metodo que carga las funciones de un usuario especifico.
        public static DataTable sp_Usuario_ListarPermisos( string codUsu)
        {
            return new DUsuario().sp_Usuario_ListarPermisos(codUsu);
        }


        public static DataTable sp_Empresa_Listar()
        {
            return new DUsuario().sp_Empresa_Listar();
        }
        

        public static string sp_Usuario_CargarUsuario_Bitacora(string codigoUsuario, string Usuario, string Cargo, string ipPc)
        {
            return new DUsuario().sp_Usuario_CargarUsuario_Bitacora(codigoUsuario, Usuario, Cargo,ipPc);
        }

        public static string sp_Usuario_EliminarUsuario_Bitacora()
        {
            return new DUsuario().sp_Usuario_EliminarUsuario_Bitacora();
        }
    }
}
