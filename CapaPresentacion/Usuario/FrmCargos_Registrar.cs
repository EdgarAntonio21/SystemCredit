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
    public partial class FrmCargos_Registrar : Form
    {
        public static FrmCargos_Registrar instancia;
        string resp;
        DataTable dataAux;
        public static FrmCargos_Registrar GetInstancia()
        {
            if (instancia == null)
                instancia = new FrmCargos_Registrar();
            return instancia;
        }
        public FrmCargos_Registrar()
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
                errorProvider1.SetError(txtNombre, "Debe ingresar el nombre del cargo.");
            }

            return valor;
        }
        public void FuncioConsulta(DataGridViewRow fila) 
        {
            try
            {
                LabelMensaje.Text = "CONSULTA";

                txtCodigoCargo.Text = fila.Cells["Codigo"].Value.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();

                txtEstado.Visible = true;
                label3.Visible = true;
                btnRegistrar.Visible = false;
                btnCancelar.Text = "Cerrar";

                txtNombre.ReadOnly = true;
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

                txtCodigoCargo.Text = fila.Cells["Codigo"].Value.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();

                txtEstado.Visible = true;
                label3.Visible = true;
                btnRegistrar.Text = "Eliminar";
                btnCancelar.Text = "Cerrar";

                txtNombre.ReadOnly = true;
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

                txtCodigoCargo.Text = fila.Cells["Codigo"].Value.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();


                txtEstado.Visible = true;
                label3.Visible = true;
                btnRegistrar.Text = "Guardar";
                btnCancelar.Text = "Cerrar";

                txtNombre.ReadOnly = true;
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

                txtCodigoCargo.Text = fila.Cells["Codigo"].Value.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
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
                        resp = NCargos.sp_Cargos_Registrar(txtNombre.Text, txtDescripcion.Text.Trim());

                        if (resp == "ok")
                        {
                            FrmCargos_Buscar obj = FrmCargos_Buscar.GetInstancia();
                            obj.DataListar("", "Codigo", "Todos");

                            this.Alert("Se registro correctamente.", frmAlert.alertTypeEnum.Success);// succes, error, Success, Warning,Info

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
                        resp = NCargos.sp_Cargos_CambioEstado(txtCodigoCargo.Text, CambioEstado());

                        if (resp == "ok")
                        {
                            FrmCargos_Buscar obj = FrmCargos_Buscar.GetInstancia();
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
                        resp = NCargos.sp_Cargos_Eliminar(txtCodigoCargo.Text);

                        if (resp == "ok")
                        {
                            FrmCargos_Buscar obj = FrmCargos_Buscar.GetInstancia();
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
                    resp = NCargos.sp_Cargos_Editar(txtCodigoCargo.Text,txtDescripcion.Text, txtNombre.Text);

                    if (resp == "ok")
                    {
                        FrmCargos_Buscar obj = FrmCargos_Buscar.GetInstancia();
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
            txtNombre.Focus();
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
    }
}
