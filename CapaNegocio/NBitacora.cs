using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using System.Data;

namespace CapaNegocio
{
  public  class NBitacora
    {

        public static DataTable sp_Bitacora_Listar(string texto, string campo, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            return new DBitacora().sp_Bitacora_Listar(texto, campo, estado, fechainicial, fechaFinal);
        }

        public static DataTable sp_Bitacora_Reporte(string texto, string campo, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            return new DBitacora().sp_Bitacora_Reporte(texto, campo, estado, fechainicial, fechaFinal);
        }
    }
}
