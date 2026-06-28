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
    public partial class FrmEgresos_Registrar : Form
    {
        public static FrmEgresos_Registrar instancia;
        string resp;
        public static FrmEgresos_Registrar GetInstancia()
        {
            if (instancia == null)
                instancia = new FrmEgresos_Registrar();
            return instancia;
        }
        public FrmEgresos_Registrar()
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

            if (numRetiro.Value == 0)
            {
                valor = false;
                errorProvider1.SetError(numRetiro, "Debe de ingresar el monto a retirar.");
            }

            return valor;
        }

     

        public void FuncioConsulta(DataGridViewRow fila) 
        {
            try
            {
                LabelMensaje.Text = "CONSULTA";

                txtCodigoEgreso.Text = fila.Cells["Codigo"].Value.ToString();
                txtCodigoAbrirCaja.Text = fila.Cells["CodigoAbrirCaja"].Value.ToString();
                txtNombre.Text = fila.Cells["Nombre y Apellido"].Value.ToString();
                numRetiro.Value = Convert.ToDecimal(fila.Cells["Retiro"].Value.ToString());
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();
                labelFecha.Text = fila.Cells["Fecha_Registro"].Value.ToString();

              
                txtEstado.Visible = true;
                label3.Visible = true;

                btnRegistrar.Visible = false;
                btnCancelar.Text = "Cerrar";

                txtNombre.ReadOnly = true;
                txtDescripcion.ReadOnly = true;
                numRetiro.Enabled = false;

                labelFecha.Visible = true;
                label7.Visible = true;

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

                txtCodigoEgreso.Text = fila.Cells["Codigo"].Value.ToString();
                txtCodigoAbrirCaja.Text = fila.Cells["CodigoAbrirCaja"].Value.ToString();
                txtNombre.Text = fila.Cells["Nombre y Apellido"].Value.ToString();
                numRetiro.Value = Convert.ToDecimal(fila.Cells["Retiro"].Value.ToString());
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();
                labelFecha.Text = fila.Cells["Fecha_Registro"].Value.ToString();


                txtEstado.Visible = true;
                label3.Visible = true;

                btnRegistrar.Text  = "Eliminar";
                btnCancelar.Text = "Cerrar";

                txtNombre.ReadOnly = true;
                txtDescripcion.ReadOnly = true;
                numRetiro.Enabled = false;

                labelFecha.Visible = true;
                label7.Visible = true;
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

                txtCodigoEgreso.Text = fila.Cells["Codigo"].Value.ToString();
                txtCodigoAbrirCaja.Text = fila.Cells["CodigoAbrirCaja"].Value.ToString();
                txtNombre.Text = fila.Cells["Nombre y Apellido"].Value.ToString();
                numRetiro.Value = Convert.ToDecimal(fila.Cells["Retiro"].Value.ToString());
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();
                labelFecha.Text = fila.Cells["Fecha_Registro"].Value.ToString();


                txtEstado.Visible = true;
                label3.Visible = true;

                btnRegistrar.Text ="Guardar";
                btnCancelar.Text = "Cerrar";

                txtNombre.ReadOnly = true;
                txtDescripcion.ReadOnly = true;
                numRetiro.Enabled = false;

                labelFecha.Visible = true;
                label7.Visible = true;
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

                txtCodigoEgreso.Text = fila.Cells["Codigo"].Value.ToString();
                txtCodigoAbrirCaja.Text = fila.Cells["CodigoAbrirCaja"].Value.ToString();
                txtNombre.Text = fila.Cells["Nombre y Apellido"].Value.ToString();
                numRetiro.Value = Convert.ToDecimal(fila.Cells["Retiro"].Value.ToString());
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();
                labelFecha.Text = fila.Cells["Fecha_Registro"].Value.ToString();


                txtEstado.Visible = true;
                label3.Visible = true;

                btnRegistrar.Text ="Editar";
                btnCancelar.Text = "Cerrar";


                labelFecha.Visible = true;
                label7.Visible = true;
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
                        resp = NEgresos.sp_Egreso_Registrar(Program.CodigoUsuario, Program.CodigoAbrirCaja, numRetiro.Value.ToString(), txtDescripcion.Text, txtNombre.Text);

                        if (resp == "ok")
                        {
                            FrmEgresos_Buscar obj = FrmEgresos_Buscar.GetInstancia();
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
                        resp = NEgresos.sp_Egresos_CambioEstado(txtCodigoEgreso.Text, CambioEstado());

                        if (resp == "ok")
                        {
                            FrmEgresos_Buscar obj = FrmEgresos_Buscar.GetInstancia();
                            obj.DataListar("", "Codigo", "Todos");

                            this.Alert("Se modifico correctamente.", frmAlert.alertTypeEnum.Success);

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
                        resp = NEgresos.sp_Egreso_Eliminar(txtCodigoEgreso.Text);

                        if (resp == "ok")
                        {
                            FrmEgresos_Buscar obj = FrmEgresos_Buscar.GetInstancia();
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
                        resp = NEgresos.sp_Caja_Editar(txtCodigoEgreso.Text,Program.CodigoUsuario, Program.CodigoAbrirCaja, numRetiro.Value.ToString(), txtDescripcion.Text, txtNombre.Text);

                        if (resp == "ok")
                        {
                            FrmEgresos_Buscar obj = FrmEgresos_Buscar.GetInstancia();
                            obj.DataListar("", "Codigo", "Todos");

                            this.Alert("Se modifico correctamente.", frmAlert.alertTypeEnum.Success);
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
