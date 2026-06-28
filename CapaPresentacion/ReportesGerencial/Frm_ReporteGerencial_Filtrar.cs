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
    public partial class Frm_ReporteGerencial_Filtrar : Form
    {
        public Frm_ReporteGerencial_Filtrar()
        {
            InitializeComponent();
        }
        public static Frm_ReporteGerencial_Filtrar instancia;
        private string reporteMostrar;
        private DataTable dataAux1;

        public static Frm_ReporteGerencial_Filtrar GetInstancia()
        {
            if (instancia == null)
                instancia = new Frm_ReporteGerencial_Filtrar();
            return instancia;
        }

        public string ReporteMostrar { get => reporteMostrar; set => reporteMostrar = value; }


        public void CargarMarcas() 
        {
            try
            {
                //cboMarcas.DisplayMember = "Marca";
                //cboMarcas.ValueMember = "Codigo";
                //cboMarcas.DataSource = NReporteGerencial.sp_ReporteGerencial_Marcas();

                dataAux1 = NReporteGerencial.sp_ReporteGerencial_Marcas();

                if (dataAux1.Rows.Count > 0) 
                {
                    foreach (DataRow item in dataAux1.Rows)
                    {
                        cboMarcas.Items.Add(item["Marca"].ToString());
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        public void FiltroPor(string mifiltro) 
        {
            //try
            //{
            //    cbCampo.Items.AddRange(mifiltro.Split(','));
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
           
        }


        public void FiltroEstado(string mifiltro)
        {
            try
            {
                cbEstado.Items.Clear();
                cbEstado.Items.AddRange(mifiltro.Split(','));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }


        public void tituloReporte(string titulo)
        {
            LabelTitulo.Text = titulo;
        }


        public void OcultarFormasPago() 
        {
            try
            {
                cboFormaPago.Visible = false;
                label6.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void OcultarFechas()
        {
            try
            {
                dtFechaFinal.Visible = false;
                dtFechaInicial.Visible = false;
                label1.Visible = false;
                label3.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        public void OcultarMarcas() 
        {
            try
            {
                cboMarcas.Visible = false;
                label5.Visible = false;       
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }


        public void OcultarEstado()
        {
            try
            {
                cbEstado.Visible = false;
                label2.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void Frm_Reporte_Filtrar_FormClosed(object sender, FormClosedEventArgs e)
        {
            instancia = null;
        }



        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }




        private void Frm_Reporte_Filtrar_Load(object sender, EventArgs e)
        {
            try
            {
                cboMarcas.Text = "Todos";
                cbEstado.Text = "Todos";
                cboFormaPago.Text = "Todos";

                //Obteniendo el primer dia del mes.
                dtFechaInicial.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

       


        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ReporteMostrar == "ContrtoMes")
                {
                    Frm_ReportesGerencial obj1 = Frm_ReportesGerencial.GetInstancia();
                    obj1.ReporteGerencial_ContratoMes(cbEstado.Text, cboFormaPago.Text, dtFechaInicial.Value, dtFechaFinal.Value);
                    obj1.ShowDialog();
                }
                else if (ReporteMostrar == "MotoMarcaMes")
                {
                    Frm_ReportesGerencial obj1 = Frm_ReportesGerencial.GetInstancia();
                    obj1.ReporteGerencial_MotoMarcaMes(cbEstado.Text, cboFormaPago.Text, cboMarcas.Text.Trim(), dtFechaInicial.Value, dtFechaFinal.Value);
                    obj1.ShowDialog();
                }

                else if (ReporteMostrar == "CobroCuotaMes")
                {
                    Frm_ReportesGerencial obj1 = Frm_ReportesGerencial.GetInstancia();
                    obj1.ReporteGerencial_CobroCuotasMes(cbEstado.Text, dtFechaInicial.Value, dtFechaFinal.Value);
                    obj1.ShowDialog();
                }

                else if (ReporteMostrar == "CobroCuotaVencidoMes")
                {
                    Frm_ReportesGerencial obj1 = Frm_ReportesGerencial.GetInstancia();
                    obj1.ReporteGerencial_CobroCuotasVencidosMes(dtFechaInicial.Value, dtFechaFinal.Value);
                    obj1.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
