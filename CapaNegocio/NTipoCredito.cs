using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Windows.Forms;
using CapaDatos;

namespace CapaNegocio
{
   public class NTipoCredito
    {

        public static string sp_TipoCredito_Registrar(string nombre, string descripcion, DataGridView detalle)
        {
            return new DTipoCredito().sp_TipoCredito_Registrar(nombre, descripcion, detalle);
        }

        public static string sp_TipoCredito_CambioEstado(string codigo, string estado)
        {
            return new DTipoCredito().sp_TipoCredito_CambioEstado(codigo, estado);
        }

        public static string sp_TipoCredito_Eliminar(string codigo)
        {
            return new DTipoCredito().sp_TipoCredito_Eliminar(codigo);
        }

        public static string sp_TipoCredito_Editar(string codigo, string nombre, string descripcion, DataGridView detalle)
        {

            return new DTipoCredito().sp_TipoCredito_Editar(codigo, nombre, descripcion,  detalle);
        }

        public static DataTable sp_TipoCredito_Listar(string texto, string campo, string estado)
        {
            return new DTipoCredito().sp_TipoCredito_Listar(texto, campo, estado);
        }


        public static DataTable sp_TipoCredito_Detalle_Listar( string codigoTipoCredito)
        {
            return new DTipoCredito().sp_TipoCredito_Detalle_Listar(codigoTipoCredito);
        }
    }
}
