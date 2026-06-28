using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using System.Data;

namespace CapaNegocio
{
   public class NEntregaVehiculo
    {


        public static string sp_EntregaVehiculo_Registrar(string codigoContrato, string descripcion)
        {
            return new DEntregaVehiculo().sp_EntregaVehiculo_Registrar(codigoContrato, descripcion);
        }

        public static string sp_EntregaVehiculo_CambioEstado(string codigoEntrega, string estado)
        {
            return new DEntregaVehiculo().sp_EntregaVehiculo_CambioEstado(codigoEntrega, estado);
        }

        public static string sp_EntregaVehiculo_Eliminar(string codigo)
        {
            return new DEntregaVehiculo().sp_EntregaVehiculo_Eliminar(codigo);
        }

        public static string sp_EntregaVehiculo_Editar(string codigoEntrega, string descripcion)
        {

            return new DEntregaVehiculo().sp_EntregaVehiculo_Editar(codigoEntrega, descripcion);
        }

        public static DataTable sp_EntregaVehiculo_Listar(string texto, string campo, string estado)
        {
            return new DEntregaVehiculo().sp_EntregaVehiculo_Listar(texto, campo, estado);
        }


        public static DataTable sp_EntregaVehiculo_Reporte(string texto, string campo, string estado, DateTime fechaInicial, DateTime fechaFinal)
        {
            return new DEntregaVehiculo().sp_EntregaVehiculo_Reporte(texto, campo, estado, fechaInicial, fechaFinal);
        }
        /*#################################################################################*/


        public static DataTable sp_EntregaVehiculo_ValidarContrato(string CodigoContrato)
        {
            return new DEntregaVehiculo().sp_EntregaVehiculo_ValidarContrato(CodigoContrato);
        }
    }
}
