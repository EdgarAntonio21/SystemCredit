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
    public partial class Frm_Reportes : Form
    {
        public static Frm_Reportes instancia;
        ReportDocument Crypt;
        ReportDataSource FuenteDatos = new ReportDataSource();
        private string valorAux;
        public static Frm_Reportes GetInstancia()

        {
            if (instancia == null)
                instancia = new Frm_Reportes();
            return instancia;
        }

        public Frm_Reportes()
        {
            InitializeComponent();
        }

        private void Frm_Reportes_FormClosed(object sender, FormClosedEventArgs e)
        {
            instancia = null;
        }


      

        public void Reporte_Caja(string campo, string texto, string estado)
        {
            Crypt = new ReportDocument();
            string filename = "\\Reportes\\ReporteCaja.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NCaja.sp_Caja_Reporte(texto, campo, estado));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;

        }



        public void Reporte_Requisito(string campo, string texto, string estado)
        {
            Crypt = new ReportDocument();
            string filename = "\\Reportes\\ReporteRequisito.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NRequisitos.sp_Requisito_Reporte(texto, campo, estado));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;

        }




        public void Reporte_Vehiculo(string campo, string texto, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            Crypt = new ReportDocument();
            string filename = "\\Reportes\\ReporteVehiculo.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NVehiculo.sp_Vehiculo_Reporte(texto, campo, estado,fechainicial, fechaFinal));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("FechaInicial", fechainicial);
            Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;

        }


        public void Reporte_Persona(string campo, string texto, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            Crypt = new ReportDocument();
            string filename = "\\Reportes\\ReportePersona.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NPersona.sp_Persona_Reporte(texto, campo, estado,fechainicial, fechaFinal));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("FechaInicial", fechainicial);
            Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;

        }



        public void Reporte_EntregaVehiculo(string campo, string texto, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            Crypt = new ReportDocument();
            string filename = "\\Reportes\\ReporteEntregaVehiculo.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NEntregaVehiculo.sp_EntregaVehiculo_Reporte(texto, campo, estado, fechainicial, fechaFinal));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("FechaInicial", fechainicial);
            Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;

        }



        public void Reporte_TipoVehiculo(string campo, string texto, string estado)
        {
            Crypt = new ReportDocument();
            string filename = "\\Reportes\\ReporteTipoVehiculo.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NTipoVehiculo.sp_TipoVehiculo_Reporte(texto, campo, estado));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;

        }



        public void Reporte_Funcionario(string campo, string texto, string estado)
        {
            Crypt = new ReportDocument();
            string filename = "\\Reportes\\ReporteFuncionario.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NFuncionario.sp_Funcionario_Reporte(texto, campo, estado));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;

        }



        public void Reporte_Cargo(string campo, string texto, string estado)
        {
            Crypt = new ReportDocument();
            string filename = "\\Reportes\\ReporteCargos.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NCargos.sp_Cargos_Reporte(texto, campo, estado));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;

        }



        public void Reporte_Usuarios(string campo, string texto, string estado)
        {
            Crypt = new ReportDocument();
            string filename = "\\Reportes\\ReporteUsuario.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NUsuario.sp_Usuario_Reporte(texto, campo, estado));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;

        }


        public void Reporte_SolicitudAprobados(string campo, string texto, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            Crypt = new ReportDocument();
            string filename = "\\Reportes\\ReporteAprobados.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NSolicitud_Credito.sp_Solicitud_Credito_Aprobado_Reporte(texto, campo, estado, fechainicial, fechaFinal));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("FechaInicial", fechainicial);
            Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;

        }


        public void Reporte_Solicitud(string campo, string texto, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            valorAux = estado;
            if (valorAux == "Anulado")
            {
                valorAux = "D";//D: de anulado.
            }

            Crypt = new ReportDocument();
            string filename = "\\Reportes\\ReporteSolicitud.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NSolicitud_Credito.sp_Solicitud_Credito_Reporte(texto, campo, valorAux, fechainicial, fechaFinal));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("FechaInicial", fechainicial);
            Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;

        }


        public void Reporte_Aprobados(string campo, string texto, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            valorAux = estado;
            if (valorAux == "Anulado")
            {
                valorAux = "D";//Anulado
            }

            Crypt = new ReportDocument();
            string filename = "\\Reportes\\ReporteAprobados.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NSolicitud_Credito.sp_Solicitud_Credito_Aproabdo_Reporte(texto, campo, valorAux, fechainicial, fechaFinal));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("FechaInicial", fechainicial);
            Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;

        }

        public void Reporte_Arqueo(string campo, string texto, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            Crypt = new ReportDocument();
            string filename = "\\Reportes\\ReporteArqueoCaja.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NArqueoCaja.sp_ArqueoCaja_Listar_Reporte(texto, campo, estado, fechainicial, fechaFinal));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("FechaInicial", fechainicial);
            Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;

        }


        public void Reporte_Contrato(string campo, string texto, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            Crypt = new ReportDocument();
            string filename = "\\Reportes\\ReporteContrato.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NContrato.sp_Contrato_Reporte(texto, campo, estado, fechainicial, fechaFinal));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("FechaInicial", fechainicial);
            Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;

        }


        public void Reporte_Egresos(string campo, string texto, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            Crypt = new ReportDocument();
            string filename = "\\Reportes\\ReporteEgresos.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NEgresos.sp_Egresos_Reporte(texto, campo, estado, fechainicial, fechaFinal));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("FechaInicial", fechainicial);
            Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;
        }


        public void Reporte_CobrosVigentes(string campo, string texto, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            Crypt = new ReportDocument();
            string filename = "\\Reportes\\ReporteCobrosVigentes.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NCobroCuotaVigente.sp_Cobro_CuotaVig_Reporte(texto, campo, estado, fechainicial, fechaFinal));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("FechaInicial", fechainicial);
            Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;
        }




        public void Reporte_CobrosMora(string campo, string texto, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            Crypt = new ReportDocument();
            string filename = "\\Reportes\\ReporteCobrosVencidos.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NCobroMora.sp_CobroMora_Reporte(texto, campo, estado, fechainicial, fechaFinal));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("FechaInicial", fechainicial);
            Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;
        }


        public void Reporte_AbrirCaja(string campo, string texto, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            Crypt = new ReportDocument();
            string filename = "\\Reportes\\ReporteAbrirCaja.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NAbrirCaja.sp_AbrirCaja_Reporte(texto, campo, estado, fechainicial, fechaFinal));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("FechaInicial", fechainicial);
            Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;
        }


        public void Reporte_Bitacora(string campo, string texto, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            Crypt = new ReportDocument();
            string filename = "\\Reportes\\ReporteBitacora.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NBitacora.sp_Bitacora_Reporte(texto, campo, estado, fechainicial, fechaFinal));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("FechaInicial", fechainicial);
            Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;
        }



        public void Reporte_Backup(string campo, string texto, string estado, DateTime fechainicial, DateTime fechaFinal)
        {
            Crypt = new ReportDocument();
            string filename = "\\Reportes\\ReporteBackup.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.SetDataSource(NBackup.sp_Backup_Reporte(texto, campo, estado, fechainicial, fechaFinal));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            Crypt.SetParameterValue("Estado", "(" + estado + ")");
            Crypt.SetParameterValue("FechaInicial", fechainicial);
            Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;
        }


        /*#############################   MAESTRO DETALLES  ############################*/

        public void Reporte_Contrato_Detalle(string campo, string texto, string estado)
        {
            Crypt = new ReportDocument();
            string filename = "\\Reportes\\MaestrosDetalle\\ReporteContratoDetalle.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.Subreports["ReporteContrato_Detalle.rpt"].SetDataSource(NContrato.sp_Contrato_Reporte_Detalle(texto));
            Crypt.SetDataSource(NContrato.sp_Contrato_Reporte(texto, campo, estado, DateTime.Now, DateTime.Now));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
            //Crypt.SetParameterValue("Estado", "(" + estado + ")");
            //Crypt.SetParameterValue("FechaInicial", fechainicial);
            //Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;

        }


        public void Reporte_Solicitud_Detalle(string campo, string texto, string estado)
        {
            Crypt = new ReportDocument();
            string filename = "\\Reportes\\MaestrosDetalle\\ReporteSolicitudDetalle.rpt";
            string ruta = Application.StartupPath;
            string cadenaRuta = ruta.Substring(0, ruta.IndexOf("\\bin")) + filename;
            Crypt.Load(cadenaRuta);
            Crypt.Refresh();
            Crypt.Subreports["ReporteSolicitud_DetalleG.rpt"].SetDataSource(NSolicitud_Credito.sp_Solicitud_Credito_DetalleGaranteListar(texto));
            Crypt.Subreports["ReporteSolicitud_DetalleR.rpt"].SetDataSource(NSolicitud_Credito.sp_Solicitud_Credito_DetalleRequisitosListar(texto));
            Crypt.SetDataSource(NSolicitud_Credito.sp_Solicitud_Credito_Aproabdo_Reporte(texto, campo, estado, DateTime.Now, DateTime.Now));

            Crypt.SetParameterValue("Usuario", Program.UsuarioNombreCompleto);
            Crypt.SetParameterValue("Direccion", Program.Direccion);
            Crypt.SetParameterValue("Celular", Program.Celular);
           // Crypt.SetParameterValue("Estado", "(" + estado + ")");
            //Crypt.SetParameterValue("FechaInicial", fechainicial);
            //Crypt.SetParameterValue("FechaFinal", fechaFinal);
            Crypt.SetParameterValue("Empresa", Program.Empresa);

            crystalReportViewer1.ReportSource = Crypt;

        }


        private void Frm_Reportes_Load(object sender, EventArgs e)
        {
          

        }
    }
}
