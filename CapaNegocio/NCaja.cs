using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using System.Data;
namespace CapaNegocio
{
   public class NCaja
    {

        public static string sp_Caja_Registrar(string numeroCaja, string descripcion, string codigoFuncionario)
        {
            return new DCaja().sp_Caja_Registrar(numeroCaja, descripcion, codigoFuncionario);
        }

        public static string sp_Caja_CambioEstado(string codigo, string estado)
        {
            return new DCaja().sp_Caja_CambioEstado(codigo, estado);
        }

        public static string sp_Caja_Eliminar(string codigo)
        {
            return new DCaja().sp_Caja_Eliminar(codigo);
        }

        public static string sp_Caja_Editar(string codigo, string descripcion, string nombreCaja)
        {

            return new DCaja().sp_Caja_Editar(codigo, descripcion, nombreCaja);
        }


        public static DataTable sp_Caja_CargarCajas()
        {
            return new DCaja().sp_Caja_CargarCajas();
        }


        public static DataTable sp_Caja_Listar(string texto, string campo, string estado)
        {
            return new DCaja().sp_Caja_Listar(texto, campo, estado);
        }

        
        public static DataTable sp_Caja_ValidarNombreCaja(string nombre)
        {
            return new DCaja().sp_Caja_ValidarNombreCaja(nombre);
        }



        public static DataTable sp_Caja_Reporte(string texto, string campo, string estado)
        {
            return new DCaja().sp_Caja_Reporte(texto, campo, estado);
        }
    }
}
