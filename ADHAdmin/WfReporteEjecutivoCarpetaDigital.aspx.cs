using ADHAdmin.Servicios;
using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using com.inssoftmx.Utils;
using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ADHAdmin
{
    public partial class WfReporteEjecutivoCarpetaDigital : System.Web.UI.Page
    {

        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                generarExcelReporteEjecutivo();
            }
            catch (Exception exc)
            {
                log.Error(this, exc);
                throw new ApplicationException(exc.Message);
            }
        }

        /// <summary>
        /// Obtiene un entero del request.
        /// </summary>
        /// <param name="clave"></param>
        /// <returns></returns>
        private int obtenerParametroEntero(string clave)
        {
            int valor = 0;
            if (!string.IsNullOrEmpty(Request.QueryString[clave]))
            {
                try
                {
                    valor = Convert.ToInt32(Request.QueryString[clave]);
                }
                catch (NotFiniteNumberException e)
                {
                    log.Error(this, e);
                    throw new ApplicationException(e.Message);
                }
            }
            return valor;
        }

        /// <summary>
        /// Convierte un elemento Request en una entidad C#.
        /// </summary>
        /// <param name="requestParams"></param>
        /// <param name="clave"></param>
        /// <returns></returns>
        private EntResumenEjecutivo parsearJsonAentidad(HttpRequest requestParams, string clave)
        {
            EntResumenEjecutivo entResumenEjecutivo = null;
            if (requestParams.Params[clave] != null)
            {
                string jsonResumen = requestParams.Params[clave];

                try
                {
                    entResumenEjecutivo = JsonTo.entidad<EntResumenEjecutivo>(jsonResumen);
                }
                catch (Exception e)
                {
                    log.Error(this, e);
                    throw new ApplicationException(e.Message);
                }
            }
            return entResumenEjecutivo;
        }

        /// <summary>
        /// Obtiene el ciclo de evaluacion en formato id-ddMMyyy
        /// </summary>
        /// <param name="entResumenEjecutivoRequest"></param>
        /// <returns></returns>
        private string obtenerCicloEvaluacion(EntResumenEjecutivo entResumenEjecutivoRequest) {
            EntEvaluacion evaluacion = new BusNom035().obtenerEvaluacionEnCurso(entResumenEjecutivoRequest.resumenEmpresa.IdEmpresa, entResumenEjecutivoRequest.resumenCentroDeTrabajo.idCentroDeTrabajo);
            string fechaInicio = evaluacion.fechaInicio != null ? evaluacion.fechaInicio.ToString("ddMMyyyy") :"" ;
            return evaluacion.cicloEvaluacion + "-" + fechaInicio;
            


        }


        /// <summary>
        /// Genera un reporte de tipo excel  para el resumen ejecutivo
        /// </summary>
        private void generarExcelReporteEjecutivo()
        {

            EntResumenEjecutivo entResumenEjecutivoRequest = parsearJsonAentidad(Request,"resumen");

            if (esPeticionValida(entResumenEjecutivoRequest)) {

                entResumenEjecutivoRequest.alcance.valor = obtenerAlcance(entResumenEjecutivoRequest);
                int idEmpresa = entResumenEjecutivoRequest.resumenEmpresa.IdEmpresa;
                bool masDeUnCT = entResumenEjecutivoRequest.listaCentrosDeTrabajo.Count > 1;
                
                EntResumenEjecutivo entResumenEjecutivoResponse = new ServiceCarpetaDigital().obtenerResumenEjecutivo(entResumenEjecutivoRequest);
                string ciclodeEvaluacion = obtenerCicloEvaluacion(entResumenEjecutivoRequest);
                using (ExcelPackage excelPackage = new ExcelPackage())
                {
                    using (ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add("Resumen Ejecutivo"))
                    {

                        asignarAnchoDeColumnas(worksheet);
                        alinearTextoDeColumnas(worksheet);

                        //Encabezado línea uno
                        worksheet.Cells["A1:D1"].Merge = true;
                        worksheet.Cells["E1:K1"].Merge = true;
                        worksheet.Cells["L1:M1"].Merge = true;
                        worksheet.Cells["N1:O1"].Merge = true;
                        cargarImagenAplicativo(worksheet);

                        worksheet.Cells["N1:O1"].Value = "ADHe.035";
                        worksheet.Cells["N1:O1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        worksheet.Cells["L1:O1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        worksheet.Cells["L1:O1"].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#2B3E61"));
                        asignarFormatoDeFuente(worksheet, "N1:O1", 20, "#2B3E61", Color.White, true);



                        var tituloDocumento = worksheet.Cells["E1:K1"];
                        var titulo = tituloDocumento.RichText.Add("Resumen Ejecutivo" + Environment.NewLine);
                        var subtitulo = tituloDocumento.RichText.Add(" Diagnóstico de la Aplicación de Guía(s)para la ");
                        var nom = tituloDocumento.RichText.Add("NOM 035");

                        titulo.Size = 25;
                        titulo.Color = ColorTranslator.FromHtml("#2B3E61");
                        titulo.Bold = true;
                        subtitulo.Size = 14;
                        subtitulo.Color = ColorTranslator.FromHtml("#2B3E61");
                        nom.Size = 15;
                        nom.Color = ColorTranslator.FromHtml("#2B3E61");
                        nom.Bold = true;

                        worksheet.Cells["A2:D2"].Merge = true;
                        worksheet.Cells["E2:H2"].Merge = true;
                        worksheet.Cells["I2:L2"].Merge = true;
                        worksheet.Cells["M2:O2"].Merge = true;
                        asignarFormatoDeFuente(worksheet, "A2:O2", 12, "#182845", Color.White, true);


                        worksheet.Cells["A2"].Value = "Empresa: " + entResumenEjecutivoResponse.resumenEmpresa.DescEmpresa;
                        worksheet.Cells["E2"].Value = "Subempresa: " + entResumenEjecutivoResponse.resumenEmpresa.DescSubEmpresa;
                        worksheet.Cells["I2"].Value = "Centro de trabajo: " + (masDeUnCT ? "--" : entResumenEjecutivoResponse.resumenCentroDeTrabajo.nombre);
                        worksheet.Cells["M2"].Value = "Ciclo de evaluación (Vigente): " + ciclodeEvaluacion;

                        worksheet.Cells["A3:O3"].Merge = true;

                        worksheet.Cells["A4:D4"].Merge = true;
                        worksheet.Cells["E4:G4"].Merge = true;
                        worksheet.Cells["H4:K4"].Merge = true;
                        worksheet.Cells["L4:O4"].Merge = true;
                        asignarFormatoDeFuente(worksheet, "A4:O4", 12, "#E96329", Color.White, true);

                        worksheet.Cells["A4"].Value = "Alcance: "+ entResumenEjecutivoResponse.alcance.valor;
                        worksheet.Cells["E4"].Value = "Trabajadores Activos: " + entResumenEjecutivoResponse.trabajadoresActivos;
                        worksheet.Cells["H4"].Value = "Trabajadores evaluados ATS: " + entResumenEjecutivoResponse.trabajadoresEvaluadosATS;
                        worksheet.Cells["L4"].Value = "Trabajadores evaluados FRP o FRP + EO: " + entResumenEjecutivoResponse.trabajadoresEvaluadosFRP;

                        asignarFormatoDeFuente(worksheet, "A5:O5", 11, "#FB6500", Color.White, true);


                        worksheet.Cells["A5"].Value = "No de trabajador";
                        worksheet.Cells["B5"].Value = "Nombre";
                        worksheet.Cells["C5"].Value = "Apellido Paterno";
                        worksheet.Cells["D5"].Value = "Apellido Materno";
                        worksheet.Cells["E5"].Value = "Género";
                        worksheet.Cells["F5"].Value = "Empresa";
                        worksheet.Cells["G5"].Value = "Subempresa ";
                        worksheet.Cells["H5"].Value = "Centro de trabajo";
                        worksheet.Cells["I5"].Value = " Ciclo de evaluación(Vigente)";
                        worksheet.Cells["J5"].Value = "Resultados ATS";
                        worksheet.Cells["K5"].Value = "Resultado tipo FRP o Resultado tipo FRP + EO";
                        worksheet.Cells["L5"].Value = "Tipo FRP o Tipo FRP + EO";
                        worksheet.Cells["M5"].Value = "Descripción FRP o Descripción FRP + EO";
                        worksheet.Cells["N5"].Value = "Calificación FRP o Calificación FRP + EO";
                        worksheet.Cells["O5"].Value = "Fecha de terminación de actividad";


                        worksheet.Row(5).Height = 40;
                        worksheet.Row(4).Height = 30;
                        worksheet.Row(2).Height = 30;
                        worksheet.Row(1).Height = 80;


                        //Logotipo Empresa.
                        try
                        {
                            byte[] logoEmpresa = new BusIdentificacion().obtenerLogoEmpresa(idEmpresa);
                            if (logoEmpresa != null && logoEmpresa.Length > 0)
                            {
                                MemoryStream msEmpresa = new MemoryStream(logoEmpresa);
                                System.Drawing.Image imgEmpresa = System.Drawing.Image.FromStream(msEmpresa);
                                ExcelPicture picEmpresa = worksheet.Drawings.AddPicture("LogoEmpresa", imgEmpresa);
                                string[] alto = new string[] { "A1" };
                                string[] ancho = new string[] { "A1", "B1", "C1", "D1" };
                                customizarImagenEmpresarial(picEmpresa, imgEmpresa, worksheet, alto, ancho);
                            }
                        }
                        catch (Exception e)
                        {
                            log.Error(this, e);
                        }



                        int countRow = 5;
                        int lastCountRow = 0;
                        if (entResumenEjecutivoResponse.informacionResumenEjecutivo != null && entResumenEjecutivoResponse.informacionResumenEjecutivo.Count > 0)
                        {
                            DataTable tableResumen = new DataTable();
                            tableResumen.Columns.Add("noTrabajador");
                            tableResumen.Columns.Add("nombre");
                            tableResumen.Columns.Add("apellidoPaterno");
                            tableResumen.Columns.Add("apellidoMaterno");
                            tableResumen.Columns.Add("genero");
                            tableResumen.Columns.Add("empresa");
                            tableResumen.Columns.Add("subempresa");
                            tableResumen.Columns.Add("centroTrabajo");
                            tableResumen.Columns.Add("cicloEvaluacion");
                            tableResumen.Columns.Add("resultadoATS");
                            tableResumen.Columns.Add("resultadoFRP");
                            tableResumen.Columns.Add("tipoFRP");
                            tableResumen.Columns.Add("descripcionFRP");
                            tableResumen.Columns.Add("calificacion");
                            tableResumen.Columns.Add("fechaTermino");


                            foreach (EntInfoResumenEjecutivo resumen in
                                entResumenEjecutivoResponse.informacionResumenEjecutivo)
                            {
                                countRow++;
                                var row = tableResumen.NewRow();

                                row["noTrabajador"] = resumen.empleado.NoColaborador;
                                row["nombre"] = resumen.empleado.Nombres;
                                row["apellidoPaterno"] = resumen.empleado.ApellidoPaterno;
                                row["apellidoMaterno"] = resumen.empleado.ApellidoMaterno;
                                row["genero"] = resumen.empleado.descGenero;
                                row["empresa"] = resumen.empleado.Empresa.DescEmpresa;
                                row["subempresa"] = resumen.empleado.Empresa.DescSubEmpresa;
                                row["centroTrabajo"] = resumen.descCentroDeTrabajo;
                                row["cicloEvaluacion"] = resumen.descCicloEvaluacion;
                                row["resultadoATS"] = resumen.descResultadoATS;
                                row["resultadoFRP"] = resumen.descResultadoFRP;
                                row["tipoFRP"] = resumen.descripcionTipoFRP;
                                row["descripcionFRP"] = resumen.descripcionCatDominio;
                                row["calificacion"] = resumen.calificacion;
                                row["fechaTermino"] = resumen.fechaTerminacion;
                                tableResumen.Rows.Add(row);
                                worksheet.Row(countRow).Height = 25;

                            }

                            int cell1 = countRow + 2;
                            worksheet.Row(cell1).Height = 30;
                            int cell2 = countRow + 3;
                            worksheet.Row(cell2).Height = 30;
                            lastCountRow = countRow + 4;
                            worksheet.Row(lastCountRow).Height = 30;

                            worksheet.Cells["K" + cell1 + ":N" + cell1].Merge = true;
                            worksheet.Cells["K" + cell2 + ":N" + cell2].Merge = true;
                            worksheet.Cells["K" + lastCountRow + ":N" + lastCountRow].Merge = true;

                            var ats = worksheet.Cells["K" + cell1];
                            var ats1 = ats.RichText.Add("ATS :");
                            var ats2 = ats.RichText.Add("Aconteciomiento Traumático Severo");

                            ats1.Size = 18;
                            ats1.Color = ColorTranslator.FromHtml("#000000");
                            ats1.Bold = true;
                            ats2.Size = 14;
                            ats2.Color = ColorTranslator.FromHtml("#000000");

                            var frp = worksheet.Cells["K" + cell2];
                            var frp1 = frp.RichText.Add("FRP: ");
                            var frp2 = frp.RichText.Add("Factores de riesgo Psicosocial");

                            frp1.Size = 18;
                            frp1.Color = ColorTranslator.FromHtml("#000000");
                            frp1.Bold = true;
                            frp2.Size = 14;
                            frp2.Color = ColorTranslator.FromHtml("#000000");

                            var frpEo = worksheet.Cells["K" + lastCountRow];
                            var frpEo1 = frpEo.RichText.Add("EO: ");
                            var frpEo2 = frpEo.RichText.Add("Entorno Organizacional");

                            frpEo1.Size = 18;
                            frpEo1.Color = ColorTranslator.FromHtml("#000000");
                            frpEo1.Bold = true;
                            frpEo2.Size = 14;
                            frpEo2.Color = ColorTranslator.FromHtml("#000000");

                            worksheet.Cells["A6"].LoadFromDataTable(tableResumen, false);
                        }
                        worksheet.Cells["A2:O" + lastCountRow].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        worksheet.Cells["A2:O" + lastCountRow].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        worksheet.Cells["A2:O" + lastCountRow].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        worksheet.Cells["A2:O" + lastCountRow].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        worksheet.Cells["A2:O" + lastCountRow].Style.Border.Top.Color.SetColor(ColorTranslator.FromHtml("#EDEDED"));
                        worksheet.Cells["A2:O" + lastCountRow].Style.Border.Bottom.Color.SetColor(ColorTranslator.FromHtml("#EDEDED"));
                        worksheet.Cells["A2:O" + lastCountRow].Style.Border.Left.Color.SetColor(ColorTranslator.FromHtml("#EDEDED"));
                        worksheet.Cells["A2:O" + lastCountRow].Style.Border.Right.Color.SetColor(ColorTranslator.FromHtml("#EDEDED"));



                        Response.Clear();
                        Response.BinaryWrite(excelPackage.GetAsByteArray());
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        Response.AddHeader("content-disposition", string.Format("attachment;filename=\"{0} {1}.xlsx\"", "Reporte_ejecutivo", DateTime.Now.ToString("ddMMyyHHmm")));
                        Response.Flush();
                        //Evita que se envie cualquier otro contenido.
                        Response.SuppressContent = true;

                        //Dirige el hilo para terminar, evitando el procesamiento adicional.
                        HttpContext.Current.ApplicationInstance.CompleteRequest();
                    }
                }


            }
            else
            {
                Response.Clear();
                Response.Write("<script>window.close();</script>");
                Response.Flush();
            }

           
        }


        private string obtenerAlcance(EntResumenEjecutivo entResumenEjecutivoRequest) {
            return "1".Equals(entResumenEjecutivoRequest.alcance.clave) ? "Total trabajadores" : "Muestra mínima";

        }
        private bool esPeticionValida(EntResumenEjecutivo resumenrRequest) {

            return resumenrRequest.resumenEmpresa.IdEmpresa > 0 &&
                resumenrRequest.resumenCentroDeTrabajo.idCentroDeTrabajo > 0
                && !string.IsNullOrEmpty(resumenrRequest.alcance.clave);
        }
        /// <summary>
        /// Asigna formato de letra para un rango de celdas
        /// </summary>
        /// <param name="worksheet"></param>
        /// <param name="rango"></param>
        /// <param name="tamaño"></param>
        /// <param name="htmlColor"></param>
        /// <param name="colorLetra"></param>
        /// <param name="isBold"></param>
        private void asignarFormatoDeFuente(ExcelWorksheet worksheet, string rango, int tamaño,
            string htmlColor, Color colorLetra, bool isBold ) {

            var rangoCelda = worksheet.Cells[rango];
            rangoCelda.Style.Font.Size = tamaño;
            rangoCelda.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            rangoCelda.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml(htmlColor));
            rangoCelda.Style.Font.Color.SetColor(colorLetra);
            rangoCelda.Style.Font.Bold = isBold;
        }


        /// <summary>
        /// carga la imagen del aplicativo.
        /// </summary>
        /// <param name="worksheet"></param>
        private void cargarImagenAplicativo(ExcelWorksheet worksheet)
        {
            try
            {
                System.Drawing.Image imgPlataforma = System.Drawing.Image.FromFile(Server.MapPath("AppTema/images/ADH.png"));
                ExcelPicture picPlataforma = worksheet.Drawings.AddPicture("LogoPlataforma", imgPlataforma);
                picPlataforma.SetPosition(0, 0, 11, 12);
                picPlataforma.SetSize(40);
            }
            catch (Exception e)
            {
                log.Error("Error obteniendo la imagen del aplicativo para excel carpeta digital.");
                log.Error(this, e);
            }
        }

        /// <summary>
        /// Asigna el tamaño del ancho de las columnas.
        /// </summary>
        /// <param name="excelWorksheet"></param>
        private void asignarAnchoDeColumnas(ExcelWorksheet excelWorksheet) {
            excelWorksheet.Column(1).Width =  15;
            excelWorksheet.Column(2).Width =  20;
            excelWorksheet.Column(3).Width =  20;
            excelWorksheet.Column(4).Width =  20;
            excelWorksheet.Column(5).Width =  20;
            excelWorksheet.Column(6).Width =  20;
            excelWorksheet.Column(7).Width =  20;
            excelWorksheet.Column(8).Width =  20;
            excelWorksheet.Column(9).Width =  20;
            excelWorksheet.Column(10).Width = 20;
            excelWorksheet.Column(11).Width = 25;
            excelWorksheet.Column(12).Width = 20;
            excelWorksheet.Column(13).Width = 25;
            excelWorksheet.Column(14).Width = 25;
            excelWorksheet.Column(15).Width = 20;
        }

        /// <summary>
        /// Alinea el texto al centro de la columna.
        /// </summary>
        /// <param name="excelWorksheet"></param>
        private void alinearTextoDeColumnas(ExcelWorksheet excelWorksheet) {
            alinearTextoColumna(excelWorksheet, 1);
            alinearTextoColumna(excelWorksheet, 2);
            alinearTextoColumna(excelWorksheet, 3);
            alinearTextoColumna(excelWorksheet, 4);
            alinearTextoColumna(excelWorksheet, 5);
            alinearTextoColumna(excelWorksheet, 6);
            alinearTextoColumna(excelWorksheet, 7);
            alinearTextoColumna(excelWorksheet, 8);
            alinearTextoColumna(excelWorksheet, 9);
            alinearTextoColumna(excelWorksheet, 10);
            alinearTextoColumna(excelWorksheet, 11);
            alinearTextoColumna(excelWorksheet, 12);
            alinearTextoColumna(excelWorksheet, 13);
            alinearTextoColumna(excelWorksheet, 14);
            alinearTextoColumna(excelWorksheet, 15);
        }

        private void alinearTextoColumna(ExcelWorksheet excelWorksheet, int columna) {
            excelWorksheet.Column(columna).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            excelWorksheet.Column(columna).Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            excelWorksheet.Column(columna).Style.WrapText = true;
        }


        /// <summary>
        /// Ajusta la imagen empresarial de acuerdo al tamaño de las filas y columnas definidas.
        /// </summary>
        /// <param name="picEmpresa"></param>
        /// <param name="imgEmpresa"></param>
        /// <param name="ws"></param>
        private void customizarImagenEmpresarial(ExcelPicture picEmpresa,
            System.Drawing.Image imgEmpresa, ExcelWorksheet ws, string[] alturaCell, string[] anchoCell)
        {

            int alturaCeldas = obtenerAlturaDeCeldas(ws, alturaCell);

            int anchoCeldas = obtenerAnchuraDeCeldas(ws, anchoCell);
            int index = (anchoCeldas - alturaCeldas) / 2;
            int startIndex = 0;

            if (imgEmpresa.Width == imgEmpresa.Height)
            {
                anchoCeldas = obtenerAnchuraDeCeldas(ws, anchoCell);
                startIndex = index + 10;
                picEmpresa.SetSize(alturaCeldas, alturaCeldas);
                picEmpresa.SetPosition(0, 0, 0, startIndex);

            }
            else if (imgEmpresa.Height > imgEmpresa.Width)
            {
                startIndex = index + 15;
                int ancho = Convert.ToInt32(alturaCeldas * 0.80);
                picEmpresa.SetSize(ancho, alturaCeldas);
                picEmpresa.SetPosition(0, 0, 0, startIndex);
            }
            else {
                anchoCell = new string[] { "A1" };
                anchoCeldas = obtenerAnchuraDeCeldas(ws, anchoCell);
                picEmpresa.SetSize(anchoCeldas, alturaCeldas);
                picEmpresa.SetPosition(0, 0, 0, 40);
            }
        }

        /// <summary>
        /// Se obtiene la altura total del conjunto de celdas verticales que 
        /// contienen la imagen empresarial. Para saber la altural del ontenedor.
        /// </summary>
        /// <param name="ws"></param>
        /// <returns></returns>
        private int obtenerAlturaDeCeldas(ExcelWorksheet ws, string[] alturaCell)
        {
            
            int altura = 0;
            foreach (string fila in alturaCell)
            {
                using (ExcelRange Rng1 = ws.Cells[fila])
                {
                    altura = altura + obtenerAltoDeCeldaEnPixeles(Rng1) - 1;
                }
            }
            return altura;
        }


        /// <summary>
        /// Se obtiene la suma total del conjunto de celdas horizontales que 
        /// contiene la imagen empresarial, para saber el ancho del contenerdor.
        /// </summary>
        /// <param name="ws"></param>
        /// <param name="columnas"></param>
        /// <returns></returns>
        private int obtenerAnchuraDeCeldas(ExcelWorksheet ws, string[] columnas)
        {
            int ancho = 0;
            foreach (string col in columnas)
            {
                using (ExcelRange Rng2 = ws.Cells[col])
                {
                    ancho = ancho + obtenerAnchoDeCeldaEnPixeles(Rng2) - 1;
                }
            }
            return ancho;
        }

        /// Se obtine la anchura de la celda en pixeles.
        /// Se realiza una conversión de DPI a PX
        /// </summary>
        /// <see cref="https://docs.microsoft.com/en-us/office/troubleshoot/excel/determine-column-widths"/>
        /// <param name="cell"></param>
        /// <returns></returns>
        private int obtenerAnchoDeCeldaEnPixeles(ExcelRange cell)
        {
            double columnWidth = cell.Worksheet.Column(cell.Start.Column).Width;
            Font font = new Font(cell.Style.Font.Name, cell.Style.Font.Size, FontStyle.Bold);

            double pxBaseline = Math.Round(obtenerMedidaDeTexto("1234567890", font) / 10);

            return (int)(columnWidth * pxBaseline);
        }

        /// <summary>
        /// Se obtiene la medida de texto base para calcular  el ancho de la celda.
        /// </summary>
        /// <param name="s"></param>
        /// <param name="font"></param>
        /// <returns></returns>
        private float obtenerMedidaDeTexto(string s, Font font)
        {
            using (var g = Graphics.FromHwnd(IntPtr.Zero))
            {
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

                return g.MeasureString(s, font, int.MaxValue, StringFormat.GenericTypographic).Width;
            }
        }

        /// <summary>
        /// Se obtine la altura de la celda en pixeles.
        /// Se realiza una conversión de DPI a PX
        /// </summary>
        /// <see cref="https://stackoverflow.com/questions/50352133/epplus-position-image-in-a-cell"/>
        /// <param name="cell"></param>
        /// <returns></returns>
        private static int obtenerAltoDeCeldaEnPixeles(ExcelRange cell)
        {
            using (Graphics graphics = Graphics.FromHwnd(IntPtr.Zero))
            {
                float dpiY = graphics.DpiY;
                return (int)(cell.Worksheet.Row(cell.Start.Row).Height * (1 / 72.0) * dpiY);
            }
        }
    }
}