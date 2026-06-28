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
    public partial class Frm_ReportesGerencial : Form
    {
        public static Frm_ReportesGerencial instancia;
        ReportDocument Crypt;
        ReportDataSource FuenteDatos = new ReportDataSource();
        private string valorAux;
        string estadoAux;
        public static Frm_ReportesGerencial GetInstancia()

        {
            if (instancia == null)
                instancia = new Frm_ReportesGerencial();
            return instancia;
        }

        public Frm_ReportesGerencial()
        {
            InitializeComponent();
        }

        private void Frm_Reportes_FormClosed(object sender, FormClosedEventArgs e)
        {
            instancia = null;
        }

        public void sp_ReporteGerencial_Vehiculos_Mes1(string estado, string formaPago, string marca, DateTime fechainicial, DateTime fechaFinal)
        {
            Crypt = new ReportDocument();
            string filename = "\\ReportesGerencial\\ReporteGerencialCredito.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NReporteGerencial.sp_ReporteGerencial_Vehiculos_Mes1( estado, formaPago, marca,fechainicial, fechaFinal));


            //BORRAR

            Crypt.SetParameterValue("Usuario", "EDGAR");
            Crypt.SetParameterValue("Direccion", "AV PRINCIPAL");
            Crypt.SetParameterValue("Celular", "15616263");
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            //  Crypt.SetParameterValue("FechaInicial", fechainicial);
            // Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", "CELINA");
            // Crypt.SetParameterValue("Funcionario", nombreFuncionario);
            Crypt.SetParameterValue("FiltroFormaPago", formaPago);

            crystalReportViewer1.ReportSource = Crypt;


            //END BORRAR
















          //  Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
          //  Crypt.SetParameterValue("Direccion", Program.Direccion);
          //  Crypt.SetParameterValue("Celular", Program.Celular);
          //  Crypt.SetParameterValue("Estado", "(" + estado + ")");
          ////  Crypt.SetParameterValue("FechaInicial", fechainicial);
          // // Crypt.SetParameterValue("FechaFinal", fechaFinal);
          //  Crypt.SetParameterValue("Empresa", Program.Empresa);
          // // Crypt.SetParameterValue("Funcionario", nombreFuncionario);
          //  Crypt.SetParameterValue("FiltroFormaPago", formaPago);

          //  crystalReportViewer1.ReportSource = Crypt;

        }






        public void ReporteGerencial_ContratoMes(string estado, string formaPago, DateTime fechainicial, DateTime fechaFinal)
        {
            Crypt = new ReportDocument();
            string filename = "\\ReportesGerencial\\ReporteGerencial_ContratoMes.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NReporteGerencial.sp_ReporteGerencial_ContratoMes(estado, formaPago, fechainicial, fechaFinal));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            //  Crypt.SetParameterValue("FechaInicial", fechainicial);
            // Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);
            // Crypt.SetParameterValue("Funcionario", nombreFuncionario);
            Crypt.SetParameterValue("FiltroFormaPago", formaPago);

            crystalReportViewer1.ReportSource = Crypt;

        }




        public void ReporteGerencial_MotoMarcaMes(string estado, string formaPago, string marca, DateTime fechainicial, DateTime fechaFinal)
        {
            Crypt = new ReportDocument();
            string filename = "\\ReportesGerencial\\ReporteGerencial_MotoMarcaMes.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NReporteGerencial.ReporteGerencial_MotoMarcaMes(estado, formaPago, marca,fechainicial, fechaFinal));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            //  Crypt.SetParameterValue("FechaInicial", fechainicial);
            // Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);
            // Crypt.SetParameterValue("Funcionario", nombreFuncionario);
            Crypt.SetParameterValue("FiltroFormaPago", formaPago);

            crystalReportViewer1.ReportSource = Crypt;

        }





        public void ReporteGerencial_CobroCuotasMes(string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            Crypt = new ReportDocument();
            string filename = "\\ReportesGerencial\\ReporteGerencial_CobroCuotasMes.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NReporteGerencial.sp_ReporteGerencial_CobroCuotasMes(estado, fechainicial, fechaFinal));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            //Crypt.SetParameterValue("Estado", "(" + estado + ")");
            //  Crypt.SetParameterValue("FechaInicial", fechainicial);
            // Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);
            // Crypt.SetParameterValue("Funcionario", nombreFuncionario);
            //Crypt.SetParameterValue("FiltroFormaPago", formaPago);

            crystalReportViewer1.ReportSource = Crypt;

        }





        public void ReporteGerencial_CobroCuotasVencidosMes(DateTime fechainicial, DateTime fechaFinal)
        {
            Crypt = new ReportDocument();
            string filename = "\\ReportesGerencial\\ReporteGerencial_CobroCuotasVencidosMes.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NReporteGerencial.ReporteGerencial_CobroCuotasVencidosMes(fechainicial, fechaFinal));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            //Crypt.SetParameterValue("Estado", "(" + estado + ")");
            //  Crypt.SetParameterValue("FechaInicial", fechainicial);
            // Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);
            // Crypt.SetParameterValue("Funcionario", nombreFuncionario);
            //Crypt.SetParameterValue("FiltroFormaPago", formaPago);

            crystalReportViewer1.ReportSource = Crypt;

        }

    }
}
