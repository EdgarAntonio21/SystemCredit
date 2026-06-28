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
    public partial class FrmArqueoCaja_Registrar : Form
    {
        public static FrmArqueoCaja_Registrar instancia;
        string resp;
        DataTable dataAux;
        public static FrmArqueoCaja_Registrar GetInstancia()
        {
            if (instancia == null)
                instancia = new FrmArqueoCaja_Registrar();
            return instancia;
        }
        public FrmArqueoCaja_Registrar()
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

      public  void sp_ArqueoCaja_CajaAbierta(string CodigoAbrirCaja) 
        {
            try
            {
                try
                {
                    dataAux = NArqueoCaja.sp_ArqueoCaja_CajaAbierta(CodigoAbrirCaja);

                    if (dataAux.Rows.Count > 0)
                    {
                        txtCodigoAbrirCaja.Text = dataAux.Rows[0]["CodigoAbrirCaja"].ToString();
                        txtCodigoCaja.Text = dataAux.Rows[0]["CodigoCaja"].ToString();
                        txtCaja.Text = dataAux.Rows[0]["Caja"].ToString().Trim();
                        

                        //Obtenemos el saldo Inicial de caja.
                        if (dataAux.Rows[0]["Monto_Inicial"].ToString() == "")
                        {
                            txtSaldoInicial.Value = 0;
                        }
                        else
                        {
                            txtSaldoInicial.Value = Convert.ToDecimal(dataAux.Rows[0]["Monto_Inicial"]);
                        }


                        //Obtenemos las Moras.
                        if (dataAux.Rows[0]["MontoMora"].ToString() == "")
                        {
                            txtPagoMoras.Value = 0;
                        }
                        else
                        {
                            txtPagoMoras.Value = Convert.ToDecimal(dataAux.Rows[0]["MontoMora"]);
                        }


                        //Obtenemos los Egresos.
                        if (dataAux.Rows[0]["Egresos"].ToString() == "")
                        {
                            txtEgresos.Value = 0;
                        }
                        else
                        {
                            txtEgresos.Value = Convert.ToDecimal(dataAux.Rows[0]["Egresos"]);
                        }

                        //Obtenemos los Cobros de cuotas.
                        if (dataAux.Rows[0]["MontoCuotas"].ToString() == "")
                        {
                            txtPagoCuotas.Value = 0;
                        }
                        else
                        {
                            txtPagoCuotas.Value = Convert.ToDecimal(dataAux.Rows[0]["MontoCuotas"]);
                        }


                        ObtenerSaldoTotal();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        
        }


        void ObtenerSaldoTotal() 
        {
            decimal sumaTotal = 0;
            try
            {
                sumaTotal += txtSaldoInicial.Value;
                sumaTotal -= txtEgresos.Value;
                sumaTotal += txtPagoCuotas.Value;
                sumaTotal += txtPagoMoras.Value;

                txtSaldoTotal.Value = sumaTotal;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        bool validarDatos() 
        {
            bool valor = true;

            if (txtCaja.Text == "")
            {
                valor = false;
                errorProvider1.SetError(txtCaja, "Debe seleccionar el numero de caja.");
            }

            return valor;
        }



        public void FuncioConsulta(DataGridViewRow fila) 
        {
            try
            {
                LabelMensaje.Text = "CONSULTA";

                txtCodigoCaja.Text = fila.Cells["CodigoCaja"].Value.ToString();
                txtCodigoCerrarCaja.Text = fila.Cells["Codigo"].Value.ToString();
                txtCodigoAbrirCaja.Text = fila.Cells["CodigoAbrirCaja"].Value.ToString();


                txtCaja.Text= fila.Cells["Caja"].Value.ToString();
                txtUsuario.Text = Program.UsuarioNombreCompleto;//fila.Cells["Codigo_Usuario"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();
                
                labelFecha.Text = fila.Cells["Fecha de cierre"].Value.ToString();
                labelFecha.Visible = true;
                labelFechaTexto.Visible = true;


                txtComentario.Text = fila.Cells["Descripcion"].Value.ToString();
                txtSaldoInicial.Text = fila.Cells["Monto inicial"].Value.ToString();
                txtEgresos.Text = fila.Cells["Egresos"].Value.ToString();
                txtPagoCuotas.Text = fila.Cells["Cobros por cuotas"].Value.ToString();
                txtPagoMoras.Text = fila.Cells["Cobros por moras"].Value.ToString();
                txtSaldoTotal.Text = fila.Cells["Monto total"].Value.ToString();

                txtEstado.Visible = true;
                label3.Visible = true;

                btnRegistrar.Visible = false;
                btnCancelar.Text = "Cerrar";

                txtComentario.ReadOnly = true;
                txtCaja.Enabled = false;

                label7.Visible = true;
                labelFecha.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

      
        string CambioEstado() 
        {
            string valor = "N/A";
            if (txtEstado.Text == "Habilitado")
                valor ="Deshabilitado";
            else if (txtEstado.Text == "Deshabilitado")
                valor = "Habilitado";
            return valor;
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
                if (btnRegistrar.Text == "Registrar")
                {
                    if (validarDatos())
                    {
                        resp = NArqueoCaja.sp_Caja_Cerrar(Convert.ToInt32(txtCodigoAbrirCaja.Text), Program.CodigoUsuario, txtEgresos.Value, txtPagoCuotas.Value, txtSaldoInicial.Value,  txtSaldoTotal.Value,txtComentario.Text, txtPagoMoras.Value);

                        if (resp == "ok")
                        {
                            Program.CodigoAbrirCaja = ""; //borra el valor del CodigoAbrirCaja.
                            FrmArqueoCaja_Buscar obj = FrmArqueoCaja_Buscar.GetInstancia();
                            obj.DataListar("", "Codigo", "Todos");

                            this.Alert("Se registro correctamente.", frmAlert.alertTypeEnum.Success);

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show(resp);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void validarAperturaCaja()
        {
            try
            {
                if (Program.CodigoAbrirCaja.Trim() == "") // La caja esta cerrada.
                {
                    labelMensaje2.Visible = true;
                    btnRegistrar.Visible = false;
                    groupContenedor.Enabled = false;
                }
                else //Caja Abierta.
                {
                    sp_ArqueoCaja_CajaAbierta(Program.CodigoAbrirCaja);
                    txtUsuario.Text = Program.UsuarioNombreCompleto;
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

        private void cbNumeroCaja_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void txtComentario_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!(char.IsLetterOrDigit(e.KeyChar)) && !(char.IsWhiteSpace(e.KeyChar)) && (e.KeyChar != (char)Keys.Back))
                {
                    e.Handled = true;
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
