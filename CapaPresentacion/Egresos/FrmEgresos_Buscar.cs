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
    public partial class FrmEgresos_Buscar : Form
    {
        public static FrmEgresos_Buscar instancia;
        public static FrmEgresos_Buscar GetInstancia() 
        {
            if (instancia == null)
                instancia = new FrmEgresos_Buscar();
            return instancia;
        }
        public FrmEgresos_Buscar()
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


        public void validarAperturaCaja()
        {
            try
            {
                if (Program.CodigoAbrirCaja.Trim() == "") // La caja esta cerrada.
                {
                    labelMensaje2.Visible = true;
                    menuStrip1.Enabled = false;
                }
                else //Caja esta Abierta.
                {
                    // Contunua con el flujo normal.
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        public void DataListar(string texto, string campo, string estado)
        {
            try
            {
                databuscar.DataSource = NEgresos.sp_Egresos_Listar(texto, campo, estado);

                if (databuscar.DataSource != null)
                {
                    databuscar.Columns["Fecha_Registro"].Visible = false;
                    databuscar.Columns["CodigoUsuario"].Visible = false;
                    databuscar.Columns["CodigoAbrirCaja"].Visible = false;
                    databuscar.Columns["Codigo"].Visible = false;

                    databuscar.Columns["Descripcion"].Width = 250;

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
                DataListar("", "Codigo", "Todos");
                cbCampo.Text = "Nombre";
                cbEstado.Text = "Todos";
                databuscar.Focus();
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
                FrmEgresos_Registrar obj5 = FrmEgresos_Registrar.GetInstancia();
                //obj5.validarAperturaCaja();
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
                    FrmEgresos_Registrar obj8 = FrmEgresos_Registrar.GetInstancia();
                    //obj8.validarAperturaCaja();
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
                    if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Deshabilitado")
                    {
                        FrmEgresos_Registrar obj8 = FrmEgresos_Registrar.GetInstancia();
                        //obj8.validarAperturaCaja();
                        obj8.FuncionEliminar(databuscar.CurrentRow);
                        obj8.ShowDialog();
                    }
                    else 
                    {
                        this.Alert("Para eliminar un registro\ndebe de deshabilitarlo", frmAlert.alertTypeEnum.Info);
                       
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
                    FrmEgresos_Registrar obj8 = FrmEgresos_Registrar.GetInstancia();
                    //obj8.validarAperturaCaja();
                    obj8.FuncionCambioEstado(databuscar.CurrentRow);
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

        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (databuscar.CurrentRow != null)
                {
                    FrmEgresos_Registrar obj8 = FrmEgresos_Registrar.GetInstancia();
                    //obj8.validarAperturaCaja();
                    obj8.FuncionEditar(databuscar.CurrentRow);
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
        }

        private void informesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Frm_Reporte_Filtrar obj = Frm_Reporte_Filtrar.GetInstancia();
                obj.tituloReporte("EGRESOS");
                obj.ReporteMostrar = "Egresos";
                obj.FiltroPor("Nombre,Codigo");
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
                if (databuscar.CurrentRow != null)
                {
                    if (FrmTipoCredito_Registrar.instancia != null)
                    {
                        if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Habilitado")
                        {
                            FrmTipoCredito_Registrar obj = FrmTipoCredito_Registrar.GetInstancia();
                            obj.cargarDatos(databuscar.CurrentRow);
                            this.Close();
                        }
                        else
                        {
                            this.Alert("El registro seleccionado\nEsta deshabilitado", frmAlert.alertTypeEnum.Info);
                        }
                    }            
                }
                else
                {
                    this.Alert("Deve seleccionar un registro.", frmAlert.alertTypeEnum.Info);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        /*######################################################################################################*/

        public void validarPermisos(DataTable tabla) 
        {
            try
            {
                foreach (DataRow item in tabla.Rows)
                {
                    switch (item["CodigoFuncion"])
                    {
                        case "egr_01":
                            nuevoToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "egr_02":
                            editarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "egr_03":
                            cambioDeEstadoToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "egr_04":
                            panel2.Visible = (item["Estado"].ToString() == "S" ? true : false); //Busqueda.
                            break;
                        case "egr_05":
                            eliminarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "egr_06":
                            consultarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "egr_07":
                            informesToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;                     
                    }

                    if (item["CodigoFuncion"].ToString() == "egr_07")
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


    }
}
