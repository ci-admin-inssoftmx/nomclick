using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace com.inssoftmx.Business
{
    public class BusEmpresas: BusAbstracta
    {
        public int AgregarEmpresa(EntEmpresas Empresa)
        {
            int IdCodigoPostal = new BusCodigosPostales().ObtenerIdCodigoPostal(Empresa.CodigoPostal.CodigoPostal, Empresa.CodigoPostal.IdColonia);
            Empresa.CodigoPostal.IdCP = IdCodigoPostal;
            return new DatEmpresas().AgregarEmpresa(Empresa);

        }
        public int insertaTipoDeLicencias(int idEmpresaInsertada, EntEmpresas empresa)
        {
            return new DatEmpresas().insertarTipodeLicencias(idEmpresaInsertada, empresa);
        }


        public List<EntEmpresas> ObtenerListaEmpresasActivas(int IdEmpresa, int modulo)
        {
            List<EntEmpresas> LstEmpresas = new DatEmpresas().GetListEmpresasActivas(IdEmpresa, modulo);
            return LstEmpresas;
        }

        public List<EntEmpresas> ObtenerListaEmpresas(int IdEmpresa)
        {
            List<EntEmpresas> LstEmpresas = new DatEmpresas().GetListEmpresas(IdEmpresa);
            return LstEmpresas;
        }

        public int EliminarEmpresa(int IdEmpresa)
        {
            return new DatEmpresas().EliminarEmpresa(IdEmpresa);
        }

        public int eliminarLicenciasPlancontratado(int IdEmpresa)
        {
            return new DatEmpresas().eliminarLicenciasPlancontratado(IdEmpresa);
        }

        public int cambiarEstatusEmpleados(int IdEmpresa,int estatus)
        {
            return new DatEmpresas().cambiarEstatusEmpleados(IdEmpresa,estatus);
        }

        public List<EntEmpresas> ObtenerListEmpresasPorNombre(string DescEmpresa)
        {
            List<EntEmpresas> LstEmpresas = new DatEmpresas().GetListEmpresasPorNombre(DescEmpresa);
            return LstEmpresas;
        }


        public EntEmpresas ObtenerEmpresaPorId(int IdEmpresa)
        {
            DatEmpresas datEmpresas = new DatEmpresas();
            EntEmpresas Empresa = datEmpresas.GetEmpresaPorId(IdEmpresa);
            int licencias = datEmpresas.obtenerLicenciasEnUso(IdEmpresa);
            Empresa.LicenciasEnUso = Convert.ToString(licencias);
            return Empresa;
        }

        public int modificarEmpresa(EntEmpresas Empresa)
        {
            DatEmpresas datEmpresas = new DatEmpresas();
     
            int IdCodigoPostal = new BusCodigosPostales().ObtenerIdCodigoPostal(Empresa.CodigoPostal.CodigoPostal, Empresa.CodigoPostal.IdColonia);
            Empresa.CodigoPostal.IdCP = IdCodigoPostal;
            int lineasAfectadas = datEmpresas.actualizaDatosEmpresa(Empresa);
            int updatePlan = datEmpresas.actualizaPlanContratado(Empresa);

            return lineasAfectadas > 0 && updatePlan > 0 ? 1 : lineasAfectadas == 0 ? 6 : 7;

        }

        public string ActualizarInfoEmpresa(EntEmpresas Empresa)
        {
            DatEmpresas datEmpresas =  new DatEmpresas();
            int IdCodigoPostal = new BusCodigosPostales().ObtenerIdCodigoPostal(Empresa.CodigoPostal.CodigoPostal, Empresa.CodigoPostal.IdColonia);
            Empresa.CodigoPostal.IdCP = IdCodigoPostal;
            int LineasAfectadas = 0;
            int updatePlan = 0;
            if (Empresa.Logo != null && Empresa.Logo.Length > 0)
            {
                LineasAfectadas = datEmpresas.ActualizarInfoEmpresa(Empresa);
                updatePlan = datEmpresas.actualizaPlanContratado(Empresa);
            }
            else
            {
                LineasAfectadas = new DatEmpresas().ActualizaInfoEmpresaSnfoto(Empresa);
                updatePlan = datEmpresas.actualizaPlanContratado(Empresa);
            }
            
            if (LineasAfectadas != 0)
            {
                return "01";
            }

            return "04";
        }

        //public List<EntEmpresas> ObtenerEmpresasPadre()
        //{
        //    List<EntEmpresas> LstEmpresas = new DatEmpresas().GetListEmpresasActivas();
        //    return LstEmpresas;
        //}

        public List<EntEmpresas> ObtenerListaSubEmpresasActivas(int IdEmpresa)
        {
            List<EntEmpresas> LstEmpresa = new DatEmpresas().GetListSubEmpresasActivas(IdEmpresa);
            return LstEmpresa;
        }

        public List<EntEmpresas> ObtenerListaSubEmpresas(int IdEmpresa)
        {
            List<EntEmpresas> LstEmpresa = new DatEmpresas().GetListSubEmpresas(IdEmpresa);
            return LstEmpresa;
        }

        public List<EntEmpresas> ObtenerListaSubEmpresasPorNombre(int IdEmpresa, string DescSubEmpresa)
        {
            List<EntEmpresas> LstEmpresa = new DatEmpresas().GetListSubEmpresasPorNombre(IdEmpresa, DescSubEmpresa);
            return LstEmpresa;
        }

        public List<EntEmpresas> ObtenerListaSubEmpresasActivasPorNombre(int IdEmpresa, string DescSubEmpresa)
        {
            List<EntEmpresas> LstEmpresa = new DatEmpresas().GetListSubEmpresasActivasPorNombre(IdEmpresa, DescSubEmpresa);
            return LstEmpresa;
        }

        public EntEmpresas ObtenerSubEmpresaPorId(int IdEmpresa)
        {
            EntEmpresas Empresa = new DatEmpresas().GetSubEmpresaPorId(IdEmpresa);
            return Empresa;
        }

        public List<EntEmpresas> ObtenerEmpresasPadre(int IdEmpresa)
        {
            List<EntEmpresas> LstEmpresas = new DatEmpresas().GetEmpresasPadre(IdEmpresa);
            return LstEmpresas;
        }
        public List<EntEmpresas> ObtenerEmpresasPadreSindicato(int IdEmpresa, int idEmpresaSesion)
        {
            List<EntEmpresas> LstEmpresas = new DatEmpresas().GetEmpresasPadreSindicato(IdEmpresa, idEmpresaSesion);
            return LstEmpresas;
        }

        public EntEmpresas obtenerIdEmpresaCentroTrabajo(int idCentroTrabajo)
        {
            return new DatEmpresas().obtenerIdEmpresaCentroTrabajo(idCentroTrabajo);
        }

        public List<EntEmpresas> ObtenerEmpresasPadreAsignadas(EntAccesoUsuarios sesionUsuario)
        {
            List<EntEmpresas> LstEmpresas = new DatEmpresas().GetEmpresasPadreAsignadas(sesionUsuario);
            return LstEmpresas;
        }

        public List<EntEmpresas> ObtenerEmpresaAsignada(int idEmpresa)
        {
            List<EntEmpresas> LstEmpresas = new DatEmpresas().GetEmpresaAsignada(idEmpresa);
            return LstEmpresas;
        }


        public List<EntEmpresas> ObtenerEmpresasPadreCorporativas(int idEmpresa)
        {
            List<EntEmpresas> LstEmpresas = new DatEmpresas().GetEmpresasPadreCorporativas(idEmpresa);
            return LstEmpresas;
        }

        public List<EntEmpresas> ObtenerEmpresasHijo(int IdEmpresa)
        {
            List<EntEmpresas> LstEmpresas = new DatEmpresas().GetEmpresasHijo(IdEmpresa);
            return LstEmpresas;
        }

        public EntEmpresas ObtenerFotoEmpresasporId(int IdEmpresa)
        {
           EntEmpresas FotografiaEmpresas = new DatEmpresas().GetSubEmpresaPorId(IdEmpresa);
            return FotografiaEmpresas;
        }

        public byte[] ObtenerFotoEmpresasporByteId(int IdEmpresa)
        {
            byte[] FotografiaEmpresas = new DatEmpresas().GetEmpresaFotografiaBytePorId(IdEmpresa);
            return FotografiaEmpresas;
        }

        public string ObtenerAvisoPrivacidad(int IdEmpresa)
        {
            string AvisoPrivacidad = new DatEmpresas().ObtenerAvisoPrivacidad(IdEmpresa);
            return AvisoPrivacidad;
        }

        public Boolean existeRFC(string rfc)
        {
            return new DatEmpresas().existeRFC(rfc);

        }
        /// <summary>
        /// metodo que obtiene la validacion si la empresa tiene licencias para dar de alta empleados
        /// </summary>
        /// <param name="idEmpresa"> identificador de empresa o subempresa</param>
        /// <param name="tipoCatalogo"> identificador del grupo de catalogo para obtener el numero de licencias</param>
        /// <returns>valor logico (false no contiene licencias, true contiene licencias) </returns>
        public int tieneLicenciasDisponibles (int idEmpresa, string modulo)
        {
            return new DatEmpresas().tieneLicencias(idEmpresa, modulo);
        }

        public string ObtenerImagenEmpresaPadre(int idEmpresa)
        {
            string imagen = "";
            byte[] fotografiaEmpresas =  new DatEmpresas().GetEmpresaFotografiaBytePorId(idEmpresa);
            if(fotografiaEmpresas != null)
            {
                imagen = Convert.ToBase64String(fotografiaEmpresas);
            }
            return imagen;
        }
    }
}
