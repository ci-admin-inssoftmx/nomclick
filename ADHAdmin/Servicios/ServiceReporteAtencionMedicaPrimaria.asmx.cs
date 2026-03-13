using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Services;

namespace ADHAdmin.Servicios
{
    /// <summary>
    /// Descripción breve de ServiceReporteAtencionMedicaPrimaria
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceReporteAtencionMedicaPrimaria : System.Web.Services.WebService
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        [WebMethod(EnableSession = true)]
        public List<EntTipoConsulta> ObtenerTiposConsulta()//Método que obtiene los tipos de consulta de nota de evolución
        {
            List<EntTipoConsulta> LstTiposConsulta = new BusCatTipoAtencionMedica().obtenerTipoConsulta();
            return LstTiposConsulta;
        }

        [WebMethod(EnableSession = true)]
        public string TablaPiramidePermisos()//Método que obtiene la pirámide de visualización dependiendo de los permisos que tiene el usuario
        {
            try
            {
                EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                int IdEmpleado = Convert.ToInt32(AccesoUsuario.Empleado.IdEmpleado);
                int IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;
                List<EntCatUnidadNegocio> tablaGeneralEmpleado = new BusReporteAtencionMedicaPrimaria().ObtenerPrivilegiosPorUsuario(IdEmpleado, IdEmpresa);

                string strDatos = string.Empty;
                //se forma el json que utiliza la herramienta para crear el árbol
                if (tablaGeneralEmpleado.Count > 0)
                {
                    strDatos = "[";

                    var areaSalud = tablaGeneralEmpleado.Select(x => x.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud).Distinct().ToList();
                    foreach (var area in areaSalud)
                    {
                        #region Area de salud
                        var selArea = tablaGeneralEmpleado.Select(x => x).Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area).FirstOrDefault();
                        selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud = selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud.Replace("\n", "");
                        selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud = selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud.Replace("\t", "");
                        //if (areaSalud.First() == area)
                        //{
                        //    strDatos = strDatos + " nodes: [";
                        //}
                        strDatos = strDatos + "{";
                        strDatos = strDatos + " text:" + "'" + selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud + "',";
                        strDatos = strDatos + "";

                        var catDivision = tablaGeneralEmpleado.Select(x => x)
                             .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area)
                             .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision).Distinct().ToList();
                        foreach (var division in catDivision)
                        {
                            #region División
                            var selDivision = tablaGeneralEmpleado.Select(x => x).
                                                Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division)
                                                .FirstOrDefault();
                            selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision = selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision.Replace("\n", "");
                            selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision = selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision.Replace("\t", "");

                            if (catDivision.First() == division)
                            {
                                strDatos = strDatos + " nodes: [";
                            }

                            strDatos = strDatos + "{";
                            strDatos = strDatos + "tags: ['" + selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision + "']," + " text:" + "'" + selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision + "',";
                            strDatos = strDatos + "";

                            var catTerritorio = tablaGeneralEmpleado.Select(x => x)
                               .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision)
                               .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio).Distinct().ToList();
                            foreach (var territorio in catTerritorio)
                            {
                                var selTerritorio = tablaGeneralEmpleado.Select(x => x).
                                    Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio)
                                    .FirstOrDefault();

                                selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio = selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio.Replace("\n", "");
                                selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio = selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio.Replace("\t", "");

                                if (catTerritorio.First() == territorio)
                                {
                                    strDatos = strDatos + " nodes: [";
                                }

                                strDatos = strDatos + "{";
                                strDatos = strDatos + "tags: ['" + selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio + "']," + " text:" + "'" + selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio + "',";
                                strDatos = strDatos + "";


                                var catEstatal = tablaGeneralEmpleado.Select(x => x)
                                    .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio)
                                    .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio).Distinct().ToList();


                                foreach (var estatal in catEstatal)
                                {
                                    var selEstatal = tablaGeneralEmpleado.Select(x => x).
                                       Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                        && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                        && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                        && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal)
                                       .FirstOrDefault();

                                    selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio = selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio.Replace("\n", "");
                                    selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio = selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio.Replace("\t", "");

                                    if (catEstatal.First() == estatal)
                                    {
                                        strDatos = strDatos + " nodes: [";
                                    }

                                    strDatos = strDatos + "{";
                                    strDatos = strDatos + "tags: ['" + selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio + "']," + " text:" + "'" + selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio + "',";
                                    strDatos = strDatos + "";


                                    var catRegion = tablaGeneralEmpleado.Select(x => x)
                                    .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                           && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                           && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                           && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal)
                                    .Select(y => y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta).Distinct().ToList();
                                    foreach (var region in catRegion)
                                    {
                                        var selRegion = tablaGeneralEmpleado.Select(x => x).
                                            Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                             && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                             && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                             && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                             && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region).FirstOrDefault();

                                        selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta = selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta.Replace("\n", "");
                                        selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta = selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta.Replace("\t", "");

                                        if (catRegion.First() == region)
                                        {
                                            strDatos = strDatos + " nodes: [";
                                        }

                                        strDatos = strDatos + "{";
                                        strDatos = strDatos + "tags: ['" + selRegion.LugarTrabajo.RegionPlanta.IdCatRegionPlanta + "']," + " text:" + "'" + selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta + "',";
                                        strDatos = strDatos + "";

                                        var catLugarTrabajo = tablaGeneralEmpleado.Select(x => x)
                                             .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                               && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region)
                                            .Select(y => y.LugarTrabajo.IdCatLugarTrabajo).Distinct().ToList();

                                        foreach (var lugarTrabajo in catLugarTrabajo)
                                        {
                                            var selLugarTrabajo = tablaGeneralEmpleado.Select(x => x).
                                                Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                                 && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region
                                                 && y.LugarTrabajo.IdCatLugarTrabajo == lugarTrabajo).FirstOrDefault();

                                            selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo = selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo.Replace("\n", "");
                                            selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo = selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo.Replace("\t", "");

                                            if (catLugarTrabajo.First() == lugarTrabajo)
                                            {
                                                strDatos = strDatos + " nodes: [";
                                            }

                                            strDatos = strDatos + "{";
                                            strDatos = strDatos + "tags: ['" + selLugarTrabajo.LugarTrabajo.IdCatLugarTrabajo + "']," + " text:" + "'" + selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo + "',";
                                            strDatos = strDatos + "";

                                            var catUnidadNegocio = tablaGeneralEmpleado.Select(x => x)
                                                 .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                                   && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                                   && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                                   && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                                   && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region
                                                   && y.LugarTrabajo.IdCatLugarTrabajo == lugarTrabajo)
                                                   .Select(y => y.IdCatUnidadNegocio).Distinct().ToList();

                                            foreach (var unidadNegocio in catUnidadNegocio)
                                            {
                                                var selUnidadNegocio = tablaGeneralEmpleado.Select(x => x).
                                                    Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                                     && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region
                                                     && y.LugarTrabajo.IdCatLugarTrabajo == lugarTrabajo
                                                     && y.IdCatUnidadNegocio == unidadNegocio).FirstOrDefault();

                                                selUnidadNegocio.DescCatUnidadNegocio = selUnidadNegocio.DescCatUnidadNegocio.Replace("\n", "");
                                                selUnidadNegocio.DescCatUnidadNegocio = selUnidadNegocio.DescCatUnidadNegocio.Replace("\t", "");

                                                if (catUnidadNegocio.First() == unidadNegocio)
                                                {
                                                    strDatos = strDatos + " nodes: [";
                                                }

                                                strDatos = strDatos + "{";
                                                strDatos = strDatos + "tags: ['" + selUnidadNegocio.IdCatUnidadNegocio + "']," + " text:" + "'" + selUnidadNegocio.DescCatUnidadNegocio + "'";
                                                strDatos = strDatos + "";

                                                if (catUnidadNegocio.Last() == unidadNegocio)
                                                {
                                                    strDatos = strDatos + "}]";
                                                }
                                                else
                                                {
                                                    strDatos = strDatos + "},";
                                                }

                                            }// Cierra Foreach unidadNegocio



                                            if (catLugarTrabajo.Last() == lugarTrabajo)
                                            {
                                                strDatos = strDatos + "}]";
                                            }
                                            else
                                            {
                                                strDatos = strDatos + "},";
                                            }
                                        }// Cierre de foreach de Lugar de trabajo 


                                        if (catRegion.Last() == region)
                                        {
                                            strDatos = strDatos + "}]";
                                        }
                                        else
                                        {
                                            strDatos = strDatos + "},";
                                        }
                                    }// Cierre de foreach de Region

                                    if (catEstatal.Last() == estatal)
                                    {
                                        strDatos = strDatos + "}]";
                                    }
                                    else
                                    {
                                        strDatos = strDatos + "},";
                                    }
                                }// Cierre de foreach de Estatal

                                if (catTerritorio.Last() == territorio)
                                {
                                    strDatos = strDatos + "}]";
                                }
                                else
                                {
                                    strDatos = strDatos + "},";
                                }
                            }// Cierre de forech de territorio  

                            if (catDivision.Last() == division)
                            {
                                strDatos = strDatos + "}]";
                            }
                            else
                            {
                                strDatos = strDatos + "},";
                            }
                            #endregion
                        }// Cierre de forech de division 

                        if (areaSalud.Last() == area)
                        {
                            //strDatos = strDatos + "}]";
                        }
                        else
                        {
                            strDatos = strDatos + "},";
                        }
                        #endregion
                    }//Cierre de forech de Area de salud 

                    strDatos = strDatos + "}]";
                }

                return strDatos;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        [WebMethod(EnableSession = true)]
        public string GenerarReporteTiposAtencion(string[] parametros)
        {
            try
            {
                string FechaInicio = parametros[0].Split('-')[0].Trim();
                string FechaFin = parametros[0].Split('-')[1].Trim();
                string Generos = parametros[1].ToString();
                string TiposConsulta = parametros[2].ToString();
                string UnidadNegocio = parametros[3].ToString().TrimEnd(',');
                string strDatos = string.Empty;

                EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                int IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;

                List<EntCatTipoAtencionMedica> TiposAtencion = new BusReporteAtencionMedicaPrimaria().ObtenerTotalTiposAtencion(FechaInicio, FechaFin, Generos, TiposConsulta, UnidadNegocio, IdEmpresa);
                
                if (TiposAtencion.Count > 0)
                {
                    strDatos = "[['Tipo de atención médica','Consultas'],";
                    foreach (EntCatTipoAtencionMedica entidad in TiposAtencion)
                    {
                        //Datos de las columnas(mostrar en el chart)
                        strDatos = strDatos + "[";
                        strDatos = strDatos + "'" + entidad.DescTipoAtencionMedica + "'" + "," + entidad.IdCatTipoAtencionMedica;
                        strDatos = strDatos + "],";
                    }

                    strDatos = strDatos.TrimEnd(',') + "]"; 
                }

                return strDatos;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        [WebMethod(EnableSession = true)]
        public string GenerarReporteTiposEnfermedad(string[] parametros)
        {
            try
            {
                string FechaInicio = parametros[0].Split('-')[0].Trim();
                string FechaFin = parametros[0].Split('-')[1].Trim();
                string Generos = parametros[1].ToString();
                string TiposConsulta = parametros[2].ToString();
                string UnidadNegocio = parametros[3].ToString().TrimEnd(',');
                string strDatos = string.Empty;

                EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                int IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;

                List<EntGrupoEnfermedades> TiposEnfermedad = new BusReporteAtencionMedicaPrimaria().ObtenerTotalEnfermedadesGenerales(FechaInicio, FechaFin, Generos, TiposConsulta, UnidadNegocio, IdEmpresa);
                
                if (TiposEnfermedad.Count > 0)
                {
                    strDatos = "[['Tipo de enfermedad','Consultas'],";
                    foreach (EntGrupoEnfermedades entidad in TiposEnfermedad)
                    {
                        //Datos de las columnas(mostrar en el chart)
                        strDatos = strDatos + "[";
                        strDatos = strDatos + "'" + entidad.descGrupoEnfermedad + "'" + "," + entidad.idGrupoEnfermedad;
                        strDatos = strDatos + "],";
                    }

                    strDatos = strDatos.TrimEnd(',') + "]"; 
                }

                return strDatos;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        [WebMethod(EnableSession = true)]
        public List<EntGenero> ObtenerTotalesPorGenero(string[] parametros)
        {
            try
            {
                string FechaInicio = parametros[0].Split('-')[0].Trim();
                string FechaFin = parametros[0].Split('-')[1].Trim();
                string Generos = parametros[1].ToString();
                string TiposConsulta = parametros[2].ToString();
                string UnidadNegocio = parametros[3].ToString().TrimEnd(',');

                EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                int IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;

                List<EntGenero> TotalGeneros = new BusReporteAtencionMedicaPrimaria().ObtenerTotalTiposAtencionPorGenero(FechaInicio, FechaFin, Generos, TiposConsulta, UnidadNegocio, IdEmpresa);
                return TotalGeneros;
                
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        [WebMethod(EnableSession = true)]
        public List<EntTipoConsulta> ObtenerTotalesPorTipoConsulta(string[] parametros)
        {
            try
            {
                string FechaInicio = parametros[0].Split('-')[0].Trim();
                string FechaFin = parametros[0].Split('-')[1].Trim();
                string Generos = parametros[1].ToString();
                string TiposConsulta = parametros[2].ToString();
                string UnidadNegocio = parametros[3].ToString().TrimEnd(',');

                EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                int IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;

                List<EntTipoConsulta> TotalTiposConsulta = new BusReporteAtencionMedicaPrimaria().GetTotalTiposAtencionPorTipoConsulta(FechaInicio, FechaFin, Generos, TiposConsulta, UnidadNegocio, IdEmpresa);
                return TotalTiposConsulta;

            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        [WebMethod(EnableSession = true)]
        public string ObtenerResultadosArbol(string UnidadesNegocio)
        {
            try
            {
                EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                int IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;

                List<EntCatUnidadNegocio> ResultadosArbol = new BusReporteAtencionMedicaPrimaria().ObtenerResultadosArbol(UnidadesNegocio, IdEmpresa);

                string strDatos = string.Empty;
                #region Area de salud
                var areaSalud = ResultadosArbol.Select(x => x.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud).Distinct().ToList();
                foreach (var area in areaSalud)
                {
                    var selArea = ResultadosArbol.Select(x => x).
                        Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area).FirstOrDefault();

                    selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud = selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud.Replace("\n", "");
                    selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud = selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud.Replace("\t", "");

                    strDatos += selArea.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud + ", ";

                    #region División
                    var catDivision = ResultadosArbol.Select(x => x)
                                     .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area)
                                     .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision).Distinct().ToList();

                    foreach (var division in catDivision)
                    {
                        
                        var selDivision = ResultadosArbol.Select(x => x).
                                            Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                             && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division)
                                            .FirstOrDefault();

                        selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision = selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision.Replace("\n", "");
                        selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision = selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision.Replace("\t", "");

                        strDatos += selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision + ", ";

                        #region Territorio
                        var catTerritorio = ResultadosArbol.Select(x => x).
                                            Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                            && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision)
                                           .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio).Distinct().ToList();

                        foreach (var territorio in catTerritorio)
                        {
                            var selTerritorio = ResultadosArbol.Select(x => x).
                                Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio)
                                .FirstOrDefault();

                            selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio = selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio.Replace("\n", "");
                            selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio = selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio.Replace("\t", "");

                            strDatos += selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio + ", ";

                            #region Estatal
                            var catEstatal = ResultadosArbol.Select(x => x)
                                                    .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                                     && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio)
                                                    .Select(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio).Distinct().ToList();

                            foreach (var estatal in catEstatal)
                            {
                                var selEstatal = ResultadosArbol.Select(x => x).
                                   Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                    && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                    && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                    && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal)
                                   .FirstOrDefault();

                                selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio = selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio.Replace("\n", "");
                                selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio = selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio.Replace("\t", "");

                                strDatos += selEstatal.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio + ", ";

                                #region Region
                                var catRegion = ResultadosArbol.Select(x => x)
                                                        .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal)
                                                        .Select(y => y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta).Distinct().ToList();

                                foreach (var region in catRegion)
                                {
                                    var selRegion = ResultadosArbol.Select(x => x).
                                        Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                         && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                         && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                         && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                         && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region).FirstOrDefault();

                                    selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta = selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta.Replace("\n", "");
                                    selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta = selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta.Replace("\t", "");

                                    strDatos += selRegion.LugarTrabajo.RegionPlanta.DescCatRegionPlanta + ", ";

                                    #region Lugar de trabajo
                                    var catLugarTrabajo = ResultadosArbol.Select(x => x)
                                                                     .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                                                       && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                                                       && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                                                       && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                                                       && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region)
                                                                    .Select(y => y.LugarTrabajo.IdCatLugarTrabajo).Distinct().ToList();

                                    foreach (var lugarTrabajo in catLugarTrabajo)
                                    {
                                        var selLugarTrabajo = ResultadosArbol.Select(x => x).
                                            Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                             && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                             && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                             && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                             && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region
                                             && y.LugarTrabajo.IdCatLugarTrabajo == lugarTrabajo).FirstOrDefault();

                                        selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo = selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo.Replace("\n", "");
                                        selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo = selLugarTrabajo.LugarTrabajo.DescCatLugarTrabajo.Replace("\t", "");

                                        strDatos += selDivision.LugarTrabajo.DescCatLugarTrabajo + ", ";

                                        #region Unidad de negocio
                                        var catUnidadNegocio = ResultadosArbol.Select(x => x)
                                                                             .Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                                                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == selDivision.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision
                                                                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == selTerritorio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio
                                                                               && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                                                               && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region
                                                                               && y.LugarTrabajo.IdCatLugarTrabajo == lugarTrabajo)
                                                                               .Select(y => y.IdCatUnidadNegocio).Distinct().ToList();

                                        foreach (var unidadNegocio in catUnidadNegocio)
                                        {
                                            var selUnidadNegocio = ResultadosArbol.Select(x => x).
                                                Where(y => y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud == area
                                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision == division
                                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio == territorio
                                                 && y.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio == estatal
                                                 && y.LugarTrabajo.RegionPlanta.IdCatRegionPlanta == region
                                                 && y.LugarTrabajo.IdCatLugarTrabajo == lugarTrabajo
                                                 && y.IdCatUnidadNegocio == unidadNegocio).FirstOrDefault();

                                            selUnidadNegocio.DescCatUnidadNegocio = selUnidadNegocio.DescCatUnidadNegocio.Replace("\n", "");
                                            selUnidadNegocio.DescCatUnidadNegocio = selUnidadNegocio.DescCatUnidadNegocio.Replace("\t", "");

                                            strDatos += selUnidadNegocio.DescCatUnidadNegocio + ", ";

                                        }// Cierra Foreach unidadNegocio 
                                        #endregion

                                    }// Cierre de foreach de Lugar de trabajo 
                                    #endregion

                                }// Cierre de foreach de Region 
                                #endregion

                            }// Cierre de foreach de Estatal 
                            #endregion

                        }// Cierre de forech de territorio   
                        #endregion

                    }// Cierre de forech de division  
                    #endregion
                    
                }//Cierre de forech de Area de salud 
                #endregion
                return strDatos.TrimEnd(',');
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        [WebMethod(EnableSession = true)]
        public string EnfermedadesGeneralesExcel(string[] parametros)
        {
            try
            {
                string FechaInicio = parametros[0].Split('-')[0].Trim();
                string FechaFin = parametros[0].Split('-')[1].Trim();
                string Generos = parametros[1].ToString();
                string TiposConsulta = parametros[2].ToString();
                string UnidadNegocio = parametros[3].ToString().TrimEnd(',');
                string strDatos = string.Empty;

                EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                int IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;

                string Html = new BusReporteAtencionMedicaPrimaria().ObtenerReporteExcel(FechaInicio, FechaFin, Generos, TiposConsulta, UnidadNegocio, IdEmpresa);
                return Html;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        [WebMethod(EnableSession = true)]
        public string ObtenerAreasSaludReportePdf(string[] parametros)
        {
            try
            {
                string UnidadNegocio = parametros[3].ToString().TrimEnd(',');
                string strDatos = string.Empty;

                EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                int IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;

                string Unidades = new BusReporteAtencionMedicaPrimaria().ObtenerAreasSaludReportePdf(UnidadNegocio, IdEmpresa);
                return Unidades;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}
