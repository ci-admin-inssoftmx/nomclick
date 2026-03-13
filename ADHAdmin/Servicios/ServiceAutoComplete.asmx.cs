using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace ADHAdmin
{
    /// <summary>
    /// Descripción breve de WebService1
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class WebService1 : System.Web.Services.WebService
    {

        [WebMethod(EnableSession = true)]
        public List<EntEmpleado> GetCustomerList(string term)

        {
            //Session["AutoCompleteList"] = null;
            int valor = 0;
            string valorBusquedaName = string.Empty;
            string valorBusquedaNo = string.Empty;
            string temporal = "TEMPORAL";
            string[] splitTerm = term.TrimEnd().Split(' ');
            try
            {

                if (splitTerm.Length > 0)
                {
                    //esta realizando una consulta
                    string valorSplit = splitTerm[0].ToUpper();
                    if (temporal.Contains(valorSplit))
                    {
                        valorBusquedaNo = splitTerm[0].ToUpper();
                    }
                    else
                    {
                        Int64 IdEmpleado = Int64.Parse(splitTerm[0]);
                        valorBusquedaNo = splitTerm[0];
                    }

                    if (splitTerm.Length > 1)
                    {
                        //Trae un valor de busqueda de nombre 
                        valorBusquedaName = splitTerm[1].ToUpper();
                        valor = 2;
                    }
                }
            }
            catch (Exception)
            {
                valorBusquedaName = term.ToUpper();
                valor = 1;
            }

            EntAccesoUsuarios EntMedico = null;
            int IdEmpresa = 0;
            int Empleado = 0;
            List<EntEmpleado> result = null;

            if (Session["UsuarioEmpleado"] != null)
            {
                int valorbusqueda = 0;
                EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                Empleado = EntMedico.Empleado.IdEmpleado;
                IdEmpresa = EntMedico.Empleado.Empresa.IdEmpresa;
                // EntSegmentacionOrganizacional privilegios = new BusSegmentacionOrganizacional().ObtenerEntSegmentacionOrganizacional(Empleado);
                // if (privilegios.IdAreaSalud != null)
                //{
                //result = new BusEmpleado().BusquedaEmpleadoNombre(IdEmpresa, Empleado, valorBusquedaNombre(term.ToUpper()), valorbusqueda);
                EntCentroDeTrabajo entCentroDeTrabajo = new MasterService().obtenerSesionCentroDeTrabajo(Empleado);
                    result = new BusEmpleado().BusquedaEmpleadoNombre(IdEmpresa, Empleado, term.ToUpper(), valorbusqueda, entCentroDeTrabajo.idCentroDeTrabajo);
                    Session["AutoCompleteList"] = result;
                //}

            }

            return result;
        }

        private string valorBusquedaNombre(string valorBusquedaNombre)
        {
            string nombre = string.Empty;
            if (valorBusquedaNombre.Contains("-"))
            {
                string[] words = valorBusquedaNombre.Split('-');
                if (words.Length == 2)
                {
                    nombre = words[0];
                }
                else if (words.Length == 3)
                {
                    nombre = words[2];
                }
                else
                {
                    nombre = valorBusquedaNombre;
                }

            }
            else
            {
                nombre = valorBusquedaNombre;
            }
            return nombre;
        }
        //Ampliar Busqueda del colaborador 
        [WebMethod(EnableSession = true)]
        public List<EntEmpleado> getAmpliarBusqueda(string term)

        {
            //Session["AutoCompleteList"] = null;
            int valor = 0;
            string valorBusquedaName = string.Empty;
            string valorBusquedaNo = string.Empty;
            string temporal = "TEMPORAL";
            string[] splitTerm = term.TrimEnd().Split(' ');
            try
            {

                if (splitTerm.Length > 0)
                {
                    //esta realizando una consulta
                    string valorSplit = splitTerm[0].ToUpper();
                    if (temporal.Contains(valorSplit))
                    {
                        valorBusquedaNo = splitTerm[0].ToUpper();
                    }
                    else
                    {
                        Int64 IdEmpleado = Int64.Parse(splitTerm[0]);
                        valorBusquedaNo = splitTerm[0];
                    }

                    if (splitTerm.Length > 1)
                    {
                        //Trae un valor de busqueda de nombre 
                        valorBusquedaName = splitTerm[1].ToUpper();
                        valor = 2;
                    }
                }
            }
            catch (Exception)
            {
                valorBusquedaName = term.ToUpper();
                valor = 1;
            }

            EntAccesoUsuarios EntMedico = null;
            int IdEmpresa = 0;
            List<EntEmpleado> result = null;

            if (Session["UsuarioEmpleado"] != null)
            {
                int Empleado = 0;
                int valorbusqueda = 1;
                EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                Empleado = EntMedico.Empleado.IdEmpleado;
                IdEmpresa = EntMedico.Empleado.Empresa.IdEmpresa;
                //result = new BusEmpleado().BusquedaEmpleadoNombre(IdEmpresa, Empleado, valorBusquedaNombre(term.ToUpper()), valorbusqueda);
                EntCentroDeTrabajo entCentroDeTrabajo = new MasterService().obtenerSesionCentroDeTrabajo(Empleado);
                result = new BusEmpleado().BusquedaEmpleadoNombre(IdEmpresa, Empleado, term.ToUpper(), valorbusqueda, entCentroDeTrabajo.idCentroDeTrabajo);
                Session["AutoCompleteList"] = result;
            }

            return result;
        }
    }
}
