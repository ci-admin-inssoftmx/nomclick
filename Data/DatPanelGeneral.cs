using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using com.inssoftmx.Entity;

namespace com.inssoftmx.Data
{
    public class DatPanelGeneral
    {
        /// <summary>
        /// Tipos constantes.
        /// </summary>
        private enum TipoConstante
        {
            CONTROL = 1,
            PREVENCION = 2,
            NO_CUMPLIDO = 0,
            CUMPLIDO = 1
        }

        /// <summary>
        /// Variable de log.
        /// </summary>
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private static readonly string QRY_TOTAL_TRABAJADORES = @"SELECT COUNT(DISTINCT trabajador.IdEmpleado) AS totalTrabajadores
            FROM tb_AccesoUsuariosColaborador trabajador
			INNER JOIN tb_Empleados empleado ON empleado.IdEmpleado = trabajador.IdEmpleado AND empleado.Estatus = 1
			INNER JOIN tb_Empresas empresa ON empleado.idEmpresa = empresa.idEmpresa AND empresa.estatus = 1
			INNER JOIN tb_EmpleadoCentroDeTrabajo emct ON empleado.IdEmpleado = emct.idEmpleado AND emct.clave ='1'
			INNER JOIN tb_CentroDeTrabajo ct ON emct.idCentroDeTrabajo = ct.idCentroDeTrabajo AND ct.estatus = 1
            WHERE empleado.Estatus = 1 
            AND empleado.IdEmpresa = @idEmpresa
            {0}
            AND ct.idCentroDeTrabajo = @idCentroDeTrabajo";

        private static readonly string QRY_TOTAL_IDENTIFICACION = @"SELECT COUNT(DISTINCT trabajador.IdEmpleado) AS avanceTrabajadores
            FROM tb_AccesoUsuariosColaborador trabajador
			INNER JOIN tb_Empleados empleado ON empleado.IdEmpleado = trabajador.IdEmpleado AND empleado.Estatus = 1
			INNER JOIN tb_Empresas empresa ON empleado.idEmpresa = empresa.idEmpresa AND empresa.estatus = 1
			INNER JOIN tb_EmpleadoCentroDeTrabajo emct ON empleado.IdEmpleado = emct.idEmpleado AND emct.clave = '1'
			INNER JOIN tb_CentroDeTrabajo ct ON emct.idCentroDeTrabajo = ct.idCentroDeTrabajo AND ct.estatus = 1
			INNER JOIN tb_EnvioCuestionarios envio ON empleado.IdEmpleado = envio.idEmpleado
            WHERE {0}
            AND empleado.IdEmpresa = @idEmpresa
            {1}
            AND ct.idCentroDeTrabajo = @idCentroDeTrabajo
            AND envio.idEvaluacion = @idEvaluacion";

        private static readonly string QRY_TOTAL_IDENTIFICACION_RANDOM = @"SELECT COUNT(DISTINCT avanceConteo.IdEmpleado) AS avanceTrabajadores
            FROM (SELECT TOP {0} trabajador.IdEmpleado, envio.idEnvio, 
            envio.idEvaluacion, empleado.Estatus, envio.fechaResolucion
            FROM tb_AccesoUsuariosColaborador trabajador
			INNER JOIN tb_Empleados empleado ON empleado.IdEmpleado = trabajador.IdEmpleado AND empleado.Estatus = 1
			INNER JOIN tb_Empresas empresa ON empleado.idEmpresa = empresa.idEmpresa AND empresa.estatus = 1
			INNER JOIN tb_EmpleadoCentroDeTrabajo emct ON empleado.IdEmpleado = emct.idEmpleado AND emct.clave='1'
			INNER JOIN tb_CentroDeTrabajo ct ON emct.idCentroDeTrabajo = ct.idCentroDeTrabajo AND ct.estatus = 1
			INNER JOIN tb_EnvioCuestionarios envio ON empleado.IdEmpleado = envio.idEmpleado
            WHERE {1}
            AND empleado.IdEmpresa = @idEmpresa
            AND empleado.IdGenero = @idGenero
            AND ct.idCentroDeTrabajo = @idCentroDeTrabajo
            AND envio.idEvaluacion = @idEvaluacion
            ORDER BY envio.fechaResolucion ASC) avanceConteo";

        private static readonly string QRY_TOTAL_ANALISIS = @"SELECT COUNT(DISTINCT trabajador.idEmpleado) AS avanceTrabajadores
            FROM (SELECT envio.idEvaluacion,
            empleado.idEmpleado, 
            empleado.idEmpresa, 
            empleado.noColaborador,
            empleado.idGenero,
            CASE 
            WHEN valResATS.clave IS NULL AND calFRP.clave IS NOT NULL THEN -1
            WHEN valResATS.clave IS NULL AND calFRP.clave IS NULL THEN 2
            WHEN valResATS.clave = 2 AND calFRP.clave IS NULL THEN 2
            WHEN valResATS.clave = 2 AND calFRP.clave = 1 THEN 2
            WHEN valResATS.clave = 2 AND calFRP.clave = 2 THEN 2
            WHEN valResATS.clave = 2 AND calFRP.clave = 3 THEN 2
            WHEN valResATS.clave = 2 AND calFRP.clave = 4 THEN 1
            WHEN valResATS.clave = 2 AND calFRP.clave = 5 THEN 1
            WHEN valResATS.clave = 1 AND calFRP.clave IS NULL THEN 1
            WHEN valResATS.clave = 1 AND calFRP.clave IS NOT NULL THEN 1
            END AS diagnostico
            FROM tb_AccesoUsuariosColaborador trabajador
			INNER JOIN tb_Empleados empleado ON empleado.IdEmpleado = trabajador.IdEmpleado AND empleado.Estatus = 1
			INNER JOIN tb_Empresas empresa ON empleado.idEmpresa = empresa.idEmpresa AND empresa.estatus = 1
			INNER JOIN tb_EmpleadoCentroDeTrabajo emct ON empleado.IdEmpleado = emct.idEmpleado AND emct.clave='1'
			INNER JOIN tb_CentroDeTrabajo ct ON emct.idCentroDeTrabajo = ct.idCentroDeTrabajo AND ct.estatus = 1
			INNER JOIN tb_EnvioCuestionarios envio ON empleado.IdEmpleado = envio.idEmpleado
            INNER JOIN tb_Evaluaciones eva ON envio.idEvaluacion = eva.idEvaluacion AND eva.idCentroDeTrabajo = ct.idCentroDeTrabajo
            LEFT JOIN tb_ResultadoGuia resGuia ON envio.idEnvio = resGuia.idEnvio
            LEFT JOIN tb_CatValores valResATS ON resGuia.idGrupo = valResATS.idGrupo AND resGuia.clave = valResATS.clave
            LEFT JOIN (SELECT calificacion.idEnvio, valResFRP.clave, valResFRP.valor FROM tb_Calificacion calificacion
            INNER JOIN tb_RangosGeneral rangoGeneral ON calificacion.idRangosGenerales = rangoGeneral.idRangoGeneral AND rangoGeneral.clave = 3
            INNER JOIN tb_CatValores valRanGen ON rangoGeneral.idGrupo = valRanGen.idGrupo AND rangoGeneral.clave = valRanGen.clave
            INNER JOIN tb_RangoNivel rangoNivel ON rangoGeneral.idRangoNivel = rangoNivel.idRangoNivel
            INNER JOIN tb_CatValores valResFRP ON rangoNivel.idGrupo = valResFRP.idGrupo AND rangoNivel.clave = valResFRP.clave) calFRP ON envio.idEnvio = calFRP.idEnvio) trabajador
            WHERE trabajador.idEvaluacion = @idEvaluacion 
            AND trabajador.diagnostico > -1 
            AND trabajador.diagnostico = @tipo
            AND trabajador.IdGenero = @idGenero";

        private static readonly string QRY_TOTAL_ANALISIS_RANDOM = @"SELECT COUNT(DISTINCT avanceConteo.idEmpleado) AS avanceTrabajadores FROM (
            SELECT TOP {0} trabajador.*
            FROM (SELECT envio.idEvaluacion,
            empleado.idEmpleado, 
            empleado.idEmpresa, 
            empleado.noColaborador,
            empleado.idGenero,
            envio.fechaResolucion,
            CASE 
            WHEN valResATS.clave IS NULL AND calFRP.clave IS NOT NULL THEN -1
            WHEN valResATS.clave IS NULL AND calFRP.clave IS NULL THEN 2
            WHEN valResATS.clave = 2 AND calFRP.clave IS NULL THEN 2
            WHEN valResATS.clave = 2 AND calFRP.clave = 1 THEN 2
            WHEN valResATS.clave = 2 AND calFRP.clave = 2 THEN 2
            WHEN valResATS.clave = 2 AND calFRP.clave = 3 THEN 2
            WHEN valResATS.clave = 2 AND calFRP.clave = 4 THEN 1
            WHEN valResATS.clave = 2 AND calFRP.clave = 5 THEN 1
            WHEN valResATS.clave = 1 AND calFRP.clave IS NULL THEN 1
            WHEN valResATS.clave = 1 AND calFRP.clave IS NOT NULL THEN 1
            END AS diagnostico
            FROM tb_AccesoUsuariosColaborador trabajador
			INNER JOIN tb_Empleados empleado ON empleado.IdEmpleado = trabajador.IdEmpleado AND empleado.Estatus = 1
			INNER JOIN tb_Empresas empresa ON empleado.idEmpresa = empresa.idEmpresa AND empresa.estatus = 1
			INNER JOIN tb_EmpleadoCentroDeTrabajo emct ON empleado.IdEmpleado = emct.idEmpleado AND emct.clave='1'
			INNER JOIN tb_CentroDeTrabajo ct ON emct.idCentroDeTrabajo = ct.idCentroDeTrabajo AND ct.estatus = 1
			INNER JOIN tb_EnvioCuestionarios envio ON empleado.IdEmpleado = envio.idEmpleado
            INNER JOIN tb_Evaluaciones eva ON envio.idEvaluacion = eva.idEvaluacion AND eva.idCentroDeTrabajo = ct.idCentroDeTrabajo
            LEFT JOIN tb_ResultadoGuia resGuia ON envio.idEnvio = resGuia.idEnvio
            LEFT JOIN tb_CatValores valResATS ON resGuia.idGrupo = valResATS.idGrupo AND resGuia.clave = valResATS.clave
            LEFT JOIN (SELECT calificacion.idEnvio, valResFRP.clave, valResFRP.valor FROM tb_Calificacion calificacion
            INNER JOIN tb_RangosGeneral rangoGeneral ON calificacion.idRangosGenerales = rangoGeneral.idRangoGeneral AND rangoGeneral.clave = 3
            INNER JOIN tb_CatValores valRanGen ON rangoGeneral.idGrupo = valRanGen.idGrupo AND rangoGeneral.clave = valRanGen.clave
            INNER JOIN tb_RangoNivel rangoNivel ON rangoGeneral.idRangoNivel = rangoNivel.idRangoNivel
            INNER JOIN tb_CatValores valResFRP ON rangoNivel.idGrupo = valResFRP.idGrupo AND rangoNivel.clave = valResFRP.clave) calFRP ON envio.idEnvio = calFRP.idEnvio) trabajador
            WHERE trabajador.idEvaluacion = @idEvaluacion 
            AND trabajador.diagnostico > -1 
            AND trabajador.IdGenero = @idGenero
            ORDER BY trabajador.fechaResolucion ASC) avanceConteo
            WHERE avanceConteo.diagnostico = @tipo";

        private static readonly string QRY_TOTAL_PREVENCION_PROMOVER = @"SELECT COUNT(DISTINCT trabajador.IdEmpleado) AS avanceTrabajadores
            FROM tb_AccesoUsuariosColaborador trabajador
			INNER JOIN tb_Empleados empleado ON empleado.IdEmpleado = trabajador.IdEmpleado AND empleado.Estatus = 1
			INNER JOIN tb_Empresas empresa ON empleado.idEmpresa = empresa.idEmpresa AND empresa.estatus = 1
			INNER JOIN tb_EmpleadoCentroDeTrabajo emct ON empleado.IdEmpleado = emct.idEmpleado AND emct.clave ='1'
			INNER JOIN tb_CentroDeTrabajo ct ON emct.idCentroDeTrabajo = ct.idCentroDeTrabajo AND ct.estatus = 1
            WHERE (EXISTS (SELECT indTrabajador.idEmpleado FROM tb_EventoTrabajador indTrabajador
            INNER JOIN tb_Evento indEvento ON indTrabajador.idEvento = indEvento.idEvento 
            AND empleado.IdEmpresa = indEvento.idEmpresa AND ct.idCentroDeTrabajo = indEvento.idCentroDeTrabajo 
            WHERE empleado.IdEmpleado = indTrabajador.idEmpleado
            {0}
            AND indEvento.estatus = 1) OR
            EXISTS (SELECT gruTrabajador.idEmpleado FROM tb_GrupoTrabajador gruTrabajador
            INNER JOIN tb_Evento gruEvento ON gruTrabajador.idGrupoEvento = gruEvento.idEvento 
            AND empleado.IdEmpresa = gruEvento.idEmpresa AND ct.idCentroDeTrabajo = gruEvento.idCentroDeTrabajo 
            WHERE empleado.IdEmpleado = gruTrabajador.idEmpleado
            {1}
            AND gruEvento.estatus = 1))
            AND empleado.Estatus = 1
            AND empleado.IdEmpresa = @idEmpresa
            {2}
            AND ct.idCentroDeTrabajo = @idCentroDeTrabajo";

        private static readonly string QRY_TOTAL_PREVENCION_PROMOVER_RANDOM = @"SELECT COUNT(DISTINCT avanceConteo.idEmpleado) AS avanceTrabajadores FROM (
            SELECT TOP {0} trabajador.IdEmpleado
            FROM tb_AccesoUsuariosColaborador trabajador
			INNER JOIN tb_Empleados empleado ON empleado.IdEmpleado = trabajador.IdEmpleado AND empleado.Estatus = 1
			INNER JOIN tb_Empresas empresa ON empleado.idEmpresa = empresa.idEmpresa AND empresa.estatus = 1
			INNER JOIN tb_EmpleadoCentroDeTrabajo emct ON empleado.IdEmpleado = emct.idEmpleado AND emct.clave='1'
			INNER JOIN tb_CentroDeTrabajo ct ON emct.idCentroDeTrabajo = ct.idCentroDeTrabajo AND ct.estatus = 1
			INNER JOIN tb_EnvioCuestionarios envio ON empleado.IdEmpleado = envio.idEmpleado
            WHERE (EXISTS (SELECT indTrabajador.idEmpleado FROM tb_EventoTrabajador indTrabajador
            INNER JOIN tb_Evento indEvento ON indTrabajador.idEvento = indEvento.idEvento 
            AND empleado.IdEmpresa = indEvento.idEmpresa AND ct.idCentroDeTrabajo = indEvento.idCentroDeTrabajo 
            WHERE empleado.IdEmpleado = indTrabajador.idEmpleado
            {1}
            AND indEvento.estatus = 1) OR
            EXISTS (SELECT gruTrabajador.idEmpleado FROM tb_GrupoTrabajador gruTrabajador
            INNER JOIN tb_Evento gruEvento ON gruTrabajador.idGrupoEvento = gruEvento.idEvento 
            AND empleado.IdEmpresa = gruEvento.idEmpresa AND ct.idCentroDeTrabajo = gruEvento.idCentroDeTrabajo 
            WHERE empleado.IdEmpleado = gruTrabajador.idEmpleado
            {2}
            AND gruEvento.estatus = 1))
            AND ((SELECT COUNT(archivos.idGuia) FROM tb_ArchivosIdentificacion archivos 
	        INNER JOIN tb_EnvioCuestionarios env ON archivos.idEnvio = env.idEnvio
	        INNER JOIN tb_EvaluacionGuiasReferencia evaluacionGuia ON evaluacionGuia.idEvaluacion = env.idEvaluacion
	        INNER JOIN tb_GuiasReferencia guias ON guias.idGuia = evaluacionGuia.idGuia AND archivos.idGuia = guias.idGuia
	        WHERE env.idEnvio = envio.idEnvio) = (SELECT COUNT(evaGuia.idGuia) FROM tb_EvaluacionGuiasReferencia evaGuia WHERE evaGuia.idEvaluacion = envio.idEvaluacion))
            AND empleado.Estatus = 1
            AND empleado.IdEmpresa = @idEmpresa
            AND empleado.IdGenero = @idGenero
            AND ct.idCentroDeTrabajo = @idCentroDeTrabajo) avanceConteo";

        private static readonly string QRY_PROMEDIO_DOMINIO = @"SELECT ISNULL(CAST(CAST(SUM(calificaciones.calificacion) AS DECIMAL)/CAST(COUNT(calificaciones.idEnvio) AS DECIMAL) AS DECIMAL(15,10)), 0) AS promedioDominio
            FROM (SELECT TOP {0} trabajador.IdEmpleado, envio.idEnvio, calificacion.calificacion
            FROM tb_AccesoUsuariosColaborador trabajador
			INNER JOIN tb_Empleados empleado ON empleado.IdEmpleado = trabajador.IdEmpleado AND empleado.Estatus = 1
			INNER JOIN tb_Empresas empresa ON empleado.idEmpresa = empresa.idEmpresa AND empresa.estatus = 1
			INNER JOIN tb_EmpleadoCentroDeTrabajo emct ON empleado.IdEmpleado = emct.idEmpleado
			INNER JOIN tb_CentroDeTrabajo ct ON emct.idCentroDeTrabajo = ct.idCentroDeTrabajo AND ct.estatus = 1
			INNER JOIN tb_EnvioCuestionarios envio ON empleado.IdEmpleado = envio.idEmpleado
            INNER JOIN tb_Calificacion calificacion ON envio.idEnvio = calificacion.idEnvio
            INNER JOIN tb_RangosGeneralPorDominio ranGenDom ON calificacion.idRangosGenerales = ranGenDom.idRangoGeneral
            INNER JOIN tb_Dominio dominio ON ranGenDom.idDominio = dominio.idDominio AND dominio.idDominio = @idDominio
            WHERE ((SELECT COUNT(archivos.idGuia) FROM tb_ArchivosIdentificacion archivos 
	        INNER JOIN tb_EnvioCuestionarios env ON archivos.idEnvio = env.idEnvio
	        INNER JOIN tb_EvaluacionGuiasReferencia evaluacionGuia ON evaluacionGuia.idEvaluacion = env.idEvaluacion
	        INNER JOIN tb_GuiasReferencia guias ON guias.idGuia = evaluacionGuia.idGuia AND archivos.idGuia = guias.idGuia
	        WHERE env.idEnvio = envio.idEnvio) = (SELECT COUNT(evaGuia.idGuia) FROM tb_EvaluacionGuiasReferencia evaGuia WHERE evaGuia.idEvaluacion = envio.idEvaluacion))
            AND empleado.IdEmpresa = @idEmpresa
            AND ct.idCentroDeTrabajo = @idCentroDeTrabajo
            AND envio.idEvaluacion = @idEvaluacion
            ORDER BY envio.fechaResolucion ASC) calificaciones";

        private static readonly string QRY_NIVEL_RIESGO_DOMINIO = @"SELECT valRanNiv.valor AS nivelRiesgo
            FROM tb_RangosGeneralPorDominio ranGenDom
            INNER JOIN tb_RangosGeneral rangoGeneral ON ranGenDom.idRangoGeneral = rangoGeneral.idRangoGeneral
            INNER JOIN tb_Rangos rango ON rangoGeneral.idRango = rango.idRango
            INNER JOIN tb_RangoNivel rangoNivel ON rangoGeneral.idRangoNivel = rangoNivel.idRangoNivel
            INNER JOIN tb_CatValores valRanNiv ON rangoNivel.idGrupo = valRanNiv.idGrupo AND rangoNivel.clave = valRanNiv.clave
            INNER JOIN tb_GuiasReferencia guias ON rangoGeneral.idGuia = guias.idGuia AND guias.idGuia > 1
            INNER JOIN tb_EvaluacionGuiasReferencia evaluacionGuia ON guias.idGuia = evaluacionGuia.idGuia
            INNER JOIN tb_Evaluaciones evaluacion ON evaluacionGuia.idEvaluacion = evaluacion.idEvaluacion AND evaluacion.idEvaluacion = @idEvaluacion
            WHERE ranGenDom.idDominio = @idDominio
            AND @promedioDominio >=  rango.rangoInicial and  @promedioDominio < rango.rangoFinal";

        private static readonly string QRY_NIVEL_RIESGO_CATEGORIA = @"SELECT valRanNiv.valor AS nivelRiesgo
            FROM tb_RangosGeneralPorCategoria ranGenCat
            INNER JOIN tb_RangosGeneral rangoGeneral ON ranGenCat.idRangoGeneral = rangoGeneral.idRangoGeneral
            INNER JOIN tb_Rangos rango ON rangoGeneral.idRango = rango.idRango
            INNER JOIN tb_RangoNivel rangoNivel ON rangoGeneral.idRangoNivel = rangoNivel.idRangoNivel
            INNER JOIN tb_CatValores valRanNiv ON rangoNivel.idGrupo = valRanNiv.idGrupo AND rangoNivel.clave = valRanNiv.clave
            INNER JOIN tb_GuiasReferencia guias ON rangoGeneral.idGuia = guias.idGuia AND guias.idGuia > 1
            INNER JOIN tb_EvaluacionGuiasReferencia evaluacionGuia ON guias.idGuia = evaluacionGuia.idGuia
            INNER JOIN tb_Evaluaciones evaluacion ON evaluacionGuia.idEvaluacion = evaluacion.idEvaluacion AND evaluacion.idEvaluacion = @idEvaluacion
            WHERE ranGenCat.idCategoria = @idCategoria
            AND @promedioCategoria >=  rango.rangoInicial and  @promedioCategoria < rango.rangoFinal";

        private static readonly string QRY_NIVEL_RIESGO_CALIFICACION_FINAL = @"SELECT valRanNiv.valor AS nivelRiesgo
            FROM tb_RangosGeneral rangoGeneral 
            INNER JOIN tb_CatValores valRanGen ON rangoGeneral.idGrupo = valRanGen.idGrupo AND rangoGeneral.clave = valRanGen.clave AND rangoGeneral.clave = 3
            INNER JOIN tb_Rangos rango ON rangoGeneral.idRango = rango.idRango
            INNER JOIN tb_RangoNivel rangoNivel ON rangoGeneral.idRangoNivel = rangoNivel.idRangoNivel
            INNER JOIN tb_CatValores valRanNiv ON rangoNivel.idGrupo = valRanNiv.idGrupo AND rangoNivel.clave = valRanNiv.clave
            INNER JOIN tb_GuiasReferencia guias ON rangoGeneral.idGuia = guias.idGuia AND guias.idGuia > 1
            INNER JOIN tb_EvaluacionGuiasReferencia evaluacionGuia ON guias.idGuia = evaluacionGuia.idGuia
            INNER JOIN tb_Evaluaciones evaluacion ON evaluacionGuia.idEvaluacion = evaluacion.idEvaluacion AND evaluacion.idEvaluacion = @idEvaluacion
            WHERE @promedioCalFinal >=  rango.rangoInicial and  @promedioCalFinal < rango.rangoFinal";

        private static readonly string QRY_TOTAL_TRABAJADORES_BUZON = @"SELECT COUNT(DISTINCT bq.ticket) AS totalTrabajadores
            FROM tb_AccesoUsuariosColaborador trabajador
			INNER JOIN tb_Empleados empleado ON empleado.IdEmpleado = trabajador.IdEmpleado AND empleado.Estatus = 1
			INNER JOIN tb_Empresas empresa ON empleado.idEmpresa = empresa.idEmpresa AND empresa.estatus = 1
			INNER JOIN tb_EmpleadoCentroDeTrabajo emct ON empleado.IdEmpleado = emct.idEmpleado AND emct.clave='1'
			INNER JOIN tb_CentroDeTrabajo ct ON emct.idCentroDeTrabajo = ct.idCentroDeTrabajo AND ct.estatus = 1
            INNER JOIN tb_BuzonQuejas bq ON empleado.IdEmpleado = bq.idEmpleado 
            WHERE empleado.IdEmpresa = @idEmpresa
            {0}
            AND ct.idCentroDeTrabajo = @idCentroDeTrabajo
            {1}";

        /// <summary>
        /// Medoto que permite recuperar los ciclos de evaluacion con base a la empresa y centro de trabajo.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo</param>
        /// <returns>Conjunto de ciclos</returns>
        public List<EntEvaluacion> obtenerCiclosEvaluacion(int idEmpresa, int idCentroDeTrabajo)
        {
            List<EntEvaluacion> evaluaciones = new List<EntEvaluacion>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT evaluacion.idEvaluacion, evaluacion.fechaInicio, evaluacion.fechaFin, 
                        evaluacion.idEmpresa, evaluacion.idCentroDeTrabajo, valores.valor AS estatus,
                        ROW_NUMBER() OVER (ORDER BY evaluacion.idEvaluacion ASC) AS cicloEvaluacion
                        FROM tb_Evaluaciones evaluacion 
                        INNER JOIN tb_CatValores valores ON valores.idGrupo = evaluacion.idGrupo AND valores.clave = evaluacion.clave
                        WHERE evaluacion.idEmpresa = @idEmpresa AND evaluacion.idCentroDeTrabajo = @idCentroDeTrabajo";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = idEmpresa;
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = idCentroDeTrabajo;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntEvaluacion evaluacion = new EntEvaluacion();
                            evaluacion.idEvaluacion = Convert.ToInt32(dr["idEvaluacion"]);
                            evaluacion.fechaInicio = Convert.ToDateTime(dr["fechaInicio"]);
                            evaluacion.fechaFin = Convert.ToDateTime(dr["fechaFin"]);
                            evaluacion.idEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                            evaluacion.idCentroDeTrabajo = Convert.ToInt32(dr["idCentroDeTrabajo"]);
                            evaluacion.estatus = Convert.ToString(dr["estatus"]);
                            evaluacion.cicloEvaluacion = Convert.ToInt32(dr["cicloEvaluacion"]);

                            evaluaciones.Add(evaluacion);
                        }
                    }

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return evaluaciones;
        }

        /// <summary>
        /// Recupera el total de trabajadores por empresa y centro de trabajo.
        /// </summary>
        /// <param name="info">Datos del filtrado.</param>
        /// <returns>Total de trabajadores</returns>
        public int obtenerTotalTrabajadores(EntPanelGeneral info)
        {
            int resultado = 0;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "";

                    switch (info.tipoEstadistica)
                    {
                        case EntPanelGeneral.TipoEstadistica.IDENTIFICACION_ENVIO:
                        case EntPanelGeneral.TipoEstadistica.ANALISIS_CONTROL:
                        case EntPanelGeneral.TipoEstadistica.ANALISIS_PREVENCION:
                        case EntPanelGeneral.TipoEstadistica.PREVENCIONPROMOVER_ENVIO:
                        case EntPanelGeneral.TipoEstadistica.CATEGORIAS_RIESGO:
                            query = string.Format(QRY_TOTAL_TRABAJADORES, "");
                            break;
                        case EntPanelGeneral.TipoEstadistica.IDENTIFICACION_SEGUIMIENTO:
                            //Se obtiene el total de cuestionarios enviados.
                            query = string.Format(QRY_TOTAL_IDENTIFICACION,
                                @"(((SELECT COUNT(archivos.idGuia) FROM tb_ArchivosIdentificacion archivos 
	                            INNER JOIN tb_EnvioCuestionarios env ON archivos.idEnvio = env.idEnvio
	                            INNER JOIN tb_EvaluacionGuiasReferencia evaluacionGuia ON evaluacionGuia.idEvaluacion = env.idEvaluacion
	                            INNER JOIN tb_GuiasReferencia guias ON guias.idGuia = evaluacionGuia.idGuia AND archivos.idGuia = guias.idGuia
	                            WHERE env.idEnvio = envio.idEnvio) = (SELECT COUNT(evaGuia.idGuia) FROM tb_EvaluacionGuiasReferencia evaGuia WHERE evaGuia.idEvaluacion = envio.idEvaluacion)) OR empleado.Estatus = 1)",
                                "");
                            break;
                        case EntPanelGeneral.TipoEstadistica.PREVENCIONPROMOVER_SEGUIMIENTO:
                            //Se obtiene el total de recomendaciones enviadas.
                            query = string.Format(QRY_TOTAL_PREVENCION_PROMOVER, "", "", "");
                            break;
                        case EntPanelGeneral.TipoEstadistica.BUZON_QUEJAS:
                            query = string.Format(QRY_TOTAL_TRABAJADORES_BUZON, "",
                                @"AND bq.idClasificacion IN (5, 6, 7, 8, 9, 10, 11, 12)");
                            break;
                        case EntPanelGeneral.TipoEstadistica.BUZON_DENUNCIAS:
                            query = string.Format(QRY_TOTAL_TRABAJADORES_BUZON, "",
                                @"AND bq.idClasificacion IN (1, 2, 3, 4)");
                            break;
                    }

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = info.idEmpresa;
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = info.idCentroDeTrabajo;
                    comQuery.Parameters.Add("@idEvaluacion", SqlDbType.Int);
                    comQuery.Parameters["@idEvaluacion"].Value = info.idEvaluacion;

                    connection.Open();

                    resultado = (int)comQuery.ExecuteScalar();

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return resultado;
        }

        /// <summary>
        /// Recupera el total de trabajadores por empresa, centro de trabajo y genero.
        /// </summary>
        /// <param name="info">Datos del filtrado.</param>
        /// <param name="idGenero">Identificador del genero</param>
        /// <returns>Total de trabajadores</returns>
        public int obtenerTotalTrabajadoresGenero(EntPanelGeneral info, int idGenero)
        {
            int resultado = 0;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "";

                    switch (info.tipoEstadistica)
                    {
                        case EntPanelGeneral.TipoEstadistica.IDENTIFICACION_ENVIO:
                        case EntPanelGeneral.TipoEstadistica.ANALISIS_CONTROL:
                        case EntPanelGeneral.TipoEstadistica.ANALISIS_PREVENCION:
                        case EntPanelGeneral.TipoEstadistica.PREVENCIONPROMOVER_ENVIO:
                        case EntPanelGeneral.TipoEstadistica.CATEGORIAS_RIESGO:
                            query = string.Format(QRY_TOTAL_TRABAJADORES, "AND empleado.IdGenero = @idGenero");
                            break;
                        case EntPanelGeneral.TipoEstadistica.IDENTIFICACION_SEGUIMIENTO:
                            //Se obtiene el total de cuestionarios enviados.
                            query = string.Format(QRY_TOTAL_IDENTIFICACION,
                                @"(((SELECT COUNT(archivos.idGuia) FROM tb_ArchivosIdentificacion archivos 
	                            INNER JOIN tb_EnvioCuestionarios env ON archivos.idEnvio = env.idEnvio
	                            INNER JOIN tb_EvaluacionGuiasReferencia evaluacionGuia ON evaluacionGuia.idEvaluacion = env.idEvaluacion
	                            INNER JOIN tb_GuiasReferencia guias ON guias.idGuia = evaluacionGuia.idGuia AND archivos.idGuia = guias.idGuia
	                            WHERE env.idEnvio = envio.idEnvio) = (SELECT COUNT(evaGuia.idGuia) FROM tb_EvaluacionGuiasReferencia evaGuia WHERE evaGuia.idEvaluacion = envio.idEvaluacion)) OR empleado.Estatus = 1)",
                                "AND empleado.IdGenero = @idGenero");
                            break;
                        case EntPanelGeneral.TipoEstadistica.PREVENCIONPROMOVER_SEGUIMIENTO:
                            //Se obtiene el total de recomendaciones enviadas.
                            query = string.Format(QRY_TOTAL_PREVENCION_PROMOVER, "", "", "AND empleado.IdGenero = @idGenero");
                            break;
                        case EntPanelGeneral.TipoEstadistica.BUZON_QUEJAS:
                            query = string.Format(QRY_TOTAL_TRABAJADORES_BUZON, "AND empleado.IdGenero = @idGenero",
                                @"AND bq.idClasificacion IN (5, 6, 7, 8, 9, 10, 11, 12)");
                            break;
                        case EntPanelGeneral.TipoEstadistica.BUZON_DENUNCIAS:
                            query = string.Format(QRY_TOTAL_TRABAJADORES_BUZON, "AND empleado.IdGenero = @idGenero",
                                @"AND bq.idClasificacion IN (1, 2, 3, 4)");
                            break;
                    }

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = info.idEmpresa;
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = info.idCentroDeTrabajo;
                    comQuery.Parameters.Add("@idGenero", SqlDbType.Int);
                    comQuery.Parameters["@idGenero"].Value = idGenero;
                    comQuery.Parameters.Add("@idEvaluacion", SqlDbType.Int);
                    comQuery.Parameters["@idEvaluacion"].Value = info.idEvaluacion;

                    connection.Open();

                    resultado = (int)comQuery.ExecuteScalar();

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return resultado;
        }

        /// <summary>
        /// Recupera el total de trabajadores por empresa, centro de trabajo y genero que han tenido un avance.
        /// </summary>
        /// <param name="info">Datos del filtrado.</param>
        /// <param name="idGenero">Identificador del genero</param>
        /// <returns>Total de trabajadores</returns>
        public int obtenerTotalTrabajadoresAvanceGenero(EntPanelGeneral info, int idGenero)
        {
            int resultado = 0;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "";
                    int tipo = 0;

                    switch (info.tipoEstadistica)
                    {
                        case EntPanelGeneral.TipoEstadistica.IDENTIFICACION_ENVIO:
                            query = string.Format(QRY_TOTAL_IDENTIFICACION,
                                @"(((SELECT COUNT(archivos.idGuia) FROM tb_ArchivosIdentificacion archivos 
	                            INNER JOIN tb_EnvioCuestionarios env ON archivos.idEnvio = env.idEnvio
	                            INNER JOIN tb_EvaluacionGuiasReferencia evaluacionGuia ON evaluacionGuia.idEvaluacion = env.idEvaluacion
	                            INNER JOIN tb_GuiasReferencia guias ON guias.idGuia = evaluacionGuia.idGuia AND archivos.idGuia = guias.idGuia
	                            WHERE env.idEnvio = envio.idEnvio) = (SELECT COUNT(evaGuia.idGuia) FROM tb_EvaluacionGuiasReferencia evaGuia WHERE evaGuia.idEvaluacion = envio.idEvaluacion)) OR empleado.Estatus = 1)",
                                "AND empleado.IdGenero = @idGenero");
                            break;
                        case EntPanelGeneral.TipoEstadistica.IDENTIFICACION_SEGUIMIENTO:
                            query = string.Format(QRY_TOTAL_IDENTIFICACION,
                                @"((SELECT COUNT(archivos.idGuia) FROM tb_ArchivosIdentificacion archivos 
	                            INNER JOIN tb_EnvioCuestionarios env ON archivos.idEnvio = env.idEnvio
	                            INNER JOIN tb_EvaluacionGuiasReferencia evaluacionGuia ON evaluacionGuia.idEvaluacion = env.idEvaluacion
	                            INNER JOIN tb_GuiasReferencia guias ON guias.idGuia = evaluacionGuia.idGuia AND archivos.idGuia = guias.idGuia
	                            WHERE env.idEnvio = envio.idEnvio) = (SELECT COUNT(evaGuia.idGuia) FROM tb_EvaluacionGuiasReferencia evaGuia WHERE evaGuia.idEvaluacion = envio.idEvaluacion))
                                AND empleado.Estatus = 1",
                                "AND empleado.IdGenero = @idGenero");
                            break;
                        case EntPanelGeneral.TipoEstadistica.ANALISIS_CONTROL:
                            query = QRY_TOTAL_ANALISIS;
                            tipo = obtenerValorEnum<int, TipoConstante>(TipoConstante.CONTROL);
                            break;
                        case EntPanelGeneral.TipoEstadistica.ANALISIS_PREVENCION:
                            query = QRY_TOTAL_ANALISIS;
                            tipo = obtenerValorEnum<int, TipoConstante>(TipoConstante.PREVENCION);
                            break;
                        case EntPanelGeneral.TipoEstadistica.PREVENCIONPROMOVER_ENVIO:
                            query = string.Format(QRY_TOTAL_PREVENCION_PROMOVER, "", "",
                                "AND empleado.IdGenero = @idGenero");
                            tipo = obtenerValorEnum<int, TipoConstante>(TipoConstante.NO_CUMPLIDO);
                            break;
                        case EntPanelGeneral.TipoEstadistica.PREVENCIONPROMOVER_SEGUIMIENTO:
                            query = string.Format(QRY_TOTAL_PREVENCION_PROMOVER,
                                "AND indTrabajador.cumplio = @tipo",
                                "AND gruTrabajador.cumplio = @tipo",
                                "AND empleado.IdGenero = @idGenero");
                            tipo = obtenerValorEnum<int, TipoConstante>(TipoConstante.CUMPLIDO);
                            break;
                        case EntPanelGeneral.TipoEstadistica.CATEGORIAS_RIESGO:
                            query = string.Format(QRY_TOTAL_IDENTIFICACION,
                                @"((SELECT COUNT(archivos.idGuia) FROM tb_ArchivosIdentificacion archivos 
	                            INNER JOIN tb_EnvioCuestionarios env ON archivos.idEnvio = env.idEnvio
	                            INNER JOIN tb_EvaluacionGuiasReferencia evaluacionGuia ON evaluacionGuia.idEvaluacion = env.idEvaluacion
	                            INNER JOIN tb_GuiasReferencia guias ON guias.idGuia = evaluacionGuia.idGuia AND archivos.idGuia = guias.idGuia
	                            WHERE env.idEnvio = envio.idEnvio) = (SELECT COUNT(evaGuia.idGuia) FROM tb_EvaluacionGuiasReferencia evaGuia WHERE evaGuia.idEvaluacion = envio.idEvaluacion))",
                                "AND empleado.IdGenero = @idGenero");
                            break;
                        case EntPanelGeneral.TipoEstadistica.BUZON_QUEJAS:
                            query = string.Format(QRY_TOTAL_TRABAJADORES_BUZON, "AND empleado.IdGenero = @idGenero",
                                @"AND bq.idClasificacion IN (5, 6, 7, 8, 9, 10, 11, 12)
                                AND bq.clave IN (3, 4)");
                            break;
                        case EntPanelGeneral.TipoEstadistica.BUZON_DENUNCIAS:
                            query = string.Format(QRY_TOTAL_TRABAJADORES_BUZON, "AND empleado.IdGenero = @idGenero",
                                @"AND bq.idClasificacion IN (1, 2, 3, 4)
                                AND bq.clave IN (3, 4)");
                            break;
                    }

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = info.idEmpresa;
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = info.idCentroDeTrabajo;
                    comQuery.Parameters.Add("@idGenero", SqlDbType.Int);
                    comQuery.Parameters["@idGenero"].Value = idGenero;
                    comQuery.Parameters.Add("@idEvaluacion", SqlDbType.Int);
                    comQuery.Parameters["@idEvaluacion"].Value = info.idEvaluacion;
                    comQuery.Parameters.Add("@tipo", SqlDbType.Int);
                    comQuery.Parameters["@tipo"].Value = tipo;

                    connection.Open();

                    resultado = (int)comQuery.ExecuteScalar();

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return resultado;
        }

        /// <summary>
        /// Recupera el total de trabajadores por empresa, centro de trabajo y genero que han tenido un avance
        /// del conjunto de trabajadores de una muestra minima.
        /// </summary>
        /// <param name="info">Datos del filtrado.</param>
        /// <param name="idGenero">Identificador del genero</param>
        /// <returns>Total de trabajadores</returns>
        public int obtenerTotalTrabajadoresAvanceRandomGenero(EntPanelGeneral info, int idGenero)
        {
            int resultado = 0;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "";
                    int totalMuestra = (idGenero == 1 ? info.totalTrabajadoresM : info.totalTrabajadoresF);
                    int tipo = 0;

                    switch (info.tipoEstadistica)
                    {
                        case EntPanelGeneral.TipoEstadistica.IDENTIFICACION_ENVIO:
                            query = string.Format(QRY_TOTAL_IDENTIFICACION_RANDOM, totalMuestra,
                                @"(((SELECT COUNT(archivos.idGuia) FROM tb_ArchivosIdentificacion archivos 
	                            INNER JOIN tb_EnvioCuestionarios env ON archivos.idEnvio = env.idEnvio
	                            INNER JOIN tb_EvaluacionGuiasReferencia evaluacionGuia ON evaluacionGuia.idEvaluacion = env.idEvaluacion
	                            INNER JOIN tb_GuiasReferencia guias ON guias.idGuia = evaluacionGuia.idGuia AND archivos.idGuia = guias.idGuia
	                            WHERE env.idEnvio = envio.idEnvio) = (SELECT COUNT(evaGuia.idGuia) FROM tb_EvaluacionGuiasReferencia evaGuia WHERE evaGuia.idEvaluacion = envio.idEvaluacion)) OR empleado.Estatus = 1)");
                            break;
                        case EntPanelGeneral.TipoEstadistica.IDENTIFICACION_SEGUIMIENTO:
                            query = string.Format(QRY_TOTAL_IDENTIFICACION_RANDOM, totalMuestra,
                                @"((SELECT COUNT(archivos.idGuia) FROM tb_ArchivosIdentificacion archivos 
	                            INNER JOIN tb_EnvioCuestionarios env ON archivos.idEnvio = env.idEnvio
	                            INNER JOIN tb_EvaluacionGuiasReferencia evaluacionGuia ON evaluacionGuia.idEvaluacion = env.idEvaluacion
	                            INNER JOIN tb_GuiasReferencia guias ON guias.idGuia = evaluacionGuia.idGuia AND archivos.idGuia = guias.idGuia
	                            WHERE env.idEnvio = envio.idEnvio) = (SELECT COUNT(evaGuia.idGuia) FROM tb_EvaluacionGuiasReferencia evaGuia WHERE evaGuia.idEvaluacion = envio.idEvaluacion))
                                AND empleado.Estatus = 1");
                            break;
                        case EntPanelGeneral.TipoEstadistica.ANALISIS_CONTROL:
                            query = string.Format(QRY_TOTAL_ANALISIS_RANDOM, totalMuestra);
                            tipo = obtenerValorEnum<int, TipoConstante>(TipoConstante.CONTROL);
                            break;
                        case EntPanelGeneral.TipoEstadistica.ANALISIS_PREVENCION:
                            query = string.Format(QRY_TOTAL_ANALISIS_RANDOM, totalMuestra);
                            tipo = obtenerValorEnum<int, TipoConstante>(TipoConstante.PREVENCION);
                            break;
                        case EntPanelGeneral.TipoEstadistica.PREVENCIONPROMOVER_ENVIO:
                            query = string.Format(QRY_TOTAL_PREVENCION_PROMOVER_RANDOM, totalMuestra, "", "");
                            tipo = obtenerValorEnum<int, TipoConstante>(TipoConstante.NO_CUMPLIDO);
                            break;
                        case EntPanelGeneral.TipoEstadistica.PREVENCIONPROMOVER_SEGUIMIENTO:
                            query = string.Format(QRY_TOTAL_PREVENCION_PROMOVER_RANDOM, totalMuestra,
                                "AND indTrabajador.cumplio = @tipo",
                                "AND gruTrabajador.cumplio = @tipo");
                            tipo = obtenerValorEnum<int, TipoConstante>(TipoConstante.CUMPLIDO);
                            break;
                        case EntPanelGeneral.TipoEstadistica.CATEGORIAS_RIESGO:
                            query = string.Format(QRY_TOTAL_IDENTIFICACION_RANDOM, totalMuestra,
                                @"((SELECT COUNT(archivos.idGuia) FROM tb_ArchivosIdentificacion archivos 
	                            INNER JOIN tb_EnvioCuestionarios env ON archivos.idEnvio = env.idEnvio
	                            INNER JOIN tb_EvaluacionGuiasReferencia evaluacionGuia ON evaluacionGuia.idEvaluacion = env.idEvaluacion
	                            INNER JOIN tb_GuiasReferencia guias ON guias.idGuia = evaluacionGuia.idGuia AND archivos.idGuia = guias.idGuia
	                            WHERE env.idEnvio = envio.idEnvio) = (SELECT COUNT(evaGuia.idGuia) FROM tb_EvaluacionGuiasReferencia evaGuia WHERE evaGuia.idEvaluacion = envio.idEvaluacion))");
                            break;
                    }

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = info.idEmpresa;
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = info.idCentroDeTrabajo;
                    comQuery.Parameters.Add("@idGenero", SqlDbType.Int);
                    comQuery.Parameters["@idGenero"].Value = idGenero;
                    comQuery.Parameters.Add("@idEvaluacion", SqlDbType.Int);
                    comQuery.Parameters["@idEvaluacion"].Value = info.idEvaluacion;
                    comQuery.Parameters.Add("@tipo", SqlDbType.Int);
                    comQuery.Parameters["@tipo"].Value = tipo;

                    connection.Open();

                    resultado = (int)comQuery.ExecuteScalar();

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return resultado;
        }

        /// <summary>
        /// Recupera el conjunto de Categorias, Dominios y Dimensiones de una evaluacion.
        /// </summary>
        /// <param name="idEvaluacion">Identificador de la evaluacion.</param>
        /// <returns>Conjunto de Categorias, Dominios y Dimensiones.</returns>
        public EntListasNom035 obtenerCategoriasDominiosDimensiones(int idEvaluacion)
        {
            EntListasNom035 entListasNom035 = new EntListasNom035();
            try
            {
                entListasNom035.listaCategorias = obtenerDtCategoriasPorEvaluacion(idEvaluacion);
                entListasNom035.listaDominios = obtenerDtDominiosPorEvaluacion(idEvaluacion);
                entListasNom035.listaDimensiones = obtenerDtDimensionesPorEvaluacion(idEvaluacion);
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return entListasNom035;
        }

        private List<EntCatNom035> obtenerDtCategoriasPorEvaluacion(int idEvaluacion)
        {
            List<EntCatNom035> catetorias = new List<EntCatNom035>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT DISTINCT evg.idGuia AS idGrupo, 
                        categoria.idCategoria AS clave, categoria.descripcion AS valor 
                        FROM tb_Categoria categoria
                        LEFT JOIN tb_Dominio dominio
                        ON dominio.idCategoria = categoria.idCategoria
                        AND dominio.idDominio > 0
                        AND categoria.idCategoria > 0
                        LEFT JOIN tb_Dimension dimension
                        ON dominio.idDominio = dimension.idDominio
                        AND idDimension > 0
                        LEFT JOIN tb_Pregunta pregunta
                        ON pregunta.idDimension = dimension.idDimension
                        AND pregunta.idDimension > 0
                        LEFT JOIN tb_Evaluaciones evaluacion
                        ON evaluacion.idEvaluacion = @idEvaluacion
                        LEFT JOIN tb_EvaluacionGuiasReferencia evg
                        ON evg.idEvaluacion = evaluacion.idEvaluacion
                        AND evg.idGuia > 1
                        WHERE pregunta.idGuia = evg.idGuia
                        GROUP BY evg.idGuia, categoria.idCategoria, categoria.descripcion";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEvaluacion", SqlDbType.Int);
                    comQuery.Parameters["@idEvaluacion"].Value = idEvaluacion;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntCatNom035 entCatNom035 = new EntCatNom035();
                            entCatNom035.idGrupo = Convert.ToInt32(dr["idGrupo"]);
                            entCatNom035.clave = Convert.ToString(dr["clave"]);
                            entCatNom035.valor = Convert.ToString(dr["valor"]);

                            catetorias.Add(entCatNom035);
                        }
                    }

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return catetorias;
        }

        private List<EntCatNom035> obtenerDtDominiosPorEvaluacion(int idEvaluacion)
        {
            List<EntCatNom035> dominios = new List<EntCatNom035>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT DISTINCT dominio.idCategoria AS idGrupo, 
                        dominio.idDominio AS clave, dominio.descripcion AS valor 
                        FROM tb_Dominio dominio
                        LEFT JOIN tb_Dimension dimension
                        ON dominio.idDominio = dimension.idDominio
                        AND dominio.idDominio > 0
                        LEFT JOIN tb_Pregunta pregunta
                        ON pregunta.idDimension = dimension.idDimension
                        AND dimension.idDimension > 0
                        AND pregunta.idDimension > 0
                        LEFT JOIN tb_Evaluaciones evaluacion
                        ON evaluacion.idEvaluacion = @idEvaluacion
                        LEFT JOIN tb_EvaluacionGuiasReferencia evg
                        ON evg.idEvaluacion = evaluacion.idEvaluacion
                        AND evg.idGuia > 1
                        WHERE pregunta.idGuia = evg.idGuia
                        GROUP BY dominio.idCategoria, dominio.idDominio, dominio.descripcion";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEvaluacion", SqlDbType.Int);
                    comQuery.Parameters["@idEvaluacion"].Value = idEvaluacion;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntCatNom035 entCatNom035 = new EntCatNom035();
                            entCatNom035.idGrupo = Convert.ToInt32(dr["idGrupo"]);
                            entCatNom035.clave = Convert.ToString(dr["clave"]);
                            entCatNom035.valor = Convert.ToString(dr["valor"]);

                            dominios.Add(entCatNom035);
                        }
                    }

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return dominios;
        }

        private List<EntCatNom035> obtenerDtDimensionesPorEvaluacion(int idEvaluacion)
        {
            List<EntCatNom035> dimensiones = new List<EntCatNom035>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT DISTINCT dimension.idDominio AS idGrupo, 
                        dimension.idDimension AS clave, dimension.descripcion AS valor 
                        FROM tb_Dimension dimension
                        LEFT JOIN tb_Pregunta pregunta
                        ON dimension.idDimension = pregunta.idDimension
                        AND pregunta.idDimension > 0
                        AND dimension.idDimension > 0
                        LEFT JOIN tb_Evaluaciones evaluacion
                        ON evaluacion.idEvaluacion = @idEvaluacion
                        LEFT JOIN tb_EvaluacionGuiasReferencia evg
                        ON evg.idEvaluacion = evaluacion.idEvaluacion
                        AND evg.idGuia > 1
                        WHERE pregunta.idGuia = evg.idGuia
                        GROUP BY dimension.idDominio, dimension.idDimension, dimension.descripcion";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEvaluacion", SqlDbType.Int);
                    comQuery.Parameters["@idEvaluacion"].Value = idEvaluacion;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntCatNom035 entCatNom035 = new EntCatNom035();
                            entCatNom035.idGrupo = Convert.ToInt32(dr["idGrupo"]);
                            entCatNom035.clave = Convert.ToString(dr["clave"]);
                            entCatNom035.valor = Convert.ToString(dr["valor"]);

                            dimensiones.Add(entCatNom035);
                        }
                    }

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return dimensiones;
        }

        /// <summary>
        /// Recupera el promedio por dominio del conjunto de trabajadores evaluados.
        /// </summary>
        /// <param name="info">Datos del filtrado.</param>
        /// <param name="idDominio">Identificador del domino.</param>
        /// <returns>Promedio del domino.</returns>
        public double obtenerPromedioDominio(EntPanelGeneral info, int idDominio)
        {
            double promedioDomino = 0;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = string.Format(QRY_PROMEDIO_DOMINIO, info.totalTrabajadores);

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = info.idEmpresa;
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = info.idCentroDeTrabajo;
                    comQuery.Parameters.Add("@idEvaluacion", SqlDbType.Int);
                    comQuery.Parameters["@idEvaluacion"].Value = info.idEvaluacion;
                    comQuery.Parameters.Add("@idDominio", SqlDbType.Int);
                    comQuery.Parameters["@idDominio"].Value = idDominio;

                    connection.Open();

                    promedioDomino = Convert.ToDouble(comQuery.ExecuteScalar());

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return promedioDomino;
        }

        /// <summary>
        /// Recupera con base al promedio el nivel de riesgo del dominio.
        /// </summary>
        /// <param name="idEvaluacion">Identificador de la evaluacion.</param>
        /// <param name="idDominio">Identificador del dominio.</param>
        /// <param name="promedioDominio">Promedio del total el dominio de los trabajadores evaluados.</param>
        /// <returns>Nivel de riesgo.</returns>
        public string obtenerNivelRiesgoDominio(int idEvaluacion, int idDominio, double promedioDominio)
        {
            string nivelRiesgo = "";

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = QRY_NIVEL_RIESGO_DOMINIO;

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEvaluacion", SqlDbType.Int);
                    comQuery.Parameters["@idEvaluacion"].Value = idEvaluacion;
                    comQuery.Parameters.Add("@idDominio", SqlDbType.Int);
                    comQuery.Parameters["@idDominio"].Value = idDominio;
                    comQuery.Parameters.Add("@promedioDominio", SqlDbType.Decimal);
                    comQuery.Parameters["@promedioDominio"].Value = promedioDominio;

                    connection.Open();

                    nivelRiesgo = Convert.ToString(comQuery.ExecuteScalar());

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return nivelRiesgo;
        }

        /// <summary>
        /// Recupera con base al promedio el nivel de riesgo de la categoria.
        /// </summary>
        /// <param name="idEvaluacion">Identificador de la evaluacion.</param>
        /// <param name="idCategoria">Identificador de la categoria.</param>
        /// <param name="promedioCategoria">Promedio del total de la categoria de los trabajadores evaluados.</param>
        /// <returns>Nivel de riesgo.</returns>
        public string obtenerNivelRiesgoCategoria(int idEvaluacion, int idCategoria, double promedioCategoria)
        {
            string nivelRiesgo = "";

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = QRY_NIVEL_RIESGO_CATEGORIA;

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEvaluacion", SqlDbType.Int);
                    comQuery.Parameters["@idEvaluacion"].Value = idEvaluacion;
                    comQuery.Parameters.Add("@idCategoria", SqlDbType.Int);
                    comQuery.Parameters["@idCategoria"].Value = idCategoria;
                    comQuery.Parameters.Add("@promedioCategoria", SqlDbType.Decimal);
                    comQuery.Parameters["@promedioCategoria"].Value = promedioCategoria;

                    connection.Open();

                    nivelRiesgo = Convert.ToString(comQuery.ExecuteScalar());

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return nivelRiesgo;
        }

        /// <summary>
        /// Recupera con base al promedio el nivel de riesgo de la calificacion final.
        /// </summary>
        /// <param name="idEvaluacion">Identificador de la evaluacion.</param>
        /// <param name="promedioCalFinal">Promedio del total de la categoria de los trabajadores evaluados.</param>
        /// <returns>Nivel de riesgo</returns>
        public string obtenerNivelRiesgoCalificacionFinal(int idEvaluacion, double promedioCalFinal)
        {
            string nivelRiesgo = "";

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = QRY_NIVEL_RIESGO_CALIFICACION_FINAL;

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEvaluacion", SqlDbType.Int);
                    comQuery.Parameters["@idEvaluacion"].Value = idEvaluacion;
                    comQuery.Parameters.Add("@promedioCalFinal", SqlDbType.Decimal);
                    comQuery.Parameters["@promedioCalFinal"].Value = promedioCalFinal;

                    connection.Open();

                    nivelRiesgo = Convert.ToString(comQuery.ExecuteScalar());

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return nivelRiesgo;
        }

        /// <summary>
        /// Recupera el valor del enum con base al enum seleccionado.
        /// </summary>
        /// <typeparam name="R">Tipo de respuesta.</typeparam>
        /// <typeparam name="E">Tipo de enum.</typeparam>
        /// <param name="identificador">Identificador referente al enum.</param>
        /// <returns>Enum.</returns>
        private R obtenerValorEnum<R, E>(E tipo)
        {
            return (R)Enum.Parse(typeof(E), Enum.GetName(typeof(E), tipo));
        }
        public bool cumpleMinimoSeguimiento(int idEvaluacion)
        {
            try
            {
                bool cumple = false;
                int idAlcance = 4; // El alcance es 4, debido a que no hay una definicion de separacion de guias en el Panel General.
                DataTable dt = tablaMinimoSeguimiento(idEvaluacion, idAlcance);
                foreach (DataRow dr in dt.Rows)
                {
                    if (Convert.ToDouble(dr["porcentajeActual"]) >= Convert.ToDouble(dr["porcentajeMinimo"])) {
                        cumple = true;
                    }
                    else {
                        cumple = false;
                    }
                }
                return cumple;

            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public DataTable tablaMinimoSeguimiento(int idEvaluacion, int idAlcance)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_CalcularMuestraMinima", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@idEvaluacion", idEvaluacion);
                    com.Parameters.AddWithValue("@idAlcance", idAlcance);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return dt;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}
