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
    public partial class FrmCobro_Buscar : Form
    {
        public static FrmCobro_Buscar instancia;
        public static FrmCobro_Buscar GetInstancia() 
        {
            if (instancia == null)
                instancia = new FrmCobro_Buscar();
            return instancia;
        }
        public FrmCobro_Buscar()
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


        public void validarAperturaCaja()
        {
            try
            {
                if (Program.CodigoAbrirCaja.Trim() == "") // La caja esta cerrada.
                {
                    labelMensaje2.Visible = true;
                    menuStrip1.Enabled = false;
                }
                else //Caja esta Abierta.
                {
                    // Contunua con el flujo normal.
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        public void OcultarMenu()
        {
            menuStrip1.Visible = false;
        }


        public void DataListar(string texto, string campo, string estado)
        {
            try
            {
                databuscar.DataSource = NCobroCuotaVigente.sp_Cobro_CuotaVig_Listar(texto, campo, estado);
                if (databuscar.DataSource != null)
                {
                    databuscar.Columns["CodigoCobroCuota"].Visible = false;
                    databuscar.Columns["CodigoContrato"].Visible = false;
                    databuscar.Columns["CodigoSolicitud"].Visible = false;              
                    databuscar.Columns["CodigoVehiculo"].Visible = false;
                    databuscar.Columns["CodigoCliente"].Visible = false;

                    databuscar.Columns["Cliente_Nombre"].Visible = false;
                    databuscar.Columns["Cliente_Apellido"].Visible = false;
                    databuscar.Columns["Cliente_Celular"].Visible = false;
                    databuscar.Columns["CI"].Visible = false;
                    databuscar.Columns["Direccion"].Visible = false;

                    databuscar.Columns["Forma_Pago"].Visible = false;
                    databuscar.Columns["Fecha de inicio"].Visible = false;
                    databuscar.Columns["Contrato_Estado"].Visible = false;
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

                   

                   
                    
                   // databuscar.Columns["Fecha_Inicio"].Visible = false;

                    

                  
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
                FrmCobro_Vigente_Registrar obj5 = FrmCobro_Vigente_Registrar.GetInstancia();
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
                    FrmCobro_Vigente_Registrar obj8 = FrmCobro_Vigente_Registrar.GetInstancia();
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
                        FrmCobro_Vigente_Registrar obj8 = FrmCobro_Vigente_Registrar.GetInstancia();
                        obj8.FuncionEliminar(databuscar.CurrentRow);
                        obj8.ShowDialog();
                    }
                    else 
                    {
                        this.Alert("Para eliminar un registro\ndebe de Anularlo", frmAlert.alertTypeEnum.Info);
                       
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
                        FrmCobro_Vigente_Registrar obj8 = FrmCobro_Vigente_Registrar.GetInstancia();
                        obj8.FuncionAnular(databuscar.CurrentRow);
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
                MessageBox.Show(ex.Message);
            }
        }

        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (databuscar.CurrentRow != null)
                {
                    //FrmCobro_Vigente_Registrar obj8 = FrmCobro_Vigente_Registrar.GetInstancia(); 
                    //obj8.FuncionEditar(databuscar.CurrentRow);
                    //obj8.ShowDialog();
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
        }

        private void informesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Frm_Reporte_Filtrar obj = Frm_Reporte_Filtrar.GetInstancia();
                obj.tituloReporte("COBRO DE CUOTAS VIGENTES");
                obj.ReporteMostrar = "Vigentes";
                obj.FiltroPor("Nro.Credito,CI.");
              
                obj.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void databuscar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (databuscar.CurrentRow != null)
                {
                    if (FrmTipoCredito_Registrar.instancia != null)
                    {
                        if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Habilitado")
                        {
                            FrmTipoCredito_Registrar obj = FrmTipoCredito_Registrar.GetInstancia();
                            obj.cargarDatos(databuscar.CurrentRow);
                            this.Close();
                        }
                        else
                        {
                            this.Alert("El registro seleccionado\nEsta deshabilitado", frmAlert.alertTypeEnum.Info);
                        }
                    }            
                }
                else
                {
                    this.Alert("Deve seleccionar un registro.", frmAlert.alertTypeEnum.Info);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        /*######################################################################################################*/

        public void validarPermisos(DataTable tabla) 
        {
            try
            {
                foreach (DataRow item in tabla.Rows)
                {
                    switch (item["CodigoFuncion"])
                    {
                        case "cuo_01":
                            nuevoToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        //case "cuo_02":
                        //    editarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                        //    break;
                        case "cuo_03":
                            cambioDeEstadoToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "cuo_04":
                            panel2.Visible = (item["Estado"].ToString() == "S" ? true : false); //Busqueda.
                            break;
                        case "cuo_05":
                            eliminarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "cuo_06":
                            consultarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "cuo_07":
                            informesToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;                     
                    }

                    if (item["CodigoFuncion"].ToString() == "cuo_07")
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


    }
}
