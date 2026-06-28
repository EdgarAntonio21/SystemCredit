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
    public partial class Frm_ReporteControl_Filtrar : Form
    {
        public Frm_ReporteControl_Filtrar()
        {
            InitializeComponent();
        }
        public static Frm_ReporteControl_Filtrar instancia;
        private string reporteMostrar;

        public static Frm_ReporteControl_Filtrar GetInstancia()
        {
            if (instancia == null)
                instancia = new Frm_ReporteControl_Filtrar();
            return instancia;
        }

        public string ReporteMostrar { get => reporteMostrar; set => reporteMostrar = value; }


        public void CargarUsuarios(string usuariosAmostrar) 
        {
            try
            {
                cboUsuario.DisplayMember = "Nombre";
                cboUsuario.ValueMember = "Codigo";
                cboUsuario.DataSource = NReporteControl.sp_ReporteControl_Usuario(usuariosAmostrar);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        public void FiltroPor(string mifiltro) 
        {
            try
            {
                cbCampo.Items.AddRange(mifiltro.Split(','));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
           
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

        public void OcultarUsuario()
        {
            try
            {
                cboUsuario.Visible = false;
                label5.Visible = false;
            
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        public void Estado_lectura()
        {
            try
            {
                cbEstado.Enabled = false;
               //label5.Visible = false;
                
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
                cbCampo.Text = cbCampo.Items[0].ToString();
                cbEstado.Text = "Todos";
                cboFormaPago.Text = "Todos";

                //Obteniendo el primer dia del mes.
                dtFechaInicial.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);



                if (reporteMostrar == "Solicitudes")
                {
                    cbEstado.Text = "Pendiente";
                }

                if (reporteMostrar == "CobrosVencidos")
                {
                    cbEstado.Text = "Pendiente";
                }    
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
                if (ReporteMostrar == "Credito")
                {
                    Frm_ReportesControl obj1 = Frm_ReportesControl.GetInstancia();
                    obj1.Reporte_Cotratos(cbCampo.Text, txtTexto.Text, cbEstado.Text, dtFechaInicial.Value, dtFechaFinal.Value, cboFormaPago.Text, cboUsuario.SelectedValue.ToString(), cboUsuario.Text,cboFormaPago.Text);
                    obj1.ShowDialog();
                }



                if (ReporteMostrar == "Cobros")
                {
                    Frm_ReportesControl obj1 = Frm_ReportesControl.GetInstancia();
                    obj1.Reporte_Cobros(cbCampo.Text, txtTexto.Text, cbEstado.Text, dtFechaInicial.Value, dtFechaFinal.Value, cboFormaPago.Text, cboUsuario.SelectedValue.ToString(), cboUsuario.Text, cboFormaPago.Text);
                    obj1.ShowDialog();
                }




                else if (ReporteMostrar == "Solicitudes")
                {
                    string estado = cbEstado.Text;
                    if (estado == "Anulado") 
                    {
                        estado = "D";
                    }

                    Frm_ReportesControl obj1 = Frm_ReportesControl.GetInstancia();
                    obj1.Reporte_Solicitudes(cbCampo.Text, txtTexto.Text, estado, dtFechaInicial.Value, dtFechaFinal.Value, cboUsuario.SelectedValue.ToString(), cboUsuario.Text);
                    obj1.ShowDialog();
                }



                else if (ReporteMostrar == "CobrosHoy")
                {
                    string estado = cbEstado.Text;
                    if (estado == "Pagado")
                    {
                        estado = "H";
                    }

                    Frm_ReportesControl obj1 = Frm_ReportesControl.GetInstancia();
                    obj1.Reporte_CobrosHoy(cbCampo.Text, txtTexto.Text, estado, cboFormaPago.Text, DateTime.Now, cboFormaPago.Text);
                    obj1.ShowDialog();
                }


                else if (ReporteMostrar == "CobrosVencidos")
                {
                    string estado = cbEstado.Text;
                    if (estado == "Pagado")
                    {
                        estado = "H";
                    }

                    Frm_ReportesControl obj1 = Frm_ReportesControl.GetInstancia();
                    obj1.Reporte_CobrosVencidos(cbCampo.Text, txtTexto.Text, estado, cboFormaPago.Text, DateTime.Now, cboFormaPago.Text);
                    obj1.ShowDialog();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtTexto_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                //NOTA:: CONDICION QUE VALIDA QUE CUANDO SE QUIERA BUSCAR COBROS POR EL TEXTO 
                //       TIENE QUE TENER EL VALOR "TODOS" EN CAMPOR "CcboFormaPago"
                if (ReporteMostrar == "Cobros") 
                {
                    cboFormaPago.Text = "Todos";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
