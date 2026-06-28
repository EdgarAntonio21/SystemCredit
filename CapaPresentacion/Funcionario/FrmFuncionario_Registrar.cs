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
    public partial class FrmFuncionario_Registrar : Form
    {
        public static FrmFuncionario_Registrar instancia;
        string resp;
        public static FrmFuncionario_Registrar GetInstancia()
        {
            if (instancia == null)
                instancia = new FrmFuncionario_Registrar();
            return instancia;
        }
        public FrmFuncionario_Registrar()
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

            if (txtApellido.Text == "")
            {
                valor = false;
                errorProvider1.SetError(txtApellido, "Debe de ingresar un Apellido.");
              
            }

            if (txtNumDocumento.Text == "")
            {
                valor = false;
                errorProvider1.SetError(txtNumDocumento, "Debe de ingresar el Numero documento.");
              
            }

            if (txtLugar.Text == "")
            {
                valor = false;
                errorProvider1.SetError(txtLugar, "Debe de ingresar lugar de emision de la CI.");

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

            if (cboCargos.Text == "")
            {
                valor = false;
                errorProvider1.SetError(cboCargos, "Debe de seleccionar un cargo");

            }


            return valor;
        }


        public void FuncioConsulta(DataGridViewRow fila) 
        {
            try
            {
                LabelMensaje.Text = "CONSULTA";
               
                txtCodigoPersona.Text = fila.Cells["CODIGO"].Value.ToString();
                txtNombre.Text = fila.Cells["NOMBRES"].Value.ToString();
                txtApellido.Text = fila.Cells["APELLIDOS"].Value.ToString();
                txtNumDocumento.Text = fila.Cells["NRO. DOCUMENTO"].Value.ToString();
                txtLugar.Text = fila.Cells["LUGAR"].Value.ToString();
                txtExtension.Text = fila.Cells["EXTENCION"].Value.ToString();                
                txtCelular.Text = fila.Cells["CELULAR"].Value.ToString();
               
                if (fila.Cells["WASAP"].Value.ToString() == "1" ? checkWasap.Checked = true : checkWasap.Checked = false) ;
                txtDireccion.Text = fila.Cells["DIRECCION"].Value.ToString();
                txtEstado.Text = fila.Cells["ESTADO"].Value.ToString();
                cboCargos.Text = fila.Cells["CARGO"].Value.ToString();


                txtEstado.Visible = true;
                label3.Visible = true;
                btnRegistrar.Visible = false;
                btnCancelar.Text = "Cerrar";

                txtNombre.ReadOnly = true;
                txtApellido.ReadOnly = true;
                txtNumDocumento.ReadOnly = true;
                txtExtension.ReadOnly = true;
                txtLugar.ReadOnly = true;
                txtCelular.ReadOnly = true;
                txtDireccion.ReadOnly = true;
                checkWasap.Enabled = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void FuncionEliminar(DataGridViewRow fila)
        {
            try
            {
                LabelMensaje.Text = "ELIMINAR";


                txtCodigoPersona.Text = fila.Cells["CODIGO"].Value.ToString();
                txtNombre.Text = fila.Cells["NOMBRES"].Value.ToString();
                txtApellido.Text = fila.Cells["APELLIDOS"].Value.ToString();
         
                txtNumDocumento.Text = fila.Cells["NRO. DOCUMENTO"].Value.ToString();
                txtLugar.Text = fila.Cells["LUGAR"].Value.ToString();
                txtExtension.Text = fila.Cells["EXTENCION"].Value.ToString();              
                    
                txtCelular.Text = fila.Cells["CELULAR"].Value.ToString();
              
                if (fila.Cells["WASAP"].Value.ToString() == "1" ? checkWasap.Checked = true : checkWasap.Checked = false) ;
                txtDireccion.Text = fila.Cells["DIRECCION"].Value.ToString();
                txtEstado.Text = fila.Cells["ESTADO"].Value.ToString();
                cboCargos.Text = fila.Cells["CARGO"].Value.ToString();


                txtEstado.Visible = true;
                label3.Visible = true;
                btnRegistrar.Text = "Eliminar";
                btnCancelar.Text = "Cerrar";


                txtNombre.ReadOnly = true;
                txtApellido.ReadOnly = true;
                txtNumDocumento.ReadOnly = true;
                txtExtension.ReadOnly = true;
                txtLugar.ReadOnly = true;
                txtCelular.ReadOnly = true;
                txtDireccion.ReadOnly = true;
                checkWasap.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void FuncionCambioEstado(DataGridViewRow fila)
        {
            try
            {
                LabelMensaje.Text = "CAMBIAR ESTADO";


                txtCodigoPersona.Text = fila.Cells["CODIGO"].Value.ToString();
                txtNombre.Text = fila.Cells["NOMBRES"].Value.ToString();
                txtApellido.Text = fila.Cells["APELLIDOS"].Value.ToString();
        
                txtNumDocumento.Text = fila.Cells["NRO. DOCUMENTO"].Value.ToString();
                txtLugar.Text = fila.Cells["LUGAR"].Value.ToString();
                txtExtension.Text = fila.Cells["EXTENCION"].Value.ToString();                

                txtCelular.Text = fila.Cells["CELULAR"].Value.ToString();
                
                if (fila.Cells["WASAP"].Value.ToString() == "1" ? checkWasap.Checked = true : checkWasap.Checked = false) ;
                txtDireccion.Text = fila.Cells["DIRECCION"].Value.ToString();
                txtEstado.Text = fila.Cells["ESTADO"].Value.ToString();
                cboCargos.Text = fila.Cells["CARGO"].Value.ToString();


                txtEstado.Visible = true;
                label3.Visible = true;
                btnRegistrar.Text = "Guardar";
                btnCancelar.Text = "Cerrar";


                txtNombre.ReadOnly = true;
                txtApellido.ReadOnly = true;
                txtNumDocumento.ReadOnly = true;
                txtExtension.ReadOnly = true;
                txtLugar.ReadOnly = true;
                txtCelular.ReadOnly = true;
                txtDireccion.ReadOnly = true;
                checkWasap.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void FuncionEditar(DataGridViewRow fila)
        {
            try
            {
                LabelMensaje.Text = "EDITAR";


                txtCodigoPersona.Text = fila.Cells["CODIGO"].Value.ToString();
                txtNombre.Text = fila.Cells["NOMBRES"].Value.ToString();
                txtApellido.Text = fila.Cells["APELLIDOS"].Value.ToString();
    
                txtNumDocumento.Text = fila.Cells["NRO. DOCUMENTO"].Value.ToString();
                txtLugar.Text = fila.Cells["LUGAR"].Value.ToString();
                txtExtension.Text = fila.Cells["EXTENCION"].Value.ToString();
   
                txtCelular.Text = fila.Cells["CELULAR"].Value.ToString();

                if (fila.Cells["WASAP"].Value.ToString() == "1" ? checkWasap.Checked = true : checkWasap.Checked = false) ;
                txtDireccion.Text = fila.Cells["DIRECCION"].Value.ToString();
                txtEstado.Text = fila.Cells["ESTADO"].Value.ToString();
                cboCargos.Text = fila.Cells["CARGO"].Value.ToString();

                txtEstado.Visible = true;
                label3.Visible = true;
                btnRegistrar.Text = "Editar";
                btnCancelar.Text = "Cerrar";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        public void cargarCargos()
        {
            try
            {
                cboCargos.DisplayMember = "Nombre";
                cboCargos.ValueMember = "Codigo";
                cboCargos.DataSource = NCargos.sp_Cargos_Listar("", "Codigo", "Habilitado"); //Devolvera los cargos habilitados.
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



     

        string obtenerWasap()
        {
            string valor = "0";

            if (checkWasap.Checked == true)
            {
                valor = "1";
            }
          
            return valor;
        }

       

        string CambioEstado() 
        {
            string valor = "N/A";
            if (txtEstado.Text == "Habilitado")
                valor ="Deshabilitado";
            else if (txtEstado.Text == "Deshabilitado")
                valor = "Habilitado";
            return valor;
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
                if (btnRegistrar.Text == "Registrar")
                {
                    if (validarDatos())
                    {
                        resp = NFuncionario.sp_Fucionario_Registrar(txtNombre.Text.Trim(), txtApellido.Text.Trim(), txtNumDocumento.Text, txtLugar.Text, txtExtension.Text, txtDireccion.Text, txtCelular.Text, obtenerWasap(), Program.CodigoUsuario, cboCargos.SelectedValue.ToString());

                        if (resp == "ok")
                        {
                            FrmFuncionario_Buscar obj = FrmFuncionario_Buscar.GetInstancia();
                            obj.DataListar("", "Codigo", "Todos");

                            this.Alert("Se registro correctamente.", frmAlert.alertTypeEnum.Success);

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show(resp);
                        }
                    }
                }


                else if (btnRegistrar.Text == "Guardar")
                {
                    if (MessageBox.Show("Esta seguro de cambiar el Estado a " + CambioEstado() + "?\nConfirme la accion.", "AVISO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        resp = NFuncionario.sp_Funcionario_CambioEstado(txtCodigoPersona.Text, CambioEstado());

                        if (resp == "ok")
                        {
                            FrmFuncionario_Buscar obj = FrmFuncionario_Buscar.GetInstancia();
                            obj.DataListar("", "Codigo", "Todos");

                            this.Alert("Se modifico correctamente.", frmAlert.alertTypeEnum.Success);// succes, error, Success, Warning,Info

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show(resp);
                        }
                    }
                }


                else if (btnRegistrar.Text == "Eliminar")
                {
                    if (MessageBox.Show("Esta seguro de eliminar el registro?\nConfirme la accion.", "AVISO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        resp = NFuncionario.sp_Funcionario_Eliminar(txtCodigoPersona.Text);

                        if (resp == "ok")
                        {
                            FrmFuncionario_Buscar obj = FrmFuncionario_Buscar.GetInstancia();
                            obj.DataListar("", "Codigo", "Todos");

                            this.Alert("Se ejecuto correctamente.", frmAlert.alertTypeEnum.Success);

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show(resp);
                        }
                    }
                }


                else if (btnRegistrar.Text == "Editar")
                {
                    if (MessageBox.Show("Esta seguro de editar el registro?\nConfirme la accion.", "AVISO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        resp = NFuncionario.sp_Funcionario_Editar(txtCodigoPersona.Text, txtNombre.Text.Trim(), txtApellido.Text.Trim(), txtNumDocumento.Text, txtLugar.Text, txtExtension.Text, txtDireccion.Text, txtCelular.Text, obtenerWasap(), Program.CodigoUsuario, cboCargos.SelectedValue.ToString());

                        if (resp == "ok")
                        {
                            FrmFuncionario_Buscar obj = FrmFuncionario_Buscar.GetInstancia();
                            obj.DataListar("", "Codigo", "Todos");

                            this.Alert("Se modifico correctamente.", frmAlert.alertTypeEnum.Success);// succes, error, Success, Warning,Info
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
            txtNombre.Focus();
        }

        private void checkWasap_CheckedChanged(object sender, EventArgs e)
        {
            if (checkWasap.Checked)
            {
                pictureBox2.Visible = true;
            }
            else 
            {
                pictureBox2.Visible = false;
            }
        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!(char.IsLetter(e.KeyChar)) && !(char.IsWhiteSpace(e.KeyChar)) && (e.KeyChar != (char)Keys.Back))
                {
                    e.Handled = true;
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtApellido_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!(char.IsLetter(e.KeyChar)) && !(char.IsWhiteSpace(e.KeyChar)) && (e.KeyChar != (char)Keys.Back))
                {
                    e.Handled = true;
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtDireccion_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!(char.IsLetterOrDigit(e.KeyChar)) && !(char.IsWhiteSpace(e.KeyChar)) && (e.KeyChar != (char)Keys.Back))
                {
                    e.Handled = true;
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtLugar_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!(char.IsLetter(e.KeyChar)) && !(char.IsWhiteSpace(e.KeyChar)) && (e.KeyChar != (char)Keys.Back))
                {
                    e.Handled = true;
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtExtension_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtNumDocumento_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!(char.IsDigit(e.KeyChar)) && (e.KeyChar != (char)Keys.Back))
                {
                    e.Handled = true;
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }           
        }

        private void txtCelular_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!(char.IsDigit(e.KeyChar)) && (e.KeyChar != (char)Keys.Back))
                {
                    e.Handled = true;
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
