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
    public partial class FrmCobro_PlanPago : Form
    {
        public static FrmCobro_PlanPago instancia;
        string resp;
        public static FrmCobro_PlanPago GetInstancia()
        {
            if (instancia == null)
                instancia = new FrmCobro_PlanPago();
            return instancia;
        }
        public FrmCobro_PlanPago()
        {
            InitializeComponent();
        }
        //Metodo que carga los datos del Contrato.
        public void CargarPlanPago(DataGridViewRow registro) 
        {
            try
            {
                txtmonto.Value = Convert.ToDecimal(registro.Cells["Monto_Total"].Value.ToString());
                cboPeriodo.Text = registro.Cells["Forma_Pago"].Value.ToString();
                txtCuotaInicial.Value = Convert.ToDecimal(registro.Cells["Cuota_Inicial"].Value.ToString());
                txtSaldo.Value = Convert.ToDecimal(registro.Cells["Saldo"].Value.ToString());
                numcantmeses.Value = Convert.ToDecimal(registro.Cells["Cantidad_Cuotas"].Value.ToString());

                if (cboPeriodo.Text == "Semanal")
                {
                    labelPeriodo.Text = "Semanas";
                }
                else if (cboPeriodo.Text == "Quincenal")
                {
                    labelPeriodo.Text = "Quincenas";
                }
                else if (cboPeriodo.Text == "Mensual")
                {
                    labelPeriodo.Text = "Meses";
                }

                //Carga el detalle de las cuotas con fecha de pago vigentes.
                dataPlanPago.DataSource = NCobroCuotaVigente.sp_CobroCuotaVigente_CargarDetallePlanPago(registro.Cells["CodigoContrato"].Value.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

     

        private void FrmRequisitos_Registrar_FormClosed(object sender, FormClosedEventArgs e)
        {
            instancia = null;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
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
                FrmCobro_Vigente_Registrar obj1 = FrmCobro_Vigente_Registrar.GetInstancia();

                if (obj1.validarRegistro(dataPlanPago.CurrentRow.Cells["Nro"].Value.ToString()))
                {
                    this.Alert("Ya se selecciono la cuota.", frmAlert.alertTypeEnum.Info);
                }
                else
                {
                    if (dataPlanPago.CurrentRow.Cells["dataEstado"].Value.ToString() == "Pendiente")
                    {
                        obj1.cargarDetalle(dataPlanPago.CurrentRow);
                        this.Close();
                    }
                    else
                    {
                        this.Alert("Deve de seleccionar una cuota pendiente.", frmAlert.alertTypeEnum.Info);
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
          
        }

        private void dataPlanPago_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                FrmCobro_Vigente_Registrar obj1 = FrmCobro_Vigente_Registrar.GetInstancia();

                if (obj1.validarRegistro(dataPlanPago.CurrentRow.Cells["Nro"].Value.ToString()))
                {
                    this.Alert("Ya se selecciono la cuota.", frmAlert.alertTypeEnum.Info);
                }
                else
                {
                    if (dataPlanPago.CurrentRow.Cells["dataEstado"].Value.ToString() == "Pendiente")
                    {
                        obj1.cargarDetalle(dataPlanPago.CurrentRow);
                        this.Close();
                    }
                    else
                    {
                        this.Alert("Deve de seleccionar una cuota pendiente.", frmAlert.alertTypeEnum.Info);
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
