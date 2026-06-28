using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using System.Data;

namespace CapaNegocio
{
   public class NBackup
    {
        public static string sp_Backup_Registrar(string codigousuario, string tipoAccion, string NombreBakcup, string descripcion)
        {

            DBackup obj = new DBackup();
            return obj.sp_Backup_Registrar(codigousuario, tipoAccion, NombreBakcup, descripcion);
        }


        public static string sp_Bakup_ObtenerNombreCopia()
        {
            return new DBackup().sp_Bakup_ObtenerNombreCopia();
        }

        //public static string GenerarBackUpJoyeria(string direccion)
        //{
        //    return new DBackup().GenerarBackUp(direccion);
        //}


        public static DataTable sp_Backup_CargarRegistros(string textoBuscqueda, string campo, string estado)
        {
            return new DBackup().sp_Backup_CargarRegistros(textoBuscqueda, campo, estado);
        }


        public static DataTable sp_Backup_Reporte(string texto, string campo, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            return new DBackup().sp_Backup_Reporte(texto, campo, estado, fechainicial, fechaFinal);
        }
    }
}
