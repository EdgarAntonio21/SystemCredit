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
    public partial class FrmTipoCredito_Registrar : Form
    {
        public static FrmTipoCredito_Registrar instancia;
        string resp;
        public static FrmTipoCredito_Registrar GetInstancia()
        {
            if (instancia == null)
                instancia = new FrmTipoCredito_Registrar();
            return instancia;
        }
        public FrmTipoCredito_Registrar()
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
                errorProvider1.SetError(txtNombre, "Deve de ingresar agregar el nombre.");
                return valor;
            }


            if (dataDetalle.Rows.Count==0)
            {
                valor = false;
                errorProvider1.SetError(dataDetalle, "Deve de ingresar los requisitos.");
                return valor;
            }
            return valor;
        }

        public void cargarDatos(DataGridViewRow fila)
        {
            try
            {
                dataDetalle.Rows.Add(
                    fila.Cells["Codigo"].Value.ToString(),
                    fila.Cells["Nombre"].Value.ToString(),
                    fila.Cells["Anexo"].Value.ToString(),
                    fila.Cells["Descripcion"].Value.ToString());

               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        void CargarDetalle(string codigoTipoCredito) 
        {
            try
            {
                dataDetalle.DataSource = NTipoCredito.sp_TipoCredito_Detalle_Listar(codigoTipoCredito);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        public void FuncioConsulta(DataGridViewRow fila) 
        {
            try
            {
                LabelMensaje.Text = "CONSULTA";


                txtCodigoTipoCredito.Text = fila.Cells["Codigo"].Value.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtDescipcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();

                CargarDetalle(txtCodigoTipoCredito.Text);

                txtEstado.Visible = true;
                label3.Visible = true;
                btnRegistrar.Visible = false;
                btnCancelar.Text = "Cerrar";

                groupContenedor.Enabled = false;

                btnBorrar.Visible = false;
                btnAgregar.Visible = false;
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

                txtCodigoTipoCredito.Text = fila.Cells["Codigo"].Value.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtDescipcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();

                CargarDetalle(txtCodigoTipoCredito.Text);

                txtEstado.Visible = true;
                label3.Visible = true;
                btnRegistrar.Text = "Eliminar";
                btnCancelar.Text = "Cerrar";
                groupContenedor.Enabled = false;

                btnBorrar.Visible = false;
                btnAgregar.Visible = false;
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

                txtCodigoTipoCredito.Text = fila.Cells["Codigo"].Value.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtDescipcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();

                CargarDetalle(txtCodigoTipoCredito.Text);

                txtEstado.Visible = true;
                label3.Visible = true;
                btnRegistrar.Text = "Guardar";
                btnCancelar.Text = "Cerrar";
                groupContenedor.Enabled = false;

                btnBorrar.Visible = false;
                btnAgregar.Visible = false;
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

                txtCodigoTipoCredito.Text = fila.Cells["Codigo"].Value.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtDescipcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();

                CargarDetalle(txtCodigoTipoCredito.Text);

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
                        resp = NTipoCredito.sp_TipoCredito_Registrar(txtNombre.Text.Trim(), txtDescipcion.Text.Trim(), dataDetalle);

                        if (resp == "ok")
                        {
                            FrmTipoCredito_Buscar obj = FrmTipoCredito_Buscar.GetInstancia();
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
                        resp = NTipoCredito.sp_TipoCredito_CambioEstado(txtCodigoTipoCredito.Text, CambioEstado());

                        if (resp == "ok")
                        {
                            FrmTipoCredito_Buscar obj = FrmTipoCredito_Buscar.GetInstancia();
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
                        resp = NTipoCredito.sp_TipoCredito_Eliminar(txtCodigoTipoCredito.Text);

                        if (resp == "ok")
                        {
                            FrmTipoCredito_Buscar obj = FrmTipoCredito_Buscar.GetInstancia();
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
                        resp = NTipoCredito.sp_TipoCredito_Editar(txtCodigoTipoCredito.Text, txtNombre.Text.Trim(), txtDescipcion.Text.Trim(), dataDetalle);

                        if (resp == "ok")
                        {
                            FrmVehiculo_Buscar obj = FrmVehiculo_Buscar.GetInstancia();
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

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                FrmRequisitos_Buscar obj = FrmRequisitos_Buscar.GetInstancia();
                obj.OcultarMenu();
                obj.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataDetalle.Rows.Count > 0) 
                {
                    dataDetalle.Rows.RemoveAt(0);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
