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
    public partial class FrmTipoCredito_Buscar : Form
    {
        public static FrmTipoCredito_Buscar instancia;
        public static FrmTipoCredito_Buscar GetInstancia() 
        {
            if (instancia == null)
                instancia = new FrmTipoCredito_Buscar();
            return instancia;
        }
        public FrmTipoCredito_Buscar()
        {
            InitializeComponent();
        }

        public void OcultarMenu()
        {
            menuStrip1.Visible = false;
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
                databuscar.DataSource = NTipoCredito.sp_TipoCredito_Listar(texto, campo, estado);
                if (databuscar.DataSource != null)
                {
                    if (databuscar.Rows.Count > 0)
                    {
                        databuscar.Columns["Fecha_Registro"].Visible = false;

                        databuscar.Columns["Codigo"].Width = 70;
                        databuscar.Columns["Estado"].Width = 100;
                        databuscar.Columns["Nombre"].Width = 350;
                    }

                    labelRegistros.Text = "Numero de registros: " + databuscar.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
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
                FrmTipoCredito_Registrar obj5 = FrmTipoCredito_Registrar.GetInstancia();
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
                    FrmTipoCredito_Registrar obj8 = FrmTipoCredito_Registrar.GetInstancia();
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
                        FrmTipoCredito_Registrar obj8 = FrmTipoCredito_Registrar.GetInstancia();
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
                    FrmTipoCredito_Registrar obj8 = FrmTipoCredito_Registrar.GetInstancia();
                        obj8.FuncionCambioEstado(databuscar.CurrentRow);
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

        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (databuscar.CurrentRow != null)
                {
                    FrmTipoCredito_Registrar obj8 = FrmTipoCredito_Registrar.GetInstancia();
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
                obj.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void databuscar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //try
            //{
            //    if (FrmSolicitud_Registrar.instancia != null)
            //    {

            //        if (databuscar.CurrentRow != null)
            //        {
            //            if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Habilitado")
            //            {
            //                FrmSolicitud_Registrar obj = FrmSolicitud_Registrar.GetInstancia();

            //                obj.CargarTipoCredito(databuscar.CurrentRow.Cells["Nombre"].Value.ToString(), databuscar.CurrentRow.Cells["Codigo"].Value.ToString());
            //                this.Close();
            //            }
            //            else
            //            {
            //                this.Alert("El registro seleccionado\nEsta deshabilitado", frmAlert.alertTypeEnum.Info);
            //            }
            //        }
            //        else
            //        {
            //            this.Alert("Deve seleccionar un registro.", frmAlert.alertTypeEnum.Info);
            //        }
            //    }


            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
        }
    }
}
