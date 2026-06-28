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
    public partial class FrmVehiculo_Buscar : Form
    {
        public static FrmVehiculo_Buscar instancia;
        public static FrmVehiculo_Buscar GetInstancia() 
        {
            if (instancia == null)
                instancia = new FrmVehiculo_Buscar();
            return instancia;
        }
        public FrmVehiculo_Buscar()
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
                databuscar.DataSource = NVehiculo.sp_Vehiculo_Listar(texto, campo, estado);
                if (databuscar.DataSource != null)
                {

                    databuscar.Columns["Codigo"].Visible = false;
                    databuscar.Columns["Fecha_Registro"].Visible = false;
                    databuscar.Columns["CodigoTipoVehiculo"].Visible = false;
                    databuscar.Columns["Tipo_Vehiculo"].Visible = false;
                   
                    databuscar.Columns["Estado"].Width = 100;
                    databuscar.Columns["Marca"].Width = 200;
                    databuscar.Columns["Descripcion"].Width = 200;
                    databuscar.Columns["Precio Bs"].Width = 100;
                    databuscar.Columns["Color"].Width = 100;
                }
                labelRegistros.Text = "Numero de registros: " + databuscar.Rows.Count.ToString();
            }
            catch (Exception)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }
        }

        private void FrmRequisitos_Buscar_Load(object sender, EventArgs e)
        {
            DataListar("", "Codigo", "Todos");
            cbCampo.Text = "Chasis";
            cbEstado.Text = "Todos";
        }



        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmVehiculo_Registrar obj5 = FrmVehiculo_Registrar.GetInstancia();
                obj5.cargarTipoVehiculos();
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
                    FrmVehiculo_Registrar obj8 = FrmVehiculo_Registrar.GetInstancia();
                    obj8.cargarTipoVehiculos();
                    obj8.FuncioConsulta(databuscar.CurrentRow);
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

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (databuscar.CurrentRow != null)
                {
                    if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Deshabilitado")
                    {
                        FrmVehiculo_Registrar obj8 = FrmVehiculo_Registrar.GetInstancia();
                        obj8.cargarTipoVehiculos();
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
                    if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Deshabilitado" || databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Habilitado")
                    {
                        FrmVehiculo_Registrar obj8 = FrmVehiculo_Registrar.GetInstancia();
                        obj8.cargarTipoVehiculos();
                        obj8.FuncionCambioEstado(databuscar.CurrentRow);
                        obj8.ShowDialog();
                    }
                    else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Credito")
                    {
                        this.Alert("El vehiculo seleccinado\ntiene un credito vigente.", frmAlert.alertTypeEnum.Info);
                    }
                    else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Solicitado")
                    {
                        this.Alert("El vehiculo seleccinado\ntiene una solicitud vigente.", frmAlert.alertTypeEnum.Info);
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
                    FrmVehiculo_Registrar obj8 = FrmVehiculo_Registrar.GetInstancia();
                    obj8.cargarTipoVehiculos();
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
                obj.tituloReporte("VEHICULOS");
                obj.ReporteMostrar = "Vehiculo";
                obj.FiltroPor("Chasis,Marca,Modelo,Color");
                obj.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void OcultarMenu()
        {
            menuStrip1.Visible = false;
        }


        private void databuscar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (FrmSolicitud_Registrar.instancia != null)
                {
                    if (databuscar.CurrentRow != null)
                    {
                        if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Habilitado")
                        {
                            FrmSolicitud_Registrar obj = FrmSolicitud_Registrar.GetInstancia();
                            obj.cargarMoto(databuscar.CurrentRow);
                            this.Close();
                        }
                        else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Credito")
                        {
                            this.Alert("El vehiculo seleccionado\ntiene un credito vigente.", frmAlert.alertTypeEnum.Info);
                        }
                        else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Deshabilitado")
                        {
                            this.Alert("El vehiculo seleccionado\nesta deshabilitado.", frmAlert.alertTypeEnum.Info);
                        }
                        else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Solicitado")
                        {
                            this.Alert("El vehiculo seleccionado\ntiene una solicitud vigente.", frmAlert.alertTypeEnum.Info);
                        }
                    }
                    else
                    {
                        this.Alert("Deve seleccionar un registro.", frmAlert.alertTypeEnum.Info);
                    }
                }


                if (FrmCredito_PlanPago_Registrar.instancia != null)
                {

                    if (databuscar.CurrentRow != null)
                    {
                        if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Habilitado")
                        {
                            FrmCredito_PlanPago_Registrar obj = FrmCredito_PlanPago_Registrar.GetInstancia();

                            obj.cargarMoto(databuscar.CurrentRow);
                            this.Close();
                        }
                        else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Credito")
                        {
                            this.Alert("El vehiculo seleccionado\ntiene un credito vigente.", frmAlert.alertTypeEnum.Info);
                        }
                        else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Solicitado")
                        {
                            this.Alert("El vehiculo seleccionado\ntiene una solicitud vigente.", frmAlert.alertTypeEnum.Info);
                        }
                        else
                        {
                            this.Alert("El vehiculo seleccionado\nesta deshabilitado.", frmAlert.alertTypeEnum.Info);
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
                        case "veh_01":
                            nuevoToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "veh_02":
                            editarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "veh_03":
                            cambioDeEstadoToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "veh_04":
                            panel2.Visible = (item["Estado"].ToString() == "S" ? true : false); //Busqueda.
                            break;
                        case "veh_05":
                            eliminarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "veh_06":
                            consultarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "veh_07":
                            informesToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                    }

                    if (item["CodigoFuncion"].ToString() == "veh_07")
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
