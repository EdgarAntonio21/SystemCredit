using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacion
{
    static class Program
    {

        /*####################   LOGIN   #########################*/

        static string codigo;
        static string usuario;
        static string usuarioNombreCompleto;
        static string cargo;
    
        public static string UsuarioNombreCompleto { get => usuarioNombreCompleto; set => usuarioNombreCompleto = value; }
        public static string Usuario { get => usuario; set => usuario = value; }
        public static string CodigoUsuario { get => codigo; set => codigo = value; }
        public static string Cargo { get => cargo; set => cargo = value; }
      

        /*#######################################################*/


        /*##############################  EMPRESA   #################################3*/

        static string empresa;
        static string direccion;
        static string localidad; //Warnes
        static string celular;

        public static string Empresa { get => empresa; set => empresa = value; }
        public static string Direccion { get => direccion; set => direccion = value; }
        public static string Localidad { get => localidad; set => localidad = value; }
        public static string Celular { get => celular; set => celular = value; }



        /*##############################  EMPRESA   #################################3*/



        /*##############################  CAJA   #################################3*/
        public static string codigoAbrirCaja;
        public static string CodigoAbrirCaja { get => codigoAbrirCaja; set => codigoAbrirCaja = value; }

        /*##############################  CAJA   #################################3*/





        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new Form1());
            //Application.Run(new Frm_Menu_Principal());
            Application.Run(FrmLogin.GetInstancia());
        }
    }
}
