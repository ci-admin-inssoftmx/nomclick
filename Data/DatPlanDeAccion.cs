using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using com.inssoftmx.Entity;

namespace com.inssoftmx.Data
{
    public class DatPlanDeAccion
    {
        /// <summary>
        /// Variable de log.
        /// </summary>
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private const string QUERY_INFO_PLAN_ACCION = @"SELECT planAccion.idPlanAccion, planAccion.idTipoPlan, tipoPlan.descripcion AS descTipoPlan, 
        planAccion.idAlcance, planAccion.idEvaluacion, planAccion.codigoPlan, valores.valor as estatus
        FROM tb_PlanesAccion planAccion
        INNER JOIN tb_CatTipoPlanAccion tipoPlan ON planAccion.idTipoPlan = tipoPlan.idTipoPlan
        INNER JOIN tb_CatValores valores
        ON valores.idGrupo = planAccion.idGrupo
        AND valores.clave = planAccion.clave
        where planAccion.idPlanAccion = @idPlanDeAccion";

        private const string QUERY_INFO_RECOMENDACION_CATEGORIA = @"SELECT DISTINCT planAccion.idPlanAccion,planAccion.codigoPlan, 
        valorRiesgosCategoria.valor as riesgoCategoria, recomendacionEmpleado.idEmpleado,categoria.descripcion,
        nivelRecomendacion.idRecomendacion,nivelRecomendacion.idNivel,recomendacion.descripcion descRecomendacion,catNivel.descripcion,
        recomendacionEvento.idRecomendacion recomendacionEvento,
        valorTipoEvento.valor as tipoEvento,valorTipoEvento.clave claveEvento,
        (dbo.decryptValue(empleado.nombres) + ' ' + dbo.decryptValue(empleado.ApellidoPaterno) + ' ' + dbo.decryptValue(empleado.ApellidoMaterno)) as nombreEmpleado
        FROM tb_RecomendacionesCategorias recomendacionCategoria
        INNER JOIN tb_Categoria categoria ON recomendacionCategoria.idCategoria = categoria.idCategoria
        INNER JOIN tb_RecomendacionesRiesgosCategorias riesgosRecoCategoria ON recomendacionCategoria.idRecoCategoria = riesgosRecoCategoria.idRecoCategoria
        INNER JOIN tb_CatValores valorRiesgosCategoria ON riesgosRecoCategoria.idGrupo = valorRiesgosCategoria.idGrupo AND riesgosRecoCategoria.clave = valorRiesgosCategoria.clave
        INNER JOIN tb_PlanAccionRecomendacionesCategorias planRecomendacionCategoria ON riesgosRecoCategoria.idRecoRiesgoCat = planRecomendacionCategoria.idRecoRiesgoCat
        INNER JOIN tb_RecomendacionesCatEmpleado recomendacionEmpleado ON planRecomendacionCategoria.idPlanAccionRecoCat = recomendacionEmpleado.idPlanAccionRecoCat
        INNER JOIN tb_Empleados empleado ON empleado.idEmpleado = recomendacionEmpleado.idEmpleado 
        INNER JOIN tb_PlanesAccion planAccion ON planAccion.idPlanAccion =planRecomendacionCategoria.idPlanAccion
        INNER JOIN tb_RecomendacionesNiveles nivelRecomendacion ON nivelRecomendacion.idRecoNivel = recomendacionCategoria.idRecoNivel
        INNER JOIN tb_CatRecomendaciones recomendacion ON recomendacion.idRecomendacion = nivelRecomendacion.idRecomendacion
        INNER JOIN tb_CatNivelesRecomendacion catNivel ON catNivel.idNivel = nivelRecomendacion.idNivel
        INNER JOIN tb_RecomendacionesTipoEvento recomendacionEvento ON recomendacion.idRecomendacion = recomendacionEvento.idRecomendacion
        INNER JOIN tb_CatValores valorTipoEvento ON valorTipoEvento.idGrupo = recomendacionEvento.idGrupo AND valorTipoEvento.clave = recomendacionEvento.clave
        where planAccion.idPlanAccion =@idPlanDeAccion and planRecomendacionCategoria.idPlanAccionRecoCat =@idRecomendacion AND catNivel.idNivel = @idNivelPrioridad;";


        private const string QUERY_INFO_RECOMENDACION_DOMINIO = @"SELECT DISTINCT
        planAccion.idPlanAccion, planAccion.codigoPlan, valorRiesgosDominio.valor as riesgoCategoria, 
        recomendacionEmpleado.idEmpleado,dominio.descripcion,nivelRecomendacion.idRecomendacion,
        nivelRecomendacion.idNivel,recomendacion.descripcion descRecomendacion,catNivel.descripcion,
        recomendacionEvento.idRecomendacion recomendacionEvento,valorTipoEvento.valor as tipoEvento,
        valorTipoEvento.clave claveEvento,
        (dbo.decryptValue(empleado.nombres) + ' ' + dbo.decryptValue(empleado.ApellidoPaterno) + ' ' + dbo.decryptValue(empleado.ApellidoMaterno)) as nombreEmpleado
        FROM tb_RecomendacionesDominios recomendacionDominio
        INNER JOIN tb_Dominio dominio ON dominio.idDominio = recomendacionDominio.idDominio
        INNER JOIN tb_RecomendacionesRiesgosDominios riesgoRecoDominio ON riesgoRecoDominio.idRecoDominio = recomendacionDominio.idRecoDominio
        INNER JOIN tb_CatValores valorRiesgosDominio ON riesgoRecoDominio.idGrupo = valorRiesgosDominio.idGrupo AND riesgoRecoDominio.clave = valorRiesgosDominio.clave
        INNER JOIN tb_PlanAccionRecomendacionesDominios planRecomendacionDominio ON riesgoRecoDominio.idRecoRiesgoDom = planRecomendacionDominio.idRecoRiesgoDom
        INNER JOIN tb_RecomendacionesDomEmpleado recomendacionEmpleado ON planRecomendacionDominio.idPlanAccionRecoDom = recomendacionEmpleado.idPlanAccionRecoDom
        INNER JOIN tb_Empleados empleado ON empleado.idEmpleado = recomendacionEmpleado.idEmpleado 
        INNER JOIN tb_PlanesAccion planAccion ON planAccion.idPlanAccion =planRecomendacionDominio.idPlanAccion
        INNER JOIN tb_RecomendacionesNiveles nivelRecomendacion ON nivelRecomendacion.idRecoNivel = recomendacionDominio.idRecoNivel
        INNER JOIN tb_CatRecomendaciones recomendacion ON recomendacion.idRecomendacion = nivelRecomendacion.idRecomendacion
        INNER JOIN tb_CatNivelesRecomendacion catNivel ON catNivel.idNivel = nivelRecomendacion.idNivel
        INNER JOIN tb_RecomendacionesTipoEvento recomendacionEvento ON recomendacion.idRecomendacion = recomendacionEvento.idRecomendacion
        INNER JOIN tb_CatValores valorTipoEvento ON valorTipoEvento.idGrupo = recomendacionEvento.idGrupo AND valorTipoEvento.clave = recomendacionEvento.clave
        WHERE planAccion.idPlanAccion=@idPlanDeAccion and planRecomendacionDominio.idPlanAccionRecoDom =@idRecomendacion  AND catNivel.idNivel =@idNivelPrioridad;";


        private const string QUERY_INFO_CATEGORIA_NIVEL_1_2 = @"SELECT DISTINCT planAccion.idPlanAccion,planAccion.codigoPlan, 
        valorRiesgosCategoria.valor as riesgoCategoria,categoria.descripcion,
        nivelRecomendacion.idRecomendacion,nivelRecomendacion.idNivel,recomendacion.descripcion descRecomendacion,catNivel.descripcion,
        recomendacionEvento.idRecomendacion recomendacionEvento,
        valorTipoEvento.valor as tipoEvento,valorTipoEvento.clave claveEvento, categoria.idCategoria, 0 as idDominio
        FROM tb_RecomendacionesCategorias recomendacionCategoria
        INNER JOIN tb_Categoria categoria ON recomendacionCategoria.idCategoria = categoria.idCategoria
        INNER JOIN tb_RecomendacionesRiesgosCategorias riesgosRecoCategoria ON recomendacionCategoria.idRecoCategoria = riesgosRecoCategoria.idRecoCategoria
        INNER JOIN tb_CatValores valorRiesgosCategoria ON riesgosRecoCategoria.idGrupo = valorRiesgosCategoria.idGrupo AND riesgosRecoCategoria.clave = valorRiesgosCategoria.clave
        INNER JOIN tb_PlanAccionRecomendacionesCategorias planRecomendacionCategoria ON riesgosRecoCategoria.idRecoRiesgoCat = planRecomendacionCategoria.idRecoRiesgoCat
        INNER JOIN tb_PlanesAccion planAccion ON planAccion.idPlanAccion =planRecomendacionCategoria.idPlanAccion
        INNER JOIN tb_RecomendacionesNiveles nivelRecomendacion ON nivelRecomendacion.idRecoNivel = recomendacionCategoria.idRecoNivel
        INNER JOIN tb_CatRecomendaciones recomendacion ON recomendacion.idRecomendacion = nivelRecomendacion.idRecomendacion
        INNER JOIN tb_CatNivelesRecomendacion catNivel ON catNivel.idNivel = nivelRecomendacion.idNivel
        INNER JOIN tb_RecomendacionesTipoEvento recomendacionEvento ON recomendacion.idRecomendacion = recomendacionEvento.idRecomendacion
        INNER JOIN tb_CatValores valorTipoEvento ON valorTipoEvento.idGrupo = recomendacionEvento.idGrupo AND valorTipoEvento.clave = recomendacionEvento.clave
        where planAccion.idPlanAccion=@idPlanDeAccion and planRecomendacionCategoria.idPlanAccionRecoCat=@idRecomendacion AND catNivel.idNivel = @idNivelPrioridad";

        private const string QUERY_INFO_DOMINIO_NIVEL_1_2 = @"SELECT DISTINCT
        planAccion.idPlanAccion, planAccion.codigoPlan, valorRiesgosDominio.valor as riesgoCategoria, 
        dominio.descripcion,nivelRecomendacion.idRecomendacion,
        nivelRecomendacion.idNivel,recomendacion.descripcion descRecomendacion,catNivel.descripcion,
        recomendacionEvento.idRecomendacion recomendacionEvento,valorTipoEvento.valor as tipoEvento,
        valorTipoEvento.clave claveEvento, dominio.idDominio, categoria.idCategoria
        FROM tb_RecomendacionesDominios recomendacionDominio
        INNER JOIN tb_Dominio dominio ON dominio.idDominio = recomendacionDominio.idDominio
        INNER JOIN tb_Categoria categoria ON categoria.idCategoria = dominio.idCategoria
        INNER JOIN tb_RecomendacionesRiesgosDominios riesgoRecoDominio ON riesgoRecoDominio.idRecoDominio = recomendacionDominio.idRecoDominio
        INNER JOIN tb_CatValores valorRiesgosDominio ON riesgoRecoDominio.idGrupo = valorRiesgosDominio.idGrupo AND riesgoRecoDominio.clave = valorRiesgosDominio.clave
        INNER JOIN tb_PlanAccionRecomendacionesDominios planRecomendacionDominio ON riesgoRecoDominio.idRecoRiesgoDom = planRecomendacionDominio.idRecoRiesgoDom
        INNER JOIN tb_PlanesAccion planAccion ON planAccion.idPlanAccion =planRecomendacionDominio.idPlanAccion
        INNER JOIN tb_RecomendacionesNiveles nivelRecomendacion ON nivelRecomendacion.idRecoNivel = recomendacionDominio.idRecoNivel
        INNER JOIN tb_CatRecomendaciones recomendacion ON recomendacion.idRecomendacion = nivelRecomendacion.idRecomendacion
        INNER JOIN tb_CatNivelesRecomendacion catNivel ON catNivel.idNivel = nivelRecomendacion.idNivel
        INNER JOIN tb_RecomendacionesTipoEvento recomendacionEvento ON recomendacion.idRecomendacion = recomendacionEvento.idRecomendacion
        INNER JOIN tb_CatValores valorTipoEvento ON valorTipoEvento.idGrupo = recomendacionEvento.idGrupo AND valorTipoEvento.clave = recomendacionEvento.clave
        WHERE planAccion.idPlanAccion=@idPlanDeAccion and planRecomendacionDominio.idPlanAccionRecoDom =@idRecomendacion  AND catNivel.idNivel =@idNivelPrioridad
";


        private const string QUERY_OBTENER_TRABAJADORES_ASIGNADOS = @"SELECT participantes.IdEmpleado, participantes.nombreEmpleado  FROM
        (
	    SELECT DISTINCT empleado.IdEmpleado, 
	    (dbo.decryptValue(empleado.nombres) + ' ' + dbo.decryptValue(empleado.ApellidoPaterno) + ' ' + dbo.decryptValue(empleado.ApellidoMaterno)) as nombreEmpleado
			    FROM tb_RecomendacionesCategorias recomendacionCategoria
			    INNER JOIN tb_Categoria categoria ON recomendacionCategoria.idCategoria = categoria.idCategoria
			    INNER JOIN tb_RecomendacionesRiesgosCategorias riesgosRecoCategoria ON recomendacionCategoria.idRecoCategoria = riesgosRecoCategoria.idRecoCategoria
			    INNER JOIN tb_CatValores valorRiesgosCategoria ON riesgosRecoCategoria.idGrupo = valorRiesgosCategoria.idGrupo AND riesgosRecoCategoria.clave = valorRiesgosCategoria.clave
			    INNER JOIN tb_PlanAccionRecomendacionesCategorias planRecomendacionCategoria ON riesgosRecoCategoria.idRecoRiesgoCat = planRecomendacionCategoria.idRecoRiesgoCat
			    INNER JOIN tb_RecomendacionesCatEmpleado recomendacionEmpleado ON planRecomendacionCategoria.idPlanAccionRecoCat = recomendacionEmpleado.idPlanAccionRecoCat
			    INNER JOIN tb_Empleados empleado ON empleado.idEmpleado = recomendacionEmpleado.idEmpleado 
			    INNER JOIN tb_PlanesAccion planAccion ON planAccion.idPlanAccion =planRecomendacionCategoria.idPlanAccion
			    INNER JOIN tb_RecomendacionesNiveles nivelRecomendacion ON nivelRecomendacion.idRecoNivel = recomendacionCategoria.idRecoNivel
			    INNER JOIN tb_CatRecomendaciones recomendacion ON recomendacion.idRecomendacion = nivelRecomendacion.idRecomendacion
			    INNER JOIN tb_CatNivelesRecomendacion catNivel ON catNivel.idNivel = nivelRecomendacion.idNivel
			    INNER JOIN tb_RecomendacionesTipoEvento recomendacionEvento ON recomendacion.idRecomendacion = recomendacionEvento.idRecomendacion
			    INNER JOIN tb_CatValores valorTipoEvento ON valorTipoEvento.idGrupo = recomendacionEvento.idGrupo AND valorTipoEvento.clave = recomendacionEvento.clave
			    WHERE planAccion.idPlanAccion =@idPlanDeAccion  AND catNivel.idNivel =@idNivelDePrioridad and recomendacion.idRecomendacion = @idRecomendacionCatalogo
	    UNION ALL
			    SELECT DISTINCT empleado.IdEmpleado,
			    (dbo.decryptValue(empleado.nombres) + ' ' + dbo.decryptValue(empleado.ApellidoPaterno) + ' ' + dbo.decryptValue(empleado.ApellidoMaterno)) as nombreEmpleado
			    FROM tb_RecomendacionesDominios recomendacionDominio
			    INNER JOIN tb_Dominio dominio ON dominio.idDominio = recomendacionDominio.idDominio
			    INNER JOIN tb_RecomendacionesRiesgosDominios riesgoRecoDominio ON riesgoRecoDominio.idRecoDominio = recomendacionDominio.idRecoDominio
			    INNER JOIN tb_CatValores valorRiesgosDominio ON riesgoRecoDominio.idGrupo = valorRiesgosDominio.idGrupo AND riesgoRecoDominio.clave = valorRiesgosDominio.clave
			    INNER JOIN tb_PlanAccionRecomendacionesDominios planRecomendacionDominio ON riesgoRecoDominio.idRecoRiesgoDom = planRecomendacionDominio.idRecoRiesgoDom
			    INNER JOIN tb_RecomendacionesDomEmpleado recomendacionEmpleado ON planRecomendacionDominio.idPlanAccionRecoDom = recomendacionEmpleado.idPlanAccionRecoDom
			    INNER JOIN tb_Empleados empleado ON empleado.idEmpleado = recomendacionEmpleado.idEmpleado 
			    INNER JOIN tb_PlanesAccion planAccion ON planAccion.idPlanAccion =planRecomendacionDominio.idPlanAccion
			    INNER JOIN tb_RecomendacionesNiveles nivelRecomendacion ON nivelRecomendacion.idRecoNivel = recomendacionDominio.idRecoNivel
			    INNER JOIN tb_CatRecomendaciones recomendacion ON recomendacion.idRecomendacion = nivelRecomendacion.idRecomendacion
			    INNER JOIN tb_CatNivelesRecomendacion catNivel ON catNivel.idNivel = nivelRecomendacion.idNivel
			    INNER JOIN tb_RecomendacionesTipoEvento recomendacionEvento ON recomendacion.idRecomendacion = recomendacionEvento.idRecomendacion
			    INNER JOIN tb_CatValores valorTipoEvento ON valorTipoEvento.idGrupo = recomendacionEvento.idGrupo AND valorTipoEvento.clave = recomendacionEvento.clave	
			    WHERE planAccion.idPlanAccion = @idPlanDeAccion AND catNivel.idNivel =@idNivelDePrioridad and recomendacion.idRecomendacion = @idRecomendacionCatalogo
			
        ) AS participantes";

        private const string QRY_OBTENER_PERSONAL_INVOLUCRADO = @"SELECT participantes.IdEmpleado, participantes.nombreEmpleado FROM (
        SELECT DISTINCT empleado.IdEmpleado, 
        (dbo.decryptValue(empleado.nombres) + ' ' + dbo.decryptValue(empleado.ApellidoPaterno) + ' ' + dbo.decryptValue(empleado.ApellidoMaterno)) as nombreEmpleado,
        planAccion.idPlanAccion,
        catNivel.idNivel,
        recomendacion.idRecomendacion,
        planRecomendacionCategoria.idPlanAccionRecoCat AS idPlanAccionRecomendacion
        FROM tb_RecomendacionesCategorias recomendacionCategoria
        INNER JOIN tb_Categoria categoria ON recomendacionCategoria.idCategoria = categoria.idCategoria
        INNER JOIN tb_RecomendacionesRiesgosCategorias riesgosRecoCategoria ON recomendacionCategoria.idRecoCategoria = riesgosRecoCategoria.idRecoCategoria
        INNER JOIN tb_CatValores valorRiesgosCategoria ON riesgosRecoCategoria.idGrupo = valorRiesgosCategoria.idGrupo AND riesgosRecoCategoria.clave = valorRiesgosCategoria.clave
        INNER JOIN tb_PlanAccionRecomendacionesCategorias planRecomendacionCategoria ON riesgosRecoCategoria.idRecoRiesgoCat = planRecomendacionCategoria.idRecoRiesgoCat
        INNER JOIN tb_RecomendacionesCatEmpleado recomendacionEmpleado ON planRecomendacionCategoria.idPlanAccionRecoCat = recomendacionEmpleado.idPlanAccionRecoCat
        INNER JOIN tb_Empleados empleado ON empleado.idEmpleado = recomendacionEmpleado.idEmpleado 
        INNER JOIN tb_PlanesAccion planAccion ON planAccion.idPlanAccion =planRecomendacionCategoria.idPlanAccion
        INNER JOIN tb_RecomendacionesNiveles nivelRecomendacion ON nivelRecomendacion.idRecoNivel = recomendacionCategoria.idRecoNivel
        INNER JOIN tb_CatRecomendaciones recomendacion ON recomendacion.idRecomendacion = nivelRecomendacion.idRecomendacion
        INNER JOIN tb_CatNivelesRecomendacion catNivel ON catNivel.idNivel = nivelRecomendacion.idNivel
        INNER JOIN tb_RecomendacionesTipoEvento recomendacionEvento ON recomendacion.idRecomendacion = recomendacionEvento.idRecomendacion
        INNER JOIN tb_CatValores valorTipoEvento ON valorTipoEvento.idGrupo = recomendacionEvento.idGrupo AND valorTipoEvento.clave = recomendacionEvento.clave
        UNION ALL
        SELECT DISTINCT empleado.IdEmpleado,
        (dbo.decryptValue(empleado.nombres) + ' ' + dbo.decryptValue(empleado.ApellidoPaterno) + ' ' + dbo.decryptValue(empleado.ApellidoMaterno)) as nombreEmpleado,
        planAccion.idPlanAccion,
        catNivel.idNivel,
        recomendacion.idRecomendacion,
        planRecomendacionDominio.idPlanAccionRecoDom AS idPlanAccionRecomendacion
        FROM tb_RecomendacionesDominios recomendacionDominio
        INNER JOIN tb_Dominio dominio ON dominio.idDominio = recomendacionDominio.idDominio
        INNER JOIN tb_RecomendacionesRiesgosDominios riesgoRecoDominio ON riesgoRecoDominio.idRecoDominio = recomendacionDominio.idRecoDominio
        INNER JOIN tb_CatValores valorRiesgosDominio ON riesgoRecoDominio.idGrupo = valorRiesgosDominio.idGrupo AND riesgoRecoDominio.clave = valorRiesgosDominio.clave
        INNER JOIN tb_PlanAccionRecomendacionesDominios planRecomendacionDominio ON riesgoRecoDominio.idRecoRiesgoDom = planRecomendacionDominio.idRecoRiesgoDom
        INNER JOIN tb_RecomendacionesDomEmpleado recomendacionEmpleado ON planRecomendacionDominio.idPlanAccionRecoDom = recomendacionEmpleado.idPlanAccionRecoDom
        INNER JOIN tb_Empleados empleado ON empleado.idEmpleado = recomendacionEmpleado.idEmpleado 
        INNER JOIN tb_PlanesAccion planAccion ON planAccion.idPlanAccion =planRecomendacionDominio.idPlanAccion
        INNER JOIN tb_RecomendacionesNiveles nivelRecomendacion ON nivelRecomendacion.idRecoNivel = recomendacionDominio.idRecoNivel
        INNER JOIN tb_CatRecomendaciones recomendacion ON recomendacion.idRecomendacion = nivelRecomendacion.idRecomendacion
        INNER JOIN tb_CatNivelesRecomendacion catNivel ON catNivel.idNivel = nivelRecomendacion.idNivel
        INNER JOIN tb_RecomendacionesTipoEvento recomendacionEvento ON recomendacion.idRecomendacion = recomendacionEvento.idRecomendacion
        INNER JOIN tb_CatValores valorTipoEvento ON valorTipoEvento.idGrupo = recomendacionEvento.idGrupo AND valorTipoEvento.clave = recomendacionEvento.clave	
        ) AS participantes
        WHERE participantes.idPlanAccion = @idPlanAccion
        AND participantes.idNivel = @idNivel
        AND participantes.idRecomendacion = @idRecomendacion
        AND participantes.idPlanAccionRecomendacion = @idPlanAccionRecomendacion";

        public EntPanelGeneral obtenerCalculoMuestraMinimaAvance(int idEvaluacion, int idAlcance)
        {
            EntPanelGeneral entPanelGeneral = new EntPanelGeneral();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand comQuery = new SqlCommand("Spr_CalcularMuestraMinima", connection);
                    comQuery.CommandType = CommandType.StoredProcedure;
                    comQuery.Parameters.AddWithValue("@idEvaluacion", idEvaluacion);
                    comQuery.Parameters.AddWithValue("@idAlcance", idAlcance);

                    connection.Open();
                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            entPanelGeneral.totalTrabajadores = Convert.ToInt32(dr["totalTrabajadoresG"]);
                            entPanelGeneral.totalTrabajadoresM = Convert.ToInt32(dr["totalTrabajadoresM"]);
                            entPanelGeneral.totalTrabajadoresF = Convert.ToInt32(dr["totalTrabajadoresF"]);
                            entPanelGeneral.porcentajeAvance = Convert.ToInt32(dr["porcentajeActual"]);
                            entPanelGeneral.totalTrabajadores = Convert.ToInt32(dr["porcentajeMinimo"]);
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

            return entPanelGeneral;
        }

        public EntPlanDeAccion generarPlanDeAccion(EntPlanDeAccion solicitud)
        {
            EntPlanDeAccion entPlanDeAccion = null;
            List<EntRecomencionesPlanAccion> recomendaciones = new List<EntRecomencionesPlanAccion>();
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand comQuery = new SqlCommand("Spr_GenerarPlanAccion", connection);
                    comQuery.CommandType = CommandType.StoredProcedure;
                    comQuery.Parameters.AddWithValue("@idEvaluacion", solicitud.idEvaluacion);
                    comQuery.Parameters.AddWithValue("@idAlcance", solicitud.alcancePlanAccion);
                    comQuery.Parameters.AddWithValue("@idTipoPlan", solicitud.tipoDeOpcionPlan);
                    comQuery.CommandTimeout = 0;

                    connection.Open();
                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            if (entPlanDeAccion == null)
                            {
                                entPlanDeAccion = new EntPlanDeAccion();
                                entPlanDeAccion.idPlanDeAccion = Convert.ToInt32(dr["idPlanAccion"]);
                                entPlanDeAccion.codigoPlanAccion = Convert.ToString(dr["codigoPlan"]);
                                entPlanDeAccion.estatusPlan = Convert.ToString(dr["estatusPlan"]);
                                entPlanDeAccion.idEvaluacion = solicitud.idEvaluacion;
                                entPlanDeAccion.alcancePlanAccion = solicitud.alcancePlanAccion;
                                entPlanDeAccion.tipoDeOpcionPlan = solicitud.tipoDeOpcionPlan;
                                entPlanDeAccion.mensaje = Convert.ToString(dr["mensaje"]);
                            }

                            if (string.IsNullOrEmpty(entPlanDeAccion.mensaje))
                            {
                                EntRecomencionesPlanAccion entRecomencionesPlanAccion = new EntRecomencionesPlanAccion();
                                entRecomencionesPlanAccion.idNivelPrioridad = Convert.ToInt32(dr["idNivel"]);
                                entRecomencionesPlanAccion.descNivelPrioridad = Convert.ToString(dr["nivel"]);
                                entRecomencionesPlanAccion.descRecomendacion = Convert.ToString(dr["accion"]);
                                entRecomencionesPlanAccion.descEstatus = Convert.ToString(dr["estatus"]);
                                entRecomencionesPlanAccion.fechaRealizacion = Convert.ToString(dr["fechaRealizacion"]);
                                entRecomencionesPlanAccion.clasificacionPlan = Convert.ToString(dr["clasificacion"]);
                                entRecomencionesPlanAccion.desNivelRiesgo = Convert.ToString(dr["nivelRiesgo"]);
                                entRecomencionesPlanAccion.tipoDeAccion = Convert.ToString(dr["tipoAccion"]);
                                entRecomencionesPlanAccion.idPlanAccionRecomendacion = Convert.ToInt32(dr["idRecomendacionGeneral"]);
                                entRecomencionesPlanAccion.tipoRecomendacion = Convert.ToString(dr["tipoRecomendacion"]);
                                entRecomencionesPlanAccion.idRecomendacionCatalogo = Convert.ToInt32(dr["idRecomendacion"]);
                                recomendaciones.Add(entRecomencionesPlanAccion);
                            }
                        }
                    }

                    if (entPlanDeAccion != null)
                    {
                        entPlanDeAccion.listaDeRecomendaciones = recomendaciones;
                    }
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return entPlanDeAccion;
        }


        public int generaComplementoPlandeAccion(EntPlanDeAccion solicitud)
        {
            int idPlanDeAccion = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    connection.Open();

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return idPlanDeAccion;
        }

        public bool eliminarRecomendacion(int idRecomendacion, string tipoRecomendacion)
        {
            bool resultado = false;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    string update = obtenerQueryBajaRecomendaciones(tipoRecomendacion);
                    SqlCommand comUpdate = new SqlCommand(update, connection);
                    comUpdate.Parameters.Add("@idRecomendacion", SqlDbType.Int);
                    comUpdate.Parameters["@idRecomendacion"].Value = idRecomendacion;

                    connection.Open();

                    int numFilasUpdate = comUpdate.ExecuteNonQuery();

                    resultado = numFilasUpdate > 0;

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

        private string obtenerQueryBajaRecomendaciones(string tipoRecomendacion)
        {
            string query = "";
            switch (tipoRecomendacion)
            {
                case "categoria":
                    query = @"update tb_PlanAccionRecomendacionesCategorias set idGrupo = 12, clave = 0 where idPlanAccionRecoCat = @idRecomendacion";
                    break;
                case "dominio":
                    query = @"update tb_PlanAccionRecomendacionesDominios set idGrupo = 12, clave = 0 where idPlanAccionRecoDom = @idRecomendacion";
                    break;
            }
            return query;
        }

        public bool exitosaBajaPlanAccion(string planAccion, int idEvaluacion)
        {
            bool resultado = false;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    string update = @"update tb_PlanesAccion set idGrupo = 12, clave = 0 where codigoPlan = @codigoPlan and idEvaluacion =  @idEvaluacion";

                    SqlCommand comUpdate = new SqlCommand(update, connection);
                    comUpdate.Parameters.Add("@codigoPlan", SqlDbType.VarChar);
                    comUpdate.Parameters["@codigoPlan"].Value = planAccion;
                    comUpdate.Parameters.Add("@idEvaluacion", SqlDbType.Int);
                    comUpdate.Parameters["@idEvaluacion"].Value = idEvaluacion;

                    connection.Open();

                    int numFilasUpdate = comUpdate.ExecuteNonQuery();

                    resultado = numFilasUpdate > 0;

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

        public List<EntInfoGeneralPlanAccion> obtenerInfoGeneralPlanesAccion(int idEvaluacion, int proceso, int accion)
        {
            EntInfoGeneralPlanAccion infoPlanAccion;
            List<EntInfoGeneralPlanAccion> infoPlanesAccion = new List<EntInfoGeneralPlanAccion>();
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand comQuery = new SqlCommand("Spr_ObtenerPlanAccion", connection);
                    comQuery.CommandType = CommandType.StoredProcedure;
                    comQuery.Parameters.AddWithValue("@identificador", idEvaluacion);
                    comQuery.Parameters.AddWithValue("@tipoProceso", proceso);
                    comQuery.Parameters.AddWithValue("@tipoAccion", accion);

                    connection.Open();
                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            infoPlanAccion = new EntInfoGeneralPlanAccion();
                            infoPlanAccion.idPlanAccion = Convert.ToInt32(dr["idPlanAccion"]);
                            infoPlanAccion.planAccion = Convert.ToString(dr["codigoPlan"]);
                            infoPlanAccion.tipoPlan = Convert.ToString(dr["tipoPlan"]);
                            infoPlanAccion.alcance = Convert.ToString(dr["alcance"]);
                            infoPlanAccion.accionesRecomendadas = Convert.ToInt32(dr["accionesRecomendadas"]);
                            infoPlanAccion.accionesIniciadas = Convert.ToInt32(dr["accionesIniciadas"]);
                            infoPlanAccion.accionesProceso = Convert.ToInt32(dr["accionesProceso"]);
                            infoPlanAccion.accionesFinalizadas = Convert.ToInt32(dr["accionesFinalizadas"]);
                            infoPlanesAccion.Add(infoPlanAccion);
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

            return infoPlanesAccion;
        }

        public List<EntRecomencionesPlanAccion> obtenerDetalleConsultaPlanAccion(int idPlanAccion, int proceso, int accion)
        {
            List<EntRecomencionesPlanAccion> recomendaciones = new List<EntRecomencionesPlanAccion>();
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand comQuery = new SqlCommand("Spr_ObtenerPlanAccion", connection);
                    comQuery.CommandType = CommandType.StoredProcedure;
                    comQuery.Parameters.AddWithValue("@identificador", idPlanAccion);
                    comQuery.Parameters.AddWithValue("@tipoProceso", proceso);
                    comQuery.Parameters.AddWithValue("@tipoAccion", accion);
                    connection.Open();
                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntRecomencionesPlanAccion entRecomencionesPlanAccion = new EntRecomencionesPlanAccion();
                            entRecomencionesPlanAccion.idNivelPrioridad = Convert.ToInt32(dr["idNivel"]);
                            entRecomencionesPlanAccion.descNivelPrioridad = Convert.ToString(dr["nivel"]);
                            entRecomencionesPlanAccion.descRecomendacion = Convert.ToString(dr["accion"]);
                            entRecomencionesPlanAccion.descEstatus = Convert.ToString(dr["estatus"]);
                            entRecomencionesPlanAccion.fechaRealizacion = Convert.ToString(dr["fechaRealizacion"]);
                            entRecomencionesPlanAccion.clasificacionPlan = Convert.ToString(dr["clasificacion"]);
                            entRecomencionesPlanAccion.desNivelRiesgo = Convert.ToString(dr["nivelRiesgo"]);
                            entRecomencionesPlanAccion.tipoDeAccion = Convert.ToString(dr["tipoAccion"]);
                            entRecomencionesPlanAccion.idPlanAccionRecomendacion = Convert.ToInt32(dr["idRecomendacionGeneral"]);
                            entRecomencionesPlanAccion.tipoRecomendacion = Convert.ToString(dr["tipoRecomendacion"]);
                            entRecomencionesPlanAccion.idRecomendacionCatalogo = Convert.ToInt32(dr["idRecomendacion"]);
                            recomendaciones.Add(entRecomencionesPlanAccion);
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
            return recomendaciones;
        }

        public EntPlanDeAccion obtenerInformacionGeneralPlanDeAccion(int idPlanDeAccion)
        {
            EntPlanDeAccion infoPlanAccion = null;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand comQuery = new SqlCommand(QUERY_INFO_PLAN_ACCION, connection);
                    comQuery.Parameters.Add("@idPlanDeAccion", SqlDbType.Int);
                    comQuery.Parameters["@idPlanDeAccion"].Value = idPlanDeAccion;
                    connection.Open();
                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            infoPlanAccion = new EntPlanDeAccion();
                            infoPlanAccion.idPlanDeAccion = Convert.ToInt32(dr["idPlanAccion"]);
                            infoPlanAccion.idEvaluacion = Convert.ToInt32(dr["idEvaluacion"]);
                            infoPlanAccion.alcancePlanAccion = Convert.ToInt32(dr["idAlcance"]);
                            infoPlanAccion.tipoDeOpcionPlan = Convert.ToInt32(dr["idTipoPlan"]);
                            infoPlanAccion.descTipoDeOpcionPlan = Convert.ToString(dr["descTipoPlan"]);
                            infoPlanAccion.codigoPlanAccion = Convert.ToString(dr["codigoPlan"]);
                            infoPlanAccion.estatusPlan = Convert.ToString(dr["estatus"]);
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
            return infoPlanAccion;
        }



        public EntRecomencionesPlanAccion obtenerRecomendacionPlanAccion(EntRecomencionesPlanAccion solicitud)
        {
            EntRecomencionesPlanAccion datosRecomendacion = null;
            EntEmpleado empleado = null;
            try
            {
                string query = validaTablaCategoriaDominio(solicitud.tipoRecomendacion, solicitud.idNivelPrioridad);

                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idPlanDeAccion", SqlDbType.Int);
                    comQuery.Parameters["@idPlanDeAccion"].Value = solicitud.idPlanAccion;
                    comQuery.Parameters.Add("@idRecomendacion", SqlDbType.Int);
                    comQuery.Parameters["@idRecomendacion"].Value = solicitud.idPlanAccionRecomendacion;
                    comQuery.Parameters.Add("@idNivelPrioridad", SqlDbType.Int);
                    comQuery.Parameters["@idNivelPrioridad"].Value = solicitud.idNivelPrioridad;
                    connection.Open();
                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            datosRecomendacion = new EntRecomencionesPlanAccion();

                            datosRecomendacion.idPlanAccion = Convert.ToInt32(dr["idPlanAccion"]);
                            datosRecomendacion.desNivelRiesgo = Convert.ToString(dr["riesgoCategoria"]);
                            datosRecomendacion.idPlanAccionRecomendacion = Convert.ToInt32(dr["idRecomendacion"]);
                            datosRecomendacion.descRecomendacion = Convert.ToString(dr["descRecomendacion"]);
                            datosRecomendacion.descTipoEvento = Convert.ToString(dr["tipoEvento"]);
                            datosRecomendacion.claveTipoEvento = Convert.ToString(dr["claveEvento"]);
                            if (solicitud.idNivelPrioridad < 3)
                            {
                                datosRecomendacion.idDominio = DBNull.Value.Equals(dr["idDominio"]) ? 0 : Convert.ToInt32(dr["idDominio"]);
                                datosRecomendacion.idCategoria = DBNull.Value.Equals(dr["idCategoria"]) ? 0 : Convert.ToInt32(dr["idCategoria"]);
                            }
                            empleado = obtenerTrabajadorAsignado(solicitud, dr);
                            datosRecomendacion.empleado = empleado;
                            datosRecomendacion.trabajadoresAsignados = obtenerTrabajadoresAsignados(solicitud);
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
            return datosRecomendacion;
        }


        private EntEmpleado obtenerTrabajadorAsignado(EntRecomencionesPlanAccion solicitud, SqlDataReader dr)
        {
            EntEmpleado empleado = new EntEmpleado();
            if (solicitud.idNivelPrioridad == 3)
            {
                empleado.IdEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                empleado.nombreCompletoEmpleado = Convert.ToString(dr["nombreEmpleado"]);
            }
            return empleado;
        }
        private List<EntEmpleado> obtenerTrabajadoresAsignados(EntRecomencionesPlanAccion solicitud)
        {
            List<EntEmpleado> trabajadores = new List<EntEmpleado>();
            EntEmpleado empleado = null;
            if (solicitud.idNivelPrioridad < 3)
            {
                try
                {
                    var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        SqlCommand comQuery = new SqlCommand(QUERY_OBTENER_TRABAJADORES_ASIGNADOS, connection);
                        comQuery.Parameters.Add("@idPlanDeAccion", SqlDbType.Int);
                        comQuery.Parameters["@idPlanDeAccion"].Value = solicitud.idPlanAccion;
                        comQuery.Parameters.Add("@idNivelDePrioridad", SqlDbType.Int);
                        comQuery.Parameters["@idNivelDePrioridad"].Value = solicitud.idNivelPrioridad;
                        comQuery.Parameters.Add("@idRecomendacionCatalogo", SqlDbType.Int);
                        comQuery.Parameters["@idRecomendacionCatalogo"].Value = solicitud.idRecomendacionCatalogo;
                        connection.Open();
                        SqlDataReader dr = comQuery.ExecuteReader();

                        if (dr != null && dr.HasRows)
                        {
                            while (dr.Read())
                            {
                                empleado = new EntEmpleado();
                                empleado.IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]);
                                empleado.nombres = empleado.nombreCompletoEmpleado = Convert.ToString(dr["nombreEmpleado"]);
                                trabajadores.Add(empleado);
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
            }
            return trabajadores;
        }



        private string validaTablaCategoriaDominio(string tipoRecomendacion, int idNivelPrioridad)
        {
            string query = "";
            switch (idNivelPrioridad)
            {
                case 3:
                    if ("categoria".Equals(tipoRecomendacion))
                    {
                        query = QUERY_INFO_RECOMENDACION_CATEGORIA;
                    }
                    else if ("dominio".Equals(tipoRecomendacion))
                    {
                        query = QUERY_INFO_RECOMENDACION_DOMINIO;
                    }
                    break;
                case 1:
                case 2:
                    if ("categoria".Equals(tipoRecomendacion))
                    {
                        query = QUERY_INFO_CATEGORIA_NIVEL_1_2;
                    }
                    else if ("dominio".Equals(tipoRecomendacion))
                    {
                        query = QUERY_INFO_DOMINIO_NIVEL_1_2;
                    }
                    break;
            }
            return query;



        }

        public byte[] obtenerLogoEmpresaPorIdPlan(int idPlanAccion)
        {
            byte[] logo = new byte[] { };

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT empresa.PathLogo AS logo FROM tb_PlanesAccion planAccion
                    INNER JOIN tb_Evaluaciones evaluacion ON planAccion.idEvaluacion = evaluacion.idEvaluacion
                    INNER JOIN tb_Empresas empresa ON evaluacion.idEmpresa = empresa.IdEmpresa
                    WHERE planAccion.idPlanAccion = @idPlanAccion";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idPlanAccion", SqlDbType.Int);
                    comQuery.Parameters["@idPlanAccion"].Value = idPlanAccion;

                    connection.Open();

                    logo = (byte[])comQuery.ExecuteScalar();

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return logo;
        }

        public List<EntEmpleado> obtenerPersonalInvolucrado(EntRecomencionesPlanAccion solicitud)
        {
            List<EntEmpleado> empleados = new List<EntEmpleado>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand comQuery = new SqlCommand(QRY_OBTENER_PERSONAL_INVOLUCRADO, connection);
                    comQuery.Parameters.Add("@idPlanAccion", SqlDbType.Int);
                    comQuery.Parameters["@idPlanAccion"].Value = solicitud.idPlanAccion;
                    comQuery.Parameters.Add("@idNivel", SqlDbType.Int);
                    comQuery.Parameters["@idNivel"].Value = solicitud.idNivelPrioridad;
                    comQuery.Parameters.Add("@idRecomendacion", SqlDbType.Int);
                    comQuery.Parameters["@idRecomendacion"].Value = solicitud.idRecomendacionCatalogo;
                    comQuery.Parameters.Add("@idPlanAccionRecomendacion", SqlDbType.Int);
                    comQuery.Parameters["@idPlanAccionRecomendacion"].Value = solicitud.idPlanAccionRecomendacion;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntEmpleado empleado = new EntEmpleado();
                            empleado.IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]);
                            empleado.nombres = empleado.nombreCompletoEmpleado = Convert.ToString(dr["nombreEmpleado"]);

                            empleados.Add(empleado);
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

            return empleados;
        }
    }
}
