using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using System.Data;
namespace CapaNegocio
{
   public class NEgresos
    {

        public static string sp_Egreso_Registrar(string codigoUsuario, string codigoApertura, string retiro, string descripcion, string nombre)
        {
            return new DEgresos().sp_Egreso_Registrar(codigoUsuario, codigoApertura, retiro, descripcion, nombre);
        }

        public static string sp_Egresos_CambioEstado(string codigo, string estado)
        {
            return new DEgresos().sp_Egresos_CambioEstado(codigo, estado);
        }

        public static string sp_Egreso_Eliminar(string codigo)
        {
            return new DEgresos().sp_Egreso_Eliminar(codigo);
        }

        public static string sp_Caja_Editar(string codigoEgreso,string codigoUsuario, string codigoApertura, string retiro, string descripcion, string nombre)
        {

            return new DEgresos().sp_Egresos_Editar(codigoEgreso, codigoUsuario, codigoApertura, retiro, descripcion, nombre);
        }

        public static DataTable sp_Egresos_Listar(string texto, string campo, string estado)
        {
            return new DEgresos().sp_Egresos_Listar(texto, campo, estado);
        }

        public static DataTable sp_Egresos_Reporte(string texto, string campo, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            return new DEgresos().sp_Egresos_Reporte(texto, campo, estado, fechainicial, fechaFinal);
        }
    }
}
