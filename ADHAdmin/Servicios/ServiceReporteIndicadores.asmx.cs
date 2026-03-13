using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ADHAdmin.Servicios
{
    /// <summary>
    /// Descripción breve de ServiceReporteIndicadores
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceReporteIndicadores : System.Web.Services.WebService
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        [WebMethod(EnableSession = true)]
        public string TablaPiramidePermisosIndicadores()//Método que obtiene la pirámide de visualización dependiendo de los permisos que tiene el usuario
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
        public List<EntCatAntiguedad> ObtenerCatalogoAntiguedad()//Método que obtiene los tipos de consulta de nota de evolución
        {
            List<EntCatAntiguedad> LstAntiguedades = new BusReporteIndicadores().ObtenerCatalogoAntiguedades();
            return LstAntiguedades;
        }

        [WebMethod(EnableSession = true)]
        public List<EntCatEdad> ObtenerCatalogoEdad()//Método que obtiene los tipos de consulta de nota de evolución
        {
            List<EntCatEdad> LstEdades = new BusReporteIndicadores().ObtenerCatalogoEdades();
            return LstEdades;
        }

        [WebMethod(EnableSession = true)]
        public List<EntCatEscolaridades> ObtenerCatalogoEscolaridades()//Método que obtiene los tipos de consulta de nota de evolución
        {
            List<EntCatEscolaridades> LstEscolaridades = new BusCatEscolaridades().ObtenerCatEscolaridades();
            return LstEscolaridades;
        }

        [WebMethod(EnableSession = true)]
        public List<EntCatEstadoCivil> ObtenerCatalogoEstadoCivil()//Método que obtiene los tipos de consulta de nota de evolución
        {
            List<EntCatEstadoCivil> LstEstadoCivil = new BusCatEstadoCivil().ObtenerEntCatEstadoCivil();
            return LstEstadoCivil;
        }

        [WebMethod(EnableSession = true)]
        public List<EntGenero> ObtenerTotalesPorGenero(string[] parametros, string nameStore)
        {
            try
            {
                string FechaInicio = parametros[0].Split('-')[0].Trim();
                string FechaFin = parametros[0].Split('-')[1].Trim();
                string Generos = parametros[1].ToString();
                string SubCategoriaAntiguedad = parametros[2].ToString();
                string SubCategoriaEdad = parametros[3].ToString();
                string SubCategoriaEscolaridad = parametros[4].ToString();
                string SubCategoriaEstadoCivil = parametros[5].ToString();
                string UnidadNegocio = parametros[6].ToString().TrimEnd(',');
                string strDatos = string.Empty;

                EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                int IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;

                List<EntGenero> TotalGeneros = new BusReporteIndicadores().ObtenerTotalPorGenero(FechaInicio, FechaFin, Generos, SubCategoriaAntiguedad, 
                    SubCategoriaEdad, SubCategoriaEscolaridad, SubCategoriaEstadoCivil, UnidadNegocio, IdEmpresa, nameStore);
                return TotalGeneros;

            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }//Metodo que obtiene los generos por grafica
    
        [WebMethod(EnableSession = true)]
        public string Generargraficas(string[] parametros, string nameStore)
        {
            try
            {
                string FechaInicio = parametros[0].Split('-')[0].Trim();
                string FechaFin = parametros[0].Split('-')[1].Trim();
                string Generos = parametros[1].ToString();
                string SubCategoriaAntiguedad = parametros[2].ToString();
                string SubCategoriaEdad = parametros[3].ToString();
                string SubCategoriaEscolaridad = parametros[4].ToString();
                string SubCategoriaEstadoCivil = parametros[5].ToString();
                string UnidadNegocio = parametros[6].ToString().TrimEnd(',');
                string strDatos = string.Empty;

                EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                int IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;

                List<EntCatTipoRiesgo> ObtenerTotalesCondicionFisica = new BusReporteIndicadores().ObtenerTotalesGraficas(FechaInicio, FechaFin, Generos, 
                    SubCategoriaAntiguedad, SubCategoriaEdad, SubCategoriaEscolaridad, SubCategoriaEstadoCivil, UnidadNegocio, IdEmpresa, nameStore);

                if (ObtenerTotalesCondicionFisica.Count > 0)
                {
                    strDatos = "[['Tipo de riesgo','Consultas'],";
                    foreach (EntCatTipoRiesgo entidad in ObtenerTotalesCondicionFisica)
                    {
                        //Datos de las columnas(mostrar en el chart)
                        strDatos = strDatos + "[";
                        strDatos = strDatos + "'" + entidad.DescCatTipoRiesgo + "'" + "," + entidad.IdCatTipoRiesgo;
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
        public List<EntReporteIndicadores> GenerarReporteExcel(string[] parametros)//Metodo que extrae la informacion para mostrar en excel
        {

            List<EntReporteIndicadores> listaReporteTratamiento = new List<EntReporteIndicadores>();
            try
            {
                string FechaInicio = parametros[0].Split('-')[0].Trim();
                string FechaFin = parametros[0].Split('-')[1].Trim();
                string Generos = parametros[1].ToString();
                string SubCategoriaAntiguedad = parametros[2].ToString();
                string SubCategoriaEdad = parametros[3].ToString();
                string SubCategoriaEscolaridad = parametros[4].ToString();
                string SubCategoriaEstadoCivil = parametros[5].ToString();
                string UnidadNegocio = parametros[6].ToString().TrimEnd(',');

                EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                int IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;
 
                listaReporteTratamiento = new BusReporteIndicadores().ObtenerReporteIndicadoresExcel(FechaInicio, FechaFin, Generos, SubCategoriaAntiguedad, SubCategoriaEdad, SubCategoriaEscolaridad, SubCategoriaEstadoCivil, UnidadNegocio, IdEmpresa);

                
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
            }

            return listaReporteTratamiento;
        }
    }
}


