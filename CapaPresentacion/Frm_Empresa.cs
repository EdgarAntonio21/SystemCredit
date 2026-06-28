using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class Frm_Empresa : Form
    {
        public static Frm_Empresa instancia;
        string resp;
        DataTable dataAux;


        public static Frm_Empresa GetInstancia()
        {
            if (instancia == null)
                instancia = new Frm_Empresa();
            return instancia;
        }
        public Frm_Empresa()
        {
            InitializeComponent();
        }

        private void FrmRequisitos_Registrar_FormClosed(object sender, FormClosedEventArgs e)
        {
            instancia = null;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        bool validarDatos() 
        {
            bool valor = true;

            if (txtNombre.Text == "")
            {
                valor = false;
                errorProvider1.SetError(txtNombre, "Debe de ingresar un Nombre.");
                
            }

            if (txtCelular.Text == "")
            {
                valor = false;
                errorProvider1.SetError(txtCelular, "Debe de ingresar un numero de Celular.");
               
            }


            if (txtDireccion.Text == "")
            {
                valor = false;
                errorProvider1.SetError(txtDireccion, "Debe de ingresar una Direccion.");
               
            }

          

            return valor;
        }


        void cargarDatos() 
        {
            try
            {
                dataAux = NEmpresa.sp_Empresa_Cargar();

                if (dataAux.Rows.Count > 0)
                {
                    txtCodigo.Text = dataAux.Rows[0]["Codigo"].ToString();
                    txtNombre.Text = dataAux.Rows[0]["Empresa"].ToString();
                    txtDireccion.Text = dataAux.Rows[0]["Direccion"].ToString();
                    txtCelular.Text = dataAux.Rows[0]["Celular"].ToString();

                    numMora.Value = Convert.ToInt32( dataAux.Rows[0]["mora"].ToString());
                    numTolerancia.Value = Convert.ToInt32(dataAux.Rows[0]["diasTolerancia"].ToString());
                }
                else 
                {
                    btnRegistrar.Visible = false;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

      
       

    

        public void Alert(string msg, frmAlert.alertTypeEnum type)
        {
            frmAlert f = new frmAlert();
            f.setAlert(msg, type);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnRegistrar.Text == "Editar")
                {
                    if (validarDatos())
                    {
                        resp = NEmpresa.sp_Empres_Editar(txtNombre.Text.Trim(),  txtDireccion.Text, txtCelular.Text, txtCodigo.Text);

                        if (resp == "ok")
                        {

                            this.Alert("Se actualizo correctamente.", frmAlert.alertTypeEnum.Success);

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show(resp);
                        }
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

      
        private void FrmRequisitos_Registrar_Load(object sender, EventArgs e)
        {
            cargarDatos();
            txtNombre.Focus();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (button2.Text == "Editar")
                {
                    if (validarDatos())
                    {
                        resp = NEmpresa.sp_Empres_Mora_Tolerancia_Editar(numMora.Value.ToString(), numTolerancia.Value.ToString(), txtCodigo.Text);

                        if (resp == "ok")
                        {
                            this.Alert("Se actualizo correctamente.", frmAlert.alertTypeEnum.Success);

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show(resp);
                        }
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }










        /*############################## VALIDACION ############################*/

        public void validarPermisos()
        {
            try
            {
                if (Program.Cargo.Trim() != "Administrador")
                {
                    btnRegistrar.Visible = false;
                    button2.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void numMora_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                e.Handled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void numTolerancia_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                e.Handled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
