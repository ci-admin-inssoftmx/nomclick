using ADHAdmin.Servicios;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ADHAdmin
{
    public partial class WfReportesAnalisis : Page
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de ServiceNom035.
        /// </summary>
        private ServiceNom035 serviceNom035 = new ServiceNom035();

        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de ServiceAnalisis.
        /// </summary>
        private ServiceAnalisis serviceAnalisis = new ServiceAnalisis();

        /// <summary>
        /// Formatos de reportes.
        /// </summary>
        private enum FormatoReporte
        {
            EXCEL = 1,
            PDF = 2
        }

        /// <summary>
        /// Tipo de reportes.
        /// </summary>
        private enum TipoReporte
        {
            DIAGNOSTICO = 1
        }

        /// <summary>
        /// Cargador de la pagina
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            int tipoReporte = obtenerParametroEntero("tipoReporte");
            int fromatoReporte = obtenerParametroEntero("formatoReporte");

            if (tipoReporte > 0 && fromatoReporte > 0)
            {
                TipoReporte tipo = obtenerEnum<TipoReporte>(tipoReporte);
                FormatoReporte formato = obtenerEnum<FormatoReporte>(fromatoReporte);

                switch (tipo)
                {
                    case TipoReporte.DIAGNOSTICO:
                        switch (formato)
                        {
                            case FormatoReporte.EXCEL:
                                excelDiagnostico();
                                break;
                            case FormatoReporte.PDF:
                                break;
                        }
                        break;
                }
            }
        }

        /// <summary>
        /// Genera y descarga el reporte de diagnostico con base a los filtros seleccionados.
        /// </summary>
        private void excelDiagnostico()
        {
            int idEmpresa = obtenerParametroEntero("idEmpresa");
            int idCentroDeTrabajo = obtenerParametroEntero("idCentroDeTrabajo");
            int valor = obtenerParametroEntero("valor");
            int clasificacion = obtenerParametroEntero("clasificacion");

            EntEvaluacion evaluacion = serviceNom035.obtenerEvaluacionEnCurso(idEmpresa, idCentroDeTrabajo);
            List<EntDiagnostico> diagnosticos = serviceAnalisis.obtenerEmpleadosDiagnostico(idEmpresa, idCentroDeTrabajo, valor, clasificacion);

            if (evaluacion != null && evaluacion.idEvaluacion > 0 
                && evaluacion.guiasRef != null && evaluacion.guiasRef.Count > 0 
                && diagnosticos != null && diagnosticos.Count > 0)
            {
                Response.ClearContent();
                Response.AddHeader("content-disposition", string.Format("attachment;filename={0}_{1}.xls", 
                    "Diagnóstico", DateTime.Now.ToString("ddMMyy_HHmmss")));
                Response.AddHeader("Content-Type", "application/vnd.ms-excel");

                using (StringWriter sw = new StringWriter())
                {
                    using (HtmlTextWriter htw = new HtmlTextWriter(sw))
                    {
                        GridView grid = new GridView();
                        grid.AutoGenerateColumns = false;

                        BoundField noTrabajador = new BoundField();
                        noTrabajador.DataField = "empleado.NoColaborador";
                        noTrabajador.HeaderText = "No. del trabajador";
                        noTrabajador.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(noTrabajador);

                        BoundField nombreTrabajador = new BoundField();
                        nombreTrabajador.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        nombreTrabajador.DataField = "empleado.NombreCompleto";
                        nombreTrabajador.HeaderText = "Nombre del trabajador";
                        grid.Columns.Add(nombreTrabajador);

                        BoundField ats = new BoundField();
                        ats.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        ats.DataField = "resultadoATS";
                        ats.HeaderText = evaluacion.guiasRef[0].desc;
                        grid.Columns.Add(ats);

                        if (evaluacion.guiasRef.Count > 1)
                        {
                            BoundField frp = new BoundField();
                            frp.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                            frp.DataField = "resultadoFRP";
                            frp.HeaderText = evaluacion.guiasRef[1].desc;
                            grid.Columns.Add(frp);
                        }

                        BoundField diagnostico = new BoundField();
                        diagnostico.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        diagnostico.DataField = "diagnostico";
                        diagnostico.HeaderText = "Diagnóstico";
                        grid.Columns.Add(diagnostico);

                        grid.DataSource = diagnosticos;
                        grid.DataBind();
                        grid.RenderControl(htw);

                        Response.Write(sw);
                    }
                }
            } else
            {
                Response.Clear();
                Response.Write("<script>window.close();</script>");
                Response.Flush();
            }

            Response.End();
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
            } catch (NotFiniteNumberException e)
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