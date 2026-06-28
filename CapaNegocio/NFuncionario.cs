using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using System.Data;

namespace CapaNegocio
{
  public  class NFuncionario
    {

        public static string sp_Fucionario_Registrar(string nom, string ape,  string docu, string depa, string extencion, string dire, string celu, string wasap,  string codigoUsuario, string codigoCargo)
        {

            DFuncionario persona = new DFuncionario();
            persona.Nombres = nom;
            persona.Apellidos = ape;
            //persona.Tipo_Documento = tipo;
            persona.Documento_Identidad = docu;
            persona.Departamento_cedula = depa;
            persona.Extencion = extencion;
            //persona.Nacionalidad = naci;
           // persona.Sexo = sex;
           // persona.Estado_Civil = esta_ci;
            persona.Direccion = dire;
            persona.Celular = celu;
            persona.Wasap = wasap;
           // persona.Observacion = observacion;
            persona.CodigoUsuario = codigoUsuario;
            persona.CodigoCargo = codigoCargo;


            return persona.sp_Fucionario_Registrar(persona);
        }




        public static string sp_Funcionario_Editar(string codigo,string nom, string ape, string docu, string depa, string extencion, string dire, string celu, string wasap, string codigoUsuario, string codigoCargo)
        {

            DFuncionario persona = new DFuncionario();
            persona.Codigo = Convert.ToInt32(codigo);
            persona.CodigoUsuario = codigoUsuario;
            persona.Nombres = nom;
            persona.Apellidos = ape;
            persona.Documento_Identidad = docu;
            persona.Departamento_cedula = depa;
            persona.Extencion = extencion;

            persona.Direccion = dire;
            persona.Celular = celu;
            persona.Wasap = wasap;
            persona.CodigoCargo = codigoCargo;
            return persona.sp_Funcionario_Editar(persona);
        }




        public static DataTable sp_Funcionario_Listar(string texto, string campo, string estado)
        {
            return new DFuncionario().sp_Funcionario_Listar(texto, campo, estado);
        }


        public static string sp_Funcionario_CambioEstado(string codigo, string estado)
        {
            return new DFuncionario().sp_Funcionario_CambioEstado(codigo, estado);
        }

        public static string sp_Funcionario_Eliminar(string codigo)
        {
            return new DFuncionario().sp_Funcionario_Eliminar(codigo);
        }


        public static DataTable sp_Funcionario_Reporte(string texto, string campo, string estado)
        {
            return new DFuncionario().sp_Funcionario_Reporte(texto, campo, estado);
        }


    }
}
