using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using System.Data;
namespace CapaNegocio
{
   public class NCargos
    {

        public static string sp_Cargos_Registrar(string nombre, string descripcion)
        {
            return new DCargos().sp_Cargos_Registrar(nombre, descripcion);
        }

        public static string sp_Cargos_CambioEstado(string codigo, string estado)
        {
            return new DCargos().sp_Cargos_CambioEstado(codigo, estado);
        }

        public static string sp_Cargos_Eliminar(string codigo)
        {
            return new DCargos().sp_Cargos_Eliminar(codigo);
        }

        public static string sp_Cargos_Editar(string codigo, string descripcion, string nombre)
        {

            return new DCargos().sp_Cargos_Editar(codigo, descripcion, nombre);
        }

        public static DataTable sp_Cargos_Listar(string texto, string campo, string estado)
        {
            return new DCargos().sp_Cargos_Listar(texto, campo, estado);
        }


        public static DataTable sp_Cargos_Reporte(string texto, string campo, string estado)
        {
            return new DCargos().sp_Cargos_Reporte(texto, campo, estado);
        }


    }
}
