using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CapaDatos;
using System.Data;

namespace CapaNegocio
{
   public class NReporteGerencial
    {

        public static DataTable sp_ReporteGerencial_Vehiculos_Mes1(string estado, string formaPago, string marca,DateTime fechainicial, DateTime fechaFinal)
        {
            return new DReportesGerencial().sp_ReporteGerencial_Vehiculos_Mes1( estado, formaPago, marca,fechainicial, fechaFinal);
        }


        public static DataTable sp_ReporteGerencial_ContratoMes(string estado, string formaPago, DateTime fechainicial, DateTime fechaFinal)
        {
            return new DReportesGerencial().sp_ReporteGerencial_ContratoMes(estado, formaPago, fechainicial, fechaFinal);
        }



        public static DataTable ReporteGerencial_MotoMarcaMes(string estado, string formaPago, string marca, DateTime fechainicial, DateTime fechaFinal)
        {
            return new DReportesGerencial().ReporteGerencial_MotoMarcaMes(estado, formaPago,  marca,fechainicial, fechaFinal);
        }



        public static DataTable ReporteGerencial_CobroCuotasVencidosMes( DateTime fechainicial, DateTime fechaFinal)
        {
            return new DReportesGerencial().ReporteGerencial_CobroCuotasVencidosMes(fechainicial, fechaFinal);
        }


        public static DataTable sp_ReporteGerencial_CobroCuotasMes(string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            return new DReportesGerencial().sp_ReporteGerencial_CobroCuotasMes(estado,  fechainicial, fechaFinal);
        }






        public static DataTable sp_ReporteGerencial_Marcas()
        {
            return new DReportesGerencial().sp_ReporteGerencial_Marca();
        }





    }
}
