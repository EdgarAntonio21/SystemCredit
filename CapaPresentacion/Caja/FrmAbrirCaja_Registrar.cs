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
    public partial class FrmAbrirCaja_Registrar : Form
    {
        public static FrmAbrirCaja_Registrar instancia;
        string resp;
        DataTable dataAux;
        public static FrmAbrirCaja_Registrar GetInstancia()
        {
            if (instancia == null)
                instancia = new FrmAbrirCaja_Registrar();
            return instancia;
        }
        public FrmAbrirCaja_Registrar()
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



      public  void CargarCajasDisponibles() 
        {
            try
            {           
                    txtCaja.DisplayMember = "Nombre";
                    txtCaja.ValueMember = "Codigo";
                    txtCaja.DataSource = NCaja.sp_Caja_CargarCajas();
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        bool validarDatos()
        {
            bool valor = true;
            try
            {
                if (txtCaja.Text == "")
                {
                    valor = false;
                    errorProvider1.SetError(txtCaja, "Debe seleccionar la caja.");
                }

                //if (Program.CodigoAbrirCaja.Trim() != "")
                //{
                //    valor = false;
                //    this.Alert("La caja esta abierta.", frmAlert.alertTypeEnum.Info);
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return valor;
        }

        bool validarReferencias()
        {
            bool valor = true;
            try
            {
                dataAux = NAbrirCaja.sp_AbrirCaja_ComprobarEgresosCobrosCuotas(txtCodigoAbrirCaja.Text);

                if (dataAux.Rows.Count > 0)
                {
                    //Validar si las columnas Egreso, tiene un valor numerico.
                    if (dataAux.Rows[0]["Egresos"].ToString() != "")
                    {
                        valor = false;
                        MessageBox.Show("No se puede anular la apertura.\nSe registro egresos en esta caja", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return valor;
                    }

                    //Validar si las columnas CobrosVigentes, tiene un valor numerico.
                    if (dataAux.Rows[0]["Cobros"].ToString() != "")
                    {
                        valor = false;
                        MessageBox.Show("No se puede anular la apertura.\nSe registro cobros de cuotas en esta caja", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return valor;
        }


        public void FuncioConsulta(DataGridViewRow fila) 
        {
            try
            {
                LabelMensaje.Text = "CONSULTA";

                txtCodigoCaja.Text = fila.Cells["CodigoCaja"].Value.ToString();
                txtCodigoAbrirCaja.Text = fila.Cells["CodigoAbrirCaja"].Value.ToString();

                txtCaja.Text= fila.Cells["Caja"].Value.ToString();
                txtUsuario.Text = Program.UsuarioNombreCompleto;//fila.Cells["Codigo_Usuario"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();

                labelFecha.Text = fila.Cells["Fecha_Apertura"].Value.ToString();
                label7.Visible = true;
                labelFecha.Visible = true;

                txtComentario.Text = fila.Cells["Descripcion"].Value.ToString();
                txtSaldoInicial.Value = Convert.ToDecimal(fila.Cells["Monto_Inicial"].Value);

                txtEstado.Visible = true;
                label3.Visible = true;

                txtCaja.Enabled = false;
                txtComentario.ReadOnly = true;
                txtSaldoInicial.Enabled = false;
                btnRegistrar.Visible = false;
                btnCancelar.Text = "Cerrar";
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

                txtCodigoCaja.Text = fila.Cells["CodigoCaja"].Value.ToString();
                txtCodigoAbrirCaja.Text = fila.Cells["CodigoAbrirCaja"].Value.ToString();

                txtCaja.Text = fila.Cells["Caja"].Value.ToString();
                txtUsuario.Text = Program.UsuarioNombreCompleto;//fila.Cells["Codigo_Usuario"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();

                labelFecha.Text = fila.Cells["Fecha_Apertura"].Value.ToString();
                label7.Visible = true;
                labelFecha.Visible = true;

                txtComentario.Text = fila.Cells["Descripcion"].Value.ToString();
                txtSaldoInicial.Text = fila.Cells["Monto_Inicial"].Value.ToString();

                txtEstado.Visible = true;
                label3.Visible = true;

                txtCaja.Enabled = false;
                txtComentario.ReadOnly = true;
                txtSaldoInicial.Enabled = false;
                btnRegistrar.Text = "Eliminar";
                btnRegistrar.Visible = true;
                btnCancelar.Text = "Cerrar";            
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
                LabelMensaje.Text = "ANULAR";

                txtCodigoCaja.Text = fila.Cells["CodigoCaja"].Value.ToString();
                txtCodigoAbrirCaja.Text = fila.Cells["CodigoAbrirCaja"].Value.ToString();

                txtCaja.Text = fila.Cells["Caja"].Value.ToString();
                txtUsuario.Text = Program.UsuarioNombreCompleto;//fila.Cells["Codigo_Usuario"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();

                labelFecha.Text = fila.Cells["Fecha_Apertura"].Value.ToString();
                label7.Visible = true;
                labelFecha.Visible = true;

                txtComentario.Text = fila.Cells["Descripcion"].Value.ToString();
                txtSaldoInicial.Text = fila.Cells["Monto_Inicial"].Value.ToString();

                txtEstado.Visible = true;
                label3.Visible = true;

                
                txtCaja.Enabled = false;
                txtComentario.ReadOnly = true;
                txtSaldoInicial.Enabled = false;
                btnRegistrar.Text = "Anular";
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
                        resp = NAbrirCaja.sp_Caja_Abrir(Convert.ToInt32(txtCaja.SelectedValue), Convert.ToInt32(Program.CodigoUsuario), txtSaldoInicial.Value, txtComentario.Text);

                        if (resp != "")
                        {
                            Program.CodigoAbrirCaja = resp; //Devuelve el "CodigoAbrirCaja".

                            FrmAbrirCaja_Buscar obj = FrmAbrirCaja_Buscar.GetInstancia();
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


                else if (btnRegistrar.Text == "Anular")
                {
                    if (validarReferencias())//NOTA:: Valida que la caja a cambiar estado no tenga egresos o ingresos registrados.
                    {
                        if (MessageBox.Show("Esta seguro de anular la apertura de caja.?\nConfirme la accion.", "AVISO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                        {
                            resp = NAbrirCaja.sp_AbrirCaja_CambioEstado(txtCodigoAbrirCaja.Text, "Nulo");

                            if (resp == "ok")
                            {
                                Program.CodigoAbrirCaja = ""; //borra el valor del "CodigoAbrirCaja".
                                FrmAbrirCaja_Buscar obj = FrmAbrirCaja_Buscar.GetInstancia();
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


                else if (btnRegistrar.Text == "Eliminar")
                {
                    if (MessageBox.Show("Esta seguro de eliminar el registro?\nConfirme la accion.", "AVISO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        resp = NAbrirCaja.sp_AbrirCaja_Eliminar(txtCodigoAbrirCaja.Text);

                        if (resp == "ok")
                        {

                            FrmAbrirCaja_Buscar obj = FrmAbrirCaja_Buscar.GetInstancia();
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

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        public void validarAperturaCaja()
        {
            try
            {
                if (Program.CodigoAbrirCaja.Trim() == "")// La caja esta cerrada: Se abrira un nuevo registro.
                {
                    txtUsuario.Text = Program.UsuarioNombreCompleto;
                    txtCaja.Focus();
                }
                else // La caja esta abierto.
                {
                    txtCaja.Enabled = false;
                    txtComentario.ReadOnly = true;
                    txtSaldoInicial.Enabled = true;
                    btnRegistrar.Visible = false;
                    btnCancelar.Text = "Cerrar";

                    labelMensaje2.Visible = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }


        private void cbNumeroCaja_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }




        private void txtComentario_KeyPress(object sender, KeyPressEventArgs e)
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
