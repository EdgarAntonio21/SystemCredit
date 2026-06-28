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
    public partial class FrmVehiculo_Registrar : Form
    {
        public static FrmVehiculo_Registrar instancia;
        string resp;
        public static FrmVehiculo_Registrar GetInstancia()
        {
            if (instancia == null)
                instancia = new FrmVehiculo_Registrar();
            return instancia;
        }
        public FrmVehiculo_Registrar()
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


       public  void cargarTipoVehiculos() 
        {
            try
            {
                cboTipoVehiculo.DisplayMember = "Nombre";
                cboTipoVehiculo.ValueMember = "codigo";
                cboTipoVehiculo.DataSource = NVehiculo.sp_Vehiculo_Listar_TipoVehiculo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        bool validarDatos() 
        {
            bool valor = true;

            if (txtMarca.Text == "")
            {
                valor = false;
                errorProvider1.SetError(txtMarca, "Debe de ingresar la marca.");
              
            }

            if (txtColor.Text == "")
            {
                valor = false;
                errorProvider1.SetError(txtColor, "Debe de ingresar el color.");
              
            }


            if (txtChasis.Text == "")
            {
                valor = false;
                errorProvider1.SetError(txtChasis, "Debe de ingresar el chasis.");
               
            }

            if (numPrecio.Value == 0)
            {
                valor = false;
                errorProvider1.SetError(label10, "Debe de ingresar el precio del motorizado.");
               
            }

            if (txtCodigoTipoVehiculo.Text == "")
            {
                valor = false;
                errorProvider1.SetError(cboTipoVehiculo, "Debe de ingresar agregar el tipo de vehiculo.");
                
            }

            return valor;
        }


       


        public void FuncioConsulta(DataGridViewRow fila) 
        {
            try
            {
                LabelMensaje.Text = "CONSULTA";


                txtCodigoVehiculo.Text = fila.Cells["Codigo"].Value.ToString();
                txtCodigoTipoVehiculo.Text = fila.Cells["CodigoTipoVehiculo"].Value.ToString();
                cboTipoVehiculo.Text = fila.Cells["Tipo_Vehiculo"].Value.ToString();
                txtMatricula.Text = fila.Cells["Matricula"].Value.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtModelo.Text = fila.Cells["Modelo"].Value.ToString();
                txtColor.Text = fila.Cells["Color"].Value.ToString();
                txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                numPrecio.Value = Convert.ToDecimal(fila.Cells["Precio Bs"].Value);
                txtDescipcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();

               
                txtEstado.Visible = true;
                label3.Visible = true;
                btnRegistrar.Visible = false;
                btnCancelar.Text = "Cerrar";

                //btnTipoVehiculo.Visible = false;

                txtMatricula.ReadOnly = true;
                txtMarca.ReadOnly = true;
                txtModelo.ReadOnly = true;
                txtColor.ReadOnly = true;
                txtChasis.ReadOnly = true;
                numPrecio.Enabled = false;
                txtDescipcion.ReadOnly = true;
                cboTipoVehiculo.Enabled = false;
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

                txtCodigoVehiculo.Text = fila.Cells["Codigo"].Value.ToString();
                txtCodigoTipoVehiculo.Text = fila.Cells["CodigoTipoVehiculo"].Value.ToString();
                cboTipoVehiculo.Text = fila.Cells["Tipo_Vehiculo"].Value.ToString();
                txtMatricula.Text = fila.Cells["Matricula"].Value.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtModelo.Text = fila.Cells["Modelo"].Value.ToString();
                txtColor.Text = fila.Cells["Color"].Value.ToString();
                txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                numPrecio.Value = Convert.ToDecimal(fila.Cells["Precio Bs"].Value);
                txtDescipcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();

                txtEstado.Visible = true;
                label3.Visible = true;
                btnRegistrar.Text = "Eliminar";
                btnCancelar.Text = "Cerrar";

                //btnTipoVehiculo.Visible = false;

                txtMatricula.ReadOnly = true;
                txtMarca.ReadOnly = true;
                txtModelo.ReadOnly = true;
                txtColor.ReadOnly = true;
                txtChasis.ReadOnly = true;
                numPrecio.Enabled = false;
                txtDescipcion.ReadOnly = true;
                cboTipoVehiculo.Enabled = false;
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

                txtCodigoVehiculo.Text = fila.Cells["Codigo"].Value.ToString();
                txtCodigoTipoVehiculo.Text = fila.Cells["CodigoTipoVehiculo"].Value.ToString();
                cboTipoVehiculo.Text = fila.Cells["Tipo_Vehiculo"].Value.ToString();
                txtMatricula.Text = fila.Cells["Matricula"].Value.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtModelo.Text = fila.Cells["Modelo"].Value.ToString();
                txtColor.Text = fila.Cells["Color"].Value.ToString();
                txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                numPrecio.Value = Convert.ToDecimal(fila.Cells["Precio Bs"].Value);
                txtDescipcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();


                txtEstado.Visible = true;
                label3.Visible = true;
                btnRegistrar.Text = "Guardar";
                btnCancelar.Text = "Cerrar";

               // btnTipoVehiculo.Visible = false;

                txtMatricula.ReadOnly = true;
                txtMarca.ReadOnly = true;
                txtModelo.ReadOnly = true;
                txtColor.ReadOnly = true;
                txtChasis.ReadOnly = true;
                numPrecio.Enabled = false;
                txtDescipcion.ReadOnly = true;
                cboTipoVehiculo.Enabled = false;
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

                txtCodigoVehiculo.Text = fila.Cells["Codigo"].Value.ToString();
                txtCodigoTipoVehiculo.Text = fila.Cells["CodigoTipoVehiculo"].Value.ToString();
                cboTipoVehiculo.Text = fila.Cells["Tipo_Vehiculo"].Value.ToString();
                txtMatricula.Text = fila.Cells["Matricula"].Value.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtModelo.Text = fila.Cells["Modelo"].Value.ToString();
                txtColor.Text = fila.Cells["Color"].Value.ToString();
                txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                numPrecio.Value = Convert.ToDecimal(fila.Cells["Precio Bs"].Value);
                txtDescipcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();

                txtEstado.Visible = true;
                label3.Visible = true;
                btnRegistrar.Text = "Editar";
                btnCancelar.Text = "Cerrar";


                //Nota: Si tiene un credito vigente no podra editar el precio del vehiculo.
                if (txtEstado.Text == "Credito")
                {
                    numPrecio.Enabled = false;
                }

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
                        resp = NVehiculo.sp_Vehiculo_Registrar(txtCodigoTipoVehiculo.Text, txtMatricula.Text.Trim(), txtMarca.Text.Trim(), txtModelo.Text, txtColor.Text, txtChasis.Text, numPrecio.Value.ToString(), txtDescipcion.Text.Trim());

                        if (resp == "ok")
                        {
                            FrmVehiculo_Buscar obj = FrmVehiculo_Buscar.GetInstancia();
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
                        resp = NVehiculo.sp_Vehiculo_CambiarEstado(txtCodigoVehiculo.Text, CambioEstado());

                        if (resp == "ok")
                        {
                            FrmVehiculo_Buscar obj = FrmVehiculo_Buscar.GetInstancia();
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
                        resp = NVehiculo.sp_Vehiculo_Eliminar(txtCodigoVehiculo.Text);

                        if (resp == "ok")
                        {
                            FrmVehiculo_Buscar obj = FrmVehiculo_Buscar.GetInstancia();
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
                    //if (MessageBox.Show("Esta seguro de editar el registro?\nConfirme la accion.", "AVISO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    //{
                    resp = NVehiculo.sp_Vehiculo_Editar(txtCodigoTipoVehiculo.Text,txtCodigoVehiculo.Text, txtMatricula.Text.Trim(), txtMarca.Text.Trim(), txtModelo.Text, txtColor.Text, txtChasis.Text, numPrecio.Value.ToString(), txtDescipcion.Text.Trim());

                    if (resp == "ok")
                    {
                        FrmVehiculo_Buscar obj = FrmVehiculo_Buscar.GetInstancia();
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
           
            txtMatricula.Focus();
        }

        private void btnTipoVehiculo_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    FrmTipoVehiculo_Buscar obj = FrmTipoVehiculo_Buscar.GetInstancia();
            //    obj.OcultarMenu();
            //    obj.ShowDialog();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
        }

        private void cboTipoVehiculo_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtCodigoTipoVehiculo.Text = cboTipoVehiculo.SelectedValue.ToString();
        }

        private void txtMatricula_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtMarca_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtModelo_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtColor_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtChasis_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtDescipcion_KeyPress(object sender, KeyPressEventArgs e)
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
