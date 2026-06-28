using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using CrystalDecisions.CrystalReports.Engine;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class Frm_ReportesControl : Form
    {
        public static Frm_ReportesControl instancia;
        ReportDocument Crypt;
        ReportDataSource FuenteDatos = new ReportDataSource();
        private string valorAux;
        string estadoAux;
        public static Frm_ReportesControl GetInstancia()

        {
            if (instancia == null)
                instancia = new Frm_ReportesControl();
            return instancia;
        }

        public Frm_ReportesControl()
        {
            InitializeComponent();
        }

        private void Frm_Reportes_FormClosed(object sender, FormClosedEventArgs e)
        {
            instancia = null;
        }

        public void Reporte_Cotratos(string campo, string texto, string estado, DateTime fechainicial, DateTime fechaFinal, string formaPago, string codUsuario, string nombreFuncionario, string filtroFormaPago)
        {
            Crypt = new ReportDocument();
            string filename = "\\ReportesControl\\ReporteControlContrato.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NReporteControl.sp_ReporteControl_Contratos(texto, campo, estado, formaPago, fechainicial, fechaFinal, codUsuario));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("FechaInicial", fechainicial);
            Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);
            Crypt.SetParameterValue("Funcionario", nombreFuncionario);
            Crypt.SetParameterValue("FormaPago", filtroFormaPago);

            crystalReportViewer1.ReportSource = Crypt;

        }


        public void Reporte_Cobros(string campo, string texto, string estado, DateTime fechainicial, DateTime fechaFinal, string formaPago, string codUsuario, string nombreFuncionario, string filtroFormaPago)
        {
            Crypt = new ReportDocument();
            string filename = "\\ReportesControl\\ReporteControlCobros.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NReporteControl.sp_ReporteControl_Cobros(texto, campo, estado, formaPago, fechainicial, fechaFinal, codUsuario));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("FechaInicial", fechainicial);
            Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);
            Crypt.SetParameterValue("FiltroFormaPago", formaPago);
            Crypt.SetParameterValue("Funcionario", nombreFuncionario);

            crystalReportViewer1.ReportSource = Crypt;

        }


        public void Reporte_Solicitudes(string campo, string texto, string estado, DateTime fechainicial, DateTime fechaFinal, string codUsuario, string nombreFuncionario)
        {
            if (estado == "D")
            {
                estadoAux = "Anulado";
            }
            else
            {
                estadoAux = estado;
            }


            Crypt = new ReportDocument();
            string filename = "\\ReportesControl\\ReporteControlSolicitud.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NReporteControl.sp_ReporteControl_Solicitudes(texto, campo, estado, fechainicial, fechaFinal, codUsuario));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estadoAux + ")");
            Crypt.SetParameterValue("FechaInicial", fechainicial);
            Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);
            Crypt.SetParameterValue("Funcionario", nombreFuncionario);
       

            crystalReportViewer1.ReportSource = Crypt;

        }



        public void Reporte_CobrosHoy(string campo, string texto, string estado, string formapago, DateTime fechaHoy, string filtroFormaPago)
        {
            
            if (estado == "H")
            {
                estadoAux = "Pagado";
            }
            else 
            {
                estadoAux = estado;
            }

            Crypt = new ReportDocument();
            string filename = "\\ReportesControl\\ReporteControlPagosHoy.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NReporteControl.sp_ReporteControl_Contrato_CuotasPagosHoy(texto, campo, estado, formapago));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estadoAux + ")");
            Crypt.SetParameterValue("FiltroFormaPago", filtroFormaPago);
            //Crypt.SetParameterValue("Funcionario", nombreFuncionario);
            Crypt.SetParameterValue("Fechahoy", fechaHoy.ToString("MM/dd/yyyy hh:mm"));//Corregido...
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;

        }


        public void Reporte_CobrosVencidos(string campo, string texto, string estado, string formapago, DateTime fechaHoy, string filtroFormaPago)
        {
            
            if (estado == "H")
            {
                estadoAux = "Pagado";
            }
            else
            {
                estadoAux = estado;
            }


            Crypt = new ReportDocument();
            string filename = "\\ReportesControl\\ReporteControlPagosVencidos.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NReporteControl.sp_ReporteControl_Contrato_CuotasVencidas(texto, campo, estado, formapago));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estadoAux + ")");
            Crypt.SetParameterValue("FiltroFormaPago", filtroFormaPago);
            //Crypt.SetParameterValue("Funcionario", nombreFuncionario);
            //Crypt.SetParameterValue("Fechahoy", fechaHoy);
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;

        }


        private void Frm_Reportes_Load(object sender, EventArgs e)
        {
          

        }
    }
}
