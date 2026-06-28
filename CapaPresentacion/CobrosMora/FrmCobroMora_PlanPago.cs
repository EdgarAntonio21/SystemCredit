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
    public partial class FrmCobroMora_PlanPago : Form
    {
        public static FrmCobroMora_PlanPago instancia;
        string resp;
        int valor;

        public static FrmCobroMora_PlanPago GetInstancia()
        {
            if (instancia == null)
                instancia = new FrmCobroMora_PlanPago();
            return instancia;
        }
        public FrmCobroMora_PlanPago()
        {
            InitializeComponent();
        }

       
        public void CargarPlanPago(DataGridViewRow registro) 
        {
            try
            {
                txtmonto.Value = Convert.ToDecimal(registro.Cells["Monto_Total"].Value.ToString());
                cboPeriodo.Text = registro.Cells["Forma de Pago"].Value.ToString();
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

                dataPlanPago.DataSource = NCobroMora.sp_CobroMora_CargarDetallePlanPago(registro.Cells["CodigoContrato"].Value.ToString());


                // INSTRUCCION FOR QUE VERIFICA QUE LOS VALORES TENGAN UN VALOR POSITIVO Y SI NO ES ASI EL VALOR CAMBIARA A 0
                for (int i = 0; i < dataPlanPago.Rows.Count; i++)
                {
                    valor = Convert.ToInt32(dataPlanPago.Rows[i].Cells["DataDiasMora"].Value);

                    if (valor < 0) 
                    {
                        dataPlanPago.Rows[i].Cells["DataDiasMora"].Value = "0";
                        dataPlanPago.Rows[i].Cells["DataPagoMora"].Value = "0";
                    }
                }
                // FIN DE LA INSTRUCCION
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void dataPlanPago_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                FrmCobroMora_Vencido_Registrar obj1 = FrmCobroMora_Vencido_Registrar.GetInstancia();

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
                if (dataPlanPago.CurrentRow != null)
                {
                    FrmCobroMora_Vencido_Registrar obj1 = FrmCobroMora_Vencido_Registrar.GetInstancia();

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
                else
                {
                    this.Alert("Deve de seleccionar una cuota pendiente.", frmAlert.alertTypeEnum.Info);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

       

       
    }
}
