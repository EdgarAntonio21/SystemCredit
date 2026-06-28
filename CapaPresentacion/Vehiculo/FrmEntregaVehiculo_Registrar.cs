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
    public partial class FrmEntregaVehiculo_Registrar : Form
    {
        public static FrmEntregaVehiculo_Registrar instancia;
        string resp;
        public static FrmEntregaVehiculo_Registrar GetInstancia()
        {
            if (instancia == null)
                instancia = new FrmEntregaVehiculo_Registrar();
            return instancia;
        }
        public FrmEntregaVehiculo_Registrar()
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

            if (txtNroContrato.Text == "")
            {
                valor = false;
                errorProvider1.SetError(btnBuscarContrato, "Debe de seleccionar un credito.");
            }

            return valor;
        }



        public void cargarDatos(DataGridViewRow fila)
        {
            try
            {
                txtCodigoVehiculo.Text = fila.Cells["CodigoVehiculo"].Value.ToString();
                txtCodigoContrato.Text = fila.Cells["CodigoContrato"].Value.ToString();

                txtNroContrato.Text = fila.Cells["Nro. Credito"].Value.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString() + " " + fila.Cells["Apellido"].Value.ToString();
                txtDireccion.Text = fila.Cells["Direccion"].Value.ToString();
                txtCelular.Text = fila.Cells["Celular"].Value.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                txtColor.Text = fila.Cells["Color"].Value.ToString();
                txtPlaca.Text = fila.Cells["Placa"].Value.ToString();
                txtModelo.Text = fila.Cells["Modelo"].Value.ToString();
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


                txtCodigoVehiculo.Text = fila.Cells["Codigo_Vehiculo"].Value.ToString();
                txtCodigoContrato.Text = fila.Cells["CodigoContrato"].Value.ToString();
                txtCodigoEntrega.Text = fila.Cells["Codigo_Entrega"].Value.ToString();
                txtNroContrato.Text = fila.Cells["Nro. Credito"].Value.ToString();// Es CodigoInterno
                
                txtNombre.Text = fila.Cells["Nombre y Apellido"].Value.ToString();
                txtCelular.Text = fila.Cells["Celular"].Value.ToString();
                txtDireccion.Text = fila.Cells["Direccion"].Value.ToString();


                txtPlaca.Text = fila.Cells["Placa"].Value.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtColor.Text = fila.Cells["Color"].Value.ToString();
                txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                txtModelo.Text = fila.Cells["Modelo"].Value.ToString();

                txtEstado.Text = fila.Cells["Estado"].Value.ToString();// Es el estado de la entrega.

                labelFecha.Text = fila.Cells["Fecha de entrega"].Value.ToString();


                txtEstado.Visible = true;
                label3.Visible = true;
                btnRegistrar.Visible = false;
                btnCancelar.Text = "Cerrar";

                btnBuscarContrato.Visible = false;

                label9.Visible = true;
                labelFecha.Visible = true;

                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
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

                txtCodigoVehiculo.Text = fila.Cells["Codigo_Vehiculo"].Value.ToString();
                txtCodigoContrato.Text = fila.Cells["CodigoContrato"].Value.ToString();
                txtCodigoEntrega.Text = fila.Cells["Codigo_Entrega"].Value.ToString();
                txtNroContrato.Text = fila.Cells["Nro. Credito"].Value.ToString();// Es CodigoInterno

                txtNombre.Text = fila.Cells["Nombre y Apellido"].Value.ToString();
                txtCelular.Text = fila.Cells["Celular"].Value.ToString();
                txtDireccion.Text = fila.Cells["Direccion"].Value.ToString();


                txtPlaca.Text = fila.Cells["Placa"].Value.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtColor.Text = fila.Cells["Color"].Value.ToString();
                txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                txtModelo.Text = fila.Cells["Modelo"].Value.ToString();

                txtEstado.Text = fila.Cells["Estado"].Value.ToString();// Es el estado de la entrega.

                labelFecha.Text = fila.Cells["Fecha de entrega"].Value.ToString();


                txtEstado.Visible = true;
                label3.Visible = true;

                btnRegistrar.Text = "Eliminar";
                btnCancelar.Text = "Cerrar";

                btnBuscarContrato.Visible = false;

                label9.Visible = true;
                labelFecha.Visible = true;

                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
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

                txtCodigoVehiculo.Text = fila.Cells["Codigo_Vehiculo"].Value.ToString();
                txtCodigoContrato.Text = fila.Cells["CodigoContrato"].Value.ToString();
                txtCodigoEntrega.Text = fila.Cells["Codigo_Entrega"].Value.ToString();
                txtNroContrato.Text = fila.Cells["Nro. Credito"].Value.ToString();// Es CodigoInterno

                txtNombre.Text = fila.Cells["Nombre y Apellido"].Value.ToString();
                txtCelular.Text = fila.Cells["Celular"].Value.ToString();
                txtDireccion.Text = fila.Cells["Direccion"].Value.ToString();


                txtPlaca.Text = fila.Cells["Placa"].Value.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtColor.Text = fila.Cells["Color"].Value.ToString();
                txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                txtModelo.Text = fila.Cells["Modelo"].Value.ToString();

                txtEstado.Text = fila.Cells["Estado"].Value.ToString();// Es el estado de la entrega.

                labelFecha.Text = fila.Cells["Fecha de entrega"].Value.ToString();


                txtEstado.Visible = true;
                label3.Visible = true;

                btnRegistrar.Text = "Guardar";
                btnCancelar.Text = "Cerrar";

                btnBuscarContrato.Visible = false;

                label9.Visible = true;
                labelFecha.Visible = true;

                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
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

                txtCodigoVehiculo.Text = fila.Cells["Codigo_Vehiculo"].Value.ToString();
                txtCodigoContrato.Text = fila.Cells["CodigoContrato"].Value.ToString();
                txtCodigoEntrega.Text = fila.Cells["Codigo_Entrega"].Value.ToString();
                txtNroContrato.Text = fila.Cells["Nro. Credito"].Value.ToString();// Es CodigoInterno

                txtNombre.Text = fila.Cells["Nombre y Apellido"].Value.ToString();
                txtCelular.Text = fila.Cells["Celular"].Value.ToString();
                txtDireccion.Text = fila.Cells["Direccion"].Value.ToString();


                txtPlaca.Text = fila.Cells["Placa"].Value.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtColor.Text = fila.Cells["Color"].Value.ToString();
                txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                txtModelo.Text = fila.Cells["Modelo"].Value.ToString();

                txtEstado.Text = fila.Cells["Estado"].Value.ToString();// Es el estado de la entrega.

                labelFecha.Text = fila.Cells["Fecha de entrega"].Value.ToString();


                txtEstado.Visible = true;
                label3.Visible = true;

                btnRegistrar.Text = "Editar";
                btnCancelar.Text = "Cerrar";

                btnBuscarContrato.Visible = false;

                label9.Visible = true;
                labelFecha.Visible = true;

                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtDescripcion.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        string CambioEstado() 
        {
            string valor = "N/A";
            if (txtEstado.Text == "Entregado")
                valor = "Anulado";
            else if (txtEstado.Text == "Anulado")
                valor = "Entregado";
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
                        if (MessageBox.Show("Se registrara la entrega del vehiculo al contrato Nro.:" + txtNroContrato.Text + "\nConfirme la accion.", "AVISO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                        {
                            resp = NEntregaVehiculo.sp_EntregaVehiculo_Registrar(txtCodigoContrato.Text, txtDescripcion.Text);

                            if (resp == "ok")
                            {
                                FrmEntregaVehiculo_Buscar obj = FrmEntregaVehiculo_Buscar.GetInstancia();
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
                }


                else if (btnRegistrar.Text == "Guardar")
                {
                    if (MessageBox.Show("Esta seguro de cambiar el Estado a " + CambioEstado() + "?\nConfirme la accion.", "AVISO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        resp = NEntregaVehiculo.sp_EntregaVehiculo_CambioEstado(txtCodigoEntrega.Text, CambioEstado());

                        if (resp == "ok")
                        {
                            FrmEntregaVehiculo_Buscar obj = FrmEntregaVehiculo_Buscar.GetInstancia();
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
                        resp = NEntregaVehiculo.sp_EntregaVehiculo_Eliminar(txtCodigoEntrega.Text);

                        if (resp == "ok")
                        {
                            FrmEntregaVehiculo_Buscar obj = FrmEntregaVehiculo_Buscar.GetInstancia();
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
                        resp = NEntregaVehiculo.sp_EntregaVehiculo_Editar(txtCodigoEntrega.Text, txtDireccion.Text);

                        if (resp == "ok")
                        {
                            FrmEntregaVehiculo_Buscar obj = FrmEntregaVehiculo_Buscar.GetInstancia();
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
            txtDescripcion.Focus();
        }


     
        private void btnBuscarSolicitud_Click(object sender, EventArgs e)
        {
            try
            {
                FrmCredito_Buscar obj = FrmCredito_Buscar.GetInstancia();
                obj.OcultarMenu();
                obj.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtCodigoInterno_KeyPress(object sender, KeyPressEventArgs e)
        {
           
                e.Handled = true;
           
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
    }
}
