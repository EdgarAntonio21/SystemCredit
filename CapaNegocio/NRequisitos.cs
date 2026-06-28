using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using System.Data;

namespace CapaNegocio
{
   public class NRequisitos
    {
        public static string sp_Requisitos_Registrar(string nombre, string descripcion, bool requiereAnexo)
        {
            string anexo = (requiereAnexo == true) ? "S" : "N";

            return new DRequisitos().sp_Requisitos_Registrar(nombre, descripcion, anexo);
        }

        public static string sp_Requisitos_CambioEstado(string codigo, string estado)
        {
            return new DRequisitos().sp_Requisitos_CambioEstado(codigo, estado);
        }

        public static string sp_Requisitos_Eliminar(string codigo)
        {
            return new DRequisitos().sp_Requisitos_Eliminar(codigo);
        }

        public static string sp_Requisitos_Editar(string codigo,string nombre, string descripcion, bool requiereAnexo)
        {
            string anexo = (requiereAnexo == true) ? "S" : "N";

            return new DRequisitos().sp_Requisitos_Editar(codigo, nombre, descripcion, anexo);
        }

        public static DataTable sp_Bodega_Listar(string texto, string campo, string estado)
        {
            return new DRequisitos().sp_Requisitos_Consultar(texto, campo, estado);
        }




        public static DataTable sp_Requisito_Reporte(string texto, string campo, string estado)
        {
            return new DRequisitos().sp_Requisito_Reporte(texto, campo, estado);
        }

    }
}
