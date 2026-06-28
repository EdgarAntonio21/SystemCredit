using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }
        DataTable dataAux;
        DataTable dataPermisos_usuario;
        string resp;


        public static FrmLogin instancia;

        public void focoUsuario() 
        {
            txtUsuario.Focus();
        }
        //Objeto que guarda los permisos del usuario logeado actualmente.//
        public DataTable DataPermisos_usuario { get => dataPermisos_usuario; set => dataPermisos_usuario = value; }


       


        public static FrmLogin GetInstancia()
        {
            if (instancia == null)
                instancia = new FrmLogin();
            return instancia;
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            txtUsuario.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                Program.CodigoAbrirCaja = "";
                dataAux = NUsuario.sp_Usuario_Login(txtUsuario.Text, encriptar(txtPassword.Text));

                //Si es mayor a 0 es que lo ha encontrado al usuario
                if (dataAux.Rows.Count == 1)
                {
                    Program.UsuarioNombreCompleto =  dataAux.Rows[0]["Nombre"].ToString() + " " + dataAux.Rows[0]["Apellido"].ToString();
                    Program.Usuario = dataAux.Rows[0]["Usuario"].ToString();
                    Program.CodigoUsuario = dataAux.Rows[0]["Codigo"].ToString();
                    Program.Cargo = dataAux.Rows[0]["Cargo"].ToString();

                    
                    /*#############  CARGAMOS LOS DATOS DE LA EMPRESA. ##################*/

                    dataAux = NUsuario.sp_Empresa_Listar();
                    if (dataAux.Rows.Count == 1)
                    {
                        Program.Empresa = dataAux.Rows[0]["Empresa"].ToString();
                       // Program.Localidad = dataAux.Rows[0]["Localidad"].ToString();
                        Program.Direccion = dataAux.Rows[0]["Direccion"].ToString();
                        Program.Celular = dataAux.Rows[0]["Celular"].ToString();

                    }
                    /*###########################################################################*/



                    /*#############  Verificamos si hay una caja abierta con el Usuario logeado. ##################*/

                    string CodigoCajaAbierta = NAbrirCaja.sp_Apertura_Cierre_Comprobar(Program.CodigoUsuario);

                    if (CodigoCajaAbierta != "")//Si hay una caja abierta con el usuario logeado.
                    {
                        Program.CodigoAbrirCaja = CodigoCajaAbierta.Trim();
                    }
                    else //No hay una caja abierta con el usuario logeado.
                    {
                        Program.CodigoAbrirCaja = "";
                    }
                    

                    /*###########################################################################*/



                    /*#############  CARGAMOS LOS PERMISOS DEL USUARIO LOGEADO ##################*/

                    DataPermisos_usuario = NUsuario.sp_Usuario_ListarPermisos(Program.CodigoUsuario);

                    /*###########################################################################*/





                    /*################  EVIAMOS LOS DATOS DEL USUARIO LOEGADO PARA LA BITACORA  ##################*/
                    resp = NUsuario.sp_Usuario_CargarUsuario_Bitacora(Program.CodigoUsuario, Program.Usuario, Program.Cargo, ObtenerIpLocal());
                    if (resp != "ok") 
                    {
                        MessageBox.Show("No se cargo los datos del usuario logeado para la bitacora.");
                    }
                    /*#############################################################################*/



                    Frm_Menu_Principal obj = Frm_Menu_Principal.GetInstancia();
                    obj.Show();

                    txtUsuario.Text = "";
                    txtPassword.Text = "";

                    this.Hide();//Oculta.
                }
                else
                {
                    MessageBox.Show("Logeo incorrecto", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FrmLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            instancia = null;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        /*########################################################################*/

        string encriptar(string cadena)
        {
            string resultado = string.Empty;
            Byte[] encriptar = System.Text.Encoding.Unicode.GetBytes(cadena);
            resultado = Convert.ToBase64String(encriptar);

            return resultado;
        }


        string desencriptar(string cadena)
        {
            string resultado = string.Empty;
            Byte[] desencriptar = Convert.FromBase64String(cadena);
            resultado = System.Text.Encoding.Unicode.GetString(desencriptar);

            return resultado;
        }


        string ObtenerIpLocal() 
        {
            string ipLocal = "";
            try
            {              
                var host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        ipLocal =  ip.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return ipLocal;
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsLetterOrDigit(e.KeyChar)) && (e.KeyChar != (char)Keys.Back))
            {
                e.Handled = true;
                return;
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsLetterOrDigit(e.KeyChar)) && (e.KeyChar != (char)Keys.Back))
            {
                e.Handled = true;
                return;
            }
        }

       
    }
}
