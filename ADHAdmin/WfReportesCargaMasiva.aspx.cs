using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using OfficeOpenXml;
using System.Web;
using System.Drawing;

namespace ADHAdmin
{
    public partial class WfReportesCargaMasiva : Page
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private const string CONST_CP = "CP";

        /// <summary>
        /// Tipo de reportes.
        /// </summary>
        private enum TipoReporte
        {
            ERRORES = 1,
            USUARIOS_ACCESO = 2
        }

        /// <summary>
        /// Cargador de la pagina
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            int tipoReporte = obtenerParametroEntero("tipoReporte");

            if (tipoReporte > 0)
            {
                TipoReporte tipo = obtenerEnum<TipoReporte>(tipoReporte);

                switch (tipo)
                {
                    case TipoReporte.ERRORES:
                        excelErrores();
                        break;
                    case TipoReporte.USUARIOS_ACCESO:
                        excelUsuariosAcceso();
                        break;
                }
            }
        }

        private void excelUsuariosAcceso()
        {
            if (Session["usuariosAccesoCargaMasiva"] != null)
            {
                List<EntAccesoUsuarios> usuariosAcceso = Session["usuariosAccesoCargaMasiva"] as List<EntAccesoUsuarios>;

                Response.ClearContent();
                Response.AddHeader("content-disposition", string.Format("attachment;filename=\"{0} {1}.xls\"",
                    "Usuarios de acceso", DateTime.Now.ToString("ddMMyyHHmm")));
                Response.AddHeader("Content-Type", "application/vnd.ms-excel");

                using (StringWriter sw = new StringWriter())
                {
                    using (HtmlTextWriter htw = new HtmlTextWriter(sw))
                    {
                        GridView grid = new GridView();
                        grid.AutoGenerateColumns = false;
                        grid.HeaderStyle.BackColor = System.Drawing.Color.Yellow;

                        BoundField noTrabajador = new BoundField();
                        noTrabajador.DataField = "empleado.NoColaborador";
                        noTrabajador.HeaderText = "No. del trabajador";
                        grid.Columns.Add(noTrabajador);

                        BoundField usuario = new BoundField();
                        usuario.DataField = "Usuario";
                        usuario.HeaderText = "Usuario Creado";
                        grid.Columns.Add(usuario);

                        BoundField clave = new BoundField();
                        clave.DataField = "Contrasenia";
                        clave.HeaderText = "Clave Creada";
                        grid.Columns.Add(clave);

                        grid.DataSource = usuariosAcceso;
                        grid.DataBind();
                        grid.RenderControl(htw);

                        Response.Write(sw);
                    }
                }
            }
            else
            {
                Response.Clear();
                Response.Write("<script>window.close();</script>");
                Response.Flush();
            }

            Response.End();
        }

        private void excelErrores()
        {
            if (Session["registrosIncorrectosCargaMasivaA"] != null)
            {
                using (ExcelPackage pkg = new ExcelPackage())
                {
                    using (ExcelWorksheet ws = pkg.Workbook.Worksheets.Add("Errores"))
                    {
                        DataTable table = Session["registrosIncorrectosCargaMasivaA"] as DataTable;

                        if (table != null && table.Rows.Count > 0)
                        {
                            ws.Cells.LoadFromDataTable(table, true);

                            int columnsNum = table.Columns.Count;
                            int rowsNum = table.Rows.Count;
                            double minWidth = 20.00;
                            double maxWidth = 70.00;

                            //Estilos de los encabezados.
                            ws.Row(1).Height = 30;
                            ws.Cells[1, 1, 1, columnsNum].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            ws.Cells[1, 1, 1, columnsNum].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#fb6500"));
                            ws.Cells[1, 1, 1, columnsNum].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            ws.Cells[1, 1, 1, columnsNum].Style.Border.Top.Color.SetColor(ColorTranslator.FromHtml("#d3d3d3"));
                            ws.Cells[1, 1, 1, columnsNum].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            ws.Cells[1, 1, 1, columnsNum].Style.Border.Right.Color.SetColor(ColorTranslator.FromHtml("#d3d3d3"));
                            ws.Cells[1, 1, 1, columnsNum].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            ws.Cells[1, 1, 1, columnsNum].Style.Border.Bottom.Color.SetColor(ColorTranslator.FromHtml("#d3d3d3"));
                            ws.Cells[1, 1, 1, columnsNum].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            ws.Cells[1, 1, 1, columnsNum].Style.Border.Left.Color.SetColor(ColorTranslator.FromHtml("#d3d3d3"));
                            ws.Cells[1, 1, 1, columnsNum].Style.Font.Color.SetColor(Color.White);
                            ws.Cells[1, 1, 1, columnsNum].Style.Font.Bold = true;

                            //Ancho de columas de los encabezados.
                            ws.DefaultColWidth = minWidth;
                            ws.Cells.AutoFitColumns(minWidth, maxWidth);

                            //Configuracion de texto ajustado.
                            ws.Cells.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                            ws.Cells.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                            ws.Cells.Style.WrapText = true;

                            //Aplicar formato a columnas de CP y fechas.
                            int index = 1;
                            foreach (DataColumn column in table.Columns)
                            {
                                if (column.DataType == typeof(DateTime))
                                {
                                    ws.Column(index).Style.Numberformat.Format = "dd/MM/yyyy";
                                }
                                else if (CONST_CP.Equals(column.ColumnName))
                                {
                                    ws.Column(index).Style.Numberformat.Format = "00000";
                                }

                                index++;
                            }

                            //Exportar Excel.
                            Response.Clear();
                            Response.BinaryWrite(pkg.GetAsByteArray());
                            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            Response.AddHeader("content-disposition", string.Format("attachment;filename=\"{0} {1}.xlsx\"",
                                "Registros con Errores", DateTime.Now.ToString("ddMMyyHHmm")));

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

        /// <summary>
        /// Recupera el tipo de enum con base al identificador.
        /// </summary>
        /// <typeparam name="T">Tipo de enum.</typeparam>
        /// <param name="identificador">Identificador referente al enum.</param>
        /// <returns>Enum.</returns>
        private T obtenerEnum<T>(int identificador)
        {
            return (T)Enum.Parse(typeof(T), Convert.ToString(identificador));
        }
    }
}