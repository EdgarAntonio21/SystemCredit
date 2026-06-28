using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Windows.Forms;
using CapaDatos;

namespace CapaNegocio
{
   public class NPermisos
    {
        public static string sp_Permiso_Editar(DataTable permisos)
        {
            return new DPermisos().sp_Permiso_Editar(permisos);
        }


        public static DataTable sp_Permiso_Listar(string codigoCargo)
        {
            return new DPermisos().sp_Permiso_Listar(codigoCargo);
        }


    }
}
