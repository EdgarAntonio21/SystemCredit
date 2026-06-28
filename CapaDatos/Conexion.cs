using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace CapaDatos
{
    public class Conexion
    {
        public static string cn = ConfigurationManager.ConnectionStrings["BD_Creditos"].ConnectionString;

        public static string CnMaster = ConfigurationManager.ConnectionStrings["BD_Master"].ConnectionString;

        // Cadena de conexion principal del sistema.
        //static public string cn = "Data Source=DESKTOP-TFV0QBE\\MSSQLSERVER1;Initial Catalog=BD_Creditos;Integrated Security=True";

        //para ralizar operaciones de  generar base de datos y restaurar bases de datos
        //public static string CnMaster = "Data Source=(Local); Initial Catalog = master; Integrated Security =SSPI";
    }
}
