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
    public partial class FrmUsuario_Registrar : Form
    {
        public static FrmUsuario_Registrar instancia;
        string resp;
        DataTable dataAux;
        public static FrmUsuario_Registrar GetInstancia()
        {
            if (instancia == null)
                instancia = new FrmUsuario_Registrar();
            return instancia;
        }
        public FrmUsuario_Registrar()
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



        bool validarDatos()
        {
            bool valor = true;

            if (txtCodFuncionario.Text == "")
            {
                valor = false;
                errorProvider1.SetError(btnFuncionario, "Debe seleccionar un funcionario.");
            }

            if (txtUsuairo.Text == "")
            {
                valor = false;
                errorProvider1.SetError(txtUsuairo, "Debe introducir un usuario.");
            }


            if (txtContrasena1.Text == "" || txtContrasena2.Text=="")
            {
                valor = false;
                errorProvider1.SetError(txtContrasena1, "Debe introducir una contraseña.");
            }



            if (txtContrasena1.Text != txtContrasena2.Text)
            {
                valor = false;
                errorProvider1.SetError(txtContrasena2, "La contraseña introducida no son iguales.");
            }

            return valor;
        }

        public bool validarFuncionario(string codigoUsuario) 
        {
            bool valor = true;
            try
            {
                DataTable aux = new DataTable();
                aux = NUsuario.sp_Usuario_ValidarFuncionario(codigoUsuario);
                if (aux.Rows.Count > 0)
                    valor = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return valor;
        }

        void cargarDetalleUsuario(string codigoUsuario)
        {
            try
            {
                bool valor = true;
                dataAux = NUsuario.sp_Usuario_ListarPermisos(codigoUsuario);

             
                foreach (DataRow filaDetalle in dataAux.Rows)
                {

                    if (filaDetalle["Estado"].ToString() == "N")
                    {
                        valor = false;
                    }

                    dataDetalle.Rows.Add(
                        filaDetalle["CodigoFuncion"].ToString(),
                        filaDetalle["Gestion"].ToString(),
                        filaDetalle["Descripcion"].ToString(),
                        "",
                        valor);
                    valor = true; ;
                }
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

                txtNombre.Text = fila.Cells["Nombre"].Value.ToString() + " " + fila.Cells["Apellido"].Value.ToString();
                txtCargo.Text = fila.Cells["Cargo"].Value.ToString();
                txtUsuairo.Text = fila.Cells["Usuario"].Value.ToString();
                txtCodUsuario.Text = fila.Cells["Codigo"].Value.ToString();//Codigo del usuario.
                txtCodFuncionario.Text = fila.Cells["CodigoFuncionario"].Value.ToString();

                txtContrasena1.Text = desencriptar( fila.Cells["Contrasena"].Value.ToString());
                txtContrasena2.Text = desencriptar(fila.Cells["Contrasena"].Value.ToString());
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();

                txtEstado.Visible = true;
                label3.Visible = true;
                btnRegistrar.Visible = false;
                btnCancelar.Text = "Cerrar";

                cargarDetalleUsuario(txtCodUsuario.Text);

                btnFuncionario.Visible = false;
                txtUsuairo.ReadOnly = true;
                txtContrasena1.ReadOnly = true;
                txtContrasena2.ReadOnly = true;
                txtDescripcion.ReadOnly = true;
                checkBox1.Enabled = false;
                labelEstado.Visible = true;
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

                txtNombre.Text = fila.Cells["Nombre"].Value.ToString() + " " + fila.Cells["Apellido"].Value.ToString();
                txtCargo.Text = fila.Cells["Cargo"].Value.ToString();
                txtUsuairo.Text = fila.Cells["Usuario"].Value.ToString();
                txtCodUsuario.Text = fila.Cells["Codigo"].Value.ToString();//Codigo del usuario.
                txtCodFuncionario.Text = fila.Cells["CodigoFuncionario"].Value.ToString();

                txtContrasena1.Text = fila.Cells["Contrasena"].Value.ToString();
                txtContrasena2.Text = fila.Cells["Contrasena"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();

                txtEstado.Visible = true;
                label3.Visible = true;
                btnRegistrar.Text = "Eliminar";
                btnCancelar.Text = "Cerrar";

                cargarDetalleUsuario(txtCodUsuario.Text);

                btnFuncionario.Visible = false;
                txtUsuairo.ReadOnly = true;
                txtContrasena1.ReadOnly = true;
                txtContrasena2.ReadOnly = true;
                checkBox1.Enabled = false;
                dataDetalle.Enabled = false;
                labelEstado.Visible = true;
                txtDescripcion.ReadOnly = true;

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
                LabelMensaje.Text = "CAMBIAR ESTADO";

                txtNombre.Text = fila.Cells["Nombre"].Value.ToString() + " " + fila.Cells["Apellido"].Value.ToString();
                txtCargo.Text = fila.Cells["Cargo"].Value.ToString();
                txtUsuairo.Text = fila.Cells["Usuario"].Value.ToString();
                txtCodUsuario.Text = fila.Cells["Codigo"].Value.ToString();//Codigo del usuario.
                txtCodFuncionario.Text = fila.Cells["CodigoFuncionario"].Value.ToString();

                txtContrasena1.Text = fila.Cells["Contrasena"].Value.ToString();
                txtContrasena2.Text = fila.Cells["Contrasena"].Value.ToString();
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();

                txtEstado.Visible = true;
                label3.Visible = true;
                btnRegistrar.Text = "Guardar";
                btnCancelar.Text = "Cerrar";

                cargarDetalleUsuario(txtCodUsuario.Text);

                btnFuncionario.Visible = false;
                txtUsuairo.ReadOnly = true;
                txtContrasena1.ReadOnly = true;
                txtContrasena2.ReadOnly = true;
                checkBox1.Enabled = false;
                dataDetalle.Enabled = false;
                labelEstado.Visible = true;
                txtDescripcion.ReadOnly = true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void FuncionEditar(DataGridViewRow fila)
        {
            try
            {
                LabelMensaje.Text = "EDITAR";

                txtNombre.Text = fila.Cells["Nombre"].Value.ToString() + " " + fila.Cells["Apellido"].Value.ToString();
                txtCargo.Text = fila.Cells["Cargo"].Value.ToString();
                txtUsuairo.Text = fila.Cells["Usuario"].Value.ToString();
                txtCodUsuario.Text = fila.Cells["Codigo"].Value.ToString();//Codigo del usuario.
                txtCodFuncionario.Text = fila.Cells["CodigoFuncionario"].Value.ToString();

                txtContrasena1.Text = desencriptar(fila.Cells["Contrasena"].Value.ToString());
                txtContrasena2.Text = desencriptar(fila.Cells["Contrasena"].Value.ToString());
                txtEstado.Text = fila.Cells["Estado"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();

                txtEstado.Visible = true;
                label3.Visible = true;
                btnRegistrar.Text = "Editar";
                btnCancelar.Text = "Cerrar";

                cargarDetalleUsuario(txtCodUsuario.Text);
                //btnFuncionario.Visible = false;
                //txtUsuairo.ReadOnly = true;
                //txtContrasena1.ReadOnly = true;
                //txtContrasena2.ReadOnly = true;
                //checkBox1.Enabled = false;
                //dataDetalle.Enabled = false;
                //txtDescripcion.ReadOnly = true;
                labelEstado.Visible = true;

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
                        resp = NUsuario.sp_Usuario_Registrar2(txtUsuairo.Text, encriptar(txtContrasena1.Text), txtDescripcion.Text, txtCodFuncionario.Text, dataDetalle);

                        if (resp == "ok")
                        {
                            FrmUsuario_Buscar obj = FrmUsuario_Buscar.GetInstancia();
                            obj.DataListar("", "Codigo", "Todos");

                            this.Alert("Se registro correctamente.", frmAlert.alertTypeEnum.Success);// succes, error, Success, Warning,Info

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show(resp);
                        }
                    }
                }


                else if (btnRegistrar.Text == "Guardar")
                {
                    if (MessageBox.Show("Esta seguro de cambiar el Estado a " + CambioEstado() + "?\nConfirme la accion.", "AVISO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        resp = NUsuario.sp_Usuario_CambioEstado(txtCodUsuario.Text, CambioEstado());

                        if (resp == "ok")
                        {
                            FrmUsuario_Buscar obj = FrmUsuario_Buscar.GetInstancia();
                            obj.DataListar("", "Codigo", "Todos");

                            this.Alert("Se modifico correctamente.", frmAlert.alertTypeEnum.Success);// succes, error, Success, Warning,Info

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
                        resp = NUsuario.sp_Usuario_Eliminar(txtCodUsuario.Text, txtCodFuncionario.Text);

                        if (resp == "ok")
                        {
                            FrmUsuario_Buscar obj = FrmUsuario_Buscar.GetInstancia();
                            obj.DataListar("", "Codigo", "Todos");

                            this.Alert("Se ejecuto correctamente.", frmAlert.alertTypeEnum.Success);// succes, error, Success, Warning,Info

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show(resp);
                        }
                    }
                }


                else if (btnRegistrar.Text == "Editar")
                {
                    if (validarDatos())
                    {
                        if (MessageBox.Show("Esta seguro de editar el registro?\nConfirme la accion.", "AVISO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                        {
                            resp = NUsuario.sp_Usuario_Editar(txtCodUsuario.Text, txtUsuairo.Text, encriptar(txtContrasena1.Text), txtDescripcion.Text, txtCodFuncionario.Text, dataDetalle);

                            if (resp == "ok")
                            {
                                FrmUsuario_Buscar obj = FrmUsuario_Buscar.GetInstancia();
                                obj.DataListar("", "Codigo", "Todos");

                                this.Alert("Se modifico correctamente.", frmAlert.alertTypeEnum.Success);// succes, error, Success, Warning,Info
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show(resp);
                            }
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
         
            btnFuncionario.Focus();
        }

      

        private void btnFuncionario_Click(object sender, EventArgs e)
        {
            try
            {
                FrmFuncionario_Buscar obj = FrmFuncionario_Buscar.GetInstancia();
                obj.OcultarMenu();
                obj.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtContrasena1_Leave(object sender, EventArgs e)
        {
            try
            {
                //if (txtContrasena1.Text == "" || txtContrasena2.Text == "")
                //{
                //    errorProvider1.SetError(txtContrasena1, "Deve de introducir una contraseña");
                //    pictureBox1.BackColor = Color.Yellow;
                //    pictureBox2.BackColor = Color.Yellow;
                //    return;
                //}

                //if (txtContrasena1.Text != txtContrasena2.Text)
                //{
                //    errorProvider1.SetError(txtContrasena2, "La contraseña introducida no son iguales.");
                //    pictureBox1.BackColor = Color.Red;
                //    pictureBox2.BackColor = Color.Red;
                //}
                //else
                //{
                //    pictureBox1.BackColor = Color.Green;
                //    pictureBox2.BackColor = Color.Green;
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtContrasena2_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txtContrasena1.Text == "" || txtContrasena2.Text == "")
                {
                    errorProvider1.SetError(txtContrasena2, "Deve de introducir una contraseña");
                    pictureBox1.BackColor = Color.Yellow;
                    pictureBox2.BackColor = Color.Yellow;
                    return;
                }

                if (txtContrasena1.Text != txtContrasena2.Text)
                {
                    errorProvider1.SetError(txtContrasena2, "La contraseña introducida no son iguales.");
                    pictureBox1.BackColor = Color.Red;
                    pictureBox2.BackColor = Color.Red;
                }
                else
                {
                    pictureBox1.BackColor = Color.Green;
                    pictureBox2.BackColor = Color.Green;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }        
        }


        //Para el metodo Nuevo.
       public void CargarFunciones() 
        {
            try
            {
                dataAux = NUsuario.sp_Usuario_ListarFunciones();
                foreach (DataRow fila in dataAux.Rows)
                {
                    dataDetalle.Rows.Add(
                        fila["Codigo"].ToString(),
                        fila["Gestion"].ToString(),
                        fila["Descripcion"].ToString(),
                        "",
                        false);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        public void CargarFuncionario(DataGridViewRow fila)
        {
            txtNombre.Text = fila.Cells["NOMBRES"].Value.ToString() + " " + fila.Cells["APELLIDOS"].Value.ToString();
            txtCodFuncionario.Text = fila.Cells["CODIGO"].Value.ToString();
            txtCargo.Text = fila.Cells["CARGO"].Value.ToString();
        }


        string encriptar(string cadena)
        {
            string resultado = string.Empty;
            Byte[] encriptar = System.Text.Encoding.Unicode.GetBytes(cadena);
            resultado = Convert.ToBase64String(encriptar);

            return resultado;
        }


        string desencriptar(string cadena)
        {
            string resultado = string.Empty;
            Byte[] desencriptar = Convert.FromBase64String(cadena);
            resultado = System.Text.Encoding.Unicode.GetString(desencriptar);

            return resultado;
        }

        private void dataDetalle_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dataDetalle.Rows.Count > 0)
                {
                    if (btnRegistrar.Visible==true)//Si esta visible puede editar la grilla.
                    {
                        if (e.ColumnIndex == dataDetalle.Columns["DataPermiso"].Index)
                        {
                            DataGridViewCheckBoxCell ChkEliminar = (DataGridViewCheckBoxCell)dataDetalle.Rows[e.RowIndex].Cells["DataPermiso"];
                            ChkEliminar.Value = !Convert.ToBoolean(ChkEliminar.Value);
                        }
                    }                   
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (checkBox1.Checked)
                {
                    for (int i = 0; i < dataDetalle.Rows.Count; i++)
                    {
                        DataGridViewCheckBoxCell ChkEliminar = (DataGridViewCheckBoxCell)dataDetalle.Rows[i].Cells["DataPermiso"];
                        ChkEliminar.Value = !Convert.ToBoolean(ChkEliminar.Value);
                    }
                }
                else 
                {
                    for (int i = 0; i < dataDetalle.Rows.Count; i++)
                    {
                        DataGridViewCheckBoxCell ChkEliminar = (DataGridViewCheckBoxCell)dataDetalle.Rows[i].Cells["DataPermiso"];
                        ChkEliminar.Value = !Convert.ToBoolean(ChkEliminar.Value);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtContrasena1_Enter(object sender, EventArgs e)
        {
            try
            {
                txtContrasena1.SelectAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtContrasena2_Enter(object sender, EventArgs e)
        {
            try
            {
                txtContrasena2.SelectAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtUsuairo_Enter(object sender, EventArgs e)
        {
            try
            {
                txtUsuairo.SelectAll();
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

        private void txtUsuairo_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!(char.IsLetterOrDigit(e.KeyChar)) && (e.KeyChar != (char)Keys.Back))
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

        private void txtContrasena1_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!(char.IsLetterOrDigit(e.KeyChar)) && (e.KeyChar != (char)Keys.Back))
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

        private void txtContrasena2_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!(char.IsLetterOrDigit(e.KeyChar)) && (e.KeyChar != (char)Keys.Back))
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
