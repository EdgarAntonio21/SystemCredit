using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CapaDatos;

namespace CapaNegocio
{
   public class NArqueoCaja
    {



        public static string sp_Caja_Cerrar(int CodigoAbrirCaja, string codigoUsuario, decimal egresosCaja, decimal CobrosCuotas, decimal saldoInicial,decimal saldoTotal, string comentario,decimal pagosMora)
        {
            return new DArqueoCaja().sp_ArqueoCaja_Cerrar(CodigoAbrirCaja, codigoUsuario,egresosCaja, CobrosCuotas, saldoInicial, saldoTotal, comentario, pagosMora);
        }


        public static DataTable sp_ArqueoCaja_Listar(string texto, string campo, string estado)
        {
            return new DArqueoCaja().sp_ArqueoCaja_Listar(texto, campo, estado);
        }

       

        public static DataTable sp_ArqueoCaja_CajaAbierta(string CodigoAbrirCaja)
        {
            return new DArqueoCaja().sp_ArqueoCaja_CajaAbierta(CodigoAbrirCaja);
        }



        public static DataTable sp_ArqueoCaja_Listar_Reporte(string texto, string campo, string estado, DateTime fechaInicial, DateTime fechafinal)
        {
            return new DArqueoCaja().sp_ArqueoCaja_Listar_Reporte(texto, campo, estado, fechaInicial, fechafinal);
        }
    }
}
