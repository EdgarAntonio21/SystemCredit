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
    public partial class FrmCobroMora_Vencido_Registrar : Form
    {
        public static FrmCobroMora_Vencido_Registrar instancia;
        DataTable dataAux;
        DataGridViewRow registro;//Objeto que guardara los datos para enviar al formulario PlanPago.
        string resp;
        string codigoSolicitud;
        string codigoMoto;
        public static FrmCobroMora_Vencido_Registrar GetInstancia()
        {
            if (instancia == null)
                instancia = new FrmCobroMora_Vencido_Registrar();
            return instancia;
        }

        public FrmCobroMora_Vencido_Registrar()
        {
            InitializeComponent();
        }


        public void FuncioConsulta(DataGridViewRow fila)
        {
            try
            {
                LabelMensaje.Text = "CONSULTAR";

                txtCodigoCobroCuota.Text = fila.Cells["CodigoCobroCuota"].Value.ToString();//Codigo del cobro que se realizo.
                txtCodigoContrato.Text = fila.Cells["CodigoContrato"].Value.ToString();
                txtCodigoSolicitud.Text = fila.Cells["CodigoSolicitud"].Value.ToString();
                txtCodMoto.Text = fila.Cells["CodigoVehiculo"].Value.ToString();
                txtCodigoCliente.Text = fila.Cells["CodigoCliente"].Value.ToString();

                this.codigoSolicitud = fila.Cells["CodigoSolicitud"].Value.ToString();
                this.codigoMoto = fila.Cells["CodigoVehiculo"].Value.ToString();

                txtNumeroContrato.Text = fila.Cells["Nro. Credito"].Value.ToString();

                labelFecha.Text = fila.Cells["Fecha de Pago"].Value.ToString();
                labelFecha.Visible = true;
                label8.Visible = true;

                txtNombre.Text = fila.Cells["Cliente_Nombre"].Value.ToString();
                txtApellido.Text = fila.Cells["Cliente_Apellido"].Value.ToString();
                txtCelular.Text = fila.Cells["CI"].Value.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                txtColor.Text = fila.Cells["Color"].Value.ToString();
                txtplaca.Text = fila.Cells["Placa"].Value.ToString();
                txtCiPagar.Text = fila.Cells["Nro Documento"].Value.ToString();
                txtNombrePagar.Text = fila.Cells["Nombre"].Value.ToString();
                txtApellidoPagar.Text = fila.Cells["Apellido"].Value.ToString();

                txtEstado.Text = fila.Cells["Estado"].Value.ToString();// Cobro estado.
                txtEstado.Visible = true;
                label26.Visible = true;


                btnAgregar.Enabled = false;
                btnRemover.Enabled = false;
                btnBuscarSolicitud.Visible = false;
            
                btnRegistrar.Visible = false;
                btnCancelar.Text = "Cerrar";

                dataPlanPago.DataSource = NCobroMora.sp_CobroMora_Detalle_Listar(txtCodigoCobroCuota.Text);
                dataPlanPago.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void FuncionAnular(DataGridViewRow fila)
        {
            try
            {
                LabelMensaje.Text = "ANULAR";

                txtCodigoCobroCuota.Text = fila.Cells["CodigoCobroCuota"].Value.ToString();//Codigo del cobro que se realizo.
                txtCodigoContrato.Text = fila.Cells["CodigoContrato"].Value.ToString();
                txtCodigoSolicitud.Text = fila.Cells["CodigoSolicitud"].Value.ToString();
                txtCodMoto.Text = fila.Cells["CodigoVehiculo"].Value.ToString();
                txtCodigoCliente.Text = fila.Cells["CodigoCliente"].Value.ToString();

                this.codigoSolicitud = fila.Cells["CodigoSolicitud"].Value.ToString();
                this.codigoMoto = fila.Cells["CodigoVehiculo"].Value.ToString();

                txtNumeroContrato.Text = fila.Cells["Nro. Credito"].Value.ToString();

                labelFecha.Text = fila.Cells["Fecha de Pago"].Value.ToString();
                labelFecha.Visible = true;
                label8.Visible = true;

                txtNombre.Text = fila.Cells["Cliente_Nombre"].Value.ToString();
                txtApellido.Text = fila.Cells["Cliente_Apellido"].Value.ToString();
                txtCelular.Text = fila.Cells["CI"].Value.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                txtColor.Text = fila.Cells["Color"].Value.ToString();
                txtplaca.Text = fila.Cells["Placa"].Value.ToString();
                txtCiPagar.Text = fila.Cells["Nro Documento"].Value.ToString();
                txtNombrePagar.Text = fila.Cells["Nombre"].Value.ToString();
                txtApellidoPagar.Text = fila.Cells["Apellido"].Value.ToString();

                txtEstado.Text = fila.Cells["Estado"].Value.ToString();// Cobro estado.
                txtEstado.Visible = true;
                label26.Visible = true;


                btnAgregar.Enabled = false;
                btnRemover.Enabled = false;
                btnBuscarSolicitud.Visible = false;

                btnRegistrar.Text = "Anular";
                btnCancelar.Text = "Cerrar";

                dataPlanPago.DataSource = NCobroMora.sp_CobroMora_Detalle_Listar(txtCodigoCobroCuota.Text);
                dataPlanPago.ClearSelection();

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

                txtCodigoCobroCuota.Text = fila.Cells["CodigoCobroCuota"].Value.ToString();//Codigo del cobro que se realizo.
                txtCodigoContrato.Text = fila.Cells["CodigoContrato"].Value.ToString();
                txtCodigoSolicitud.Text = fila.Cells["CodigoSolicitud"].Value.ToString();
                txtCodMoto.Text = fila.Cells["CodigoVehiculo"].Value.ToString();
                txtCodigoCliente.Text = fila.Cells["CodigoCliente"].Value.ToString();

                this.codigoSolicitud = fila.Cells["CodigoSolicitud"].Value.ToString();
                this.codigoMoto = fila.Cells["CodigoVehiculo"].Value.ToString();

                txtNumeroContrato.Text = fila.Cells["Nro. Credito"].Value.ToString();

                labelFecha.Text = fila.Cells["Fecha de Pago"].Value.ToString();
                labelFecha.Visible = true;
                label8.Visible = true;

                txtNombre.Text = fila.Cells["Cliente_Nombre"].Value.ToString();
                txtApellido.Text = fila.Cells["Cliente_Apellido"].Value.ToString();
                txtCelular.Text = fila.Cells["CI"].Value.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                txtColor.Text = fila.Cells["Color"].Value.ToString();
                txtplaca.Text = fila.Cells["Placa"].Value.ToString();
                txtCiPagar.Text = fila.Cells["Nro Documento"].Value.ToString();
                txtNombrePagar.Text = fila.Cells["Nombre"].Value.ToString();
                txtApellidoPagar.Text = fila.Cells["Apellido"].Value.ToString();

                txtEstado.Text = fila.Cells["Estado"].Value.ToString();// Cobro estado.
                txtEstado.Visible = true;
                label26.Visible = true;


                btnAgregar.Enabled = false;
                btnRemover.Enabled = false;
                btnBuscarSolicitud.Visible = false;

                btnRegistrar.Text = "Eliminar";
                btnCancelar.Text = "Cerrar";

                dataPlanPago.DataSource = NCobroMora.sp_CobroMora_Detalle_Listar(txtCodigoCobroCuota.Text);
                dataPlanPago.ClearSelection();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        //Metodo que carga los datos del formulario FrmCredito_Buscar.
        public void cargarContrato(DataGridViewRow fila)
        {
            try
            {
                txtCodigoContrato.Text = fila.Cells["CodigoContrato"].Value.ToString();//CodigoContrato

                txtNumeroContrato.Text = fila.Cells["Nro. Credito"].Value.ToString();// CodigoInterno

                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtApellido.Text = fila.Cells["Apellido"].Value.ToString();
                txtCelular.Text = fila.Cells["CI"].Value.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                txtplaca.Text = fila.Cells["Placa"].Value.ToString();
                txtColor.Text = fila.Cells["Color"].Value.ToString();

                txtNombrePagar.Text = fila.Cells["Nombre"].Value.ToString();
                txtApellidoPagar.Text = fila.Cells["Apellido"].Value.ToString();
                txtCiPagar.Text = fila.Cells["CI"].Value.ToString();

                //Guardamos los datos para pasarlo al FrmCobro_PlanPago.
                this.registro = fila;

                btnAgregar.Enabled = true;
                btnRemover.Enabled = true;

                txtCiPagar.ReadOnly = false;
                txtNombrePagar.ReadOnly = false;
                txtApellidoPagar.ReadOnly = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        //Metodo que carga los datos del cobro en la Grilla.
        public void cargarDetalle(DataGridViewRow fila)
        {
            try
            {
                decimal subTotal = (Convert.ToDecimal(fila.Cells["DataPagoMora"].Value) + (Convert.ToDecimal(fila.Cells["DataCuota"].Value)));

                dataPlanPago.Rows.Add(
                    fila.Cells["Codigo"].Value.ToString(),//CodigoDetalle.
                    fila.Cells["Nro"].Value.ToString(),
                    fila.Cells["DataFecha"].Value.ToString(),
                    fila.Cells["DataCuota"].Value.ToString(),
                    fila.Cells["DataEstado"].Value.ToString(),
                    fila.Cells["DataDiasMora"].Value.ToString(),
                    fila.Cells["DataPagoMora"].Value.ToString(),
                    subTotal);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        public bool validarRegistro(string Numero_Cuota)
        {
            bool valor = false;
            foreach (DataGridViewRow item in dataPlanPago.Rows)
            {
                if (item.Cells["Nro"].Value.ToString() == Numero_Cuota)
                {
                    valor = true;
                    break;
                }
            }
            return valor;
        }


        private void FrmCredito_PlanPago_Load(object sender, EventArgs e)
        {
            btnBuscarSolicitud.Focus();
        }

        private void FrmCredito_PlanPago_FormClosed(object sender, FormClosedEventArgs e)
        {
            instancia = null;
        }
        public void Alert(string msg, frmAlert.alertTypeEnum type)
        {
            frmAlert f = new frmAlert();
            f.setAlert(msg, type);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

     


        bool validarDatos()
        {
            bool valor = true;

            if (dataPlanPago.Rows.Count<=0)
            {
                valor = false;
                errorProvider1.SetError(btnAgregar, "Debe ingresar las cuotas a cobrar.");
                return valor;
            }



            if (txtCodigoContrato.Text == "")
            {
                valor = false;
                errorProvider1.SetError(btnBuscarSolicitud, "Debe seleccionar el credito");
                return valor;
            }


            return valor;
        }


        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnRegistrar.Text == "Registrar")
                {
                    if (validarDatos())
                    {

                        FrmCobroMora_Registrar obj = FrmCobroMora_Registrar.GetInstancia();
                        obj.CargarDatos(txtCodigoContrato.Text, txtCiPagar.Text, txtNombrePagar.Text, txtApellidoPagar.Text, txtTotal.Text, dataPlanPago);
                        obj.ShowDialog();                                              
                    }
                }


                else if (btnRegistrar.Text == "Anular")
                {
                    
                        if (MessageBox.Show("Esta seguro de anular el cobro realizado?\nConfirme la accion.", "AVISO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                        {
                            resp = NCobroCuotaVigente.sp_CobroCuotaVigente_Anular(txtCodigoCobroCuota.Text, dataPlanPago);

                            if (resp == "ok")
                            {
                                FrmCobroMora_Buscar obj = FrmCobroMora_Buscar.GetInstancia();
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
                    if (MessageBox.Show("Esta seguro de eliminar el cobro?\nConfirme la accion.", "AVISO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        resp = NCobroCuotaVigente.sp_CobroCuotaVigente_Anular_Eliminar(txtCodigoCobroCuota.Text);

                        if (resp == "ok")
                        {
                            FrmCobroMora_Buscar obj = FrmCobroMora_Buscar.GetInstancia();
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
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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

        private void btnBuscarMoto_Click(object sender, EventArgs e)
        {
            try
            {
                FrmVehiculo_Buscar obj1 = FrmVehiculo_Buscar.GetInstancia();
                obj1.OcultarMenu();
                obj1.ShowDialog();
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

        private void dataPlanPago_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            try
            {
                decimal suma = 0;
                foreach (DataGridViewRow item in dataPlanPago.Rows)
                {
                    suma += Convert.ToDecimal(item.Cells["DataSubTotal"].Value);
                }
                txtTotal.Text = suma.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataPlanPago_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            try
            {
                decimal suma = 0;
                foreach (DataGridViewRow item in dataPlanPago.Rows)
                {
                    suma += Convert.ToDecimal(item.Cells["DataSubTotal"].Value);
                }
                txtTotal.Text = suma.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                FrmCobroMora_PlanPago obj2 = FrmCobroMora_PlanPago.GetInstancia();
                obj2.CargarPlanPago(this.registro);
                obj2.ShowDialog();          
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataPlanPago.Rows.Count > 0)
                {
                    dataPlanPago.Rows.RemoveAt(0);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
