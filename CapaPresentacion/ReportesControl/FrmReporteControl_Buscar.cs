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
    public partial class FrmReporteControl_Buscar : Form
    {
        public static FrmReporteControl_Buscar instancia;
        public static FrmReporteControl_Buscar GetInstancia() 
        {
            if (instancia == null)
                instancia = new FrmReporteControl_Buscar();
            return instancia;
        }
        public FrmReporteControl_Buscar()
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

        public void OcultarMenu()
        {
            menuStrip1.Visible = false;
        }
        public void DataListar(string texto, string campo, string estado)
        {
            //try
            //{
            //    databuscar.DataSource = NBackup.sp_Backup_CargarRegistros(texto, campo, estado);
            //    if (databuscar.DataSource != null)
            //    {
            //        databuscar.Columns["CodigoUsuario"].Visible = false;
            //        databuscar.Columns["Codigo"].Visible = false;

            //        labelRegistros.Text = "Numero de registros: " + databuscar.Rows.Count.ToString();
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);  
            //}
        }

        private void FrmRequisitos_Buscar_Load(object sender, EventArgs e)
        {
            
            //DataListar("", "Codigo", "Todos");
            //cbCampo.Text = "Nombre";
            //cbEstado.Text = "Todos";
        }



        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmBackup_Registrar obj5 = FrmBackup_Registrar.GetInstancia();
            obj5.ShowDialog();
        }

        //private void consultarToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        if (databuscar.CurrentRow != null)
        //        {
        //            FrmBackup_Registrar obj8 = FrmBackup_Registrar.GetInstancia();
        //            obj8.FuncioConsulta(databuscar.CurrentRow);
        //            obj8.ShowDialog();
        //        }
        //        else
        //        {
        //            this.Alert("Debe de seleccionar un registro.", frmAlert.alertTypeEnum.Info);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
        //    }

        //}

        //private void btnBuscar_Click(object sender, EventArgs e)
        //{
        //    if (cbCampo.Text != "" && cbEstado.Text != "")
        //    {
        //        DataListar(txtTexto.Text, cbCampo.Text, cbEstado.Text);
        //    }
           
        //}

        private void informesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    Frm_Reporte_Filtrar_1 obj = Frm_Reporte_Filtrar_1.GetInstancia();
            //    obj.tituloReporte("Requisitos");
            //    obj.ReporteMostrar = "Requisito";
            //    obj.FiltroPor("Nombre,Codigo");
            //    obj.ShowDialog();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
        }

        //private void databuscar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    try
        //    {
        //        if (databuscar.CurrentRow != null)
        //        {
        //            if (FrmTipoCredito_Registrar.instancia != null)
        //            {
        //                if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Habilitado")
        //                {
        //                    FrmTipoCredito_Registrar obj = FrmTipoCredito_Registrar.GetInstancia();
        //                    obj.cargarDatos(databuscar.CurrentRow);
        //                    this.Close();
        //                }
        //                else
        //                {
        //                    this.Alert("El registro seleccionado\nEsta deshabilitado", frmAlert.alertTypeEnum.Info);
        //                }
        //            }            
        //        }
        //        else
        //        {
        //            this.Alert("Deve seleccionar un registro.", frmAlert.alertTypeEnum.Info);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //}


        private void listadoDeCreditosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Frm_ReporteControl_Filtrar obj = Frm_ReporteControl_Filtrar.GetInstancia();
                obj.tituloReporte("LISTAR CREDITOS");
                obj.ReporteMostrar = "Credito";
                obj.FiltroPor("Nro. Credito,CI.");
                obj.FiltroEstado("Todos,Habilitado,Deshabilitado,Anulado");
                obj.CargarUsuarios("Creditos");
                obj.OcultarFormasPago();
                obj.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void listaDeCobrosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Frm_ReporteControl_Filtrar obj = Frm_ReporteControl_Filtrar.GetInstancia();
                obj.tituloReporte("LISTAR COBROS DE CUOTAS");
                obj.ReporteMostrar = "Cobros";
                obj.FiltroPor("Nro. Credito,CI.");
                obj.FiltroEstado("Todos");
                obj.CargarUsuarios("Caja");
                obj.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void listarSolicitudesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Frm_ReporteControl_Filtrar obj = Frm_ReporteControl_Filtrar.GetInstancia();
                obj.tituloReporte("SOLICITUD DE CREDITOS");
                obj.ReporteMostrar = "Solicitudes";
                obj.FiltroPor("Nombre,CI.");
                obj.FiltroEstado("Pendiente,Anulado,Aprobado");
                obj.CargarUsuarios("Creditos");
                obj.OcultarFormasPago();
                obj.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void listarCuotasConPagoDelDiaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Frm_ReporteControl_Filtrar obj = Frm_ReporteControl_Filtrar.GetInstancia();
                obj.tituloReporte("LISTAR COBROS DEL DIA");
                obj.ReporteMostrar = "CobrosHoy";
                obj.FiltroPor("Nro. Credito,CI.");
                obj.FiltroEstado("Todos,Pendiente,Pagado");
                obj.CargarUsuarios("Caja");
                obj.OcultarUsuario();
                obj.OcultarFechas();
                obj.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void listarCuotasConFechaVencidaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Frm_ReporteControl_Filtrar obj = Frm_ReporteControl_Filtrar.GetInstancia();
                obj.tituloReporte("LISTAR COBROS CON FECHA VENCIDA");
                obj.ReporteMostrar = "CobrosVencidos";
                obj.FiltroPor("Nro. Credito,CI.");
                obj.FiltroEstado("Todos,Pendiente,Pagado");
                obj.CargarUsuarios("Caja");
                obj.OcultarUsuario();
                obj.OcultarFechas();
                obj.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void sOLICITUDESToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }


        /*##########################################  LOGIN  ############################################*/

        //public void validarPermisos(DataTable tabla) 
        //{
        //    try
        //    {
        //        foreach (DataRow item in tabla.Rows)
        //        {
        //            string valor = item["Estado"].ToString();
        //            switch (item["CodigoFuncion"])
        //            {
        //                case "bac_01":
        //                    nuevoToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
        //                    break;
        //                case "bac_04":
        //                    panel2.Enabled = (item["Estado"].ToString() == "S" ? true : false); //Busqueda.
        //                    break;
        //                case "bac_06":
        //                    consultarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
        //                    break;
        //                case "bac_07":
        //                    informesToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
        //                    break;                     
        //            }

        //            if (item["CodigoFuncion"].ToString() == "bac_07")
        //            {
        //                break;
        //            }
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //}


    }
}
