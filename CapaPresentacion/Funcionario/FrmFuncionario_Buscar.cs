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
    public partial class FrmFuncionario_Buscar : Form
    {
        public static FrmFuncionario_Buscar instancia;
        public static FrmFuncionario_Buscar GetInstancia() 
        {
            if (instancia == null)
                instancia = new FrmFuncionario_Buscar();
            return instancia;
        }

        string solicitante;

        public string Solicitante { get => solicitante; set => solicitante = value; }

        public FrmFuncionario_Buscar()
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
                databuscar.DataSource = NFuncionario.sp_Funcionario_Listar(texto, campo, estado);
                if (databuscar.DataSource != null)
                {
                    //if (databuscar.Rows.Count > 0)
                    //{
                        databuscar.Columns["Fecha_Registro"].Visible = false;
                       // databuscar.Columns["NACIONALIDAD"].Visible = false;
                      //  databuscar.Columns["SEXO"].Visible = false;
                        databuscar.Columns["EXTENCION"].Visible = false;
                        databuscar.Columns["LUGAR"].Visible = false;
                        //databuscar.Columns["OBSERVACION"].Visible = false;
                       // databuscar.Columns["CARGO"].Visible = false;
                        databuscar.Columns["WASAP"].Visible = false;
                        databuscar.Columns["CODIGO_CARGO"].Visible = false;

                        databuscar.Columns["CODIGO"].Width = 70;
                        databuscar.Columns["ESTADO"].Width = 100; 

                    //}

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
                FrmFuncionario_Registrar obj5 = FrmFuncionario_Registrar.GetInstancia();
                obj5.cargarCargos();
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
                    FrmFuncionario_Registrar obj8 = FrmFuncionario_Registrar.GetInstancia();
                    obj8.cargarCargos();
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
                        FrmFuncionario_Registrar obj8 = FrmFuncionario_Registrar.GetInstancia();
                        obj8.cargarCargos();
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
                    FrmFuncionario_Registrar obj8 = FrmFuncionario_Registrar.GetInstancia();
                   obj8.cargarCargos();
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
                    FrmFuncionario_Registrar obj8 = FrmFuncionario_Registrar.GetInstancia();
                    obj8.cargarCargos();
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
                Frm_Reporte_Filtrar_1 obj = Frm_Reporte_Filtrar_1.GetInstancia();
                obj.tituloReporte("FUNCIONARIOS");
                obj.ReporteMostrar = "Funcionario";
                obj.FiltroPor("Nombre,Apellido,CI.,Codigo");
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
                

                if (FrmUsuario_Registrar.instancia != null) 
                {
                    FrmUsuario_Registrar obj = FrmUsuario_Registrar.GetInstancia();

                    if (databuscar.CurrentRow != null)
                    {
                        if (databuscar.CurrentRow.Cells["Estado"].Value.ToString() == "Habilitado")
                        {
                            if (obj.validarFuncionario(databuscar.CurrentRow.Cells["CODIGO"].Value.ToString()))//Vacio no tiene un cargoRegistrado.
                            {
                                
                                obj.CargarFuncionario(databuscar.CurrentRow);
                                this.Close();
                            }
                            else
                            {
                                this.Alert("El funcionario ya tiene un usuario registrado", frmAlert.alertTypeEnum.Info);
                            }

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
                        case "fun_01":
                            nuevoToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "fun_02":
                            editarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "fun_03":
                            cambioDeEstadoToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "fun_04":
                            panel2.Visible = (item["Estado"].ToString() == "S" ? true : false); //Busqueda.
                            break;
                        case "fun_05":
                            eliminarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "fun_06":
                            consultarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "fun_07":
                            informesToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                    }

                    if (item["CodigoFuncion"].ToString() == "fun_07")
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
