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
using System.IO;
namespace CapaPresentacion
{
    public partial class FrmSolicitud_Registrar : Form
    {
        public static FrmSolicitud_Registrar instancia;
        string resp;
        FileInfo objFileInfo;
        public static FrmSolicitud_Registrar GetInstancia()
        {
            if (instancia == null)
                instancia = new FrmSolicitud_Registrar();
            return instancia;
        }
        public FrmSolicitud_Registrar()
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


        public bool ValidarGarantes(string codigoPersona) 
        {
            bool valor = true;
            try
            {
                if (txtCodCliente.Text == codigoPersona)
                {
                    valor = false;
                    this.Alert("La persona esta seleccionado como cliente.", frmAlert.alertTypeEnum.Info);
                }
                else 
                {
                    foreach (DataGridViewRow fila in dataGarante.Rows)
                    {
                        if (fila.Cells["DataCodigoGarante"].Value.ToString() == codigoPersona)
                        {
                            valor = false;
                            this.Alert("La persona esta seleccionado como garante.", frmAlert.alertTypeEnum.Info);
                        }
                    }
                }
                
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return valor;
        }


        public void CargarCliente(string nombreCompleto, string cel,  string codigo)
        {
            txtCodCliente.Text = codigo;
            textBox1.Text = cel;
            txtNombre.Text = nombreCompleto;
        }


        public void CargarGarante(DataGridViewRow fila)
        {
            try
            {
                dataGarante.Rows.Add(
                fila.Cells["CODIGO"].Value.ToString(),//CodigoGarante.
                fila.Cells["NOMBRES"].Value.ToString() + " " + fila.Cells["APELLIDOS"].Value.ToString(),
                fila.Cells["NRO. DOCUMENTO"].Value.ToString(),
                fila.Cells["CELULAR"].Value.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
           
        }


        public void cargarMoto(DataGridViewRow fila)
        {
            try
            {
                txtCodMoto.Text = fila.Cells["Codigo"].Value.ToString();

                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                txtColor.Text = fila.Cells["Color"].Value.ToString();
                txtPlaca.Text = fila.Cells["Matricula"].Value.ToString();
                txtPrecio.Value = Convert.ToDecimal(fila.Cells["Precio Bs"].Value.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        public void ListarRequisitos()
        {
            try
            {
                dataDetalle.DataSource = NSolicitud_Credito.sp_Solicitud_Credito_Requisitos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        string TipoCredito() 
        {
            string valor = "";
            try
            {
                if (checkTipoCredito.Checked)
                {
                    valor = "S"; // Con garante.
                }
                else 
                {
                    valor = "N"; // Sin garante.
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return valor;
        }


        bool validarDatos() 
        {
            bool valor = true;

            if (txtNombre.Text == "")
            {
                valor = false;
                errorProvider1.SetError(btnCliente, "Debe de seleccionar al cliente.");
               
            }

            if (txtCodMoto.Text == "")
            {
                valor = false;
                errorProvider1.SetError(btnMoto, "Debe de seleccionar el vehiculo.");

            }
            return valor;
        }


        public void FuncionAprobar(DataGridViewRow fila)
        {
            try
            {
                LabelMensaje.Text = "APROBAR SOLICITUD";

                txtCodCliente.Text = fila.Cells["CodigoCliente"].Value.ToString();
                txtCodMoto.Text = fila.Cells["CodigoVehiculo"].Value.ToString();
                txtCodigoSolicitud.Text = fila.Cells["Codigo"].Value.ToString();

                txtNombre.Text = fila.Cells["Nombres"].Value.ToString() + " " + fila.Cells["Apellidos"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();
                labelFecha.Text = fila.Cells["FechaSolicitud"].Value.ToString();
                textBox1.Text = fila.Cells["Celular"].Value.ToString();

                if (fila.Cells["TipoCredito"].Value.ToString() == "S")
                {
                    checkTipoCredito.Checked = true;
                }
                else
                {
                    checkTipoCredito.Checked = false;
                }

                txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                txtColor.Text = fila.Cells["Color"].Value.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtPlaca.Text = fila.Cells["Placa"].Value.ToString();
                txtPrecio.Value = Convert.ToDecimal(fila.Cells["Precio"].Value.ToString());


                // Cargando valores al detalleRequisitos. //
                dataDetalle.DataSource = NSolicitud_Credito.sp_Solicitud_Credito_DetalleRequisitosListar(txtCodigoSolicitud.Text);

                // Cargando valores al detalleGarante. //
                dataGarante.DataSource = NSolicitud_Credito.sp_Solicitud_Credito_DetalleGaranteListar(txtCodigoSolicitud.Text);


                txtEstado.Visible = true;
                labelEstado.Visible = true;

                btnRegistrar.Text = "Aprobar";
                btnRegistrar.BackColor = Color.ForestGreen;
                btnCancelar.Text = "Cerrar";

                txtDescripcion.ReadOnly = true;

                labelFechaTexto.Visible = true;
                labelFecha.Visible = true;

                btnCliente.Visible = false;
                btnBorrarGarante.Visible = false;
                btnGarante.Visible = false;
                btnMoto.Visible = false;

                txtPrecio.Enabled = false;

                dataDetalle.Enabled = false;
                dataGarante.Enabled = false;
                checkTipoCredito.Visible = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void FuncioConsulta(DataGridViewRow fila) 
        {
            try
            {
                LabelMensaje.Text = "CONSULTA";

                txtCodCliente.Text = fila.Cells["CodigoCliente"].Value.ToString();
                txtCodMoto.Text = fila.Cells["CodigoVehiculo"].Value.ToString();
                txtCodigoSolicitud.Text = fila.Cells["Codigo"].Value.ToString();
                
                txtNombre.Text = fila.Cells["Nombres"].Value.ToString() + " " + fila.Cells["Apellidos"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();
                labelFecha.Text = fila.Cells["FechaSolicitud"].Value.ToString();
                textBox1.Text = fila.Cells["Celular"].Value.ToString();

                if (fila.Cells["TipoCredito"].Value.ToString() == "S")
                {
                    checkTipoCredito.Checked = true;
                }
                else 
                {
                    checkTipoCredito.Checked = false;
                }

                txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                txtColor.Text = fila.Cells["Color"].Value.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtPlaca.Text = fila.Cells["Placa"].Value.ToString();
                txtPrecio.Value = Convert.ToDecimal(fila.Cells["Precio"].Value.ToString());


                // Cargando valores al detalleRequisitos. //
                dataDetalle.DataSource = NSolicitud_Credito.sp_Solicitud_Credito_DetalleRequisitosListar(txtCodigoSolicitud.Text);

                // Cargando valores al detalleGarante. //
                dataGarante.DataSource = NSolicitud_Credito.sp_Solicitud_Credito_DetalleGaranteListar(txtCodigoSolicitud.Text);


                txtEstado.Visible = true;
                labelEstado.Visible = true;

                btnRegistrar.Visible = false;
                btnCancelar.Text = "Cerrar";

                txtDescripcion.ReadOnly = true;

                labelFechaTexto.Visible = true;
                labelFecha.Visible = true;

                btnCliente.Visible = false;
                btnBorrarGarante.Visible = false;
                btnGarante.Visible = false;
                btnMoto.Visible = false;

                txtPrecio.Enabled = false;

                dataDetalle.Enabled = false;
                dataGarante.Enabled = false;
                checkTipoCredito.Visible = false;


                btnImprimir.Visible = true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void FuncionEliminar(DataGridViewRow fila)
        {
            try
            {
                LabelMensaje.Text = "ELIMINAR";

                txtCodCliente.Text = fila.Cells["CodigoCliente"].Value.ToString();
                txtCodMoto.Text = fila.Cells["CodigoVehiculo"].Value.ToString();
                txtCodigoSolicitud.Text = fila.Cells["Codigo"].Value.ToString();

                txtNombre.Text = fila.Cells["Nombres"].Value.ToString() + " " + fila.Cells["Apellidos"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();
                labelFecha.Text = fila.Cells["FechaSolicitud"].Value.ToString();
                textBox1.Text = fila.Cells["Celular"].Value.ToString();

                if (fila.Cells["TipoCredito"].Value.ToString() == "S")
                {
                    checkTipoCredito.Checked = true;
                }
                else
                {
                    checkTipoCredito.Checked = false;
                }

                txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                txtColor.Text = fila.Cells["Color"].Value.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtPlaca.Text = fila.Cells["Placa"].Value.ToString();
                txtPrecio.Value = Convert.ToDecimal(fila.Cells["Precio"].Value.ToString());

                // Cargando valores al detalleRequisitos. //
                dataDetalle.DataSource = NSolicitud_Credito.sp_Solicitud_Credito_DetalleRequisitosListar(txtCodigoSolicitud.Text);

                // Cargando valores al detalleGarante. //
                dataGarante.DataSource = NSolicitud_Credito.sp_Solicitud_Credito_DetalleGaranteListar(txtCodigoSolicitud.Text);

                txtEstado.Visible = true;
                labelEstado.Visible = true;

                btnRegistrar.Text = "Eliminar";
                btnCancelar.Text = "Cerrar";

                txtDescripcion.ReadOnly = true;

                labelFechaTexto.Visible = true;
                labelFecha.Visible = true;

                btnCliente.Visible = false;
                btnBorrarGarante.Visible = false;
                btnGarante.Visible = false;
                btnMoto.Visible = false;

                txtPrecio.Enabled = false;

                dataDetalle.ReadOnly = true;
                dataGarante.ReadOnly = true;
                checkTipoCredito.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void FuncionCambioEstado(DataGridViewRow fila)
        {
            try
            {
                LabelMensaje.Text = "ANULAR";

                txtCodCliente.Text = fila.Cells["CodigoCliente"].Value.ToString();
                txtCodMoto.Text = fila.Cells["CodigoVehiculo"].Value.ToString();
                txtCodigoSolicitud.Text = fila.Cells["Codigo"].Value.ToString();

                txtNombre.Text = fila.Cells["Nombres"].Value.ToString() + " " + fila.Cells["Apellidos"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();
                labelFecha.Text = fila.Cells["FechaSolicitud"].Value.ToString();
                textBox1.Text = fila.Cells["Celular"].Value.ToString();

                if (fila.Cells["TipoCredito"].Value.ToString() == "S")
                {
                    checkTipoCredito.Checked = true;
                }
                else
                {
                    checkTipoCredito.Checked = false;
                }

                txtChasis.Text = fila.Cells["Chasis"].Value.ToString();
                txtColor.Text = fila.Cells["Color"].Value.ToString();
                txtMarca.Text = fila.Cells["Marca"].Value.ToString();
                txtPlaca.Text = fila.Cells["Placa"].Value.ToString();
                txtPrecio.Value = Convert.ToDecimal(fila.Cells["Precio"].Value.ToString());

                // Cargando valores al detalleRequisitos. //
                dataDetalle.DataSource = NSolicitud_Credito.sp_Solicitud_Credito_DetalleRequisitosListar(txtCodigoSolicitud.Text);

                // Cargando valores al detalleGarante. //
                dataGarante.DataSource = NSolicitud_Credito.sp_Solicitud_Credito_DetalleGaranteListar(txtCodigoSolicitud.Text);

                txtEstado.Visible = true;
                labelEstado.Visible = true;

                btnRegistrar.Text = "Anular";
                btnCancelar.Text = "Cerrar";

                txtDescripcion.ReadOnly = true;

                labelFechaTexto.Visible = true;
                labelFecha.Visible = true;

                btnCliente.Visible = false;
                btnBorrarGarante.Visible = false;
                btnGarante.Visible = false;
                btnMoto.Visible = false;

                txtPrecio.Enabled = false;

                dataDetalle.ReadOnly = true;
                dataGarante.ReadOnly = true;
                checkTipoCredito.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

     
        string CambioEstado() 
        {
            string valor = "N/A";
            if (txtEstado.Text == "Pendiente")
                valor ="Rechazado";
            else if (txtEstado.Text == "Rechazado")
                valor = "Pendiente";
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
                        resp = NSolicitud_Credito.sp_Solicitud_Credito_Registrar(Program.CodigoUsuario, txtCodCliente.Text, txtCodMoto.Text, TipoCredito(), txtDescripcion.Text, dataDetalle, dataGarante);

                        if (resp == "ok")
                        {
                            FrmSolicitud_Buscar obj = FrmSolicitud_Buscar.GetInstancia();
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


                else if (btnRegistrar.Text == "Anular")
                {
                    if (MessageBox.Show("Esta seguro de anular la solicitud.?\nConfirme la accion.", "AVISO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        resp = NSolicitud_Credito.sp_Solicitud_Credito_CambioEstado(txtCodigoSolicitud.Text, "Deshabilitado");

                        if (resp == "ok")
                        {
                            if (FrmSolicitud_Buscar.instancia != null)
                            {
                                FrmSolicitud_Buscar obj = FrmSolicitud_Buscar.GetInstancia();
                                obj.DataListar("", "Codigo", "Todos");
                            }
                            else if (FrmAprobados_Buscar.instancia != null)
                            {
                                FrmAprobados_Buscar obj = FrmAprobados_Buscar.GetInstancia();
                                obj.DataListar("", "Codigo", "Todos");
                            }

                            this.Alert("Se modifico correctamente.", frmAlert.alertTypeEnum.Success);

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show(resp);
                        }
                    }
                }


                else if (btnRegistrar.Text == "Eliminar")
                {
                    if (MessageBox.Show("Esta seguro de eliminar el registro?\nConfirme la accion.", "AVISO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        resp = NSolicitud_Credito.sp_Solicitud_Credito_Eliminar(txtCodigoSolicitud.Text);

                        if (resp == "ok")
                        {
                            if (FrmSolicitud_Buscar.instancia != null)
                            {
                                FrmSolicitud_Buscar obj = FrmSolicitud_Buscar.GetInstancia();
                                obj.DataListar("", "Codigo", "Todos");
                            }
                            else if (FrmAprobados_Buscar.instancia != null)
                            {
                                FrmAprobados_Buscar obj = FrmAprobados_Buscar.GetInstancia();
                                obj.DataListar("", "Codigo", "Todos");
                            }

                            this.Alert("Se ejecuto correctamente.", frmAlert.alertTypeEnum.Success);// succes, error, Success, Warning,Info

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show(resp);
                        }
                    }
                }


                else if(btnRegistrar.Text == "Aprobar")
                {

                    resp = NSolicitud_Credito.sp_Solicitud_Credito_Aprobado_Registrar(txtCodigoSolicitud.Text, "Aprobado");

                    if (resp == "ok")
                    {
                        FrmAprobados_Buscar obj = FrmAprobados_Buscar.GetInstancia();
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
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void FrmRequisitos_Registrar_Load(object sender, EventArgs e)
        {
            try
            {
                dataGarante.ClearSelection();
                dataDetalle.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
          
        }

        private void btnCliente_Click(object sender, EventArgs e)
        {
            try
            {
                FrmPersona_Buscar obj = FrmPersona_Buscar.GetInstancia();
                obj.OcultarMenu();
                obj.Solicitante = "cliente";
                obj.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnGarante_Click(object sender, EventArgs e)
        {
            try
            {
                FrmPersona_Buscar obj1 = FrmPersona_Buscar.GetInstancia();
                obj1.OcultarMenu();
                obj1.Solicitante = "garante";
                obj1.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGarante.Rows.Count > 0)
                {
                    dataGarante.Rows.RemoveAt(0);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

       
        private void dataDetalle_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
                if (dataDetalle.Rows.Count > 0)
                {
                    if (e.ColumnIndex == dataDetalle.Columns["DataPresentado"].Index)
                    {
                        DataGridViewCheckBoxCell ChkEliminar = (DataGridViewCheckBoxCell)dataDetalle.Rows[e.RowIndex].Cells["DataPresentado"];
                        ChkEliminar.Value = !Convert.ToBoolean(ChkEliminar.Value);
                    }


                    //var senderGrid = (DataGridView)sender;

                    //if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn &&// SI SE PRESIONA  UN BOTON DE DATAGRIDVIEW
                    //   e.RowIndex >= 0 && senderGrid.Columns[e.ColumnIndex].Name == "DataCargar")
                    //{
                    //    // El siguiente código servirá para que si hacemos un click en Ok con el selector de archivos, el texto del TextBox1 sea el archivo seleccionado.
                    //    var resultado = openFileDialog1.ShowDialog();

                    //    if (resultado == DialogResult.OK)
                    //    {
                    //        objFileInfo = new FileInfo(openFileDialog1.FileName);
                    //        dataDetalle.CurrentRow.Cells["DataNombreArchivo"].Value = objFileInfo.Name; // Nombre del archivo.

                    //        dataDetalle.CurrentRow.Cells["DataNombreArchivoCompleto"].Value = openFileDialog1.FileName;// ruta y nombre del archivo.

                    //        this.dataDetalle.Rows[e.RowIndex].Cells["dataImagen"].Value = Image.FromFile(openFileDialog1.FileName);// .SizeMode = PictureBoxSizeMode.StretchImage;
                    //    }
                    //}
                    ////#########   Codigo para porder visualizar en otro formlario la imagen cargada en el dataGridView.  #########
                    //else if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn &&// SI SE PRESIONA  UN BOTON DE DATAGRIDVIEW
                    //     e.RowIndex >= 0 && senderGrid.Columns[e.ColumnIndex].Name == "dataVerImagen")
                    //{
                    //    byte[] imagenBuffer = (byte[])this.dataDetalle.CurrentRow.Cells["DataImagen"].Value;
                    //    System.IO.MemoryStream ms = new System.IO.MemoryStream(imagenBuffer);

                    //    FrmVisaulizarImagen obj8 = FrmVisaulizarImagen.GetInstancia();
                    //    obj8.CargarImagen(ms);
                    //    obj8.ShowDialog();
                    //}
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                FrmVehiculo_Buscar obj1 = FrmVehiculo_Buscar.GetInstancia();
                obj1.OcultarMenu();
                obj1.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void checkTipoCredito_CheckedChanged(object sender, EventArgs e)
        {
            if (checkTipoCredito.Checked)
            {
                checkTipoCredito.Text = "Con garante";
                groupBox2.Enabled = true;
            }
            else 
            {
                checkTipoCredito.Text = "Sin garante";
                groupBox2.Enabled = false;
            }
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            try
            {
                Frm_Reportes obj1 = Frm_Reportes.GetInstancia();
                obj1.Reporte_Solicitud_Detalle("Codigo", txtCodigoSolicitud.Text, "Todos");
                obj1.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtDescripcion_KeyPress(object sender, KeyPressEventArgs e)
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
