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
    public partial class FrmCaja_Registrar : Form
    {
        public static FrmCaja_Registrar instancia;
        string resp;
        DataTable dataAux;
        public static FrmCaja_Registrar GetInstancia()
        {
            if (instancia == null)
                instancia = new FrmCaja_Registrar();
            return instancia;
        }
        public FrmCaja_Registrar()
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

      public bool ValidarNombreCaja() 
        {
            bool valor = true;
            try
            {
                dataAux = NCaja.sp_Caja_ValidarNombreCaja(txtCaja.Text);

                if (dataAux.Rows.Count > 0)
                {
                    valor = false;
                    errorProvider1.SetError(txtCodigoCaja, "El nombre de la caja ya se registro.");
                }   
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return valor;
        }

        bool validarDatos() 
        {
            bool valor = true;

            if (txtCaja.Text == "")
            {
                valor = false;
                errorProvider1.SetError(txtCaja, "Debe seleccionar el numero de caja.");

                valor = ValidarNombreCaja();
            }

            return valor;
        }

        public void FuncioConsulta(DataGridViewRow fila) 
        {
            try
            {
                LabelMensaje.Text = "CONSULTA";

                txtCodigoCaja.Text = fila.Cells["Codigo"].Value.ToString();
                txtCaja.Text= fila.Cells["Nombre"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();

                txtEstado.Visible = true;
                label3.Visible = true;

                btnRegistrar.Visible = false;
                btnCancelar.Text = "Cerrar";


                txtCaja.ReadOnly = true;
                txtDescripcion.ReadOnly = true;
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

                txtCodigoCaja.Text = fila.Cells["Codigo"].Value.ToString();
                txtCaja.Text = fila.Cells["Nombre"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();

                txtEstado.Visible = true;
                label3.Visible = true;
                btnRegistrar.Text = "Eliminar";
                btnCancelar.Text = "Cerrar";


                txtCaja.ReadOnly = true;
                txtDescripcion.ReadOnly = true;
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

                txtCodigoCaja.Text = fila.Cells["Codigo"].Value.ToString();
                txtCaja.Text = fila.Cells["Nombre"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();


                txtEstado.Visible = true;
                label3.Visible = true;
                btnRegistrar.Text = "Guardar";
                btnCancelar.Text = "Cerrar";


                txtCaja.ReadOnly = true;
                txtDescripcion.ReadOnly = true;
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

                txtCodigoCaja.Text = fila.Cells["Codigo"].Value.ToString();
                txtCaja.Text = fila.Cells["Nombre"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();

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
                        resp = NCaja.sp_Caja_Registrar(txtCaja.Text, txtDescripcion.Text, Program.CodigoUsuario);

                        if (resp == "ok")
                        {
                            FrmCaja_Buscar obj = FrmCaja_Buscar.GetInstancia();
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
                        resp = NCaja.sp_Caja_CambioEstado(txtCodigoCaja.Text, CambioEstado());

                        if (resp == "ok")
                        {
                            FrmCaja_Buscar obj = FrmCaja_Buscar.GetInstancia();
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
                        resp = NCaja.sp_Caja_Eliminar(txtCodigoCaja.Text);

                        if (resp == "ok")
                        {
                            FrmCaja_Buscar obj = FrmCaja_Buscar.GetInstancia();
                            obj.DataListar("", "Codigo", "Todos");

                            this.Alert("Se ejecuto correctamente.", frmAlert.alertTypeEnum.Success);// succes, error, Success, Warning,Info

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
                    //if (MessageBox.Show("Esta seguro de editar el registro?\nConfirme la accion.", "AVISO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    //{
                    resp = NCaja.sp_Caja_Editar(txtCodigoCaja.Text, txtDescripcion.Text, txtCaja.Text);

                    if (resp == "ok")
                    {
                        FrmCaja_Buscar obj = FrmCaja_Buscar.GetInstancia();
                        obj.DataListar("", "Codigo", "Todos");

                        this.Alert("Se modifico correctamente.", frmAlert.alertTypeEnum.Success);// succes, error, Success, Warning,Info
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(resp);
                    }
                    //}
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

     

        private void FrmRequisitos_Registrar_Load(object sender, EventArgs e)
        {
            txtCaja.Focus();
        }

        private void cbNumeroCaja_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void cbNumeroCaja_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txtCaja.Text != "")
                {
                    ValidarNombreCaja();
                }
                else 
                {
                    errorProvider1.SetError(txtCodigoCaja, "Debe de ingresar el nombre de la caja.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtDescripcion_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtCaja_KeyPress(object sender, KeyPressEventArgs e)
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
    }
}
