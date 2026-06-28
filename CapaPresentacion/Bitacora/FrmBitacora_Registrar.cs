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
    public partial class FrmBitacora_Registrar : Form
    {
        public static FrmBitacora_Registrar instancia;
        string resp;
        string nombreDelArchivo;
        public static FrmBitacora_Registrar GetInstancia()
        {
            if (instancia == null)
                instancia = new FrmBitacora_Registrar();
            return instancia;
        }
        public FrmBitacora_Registrar()
        {
            InitializeComponent();
        }

        private void FrmRequisitos_Registrar_FormClosed(object sender, FormClosedEventArgs e)
        {
            instancia = null;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
     
        public void FuncioConsulta(DataGridViewRow fila) 
        {
            try
            {
                LabelMensaje.Text = "CONSULTA";

                txtCodigoBakcup.Text = fila.Cells["Codigo"].Value.ToString();
                txtUsuario.Text = fila.Cells["Funcionario"].Value.ToString();
                txtCargo.Text = fila.Cells["Cargo"].Value.ToString();
                txtIP.Text = fila.Cells["Direccion IP"].Value.ToString();
                txtTabla.Text = fila.Cells["Tabla"].Value.ToString();
                txtAccion.Text = fila.Cells["Accion"].Value.ToString();
                txtNroRegistro.Text = fila.Cells["Nro_Registro"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();

                labelFecha.Text = fila.Cells["Fecha"].Value.ToString();
                labelFecha.Visible = true;
                labelFechaTexto.Visible = true;

                //txtEstado.Visible = true;
                //label3.Visible = true;
                btnCancelar.Text = "Cerrar";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        public void Alert(string msg, frmAlert.alertTypeEnum type)
        {
            frmAlert f = new frmAlert();
            f.setAlert(msg, type);
        }

       
      

        private void FrmRequisitos_Registrar_Load(object sender, EventArgs e)
        {
          
        }

    
    }
}
