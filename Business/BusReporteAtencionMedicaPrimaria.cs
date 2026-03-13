using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace com.inssoftmx.Business
{
    public class BusReporteAtencionMedicaPrimaria
    {
        public List<EntGrupoEnfermedades> ObtenerTotalEnfermedadesGenerales(string FechaInicio, string FechaFin, string IdGeneros, string TiposConsulta, string UnidadesNegocio, int IdEmpresa)
        {
            List<EntGrupoEnfermedades> LstGrupoEnfermedades = new DatReporteAtencionMedicaPrimaria().GetTotalEnfermedadesGenerales(FechaInicio, FechaFin, IdGeneros, TiposConsulta, UnidadesNegocio, IdEmpresa);
            return LstGrupoEnfermedades;
        }

        public List<EntCatTipoAtencionMedica> ObtenerTotalTiposAtencion(string FechaInicio, string FechaFin, string IdGeneros, string TiposConsulta, string UnidadNegocio, int IdEmpressa)
        {
            List<EntCatTipoAtencionMedica> LstTiposAtencionMedica = new DatReporteAtencionMedicaPrimaria().GetTotalTiposAtencion(FechaInicio, FechaFin, IdGeneros, TiposConsulta, UnidadNegocio, IdEmpressa);
            return LstTiposAtencionMedica;
        }

        public List<EntGenero> ObtenerTotalTiposAtencionPorGenero(string FechaInicio, string FechaFin, string IdGeneros, string TiposConsulta, string UnidadesNegocio, int IdEmpresa)
        {
            List<EntGenero> TiposAtencionPorGenero = new DatReporteAtencionMedicaPrimaria().GetTiposAtencionPorGenero(FechaInicio, FechaFin, IdGeneros, TiposConsulta, UnidadesNegocio, IdEmpresa);
            return TiposAtencionPorGenero;
        }

        public List<EntTipoConsulta> GetTotalTiposAtencionPorTipoConsulta(string FechaInicio, string FechaFin, string IdGeneros, string TiposConsulta, string UnidadesNegocio, int IdEmpresa)
        {
            List<EntTipoConsulta> LstTiposConsulta = new DatReporteAtencionMedicaPrimaria().GetTotalTiposAtencionPorTipoConsulta(FechaInicio, FechaFin, IdGeneros, TiposConsulta, UnidadesNegocio, IdEmpresa);
            return LstTiposConsulta;
        }

        public List<EntCatUnidadNegocio> ObtenerPrivilegiosPorUsuario(int IdEmpleado, int IdEmpresa)
        {
            List<EntCatUnidadNegocio> LstUnidadNegocio = new DatReporteAtencionMedicaPrimaria().GetPrivilegiosPorUsuario(IdEmpleado, IdEmpresa);
            return LstUnidadNegocio;
        }

        public List<EntCatUnidadNegocio> ObtenerResultadosArbol(string UnidadesNegocio, int IdEmpresa)
        {
            List<EntCatUnidadNegocio> LstUnidadesNegocio = new DatReporteAtencionMedicaPrimaria().GetResultadosArbol(UnidadesNegocio, IdEmpresa);
            return LstUnidadesNegocio;
        }

        public string ObtenerReporteExcel(string FechaInicio, string FechaFin, string IdGeneros, string TiposConsulta, string UnidadesNegocio, int IdEmpresa)
        {
            List<string> Fechas = ObtenerRangosFechas(FechaInicio, FechaFin);
            string Html = string.Empty;
            string AreasSalud = string.Empty;
            List<EntCatUnidadNegocio> LstAreasSalud = new DatReporteAtencionMedicaPrimaria().GetAreasSalud(UnidadesNegocio, IdEmpresa);
            foreach (EntCatUnidadNegocio Entidad in LstAreasSalud)
            {
                AreasSalud += Entidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud + ", ";
            }
            AreasSalud = AreasSalud.Trim().TrimEnd(',');

            Html += "<table style='width: 100%; max-width: 100%; margin-bottom: 20px;' id='EnfermedadesGenerales'>";

            foreach (string Fecha in Fechas)
            {
                FechaInicio = Convert.ToDateTime(Fecha.Split('-')[0].Trim()).ToString("dd/MM/yyyy");
                FechaFin = Convert.ToDateTime(Fecha.Split('-')[1].Trim()).ToString("dd/MM/yyyy");
                string Mes = NombreMes(Convert.ToDateTime(FechaInicio).Month);
                //int Anio = Convert.ToDateTime(FechaInicio).Year;
                DataTable dt = new DatReporteAtencionMedicaPrimaria().ObtenerAtencionMedicaExcel(FechaInicio, FechaFin, IdGeneros, TiposConsulta, UnidadesNegocio, IdEmpresa);

                Html += ObtenerAtencionesMedicasExcel(dt, Mes.ToUpper(), FechaInicio + " - " + FechaFin, AreasSalud);
                Html += "<tr></tr>";
                Html += "<tr></tr>";
                Html += "<tr></tr>";
            }

            foreach (string Fecha in Fechas)
            {
                FechaInicio = Convert.ToDateTime(Fecha.Split('-')[0].Trim()).ToString("dd/MM/yyyy");
                FechaFin = Convert.ToDateTime(Fecha.Split('-')[1].Trim()).ToString("dd/MM/yyyy");
                string Mes = NombreMes(Convert.ToDateTime(FechaInicio).Month);
                
                DataTable dt = new DatReporteAtencionMedicaPrimaria().ObtenerEnfermedadesGeneralesExcel(FechaInicio, FechaFin, IdGeneros, TiposConsulta, UnidadesNegocio, IdEmpresa);
                
                Html += ObtenerEnfermedadesGeneralesExcel(dt, Mes.ToUpper(), FechaInicio + " - " + FechaFin, AreasSalud);
                Html += "<tr></tr>";
                Html += "<tr></tr>";
                Html += "<tr></tr>";
            }

            Html += "</table>";
            return Html;
        }

        #region Enfermedades generales
        private string ObtenerEnfermedadesGeneralesExcel(DataTable dt, string NombreMes, string Fecha, string AreasSalud)
        {
            string Html = string.Empty;
            Html += "<tr style='background-color: #f9f9f9; border-top: 1px solid #e7eaec; line-height: 1.42857; padding: 8px; vertical-align: top; text-align: left;'>";
            Html += "<td colspan='14'>";
            Html += "<center>Atención Médica Primaria<br>";
            Html += "Principales causas de Consulta " + Fecha + "<br>";
            Html += AreasSalud + "</center>";
            Html += "</td>";
            Html += "</tr>";

            Html += ObtenerCabecerasColumnas(dt, NombreMes, "Tipos de enfermedad");
            Html += ObtenerResultadosEnfermedadesGenerales(dt);

            return Html;
        }

        //Metodo que genera los resultados para cada columna del documento
        public string ObtenerResultadosEnfermedadesGenerales(DataTable Resultados)
        {
            string Html = string.Empty;
            string[] Estatales = ObtenerEstatales(Resultados);

            DataTable tabla = CrearTablaTotalesEnfermedadesGenerales(Resultados, Estatales);

            foreach (DataRow dr in tabla.Rows)
            {
                Html += "<tr style='padding: 8px; line-height: 1.42857143; vertical-align: top; border-top: 1px solid #ddd; text-align: left;'>";
                Html += "<th style='background:#ffffff;' colspan='1'></th>";

                Html += "<th colspan='1'>" + dr["Patologia"].ToString() + "</th>";
                Html += "<td>" + (string.IsNullOrEmpty(dr["TotalesInicial"].ToString()) ? "0" : dr["TotalesInicial"].ToString()) + "</td>";//Total
                Html += "<td>" + ObtenerPorcentajesTotales(Resultados, dr["TotalesInicial"].ToString(), "Inicial") + "</td>";//Porcentaje
                Html += "<td>" + (string.IsNullOrEmpty(dr["TotalesSubsecuente"].ToString()) ? "0" : dr["TotalesSubsecuente"].ToString()) + "</td>";//Total
                Html += "<td>" + ObtenerPorcentajesTotales(Resultados, dr["TotalesSubsecuente"].ToString(), "Subsecuente") + "</td>";//Porcentaje

                foreach (string Estatal in Estatales)
                {
                    Html += "<td>" + (string.IsNullOrEmpty(dr[Estatal + "Inicial"].ToString()) ? "0" : dr[Estatal + "Inicial"].ToString()) + "</td>";//Total
                    Html += "<td>" + ObtenerPorcentajesTotalesPorEstatal(Resultados, dr[Estatal + "Inicial"].ToString(), Estatal, "Inicial") + "</td>";//Porcentaje
                    Html += "<td>" + (string.IsNullOrEmpty(dr[Estatal + "Subsecuente"].ToString()) ? "0" : dr[Estatal + "Subsecuente"].ToString()) + "</td>";//Total
                    Html += "<td>" + ObtenerPorcentajesTotalesPorEstatal(Resultados, dr[Estatal + "Subsecuente"].ToString(), Estatal, "Subsecuente") + "</td>";//Porcentaje
                }
                Html += "</tr>";
            }

            return Html;
        }

        private DataTable CrearTablaTotalesEnfermedadesGenerales(DataTable Resultados, string[] Estatales)
        {
            try
            {
                #region Encabezado
                DataTable dtNueva = new DataTable();
                dtNueva.Columns.Add("Patologia");
                dtNueva.Columns.Add("TotalesInicial");
                dtNueva.Columns.Add("TotalesSubsecuente");
                foreach (string Estatal in Estatales)
                {
                    dtNueva.Columns.Add(Estatal + "Inicial");
                    dtNueva.Columns.Add(Estatal + "Subsecuente");
                }
                #endregion

                #region Valores por enfermedad
                DataRow rowTablaNueva;
                var listaEnfermedades = (from r in Resultados.AsEnumerable() select r["DescCatGrupoEnfermedad"]).Distinct().ToList();
                var listaEstatales = (from r in Resultados.AsEnumerable() select r["DescCatRegionPlanta"]).Distinct().ToList();

                foreach (var Enfermedad in listaEnfermedades)
                {
                    rowTablaNueva = dtNueva.NewRow();
                    rowTablaNueva["Patologia"] = Enfermedad.ToString();
                    rowTablaNueva["TotalesInicial"] = ObtenerTotalesPorEnfermedad(Resultados, Enfermedad.ToString(), "Inicial");
                    rowTablaNueva["TotalesSubsecuente"] = ObtenerTotalesPorEnfermedad(Resultados, Enfermedad.ToString(), "Subsecuente");
                    foreach (var Estatal in listaEstatales)
                    {
                        DataRow[] resultadoInicial = Resultados.Select("DescCatGrupoEnfermedad = '" + Enfermedad + "' AND DescCatRegionPlanta = '" + Estatal + "' AND DescTipoConsulta = 'Inicial'");
                        foreach (DataRow dr in resultadoInicial)
                        {
                            rowTablaNueva[Estatal + "Inicial"] = dr["Consultas"].ToString();
                        }

                        DataRow[] resultadoSubsecuente = Resultados.Select("DescCatGrupoEnfermedad = '" + Enfermedad + "' AND DescCatRegionPlanta = '" + Estatal + "' AND DescTipoConsulta = 'Subsecuente'");
                        foreach (DataRow dr in resultadoSubsecuente)
                        {
                            rowTablaNueva[Estatal + "Subsecuente"] = dr["Consultas"].ToString();
                        }
                    }
                    dtNueva.Rows.Add(rowTablaNueva);
                }
                #endregion

                #region Valores totales
                rowTablaNueva = dtNueva.NewRow();
                rowTablaNueva["Patologia"] = "Total de atenciones";
                rowTablaNueva["TotalesInicial"] = ObtenerTotalesPorTipoConsulta("Inicial", Resultados);
                rowTablaNueva["TotalesSubsecuente"] = ObtenerTotalesPorTipoConsulta("Subsecuente", Resultados);

                foreach (string Estatal in Estatales)
                {
                    rowTablaNueva[Estatal + "Inicial"] = ObtenertotalesPorEstatal(Resultados, Estatal, "Inicial");
                    rowTablaNueva[Estatal + "Subsecuente"] = ObtenertotalesPorEstatal(Resultados, Estatal, "Subsecuente");
                }
                dtNueva.Rows.Add(rowTablaNueva);
                #endregion

                return dtNueva;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message);
            }
        }
        #endregion

        #region Atenciones médicas
        private string ObtenerAtencionesMedicasExcel(DataTable dt, string NombreMes, string Fecha, string AreasSalud)
        {
            string Html = string.Empty;
            Html += "<tr style='background-color: #f9f9f9; border-top: 1px solid #e7eaec; line-height: 1.42857; padding: 8px; vertical-align: top; text-align: left;'>";
            Html += "<td colspan='14'>";
            Html += "<center>Atención Médica Primaria<br>";
            Html += "Principales causas de Consulta " + Fecha + "<br>";
            Html += AreasSalud + "</center>";
            Html += "</td>";
            Html += "</tr>";

            Html += ObtenerCabecerasColumnas(dt, NombreMes, "Tipos de atención");
            Html += ObtenerResultadosAtencionesMedicas(dt);

            return Html;
        }

        private string ObtenerResultadosAtencionesMedicas(DataTable Resultados)
        {
            string Html = string.Empty;
            string[] Estatales = ObtenerEstatales(Resultados);

            DataTable tabla = CrearTablaTotalesAtencionesMedicas(Resultados, Estatales);

            foreach (DataRow dr in tabla.Rows)
            {
                Html += "<tr style='padding: 8px; line-height: 1.42857143; vertical-align: top; border-top: 1px solid #ddd; text-align: left;'>";
                Html += "<th style='background:#ffffff;' colspan='1'></th>";

                Html += "<th colspan='1'>" + dr["Atencion"].ToString() + "</th>";
                Html += "<td>" + (string.IsNullOrEmpty(dr["TotalesInicial"].ToString()) ? "0" : dr["TotalesInicial"].ToString()) + "</td>";//Total
                Html += "<td>" + ObtenerPorcentajesTotales(Resultados, dr["TotalesInicial"].ToString(), "Inicial") + "</td>";//Porcentaje
                Html += "<td>" + (string.IsNullOrEmpty(dr["TotalesSubsecuente"].ToString()) ? "0" : dr["TotalesSubsecuente"].ToString()) + "</td>";//Total
                Html += "<td>" + ObtenerPorcentajesTotales(Resultados, dr["TotalesSubsecuente"].ToString(), "Subsecuente") + "</td>";//Porcentaje

                foreach (string Estatal in Estatales)
                {
                    Html += "<td>" + (string.IsNullOrEmpty(dr[Estatal + "Inicial"].ToString()) ? "0" : dr[Estatal + "Inicial"].ToString()) + "</td>";//Total
                    Html += "<td>" + ObtenerPorcentajesTotalesPorEstatal(Resultados, dr[Estatal + "Inicial"].ToString(), Estatal, "Inicial") + "</td>";//Porcentaje
                    Html += "<td>" + (string.IsNullOrEmpty(dr[Estatal + "Subsecuente"].ToString()) ? "0" : dr[Estatal + "Subsecuente"].ToString()) + "</td>";//Total
                    Html += "<td>" + ObtenerPorcentajesTotalesPorEstatal(Resultados, dr[Estatal + "Subsecuente"].ToString(), Estatal, "Subsecuente") + "</td>";//Porcentaje
                }
                Html += "</tr>";
            }

            return Html;
        }

        private DataTable CrearTablaTotalesAtencionesMedicas(DataTable Resultados, string[] Estatales)
        {
            try
            {
                #region Encabezado
                DataTable dtNueva = new DataTable();
                dtNueva.Columns.Add("Atencion");
                dtNueva.Columns.Add("TotalesInicial");
                dtNueva.Columns.Add("TotalesSubsecuente");
                foreach (string Estatal in Estatales)
                {
                    dtNueva.Columns.Add(Estatal + "Inicial");
                    dtNueva.Columns.Add(Estatal + "Subsecuente");
                }
                #endregion

                #region Valores por enfermedad
                DataRow rowTablaNueva;
                var listaAtenciones = (from r in Resultados.AsEnumerable() select r["DescTipoAtencionMedica"]).Distinct().ToList();
                var listaEstatales = (from r in Resultados.AsEnumerable() select r["DescCatRegionPlanta"]).Distinct().ToList();

                foreach (var Atencion in listaAtenciones)
                {
                    rowTablaNueva = dtNueva.NewRow();
                    rowTablaNueva["Atencion"] = Atencion.ToString();
                    rowTablaNueva["TotalesInicial"] = ObtenerTotalesPorAtencion(Resultados, Atencion.ToString(), "Inicial");
                    rowTablaNueva["TotalesSubsecuente"] = ObtenerTotalesPorAtencion(Resultados, Atencion.ToString(), "Subsecuente");
                    foreach (var Estatal in listaEstatales)
                    {
                        DataRow[] resultadoInicial = Resultados.Select("DescTipoAtencionMedica = '" + Atencion + "' AND DescCatRegionPlanta = '" + Estatal + "' AND DescTipoConsulta = 'Inicial'");
                        foreach (DataRow dr in resultadoInicial)
                        {
                            rowTablaNueva[Estatal + "Inicial"] = dr["Consultas"].ToString();
                        }

                        DataRow[] resultadoSubsecuente = Resultados.Select("DescTipoAtencionMedica = '" + Atencion + "' AND DescCatRegionPlanta = '" + Estatal + "' AND DescTipoConsulta = 'Subsecuente'");
                        foreach (DataRow dr in resultadoSubsecuente)
                        {
                            rowTablaNueva[Estatal + "Subsecuente"] = dr["Consultas"].ToString();
                        }
                    }
                    dtNueva.Rows.Add(rowTablaNueva);
                }
                #endregion

                #region Valores totales
                rowTablaNueva = dtNueva.NewRow();
                rowTablaNueva["Atencion"] = "Total de atenciones";
                rowTablaNueva["TotalesInicial"] = ObtenerTotalesPorTipoConsulta("Inicial", Resultados);
                rowTablaNueva["TotalesSubsecuente"] = ObtenerTotalesPorTipoConsulta("Subsecuente", Resultados);

                foreach (string Estatal in Estatales)
                {
                    rowTablaNueva[Estatal + "Inicial"] = ObtenertotalesPorEstatal(Resultados, Estatal, "Inicial");
                    rowTablaNueva[Estatal + "Subsecuente"] = ObtenertotalesPorEstatal(Resultados, Estatal, "Subsecuente");
                }
                dtNueva.Rows.Add(rowTablaNueva);
                #endregion

                return dtNueva;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message);
            }
        }
        #endregion



        //Metodo que genera las columnas cabeceras del documento
        private string ObtenerCabecerasColumnas(DataTable Resultados, string NombreMes, string TipoTabla)
        {
            string Html = string.Empty;
            string Estatal = string.Empty;
            int Rows = Resultados.Rows.Count;
            string[] Estatales = new string[Rows];
            int Contador = 0;
            #region Estados
            Html += "<tr style='background-color: #000000 !important; color: #ffffff ;'>";
            Html += "<th style='background-color: #000000 !important; color: #ffffff ;' rowspan='3' align='center'>" + NombreMes + "</th>";
            Html += "<th rowspan='3' align='center'>" + TipoTabla + "</th>";
            Html += "<th colspan='4' >TOTAL</th>";

            foreach (DataRow dr in Resultados.Rows)
            {
                Estatal = dr["DescCatRegionPlanta"].ToString();
                if (!Estatales.Contains(Estatal))
                {
                    Html += "<th colspan='4'>" + HttpUtility.HtmlDecode(Estatal.ToUpper()) + "</th>";
                }
                Estatales[Contador] = Estatal;
                Contador += 1;
            }

            Html += "</tr>";
            #endregion

            #region Inicial/subsecuente
            Estatales = new string[Rows];
            Contador = 0;

            Html += "<tr style='background-color: #C00000; color: #ffffff;'>";
            Html += "<th colspan='2'>Inicial</th>";
            Html += "<th colspan='2'>Subsecuente</th>";

            foreach (DataRow dr in Resultados.Rows)
            {
                Estatal = dr["DescCatRegionPlanta"].ToString();
                if (!Estatales.Contains(Estatal))
                {
                    Html += "<th colspan='2'>Inicial</th>";
                    Html += "<th colspan='2'>Subsecuente</th>";
                }
                Estatales[Contador] = Estatal;
                Contador += 1;
            }

            Html += "</tr>";
            #endregion

            #region Casos / %
            Estatales = new string[Rows];
            Contador = 0;

            Html += "<tr style='background-color: #f9f9f9; border-top: 1px solid #e7eaec; line-height: 1.42857; padding: 8px; vertical-align: top; text-align: left;'>";
            Html += "<td> Casos</td>";
            Html += "<td>%</td>";
            Html += "<td> Casos</td>";
            Html += "<td>%</td>";

            foreach (DataRow dr in Resultados.Rows)
            {
                Estatal = dr["DescCatRegionPlanta"].ToString();
                if (!Estatales.Contains(Estatal))
                {
                    Html += "<td> Casos</td>";
                    Html += "<td>%</td>";
                    Html += "<td> Casos</td>";
                    Html += "<td>%</td>";
                }
                Estatales[Contador] = Estatal;
                Contador += 1;
            }

            Html += "</tr>";
            #endregion

            return Html;
        }

        private string[] ObtenerEstatales(DataTable Resultados)
        {
            var lista = (from r in Resultados.AsEnumerable() select r["DescCatRegionPlanta"]).Distinct().ToList();
            string[] Estatales = new string[lista.Count];
            int Contador = 0;
            foreach (var lst in lista)
            {
                Estatales[Contador] = lst.ToString();
                Contador += 1;
            }
            return Estatales;
        }

        private int ObtenerTotalesPorTipoConsulta(string TipoConsulta, DataTable Resultados)
        {
            int Total = 0;
            foreach (DataRow dr in Resultados.Rows)
            {
                if (dr["DescTipoConsulta"].ToString() == TipoConsulta)
                {
                    Total += Convert.ToInt32(dr["Consultas"]);
                }
            }
            return Total;
        }

        private int ObtenerTotalesPorEnfermedad(DataTable Resultados, string Enfermedad, string TipoConsulta)
        {
            int Total = 0;

            foreach (DataRow dr in Resultados.Rows)
            {
                if (dr["DescCatGrupoEnfermedad"].ToString() == Enfermedad)
                {
                    if (dr["DescTipoConsulta"].ToString() == TipoConsulta)
                    {
                        Total += Convert.ToInt32(dr["Consultas"]);
                    }
                }
            }
            return Total;
        }

        private int ObtenerTotalesPorAtencion(DataTable Resultados, string Atencion, string TipoConsulta)
        {
            int Total = 0;

            foreach (DataRow dr in Resultados.Rows)
            {
                if (dr["DescTipoAtencionMedica"].ToString() == Atencion)
                {
                    if (dr["DescTipoConsulta"].ToString() == TipoConsulta)
                    {
                        Total += Convert.ToInt32(dr["Consultas"]);
                    }
                }
            }
            return Total;
        }

        private int ObtenertotalesPorEstatal(DataTable Resultados, string Estatal, string TipoConsulta)
        {
            int Total = 0;
            foreach (DataRow dr in Resultados.Rows)
            {
                if (dr["DescCatRegionPlanta"].ToString() == Estatal)
                {
                    if (dr["DescTipoConsulta"].ToString() == TipoConsulta)
                    {
                        Total += Convert.ToInt32(dr["Consultas"]);
                    }
                }
            }
            return Total;
        }

        private string ObtenerPorcentajesTotales(DataTable Resultados, string Consultas, string TipoConsulta)
        {
            int Totales = ObtenerTotalesPorTipoConsulta(TipoConsulta, Resultados);
            int TotalParcial = 0;
            string Porcentaje = string.Empty;
            if (!string.IsNullOrEmpty(Consultas))
            {
                TotalParcial = Convert.ToInt32(Consultas);
                if (TotalParcial > 0)
                {
                    double PorcentajeParcial = ((double)TotalParcial / (double)Totales);
                    decimal Resultado = decimal.Round((Convert.ToDecimal(PorcentajeParcial) * 100), 2);
                    Porcentaje = Resultado.ToString();
                }
                else
                {
                    Porcentaje = "0";
                }
                
            }
            else
            {
                Porcentaje = "0";
            }
            return Porcentaje;

        }

        private string ObtenerPorcentajesTotalesPorEstatal(DataTable Resultados, string Consultas, string Estatal, string TipoConsulta)
        {
            int Totales = ObtenertotalesPorEstatal(Resultados, Estatal, TipoConsulta);
            int TotalParcial = 0;
            string Porcentaje = string.Empty;
            if (!string.IsNullOrEmpty(Consultas))
            {
                TotalParcial = Convert.ToInt32(Consultas);
                if (TotalParcial > 0)
                {
                    double PorcentajeParcial = ((double)TotalParcial / (double)Totales);
                    decimal Resultado = decimal.Round((Convert.ToDecimal(PorcentajeParcial) * 100), 2);
                    Porcentaje = Resultado.ToString();
                }
                else
                {
                    Porcentaje = "0";
                }
            }
            else
            {
                Porcentaje = "0";
            }
            return Porcentaje;
        }

        private List<string> ObtenerRangosFechas(string FechaInicio, string FechaFin)
        {
            DateTime FecInicio = Convert.ToDateTime(FechaInicio);
            int DiaInicio = FecInicio.Day;
            int MesInicio = FecInicio.Month;
            int AnioInicio = FecInicio.Year;
            DateTime FecFin = Convert.ToDateTime(FechaFin);
            int DiaFin = FecFin.Day;
            int MesFin = FecFin.Month;
            int AnioFin = FecFin.Year;

            List<string> FechasTemporales = new List<string>();

            while (AnioInicio <= AnioFin)
            {
                if (AnioInicio < AnioFin)
                {
                    FechasTemporales.Add(MesInicio + "/" + AnioInicio);
                    MesInicio += 1;
                    if (MesInicio > 12)
                    {
                        MesInicio = 1;
                        AnioInicio += 1;
                    }
                }
                else
                {
                    FechasTemporales.Add(MesInicio + "/" + AnioInicio);
                    MesInicio += 1;
                    if (MesInicio > MesFin)
                    {
                        AnioInicio += 1;
                    }
                }
            }

            int Contador = 0;
            List<string> Fechas = new List<string>();
            foreach (string Fecha in FechasTemporales)
            {
                int Mes = Convert.ToInt32(Fecha.Split('/')[0]);
                int Anio = Convert.ToInt32(Fecha.Split('/')[1]);
                int DiasDelMes = DateTime.DaysInMonth(Anio, Mes);
                if (Contador == 0)
                {
                    if (Contador == FechasTemporales.Count - 1)
                    {
                        string FechaTemp = FechaInicio + " - " + FechaFin;
                        Fechas.Add(FechaTemp);
                        Contador += 1;
                    }
                    else
                    {
                        string FechaTemp = FechaInicio + " - " + DiasDelMes + "/" + Mes + "/" + Anio;
                        Fechas.Add(FechaTemp);
                        Contador += 1;
                    }
                }
                else
                {
                    if (Contador < FechasTemporales.Count - 1)
                    {
                        string FechaTemp = "01/" + Fecha + " - " + DiasDelMes + "/" + Fecha;
                        Fechas.Add(FechaTemp);
                        Contador += 1;
                    }
                    else
                    {
                        string FechaTemp = "01/" + Fecha + " - " + FechaFin;
                        Fechas.Add(FechaTemp);
                        Contador += 1;
                    }
                }
            }

            return Fechas;
        }

        private string NombreMes(int Mes)
        {
            DateTimeFormatInfo dtInfo = new CultureInfo("es-MX", false).DateTimeFormat;
            return dtInfo.GetMonthName(Mes);
        }

        public string ObtenerAreasSaludReportePdf(string UnidadesNegocio, int IdEmpresa)
        {
            List<EntCatUnidadNegocio> LstAreasSalud = new DatReporteAtencionMedicaPrimaria().GetAreasSalud(UnidadesNegocio, IdEmpresa);
            string Unidades = string.Empty;
            foreach (EntCatUnidadNegocio UnidadNegocio in LstAreasSalud)
            {
                Unidades += UnidadNegocio.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud + ",";
            }

            Unidades = Unidades.TrimEnd(',');
            return Unidades;
        }
    }
}
