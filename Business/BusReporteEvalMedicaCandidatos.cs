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
    public class BusReporteEvalMedicaCandidatos
    {

   
        //-------------------------------------------------------------------------------------------------------------
        //gráfica nueva        
        public string ObtenerGraficaCracteristicassSemt(EntSegmentacionOrganizacional Segmentacion)
        {
            List<EntListaSegmentacion> ListaGrafica = new DatReporteEvalMedicaCandidatos().ObtenerLIstaGraficaSegmet(Segmentacion);
            string strDatos = string.Empty;
            bool isZero = false;
            int naCont = 0, lumbarCont = 0, visualCont = 0, audiologicoCont = 0, cardiovascularCont = 0, mEsqCont = 0, metaCont = 0;
            int geniCont = 0, adiccionesCont = 0, neorologicosCont = 0, respiratoriosCont = 0, sangineosCont = 0, otrasCont = 0;
            if (ListaGrafica.Count > 0)
            {
                strDatos = "[['Satisfactorios','Consultas'],";
                //Datos de las columnas(mostrar en el chart)
                List<EntListaSegmentacion> na = ListaGrafica.Where(x => x.CatCarCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica == 1).ToList();
                naCont = obtenerResultados(na);
                strDatos = strDatos + "[";
                strDatos = strDatos + "'NA'" + "," + naCont;
                strDatos = strDatos + "],";
                List<EntListaSegmentacion> columnaLumbar = ListaGrafica.Where(x => x.CatCarCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica == 2).ToList();
                lumbarCont = obtenerResultados(columnaLumbar);
                strDatos = strDatos + "[";
                strDatos = strDatos + "'ColumnaLumbar'" + "," + lumbarCont;
                strDatos = strDatos + "],";
                List<EntListaSegmentacion> visual = ListaGrafica.Where(x => x.CatCarCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica == 3).ToList();
                visualCont = obtenerResultados(visual);
                strDatos = strDatos + "[";
                strDatos = strDatos + "'Visual'" + "," + visualCont;
                strDatos = strDatos + "],";
                List<EntListaSegmentacion> audiologico = ListaGrafica.Where(x => x.CatCarCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica == 4).ToList();
                audiologicoCont = obtenerResultados(audiologico);
                strDatos = strDatos + "[";
                strDatos = strDatos + "'Audiológico'" + "," + audiologicoCont;
                strDatos = strDatos + "],";
                List<EntListaSegmentacion> cardiovascular = ListaGrafica.Where(x => x.CatCarCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica == 5).ToList();
                cardiovascularCont = obtenerResultados(cardiovascular);
                strDatos = strDatos + "[";
                strDatos = strDatos + "'Cardiovascular'" + "," + cardiovascularCont;
                strDatos = strDatos + "],";
                List<EntListaSegmentacion> musculoEsqueleticos = ListaGrafica.Where(x => x.CatCarCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica == 6).ToList();
                mEsqCont = obtenerResultados(musculoEsqueleticos);
                strDatos = strDatos + "[";
                strDatos = strDatos + "'Músculo-esqueléticos'" + "," + mEsqCont;
                strDatos = strDatos + "],";
                List<EntListaSegmentacion> metabolicos = ListaGrafica.Where(x => x.CatCarCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica == 7).ToList();
                metaCont = obtenerResultados(metabolicos);
                strDatos = strDatos + "[";
                strDatos = strDatos + "'Metabólicos'" + "," + metaCont;
                strDatos = strDatos + "],";
                List<EntListaSegmentacion> genitoUnitarios = ListaGrafica.Where(x => x.CatCarCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica == 8).ToList();
                geniCont = obtenerResultados(genitoUnitarios);
                strDatos = strDatos + "[";
                strDatos = strDatos + "'Genitourinario'" + "," + geniCont;
                strDatos = strDatos + "],";
                List<EntListaSegmentacion> adicciones = ListaGrafica.Where(x => x.CatCarCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica == 9).ToList();
                adiccionesCont = obtenerResultados(adicciones);
                strDatos = strDatos + "[";
                strDatos = strDatos + "'Adicciones'" + "," + adiccionesCont;
                strDatos = strDatos + "],";
                List<EntListaSegmentacion> nueurologicos = ListaGrafica.Where(x => x.CatCarCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica == 10).ToList();
                neorologicosCont = obtenerResultados(nueurologicos);
                strDatos = strDatos + "[";
                strDatos = strDatos + "'Neurológicos'" + "," + neorologicosCont;
                strDatos = strDatos + "],";
                List<EntListaSegmentacion> Respiratorios = ListaGrafica.Where(x => x.CatCarCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica == 11).ToList();
                respiratoriosCont = obtenerResultados(Respiratorios);
                strDatos = strDatos + "[";
                strDatos = strDatos + "'Respiratorios'" + "," + respiratoriosCont;
                strDatos = strDatos + "],";
                List<EntListaSegmentacion> sangineos = ListaGrafica.Where(x => x.CatCarCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica == 12).ToList();
                sangineosCont = obtenerResultados(sangineos);
                strDatos = strDatos + "[";
                strDatos = strDatos + "'Sanguineos'" + "," + sangineosCont;
                strDatos = strDatos + "],";
                List<EntListaSegmentacion> otrasCausas = ListaGrafica.Where(x => x.CatCarCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica == 13).ToList();
                otrasCont = obtenerResultados(otrasCausas);
                strDatos = strDatos + "[";
                strDatos = strDatos + "'Otras causas'" + "," + otrasCont;
                strDatos = strDatos + "]";
                strDatos = strDatos + "]";
                isZero = sumaContadores(naCont + lumbarCont + visualCont + audiologicoCont + cardiovascularCont + mEsqCont + metaCont + geniCont + adiccionesCont + neorologicosCont + respiratoriosCont + sangineosCont + otrasCont);
                if (isZero)
                {
                    strDatos = string.Empty;
                }
            }
            return strDatos;
        }
        private bool sumaContadores(int suma)
        {
            if (suma == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public string ObtenerGraficaResultadosSemt(EntSegmentacionOrganizacional Segmentacion)
        {
            List<EntListaSegmentacion> ListaGrafica = new DatReporteEvalMedicaCandidatos().ObtenerLIstaGraficaSegmet(Segmentacion);
            string strDatos = string.Empty;
            bool isZero = false;
            int contadorCompatible = 0;
            int contadorNoCompatible = 0;
            int contadorIncompleto = 0;
            if (ListaGrafica.Count > 0)
            {
                strDatos = "[['Satisfactorios','Consultas'],";
                //Datos de las columnas(mostrar en el chart)
                List<EntListaSegmentacion> compatibles = ListaGrafica.Where(x => x.CatResultados.IdCatResultadosCompatibilidadHistoriaClinica == 1).ToList();
                contadorCompatible = obtenerResultados(compatibles);
                strDatos = strDatos + "[";
                strDatos = strDatos + "'Compatible'" + "," + contadorCompatible;
                strDatos = strDatos + "],";
                List<EntListaSegmentacion> noCompatibles = ListaGrafica.Where(x => x.CatResultados.IdCatResultadosCompatibilidadHistoriaClinica == 2).ToList();
                contadorNoCompatible = obtenerResultados(noCompatibles);
                strDatos = strDatos + "[";
                strDatos = strDatos + "'No compatible'" + "," + contadorNoCompatible;
                strDatos = strDatos + "],";
                List<EntListaSegmentacion> incompletos = ListaGrafica.Where(x => x.CatResultados.IdCatResultadosCompatibilidadHistoriaClinica == 3).ToList();
                contadorIncompleto = obtenerResultados(incompletos);
                strDatos = strDatos + "[";
                strDatos = strDatos + "'Incompleto'" + "," + contadorIncompleto;
                strDatos = strDatos + "],";
                strDatos = strDatos + "]";
                isZero =  sumaContadores(contadorCompatible + contadorNoCompatible + contadorIncompleto);
                if (isZero )
                {
                    strDatos = string.Empty;
                }
            }
            return strDatos;
        }

        public int obtenerResultados(List<EntListaSegmentacion> ListaSegmentacion)
        {
            int consultasSegmentacion = 0;
            if (ListaSegmentacion.Count != 0)
            {
                foreach (var segmentacion in ListaSegmentacion)
                {
                    consultasSegmentacion += Convert.ToInt16(segmentacion.Consultas);
                }
            }
            else
            {
                consultasSegmentacion = 0;
            }

            return consultasSegmentacion;

        }

        public List<EntGenero> ObtenerCuentaGenero(EntSegmentacionOrganizacional Segmentacion)
        {
            List<EntGenero> ListaGeneros = new DatReporteEvalMedicaCandidatos().ObtenerLIstaCuentaGenero(Segmentacion);
            return ListaGeneros;
        }

        //-----------------------------------------------------------------------------------------------------------------------------------------



        public string ObtenerDatosReporteExcel(EntSegmentacionOrganizacional EntSegmentacion, int IdEmpleado)
        {
            List<string> Fechas = ObtenerRangosFechas(EntSegmentacion.FechaInicio, EntSegmentacion.FechaFin);
            List<EntListaSegmentacion> listaEstatales = new DatReporteEvalMedicaCandidatos().ObtenerLIstaEstatalesExcel(EntSegmentacion);
            List<EntListaSegmentacion> listaDetalleExamenes = new DatReporteEvalMedicaCandidatos().ObtenerLIstaExcel(EntSegmentacion);
            List<EntCaracteristicasCompatibilidadHistoriaClinica> listaCatalogoCaracteristicas = new DatReporteEvalMedicaCandidatos().ObtenerLIstaCaracteristicasCompatibilidad();
            List<EntCatResultadosCompatibilidadHistoriaClinica> ListaCatalogoResultados = new DatReporteEvalMedicaCandidatos().ObtenerLIstaResultadosCompatibilidadHistoriaClinica();
            string RegionStaff = string.Empty;
            int contador = 0;

            //Obtenemos los años para identificar cuanta tablas se generan en el excel, para esto recorremos la lista de fechas       
            List<EntCatClinico> listaMesAniosCompletos = new List<EntCatClinico>();
            string htmlReporte = string.Empty;

            foreach (string fecha in Fechas)
            {
                EntCatClinico objClinico = new EntCatClinico();
                string Mes = NombreMes(Convert.ToDateTime(fecha.Split('-')[0].Trim()).Month);
                string Anio = Convert.ToDateTime(fecha.Split('-')[0].Trim()).Year.ToString();
                objClinico.DescripcionClinico = Mes;
                objClinico.IdCatClinico = int.Parse(Anio);
                listaMesAniosCompletos.Add(objClinico);
            }

            var aniosDistintos = listaMesAniosCompletos.Select(x => x.IdCatClinico).Distinct(); //Obtengo los años del rango de fechas, con esto ya se cuantas veces voy a generar una tabla
            #region Titulos
            RegionStaff = new DatReporteEvalMedicaCandidatos().obtenerRegionSttaf(IdEmpleado);
            //Foreach para empezar a generar el html por año y mes 
            
            htmlReporte += @"<table style='width: 100%; max-width: 100%; margin-bottom: 20px;' id='ReporteEvalucion'>";
            htmlReporte += "<tr style='background-color: #f9f9f9; border-top: 1px solid #e7eaec; line-height: 1.42857; padding: 8px; vertical-align: top; text-align: left;'>";
            htmlReporte += "<td colspan='10'>";
            htmlReporte += "<center>REPORTE DE ATENCIÓN MÉDICA A CANDIDATOS </center>";
            htmlReporte += "</td>";
            htmlReporte += "</tr>";
            htmlReporte += "<tr style='background-color: #f9f9f9; border-top: 1px solid #e7eaec; line-height: 1.42857; padding: 8px; vertical-align: top; text-align: left;'>";
            htmlReporte += "<td colspan='10'>";
            htmlReporte += "<center>EXAMENES MÉDICOS DE ADMISIÓN     " + EntSegmentacion.FechaInicio + " - " + EntSegmentacion.FechaFin + " </center>";
            htmlReporte += "</td>";
            htmlReporte += "</tr>";
            htmlReporte += "<td colspan='10'>";
            htmlReporte += "<center> " + RegionStaff.ToUpper() + "</center>";
            htmlReporte += "</td>";
            htmlReporte += "</tr>";
            htmlReporte += "</tr>";
            #endregion
            foreach (var año in aniosDistintos)
            {
                
                List<EntCatClinico> listaMeses = listaMesAniosCompletos.Where(c => c.IdCatClinico == año).ToList();//Obtengo los meses del año
                #region encabezado
                //creamos encabezado
                htmlReporte += @"<tr style='background-color: #d30a0a !important; color: #ffffff;'>";
                htmlReporte += @"<td> UO </td>";
                htmlReporte += @"<td> TOTAL " + año + " </td>";
                for (int i = 0; i < listaMeses.Count(); i++)
                {

                    htmlReporte += @"<td  style='background-color: #000000 !important; color: #ffffff ;' align='center'>" + listaMeses[i].DescripcionClinico.ToUpper() + "</td>";
                    htmlReporte += @"<td># REALIZADO</td>";
                    htmlReporte += @"<td>SATISFACTORIO</td>";
                    htmlReporte += @"<td>%</td>";
                    htmlReporte += @"<td>NO SATISFACTORIO</td>";
                    htmlReporte += @"<td>%</td>";
                    //Creamos catalogo de incompatibilidad
                    foreach (var itemCompatibilidad in listaCatalogoCaracteristicas)
                    {
                        htmlReporte += @"<td>" + itemCompatibilidad.DescCatCaracteristicasCompatibilidadHistoriaClinica.ToUpper() + "</td>";
                    }
                    htmlReporte += @"<td>CAUSAS TOTALES</td>";
                }
                htmlReporte += @"</tr>";
                #endregion

                //Obtengo las diferentes estatales
                var estatales = listaEstatales.Select(x => x.DescCatEstatalBinomio).Distinct().ToList();

                foreach (var estatal in estatales)
                {
                    //Obtengo las regiones 
                    List<EntListaSegmentacion> regiones = listaEstatales.Where(y => y.DescCatEstatalBinomio == estatal).Distinct().ToList();

                    for (int i = 0; i < regiones.Count; i++)
                    {

                        //Realizar primera consulta
                        int contTotalyyyy = 0;

                        List<EntListaSegmentacion> totalAño = listaDetalleExamenes.Where(c => c.Años == año
                                                                        && c.DescCatEstatalBinomio == estatal
                                                                        && c.DescCatRegionPlanta == regiones[i].DescCatRegionPlanta).ToList();
                        contTotalyyyy = obtenerResultados(totalAño);
                        //var cuentaAño = totalAño.Select(x => x.Consultas).Count();
                        var descRegion = regiones[i].DescCatRegionPlanta.Replace("\t", "").Replace("\n", "");
                        htmlReporte += @"<tr>";
                        htmlReporte += @"<td>" + descRegion + " </td>";
                        htmlReporte += @"<td>" + contTotalyyyy + " </td>";//Resalizar subconsulta del total del año , se obtiene  de  listadetalleexamenes por año (item)

                        for (int p = 0; p < listaMeses.Count(); p++)
                        {
                            int contTotalMes = 0;
                            int contSatisfactorios = 0;
                            int contNoSatisfactorios = 0;
                            //Realizar segunda consulta
                            listaMeses[p].DescripcionClinico.ToString().ToUpper();
                            int mesEntero = Mes[listaMeses[p].DescripcionClinico.ToString().ToUpper()]; 
                            contador = Mes[listaMeses[p].DescripcionClinico.ToString().ToUpper()];
                            List<EntListaSegmentacion> totalMes = totalAño.Where(c =>  c.Mes == mesEntero).ToList();
                            contTotalMes = obtenerResultados(totalMes);
                            htmlReporte += @"<td> " + contTotalMes + " </td>";//Resalizar subconsulta del total del mes por año , se obtiene  de  listadetalleexamenes por año y mes                       
                            htmlReporte += @"<td>  " + contTotalMes + "</td>";//es la misma que la anterior Realizados


                            //Realizar tercera consulta
                            List<EntListaSegmentacion> satisfsctorios = totalMes.Where(x => x.CatResultados.IdCatResultadosCompatibilidadHistoriaClinica == 1).ToList();
                            contSatisfactorios = obtenerResultados(satisfsctorios);

                            htmlReporte += @"<td> " + contSatisfactorios + " </td>";//Se realiza subconsulta del total de historias con estatsus satisfacorio = 1(ID) de la listadetalleexamenes por mes y año y id de satisfactorio
                            if (contTotalMes != 0)
                            {
                                var porcentaje = Math.Round((((double)contSatisfactorios * 100 / (double)contTotalMes) ), 0);
                                htmlReporte += "<td>" + porcentaje + "%</td>";//Aplicar regla de 3 ,  total de satisfactorios X 100 / del total del mes
                            }
                            else
                            {
                                htmlReporte += @"<td> 0 %</td>";
                            }

                            //Realizar cuarta consulta
                            List<EntListaSegmentacion> noSatisfsctorios = totalMes.Where(x => x.CatResultados.IdCatResultadosCompatibilidadHistoriaClinica == 2).ToList();
                            contNoSatisfactorios = obtenerResultados(noSatisfsctorios);
                            htmlReporte += @"<td> "+ contNoSatisfactorios + "</td>";//Se realiza subconsulta del total de historias con estatsus  nosatisfacorio = 2(ID) de la listadetalleexamenes por mes y año y id de satisfactorio

                            if (contTotalMes != 0)
                            {
                                var porcentaje = Math.Round((((double)contNoSatisfactorios * 100 / (double)contTotalMes)), 0);
                                htmlReporte += @"<td> %" + porcentaje + "</td>"; //Aplicar regla de 3 ,  total de no satisfactorios X 100 / del total del mes
                            }
                            else
                            {
                                htmlReporte += @"<td> 0 %</td>";
                            }

                            foreach (var itemCompatibilidad in listaCatalogoCaracteristicas)
                            {
                                int conCaracteristicas = 0;
                                //Realizar 5 consulta
                                List<EntListaSegmentacion> caracteristicas = noSatisfsctorios.Where(y => y.CatCarCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica == itemCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica).ToList();
                                conCaracteristicas = obtenerResultados(caracteristicas);
                                htmlReporte += @"<td> " + conCaracteristicas + "</td>"; //Se realiza subconsulta  del total de historias con estatus  no satisfacorio = 2(ID) de la listadetalleexamenes por mes ,año , id de no satisfactorio ,nombre del  catologo

                            }

                            htmlReporte += @"<td> "+ contNoSatisfactorios + "</td>"; //SUMATORIO de todas las cusas de no satisfactorio por mes, es igual a TOTAL NO SATISFACTORIOS

                        }
                        htmlReporte += @"</tr>";

                    }
                    htmlReporte += @"<tr style='background-color: DarkGray;'>";
                    //-----------------------------------
                    //Aqui empieza el reglón de estatales.
                    int conTotalyyyyEstatal = 0;
                    htmlReporte += @"<td> " + estatal.Replace("\t", "").Replace("\n", "") + " </td>"; //primer campo estatal
                    List<EntListaSegmentacion> totalAñoEstatal = listaDetalleExamenes.Where(c => c.Años == año
                                                   && c.DescCatEstatalBinomio == estatal).ToList();
                    conTotalyyyyEstatal = obtenerResultados(totalAñoEstatal);
                    htmlReporte += @"<td> " + conTotalyyyyEstatal + " </td>";// Total por estatal anual.

                    for (int p = 0; p < listaMeses.Count(); p++)
                    {
                        int conTotalMesesEstatal = 0;
                        int contSatisfactoriosEstatal = 0;
                        int contNoSatisfactoriosEstatal = 0;
                        int mesEntero = Mes[listaMeses[p].DescripcionClinico.ToString().ToUpper()];
                        //int mesContado = contador;
                        List<EntListaSegmentacion> totalMesEstatal = totalAñoEstatal.Where(c => c.Mes == mesEntero).ToList();
                        conTotalMesesEstatal = obtenerResultados(totalMesEstatal);
                        htmlReporte += @"<td> " + conTotalMesesEstatal + " </td>"; //Total por mes estatal


                        htmlReporte += @"<td> " + conTotalMesesEstatal + " </td>"; //Realizados 

                        List<EntListaSegmentacion> satisfsctoriosEstatal = totalMesEstatal.Where(x => x.CatResultados.IdCatResultadosCompatibilidadHistoriaClinica == 1).ToList();
                        contSatisfactoriosEstatal = obtenerResultados(satisfsctoriosEstatal);
                        htmlReporte += @"<td> " + contSatisfactoriosEstatal + "</td>"; // Total satisfactorios por estatal 
                        if (conTotalMesesEstatal != 0)
                        {
                            var porcentaje = Math.Round((((double)contSatisfactoriosEstatal * 100 / (double)conTotalMesesEstatal)), 0);
                            htmlReporte += "<td>" + porcentaje + "%</td>";//Aplicar regla de 3 ,  total de satisfactorios X 100 / del total del mes
                        }
                        else
                        {
                            htmlReporte += @"<td> 0 %</td>";
                        }

                        List<EntListaSegmentacion> noSatisfsctoriosEstatal = totalMesEstatal.Where(x => x.CatResultados.IdCatResultadosCompatibilidadHistoriaClinica == 2).ToList();
                        contNoSatisfactoriosEstatal = obtenerResultados(noSatisfsctoriosEstatal);
                        htmlReporte += @"<td> " + contNoSatisfactoriosEstatal + "</td>";//Se realiza subconsulta del total de historias con estatsus  nosatisfacorio = 2(ID) de la listadetalleexamenes por mes y año y id de satisfactorio
                        if (conTotalMesesEstatal != 0)
                        {
                            var porcentaje = Math.Round((((double)contNoSatisfactoriosEstatal * 100 / (double)conTotalMesesEstatal)), 0);
                            htmlReporte += "<td>" + porcentaje + "%</td>";//Aplicar regla de 3 ,  total de satisfactorios X 100 / del total del mes
                        }
                        else
                        {
                            htmlReporte += @"<td> 0 %</td>";
                        }
                        foreach (var itemCompatibilidad in listaCatalogoCaracteristicas)
                        {
                            //Realizar 5 consulta
                            int conCaracteristicas = 0;
                            List<EntListaSegmentacion> caracteristicas = noSatisfsctoriosEstatal.Where(y => y.CatCarCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica == itemCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica).ToList();
                            conCaracteristicas = obtenerResultados(caracteristicas);
                            htmlReporte += @"<td> " + conCaracteristicas + "</td>"; //Se realiza subconsulta  del total de historias con estatus  no satisfacorio = 2(ID) de la listadetalleexamenes por mes ,año , id de no satisfactorio ,nombre del  catologo
                        }

                        htmlReporte += @"<td> " + contNoSatisfactoriosEstatal + "</td>"; //SUMATORIO de todas las cusas de no satisfactorio por mes, es igual a TOTAL NO SATISFACTORIOS
                    }
                    htmlReporte += @"</tr>";
                   
                }
                //-------------------------
                //Empieza total general.
                
                htmlReporte += @"<tr style='background-color: CornflowerBlue;'>";

                htmlReporte += @"<td>   Total General Mexico  </td>"; //primer campo estatal
                int contTotalGeneral = 0;
                List<EntListaSegmentacion> totalAñoGeneral = listaDetalleExamenes.Where(c => c.Años == año).ToList();
                contTotalGeneral = obtenerResultados(totalAñoGeneral);
                htmlReporte += @"<td> " + contTotalGeneral + " </td>";// Total por estatal anual.

                for (int p = 0; p < listaMeses.Count(); p++)
                {
                    int contTotalMesGeneral = 0;
                    int contSatisfactoriosGeneral = 0;
                    int contNoSatisfactoriosGeneral = 0;
                    int mesEntero = Mes[listaMeses[p].DescripcionClinico.ToString().ToUpper()];
                    //int mesContado = contador;
                    List<EntListaSegmentacion> totalMesGeneral = totalAñoGeneral.Where(c => c.Mes == mesEntero).ToList();
                    contTotalMesGeneral = obtenerResultados(totalMesGeneral);
                    htmlReporte += @"<td> " + contTotalMesGeneral + " </td>"; //Total por mes estatal


                    htmlReporte += @"<td> " + contTotalMesGeneral + " </td>"; //Realizados 

                    List<EntListaSegmentacion> satisfsctoriosGeneral = totalMesGeneral.Where(x => x.CatResultados.IdCatResultadosCompatibilidadHistoriaClinica == 1).ToList();
                    contSatisfactoriosGeneral = obtenerResultados(satisfsctoriosGeneral);
                    htmlReporte += @"<td> " + contSatisfactoriosGeneral + "</td>"; // Total satisfactorios por estatal 
                    if (contTotalMesGeneral != 0)
                    {
                        var porcentaje = Math.Round((((double)contSatisfactoriosGeneral * 100 / (double)contTotalMesGeneral)), 0);
                        htmlReporte += "<td>" + porcentaje + "%</td>";//Aplicar regla de 3 ,  total de satisfactorios X 100 / del total del mes
                    }
                    else
                    {
                        htmlReporte += @"<td> 0 %</td>";
                    }

                    List<EntListaSegmentacion> noSatisfsctoriosGeneral = totalMesGeneral.Where(x => x.CatResultados.IdCatResultadosCompatibilidadHistoriaClinica == 2).ToList();
                    contNoSatisfactoriosGeneral = obtenerResultados(noSatisfsctoriosGeneral);
                    htmlReporte += @"<td> " + contNoSatisfactoriosGeneral + "</td>";//Se realiza subconsulta del total de historias con estatsus  nosatisfacorio = 2(ID) de la listadetalleexamenes por mes y año y id de satisfactorio
                    if (contTotalMesGeneral != 0)
                    {
                        var porcentaje = Math.Round((((double)contNoSatisfactoriosGeneral * 100 / (double)contTotalMesGeneral)), 0);
                        htmlReporte += "<td>" + porcentaje + "%</td>";//Aplicar regla de 3 ,  total de satisfactorios X 100 / del total del mes
                    }
                    else
                    {
                        htmlReporte += @"<td> 0 %</td>";
                    }
                    foreach (var itemCompatibilidad in listaCatalogoCaracteristicas)
                    {
                        int conCaracteristicas = 0;
                        //Realizar 5 consulta
                        List<EntListaSegmentacion> caracteristicas = noSatisfsctoriosGeneral.Where(y => y.CatCarCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica == itemCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica).ToList();
                        conCaracteristicas = obtenerResultados(caracteristicas);
                        htmlReporte += @"<td> " + conCaracteristicas + "</td>"; //Se realiza subconsulta  del total de historias con estatus  no satisfacorio = 2(ID) de la listadetalleexamenes por mes ,año , id de no satisfactorio ,nombre del  catologo
                    }

                    htmlReporte += @"<td> " + contNoSatisfactoriosGeneral + "</td>"; //SUMATORIO de todas las cusas de no satisfactorio por mes, es igual a TOTAL NO SATISFACTORIOS
                }
                htmlReporte += @"</tr>";

            }
            htmlReporte += @"</table>";

            return htmlReporte;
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
                    string FechaTemp = FechaInicio + " - " + DiasDelMes + "/" + Mes + "/" + Anio;
                    Fechas.Add(FechaTemp);
                    Contador += 1;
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

        //-----------------------------------------------------------------------------------------------------------------------------------------
        public List<EntListaSegmentacion> ObtenerListaArbolSegmentacion(int IdEmpleado, int IdEmpresa)
        {
            List<EntListaSegmentacion> ListaParaArbol = new DatReporteEvalMedicaCandidatos().ObtenerLIstaPermisosSegmentacionPorEmpleado(IdEmpleado, IdEmpresa);
            return ListaParaArbol;
        }
        public List<EntCatUnidadNegocio> ObtenerResultadosArbolCandidatos(string UnidadesNegocio, int IdEmpresa)
        {
            List<EntCatUnidadNegocio> LstUnidadesNegocio = new DatReporteEvalMedicaCandidatos().GetResultadosArbolCandidatos(UnidadesNegocio, IdEmpresa);
            return LstUnidadesNegocio;
        }
        public Dictionary<string, int> Mes = new Dictionary<string, int>()
        {

            {"ENERO",1},
            {"FEBRERO",2},
            {"MARZO",3},
            {"ABRIL",4},
            {"MAYO",5},
            {"JUNIO",6},
            {"JULIO",7},
            {"AGOSTO",8},
            {"SEPTIEMBRE",9},
            {"OCTUBRE",10},
            {"NOVIEMBRE",11},
            {"DICIEMBRE",12},
        };
        public string ObtenerRegionlStaff(int IdEmpleado)
        {
            string RegionStaff = new DatReporteEvalMedicaCandidatos().obtenerRegionSttaf(IdEmpleado);
            return RegionStaff;
        }
    }
}
