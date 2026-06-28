using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CapaNegocio
{
  public  class NCobroCuotaVigente
    {
        public static DataTable sp_CobroCuotaVigente_CargarDetallePlanPago(string CodigoContrato)
        {
            return new DCobroCuotaVigente().sp_CobroCuotaVigente_CargarDetallePlanPago(CodigoContrato);
        }


        public static string sp_PagoCredito_Registrar(string CodigoContrato, string codigoUsuario, string CodigoAbrirCaja, string NroRecibo, decimal aPagar, decimal pagoCon, decimal cambio,  string ci, string nombre, string apellido, DataGridView CuotasDetalle)
        {
            DCobroCuotaVigente pago = new DCobroCuotaVigente();
            pago.CodigoContrato = CodigoContrato;
            pago.CodigoUsuario = codigoUsuario;
            pago.CodigoAbrirCaja = CodigoAbrirCaja;
            pago.nroRecibo = NroRecibo;
            pago.Apagar = aPagar;
            pago.PagoOCon = pagoCon;
            pago.Cambio = cambio;

            pago.ci = ci;
            pago.nombre = nombre;
            pago.apellido = apellido;
         
            return pago.sp_PagoCredito_Registrar(pago, CuotasDetalle);
        }




        public static DataTable sp_Cobro_CuotaVig_Listar(string texto, string campo, string estado)
        {
            return new DCobroCuotaVigente().sp_Cobro_CuotaVig_Listar(texto, campo, estado);
        }

        
        public static DataTable sp_Cobro_CuotaVig_Detalle_Listar(string CodigoCobro)
        {
            return new DCobroCuotaVigente().sp_Cobro_CuotaVig_Detalle_Listar(CodigoCobro);
        }





        public static string sp_CobroCuotaVigente_Anular(string CodigoCobro, DataGridView CuotasDetalle)
        {
            DCobroCuotaVigente pago = new DCobroCuotaVigente();
            return pago.sp_CobroCuotaVigente_Anular(CodigoCobro, CuotasDetalle);
        }


        public static string sp_CobroCuotaVigente_Anular_Eliminar(string CodigoCobro)
        {
            DCobroCuotaVigente pago = new DCobroCuotaVigente();
            return pago.sp_CobroCuotaVigente_Anular_Eliminar(CodigoCobro);
        }



        public static DataTable sp_Cobro_CuotaVig_Reporte(string texto, string campo, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            return new DCobroCuotaVigente().sp_Cobro_CuotaVig_Reporte(texto, campo, estado, fechainicial, fechaFinal);
        }

    }
}
