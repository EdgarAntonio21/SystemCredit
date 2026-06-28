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
    public partial class FrmEntregaVehiculo_Buscar : Form
    {
        public static FrmEntregaVehiculo_Buscar instancia;
        public static FrmEntregaVehiculo_Buscar GetInstancia() 
        {
            if (instancia == null)
                instancia = new FrmEntregaVehiculo_Buscar();
            return instancia;
        }
        public FrmEntregaVehiculo_Buscar()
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
                databuscar.DataSource = NEntregaVehiculo.sp_EntregaVehiculo_Listar(texto, campo, estado);

                if (databuscar.DataSource != null)
                {
                    databuscar.Columns["Codigo_Vehiculo"].Visible = false;
                    databuscar.Columns["Codigo_Entrega"].Visible = false;
                    databuscar.Columns["CodigoContrato"].Visible = false;

                    databuscar.Columns["Descripcion"].Visible = false;
                    databuscar.Columns["Direccion"].Visible = false;

                    databuscar.Columns["Marca"].Visible = false;
                    databuscar.Columns["Color"].Visible = false;
                    databuscar.Columns["Placa"].Visible = false;
                    databuscar.Columns["Chasis"].Visible = false;
                    databuscar.Columns["Modelo"].Visible = false;
                    databuscar.Columns["Precio"].Visible = false;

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
                FrmEntregaVehiculo_Registrar obj5 = FrmEntregaVehiculo_Registrar.GetInstancia();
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
                    FrmEntregaVehiculo_Registrar obj8 = FrmEntregaVehiculo_Registrar.GetInstancia();
                   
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
                    if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Deshabilitado" || databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Anulado")
                    {
                        FrmEntregaVehiculo_Registrar obj8 = FrmEntregaVehiculo_Registrar.GetInstancia();
                        obj8.FuncionEliminar(databuscar.CurrentRow);
                        //new PopupEffect.transparentBg(this, obj8);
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
                    FrmEntregaVehiculo_Registrar obj8 = FrmEntregaVehiculo_Registrar.GetInstancia();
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
            //try
            //{
            //    if (databuscar.CurrentRow != null)
            //    {
            //        FrmEntregaVehiculo_Registrar obj8 = FrmEntregaVehiculo_Registrar.GetInstancia();
            //        obj8.FuncionEditar(databuscar.CurrentRow);
            //        //new PopupEffect.transparentBg(this, obj8);
            //        obj8.ShowDialog();
            //    }
            //    else
            //    {
            //        this.Alert("Debe de seleccionar un registro.", frmAlert.alertTypeEnum.Info);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            //}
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
                obj.tituloReporte("ENTREGA DE VEHICULOS");
                obj.ReporteMostrar = "EntregaVehiculo";
                obj.FiltroPor("Nombre,Nro. Credito,Chasis");
                obj.FiltroEstado("Todos,Entregado,Anulado");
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
                //if (FrmCredito_Registrar.instancia != null)
                //{

                //    if (databuscar.CurrentRow != null)
                //    {
                //        if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Habilitado")
                //        {
                //            FrmCredito_Registrar obj = FrmCredito_Registrar.GetInstancia();

                //            obj.cargarMoto(databuscar.CurrentRow);
                //            this.Close();
                //        }
                //        else
                //        {
                //            this.Alert("El registro seleccionado\nEsta deshabilitado", frmAlert.alertTypeEnum.Info);
                //        }
                //    }
                //    else
                //    {
                //        this.Alert("Deve seleccionar un registro.", frmAlert.alertTypeEnum.Info);
                //    }
                //}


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
                        else
                        {
                            this.Alert("El registro seleccionado\nEsta deshabilitado", frmAlert.alertTypeEnum.Info);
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
                        case "ent_01":
                            nuevoToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        //case "ent_02":
                        //    editarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                        //    break;
                        case "ent_03":
                            cambioDeEstadoToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "ent_04":
                            panel2.Visible = (item["Estado"].ToString() == "S" ? true : false); //Busqueda.
                            break;
                        case "ent_05":
                            eliminarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "ent_06":
                            consultarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "ent_07":
                            informesToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                    }

                    if (item["CodigoFuncion"].ToString() == "ent_07")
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
