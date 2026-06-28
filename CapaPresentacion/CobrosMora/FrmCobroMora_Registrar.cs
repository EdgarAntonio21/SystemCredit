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
    public partial class FrmCobroMora_Registrar : Form
    {
        public static FrmCobroMora_Registrar instancia;
        string resp;
        DataTable dataAux;
        private string CodigoPlanPago;
        //private int idCliente;
        // private int idDetallepago;
        //private string saldo;
        // private int idUsuario;
        // private int idCaja;
        //private int interes;
        //private string categoria;
        //private string pagaMora;
        private string ci;
        private string nombre;
        private string apellido;
        DataGridView CuotasDetalle;

        public static FrmCobroMora_Registrar GetInstancia()
        {
            if (instancia == null)
                instancia = new FrmCobroMora_Registrar();
            return instancia;
        }
        public FrmCobroMora_Registrar()
        {
            InitializeComponent();
        }

        private void FrmRequisitos_Registrar_FormClosed(object sender, FormClosedEventArgs e)
        {
            instancia = null;
        }


        void mensajeOK(string men)
        {
            MessageBox.Show(men, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        void mensajeError(string men)
        {
            MessageBox.Show(men, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        void mensajeAdvertencia(string men)
        {
            MessageBox.Show(men, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }


        public void CargarDatos(string CodigoPlanPago,  string ci, string nombre, string apellido, string MontoTotal, DataGridView CuotasDetalle)
        {
            this.CodigoPlanPago = CodigoPlanPago;
            //this.idCliente = idCliente;
            //this.idDetallepago = idDetellePago;
            //this.saldo = saldo;
            //this.idUsuario = idUsuario;
            labelCuota.Text = MontoTotal;
            this.ci = ci;
            this.nombre = nombre;
            this.apellido = apellido;

            this.CuotasDetalle = CuotasDetalle;

            //this.categoria = categoria;
            //this.interes = interes;

            //this.idCaja = idCaja;
        }

        bool ValidarCampos()
        {
            bool valorRetorno = false;

            // 1.- Validamos que el pago sea correcto.
            decimal cuota = Convert.ToDecimal(labelCuota.Text);
            decimal pagoCon = Convert.ToDecimal(txtPagoCon.Text);
            decimal resultado = (pagoCon - cuota);
            if (resultado >= 0)
            {
                valorRetorno = true;
            }
            else
            {
                mensajeAdvertencia("Pago insuficiente. Pague la cantidad que es.");
                valorRetorno = false;
                return false;
            }




            // 2.- Validamos el campo recibo.
            if (txtReciboPlanPago.Text != "" && txtReciboPlanPago.Text != "0")
            {
                valorRetorno = true;
            }
            else
            {
                mensajeAdvertencia("Deve de ingresar el numero de Recibo.");
                valorRetorno = false;
                return false;
            }
            return valorRetorno;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

   
     
       
      

        public void Alert(string msg, frmAlert.alertTypeEnum type)
        {
            frmAlert f = new frmAlert();
            f.setAlert(msg, type);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidarCampos())
                {
                    if (MessageBox.Show("Se registrara el cobro.!!\nConfirme la accion.", "Aviso", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
                    {
                        decimal pagoCon = Convert.ToDecimal(txtPagoCon.Text);
                        decimal cambio = Convert.ToDecimal(labelCambio.Text);
                        decimal montoCuota = 0;
                        decimal montoMora = 0;

                        //Obtiene el subTotal de la cuota y de la mora.
                        foreach (DataGridViewRow fila in this.CuotasDetalle.Rows)
                        {
                            montoCuota += Convert.ToDecimal(fila.Cells["DataCuota"].Value);
                            montoMora += Convert.ToDecimal(fila.Cells["DataPagoMora"].Value);
                        }

                        resp = NCobroMora.sp_PagoCredito_Registrar(this.CodigoPlanPago, Program.CodigoUsuario ,Program.CodigoAbrirCaja,  txtReciboPlanPago.Text,Convert.ToDecimal(labelCuota.Text), pagoCon, cambio, this.ci, this.nombre, this.apellido, montoCuota, montoMora,  this.CuotasDetalle);

                        if (resp == "ok")
                        {                        
                            this.Alert("La operacion se realizo correctamente.", frmAlert.alertTypeEnum.Success);

                            FrmCobroMora_Buscar obj7 = FrmCobroMora_Buscar.GetInstancia();
                            obj7.DataListar("", "Codigo", "Todos");

                            FrmCobroMora_Vencido_Registrar obj8 = FrmCobroMora_Vencido_Registrar.GetInstancia();
                            obj8.Close();

                            this.Close();
                         
                        }
                        else
                        {
                            this.Alert(resp, frmAlert.alertTypeEnum.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

     

        private void FrmRequisitos_Registrar_Load(object sender, EventArgs e)
        {
         
        }

        private void txtReciboPlanPago_Leave(object sender, EventArgs e)
        {
            if (txtReciboPlanPago.Text == "")
            {
                errorProvider1.SetError(txtReciboPlanPago, "Ingrese en numero de recibo.");
                txtReciboPlanPago.Text = "0";
            }
            else
            {
                errorProvider1.Clear();
            }
        }

        private void txtPagoCon_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtPagoCon.Text == "")
                {
                    txtPagoCon.Text = "0";
                    labelCambio.Text = "0";
                    txtPagoCon.Select(0, txtPagoCon.Text.Length);
                }
                else
                {
                    decimal cuota = Convert.ToDecimal(labelCuota.Text);
                    decimal pagoCon = Convert.ToDecimal(txtPagoCon.Text);

                    labelCambio.Text = (pagoCon - cuota).ToString();
                }
            }
            catch (Exception ex)
            {
                mensajeError(ex.Message);
            }
        }

        private void txtPagoCon_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsDigit(e.KeyChar))
            {
                e.Handled = false;// No lo controla.
            }
            else if (Char.IsControl(e.KeyChar) || e.KeyChar == (char)46)
            {
                e.Handled = false;
            }
            
        }

        private void txtReciboPlanPago_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsDigit(e.KeyChar))
            {
                e.Handled = false;// No lo controla.
            }
            else if (Char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else if (Char.IsSeparator(e.KeyChar))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true; // Lo controla.
            }
        }

        private void txtPagoCon_Leave(object sender, EventArgs e)
        {
            if (txtPagoCon.Text == "")
            {
                errorProvider1.SetError(txtPagoCon, "Ingrese el pago del cliente.");
                txtPagoCon.Text = "0";
            }
            else
            {
                errorProvider1.Clear();
            }
        }
    }
}
