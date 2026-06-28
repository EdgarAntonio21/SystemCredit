using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using CapaDatos;

namespace CapaNegocio
{
   public class NEmpresa
    {
        public static string sp_Empres_Editar(string nombre, string direccion, string celular, string codigo)
        {
            return new DEmpresa().sp_Empres_Editar(nombre, direccion, celular, codigo);
        }


        public static string sp_Empres_Mora_Tolerancia_Editar(string mora, string tolerancia, string codigo)
        {
            return new DEmpresa().sp_Empres_Mora_Tolerancia_Editar(mora, tolerancia, codigo);
        }


        public static DataTable sp_Empresa_Cargar()
        {
            return new DEmpresa().sp_Empresa_Cargar();
        }

    }
}
