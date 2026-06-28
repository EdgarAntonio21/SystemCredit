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
    public partial class FrmSolicitud_Buscar : Form
    {
        public static FrmSolicitud_Buscar instancia;
        public static FrmSolicitud_Buscar GetInstancia() 
        {
            if (instancia == null)
                instancia = new FrmSolicitud_Buscar();
            return instancia;
        }
        public FrmSolicitud_Buscar()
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


        public void DataListar(string texto, string campo, string estado)
        {
            try
            {

                if (estado == "Anulado")
                {
                    estado = "D"; //D: Anulado.
                }
               
                databuscar.DataSource = NSolicitud_Credito.sp_Solicitud_Credito_Listar(texto, campo, estado);

                if (databuscar.DataSource != null)
                {

                    databuscar.Columns["Codigo"].Visible = false;
                    databuscar.Columns["CodigoCliente"].Visible = false;
                    databuscar.Columns["CodigoUsuario"].Visible = false;
                    databuscar.Columns["FechaSolicitud"].Visible = false;
                    databuscar.Columns["TipoCredito"].Visible = false;

                    databuscar.Columns["Chasis"].Visible = false;
                    databuscar.Columns["Color"].Visible = false;
                    databuscar.Columns["Marca"].Visible = false;
                    databuscar.Columns["Placa"].Visible = false;
                    databuscar.Columns["Precio"].Visible = false;
                    databuscar.Columns["CodigoVehiculo"].Visible = false;

                    //databuscar.Columns["Estado"].Width = 100;
                    //databuscar.Columns["Nro_Documento"].Width = 150;
                    //databuscar.Columns["Descripcion"].Width = 300;

                    labelRegistros.Text = "Numero de registros: " + databuscar.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FrmRequisitos_Buscar_Load(object sender, EventArgs e)
        {
            DataListar("", "Codigo", "Todos");
            cbCampo.Text = "Nombre";
            cbEstado.Text = "Todos";
        }



        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmSolicitud_Registrar obj5 = FrmSolicitud_Registrar.GetInstancia();
                obj5.ListarRequisitos();
                obj5.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }         
        }

        private void consultarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (databuscar.CurrentRow != null)
                {
                    FrmSolicitud_Registrar obj8 = FrmSolicitud_Registrar.GetInstancia();
                    obj8.FuncioConsulta(databuscar.CurrentRow);
                    obj8.ShowDialog();
                }
                else
                {
                    this.Alert("Debe de seleccionar un registro.", frmAlert.alertTypeEnum.Info);
                }
            }
            catch (Exception ex)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }

        }

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (databuscar.CurrentRow != null)
                {
                    if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Anulado")
                    {
                        FrmSolicitud_Registrar obj8 = FrmSolicitud_Registrar.GetInstancia();
                        obj8.FuncionEliminar(databuscar.CurrentRow);
                        obj8.ShowDialog();
                    }
                    else 
                    {
                        this.Alert("Para eliminar un registro\ndebe de anularlo.", frmAlert.alertTypeEnum.Info);
                       
                    }
                }
                else
                {
                    this.Alert("Debe de seleccionar un registro.", frmAlert.alertTypeEnum.Info);
                }
            }
            catch (Exception ex)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }
        }

        private void cambioDeEstadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (databuscar.CurrentRow != null)
                {
                    if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Pendiente")
                    {
                        FrmSolicitud_Registrar obj8 = FrmSolicitud_Registrar.GetInstancia();
                        obj8.FuncionCambioEstado(databuscar.CurrentRow);
                        obj8.ShowDialog();
                    }
                    else if(databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Anulado")
                    {
                        this.Alert("El registro esta anulado.", frmAlert.alertTypeEnum.Info);
                    }
                    else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Aprobado")
                    {
                        this.Alert("El registro esta aprobado.\nNo se puede anular.", frmAlert.alertTypeEnum.Info);
                    }
                    else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Credito")
                    {
                        this.Alert("El registro tiene un credito vigente.\nNo se puede anular.", frmAlert.alertTypeEnum.Info);
                    }
                }
                else
                {
                    this.Alert("Debe de seleccionar un registro.", frmAlert.alertTypeEnum.Info);
                }
            }
            catch (Exception ex)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }
        }

        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (databuscar.CurrentRow != null)
                {
                    FrmPersona_Registrar obj8 = FrmPersona_Registrar.GetInstancia();
                    obj8.FuncionEditar(databuscar.CurrentRow);
                    //new PopupEffect.transparentBg(this, obj8);
                    obj8.ShowDialog();
                }
                else
                {
                    this.Alert("Debe de seleccionar un registro.", frmAlert.alertTypeEnum.Info);
                }
            }
            catch (Exception ex)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
               // string valor = "";
                if (cbCampo.Text != "" && cbEstado.Text != "")
                {
                 
                    DataListar(txtTexto.Text, cbCampo.Text, cbEstado.Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void informesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Frm_Reporte_Filtrar obj = Frm_Reporte_Filtrar.GetInstancia();
                obj.tituloReporte("SOLICITUDES");
                obj.ReporteMostrar = "Solicitudes";
                obj.FiltroPor("Nombre,CI.");
                obj.FiltroEstado("Todos,Pendiente,Anulado"); // Caso especial se necesita personalizar el cboEstado de los reportes.
                obj.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }





        /*#################################################    PERMISOS    #################################################*/
        public void validarPermisos(DataTable tabla)
        {
            try
            {
                foreach (DataRow item in tabla.Rows)
                {
                    switch (item["CodigoFuncion"])
                    {
                        case "sol_01":
                            nuevoToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        //case "sol_02":
                        //    editarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                        //    break;
                        case "sol_03":
                            cambioDeEstadoToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "sol_04":
                            panel2.Visible = (item["Estado"].ToString() == "S" ? true : false); //Busqueda.
                            break;
                        case "sol_05":
                            eliminarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "sol_06":
                            consultarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "sol_07":
                            informesToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                    }

                    if (item["CodigoFuncion"].ToString() == "sol_07")
                    {
                        break;
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /*##############################################################################################################*/
    }
}
