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
    public partial class FrmCredito_Buscar : Form
    {
        public static FrmCredito_Buscar instancia;
        DataTable dataAux;
        public static FrmCredito_Buscar GetInstancia() 
        {
            if (instancia == null)
                instancia = new FrmCredito_Buscar();
            return instancia;
        }
        public FrmCredito_Buscar()
        {
            InitializeComponent();
        }
        public void Alert(string msg, frmAlert.alertTypeEnum type)
        {
            frmAlert f = new frmAlert();
            f.setAlert(msg, type);
        }
        private void FrmRequisitos_Buscar_FormClosed(object sender, FormClosedEventArgs e)
        {
            instancia = null;
        }

      


        public void OcultarMenu()
        {
            menuStrip1.Visible = false;
        }
        public void DataListar(string texto, string campo, string estado)
        {
            try
            {
                databuscar.DataSource = NContrato.sp_Credito_Listar(texto, campo, estado);
                if (databuscar.DataSource != null)
                {

                    databuscar.Columns["CodigoContrato"].Visible = false;
                    databuscar.Columns["CodigoSolicitud"].Visible = false;
                    databuscar.Columns["CodigoVehiculo"].Visible = false;
                    databuscar.Columns["ContratoCodigoUsuario"].Visible = false;
                    databuscar.Columns["CodigoCliente"].Visible = false;
                    databuscar.Columns["Direccion"].Visible = false;
                    databuscar.Columns["CreditoFecha_Registro"].Visible = false;

                  
                    databuscar.Columns["Monto_Total"].Visible = false;
                    databuscar.Columns["Cuota_Inicial"].Visible = false;
                    databuscar.Columns["Saldo"].Visible = false;
                    databuscar.Columns["Cantidad_Cuotas"].Visible = false;
       
                    databuscar.Columns["Marca"].Visible = false;
                    databuscar.Columns["Color"].Visible = false;
                    databuscar.Columns["Placa"].Visible = false;
                    databuscar.Columns["Chasis"].Visible = false;
                    databuscar.Columns["Modelo"].Visible = false;
                    databuscar.Columns["Precio"].Visible = false;     

                    labelRegistros.Text = "Numero de registros: " + databuscar.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FrmRequisitos_Buscar_Load(object sender, EventArgs e)
        {
            DataListar("", "Codigo", "Todos");
            cbCampo.Text = "Nro. Credito";
            cbEstado.Text = "Todos";
        }



        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmCredito_PlanPago_Registrar obj5 = FrmCredito_PlanPago_Registrar.GetInstancia();
                obj5.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            
        }

        private void consultarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (databuscar.CurrentRow != null)
                {
                    FrmCredito_PlanPago_Registrar obj8 = FrmCredito_PlanPago_Registrar.GetInstancia();
                    obj8.FuncioConsulta(databuscar.CurrentRow);
                    obj8.ShowDialog();
                }
                else
                {
                    this.Alert("Debe de seleccionar un registro.", frmAlert.alertTypeEnum.Info);
                }
            }
            catch (Exception ex)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }

        }

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (databuscar.CurrentRow != null)
                {
                    if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Anulado")
                    {
                        FrmCredito_PlanPago_Registrar obj8 = FrmCredito_PlanPago_Registrar.GetInstancia();
                        obj8.FuncioEliminar(databuscar.CurrentRow);
                        obj8.ShowDialog();
                    }
                    else 
                    {
                        this.Alert("Para eliminar un registro\ndebe de anularlo", frmAlert.alertTypeEnum.Info);
                       
                    }
                }
                else
                {
                    this.Alert("Debe de seleccionar un registro.", frmAlert.alertTypeEnum.Info);
                }
            }
            catch (Exception ex)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }
        }

        private void cambioDeEstadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (databuscar.CurrentRow != null)
                {
                    if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Habilitado")
                    {
                        FrmCredito_PlanPago_Registrar obj8 = FrmCredito_PlanPago_Registrar.GetInstancia();
                        obj8.FuncioAnular(databuscar.CurrentRow);
                        obj8.ShowDialog();
                    }
                    else
                    {
                        this.Alert("El registro seleccionado esta anulado.", frmAlert.alertTypeEnum.Info);
                    }

                }
                else
                {
                    this.Alert("Debe de seleccionar un registro.", frmAlert.alertTypeEnum.Info);
                }
            }
            catch (Exception ex)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }
        }

        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (databuscar.CurrentRow != null)
                {
                    FrmRequisitos_Registrar obj8 = FrmRequisitos_Registrar.GetInstancia();
                    obj8.FuncionEditar(databuscar.CurrentRow);
                    //new PopupEffect.transparentBg(this, obj8);
                    obj8.ShowDialog();
                }
                else
                {
                    this.Alert("Debe de seleccionar un registro.", frmAlert.alertTypeEnum.Info);
                }
            }
            catch (Exception ex)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (cbCampo.Text != "" && cbEstado.Text != "")
            {
                DataListar(txtTexto.Text, cbCampo.Text, cbEstado.Text);
            }
            //this.Alert("Se registro correctamente", frmAlert.alertTypeEnum.Success);// succes, error, Success, Warning,Info
        }

        private void informesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
               Frm_Reporte_Filtrar obj = Frm_Reporte_Filtrar.GetInstancia();
                obj.tituloReporte("CREDITOS");
                obj.ReporteMostrar = "Contrato";
                obj.FiltroPor("Nro. Credito,CI.");
                obj.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        bool sp_Credito_ValidarEntregaMotorizado(string codigoContrato)
        {
            bool valor = true;
            try
            {
                dataAux = NEntregaVehiculo.sp_EntregaVehiculo_ValidarContrato(codigoContrato);
                if (dataAux.Rows.Count > 0)
                {
                    valor = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return valor;
        }


        private void databuscar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (FrmEntregaVehiculo_Registrar.instancia != null)
                {
                    if (sp_Credito_ValidarEntregaMotorizado(databuscar.Rows[e.RowIndex].Cells["CodigoContrato"].Value.ToString()))
                    {
                        if (databuscar.CurrentRow != null)
                        {
                            if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Habilitado")
                            {
                                FrmEntregaVehiculo_Registrar obj = FrmEntregaVehiculo_Registrar.GetInstancia();
                                obj.cargarDatos(databuscar.CurrentRow);
                                this.Close();
                            }
                            else
                            {
                                this.Alert("El registro seleccionado\nesta deshabilitado.", frmAlert.alertTypeEnum.Info);
                            }
                        }
                        else
                        {
                            this.Alert("Deve seleccionar un registro.", frmAlert.alertTypeEnum.Info);
                        }
                    }
                    else
                    {
                        this.Alert("El credito tiene una entrega de vehiculo\nregistrado.", frmAlert.alertTypeEnum.Info);
                    }
                }


                else if (FrmCobro_Vigente_Registrar.instancia != null)
                {
                    if (databuscar.CurrentRow != null)
                    {
                        if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Habilitado")
                        {
                            FrmCobro_Vigente_Registrar obj = FrmCobro_Vigente_Registrar.GetInstancia();
                            obj.cargarContrato(databuscar.CurrentRow);
                            this.Close();
                        }
                        else
                        {
                            this.Alert("El registro seleccionado\nesta deshabilitado.", frmAlert.alertTypeEnum.Info);
                        }
                    }
                    else
                    {
                        this.Alert("Deve seleccionar un registro.", frmAlert.alertTypeEnum.Info);
                    }
                }


                else if (FrmCobroMora_Vencido_Registrar.instancia != null)
                {
                    if (databuscar.CurrentRow != null)
                    {
                        if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Habilitado")
                        {
                            FrmCobroMora_Vencido_Registrar obj = FrmCobroMora_Vencido_Registrar.GetInstancia();
                            obj.cargarContrato(databuscar.CurrentRow);
                            this.Close();
                        }
                        else
                        {
                            this.Alert("El registro seleccionado\nesta deshabilitado.", frmAlert.alertTypeEnum.Info);
                        }
                    }
                    else
                    {
                        this.Alert("Deve seleccionar un registro.", frmAlert.alertTypeEnum.Info);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }




        /*#################################################    PERMISOS    #################################################*/
        public void validarPermisos(DataTable tabla)
        {
            try
            {
                foreach (DataRow item in tabla.Rows)
                {
                    switch (item["CodigoFuncion"])
                    {
                        case "cre_01":
                            nuevoToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        //case "cre_02":
                        //    editarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                        //    break;
                        case "cre_03":
                            cambioDeEstadoToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "cre_04":
                            panel2.Visible = (item["Estado"].ToString() == "S" ? true : false); //Busqueda.
                            break;
                        case "cre_05":
                            eliminarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "cre_06":
                            consultarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "cre_07":
                            informesToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                    }

                    if (item["CodigoFuncion"].ToString() == "cre_07")
                    {
                        break;
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /*##############################################################################################################*/
    }
}
