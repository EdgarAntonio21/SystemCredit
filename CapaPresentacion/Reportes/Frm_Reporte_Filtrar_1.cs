using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class Frm_Reporte_Filtrar_1 : Form
    {
        public Frm_Reporte_Filtrar_1()
        {
            InitializeComponent();
        }
        public static Frm_Reporte_Filtrar_1 instancia;
        private string reporteMostrar;

        public string ReporteMostrar { get => reporteMostrar; set => reporteMostrar = value; }

        public static Frm_Reporte_Filtrar_1 GetInstancia() 
        {
            if (instancia == null)
                instancia = new Frm_Reporte_Filtrar_1();
            return instancia;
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

        public void tituloReporte(string titulo)
        {
            LabelTitulo.Text = titulo;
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
                txtTexto.Focus();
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
                if (ReporteMostrar == "Caja")
                {
                    Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                    obj1.Reporte_Caja(cbCampo.Text, txtTexto.Text, cbEstado.Text);
                    obj1.ShowDialog();
                }  

                else if (ReporteMostrar == "Requisito")
                {
                    Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                    obj1.Reporte_Requisito(cbCampo.Text, txtTexto.Text, cbEstado.Text);
                    obj1.ShowDialog();
                }

                else if (ReporteMostrar == "TipoVehiculo")
                {
                    Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                    obj1.Reporte_TipoVehiculo(cbCampo.Text, txtTexto.Text, cbEstado.Text);
                    obj1.ShowDialog();
                }

                else if (ReporteMostrar == "Funcionario")
                {
                    Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                    obj1.Reporte_Funcionario(cbCampo.Text, txtTexto.Text, cbEstado.Text);
                    obj1.ShowDialog();
                }

                else if (ReporteMostrar == "Cargo")
                {
                    Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                    obj1.Reporte_Cargo(cbCampo.Text, txtTexto.Text, cbEstado.Text);
                    obj1.ShowDialog();
                }

                else if (ReporteMostrar == "Usuarios")
                {
                    Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                    obj1.Reporte_Usuarios(cbCampo.Text, txtTexto.Text, cbEstado.Text);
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
