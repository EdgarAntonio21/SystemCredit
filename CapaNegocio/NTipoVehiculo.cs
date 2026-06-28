using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using System.Data;

namespace CapaNegocio
{
   public class NTipoVehiculo
    {
        public static string sp_TipoVehiculo_Registrar(string nombre, string descripcion)
        {
           
            return new DTipoVehiculo().sp_TipoVehiculo_Registrar(nombre, descripcion);
        }

        public static string sp_TipoVehiculo_CambioEstado(string codigo, string estado)
        {
            return new DTipoVehiculo().sp_TipoVehiculo_CambioEstado(codigo, estado);
        }

        public static string sp_TipoVehiculo_Eliminar(string codigo)
        {
            return new DTipoVehiculo().sp_TipoVehiculo_Eliminar(codigo);
        }

        public static string sp_TipoVehiculo_Editar(string codigo, string nombre, string descripcion)
        {
         
            return new DTipoVehiculo().sp_TipoVehiculo_Editar(codigo, nombre, descripcion);
        }

        public static DataTable sp_TipoVehiculo_Listar(string texto, string campo, string estado)
        {
            return new DTipoVehiculo().sp_TipoVehiculo_Listar(texto, campo, estado);
        }


        public static DataTable sp_TipoVehiculo_Reporte(string texto, string campo, string estado)
        {
            return new DTipoVehiculo().sp_TipoVehiculo_Reporte(texto, campo, estado);
        }

    }
}
