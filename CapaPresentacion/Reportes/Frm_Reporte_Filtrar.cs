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
    public partial class Frm_Reporte_Filtrar : Form
    {
        public Frm_Reporte_Filtrar()
        {
            InitializeComponent();
        }
        public static Frm_Reporte_Filtrar instancia;
        private string reporteMostrar;

       
        public string ReporteMostrar { get => reporteMostrar; set => reporteMostrar = value; }

        public static Frm_Reporte_Filtrar GetInstancia() 
        {
            if (instancia == null)
                instancia = new Frm_Reporte_Filtrar();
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


                if (ReporteMostrar == "Vehiculo")
                {
                    Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                    obj1.Reporte_Vehiculo(cbCampo.Text, txtTexto.Text, cbEstado.Text, dtFechaInicial.Value, dtFechaFinal.Value);
                    obj1.ShowDialog();
                }
                
                else if (ReporteMostrar == "TipoVehiculo")
                {
                    //Frm_ReporteTipoVehiculo obj1 = Frm_ReporteTipoVehiculo.GetInstancia();
                    //obj1.Reporte(cbCampo.Text, txtTexto.Text, cbEstado.Text, dtFechaInicial.Value, dtFechaFinal.Value, Program.UsuarioNombreCompleto1);
                    //obj1.ShowDialog();
                }

                
                else if (ReporteMostrar == "Persona")
                {
                    Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                    obj1.Reporte_Persona(cbCampo.Text, txtTexto.Text, cbEstado.Text, dtFechaInicial.Value, dtFechaFinal.Value);
                    obj1.ShowDialog();
                }


                else if (ReporteMostrar == "Usuarios")
                {
                    //Frm_ReporteUsuario obj1 = Frm_ReporteUsuario.GetInstancia();
                    //obj1.Reporte(cbCampo.Text, txtTexto.Text, cbEstado.Text, dtFechaInicial.Value, dtFechaFinal.Value, Program.UsuarioNombreCompleto1);
                    //obj1.ShowDialog();
                }


                //else if (ReporteMostrar == "SolicitudAprobados")
                //{
                //    Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                //    obj1.Reporte_SolicitudAprobados(cbCampo.Text, txtTexto.Text, cbEstado.Text, dtFechaInicial.Value, dtFechaFinal.Value);
                //    obj1.ShowDialog();
                //}


                else if (ReporteMostrar == "Solicitudes")
                {                         
                    Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                    obj1.Reporte_Solicitud(cbCampo.Text, txtTexto.Text, cbEstado.Text, dtFechaInicial.Value, dtFechaFinal.Value);
                    obj1.ShowDialog();
                }


                else if (ReporteMostrar == "Aprobados")
                {
                    Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                    obj1.Reporte_Aprobados(cbCampo.Text, txtTexto.Text, cbEstado.Text, dtFechaInicial.Value, dtFechaFinal.Value);
                    obj1.ShowDialog();
                }



                else if (ReporteMostrar == "Persona")
                {
                    Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                    obj1.Reporte_Persona(cbCampo.Text, txtTexto.Text, cbEstado.Text, dtFechaInicial.Value, dtFechaFinal.Value);
                    obj1.ShowDialog();
                }


                else if (ReporteMostrar == "EntregaVehiculo")
                {
                    Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                    obj1.Reporte_EntregaVehiculo(cbCampo.Text, txtTexto.Text, cbEstado.Text, dtFechaInicial.Value, dtFechaFinal.Value);
                    obj1.ShowDialog();
                }


                else if (ReporteMostrar == "Arqueo")
                {
                    Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                    obj1.Reporte_Arqueo(cbCampo.Text, txtTexto.Text, cbEstado.Text, dtFechaInicial.Value, dtFechaFinal.Value);
                    obj1.ShowDialog();
                }


                if (ReporteMostrar == "Contrato")
                {
                    Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                    obj1.Reporte_Contrato(cbCampo.Text, txtTexto.Text, cbEstado.Text, dtFechaInicial.Value, dtFechaFinal.Value);
                    obj1.ShowDialog();
                }



                if (ReporteMostrar == "Egresos")
                {
                    Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                    obj1.Reporte_Egresos(cbCampo.Text, txtTexto.Text, cbEstado.Text, dtFechaInicial.Value, dtFechaFinal.Value);
                    obj1.ShowDialog();
                }


                if (ReporteMostrar == "Vigentes")
                {
                    Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                    obj1.Reporte_CobrosVigentes(cbCampo.Text, txtTexto.Text, cbEstado.Text, dtFechaInicial.Value, dtFechaFinal.Value);
                    obj1.ShowDialog();
                }



                if (ReporteMostrar == "Vencidos")
                {
                    Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                    obj1.Reporte_CobrosMora(cbCampo.Text, txtTexto.Text, cbEstado.Text, dtFechaInicial.Value, dtFechaFinal.Value);
                    obj1.ShowDialog();
                }


                if (ReporteMostrar == "AbrirCaja")
                {
                    Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                    obj1.Reporte_AbrirCaja(cbCampo.Text, txtTexto.Text, cbEstado.Text, dtFechaInicial.Value, dtFechaFinal.Value);
                    obj1.ShowDialog();
                }
                
                if (ReporteMostrar == "Bitacora")
                {
                    Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                    obj1.Reporte_Bitacora(cbCampo.Text, txtTexto.Text, cbEstado.Text, dtFechaInicial.Value, dtFechaFinal.Value);
                    obj1.ShowDialog();
                }


                if (ReporteMostrar == "Backup")
                {
                    Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                    obj1.Reporte_Backup(cbCampo.Text, txtTexto.Text, cbEstado.Text, dtFechaInicial.Value, dtFechaFinal.Value);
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
