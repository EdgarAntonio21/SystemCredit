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
    public partial class FrmAbrirCaja_Buscar : Form
    {
        public static FrmAbrirCaja_Buscar instancia;
        public static FrmAbrirCaja_Buscar GetInstancia() 
        {
            if (instancia == null)
                instancia = new FrmAbrirCaja_Buscar();
            return instancia;
        }
        public FrmAbrirCaja_Buscar()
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
                //Validamos el campo estado.
                if (estado == "Anulado")
                {
                    estado = "Nulo";
                }
                
                databuscar.DataSource = NAbrirCaja.sp_AbrirCaja_Listar(texto, campo, estado);
                if (databuscar.DataSource != null)
                {
                    
                    databuscar.Columns["CodigoAbrirCaja"].Visible = false;
                    databuscar.Columns["CodigoCaja"].Visible = false;
                    databuscar.Columns["CodigoUsuario"].Visible = false;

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
            cbCampo.Text = "Nombre de caja";
            cbEstado.Text = "Todos";
        }



        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmAbrirCaja_Registrar obj5 = FrmAbrirCaja_Registrar.GetInstancia();
                obj5.CargarCajasDisponibles();
                obj5.validarAperturaCaja();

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
                    FrmAbrirCaja_Registrar obj8 = FrmAbrirCaja_Registrar.GetInstancia();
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
                        FrmAbrirCaja_Registrar obj8 = FrmAbrirCaja_Registrar.GetInstancia();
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
                    if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Abierto")
                    {
                        FrmAbrirCaja_Registrar obj8 = FrmAbrirCaja_Registrar.GetInstancia();
                        obj8.FuncionCambioEstado(databuscar.CurrentRow);
                        obj8.ShowDialog();
                    }
                    else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Cerrado")
                    {
                        this.Alert("El registro seleccionado esta cerrado.\nNo se puede anular.", frmAlert.alertTypeEnum.Info);

                    }
                    else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Anulado")
                    {
                        this.Alert("El registro seleccionado\nesta anulado.", frmAlert.alertTypeEnum.Info);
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
                    FrmCaja_Registrar obj8 = FrmCaja_Registrar.GetInstancia();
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
                obj.tituloReporte("INFORME");
                obj.ReporteMostrar = "AbrirCaja";
                obj.FiltroPor("Nombre de caja,Codigo");
                obj.FiltroEstado("Todos,Abierto,Cerrado,Anulado");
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
                        case "ape_01":
                            nuevoToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        //case "ape_02":
                        //    editarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                        //    break;
                        case "ape_03":
                            cambioDeEstadoToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "ape_04":
                            panel2.Visible = (item["Estado"].ToString() == "S" ? true : false); //Busqueda.
                            break;
                        case "ape_05":
                            eliminarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "ape_06":
                            consultarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "ape_07":
                            informesToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                    }

                    if (item["CodigoFuncion"].ToString() == "ape_07")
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
