using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using System.Data;

namespace CapaNegocio
{
 public   class NPersona
    {

        public static string sp_Persona_Registrar(string nom, string ape, string docu, string depa, string extencion,string dire,  string celu, string wasap,  string codigoUsuario)
        {

            Dpersona persona = new Dpersona();
            persona.Nombres = nom;
            persona.Apellidos = ape;         
            persona.Documento_Identidad = docu;
            persona.Departamento_cedula = depa;
            persona.Extencion = extencion;                   
            persona.Direccion = dire;
            persona.Celular = celu;
            persona.Wasap = wasap;
            persona.CodigoUsuario = codigoUsuario;

            return persona.sp_Persona_Registrar(persona);
        }




        public static string sp_Persona_Editar(string codigo, string nom, string ape, string docu, string depa, string extencion, string dire, string celu, string wasap, string codigoUsuario)
        {

            Dpersona persona = new Dpersona();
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
           

            return persona.sp_Persona_Editar(persona);
        }




        public static DataTable sp_Persona_Listar(string texto, string campo, string estado)
        {
            return new Dpersona().sp_Persona_Listar(texto, campo, estado);
        }


        public static string sp_Persona_CambioEstado(string codigo, string estado)
        {
            return new Dpersona().sp_Persona_CambioEstado(codigo, estado);
        }

        public static string sp_Persona_Eliminar(string codigo)
        {
            return new Dpersona().sp_Persona_Eliminar(codigo);
        }


        public static DataTable sp_Persona_Reporte(string texto, string campo, string estado, DateTime fechaincial, DateTime fechafinal)
        {
            return new Dpersona().sp_Persona_Reporte(texto, campo, estado, fechaincial, fechafinal);
        }


    }
}
