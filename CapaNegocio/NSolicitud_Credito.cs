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
    public class NSolicitud_Credito
    {
        public static string sp_Solicitud_Credito_Registrar(string codigoUsuario, string codigoCliente, string codigoVehiculo, string TipoCredito, string descripcion, DataGridView detalleRequisitos, DataGridView detalleGarante)
        {

            return new DSolicitudCredito().sp_Solicitud_Credito_Registrar(codigoUsuario, codigoCliente, codigoVehiculo, TipoCredito, descripcion, detalleRequisitos, detalleGarante);
        }

        public static string sp_Solicitud_Credito_CambioEstado(string codigo, string estado)
        {
            return new DSolicitudCredito().sp_Solicitud_Credito_CambioEstado(codigo, estado);
        }

        public static string sp_Solicitud_Credito_Eliminar(string codigoSolicitud)
        {
            return new DSolicitudCredito().sp_Solicitud_Credito_Eliminar(codigoSolicitud);
        }


        public static string sp_Solicitud_Credito_Aprobado_Registrar(string codigo, string estado)
        {
            return new DSolicitudCredito().sp_Solicitud_Credito_Aprobado_Registrar(codigo, estado);
        }


        public static DataTable sp_Solicitud_Credito_Listar(string texto, string campo, string estado)
        {
            return new DSolicitudCredito().sp_Solicitud_Credito_Listar(texto, campo, estado);
        }


        public static DataTable sp_Solicitud_Credito_Reporte(string texto, string campo, string estado, DateTime fechaInicio, DateTime fechaFin)
        {
            return new DSolicitudCredito().sp_Solicitud_Credito_Reporte(texto, campo, estado, fechaInicio, fechaFin);
        }


        public static DataTable sp_Solicitud_Credito_Aproabdo_Reporte(string texto, string campo, string estado, DateTime fechaInicio, DateTime fechaFin)
        {
            return new DSolicitudCredito().sp_Solicitud_Credito_Aproabdo_Reporte(texto, campo, estado, fechaInicio, fechaFin);
        }

        /*#####################################################################################################*/
        public static DataTable sp_Solicitud_Credito_Requisitos()
        {
            return new DSolicitudCredito().sp_Solicitud_Credito_Requisitos();
        }


        public static DataTable sp_Solicitud_Credito_DetalleRequisitosListar(string codigoSolicitud)
        {
            return new DSolicitudCredito().sp_Solicitud_Credito_DetalleRequisitosListar(codigoSolicitud);
        }

        public static DataTable sp_Solicitud_Credito_DetalleGaranteListar(string codigoSolicitud)
        {
            return new DSolicitudCredito().sp_Solicitud_Credito_DetalleGaranteListar(codigoSolicitud);
        }

        public static DataTable sp_Solicitud_Credito_Aprobado_Listar(string texto, string campo, string estado)
        {
            return new DSolicitudCredito().sp_Solicitud_Credito_Aprobado_Listar(texto, campo, estado);
        }



      


        /*##########################################################################################*/

      
        
        public static DataTable sp_Solicitud_Credito_Aprobado_Reporte(string texto, string campo, string estado, DateTime fechaInicio, DateTime fechaFin)
        {
            return new DSolicitudCredito().sp_Solicitud_Credito_Aprobado_Reporte(texto, campo, estado,fechaInicio, fechaFin);
        }
    }
}
