using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using System.Data;

namespace CapaNegocio
{
   public class NAbrirCaja
    {

        public static string sp_Caja_Abrir(int codigoCaja, int CodigoUsuario, decimal SaldoInicialCaja, string comentario)
        {
            DAbrirCaja obj = new DAbrirCaja();
            obj.Codigo = codigoCaja;
            obj.CodigoUsuario = CodigoUsuario;
            obj.SaldoInicialCaja = SaldoInicialCaja;
            obj.Comentario = comentario;
            return obj.sp_AbrirCaja_Registrar(obj);
        }


        public static DataTable sp_AbrirCaja_Listar(string texto, string campo, string estado)
        {
            return new DAbrirCaja().sp_AbrirCaja_Listar(texto, campo, estado);
        }



        public static string sp_AbrirCaja_CambioEstado(string codigoAbrirCaja, string estado)
        {
            DAbrirCaja obj = new DAbrirCaja();
            return obj.sp_AbrirCaja_CambioEstado(codigoAbrirCaja, estado);
        }



        public static string sp_AbrirCaja_Eliminar(string codigoAbrirCaja)
        {
            DAbrirCaja obj = new DAbrirCaja();
            return obj.sp_AbrirCaja_Eliminar(codigoAbrirCaja);
        }










        /*###########################################################################*/


        public static string sp_Apertura_Cierre_Comprobar(string codigoUsuario)
        {
            DAbrirCaja obj = new DAbrirCaja();
            return obj.sp_Apertura_Cierre_Comprobar(codigoUsuario);
        }


        public static DataTable sp_AbrirCaja_ComprobarEgresosCobrosCuotas(string CodigoAbirCaja)
        {
            return new DAbrirCaja().sp_AbrirCaja_ComprobarEgresosCobrosCuotas(CodigoAbirCaja);
        }



        public static DataTable sp_AbrirCaja_Reporte(string texto, string campo, string estado, DateTime fechaInicial, DateTime fechafinal)
        {
            return new DAbrirCaja().sp_AbrirCaja_Reporte(texto, campo, estado, fechaInicial, fechafinal);
        }
    }
}
