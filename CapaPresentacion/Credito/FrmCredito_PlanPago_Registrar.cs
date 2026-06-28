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
    public partial class FrmCredito_PlanPago_Registrar : Form
    {
        public static FrmCredito_PlanPago_Registrar instancia;
        DataTable dataAux;
        string resp;
        string codigoSolicitud;
        string codigoMoto;
        public static FrmCredito_PlanPago_Registrar GetInstancia()
        {
            if (instancia == null)
                instancia = new FrmCredito_PlanPago_Registrar();
            return instancia;
        }

        public FrmCredito_PlanPago_Registrar()
        {
            InitializeComponent();
        }


        public void FuncioConsulta(DataGridViewRow fila)
        {
            try
            {
                LabelMensaje.Text = "CONSULTA";


                txtCodigoContrato.Text = fila.Cells["CodigoContrato"].Value.ToString();
                txtCodCliente.Text = fila.Cells["CodigoCliente"].Value.ToString();
                txtCodMoto.Text = fila.Cells["CodigoVehiculo"].Value.ToString();
                txtCodigoSolicitud.Text = fila.Cells["CodigoSolicitud"].Value.ToString();

                txtNombre.Text = fila.Cells["Nombre"].Value.ToString() + " " + fila.Cells["Apellido"].Value.ToString();               
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();
                labelFecha.Text = fila.Cells["CreditoFecha_Registro"].Value.ToString();
                txtCelular.Text = fila.Cells["Celular"].Value.ToString();

             
                txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtPlaca.Text = fila.Cells["Placa"].Value.ToString();
                txtmonto.Value = Convert.ToDecimal(fila.Cells["Monto_Total"].Value.ToString());
           

                // Cargando valores al detalleGarante. //
                dataGarante.DataSource = NSolicitud_Credito.sp_Solicitud_Credito_DetalleGaranteListar(txtCodigoSolicitud.Text);

                // Cargando valores al detalleGarante. //
                dataPlanPago.DataSource = NContrato.sp_Credito_CargarDetalle(txtCodigoContrato.Text);


                txtNroContrato.Text = fila.Cells["Nro. Credito"].Value.ToString();
                txtCuotaInicial.Text = fila.Cells["Cuota_Inicial"].Value.ToString();
                txtSaldo.Text = fila.Cells["Saldo"].Value.ToString();
                cboPeriodo.Text = fila.Cells["Forma_Pago"].Value.ToString();
                numcantmeses.Value = Convert.ToDecimal(fila.Cells["Cantidad_Cuotas"].Value.ToString());
                DateFechInicio.Text = fila.Cells["Fecha de inicio"].Value.ToString();

                txtEstado.Visible = true;
                labelEstado.Visible = true;

                btnRegistrar.Visible = false;
                btnCancelar.Text = "Cerrar";


                labelFechaTexto.Visible = true;
                labelFecha.Visible = true;

                dataGarante.Enabled = false;
                btnBuscarSolicitud.Visible = false;
                btnGenerarPlan.Visible = false;
                btnBorrar.Visible = false;

                txtNroContrato.ReadOnly = true;
                
                cboPeriodo.Enabled = false;
                txtCuotaInicial.ReadOnly = true;
                numcantmeses.Enabled = false;
                DateFechInicio.Enabled = false;


                btnImprimir.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void FuncioAnular(DataGridViewRow fila)
        {
            try
            {
                LabelMensaje.Text = "ANULAR";

                txtCodigoContrato.Text = fila.Cells["CodigoContrato"].Value.ToString();
                txtCodCliente.Text = fila.Cells["CodigoCliente"].Value.ToString();
                txtCodMoto.Text = fila.Cells["CodigoVehiculo"].Value.ToString();
                txtCodigoSolicitud.Text = fila.Cells["CodigoSolicitud"].Value.ToString();

                txtNombre.Text = fila.Cells["Nombre"].Value.ToString() + " " + fila.Cells["Apellido"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();
                labelFecha.Text = fila.Cells["CreditoFecha_Registro"].Value.ToString();
                txtCelular.Text = fila.Cells["Celular"].Value.ToString();


                txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtPlaca.Text = fila.Cells["Placa"].Value.ToString();
                txtmonto.Value = Convert.ToDecimal(fila.Cells["Monto_Total"].Value.ToString());
 

                // Cargando valores al detalleGarante. //
                dataGarante.DataSource = NSolicitud_Credito.sp_Solicitud_Credito_DetalleGaranteListar(txtCodigoSolicitud.Text);

                // Cargando valores al detalleGarante. //
                dataPlanPago.DataSource = NContrato.sp_Credito_CargarDetalle(txtCodigoContrato.Text);


                txtNroContrato.Text = fila.Cells["Nro. Credito"].Value.ToString();
                txtCuotaInicial.Text = fila.Cells["Cuota_Inicial"].Value.ToString();
                txtSaldo.Text = fila.Cells["Saldo"].Value.ToString();
                cboPeriodo.Text = fila.Cells["Forma_Pago"].Value.ToString();
                numcantmeses.Value = Convert.ToDecimal(fila.Cells["Cantidad_Cuotas"].Value.ToString());
                DateFechInicio.Text = fila.Cells["Fecha de inicio"].Value.ToString();

                txtEstado.Visible = true;
                labelEstado.Visible = true;

                btnRegistrar.Text = "Anular";
                btnCancelar.Text = "Cerrar";


                labelFechaTexto.Visible = true;
                labelFecha.Visible = true;

                dataGarante.Enabled = false;
                btnBuscarSolicitud.Visible = false;
                btnGenerarPlan.Visible = false;
                btnBorrar.Visible = false;

                txtNroContrato.ReadOnly = true;

                cboPeriodo.Enabled = false;
                txtCuotaInicial.ReadOnly = true;
                numcantmeses.Enabled = false;
                DateFechInicio.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void FuncioEliminar(DataGridViewRow fila)
        {
            try
            {
                LabelMensaje.Text = "ELIMINAR";

                txtCodigoContrato.Text = fila.Cells["CodigoContrato"].Value.ToString();
                txtCodCliente.Text = fila.Cells["CodigoCliente"].Value.ToString();
                txtCodMoto.Text = fila.Cells["CodigoVehiculo"].Value.ToString();
                txtCodigoSolicitud.Text = fila.Cells["CodigoSolicitud"].Value.ToString();

                txtNombre.Text = fila.Cells["Nombre"].Value.ToString() + " " + fila.Cells["Apellido"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();
                labelFecha.Text = fila.Cells["CreditoFecha_Registro"].Value.ToString();
                txtCelular.Text = fila.Cells["Celular"].Value.ToString();


                txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtPlaca.Text = fila.Cells["Placa"].Value.ToString();
                txtmonto.Value = Convert.ToDecimal(fila.Cells["Monto_Total"].Value.ToString());

                // Cargando valores al detalleGarante. //
                dataGarante.DataSource = NSolicitud_Credito.sp_Solicitud_Credito_DetalleGaranteListar(txtCodigoSolicitud.Text);

                // Cargando valores al detalleGarante. //
                dataPlanPago.DataSource = NContrato.sp_Credito_CargarDetalle(txtCodigoContrato.Text);


                txtNroContrato.Text = fila.Cells["Nro. Credito"].Value.ToString();
                txtCuotaInicial.Text = fila.Cells["Cuota_Inicial"].Value.ToString();
                txtSaldo.Text = fila.Cells["Saldo"].Value.ToString();
                cboPeriodo.Text = fila.Cells["Forma_Pago"].Value.ToString();
                numcantmeses.Value = Convert.ToDecimal(fila.Cells["Cantidad_Cuotas"].Value.ToString());
                DateFechInicio.Text = fila.Cells["Fecha de inicio"].Value.ToString();

                txtEstado.Visible = true;
                labelEstado.Visible = true;

                btnRegistrar.Text = "Eliminar";
                btnCancelar.Text = "Cerrar";


                labelFechaTexto.Visible = true;
                labelFecha.Visible = true;

                dataGarante.Enabled = false;
                btnBuscarSolicitud.Visible = false;
                btnGenerarPlan.Visible = false;
                btnBorrar.Visible = false;

                txtNroContrato.ReadOnly = true;

                cboPeriodo.Enabled = false;
                txtCuotaInicial.ReadOnly = true;
                numcantmeses.Enabled = false;
                DateFechInicio.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }




        //Metodo que obtiene los datos del una solicitud aprobada.
        public void CargarSolicitud(DataGridViewRow fila)
        {
            try
            {
                try
                {
                    LabelMensaje.Text = "Consulta Solicitud";

                    txtCodCliente.Text = fila.Cells["CodigoCliente"].Value.ToString();
                    txtCodMoto.Text = fila.Cells["CodigoVehiculo"].Value.ToString();
                    txtCodigoSolicitud.Text = fila.Cells["Codigo"].Value.ToString();

                    txtNombre.Text = fila.Cells["Nombres"].Value.ToString() + " " + fila.Cells["Apellidos"].Value.ToString();
                    //txtEstado.Text = fila.Cells["Estado"].Value.ToString();
                    labelFecha.Text = fila.Cells["FechaSolicitud"].Value.ToString();
                    txtCelular.Text = fila.Cells["Celular"].Value.ToString();
                    
                    txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                   // txtColor.Text = fila.Cells["Color"].Value.ToString();
                    txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                    txtPlaca.Text = fila.Cells["Placa"].Value.ToString();
                    txtmonto.Value = Convert.ToDecimal(fila.Cells["Precio"].Value.ToString());
                    

                    // Cargando valores al detalleGarante. //
                    dataGarante.DataSource = NSolicitud_Credito.sp_Solicitud_Credito_DetalleGaranteListar(txtCodigoSolicitud.Text);


                    
                    labelFechaTexto.Visible = true;
                    labelFecha.Visible = true;

                    dataGarante.Enabled = false;

                    btnGenerarPlan.Enabled = true;
                    btnBorrar.Enabled = true;

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FrmCredito_PlanPago_Load(object sender, EventArgs e)
        {
            try
            {
                dataGarante.ClearSelection();
                dataPlanPago.ClearSelection();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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

        public void cargarDatos(string codigoSolicitud, string codigoMoto,decimal montoTotal) 
        {
            try
            {
                this.codigoMoto = codigoMoto;
                this.codigoSolicitud = codigoSolicitud;
                txtmonto.Value = montoTotal;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        bool validarDatos()
        {
            bool valor = true;

           
            if (dataPlanPago.Rows.Count<=0)
            {
                valor = false;
                errorProvider1.SetError(btnGenerarPlan, "Debe de generar el detalle del Plan de pago.");
                return valor;
            }


            if (txtCodigoSolicitud.Text== "")
            {
                valor = false;
                errorProvider1.SetError(btnBuscarSolicitud, "Debe de seleccinar la solicitud.");
                return valor;
            }


            if (cboPeriodo.Text == "")
            {
                valor = false;
                errorProvider1.SetError(cboPeriodo, "Ingrese el periodo del plan de pago.");
                return valor;
            }

            valor = validar_NroContrato(txtNroContrato.Text);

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
                        resp = NContrato.sp_Credito_Registrar(txtCodigoSolicitud.Text,  Program.CodigoUsuario, txtNroContrato.Text, txtmonto.Value.ToString(), txtCuotaInicial.Value.ToString(), txtSaldo.Value.ToString(), cboPeriodo.Text, numcantmeses.Value.ToString(), DateFechInicio.Value, dataPlanPago);

                        if (resp == "ok")
                        {
                            FrmCredito_Buscar obj = FrmCredito_Buscar.GetInstancia();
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
                    if (sp_Credito_Validar_Referencias(txtCodigoContrato.Text))//Le pasamos en codigoContrato. Valida la entrega, cuotasVigentes y cutas atrasadas.
                    {
                        if (MessageBox.Show("Esta seguro de anular el credito?\nConfirme la accion.", "AVISO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                        {
                            resp = NContrato.sp_Credito_Anular(txtCodigoContrato.Text);

                            if (resp == "ok")
                            {
                                FrmCredito_Buscar obj = FrmCredito_Buscar.GetInstancia();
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
                    if (MessageBox.Show("Esta seguro de eliminar el credito?\nConfirme la accion.", "AVISO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        resp = NContrato.sp_Credito_Eliminar(txtCodigoContrato.Text, txtCodigoSolicitud.Text, txtCodMoto.Text, txtCodCliente.Text );

                        if (resp == "ok")
                        {
                            FrmCredito_Buscar obj = FrmCredito_Buscar.GetInstancia();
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


        bool sp_Credito_Validar_Referencias(string codigoContrato) 
        {
            bool valor = true;
            try
            {
                // NOTA:: Validamos que no tenga una Entrega de motorizado registrado.
                dataAux = NContrato.sp_Credito_ValidarEntregaMotorizado(codigoContrato);
                if (dataAux.Rows.Count > 0) //Si es mayor a 0 tiene registro de entrega de vehiculo.
                {
                    valor = false;
                    this.Alert("El credito tiene una entrega de vehiculo registrado.\nNo se puede anular el contrato.", frmAlert.alertTypeEnum.Info);
                }

                // NOTA:: Validamos que no tenga cobros de cutoas.
                dataAux = NContrato.sp_Credito_ValidarPagosCuota_Vigente(codigoContrato);
                if (dataAux.Rows.Count > 0) //Si es mayor a 0 tiene registro de cobros de cuotas
                {
                    valor = false;

                    this.Alert("El credito tiene cobros de cuotas registrado.\nNo se puede anular el contrato.", frmAlert.alertTypeEnum.Info);
                    //return valor;
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return valor;
        }


        private void txtCuotaInicial_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                txtSaldo.Value = txtmonto.Value - txtCuotaInicial.Value;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void txtCuotaInicial_KeyPress(object sender, KeyPressEventArgs e)
        {
           
        }

        private void txtCuotaInicial_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                txtSaldo.Value = txtmonto.Value - txtCuotaInicial.Value;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void CboPeriodo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPeriodo.Text == "Semanal")
            {
                labelPeriodo.Text = "Semanas";
                numcantmeses.Text = "40";

            }
            if (cboPeriodo.Text == "Quincenal")
            {
                labelPeriodo.Text = "Quincenas";
                numcantmeses.Text = "20";
            }


            if (cboPeriodo.Text == "Mensual")
            {
                labelPeriodo.Text = "Meses";
                numcantmeses.Text = "10";
            }
        }

        bool Validar()
        {
            bool valor = true;

            if (txtCodigoSolicitud.Text=="" )
            {
                valor = false;
                errorProvider1.SetError(btnBuscarSolicitud, "Debe de seleccinar una solicitud aprobada.");
                return valor;
            }

            if (cboPeriodo.Text == "")
            {
                valor = false;
                this.Alert("Ingrese el Periodo del Plan de Pago.", frmAlert.alertTypeEnum.Info);
                return valor;
            }


          


            //if (txtCodigoPlanPago.Text != "")
            //{

            //    if (sp_PlanPagoValidarCodigoPlan(txtCodigoPlanPago.Text, cboCategoria.Text))
            //    {
            //        errorMensaje.SetError(txtCodigoPlanPago, "El Numero de contrato: " + txtCodigoPlanPago.Text + "\nSe esta Pagando o esta Decomisado");
            //        valor = false;
            //    }
            //}
            //else
            //{
            //    errorMensaje.SetError(txtCodigoPlanPago, "Deve de ingresar el Codigo de Plan de Pago.");
            //    valor = false;
            //}

            return valor;
        }
        private void btnGenerarPlan_Click(object sender, EventArgs e)
        {
            try
            {
                if (Validar())
                {
                    procesarCalcularPlanPago();

                    btnRegistrar.Enabled = true;
                    btnCancelar.Enabled = true;
                    btnGenerarPlan.Enabled = false;

                    errorProvider1.Clear();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        public void procesarCalcularPlanPago()
        {
            try
            {
              
                    int cantMeses = Convert.ToInt32(numcantmeses.Value);
                    dataPlanPago.RowCount = cantMeses;

                    double montoprestado, totalaDevolver, interesTotal, saldo;
                    int tasainteres = Convert.ToInt32(0); // El interes sera siempre de 0.
                    montoprestado = Convert.ToDouble(txtSaldo.Value);

                    interesTotal = Math.Round(((montoprestado * tasainteres) / 100) * cantMeses, 2);//redondear a 2 decimales
                    totalaDevolver = Math.Round(montoprestado + interesTotal, 2);//sobre este total de monto es lo que vamos a realizar el plan de pagos
                    saldo = totalaDevolver;
                    double cuotacapital, cuotainteres;
                    cuotacapital = Math.Round(montoprestado / cantMeses, 2);
                    cuotainteres = Math.Round(interesTotal / cantMeses, 2);
                    DateTime proximafecha = ValidarFecha(DateFechInicio.Value);////dtfecha.Value;


                    for (int i = 0; i < cantMeses; i++)
                    {
                        saldo -= cuotacapital + cuotainteres;

                        if (saldo >= 0)
                        {

                            if (i == cantMeses - 1)
                            {
                                if (saldo > 0.00)
                                {
                                    cuotainteres = Math.Round(cuotainteres + saldo, 2);
                                    saldo = 0.00;
                                }
                            }

                        }
                        else
                        {
                            cuotainteres = Math.Round(cuotainteres + Math.Abs(saldo), 2);
                            saldo = 0.00;
                        }
                        proximafecha = ValidarFecha(proximafecha);
                        saldo = Math.Round(saldo, 2);
                        dataPlanPago["nro", i].Value = (i + 1).ToString();
                        dataPlanPago["DataFecha", i].Value = proximafecha.ToString("dd/MM/yyyy");// Formato de solo fecha.;
                       // dataPlanPago["totalPrestramo", i].Value = montoprestado.ToString();
                        dataPlanPago["DataCuota", i].Value = cuotacapital.ToString();
                        dataPlanPago["DataInteresPorcentaje", i].Value = tasainteres.ToString();
                        //dataPlanPago["dataInteresBolvianos", i].Value = numInteresBolivianos.Text;
                        dataPlanPago["DataInteresBolivianos", i].Value = cuotainteres.ToString();
                        dataPlanPago["DataCuotaTotal", i].Value = (cuotacapital + cuotainteres).ToString();
                        dataPlanPago["DataBalance", i].Value = saldo.ToString();
                        dataPlanPago["DataEstado", i].Value = "Pendiente";

                    if (cboPeriodo.Text == "Diario")
                            proximafecha = proximafecha.AddDays(1);
                        else if (cboPeriodo.Text == "Semanal")
                            proximafecha = proximafecha.AddDays(7);//dtfecha.Value.AddDays(i + 7);
                        else if (cboPeriodo.Text == "Quincenal")
                            proximafecha = proximafecha.AddDays(15);//dtfecha.Value.AddDays(i + 15);
                        else if (cboPeriodo.Text == "Mensual")
                            proximafecha = DateFechInicio.Value.AddMonths(i + 1);
                    }             
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        DateTime ValidarFecha(DateTime fechaExaminar)
        {
            DateTime fecha = fechaExaminar;
            try
            {
                //Valida que no se cuente los dias Domingos.//
                int diaSemana = (int)fechaExaminar.DayOfWeek;// 0: Domingo.
                if (diaSemana == 0)//Es domingo
                {
                    fecha = fecha.AddDays(1);//se adiciona un dia para que se un dia Lunes.
                    //fechaExaminar = fechaExaminar.AddDays(1);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return fecha;
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            dataPlanPago.Rows.Clear();
            btnGenerarPlan.Enabled = true;
            btnRegistrar.Enabled = false;
            btnCancelar.Enabled = false;
            DateFechInicio.Value = DateTime.Now;
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }


    


        public void cargarMoto(DataGridViewRow fila)
        {
            //try
            //{
            //    txtCodMoto.Text = fila.Cells["Codigo"].Value.ToString();
            //    this.codigoMoto = fila.Cells["Codigo"].Value.ToString();

            //    txtMarca.Text = fila.Cells["Marca"].Value.ToString();
            //    txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
            //    txtColor.Text = fila.Cells["Color"].Value.ToString();
            //    txtplaca.Text = fila.Cells["Matricula"].Value.ToString();
            //    txtmonto.Value = Convert.ToDecimal(fila.Cells["Precio_Bs"].Value.ToString());//Precio de la moto.
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
        }



      
       
        private void txtCodigoInterno_KeyPress(object sender, KeyPressEventArgs e)
        {
          //  e.Handled = true;   
        }

        private void btnBuscarSolicitud_Click_1(object sender, EventArgs e)
        {
            try
            {
                FrmAprobados_Buscar obj = FrmAprobados_Buscar.GetInstancia();
                obj.OcultarMenu();
                ///obj.DataListar("", "Codigo", "Aprobados");
                obj.ShowDialog();
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        bool validar_NroContrato(string codigo)
        {
            bool valor = true;

            try
            {
                if (txtNroContrato.Text == "")
                {
                    valor = false;
                    errorProvider1.SetError(txtNroContrato, "Deve de ingresar el Nro. de credito.");
                }
                else
                {
                    string resp = NContrato.sp_Credito_Validar_NroContrato(codigo);

                    if (resp == "siExiste")//En la BD si existe un registro con el codigo enviado.
                    {
                        valor = false;
                        errorProvider1.SetError(txtNroContrato, "El codigo pertenece a un registro en la BD.");
                    }
                    else
                    {
                        errorProvider1.Clear();
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return valor;
        }

        private void txtNroContrato_Leave(object sender, EventArgs e)
        {
            validar_NroContrato(txtNroContrato.Text);
        }

        private void txtmonto_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                txtSaldo.Value = txtmonto.Value - txtCuotaInicial.Value;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            try
            {
               
                Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                obj1.Reporte_Contrato_Detalle("Codigo", txtCodigoContrato.Text, "Todos");
                obj1.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


   
    }
}
