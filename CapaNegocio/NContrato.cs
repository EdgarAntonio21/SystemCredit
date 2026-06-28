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
   public class NContrato
    {

        public static string sp_Credito_Registrar(string CodigoSolicitud, string codigUsuario, string nroContrato, string monto, string cuotaInicial, string saldo, string formaPago, string cantidadCuotas, DateTime fechaInicio, DataGridView datadetalle)
        {
            return new DContrato().sp_Credito_Registrar(CodigoSolicitud, codigUsuario, nroContrato,monto, cuotaInicial, saldo, formaPago, cantidadCuotas, fechaInicio, datadetalle);
        }

        public static DataTable sp_Credito_Listar(string texto, string campo, string estado)
        {
            return new DContrato().sp_Credito_Listar(texto, campo, estado);
        }


        public static string sp_Credito_Anular(string codigoContrato)
        {
            return new DContrato().sp_Credito_Anular(codigoContrato);
        }


        public static string sp_Credito_Eliminar(string codigoContrato, string codigoSolicitud, string codigoVehiculo, string codiogCliente)
        {
            return new DContrato().sp_Credito_Eliminar(codigoContrato, codigoSolicitud, codigoVehiculo, codiogCliente);
        }


        public static DataTable sp_Credito_CargarDetalle(string codigoPlanPago)
        {
            return new DContrato().sp_Credito_CargarDetalle(codigoPlanPago);
        }


        
        public static string sp_Credito_Validar_NroContrato(string nroContrato)
        {
            return new DContrato().sp_Credito_Validar_NroContrato(nroContrato);
        }


        public static DataTable sp_Contrato_Reporte(string texto, string campo, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            return new DContrato().sp_Contrato_Reporte(texto, campo, estado,  fechainicial,  fechaFinal);
        }



        public static DataTable sp_Contrato_Reporte_Detalle(string codigoContrato)
        {
            return new DContrato().sp_Contrato_Reporte_Detalle(codigoContrato);
        }

        /*###############################################################################*/


        public static DataTable sp_Credito_ValidarEntregaMotorizado(string codigoContrato)
        {
            return new DContrato().sp_Credito_ValidarEntregaMotorizado(codigoContrato);
        }

        public static DataTable sp_Credito_ValidarPagosCuota_Vigente(string codigoContrato)
        {
            return new DContrato().sp_Credito_ValidarPagosCuota_Vigente(codigoContrato);
        }
    }
}
