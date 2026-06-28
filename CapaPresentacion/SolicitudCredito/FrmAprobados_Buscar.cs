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
    public partial class FrmAprobados_Buscar : Form
    {
        public static FrmAprobados_Buscar instancia;
        public static FrmAprobados_Buscar GetInstancia() 
        {
            if (instancia == null)
                instancia = new FrmAprobados_Buscar();
            return instancia;
        }
        public FrmAprobados_Buscar()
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
            try
            {
                if (estado == "Anulado")
                {
                    estado = "D";// D: de anulado.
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
            try
            {

                DataListar("", "Codigo", "Pendiente"); //Todos
                cbCampo.Text = "Nombre";
                cbEstado.Text = "Todos";


                //CONDICIONAL QUE SE EJECUTA PARA MOSTRAR LAS SOLICITUDES APROBADOS
                if (FrmCredito_PlanPago_Registrar.instancia != null) 
                {
                    DataListar("", "Codigo", "Aprobados");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }       
        }



        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (databuscar.CurrentRow != null)
                {
                    if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Pendiente")
                    {
                        FrmSolicitud_Registrar obj5 = FrmSolicitud_Registrar.GetInstancia();
                        obj5.FuncionAprobar(databuscar.CurrentRow);
                        obj5.ShowDialog();
                    }
                    else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Credito")
                    {
                        this.Alert("El registro tiene un credito vigente.", frmAlert.alertTypeEnum.Info);
                    }
                    else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Anulado")
                    {
                        this.Alert("El registro esta anulado.", frmAlert.alertTypeEnum.Info);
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
                    else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Aprobado")
                    {
                        FrmSolicitud_Registrar obj8 = FrmSolicitud_Registrar.GetInstancia();
                        obj8.FuncionCambioEstado(databuscar.CurrentRow);
                        obj8.ShowDialog();
                    }
                    else if(databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Anulado")
                    {
                        this.Alert("El registro esta anulado.", frmAlert.alertTypeEnum.Info);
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
                MessageBox.Show(ex.Message);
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
            if (cbCampo.Text != "" && cbEstado.Text != "")
            {
                DataListar(txtTexto.Text, cbCampo.Text, cbEstado.Text);
            }
            //this.Alert("Se registro correctamente", frmAlert.alertTypeEnum.Success);// succes, error, Success, Warning,Info
        }

        private void informesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Frm_Reporte_Filtrar obj = Frm_Reporte_Filtrar.GetInstancia();
                obj.tituloReporte("SOLICITUDES APROBADAS");
                obj.ReporteMostrar = "Aprobados";
                obj.FiltroPor("Nombre,CI.");
                obj.FiltroEstado("Todos,Aprobado,Credito"); // Caso especial se necesita personalizar el cboEstado de los reportes.
                obj.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void databuscar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (FrmCredito_PlanPago_Registrar.instancia != null) 
                {
                    if (databuscar.CurrentRow != null)
                    {
                        if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Aprobado")
                        {
                            FrmCredito_PlanPago_Registrar obj = FrmCredito_PlanPago_Registrar.GetInstancia();
                            obj.CargarSolicitud(databuscar.CurrentRow);
                            this.Close();
                        }
                        else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Credito")
                        {
                            this.Alert("El registro tiene un credito vigente.", frmAlert.alertTypeEnum.Info);
                        }
                        else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Anulado")
                        {
                            this.Alert("El registro esta anulado.", frmAlert.alertTypeEnum.Info);
                        }
                    }
                    else
                    {
                        this.Alert("Deve seleccionar un registro.", frmAlert.alertTypeEnum.Info);
                    }
                }         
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
                        case "apr_01":
                            nuevoToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        //case "apr_02":
                        //    editarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                        //    break;
                        case "apr_03":
                            cambioDeEstadoToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "apr_04":
                            panel2.Visible = (item["Estado"].ToString() == "S" ? true : false); //Busqueda.
                            break;
                        case "apr_05":
                            eliminarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "apr_06":
                            consultarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "apr_07":
                            informesToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                    }

                    if (item["CodigoFuncion"].ToString() == "apr_07")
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
