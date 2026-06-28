using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using System.Data;
namespace CapaNegocio
{
  public  class NVehiculo
    {
        public static string sp_Vehiculo_Registrar(string codigoTipoVehiculo,string matricula, string marca, string modelo, string color, string chasis, string precio, string descripcion)
        {

            return new DVehiculo().sp_Vehiculo_Registrar(codigoTipoVehiculo, matricula, marca, modelo, color, chasis, precio, descripcion);
        }

        public static string sp_Vehiculo_CambiarEstado(string codigo, string estado)
        {
            return new DVehiculo().sp_Vehiculo_CambiarEstado(codigo, estado);
        }

        public static string sp_Vehiculo_Eliminar(string codigo)
        {
            return new DVehiculo().sp_Vehiculo_Eliminar(codigo);
        }

        public static string sp_Vehiculo_Editar(string codigoTipoVehiculo, string codigo, string matricula, string marca, string modelo, string color, string chasis, string precio, string descripcion)
        {

            return new DVehiculo().sp_Vehiculo_Editar(codigoTipoVehiculo, codigo, matricula, marca, modelo, color, chasis, precio, descripcion);
        }

        public static DataTable sp_Vehiculo_Listar(string texto, string campo, string estado)
        {
            return new DVehiculo().sp_Vehiculo_Listar(texto, campo, estado);
        }

        

        public static DataTable sp_Vehiculo_Reporte(string texto, string campo, string estado, DateTime fechaInicio, DateTime fechaFin)
        {
            return new DVehiculo().sp_Vehiculo_Reporte(texto, campo, estado, fechaInicio, fechaFin);
        }

        public static DataTable sp_Vehiculo_Listar_TipoVehiculo()
        {
            return new DVehiculo().sp_Vehiculo_Listar_TipoVehiculo();
        }
    }
}
