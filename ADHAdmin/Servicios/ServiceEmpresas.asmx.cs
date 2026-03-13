using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using com.inssoftmx.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;

namespace ADHAdmin
{
    /// <summary>
    /// Summary description for ServiceEmpresas
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceEmpresas : System.Web.Services.WebService
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
       

        [WebMethod(EnableSession = true)]
        /*
         * Metodo que da de alta una empresa
         * @paramas parametros campos de formulario
         * return el numero de filas insertadas
         */
        public int agregaEmpresa(string[] parametros)
        {
            EntEmpresas Empresa = new EntEmpresas();
            Empresa = ObtenerInfoEmpresaAlta(parametros);
            return new BusEmpresas().AgregarEmpresa(Empresa); ;
        }

        [WebMethod(EnableSession = true)]
        /*
         * Metodo que da de alta una empresa
         * @paramas parametros campos de formulario
         * return el numero de filas insertadas
         */
        public int guardaDatosEmpresa(EntEmpresas datosEmpresa)
        {
            int resultado = 0;
            try {

                BusEmpresas busEmpresas = new BusEmpresas();
                datosEmpresa.IdGrupo = Convert.ToInt32(UtTipoCatNom035.GIROS);
                datosEmpresa.Logo = base64ToByteArray(datosEmpresa.logoStr);
                datosEmpresa.IdEmpresaPadre = 1; //todos los cooporativos naceran con el id padre 1
                int validaLicencias = validaLicenciasPadre(datosEmpresa);
                if (validaLicencias == 1)
                {

                    int idEmpresaInsertada = busEmpresas.AgregarEmpresa(datosEmpresa);
                    if (idEmpresaInsertada > 0)
                    {
                        int idPlan = busEmpresas.insertaTipoDeLicencias(idEmpresaInsertada, datosEmpresa);
                        resultado = idPlan > 0 ? 1 : 0;
                    }
                }
                else {
                    resultado = validaLicencias;
                }
            }
            catch (Exception ex) {
                log.Error(this, ex);
            }
            
            return resultado; 
        }

        public Byte[] base64ToByteArray(string base64) {

            Byte[] desencriptar = null;
            if (base64 != null && base64.Length > 0)
            {
                try
                {

                    desencriptar = Convert.FromBase64String(base64);
                }
                catch (Exception ex)
                {
                    log.Error(this, ex);
                }

            }
            else {
                desencriptar = new byte[16];
            }
            return desencriptar;
        }

        public int obtenerIdEmpresaPadre() {
            EntAccesoUsuarios accesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            if (accesoUsuario != null && accesoUsuario.Empleado != null
                && accesoUsuario.Empleado.Empresa != null )
            {
                return accesoUsuario.Empleado.Empresa.IdEmpresa;

            }
            return 0;
        }


        public int validaLicenciasPadre(EntEmpresas datosEmpresa)
        {
            int  resultado = 0;
            int idEmpresa = datosEmpresa.IdEmpresa == 0 ? datosEmpresa.IdEmpresaPadre : datosEmpresa.IdEmpresa;
            int licenciasDisponibles = new BusEmpresas().tieneLicenciasDisponibles(idEmpresa, "Empresas");
            if (licenciasDisponibles == 0 && datosEmpresa.eslicenciBajoDemanda == 1)
            {
                resultado = 3;
            }
            else if (licenciasDisponibles > 0)
            {
                int licenciasPorAsignar = datosEmpresa.licenciasAsignadas;
                resultado =  licenciasPorAsignar <= licenciasDisponibles ? 1 : 5;
            }

            return resultado; 
        }




        /*
         * Metodo que llena la Entidad de Empresas para alta y modificacion
         * @parametros parametros campos de formulario
         * return EntEmpresa
         */
        public EntEmpresas ObtenerInfoEmpresaAlta(string[] parametros)
        {
            EntEmpresas Empresa = new EntEmpresas();
            EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            Empresa.IdEmpresa = Convert.ToInt32(AccesoUsuario.Empleado.Empresa.IdEmpresa);
            Empresa.IdEmpresaPadre = AccesoUsuario.Empleado.Empresa.IdEmpresa;
            Empresa.DescEmpresa = parametros[0];
            Empresa.RFC = parametros[1];
            Empresa.RazonSocial = parametros[2];
            Empresa.RepresentanteLegal = parametros[3];
            Empresa.Calle = parametros[6];
            Empresa.NumeroExterior = parametros[7];
            Empresa.NumeroInterior = parametros[8];
            Empresa.CodigoPostal = new EntCodigosPostales();
            Empresa.CodigoPostal.CodigoPostal = parametros[4];
            Empresa.CodigoPostal.IdColonia = parametros[5];
            Empresa.AvisoPrivacidad = parametros[13].Replace("'", "");
            if (parametros[14] != "" && parametros[14] != null)
            {
                Byte[] desencriptar = Convert.FromBase64String(parametros[14]);
                Empresa.Logo = desencriptar;
            }
            else
            {
                Empresa.Logo = Encoding.UTF8.GetBytes("");

            }

            return Empresa;
        }

        public EntEmpresas ObtenerInfoEmpresaModificacion(string[] parametros)
        {
            EntEmpresas Empresa = new EntEmpresas();
           
            EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            Empresa.IdEmpresa = Convert.ToInt32(AccesoUsuario.Empleado.Empresa.IdEmpresa);
            Empresa.IdEmpresaPadre = AccesoUsuario.Empleado.Empresa.IdEmpresa;
            Empresa.DescEmpresa = parametros[0];
            Empresa.RFC = parametros[1];
            Empresa.RazonSocial = parametros[2];
            Empresa.RepresentanteLegal = parametros[3];
            Empresa.Calle = parametros[6];
            Empresa.NumeroExterior = parametros[7];
            Empresa.NumeroInterior = parametros[8];
            Empresa.CodigoPostal = new EntCodigosPostales();
            Empresa.CodigoPostal.CodigoPostal = parametros[4];
            Empresa.CodigoPostal.IdColonia = parametros[5];
            Empresa.AvisoPrivacidad = parametros[13].Replace("'", "");
            if (parametros[16] != "" && parametros[16] != null)
            {
                Empresa.Estatus = Convert.ToInt32(parametros[16]);
            }
            else
            {
                Empresa.Estatus = 1;
            }


            if (parametros[14] != "" && parametros[14] != null)
            {
                Byte[] desencriptar = Convert.FromBase64String(parametros[14]);
                Empresa.Logo = desencriptar;
            }
            else
            {
                Empresa.Logo = Encoding.UTF8.GetBytes("");

            }
            Empresa.IdGrupo = Convert.ToInt32(UtTipoCatNom035.GIROS);
            Empresa.ClaveGiro = parametros[17];
            Empresa.Telefono = parametros[18];
            return Empresa;
        }
        /*
         * Metodo que llena el combo de colonias de alta y modificacion de empresa
         * @paramas cp 
         * @return  List<EntCodigosPostales>
         */
        [WebMethod(EnableSession = true)]
        public List<EntCodigosPostales> llenaColonias(string cp)
        {
            List<EntCodigosPostales> LstCodigosPostales = new BusCodigosPostales().ObtenerColonias(cp);

            return LstCodigosPostales;
        }

        /*
         * Metodo que contiene delegacion, ciudad, estado  pais dependiendo el 
         * @paramas cp 
         * @paramas colonia
         * return EntCodigosPostales
         */
        [WebMethod(EnableSession = true)]
        public EntCodigosPostales obtenerDireccion(string cp, string idColonia)
        {
            return new BusCodigosPostales().ObtenerDireccion(cp, idColonia);
        }

        /*
         * Metodo que modifica la empresa
         * @params parametros campos de formulario
         * @return 01 empresa fue actualizada, 04 no se pudo actualizar la empresa
         */
        [WebMethod(EnableSession = true)]
        public string modificarEmpresa(string[] parametros)
        {
            EntEmpresas Empresa = new EntEmpresas();
            Empresa = ObtenerInfoEmpresaModificacion(parametros);
            return new BusEmpresas().ActualizarInfoEmpresa(Empresa);
        }

        [WebMethod(EnableSession = true)]
        public List<EntEmpresas> obtenerListaEmpresasActivas(int modulo)
        {
            int idEmpresa = 1;//todos los cooporativos naceran con el id padre 1
            return new BusEmpresas().ObtenerListaEmpresasActivas(idEmpresa, modulo);
        }

        /*
         * Metodo que borra la empresa
         * @param id de empresa
         * @return 1=se borro empresa 0=no se borro empresa
         */
        [WebMethod(EnableSession = true)]
        public int borrarEmpresa(int idEmpresa)
        {
            BusEmpresas busEmpresas = new BusEmpresas();
            int update = busEmpresas.EliminarEmpresa(idEmpresa);
            if (update > 0) {
                busEmpresas.eliminarLicenciasPlancontratado(idEmpresa);
                busEmpresas.cambiarEstatusEmpleados(idEmpresa,0);
            }
            return update;
        }

        /*
         * Metodo que consulta la empresa
         * @param id de empresa
         * @return EntEmpresa
         */
        [WebMethod(EnableSession = true)]
        public EntEmpresas consultaEmpresa(int idEmpressa)
        {
            EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            return new BusEmpresas().ObtenerEmpresaPorId(idEmpressa);
        }

        /*
         * Metodo que consulta el rfc
         * @param rfc
         * @return EntEmpresa
         */
        [WebMethod(EnableSession = true)]
        public bool existeRFC(string rfc)
        {
            return new BusEmpresas().existeRFC(rfc);
        }

        [WebMethod(EnableSession = true)]
        public int modificarEmpresa(EntEmpresas datosEmpresa)
        {
            int resultado = 0;
            try
            {

                BusEmpresas busEmpresas = new BusEmpresas();
                datosEmpresa.IdGrupo = Convert.ToInt32(UtTipoCatNom035.GIROS);
                datosEmpresa.Logo = base64ToByteArray(datosEmpresa.logoStr);
                datosEmpresa.IdEmpresaPadre = 1;//todos los cooporativos naceran con el id padre 1
                int idEmpresaModificada = 0;

                if (datosEmpresa.IdEmpresa == 2)
                {
                    idEmpresaModificada = busEmpresas.modificarEmpresa(datosEmpresa);
                    resultado = idEmpresaModificada > 0 ? 1 : 0;
                }
                else {
                    int validaLicencias = validaLicenciasPadre(datosEmpresa);
                    if (validaLicencias == 1)
                    {
                        idEmpresaModificada = busEmpresas.modificarEmpresa(datosEmpresa);
                        resultado = idEmpresaModificada > 0 ? 1 : 0;
                    }
                    else {
                        resultado = validaLicencias;
                    }
                }  
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
            }

            return resultado;
        }
    }
}

