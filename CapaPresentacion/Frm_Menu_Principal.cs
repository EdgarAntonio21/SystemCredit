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
    public partial class Frm_Menu_Principal : Form
    {
        public static Frm_Menu_Principal instancia;
        public static Frm_Menu_Principal GetInstancia() 
        {
            if (instancia == null)
                instancia = new Frm_Menu_Principal();
            return instancia;
        }

        public Frm_Menu_Principal()
        {
            InitializeComponent();
        }

        /*####################   LOGIN   #########################*/
        string codigo;
        string usuario;
        string UsuarioNombreCompleto;
        string tipo;
        public string Usuario { get => usuario; set => usuario = value; }
        public string UsuarioNombreCompleto1 { get => UsuarioNombreCompleto; set => UsuarioNombreCompleto = value; }
        public string Codigo { get => codigo; set => codigo = value; }
        public string Tipo { get => tipo; set => tipo = value; }

        /*#######################################################*/



        private void Frm_Menu_Principal_Load(object sender, EventArgs e)
        {
            try
            {
                LabelUsuario.Text = "  Funcionario: " + Program.UsuarioNombreCompleto;
                LabelCargo.Text = "Cargo: " + Program.Cargo;

                //FrmTipoVehiculo_Buscar obj = FrmTipoVehiculo_Buscar.GetInstancia();
                // FrmLogin login = FrmLogin.GetInstancia();
                //VerificarPermisos(login.DataPermisos_usuario);

                treeView1.ExpandAll();//expande el contenido del Treeview1


                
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


        private void treeView1_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            try
            {
                if (e.Node.Text == "Requisitos")
                {
                    FrmLogin login = FrmLogin.GetInstancia();
                    FrmRequisitos_Buscar obj = FrmRequisitos_Buscar.GetInstancia();
                    obj.validarPermisos(login.DataPermisos_usuario);
                    obj.ShowDialog();
                }

                if (e.Node.Text == "TipoVehiculo")
                {
                    
                    FrmTipoVehiculo_Buscar obj = FrmTipoVehiculo_Buscar.GetInstancia();
                    FrmLogin login = FrmLogin.GetInstancia();
                    obj.validarPermisos(login.DataPermisos_usuario);
                    obj.ShowDialog();
                }

                if (e.Node.Text == "Vehiculo")
                {
                    FrmVehiculo_Buscar obj = FrmVehiculo_Buscar.GetInstancia();
                    FrmLogin login = FrmLogin.GetInstancia();
                    obj.validarPermisos(login.DataPermisos_usuario);
                    obj.ShowDialog();
                }

                if (e.Node.Text == "Funcionarios")
                {
                    FrmFuncionario_Buscar obj = FrmFuncionario_Buscar.GetInstancia();
                    FrmLogin login = FrmLogin.GetInstancia();
                    obj.validarPermisos(login.DataPermisos_usuario);
                    obj.ShowDialog();
                }

                if (e.Node.Text == "Caja")
                {
                    FrmCaja_Buscar obj = FrmCaja_Buscar.GetInstancia();
                    FrmLogin login = FrmLogin.GetInstancia();
                    obj.validarPermisos(login.DataPermisos_usuario);
                    obj.ShowDialog();
                }

                if (e.Node.Text == "Clientes/Garantes")
                {
                    FrmPersona_Buscar obj = FrmPersona_Buscar.GetInstancia();
                    FrmLogin login = FrmLogin.GetInstancia();
                    obj.validarPermisos(login.DataPermisos_usuario);
                    obj.ShowDialog();
                }

                if (e.Node.Text == "Usuarios")
                {
                    FrmUsuario_Buscar obj = FrmUsuario_Buscar.GetInstancia();
                    FrmLogin login = FrmLogin.GetInstancia();
                    obj.validarPermisos(login.DataPermisos_usuario);
                    obj.ShowDialog();
                }

                else if (e.Node.Text == "Cargos")
                {
                    FrmCargos_Buscar obj = FrmCargos_Buscar.GetInstancia();
                    FrmLogin login = FrmLogin.GetInstancia();
                    obj.validarPermisos(login.DataPermisos_usuario);
                    obj.ShowDialog();
                }

                // Gestiones que no cuentan con los 7 funciones.

                else if (e.Node.Text == "Solicitudes")
                {
                    FrmSolicitud_Buscar obj = FrmSolicitud_Buscar.GetInstancia();
                    FrmLogin login = FrmLogin.GetInstancia();
                    obj.validarPermisos(login.DataPermisos_usuario);
                    obj.ShowDialog();
                }
                else if (e.Node.Text == "Aprobaciones")
                {
                    FrmAprobados_Buscar obj = FrmAprobados_Buscar.GetInstancia();
                    FrmLogin login = FrmLogin.GetInstancia();
                    obj.validarPermisos(login.DataPermisos_usuario);
                    obj.ShowDialog();
                }
                else if (e.Node.Text == "Creditos")
                {
                    FrmCredito_Buscar obj = FrmCredito_Buscar.GetInstancia();
                    FrmLogin login = FrmLogin.GetInstancia();
                    obj.validarPermisos(login.DataPermisos_usuario);
                    obj.ShowDialog();
                }

                else if (e.Node.Text == "Entrega")
                {
                    FrmEntregaVehiculo_Buscar obj = FrmEntregaVehiculo_Buscar.GetInstancia();
                    FrmLogin login = FrmLogin.GetInstancia();
                    obj.validarPermisos(login.DataPermisos_usuario);
                    obj.ShowDialog();
                } 


                else if (e.Node.Text == "Apertura de caja")
                {
                    FrmAbrirCaja_Buscar obj = FrmAbrirCaja_Buscar.GetInstancia();
                    FrmLogin login = FrmLogin.GetInstancia();
                    obj.validarPermisos(login.DataPermisos_usuario);
                    obj.ShowDialog(); 
                }


                else if (e.Node.Text == "Arqueo de caja")
                {
                    FrmArqueoCaja_Buscar obj = FrmArqueoCaja_Buscar.GetInstancia();
                    FrmLogin login = FrmLogin.GetInstancia();
                    obj.validarPermisos(login.DataPermisos_usuario);
                    obj.ShowDialog();
                }


              
                else if (e.Node.Text == "Egresos")
                {
                    FrmEgresos_Buscar obj = FrmEgresos_Buscar.GetInstancia();
                    obj.validarAperturaCaja();
                    FrmLogin login = FrmLogin.GetInstancia();
                    obj.validarPermisos(login.DataPermisos_usuario);
                    obj.ShowDialog();
                }




                else if (e.Node.Text == "Cuotas vigentes")
                {
                    FrmCobro_Buscar obj = FrmCobro_Buscar.GetInstancia();
                    obj.validarAperturaCaja();
                    FrmLogin login = FrmLogin.GetInstancia();
                    obj.validarPermisos(login.DataPermisos_usuario);
                    obj.ShowDialog();
                }


                else if (e.Node.Text == "Cuotas vencidas")
                {
                    FrmCobroMora_Buscar obj = FrmCobroMora_Buscar.GetInstancia();
                    obj.validarAperturaCaja();
                    FrmLogin login = FrmLogin.GetInstancia();
                    obj.validarPermisos(login.DataPermisos_usuario);
                    obj.ShowDialog();
                }


                else if (e.Node.Text == "Backup")
                {
                    FrmBackup_Buscar obj = FrmBackup_Buscar.GetInstancia();
                    FrmLogin login = FrmLogin.GetInstancia();
                    obj.validarPermisos(login.DataPermisos_usuario);
                    obj.ShowDialog();
                }
                

                else if (e.Node.Text == "Reporte de control")
                {
                    FrmReporteControl_Buscar obj = FrmReporteControl_Buscar.GetInstancia();
                    //FrmLogin login = FrmLogin.GetInstancia();
                    //obj.validarPermisos(login.DataPermisos_usuario);
                    obj.ShowDialog();
                }

                else if (e.Node.Text == "Bitacora")
                {
                    FrmBitacora_Buscar obj = FrmBitacora_Buscar.GetInstancia();
                    FrmLogin login = FrmLogin.GetInstancia();
                    obj.validarPermisos(login.DataPermisos_usuario);
                    obj.ShowDialog();
                }

                else if (e.Node.Text == "Reporte gerencial")
                {
                    FrmReporteGerencial_Buscar obj = FrmReporteGerencial_Buscar.GetInstancia();
                    //FrmLogin login = FrmLogin.GetInstancia();
                    //obj.validarPermisos(login.DataPermisos_usuario);
                    obj.ShowDialog();
                }


                else if (e.Node.Text == "Configuracion")
                {
                    Frm_Empresa obj = Frm_Empresa.GetInstancia();
                    //FrmLogin login = FrmLogin.GetInstancia();
                    obj.validarPermisos();
                    obj.ShowDialog();
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }          
        }


        /*#################################################    PERMISOS    #################################################*/
        //public void VerificarPermisos(DataTable tabla)
        //{
        //    try
        //    {
        //        foreach (DataRow item in tabla.Rows)
        //        {
        //            switch (item["CodigoFuncion"])
        //            {
        //                case "req_00":
        //                    if (item["Estado"].ToString() == "N")
        //                    {
        //                        treeView1.Nodes[0].Nodes["Nodo1"].Nodes["req_00"].Remove();
        //                    }
        //                    break;
        //                case "tipVeh_00":
        //                    if (item["Estado"].ToString() == "N")
        //                    {
        //                        treeView1.Nodes[0].Nodes["Nodo1"].Nodes["tipVeh_00"].Remove();
        //                    }
        //                    break;
        //                case "veh_00":
        //                    if (item["Estado"].ToString() == "N")
        //                    {
        //                        treeView1.Nodes[0].Nodes["Nodo1"].Nodes["veh_00"].Remove();
        //                    }
        //                    break;
        //                case "caj_00":
        //                    if (item["Estado"].ToString() == "N")
        //                    {
        //                        treeView1.Nodes[0].Nodes["Nodo1"].Nodes["caj_00"].Remove();
        //                    }
        //                    break;
        //                case "fun_00":
        //                    if (item["Estado"].ToString() == "N")
        //                    {
        //                        treeView1.Nodes[0].Nodes["Nodo1"].Nodes["fun_00"].Remove();
        //                    }
        //                    break;


        //                case "cli_00":
        //                    if (item["Estado"].ToString() == "N")
        //                    {
        //                        treeView1.Nodes[0].Nodes["Nodo2"].Nodes["cli_00"].Remove();
        //                    }
        //                    break;


                       
                       
        //                case "usu_00":
        //                    if (item["Estado"].ToString() == "N")
        //                    {
                                
        //                        treeView1.Nodes[0].Nodes["Nodo4"].Nodes["usu_00"].Remove();
        //                    }
        //                    break;
                        
        //                case "bit_00":
        //                    if (item["Estado"].ToString() == "N")
        //                    {
        //                        treeView1.Nodes[0].Nodes["Nodo4"].Nodes["bit_00"].Remove();
        //                    }
        //                    break;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //}

        /*##############################################################################################################*/




        /*############################################################################################3*/

        private void requisitosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmRequisitos_Buscar obj = FrmRequisitos_Buscar.GetInstancia();
                obj.ShowDialog();
            }
            catch (Exception)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }
        }


        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            //nodos = treeView1.SelectedNode.Text;
        }

        private void treeView1_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter)
            //{
            //    if (nodos == "Requisitos")
            //    {
            //        FrmRequisitos_Buscar obj = FrmRequisitos_Buscar.GetInstancia();
            //        obj.ShowDialog();
            //    }
            //}
        }

        private void tipoDeVehiculoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmTipoVehiculo_Buscar obj = FrmTipoVehiculo_Buscar.GetInstancia();
                obj.ShowDialog();
            }
            catch (Exception)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }
        }

        private void vehiculoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmVehiculo_Buscar obj = FrmVehiculo_Buscar.GetInstancia();
                obj.ShowDialog();
            }
            catch (Exception)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }
        }

        private void cajaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmCaja_Buscar obj = FrmCaja_Buscar.GetInstancia();
                obj.ShowDialog();
            }
            catch (Exception)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }
        }

       

        private void personaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmPersona_Buscar obj = FrmPersona_Buscar.GetInstancia();
                obj.ShowDialog();
            }
            catch (Exception)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }
        }

        private void tipoCreditoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmTipoCredito_Buscar obj = FrmTipoCredito_Buscar.GetInstancia();
                obj.ShowDialog();
            }
            catch (Exception)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }
        }

        private void solicititudDeCreditoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmSolicitud_Buscar obj = FrmSolicitud_Buscar.GetInstancia();
                obj.ShowDialog();
            }
            catch (Exception)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }
        }

        private void aprobacionDeCreditoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmAprobados_Buscar obj = FrmAprobados_Buscar.GetInstancia();
                obj.ShowDialog();
            }
            catch (Exception)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }
        }

        private void creditoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmCredito_Buscar obj = FrmCredito_Buscar.GetInstancia();
                obj.ShowDialog();
            }
            catch (Exception)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }
        }

        private void funcionarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmFuncionario_Buscar obj = FrmFuncionario_Buscar.GetInstancia();
                obj.ShowDialog();
            }
            catch (Exception)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }
        }

        private void cargosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmCargos_Buscar obj = FrmCargos_Buscar.GetInstancia();
                obj.ShowDialog();
            }
            catch (Exception)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }
        }

        private void usuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmUsuario_Buscar obj = FrmUsuario_Buscar.GetInstancia(); 
                obj.ShowDialog();
            }
            catch (Exception)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }
        }

        private void permisosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                //FrmLogin login = FrmLogin.GetInstancia();

                FrmPermisos_Registrar obj = FrmPermisos_Registrar.GetInstancia();
                //obj.cargarPermisos(login.DataPermisos_usuario);
                obj.ShowDialog();
            }
            catch (Exception)
            {
                this.Alert("La operacion No se realizo corectamente", frmAlert.alertTypeEnum.Error);// succes, error, Success, Warning,Info
            }
        }



        private void Frm_Menu_Principal_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                FrmLogin obj5 = FrmLogin.GetInstancia();
                obj5.focoUsuario();
                obj5.Show();

                instancia = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }  
        }

        private void Frm_Menu_Principal_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                DialogResult res = MessageBox.Show("Esta seguro de cerrar el Sistema. ?", "Aviso.", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (res == DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
                else
                {
                    NUsuario.sp_Usuario_EliminarUsuario_Bitacora();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        
        }
    }
}
