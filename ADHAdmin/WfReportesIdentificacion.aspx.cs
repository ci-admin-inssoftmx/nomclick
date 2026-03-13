using ADHAdmin.Servicios;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ADHAdmin
{
    public partial class WfReportesIdentificacion : System.Web.UI.Page
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de ServiceNom035.
        /// </summary>
        private ServiceNom035 serviceNom035 = new ServiceNom035();

        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de ServiceIdentificacion.
        /// </summary>
        private ServiceIdentificacion serviceIdentificacion = new ServiceIdentificacion();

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
            SEGUIMIENTO = 1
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
                    case TipoReporte.SEGUIMIENTO:
                        switch (formato)
                        {
                            case FormatoReporte.EXCEL:
                                excelSeguimiento();
                                break;
                            case FormatoReporte.PDF:
                                break;
                        }
                        break;
                }
            }
        }

        /// <summary>
        /// Genera y descarga el reporte de seguimiento con base a los filtros seleccionados.
        /// </summary>
        private void excelSeguimiento()
        {
            int idEmpresa = obtenerParametroEntero("idEmpresa");
            int idCentroDeTrabajo = obtenerParametroEntero("idCentroDeTrabajo");
            int idGuia = 0;
            

            EntEvaluacion evaluacion = serviceNom035.obtenerEvaluacionEnCurso(idEmpresa, idCentroDeTrabajo);
            List<EntDiagnostico> seguimientos = serviceIdentificacion.obtenerEmpleadosSeguimiento(idEmpresa, idCentroDeTrabajo, idGuia);

            if (evaluacion != null && evaluacion.idEvaluacion > 0 
                && evaluacion.guiasRef != null && evaluacion.guiasRef.Count > 0
                && seguimientos != null && seguimientos.Count > 0)
            {
                Response.ClearContent();
                Response.AddHeader("content-disposition", string.Format("attachment;filename={0}_{1}.xls",
                    obtenerNombreReporte(), DateTime.Now.ToString("ddMMyy_HHmmss")));
                Response.AddHeader("Content-Type", "application/vnd.ms-excel");

                using (StringWriter sw = new StringWriter())
                {
                    using (HtmlTextWriter htw = new HtmlTextWriter(sw))
                    {
                        GridView grid = new GridView();
                        grid.AutoGenerateColumns = false;

                        BoundField empresa = new BoundField();
                        empresa.DataField = "empleado.Empresa.descEmpresa";
                        empresa.HeaderText = "Empresa";
                        empresa.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(empresa);

                        BoundField subEmpresa = new BoundField();
                        subEmpresa.DataField = "empleado.Empresa.DescSubEmpresa";
                        subEmpresa.HeaderText = "Sub-empresa";
                        subEmpresa.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(subEmpresa);

                        BoundField centroTrabajo = new BoundField();
                        centroTrabajo.DataField = "empleado.entCentroDeTrabajoList[0].nombre";
                        centroTrabajo.HeaderText = "Centro de trabajo";
                        centroTrabajo.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(centroTrabajo);

                        BoundField noTrabajador = new BoundField();
                        noTrabajador.DataField = "empleado.NoColaborador";
                        noTrabajador.HeaderText = "No. del trabajador";
                        noTrabajador.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(noTrabajador);

                        if (mostrarnombreTrabajador()) {
                            BoundField nombreTrabajador = new BoundField();
                            nombreTrabajador.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                            nombreTrabajador.DataField = "empleado.NombreCompleto";
                            nombreTrabajador.HeaderText = "Nombre del trabajador";
                            grid.Columns.Add(nombreTrabajador);
                        }
                        
                        BoundField ats = new BoundField();
                        ats.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        ats.DataField = "resultadoATS";
                        ats.HeaderText = evaluacion.guiasRef[0].desc;
                        grid.Columns.Add(ats);

                        BoundField evidenciaATS = new BoundField();
                        evidenciaATS.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        evidenciaATS.DataField = "evidenciaATS";
                        evidenciaATS.HeaderText = "Con evidencia ATS";
                        grid.Columns.Add(evidenciaATS);

                        if (evaluacion.guiasRef.Count > 1)
                        {
                            BoundField frp = new BoundField();
                            frp.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                            frp.DataField = "resultadoFRP";
                            frp.HeaderText = evaluacion.guiasRef[1].desc;
                            grid.Columns.Add(frp);

                            BoundField evidenciaFRP = new BoundField();
                            evidenciaFRP.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                            evidenciaFRP.DataField = "evidenciaFRP";
                            evidenciaFRP.HeaderText = "Con evidencia FRP(Guía "+ evaluacion.guiasRef[1].idGuia+")";
                            grid.Columns.Add(evidenciaFRP);

                        }


                        BoundField genero = new BoundField();
                        genero.DataField = "empleado.DescGenero";
                        genero.HeaderText = "Genero";
                        genero.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(genero);

                        BoundField fechaNacimiento = new BoundField();
                        fechaNacimiento.DataField = "empleado.fechaNacimiento";
                        fechaNacimiento.HeaderText = "Fecha de nacimiento";
                        fechaNacimiento.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(fechaNacimiento);

                        BoundField estadoCivil = new BoundField();
                        estadoCivil.DataField = "empleado.EstadoCivil.DescCatEstadoCivil";
                        estadoCivil.HeaderText = "Estado civil";
                        estadoCivil.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(estadoCivil);

                        BoundField nivelEstudios = new BoundField();
                        nivelEstudios.DataField = "empleado.Escolaridad.DescCatEscolaridad";
                        nivelEstudios.HeaderText = "Nivel de estudios";
                        nivelEstudios.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(nivelEstudios);


                        
                        BoundField segmento = new BoundField();
                        segmento.DataField = "empleado.descNivelSegmento";
                        segmento.HeaderText = "Segmento";
                        segmento.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(segmento);

                        BoundField puesto = new BoundField();
                        puesto.DataField = "empleado.descNivelPuesto";
                        puesto.HeaderText = "Puesto";
                        puesto.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(puesto);

                        BoundField area = new BoundField();
                        area.DataField = "empleado.descNivelArea";
                        area.HeaderText = "Área";
                        area.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(area);

                        BoundField tipoPuesto = new BoundField();
                        tipoPuesto.DataField = "empleado.descTipoPuestoNom";
                        tipoPuesto.HeaderText = "Tipo de puesto";
                        tipoPuesto.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(tipoPuesto);

                        BoundField tipoContratacion = new BoundField();
                        tipoContratacion.DataField = "empleado.descTipoContratacionNom";
                        tipoContratacion.HeaderText = "Tipo de contratación";
                        tipoContratacion.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(tipoContratacion);

                        BoundField tipoPersonal = new BoundField();
                        tipoPersonal.DataField = "empleado.descTipoPersonalNom";
                        tipoPersonal.HeaderText = "Tipo de personal";
                        tipoPersonal.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(tipoPersonal);

                        BoundField tipoPuestoActual = new BoundField();
                        tipoPuestoActual.DataField = "empleado.tiempoPuestoActualNom";
                        tipoPuestoActual.HeaderText = "Tiempo en el puesto actual";
                        tipoPuestoActual.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(tipoPuestoActual);

                        BoundField tipoExperienciaLaboral = new BoundField();
                        tipoExperienciaLaboral.DataField = "empleado.experienciaLboralNom ";
                        tipoExperienciaLaboral.HeaderText = "Tiempo de experiencia laboral";
                        tipoExperienciaLaboral.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(tipoExperienciaLaboral);

                        BoundField tipoJornadaTrabajo = new BoundField();
                        tipoJornadaTrabajo.DataField = "empleado.tipoJornadaTrabajoNom";
                        tipoJornadaTrabajo.HeaderText = "Tipo de jornada de trabajo";
                        tipoJornadaTrabajo.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(tipoJornadaTrabajo);

                        BoundField rotacionTurnos = new BoundField();
                        rotacionTurnos.DataField = "empleado.rotacionTurnoNom";
                        rotacionTurnos.HeaderText = "Realiza rotación de turnos";
                        rotacionTurnos.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(rotacionTurnos);

                        BoundField fechaAltaEmpresa = new BoundField();
                        fechaAltaEmpresa.DataField = "empleado.FechaAltaEmpresa";
                        fechaAltaEmpresa.HeaderText = "Fecha alta empresa";
                        fechaAltaEmpresa.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(fechaAltaEmpresa);

                        BoundField tipoTrabajador = new BoundField();
                        tipoTrabajador.DataField = "empleado.descTipoTrabajador";
                        tipoTrabajador.HeaderText = "Tipo de trabajador";
                        tipoTrabajador.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(tipoTrabajador);

                        BoundField lugarNacimiento = new BoundField();
                        lugarNacimiento.DataField = "empleado.LugarNacimiento";
                        lugarNacimiento.HeaderText = "Lugar de nacimiento";
                        lugarNacimiento.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(lugarNacimiento);

                        BoundField nacionalidad = new BoundField();
                        nacionalidad.DataField = "empleado.Nacionalidades.DescCatNacionalidad";
                        nacionalidad.HeaderText = "Nacionalidad";
                        nacionalidad.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(nacionalidad);

                        BoundField estatusAdjuntaEvidencia = new BoundField();
                        estatusAdjuntaEvidencia.DataField = "empleado.descEstatus";
                        estatusAdjuntaEvidencia.HeaderText = "Estatus";
                        estatusAdjuntaEvidencia.HeaderStyle.BackColor = System.Drawing.Color.Yellow;
                        grid.Columns.Add(estatusAdjuntaEvidencia);


                        grid.DataSource = seguimientos;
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
            }
            catch (NotFiniteNumberException e)
            {
                log.Error(this, e);
                throw new ApplicationException(e.Message);
            }

            return valor;
        }

        private string obtenerParametroString(string clave) {
            return Request.QueryString[clave] != null ? Convert.ToString(Request.QueryString[clave]):"";
        }


        private bool mostrarnombreTrabajador() {
            int mostrarTrabajadores = 1;
            try {
                string modulo = obtenerParametroString("modulo");
                if ("analisis".Equals(modulo))
                {
                    mostrarTrabajadores = Convert.ToInt16(ConfigurationManager.AppSettings["mostrarNombreTrabajadores"].ToString());
                }

            }
            catch (Exception ex) {
                log.Error("Problemas al parser el parametro"+ex);
            }
            return mostrarTrabajadores == 1;
        }


        private string obtenerNombreReporte() {
            string nombre = "Seguimiento";
            try
            {
                string modulo = obtenerParametroString("modulo");
                if ("analisis".Equals(modulo))
                {
                    nombre = "Diagnóstico";
                }
            }
            catch (Exception ex)
            {
                log.Error("Problemas para extraer el nombre del reporte" + ex);
            }
            return nombre;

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