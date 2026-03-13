using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Services;
namespace ADHAdmin.Servicios
{
    /// <summary>
    /// Descripción breve de ServiceReporteEvalMedicaCandidatos
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceReporteEvalMedicaCandidatos : System.Web.Services.WebService
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        [WebMethod(EnableSession = true)]
        public string TablaReporteExcel(string[] parametros)
        {
            try
            {
                EntAccesoUsuarios AccesoUsuario = new EntAccesoUsuarios();
                if (Session["UsuarioEmpleado"] != null)
                {
                    AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                }
                EntSegmentacionOrganizacional Segmentacion = ObtenerInfoSegmentacionExcel(parametros);
            
                string TablaHtml = new BusReporteEvalMedicaCandidatos().ObtenerDatosReporteExcel(Segmentacion, AccesoUsuario.Empleado.IdEmpleado);
                return TablaHtml;


            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message);
            }

        }

        [WebMethod(EnableSession = true)]
        public string TablaGraficaCaracteristicasSegmt(string[] parametros)
        {
            try
            {
                EntSegmentacionOrganizacional Segmentacion = ObtenerInfoSegmentacionExcel(parametros);
                string strGafica = new BusReporteEvalMedicaCandidatos().ObtenerGraficaCracteristicassSemt(Segmentacion);
                return strGafica;


            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message);
            }

        }

        [WebMethod(EnableSession = true)]
        public string TablaGraficaResultadosSegmt(string[] parametros)
        {
            try
            {
                EntSegmentacionOrganizacional Segmentacion = ObtenerInfoSegmentacionExcel(parametros);
                string strGafica = new BusReporteEvalMedicaCandidatos().ObtenerGraficaResultadosSemt(Segmentacion);
                return strGafica;


            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message);
            }

        }

        [WebMethod(EnableSession = true)]
        public string ObtenerRegionStaff()
        {
            EntAccesoUsuarios AccesoUsuario = new EntAccesoUsuarios();
            if (Session["UsuarioEmpleado"] != null)
            {
                AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            }
            string RegionStaff = new BusReporteEvalMedicaCandidatos().ObtenerRegionlStaff(AccesoUsuario.Empleado.IdEmpleado);
            return RegionStaff;
        }

        [WebMethod(EnableSession = true)]
        public EntSegmentacionOrganizacional ObtenerInfoSegmentacionExcel(string[] parametros)
        {
            try
            {
                EntAccesoUsuarios AccesoUsuario = new EntAccesoUsuarios();
                if (Session["UsuarioEmpleado"] != null)
                {
                    AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                }
                EntSegmentacionOrganizacional Segmentacion = new EntSegmentacionOrganizacional();
                Segmentacion.Empleado = new EntEmpleado();
                Segmentacion.Empleado.IdEmpresa = Convert.ToInt32(AccesoUsuario.Empleado.Empresa.IdEmpresa);
                Segmentacion.Generos = parametros[0];
                Segmentacion.FechaInicio = parametros[1].Split('-')[0].Trim();
                Segmentacion.FechaFin = parametros[1].Split('-')[1].Trim();
                Segmentacion.IdUnidadNegocio = parametros[2];
                return Segmentacion;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        [WebMethod(EnableSession = true)]
        public EntSegmentacionOrganizacional ObtenerInfoSegmentacion(string[] parametros)
        {
            try
            {
                EntAccesoUsuarios AccesoUsuario = new EntAccesoUsuarios();
                if (Session["UsuarioEmpleado"] != null)
                {
                    AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                }
                //else
                //{
                //    AccesoUsuario.Empleado.IdEmpleado = 0;
                //}
                EntSegmentacionOrganizacional Segmentacion = new EntSegmentacionOrganizacional();
                Segmentacion.Empleado = new EntEmpleado();
                Segmentacion.Empleado.IdEmpresa = Convert.ToInt32(AccesoUsuario.Empleado.Empresa.IdEmpresa);
                Segmentacion.Generos = parametros[0];
                Segmentacion.FechaInicio = parametros[1].Split('-')[0].Trim();
                Segmentacion.FechaFin = parametros[1].Split('-')[1].Trim();
                Segmentacion.IdUnidadNegocio = parametros[2];
                return Segmentacion;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        [WebMethod(EnableSession = true)]
        public List<EntGenero> ObtenerCuentaPorGenero(string[] parametros)
        {
            try
            {
                EntAccesoUsuarios AccesoUsuario = new EntAccesoUsuarios();
                if (Session["UsuarioEmpleado"] != null)
                {
                    AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                }
                EntSegmentacionOrganizacional Segmentacion = new EntSegmentacionOrganizacional();
                Segmentacion.Empleado = new EntEmpleado();
                Segmentacion.Empleado.IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;
                Segmentacion.Generos = parametros[0];
                Segmentacion.FechaInicio = parametros[1].Split('-')[0].Trim();
                Segmentacion.FechaFin = parametros[1].Split('-')[1].Trim();
                Segmentacion.IdUnidadNegocio = parametros[2];

                List<EntGenero> TotalGeneros = new BusReporteEvalMedicaCandidatos().ObtenerCuentaGenero(Segmentacion);
                return TotalGeneros;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }


        [WebMethod(EnableSession = true)]
        //------------------------------------------------------
        //Método que se encarga de hacer el arreglo para el ábol
        //------------------------------------------------------
        public string TablaPiramide()
        {
            try
            {
                EntAccesoUsuarios AccesoUsuario = new EntAccesoUsuarios();
                if (Session["UsuarioEmpleado"] != null)
                {
                    AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                }
                else
                {
                    AccesoUsuario.Empleado.IdEmpleado = 0;
                }

                //List<EntListaSegmentacion> tablaGeneralEmpleado = new BusReporteEvalMedicaCandidatos().ObtenerListaArbolSegmentacion(AccesoUsuario.Empleado.IdEmpleado, AccesoUsuario.Empleado.Empresa.IdEmpresa);
                List<EntCatUnidadNegocio> tablaGeneralEmpleado = new BusReporteAtencionMedicaPrimaria().ObtenerPrivilegiosPorUsuario(AccesoUsuario.Empleado.IdEmpleado, AccesoUsuario.Empleado.Empresa.IdEmpresa);

                string strDatos = string.Empty;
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
        //-------------------------------------------
        //Método trae los datos hasta UnidadesNegocio. 
        //-------------------------------------------
        public string ObtenerResultadosArbolCandidatos(string UnidadesNegocio)
        {
            try
            {
                EntAccesoUsuarios AccesoUsuario = new EntAccesoUsuarios();
                if (Session["UsuarioEmpleado"] != null)
                {
                    AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                }
                List<EntCatUnidadNegocio> ResultadosArbol = new BusReporteEvalMedicaCandidatos().ObtenerResultadosArbolCandidatos(UnidadesNegocio, AccesoUsuario.Empleado.Empresa.IdEmpresa);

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
        public string ObtenerAreasSaludReportePdf(string[] parametros)
        {
            try
            {
                string UnidadNegocio = parametros[2].ToString().TrimEnd(',');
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
