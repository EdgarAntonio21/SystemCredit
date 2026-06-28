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
    public partial class FrmPermisos_Registrar : Form
    {
        public static FrmPermisos_Registrar instancia;
        string resp;
        DataTable dataPermisoAux;
        public static FrmPermisos_Registrar GetInstancia()
        {
            if (instancia == null)
                instancia = new FrmPermisos_Registrar();
            return instancia;
        }
        public FrmPermisos_Registrar()
        {
            InitializeComponent();
        }

        private void FrmRequisitos_Registrar_FormClosed(object sender, FormClosedEventArgs e)
        {
            instancia = null;
        }

        private void FrmRequisitos_Registrar_Load(object sender, EventArgs e)
        {
            //Expande el arbol.
            treeView_Prestamo.ExpandAll();
            treeView2.ExpandAll();

            btnBuscar.Focus();
        }









        public void Alert(string msg, frmAlert.alertTypeEnum type)
        {
            frmAlert f = new frmAlert();
            f.setAlert(msg, type);
        }

        private void treeView_Prestamo_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            try
            {
                if (e.Node.Text == "Gestion Requisitos")
                {
                    if (treeView_Prestamo.Nodes[0].Checked == true)
                    {
                        treeView_Prestamo.Nodes[0].Checked = true;
                  
                        for (int i = 0; i <= 5; i++)
                        {
                            treeView_Prestamo.Nodes[0].Nodes[i].Checked = true; 
                        }
                    }
                    else
                    {                      
                        treeView_Prestamo.Nodes[0].Checked = false;
                        for (int i = 0; i <= 5; i++)
                        {
                            treeView_Prestamo.Nodes[0].Nodes[i].Checked = false; 
                        }
                    }
                }

                if (e.Node.Text == "Gestion Tipo de vehiculo")
                {
                    if (treeView_Prestamo.Nodes[1].Checked == true)
                    {
                        treeView_Prestamo.Nodes[1].Checked = true;
                        for (int i = 0; i <= 5; i++)
                        {
                            treeView_Prestamo.Nodes[1].Nodes[i].Checked = true;
                        }
                    }
                    else
                    {
                        treeView_Prestamo.Nodes[1].Checked = false;
                        for (int i = 0; i <= 5; i++)
                        {
                            treeView_Prestamo.Nodes[1].Nodes[i].Checked = false;
                        }
                    }
                }

                if (e.Node.Text == "Gestion Vehiculo")
                {
                    if (treeView_Prestamo.Nodes[2].Checked == true)
                    {
                        treeView_Prestamo.Nodes[2].Checked = true;
                        for (int i = 0; i <= 5; i++)
                        {
                            treeView_Prestamo.Nodes[2].Nodes[i].Checked = true;
                        }
                    }
                    else
                    {
                        treeView_Prestamo.Nodes[2].Checked = false;
                        for (int i = 0; i <= 5; i++)
                        {
                            treeView_Prestamo.Nodes[2].Nodes[i].Checked = false;
                        }
                    }
                }

                if (e.Node.Text == "Gestion Caja")
                {
                    if (treeView_Prestamo.Nodes[3].Checked == true)
                    {
                        treeView_Prestamo.Nodes[3].Checked = true;
                        for (int i = 0; i <= 5; i++)
                        {
                            treeView_Prestamo.Nodes[3].Nodes[i].Checked = true;
                        }
                    }
                    else
                    {
                        treeView_Prestamo.Nodes[3].Checked = false;
                        for (int i = 0; i <= 5; i++)
                        {
                            treeView_Prestamo.Nodes[3].Nodes[i].Checked = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void treeView2_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            try
            {
                if (e.Node.Text == "Gestion Clientes/Garantes")
                {
                    if (treeView2.Nodes[0].Checked == true)
                    {
                        treeView2.Nodes[0].Checked = true;
                        for (int i = 0; i <= 5; i++)
                        {
                            treeView2.Nodes[0].Nodes[i].Checked = true;
                        }
                    }
                    else
                    {
                        treeView2.Nodes[0].Checked = false;
                        for (int i = 0; i <= 5; i++)
                        {
                            treeView2.Nodes[0].Nodes[i].Checked = false;
                        }
                    }
                }

                if (e.Node.Text == "Gestion Funcionario")
                {
                    if (treeView2.Nodes[1].Checked == true)
                    {
                        treeView2.Nodes[1].Checked = true;
                        for (int i = 0; i <= 5; i++)
                        {
                            treeView2.Nodes[1].Nodes[i].Checked = true;
                        }
                    }
                    else
                    {
                        treeView2.Nodes[1].Checked = false;
                        for (int i = 0; i <= 5; i++)
                        {
                            treeView2.Nodes[1].Nodes[i].Checked = false;
                        }
                    }
                }

                if (e.Node.Text == "Gestion Usuario")
                {
                    if (treeView2.Nodes[2].Checked == true)
                    {
                        treeView2.Nodes[2].Checked = true;
                        for (int i = 0; i <= 5; i++)
                        {
                            treeView2.Nodes[2].Nodes[i].Checked = true;
                        }
                    }
                    else
                    {
                        treeView2.Nodes[2].Checked = false;
                        for (int i = 0; i <= 5; i++)
                        {
                            treeView2.Nodes[2].Nodes[i].Checked = false;
                        }
                    }
                }

                if (e.Node.Text == "Gestion Permisos")
                {
                    if (treeView2.Nodes[3].Checked == true)
                    {
                        treeView2.Nodes[3].Checked = true;

                        treeView2.Nodes[3].Nodes[0].Checked = true;
                    }
                    else
                    {
                        treeView2.Nodes[3].Checked = false;

                        treeView2.Nodes[3].Nodes[0].Checked = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        
        public void CargarDatos(DataGridViewRow fila) 
        {
            try
            {
                txtCodCargo.Text = fila.Cells["Codigo"].Value.ToString();
                txtCargo.Text = fila.Cells["Nombre"].Value.ToString();
                txtDescripcion.Text = fila.Cells["Descripcion"].Value.ToString();

                // Cargaamos los permisos del cargo seleccionado.
                dataPermisoAux = NPermisos.sp_Permiso_Listar(fila.Cells["Codigo"].Value.ToString());
                cargarPermisos(dataPermisoAux);


                treeView_Prestamo.Visible = true;
                treeView2.Visible = true;               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }





        //Metodo que carga los permisos desde el formulario Principal
        public void cargarPermisos(DataTable permisos) 
        {
            try
            {
                //#######  GESTION REQUISITOS.  ########//
                treeView_Prestamo.Nodes[0].Checked = (permisos.Rows[0]["Valor"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[0].Nodes[0].Checked = (permisos.Rows[0]["Registrar"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[0].Nodes[1].Checked = (permisos.Rows[0]["Editar"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[0].Nodes[2].Checked = (permisos.Rows[0]["CambiarEstado"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[0].Nodes[3].Checked = (permisos.Rows[0]["Eliminar"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[0].Nodes[4].Checked = (permisos.Rows[0]["Consultar"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[0].Nodes[5].Checked = (permisos.Rows[0]["Informe"].ToString() == "1" ? true : false);


                //#######  GESTION TIPO VEHICULO.  ########//
                treeView_Prestamo.Nodes[1].Checked = (permisos.Rows[1]["Valor"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[1].Nodes[0].Checked = (permisos.Rows[1]["Registrar"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[1].Nodes[1].Checked = (permisos.Rows[1]["Editar"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[1].Nodes[2].Checked = (permisos.Rows[1]["CambiarEstado"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[1].Nodes[3].Checked = (permisos.Rows[1]["Eliminar"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[1].Nodes[4].Checked = (permisos.Rows[1]["Consultar"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[1].Nodes[5].Checked = (permisos.Rows[1]["Informe"].ToString() == "1" ? true : false);


                //#######  GESTION VEHICULO.  ########//
                treeView_Prestamo.Nodes[2].Checked = (permisos.Rows[2]["Valor"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[2].Nodes[0].Checked = (permisos.Rows[2]["Registrar"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[2].Nodes[1].Checked = (permisos.Rows[2]["Editar"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[2].Nodes[2].Checked = (permisos.Rows[2]["CambiarEstado"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[2].Nodes[3].Checked = (permisos.Rows[2]["Eliminar"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[2].Nodes[4].Checked = (permisos.Rows[2]["Consultar"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[2].Nodes[5].Checked = (permisos.Rows[2]["Informe"].ToString() == "1" ? true : false);


                //#######  GESTION CAJA.  ########//
                treeView_Prestamo.Nodes[3].Checked = (permisos.Rows[3]["Valor"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[3].Nodes[0].Checked = (permisos.Rows[3]["Registrar"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[3].Nodes[1].Checked = (permisos.Rows[3]["Editar"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[3].Nodes[2].Checked = (permisos.Rows[3]["CambiarEstado"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[3].Nodes[3].Checked = (permisos.Rows[3]["Eliminar"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[3].Nodes[4].Checked = (permisos.Rows[3]["Consultar"].ToString() == "1" ? true : false);
                treeView_Prestamo.Nodes[3].Nodes[5].Checked = (permisos.Rows[3]["Informe"].ToString() == "1" ? true : false);


                //#######  GESTION CLIENTES/GARANTES.  ########//
                treeView2.Nodes[0].Checked = (permisos.Rows[4]["Valor"].ToString() == "1" ? true : false);
                treeView2.Nodes[0].Nodes[0].Checked = (permisos.Rows[4]["Registrar"].ToString() == "1" ? true : false);
                treeView2.Nodes[0].Nodes[1].Checked = (permisos.Rows[4]["Editar"].ToString() == "1" ? true : false);
                treeView2.Nodes[0].Nodes[2].Checked = (permisos.Rows[4]["CambiarEstado"].ToString() == "1" ? true : false);
                treeView2.Nodes[0].Nodes[3].Checked = (permisos.Rows[4]["Eliminar"].ToString() == "1" ? true : false);
                treeView2.Nodes[0].Nodes[4].Checked = (permisos.Rows[4]["Consultar"].ToString() == "1" ? true : false);
                treeView2.Nodes[0].Nodes[5].Checked = (permisos.Rows[4]["Informe"].ToString() == "1" ? true : false);


                //#######  GESTION FUNCIONARIO.  ########//
                treeView2.Nodes[1].Checked = (permisos.Rows[5]["Valor"].ToString() == "1" ? true : false);
                treeView2.Nodes[1].Nodes[0].Checked = (permisos.Rows[5]["Registrar"].ToString() == "1" ? true : false);
                treeView2.Nodes[1].Nodes[1].Checked = (permisos.Rows[5]["Editar"].ToString() == "1" ? true : false);
                treeView2.Nodes[1].Nodes[2].Checked = (permisos.Rows[5]["CambiarEstado"].ToString() == "1" ? true : false);
                treeView2.Nodes[1].Nodes[3].Checked = (permisos.Rows[5]["Eliminar"].ToString() == "1" ? true : false);
                treeView2.Nodes[1].Nodes[4].Checked = (permisos.Rows[5]["Consultar"].ToString() == "1" ? true : false);
                treeView2.Nodes[1].Nodes[5].Checked = (permisos.Rows[5]["Informe"].ToString() == "1" ? true : false);


                //#######  GESTION USUARIO.  ########//
                treeView2.Nodes[2].Checked = (permisos.Rows[6]["Valor"].ToString() == "1" ? true : false);
                treeView2.Nodes[2].Nodes[0].Checked = (permisos.Rows[6]["Registrar"].ToString() == "1" ? true : false);
                treeView2.Nodes[2].Nodes[1].Checked = (permisos.Rows[6]["Editar"].ToString() == "1" ? true : false);
                treeView2.Nodes[2].Nodes[2].Checked = (permisos.Rows[6]["CambiarEstado"].ToString() == "1" ? true : false);
                treeView2.Nodes[2].Nodes[3].Checked = (permisos.Rows[6]["Eliminar"].ToString() == "1" ? true : false);
                treeView2.Nodes[2].Nodes[4].Checked = (permisos.Rows[6]["Consultar"].ToString() == "1" ? true : false);
                treeView2.Nodes[2].Nodes[5].Checked = (permisos.Rows[6]["Informe"].ToString() == "1" ? true : false);


                //#######  GESTION PERMISOS.  ########//
                treeView2.Nodes[3].Checked = (permisos.Rows[7]["Valor"].ToString() == "1" ? true : false);
                treeView2.Nodes[3].Nodes[0].Checked = (permisos.Rows[7]["Editar"].ToString() == "1" ? true : false);
                




                //int cont = 0;
                //foreach (DataRow fila in permisos.Rows)
                //{

                //    //TreeNodeCollection obj = treeView_Prestamo.Nodes[0].Nodes;
                //    //obj[0].Checked = true;



                //    treeView_Prestamo.Nodes[cont].Checked = (fila["Valor"].ToString() == "1" ? true : false);

                //    treeView_Prestamo.Nodes[cont].Nodes[0].Checked = (fila["Registrar"].ToString() == "1" ? true : false);
                //    treeView_Prestamo.Nodes[cont].Nodes[1].Checked = (fila["Editar"].ToString() == "1" ? true : false);
                //    treeView_Prestamo.Nodes[cont].Nodes[2].Checked = (fila["CambiarEstado"].ToString() == "1" ? true : false);
                //    treeView_Prestamo.Nodes[cont].Nodes[3].Checked = (fila["Eliminar"].ToString() == "1" ? true : false);
                //    treeView_Prestamo.Nodes[cont].Nodes[4].Checked = (fila["Consultar"].ToString() == "1" ? true : false);
                //    treeView_Prestamo.Nodes[cont].Nodes[5].Checked = (fila["Informe"].ToString() == "1" ? true : false);
                //    //treeView_Prestamo.Nodes[cont].Nodes[7].Checked = (fila["Anular"].ToString() == "1" ? true : false);

                //    cont++;
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                FrmCargos_Buscar obj = FrmCargos_Buscar.GetInstancia();
                obj.OcultarMenu();
                obj.ShowDialog();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnRegistrar.Text == "Guardar cambios")
                {
                    if (validarDatos())
                    {
                        if (MessageBox.Show("Esta seguro de guardar los cambios?\nConfirme la accion.", "AVISO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                        {
                            resp = NPermisos.sp_Permiso_Editar(GuardarDatos());

                            if (resp == "ok")
                            {
                                this.Alert("Se registro correctamente.", frmAlert.alertTypeEnum.Success);// succes, error, Success, Warning,Info
                                //this.Close();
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


        bool validarDatos()
        {
            bool valor = true;

            if (txtCodCargo.Text == "")
            {
                valor = false;
                errorProvider1.SetError(btnBuscar, "Deve de seleccionar un cargo.");

            }
            return valor;
        }
        DataTable GuardarDatos()
        {
            DataTable tablaAux2 = dataPermisoAux.Copy();

            int contador = 0;
            try
            {
                for (int i = 0; i < 4; i++)
                {
                 
                        tablaAux2.Rows[i]["Valor"] = (treeView_Prestamo.Nodes[i].Checked) == true ? "1" : "0";

                        tablaAux2.Rows[i]["Registrar"] = (treeView_Prestamo.Nodes[i].Nodes[0].Checked) == true ? "1" : "0";
                        tablaAux2.Rows[i]["Editar"] = (treeView_Prestamo.Nodes[i].Nodes[1].Checked) == true ? "1" : "0";
                        tablaAux2.Rows[i]["CambiarEstado"] = (treeView_Prestamo.Nodes[i].Nodes[2].Checked) == true ? "1" : "0";
                        tablaAux2.Rows[i]["Eliminar"] = (treeView_Prestamo.Nodes[i].Nodes[3].Checked) == true ? "1" : "0";
                        tablaAux2.Rows[i]["Consultar"] = (treeView_Prestamo.Nodes[i].Nodes[4].Checked) == true ? "1" : "0";
                        tablaAux2.Rows[i]["Informe"] = (treeView_Prestamo.Nodes[i].Nodes[5].Checked) == true ? "1" : "0";
                  
                }

                for (int i = 4; i < 8; i++)
                {

                    if (treeView2.Nodes[contador].Text == "Gestion Permisos") 
                    {
                        tablaAux2.Rows[i]["Valor"] = (treeView2.Nodes[contador].Checked) == true ? "1" : "0";

                        tablaAux2.Rows[i]["Editar"] = (treeView2.Nodes[contador].Nodes[0].Checked) == true ? "1" : "0";
                        break;
                    }

                    tablaAux2.Rows[i]["Valor"] = (treeView2.Nodes[contador].Checked) == true ? "1" : "0";

                    tablaAux2.Rows[i]["Registrar"] = (treeView2.Nodes[contador].Nodes[0].Checked) == true ? "1" : "0";
                    tablaAux2.Rows[i]["Editar"] = (treeView2.Nodes[contador].Nodes[1].Checked) == true ? "1" : "0";
                    tablaAux2.Rows[i]["CambiarEstado"] = (treeView2.Nodes[contador].Nodes[2].Checked) == true ? "1" : "0";
                    tablaAux2.Rows[i]["Eliminar"] = (treeView2.Nodes[contador].Nodes[3].Checked) == true ? "1" : "0";
                    tablaAux2.Rows[i]["Consultar"] = (treeView2.Nodes[contador].Nodes[4].Checked) == true ? "1" : "0";
                    tablaAux2.Rows[i]["Informe"] = (treeView2.Nodes[contador].Nodes[5].Checked) == true ? "1" : "0";
                    contador++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return tablaAux2;
        }

     
    }
}
