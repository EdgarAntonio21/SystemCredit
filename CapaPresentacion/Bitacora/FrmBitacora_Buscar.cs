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
    public partial class FrmBitacora_Buscar : Form
    {
        public static FrmBitacora_Buscar instancia;
        public static FrmBitacora_Buscar GetInstancia() 
        {
            if (instancia == null)
                instancia = new FrmBitacora_Buscar();
            return instancia;
        }
        public FrmBitacora_Buscar()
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
        public void DataListar(string texto, string campo, string estado, DateTime fechainicio, DateTime fechafin)
        {
            try
            {
                databuscar.DataSource = NBitacora.sp_Bitacora_Listar(texto, campo, estado, fechainicio, fechafin);
                
                if (databuscar.DataSource != null)
                {
                    databuscar.Columns["Codigo"].Visible = false;
                    databuscar.Columns["CodigoUsuario"].Visible = false;
                    databuscar.Columns["Estado"].Visible = false;
                   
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
                DataListar("", "Codigo", "Todos", dateDe.Value, dateHasta.Value);//No cuenta el valor de los DateTime.
                cbCampo.Text = "Nombre";
                cbEstado.Text = "Todos";

                //Obteniendo el primer dia del mes.
                dateDe.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }



        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmBackup_Registrar obj5 = FrmBackup_Registrar.GetInstancia();
            obj5.ShowDialog();
        }

        private void consultarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (databuscar.CurrentRow != null)
                {
                   FrmBitacora_Registrar obj8 = FrmBitacora_Registrar.GetInstancia();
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

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (cbCampo.Text != "" && cbEstado.Text != "")
            {
                DataListar(txtTexto.Text, cbCampo.Text, cbEstado.Text, dateDe.Value, dateHasta.Value);
            }
           
        }

        private void informesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Frm_Reporte_Filtrar obj = Frm_Reporte_Filtrar.GetInstancia();
                obj.tituloReporte("BITACORA");
                obj.ReporteMostrar = "Bitacora";
                obj.FiltroPor("Nombre,Apellido");
                obj.FiltroEstado("Todos");
                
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
                    if (FrmBitacora_Registrar.instancia != null)
                    {   
                            FrmBitacora_Registrar obj = FrmBitacora_Registrar.GetInstancia();
                            obj.FuncioConsulta(databuscar.CurrentRow);
                            this.Close();   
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



        /*##########################################  LOGIN  ############################################*/

        public void validarPermisos(DataTable tabla) 
        {
            try
            {
                foreach (DataRow item in tabla.Rows)
                {
                    string valor = item["Estado"].ToString();
                    switch (item["CodigoFuncion"])
                    {
                       
                        case "bit_04":
                            panel2.Enabled = (item["Estado"].ToString() == "S" ? true : false); //Busqueda.
                            break;
                        case "bit_06":
                            consultarToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;
                        case "bit_07":
                            informesToolStripMenuItem.Visible = (item["Estado"].ToString() == "S" ? true : false);
                            break;                     
                    }

                    if (item["CodigoFuncion"].ToString() == "bit_07")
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
