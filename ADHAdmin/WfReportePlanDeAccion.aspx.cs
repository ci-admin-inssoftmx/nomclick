using ADHAdmin.Servicios;
using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;

namespace ADHAdmin
{
    public partial class WfReportePlanDeAccion : System.Web.UI.Page
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private BusPlanDeAccion busPlanDeAccion = new BusPlanDeAccion();

        private ServicePlanDeAccion servicePlanDeAccion = new ServicePlanDeAccion();

        private const string CONST_POSITIVO = "POSITIVO";

        private const string CONST_MUY_ALTO = "MUY ALTO";

        private Dictionary<string, string> coloresRiesgo = new Dictionary<string, string>()
        {
            { CONST_POSITIVO, "#E62F2D"},
            { CONST_MUY_ALTO, "#FF0000"},
            { "ALTO", "#FFC000"},
            { "MEDIO", "#E5E500"},
            { "BAJO", "#6BF56E"},
            { "NULO", "#9BE5F7"},
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                excelPlanDeAccion();
            }
            catch (Exception exc)
            {
                log.Error(this, exc);
                throw new ApplicationException(exc.Message);
            }
        }

        private void excelPlanDeAccion()
        {
            EntAccesoUsuarios datosAcceso = Session["UsuarioEmpleado"] as EntAccesoUsuarios;
            int idPlanAccion = obtenerParametroEntero("idPlanAccion");

            if (datosAcceso != null && idPlanAccion > 0)
            {
                EntPlanDeAccion planDeAccion = servicePlanDeAccion.obtenerInformacionGeneralPlanDeAccion(idPlanAccion);

                if (planDeAccion != null && !string.IsNullOrEmpty(planDeAccion.codigoPlanAccion))
                {
                    using (ExcelPackage pkg = new ExcelPackage())
                    {
                        using (ExcelWorksheet ws = pkg.Workbook.Worksheets.Add("Plan De Acción"))
                        {
                            //Logotipo Empresa.
                            ws.Cells["A1:B3"].Merge = true;
                            //Datos del Plan de accion.
                            ws.Cells["C1:F3"].Merge = true;
                            //Logotipo Plataforma
                            ws.Cells["G1:H3"].Merge = true;
                            //Codido del Plan de accion.
                            ws.Cells["A4:H4"].Merge = true;

                            //Logotipo Plataforma
                            ws.Cells["G1:H4"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            ws.Cells["G1:H4"].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#2b3e61"));

                            //Codido del Plan de accion.
                            ws.Cells["A4:H4"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            ws.Cells["A4:H4"].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#fb6500"));
                            ws.Cells["A4:H4"].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            ws.Cells["A4:H4"].Style.Border.Top.Color.SetColor(ColorTranslator.FromHtml("#d3d3d3"));
                            ws.Cells["A4:H4"].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            ws.Cells["A4:H4"].Style.Border.Right.Color.SetColor(ColorTranslator.FromHtml("#d3d3d3"));
                            ws.Cells["A4:H4"].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            ws.Cells["A4:H4"].Style.Border.Bottom.Color.SetColor(ColorTranslator.FromHtml("#d3d3d3"));
                            ws.Cells["A4:H4"].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            ws.Cells["A4:H4"].Style.Border.Left.Color.SetColor(ColorTranslator.FromHtml("#d3d3d3"));
                            ws.Cells["A4:H4"].Style.Font.Color.SetColor(Color.White);
                            ws.Cells["A4:H4"].Style.Font.Size = 16;

                            //Encabezados del Plan de accion.
                            ws.Cells["A5:H5"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            ws.Cells["A5:H5"].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#fb6500"));
                            ws.Cells["A5:H5"].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            ws.Cells["A5:H5"].Style.Border.Top.Color.SetColor(ColorTranslator.FromHtml("#d3d3d3"));
                            ws.Cells["A5:H5"].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            ws.Cells["A5:H5"].Style.Border.Right.Color.SetColor(ColorTranslator.FromHtml("#d3d3d3"));
                            ws.Cells["A5:H5"].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            ws.Cells["A5:H5"].Style.Border.Bottom.Color.SetColor(ColorTranslator.FromHtml("#d3d3d3"));
                            ws.Cells["A5:H5"].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            ws.Cells["A5:H5"].Style.Border.Left.Color.SetColor(ColorTranslator.FromHtml("#d3d3d3"));
                            ws.Cells["A5:H5"].Style.Font.Color.SetColor(Color.White);

                            //Ancho de columas de los encabezados del Plan de accion.
                            ws.Column(1).Width = 10;
                            ws.Column(2).Width = 35;
                            ws.Column(3).Width = 15;
                            ws.Column(4).Width = 15;
                            ws.Column(5).Width = 35;
                            ws.Column(6).Width = 15;
                            ws.Column(7).Width = 25;
                            ws.Column(8).Width = 35;

                            //Altura de filas de logotipos e informacion del Plan de accion.
                            ws.Row(1).Height = 25;
                            ws.Row(2).Height = 25;
                            ws.Row(3).Height = 25;
                            //Altura de fila del codigo del Plan de accion.
                            ws.Row(4).Height = 30;
                            //Altura de los encabezados del Plan de accion.
                            ws.Row(5).Height = 40;

                            //Configuracion de texto ajustado.
                            ws.Column(1).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                            ws.Column(1).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                            ws.Column(1).Style.WrapText = true;
                            ws.Column(2).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                            ws.Column(2).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                            ws.Column(2).Style.WrapText = true;
                            ws.Column(3).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                            ws.Column(3).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                            ws.Column(3).Style.WrapText = true;
                            ws.Column(4).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                            ws.Column(4).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                            ws.Column(4).Style.WrapText = true;
                            ws.Column(5).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                            ws.Column(5).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                            ws.Column(5).Style.WrapText = true;
                            ws.Column(6).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                            ws.Column(6).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                            ws.Column(6).Style.WrapText = true;
                            ws.Column(7).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                            ws.Column(7).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                            ws.Column(7).Style.WrapText = true;
                            ws.Column(8).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                            ws.Column(8).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                            ws.Column(8).Style.WrapText = true;

                            //Logotipo Empresa.
                            try
                            {
                                byte[] logoEmpresa = busPlanDeAccion.obtenerLogoEmpresaPorIdPlan(idPlanAccion);

                                if (logoEmpresa != null && logoEmpresa.Length > 0)
                                {
                                    MemoryStream msEmpresa = new MemoryStream(busPlanDeAccion.obtenerLogoEmpresaPorIdPlan(idPlanAccion));
                                    System.Drawing.Image imgEmpresa = System.Drawing.Image.FromStream(msEmpresa);
                                    ExcelPicture picEmpresa = ws.Drawings.AddPicture("LogoEmpresa", imgEmpresa);

                                    customizarImagenEmpresarial(picEmpresa, imgEmpresa, ws);
                                }
                            }
                            catch (Exception e)
                            {
                                log.Error(this, e);
                            }

                            //Datos del Plan de accion.
                            var normalTipo = ws.Cells["C1"].RichText.Add("Tipo de Opción: ");
                            normalTipo.Bold = false;
                            normalTipo.Color = ColorTranslator.FromHtml("#2b3e61");
                            var boldTipo = ws.Cells["C1"].RichText.Add(planDeAccion.descTipoDeOpcionPlan + Environment.NewLine);
                            boldTipo.Bold = true;
                            boldTipo.Color = ColorTranslator.FromHtml("#2b3e61");
                            var normalFechaHora = ws.Cells["C1"].RichText.Add("Fecha y Hora de Generación: ");
                            normalFechaHora.Bold = false;
                            normalFechaHora.Color = ColorTranslator.FromHtml("#2b3e61");
                            var boldFechaHora = ws.Cells["C1"].RichText.Add(DateTime.Now.ToString("dd/MM/yy/ hh:mm tt") + Environment.NewLine);
                            boldFechaHora.Bold = true;
                            boldFechaHora.Color = ColorTranslator.FromHtml("#2b3e61");
                            var normalResponsable = ws.Cells["C1"].RichText.Add("Responsable: ");
                            normalResponsable.Bold = false;
                            normalResponsable.Color = ColorTranslator.FromHtml("#2b3e61");
                            var boldResponsable = ws.Cells["C1"].RichText.Add(datosAcceso.Empleado.NombreCompleto);
                            boldResponsable.Bold = true;
                            boldResponsable.Color = ColorTranslator.FromHtml("#2b3e61");

                            //Logotipo Plataforma y leyenda "ADHe.035"
                            ws.Cells["G1"].Value = "ADHe.035";
                            ws.Cells["G1"].Style.Font.Size = 25;
                            ws.Cells["G1"].Style.Font.Color.SetColor(Color.White);
                            ws.Cells["G1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                            ws.Cells["G1"].Style.Indent = 7;
                            ws.Cells["G1"].Style.Font.Bold = true;

                            try
                            {
                                System.Drawing.Image imgPlataforma = System.Drawing.Image.FromFile(Server.MapPath("AppTema/images/ADH.png"));
                                ExcelPicture picPlataforma = ws.Drawings.AddPicture("LogoPlataforma", imgPlataforma);
                                picPlataforma.From.Column = 6;
                                picPlataforma.From.Row = 0;
                                picPlataforma.SetSize(44);
                            }
                            catch (Exception e)
                            {
                                log.Error(this, e);
                            }

                            string textoAlcance = obtenerTextoAlcance(planDeAccion.alcancePlanAccion);
                            //Codido del Plan de accion.
                            ws.Cells["A4"].Value = "Alcance: "+ textoAlcance + "      Plan de Acción: " + planDeAccion.codigoPlanAccion;
                            ws.Cells["A4:H4"].Style.Font.Bold = true;

                            //Encabezados del listado de las recomendaciones.
                            ws.Cells["A5"].Value = "Nivel";
                            ws.Cells["B5"].Value = "Acción" + Environment.NewLine + "(Envento o Recomendación)";
                            ws.Cells["C5"].Value = "Estatus";
                            ws.Cells["D5"].Value = "Fecha de Realización";
                            ws.Cells["E5"].Value = "Clasificación Plan";
                            ws.Cells["F5"].Value = "Nivel de Riesgo";
                            ws.Cells["G5"].Value = "Tipo de Acción";
                            ws.Cells["H5"].Value = "Personal Involucrado";
                            ws.Cells["A5:H5"].Style.Font.Bold = true;
                            ws.Column(6).Style.Font.Bold = true;
                            ws.Column(7).Style.Font.Bold = true;

                            //Recomendaciones del Plan de accion, Se adicionan los datos de las recomendaciones a la hoja mediante un DataTable.
                            DataTable table = new DataTable();
                            table.Columns.Add("nivel");
                            table.Columns.Add("accion");
                            table.Columns.Add("estatus");
                            table.Columns.Add("fechaRealizacion");
                            table.Columns.Add("clasificacionPlan");
                            table.Columns.Add("nivelRiesgo");
                            table.Columns.Add("tipoAccion");
                            table.Columns.Add("personalInvolucrado");

                            List<EntRecomencionesPlanAccion> recomendaciones = servicePlanDeAccion.obtenerDetalleConsultaPlanAccion(idPlanAccion, 2, 0);

                            foreach (var reco in recomendaciones)
                            {
                                var row = table.NewRow();

                                row["nivel"] = reco.descNivelPrioridad;
                                row["accion"] = reco.descRecomendacion;
                                row["estatus"] = reco.descEstatus;
                                row["fechaRealizacion"] = reco.fechaRealizacion;
                                row["clasificacionPlan"] = reco.clasificacionPlan;
                                row["nivelRiesgo"] = reco.desNivelRiesgo.ToUpper();
                                row["tipoAccion"] = reco.tipoDeAccion;

                                reco.idPlanAccion = planDeAccion.idPlanDeAccion;

                                List<EntEmpleado> personalInvolucrado = busPlanDeAccion.obtenerPersonalInvolucrado(reco);

                                if (personalInvolucrado != null && personalInvolucrado.Count > 0)
                                {
                                    foreach (EntEmpleado personal in personalInvolucrado)
                                    {
                                        row["personalInvolucrado"] += personal.NombreCompleto + Environment.NewLine;
                                    }

                                    table.Rows.Add(row);
                                }
                            }

                            //Se adicionan los datos de las recomendaciones.
                            ws.Cells["A6"].LoadFromDataTable(table, false);

                            //Se identifican los riegos por color.
                            foreach (var cell in ws.Cells["F6:F"])
                            {
                                string color = coloresRiesgo.First(item => item.Key.Equals(cell.Value.ToString(), StringComparison.OrdinalIgnoreCase)).Value;

                                //Color de los bordes.
                                cell.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cell.Style.Border.Top.Color.SetColor(ColorTranslator.FromHtml("#d3d3d3"));
                                cell.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cell.Style.Border.Right.Color.SetColor(ColorTranslator.FromHtml("#d3d3d3"));
                                cell.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cell.Style.Border.Bottom.Color.SetColor(ColorTranslator.FromHtml("#d3d3d3"));
                                cell.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cell.Style.Border.Left.Color.SetColor(ColorTranslator.FromHtml("#d3d3d3"));

                                //Color de fondo por riesgo.
                                cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                cell.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml(color));

                                //Color de texto por riesgo.
                                if (cell.Value.ToString().Equals(CONST_POSITIVO, StringComparison.OrdinalIgnoreCase) || 
                                    cell.Value.ToString().Equals(CONST_MUY_ALTO, StringComparison.OrdinalIgnoreCase))
                                {
                                    cell.Style.Font.Color.SetColor(Color.White);
                                }
                            }

                            //Expotar Excel.
                            Response.Clear();
                            Response.BinaryWrite(pkg.GetAsByteArray());
                            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            Response.AddHeader("content-disposition", string.Format("attachment;filename=\"{0} {1}.xlsx\"", "Plan De Acción", DateTime.Now.ToString("ddMMyyHHmm")));

                            Response.Flush();
                        }
                    }
                }
            }
            else
            {
                Response.Clear();
                Response.Write("<script>window.close();</script>");
                Response.Flush();
            }

            //Evita que se envie cualquier otro contenido.
            Response.SuppressContent = true;

            //Dirige el hilo para terminar, evitando el procesamiento adicional.
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }

        /// <summary>
        /// Ajusta la imagen empresarial de acuerdo al tamaño de las filas y columnas definidas.
        /// </summary>
        /// <param name="picEmpresa"></param>
        /// <param name="imgEmpresa"></param>
        /// <param name="ws"></param>
        private void customizarImagenEmpresarial(ExcelPicture picEmpresa,
            System.Drawing.Image imgEmpresa, ExcelWorksheet ws)
        {

            string[] columnas = new string[] { "A1", "B1" };
            int alturaCeldas = obtenerAlturaDeCeldas(ws);

            int anchoCeldas = obtenerAnchuraDeCeldas(ws, columnas);
            int index = (anchoCeldas - alturaCeldas) / 2;
            int startIndex = 0;

            if (imgEmpresa.Width == imgEmpresa.Height)
            {
                anchoCeldas = obtenerAnchuraDeCeldas(ws, columnas);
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
                columnas = new string[] { "B1" };
                anchoCeldas = obtenerAnchuraDeCeldas(ws, columnas);
                picEmpresa.SetSize(anchoCeldas, alturaCeldas);
                picEmpresa.SetPosition(0, 0, 0, 40);
            }
        }

        /// <summary>
        /// Obtiene el texto para el alcance del plande acción.
        /// </summary>
        /// <param name="alcance"></param>
        /// <returns></returns>
        private string obtenerTextoAlcance(int alcance) {
            string textoAlcance = "";
            switch (alcance) {
                case 1:
                    textoAlcance = "ATS";
                    break;
                case 2:
                    textoAlcance = "FRP";
                    break;
                case 3:
                    textoAlcance = "FRP/EO ";
                    break;
                case 4:
                    textoAlcance = "Integral";
                    break;
                default:
                    textoAlcance = "";
                    break;
            }

            return textoAlcance;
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
        /// <summary>
        /// Se obtine la anchura de la celda en pixeles.
        /// Se realiza una conversión de DPI a PX
        /// </summary>
        /// <see cref="https://docs.microsoft.com/en-us/office/troubleshoot/excel/determine-column-widths"/>
        /// <param name="cell"></param>
        /// <returns></returns>
        private int obtenerAnchoDeCeldaEnPixeles(ExcelRange cell)
        {
            double columnWidth = cell.Worksheet.Column(cell.Start.Column).Width;
            Font font = new Font(cell.Style.Font.Name, cell.Style.Font.Size, FontStyle.Regular);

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
        /// Se obtiene la altura total del conjunto de celdas verticales que 
        /// contienen la imagen empresarial. Para saber la altural del ontenedor.
        /// </summary>
        /// <param name="ws"></param>
        /// <returns></returns>
        private int obtenerAlturaDeCeldas(ExcelWorksheet ws)
        {
            string[] filas = new string[] { "B1", "B2", "B3" };
            int altura = 0;
            foreach (string fila in filas)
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

        /// <summary>
        /// Metodo que obtiene un parametro con base a la clave y lo convierte en entero.
        /// </summary>
        /// <param name="clave">Clave que identifica al parametro.</param>
        /// <returns></returns>
        private int obtenerParametroEntero(string clave)
        {
            int valor = 0;
            string parametro = Request.QueryString[clave];

            if (string.IsNullOrEmpty(parametro))
            {
                parametro = "0";
            }

            try
            {
                valor = Convert.ToInt16(parametro);
            }
            catch (NotFiniteNumberException e)
            {
                log.Error(this, e);
                throw new ApplicationException(e.Message);
            }

            return valor;
        }
    }
}