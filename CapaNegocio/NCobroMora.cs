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
   public class NCobroMora
    {
        //Metodo que mostrara los cobros de las cuotas cobradas con mora.
        public static DataTable sp_CobroMora_Listar(string texto, string campo, string estado)
        {
            return new DCobroMora().sp_CobroMora_Listar(texto, campo, estado);
        }

        //Metodo que carga en la Grilla las cuotas que tienen fecha de pago Vencido.
        public static DataTable sp_CobroMora_CargarDetallePlanPago(string CodigoContrato)
        {
            return new DCobroMora().sp_CobroMora_CargarDetallePlanPago(CodigoContrato);
        }

        //Metodo que envia los datos del monto total a pagar por la cuota, mora y el detalle.
        public static string sp_PagoCredito_Registrar(string codigoPlanPago, string codigoUsuario, string codigoAperturaCierre, string NroRecibo, decimal aPagar, decimal pagoCon, decimal cambio, string ci, string nombre, string apellido, decimal montoCuota, decimal montoMora ,DataGridView CuotasDetalle)
        {
            DCobroMora pago = new DCobroMora();
            pago.CodigoContarto = codigoPlanPago;
            pago.CodigoUsuario = codigoUsuario;
            pago.CodigoAbrirCaja = codigoAperturaCierre;
            pago.nroRecibo = NroRecibo;
            pago.Apagar = aPagar;
            pago.PagoOCon = pagoCon;
            pago.Cambio = cambio;

            pago.montoCuota = montoCuota;
            pago.montoMora = montoMora;

            pago.ci = ci;
            pago.nombre = nombre;
            pago.apellido = apellido;

           

            return pago.sp_CobroMora_Registrar(pago, CuotasDetalle);
        }


        //Metodo que mostrara la lista de los cobros realizados para la Consulta.
        public static DataTable sp_CobroMora_Detalle_Listar(string CodigoCobro)
        {
            return new DCobroMora().sp_CobroMora_Detalle_Listar(CodigoCobro);
        }





        //public static string sp_CobroCuotaVigente_Anular(string CodigoCobro, DataGridView CuotasDetalle)
        //{
        //    DCobroMora pago = new DCobroMora();
        //    return pago.sp_CobroMora_Anular(CodigoCobro, CuotasDetalle);
        //}


        //public static string sp_CobroCuotaVigente_Anular_Eliminar(string CodigoCobro)
        //{
        //    DCobroMora pago = new DCobroMora();
        //    return pago.sp_CobroMora_Anular_Eliminar(CodigoCobro);
        //}



        public static DataTable sp_CobroMora_Reporte(string texto, string campo, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            return new DCobroMora().sp_CobroMora_Reporte(texto, campo, estado, fechainicial, fechaFinal);
        }
    }
}
