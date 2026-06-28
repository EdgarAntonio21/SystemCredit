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
    public partial class FrmPersona_Buscar : Form
    {
        public static FrmPersona_Buscar instancia;
        public static FrmPersona_Buscar GetInstancia() 
        {
            if (instancia == null)
                instancia = new FrmPersona_Buscar();
            return instancia;
        }

        string solicitante;

        public string Solicitante { get => solicitante; set => solicitante = value; }

        public FrmPersona_Buscar()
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
                databuscar.DataSource = NPersona.sp_Persona_Listar(texto, campo, estado);
                if (databuscar.DataSource != null)
                {
                    //if (databuscar.Rows.Count > 0)
                    //{
                    databuscar.Columns["Fecha_Registro"].Visible = false;
                    //databuscar.Columns["NACIONALIDAD"].Visible = false;
                    //databuscar.Columns["SEXO"].Visible = false;
                    databuscar.Columns["EXTENCION"].Visible = false;
                    databuscar.Columns["LUGAR"].Visible = false;
                   // databuscar.Columns["OBSERVACION"].Visible = false;
                    databuscar.Columns["WASAP"].Visible = false;

                    databuscar.Columns["CODIGO"].Width = 70;
                    databuscar.Columns["ESTADO"].Width = 100;

                    //}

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
                FrmPersona_Registrar obj5 = FrmPersona_Registrar.GetInstancia();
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
                    FrmPersona_Registrar obj8 = FrmPersona_Registrar.GetInstancia();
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
                        FrmPersona_Registrar obj8 = FrmPersona_Registrar.GetInstancia();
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
                    if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Habilitado")
                    {
                        FrmPersona_Registrar obj8 = FrmPersona_Registrar.GetInstancia();
                        obj8.FuncionCambioEstado(databuscar.CurrentRow);
                        obj8.ShowDialog();
                    }
                    else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Credito")
                    {
                        this.Alert("La persona seleccionada\ntiene un credito vigente.", frmAlert.alertTypeEnum.Info);

                    }
                    else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Garante")
                    {
                        this.Alert("La persona seleccionada\nes un garante de credito.", frmAlert.alertTypeEnum.Info);

                    }
                    else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Solicitante")
                    {
                        this.Alert("La persona seleccionada\ntiene una solicitud vigente.", frmAlert.alertTypeEnum.Info);

                    }
                    else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Deshabilitado")
                    {
                        FrmPersona_Registrar obj8 = FrmPersona_Registrar.GetInstancia();
                        obj8.FuncionCambioEstado(databuscar.CurrentRow);
                        obj8.ShowDialog();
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
                obj.tituloReporte("CLIENTES - GARANTES");
                obj.ReporteMostrar = "Persona";
                obj.FiltroPor("Nombre,Apellido,CI.,Codigo");
                obj.FiltroEstado("Todos,Habilitado,Deshabilitado,Credito,Garante,Solicitante");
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
                if (FrmSolicitud_Registrar.instancia != null)
                {
                    if (databuscar.CurrentRow != null)
                    {
                        if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Habilitado")
                        {
                            if (this.Solicitante == "cliente")
                            {
                                string nombreCompleto = databuscar.CurrentRow.Cells["NOMBRES"].Value.ToString() + " " + databuscar.CurrentRow.Cells["APELLIDOS"].Value.ToString();
                             
                                FrmSolicitud_Registrar obj = FrmSolicitud_Registrar.GetInstancia();
                                obj.CargarCliente(nombreCompleto, databuscar.CurrentRow.Cells["CELULAR"].Value.ToString(), databuscar.CurrentRow.Cells["CODIGO"].Value.ToString());
                                this.Close();
                            }
                            else if (this.Solicitante == "garante")
                            {
                                FrmSolicitud_Registrar obj = FrmSolicitud_Registrar.GetInstancia();

                                if (obj.ValidarGarantes(databuscar.CurrentRow.Cells["CODIGO"].Value.ToString()))
                                {
                                    //string nombreCompleto = databuscar.CurrentRow.Cells["NOMBRES"].Value.ToString() + " " + databuscar.CurrentRow.Cells["APELLIDOS"].Value.ToString();
                                    obj.CargarGarante(databuscar.CurrentRow);
                                    this.Close();
                                }
                                
                              
                            }
                        }
                        else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Garante")
                        {                     
                            this.Alert("El registro seleccionado\nesta registrado como garante.", frmAlert.alertTypeEnum.Info);
                        }
                        else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Solicitante")
                        {
                            this.Alert("El registro seleccionado\nesta registrado como solicitante.", frmAlert.alertTypeEnum.Info);
                        }
                        else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Deshabilitado")
                        {
                            this.Alert("El registro seleccionado\nesta deshabilitado.", frmAlert.alertTypeEnum.Info);
                        }
                        else if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Credito")
                        {
                            this.Alert("El registro seleccionado\nesta registrado con un credito vigente.", frmAlert.alertTypeEnum.Info);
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
                        case "cli_01":
                            nuevoToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "cli_02":
                            editarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "cli_03":
                            cambioDeEstadoToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "cli_04":
                            panel2.Visible = (item["Estado"].ToString() == "S" ? true : false); //Busqueda.
                            break;
                        case "cli_05":
                            eliminarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "cli_06":
                            consultarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "cli_07":
                            informesToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                    }

                    if (item["CodigoFuncion"].ToString() == "cli_07")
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
