using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using com.inssoftmx.Utils;

namespace ADHAdmin.Servicios
{
    /// <summary>
    /// Descripción breve de ServiceSubEmpresa
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceSubEmpresa : System.Web.Services.WebService
    {
        private static EntEmpresas Empresa;
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        [WebMethod(EnableSession = true)]
        public int AgregarSubEmpresa(string[] parametros)
        {
            int resultado = 0;
            EntEmpresas Empresa = ObtenerInfoEmpresa(parametros);

            if (validaLicenciasPadre(Empresa.licenciasAsignadas, Empresa.IdEmpresaPadre))
            {
                int idEmpresaInsertada = new BusEmpresas().AgregarEmpresa(Empresa);
                if (idEmpresaInsertada > 0) {
                    int idPlan = new BusEmpresas().insertaTipoDeLicencias(idEmpresaInsertada,Empresa);
                    resultado = idPlan > 0 ? 1 : 0;
                }              
            }
            else {
                log.Info("Las licencias por asignar superan las licencias vigentes.");           
                resultado = 5;
            }
           
            return resultado;
        }
       
        private bool validaLicenciasPadre(int licenciasPorAsignar, int idEmpresaPadre)
        {
            if (licenciasPorAsignar > 0 ) {

                int licenciasDisponibles = new BusEmpresas().tieneLicenciasDisponibles(idEmpresaPadre, "Empresas");
                 
                return licenciasPorAsignar <= licenciasDisponibles;
            }
            return true;
        }


        public EntEmpresas ObtenerInfoEmpresa(string[] parametros)
        {
            
            Empresa = new EntEmpresas();
            Empresa.IdEmpresa = Convert.ToInt32(parametros[14]);
            Empresa.IdEmpresaPadre = Convert.ToInt32(parametros[0]);
            Empresa.DescEmpresa = parametros[1];
            Empresa.RFC = parametros[2];
            Empresa.RazonSocial = parametros[3];
            Empresa.RepresentanteLegal = parametros[4];
            Empresa.Calle = parametros[7];
            Empresa.NumeroExterior = parametros[8];
            Empresa.NumeroInterior = parametros[9];
            Empresa.CodigoPostal = new EntCodigosPostales();
            Empresa.CodigoPostal.CodigoPostal = parametros[5];
            Empresa.CodigoPostal.IdColonia = parametros[6];
            Empresa.AvisoPrivacidad = parametros[10].Replace("'", "");
            Empresa.Estatus = Convert.ToInt32(parametros[13]);
            if (!string.IsNullOrEmpty(parametros[11]))
            {
                Byte[] desenriptar = Convert.FromBase64String(parametros[11]);
                Empresa.Logo = desenriptar;
            }
            else
            {
                Empresa.Logo = Encoding.UTF8.GetBytes("");
            }
            Empresa.ClaveGiro = parametros[15];
            Empresa.IdGrupo = Convert.ToInt32(UtTipoCatNom035.GIROS);
            Empresa.Telefono = parametros[16];
            if (parametros[17] != null ){
                if ("SI".Equals(Convert.ToString(parametros[17])))
                {
                    Empresa.eslicenciBajoDemanda = 1;
                }
                else {
                    Empresa.licenciasAsignadas = Convert.ToInt32(parametros[17]);
                }
            }
            return Empresa;
        }


        [WebMethod(EnableSession = true)]
        public List<EntEmpresas> ObtenerEmpresasPadre()
        {
            EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            List<EntEmpresas> LstEmpresasPadre = new BusEmpresas().ObtenerEmpresasPadre(AccesoUsuario.Empleado.Empresa.IdEmpresa);
            return LstEmpresasPadre;
        }

        [WebMethod(EnableSession = true)]
        public List<EntEmpresas> ObtenerEmpresasPadreCorporativas()
        {
            EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            int idEmpresa = 1;//AccesoUsuario != null ? AccesoUsuario.Empleado.Empresa.IdEmpresa : 2;
            List <EntEmpresas> LstEmpresasPadre = new BusEmpresas().ObtenerEmpresasPadreCorporativas(idEmpresa);
            return LstEmpresasPadre;
        }

        [WebMethod(EnableSession = true)]
        public List<EntEmpresas> ObtenerSubEmpresasActivas(int IdEmpresa)
        {
            List<EntEmpresas> LstEmpresas = new BusEmpresas().ObtenerListaSubEmpresasActivas(IdEmpresa);
            return LstEmpresas;
        }

        [WebMethod(EnableSession = true)]
        public List<EntEmpresas> ObtenerSubEmpresas(int IdEmpresa)
        {
            List<EntEmpresas> LstEmpresas = new BusEmpresas().ObtenerListaSubEmpresas(IdEmpresa);
            return LstEmpresas;
        }

        [WebMethod(EnableSession = true)]
        public List<EntEmpresas> ObtenerSubEmpresasActivasPorNombre(int IdEmpresa, string DescEmpresa)
        {
            List<EntEmpresas> LstEmpresas = new BusEmpresas().ObtenerListaSubEmpresasActivasPorNombre(IdEmpresa, DescEmpresa);
            return LstEmpresas;
        }

        [WebMethod(EnableSession = true)]
        public List<EntEmpresas> ObtenerSubEmpresasPorNombre(int IdEmpresa, string DescEmpresa)
        {
            List<EntEmpresas> LstEmpresas = new BusEmpresas().ObtenerListaSubEmpresasPorNombre(IdEmpresa, DescEmpresa);
            return LstEmpresas;
        }

        [WebMethod(EnableSession = true)]
        public EntEmpresas ObtenerSubEmpresaPorId(int IdEmpresa)
        {
            EntEmpresas Empresa = new BusEmpresas().ObtenerSubEmpresaPorId(IdEmpresa);
            return Empresa;
        }

        [WebMethod(EnableSession = true)]
        public int EliminarEmpresa(int idEmpresa)
        {
            return new BusEmpresas().EliminarEmpresa(idEmpresa);
        }

        [WebMethod(EnableSession = true)]
        public string ModificarSubEmpresa(string[] parametros)
        {
            string Codigo = "01";
            BusEmpresas busEmpresas = new BusEmpresas();
            Empresa = ObtenerInfoEmpresa(parametros);

            if (validaLicenciasPadre(Empresa.licenciasAsignadas, Empresa.IdEmpresaPadre))
            {
               
                Codigo = busEmpresas.ActualizarInfoEmpresa(Empresa);
                busEmpresas.cambiarEstatusEmpleados(Empresa.IdEmpresa, Empresa.Estatus);

            }
            else {
                log.Info("Las licencias por asignar superan las licencias vigentes.");
                Codigo = "05";
            }


            return Codigo;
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
    }
}
