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
  public  class NReporteControl
    {
        public static DataTable sp_ReporteControl_Contratos(string texto, string campo, string estado, string formaPago, DateTime fechainicial, DateTime fechaFinal, string Codusuario)
        {
            return new DReportesControl().sp_ReporteControl_Contratos(texto, campo, estado,formaPago, fechainicial, fechaFinal, Codusuario);
        }

        public static DataTable sp_ReporteControl_Contrato_CuotasVencidas(string texto, string campo, string estado, string formaPago)
        {
            return new DReportesControl().sp_ReporteControl_Contrato_CuotasVencidas(texto, campo, estado, formaPago);
        }


        public static DataTable sp_ReporteControl_Contrato_CuotasPagosHoy(string texto, string campo, string estado, string formaPago)
        {
            return new DReportesControl().sp_ReporteControl_Contrato_CuotasPagosHoy(texto, campo, estado, formaPago);
        }


        public static DataTable sp_ReporteControl_Solicitudes(string texto, string campo, string estado, DateTime fechainicial, DateTime fechaFinal, string Codusuario)
        {
            return new DReportesControl().sp_ReporteControl_Solicitudes(texto, campo, estado, fechainicial, fechaFinal, Codusuario);
        }


        public static DataTable sp_ReporteControl_Cobros(string texto, string campo, string estado, string formaPago, DateTime fechainicial, DateTime fechaFinal, string Codusuario)
        {
            return new DReportesControl().sp_ReporteControl_Cobros(texto, campo, estado, formaPago, fechainicial, fechaFinal, Codusuario);
        }

        public static DataTable sp_ReporteControl_Usuario(string accion)
        {
            return new DReportesControl().sp_ReporteControl_Usuario(accion);
        }
    }
}
