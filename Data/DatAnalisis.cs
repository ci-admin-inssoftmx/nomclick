using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using com.inssoftmx.Entity;

namespace com.inssoftmx.Data
{
    public class DatAnalisis
    {
        /// <summary>
        /// Variable de log.
        /// </summary>
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Medoto que permite recuperar las opciones para los valores a mostrar en la seccion de diagnostico.
        /// </summary>
        /// <param name="idEvaluacion">Indentificador de la evaluacion.</param>
        /// <param name="valor">Indentificador de la opcion del valor.</param>
        /// <param name="clasificacion">Indentificador de la opcion de clasificacion.</param>
        /// <returns>Conjunto de trabajadores con diagnostico.</returns>
        public List<EntDiagnostico> obtenerEmpleadosDiagnostico(int idEvaluacion, int valor, int clasificacion)
        {
            List<EntDiagnostico> diagnosticos = new List<EntDiagnostico>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT trabajador.idEmpleado, 
                        trabajador.idEmpresa, 
                        trabajador.noColaborador, 
                        trabajador.nombre, 
                        trabajador.apellidoPaterno,
                        trabajador.apellidoMaterno,
                        trabajador.resultadoATS,
                        trabajador.resultadoFRP,
                        (SELECT catValor.valor FROM tb_CatValores catValor 
                        WHERE catValor.idGrupo = 26 AND catValor.clave = trabajador.diagnostico) AS diagnostico
                        FROM (SELECT envio.idEvaluacion,
                        {0}
                        empleado.idEmpleado, 
                        empleado.idEmpresa, 
                        empleado.noColaborador, 
                        dbo.decryptValue(empleado.nombres) AS nombre, 
                        dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno,
                        dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno,
                        valResATS.clave AS claveResultadoATS,
                        valResATS.valor AS resultadoATS,
                        calFRP.clave AS claveResultadoFRP,
                        calFRP.valor AS resultadoFRP,
                        CASE 
                        WHEN valResATS.clave IS NULL AND calFRP.clave IS NOT NULL THEN -1
                        WHEN valResATS.clave IS NULL AND calFRP.clave IS NULL THEN 2
                        {1}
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
                        INNER JOIN tb_EmpleadoCentroDeTrabajo emct ON empleado.IdEmpleado = emct.idEmpleado
                        INNER JOIN tb_CentroDeTrabajo ct ON emct.idCentroDeTrabajo = ct.idCentroDeTrabajo
                        INNER JOIN tb_EnvioCuestionarios envio ON empleado.IdEmpleado = envio.idEmpleado 
                        INNER JOIN tb_Evaluaciones eva ON envio.idEvaluacion = eva.idEvaluacion AND eva.idCentroDeTrabajo = ct.idCentroDeTrabajo
                        {2}
                        LEFT JOIN tb_ResultadoGuia resGuia ON envio.idEnvio = resGuia.idEnvio
                        LEFT JOIN tb_CatValores valResATS ON resGuia.idGrupo = valResATS.idGrupo AND resGuia.clave = valResATS.clave
                        LEFT JOIN (SELECT calificacion.idEnvio, valResFRP.clave, valResFRP.valor FROM tb_Calificacion calificacion
                        INNER JOIN tb_RangosGeneral rangoGeneral ON calificacion.idRangosGenerales = rangoGeneral.idRangoGeneral AND rangoGeneral.clave = 3
                        INNER JOIN tb_CatValores valRanGen ON rangoGeneral.idGrupo = valRanGen.idGrupo AND rangoGeneral.clave = valRanGen.clave
                        INNER JOIN tb_RangoNivel rangoNivel ON rangoGeneral.idRangoNivel = rangoNivel.idRangoNivel
                        INNER JOIN tb_CatValores valResFRP ON rangoNivel.idGrupo = valResFRP.idGrupo AND rangoNivel.clave = valResFRP.clave) calFRP ON envio.idEnvio = calFRP.idEnvio) trabajador
                        WHERE trabajador.idEvaluacion = @idEvaluacion
                        AND trabajador.diagnostico > -1 ";

                    switch(valor) {
	                    case 1:
                            query = string.Format(query, "egr.idGuia,", "WHEN valResATS.clave = 2 AND egr.idGuia = 1 THEN 2", 
                                "LEFT JOIN tb_EvaluacionGuiasReferencia egr ON envio.idEvaluacion = egr.idEvaluacion");
                            query += @"AND trabajador.idGuia = @valor 
                                       AND trabajador.claveResultadoATS IS NOT NULL ";


                            if (clasificacion > 0) {
                                query += "AND trabajador.claveResultadoATS = @clasificacion ";
		                    }
	                    break;
	                    case 2:
	                    case 3:
                            query = string.Format(query, "egr.idGuia,", "",
                                "LEFT JOIN tb_EvaluacionGuiasReferencia egr ON envio.idEvaluacion = egr.idEvaluacion");
                            query += @"AND trabajador.idGuia = @valor 
                                       AND trabajador.claveResultadoATS IS NOT NULL 
                                       AND trabajador.claveResultadoFRP IS NOT NULL ";
		
		                    if (clasificacion > 0) {
                                query += "AND trabajador.claveResultadoFRP = @clasificacion ";
		                    }
	                    break;
                        case 4:
                            query = string.Format(query, "", "", "");

                            if (clasificacion > 0)
                            {
                                query += "AND trabajador.diagnostico = @clasificacion ";
                            }
                        break;
                    }

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEvaluacion", SqlDbType.Int);
                    comQuery.Parameters["@idEvaluacion"].Value = idEvaluacion;
                    comQuery.Parameters.Add("@valor", SqlDbType.Int);
                    comQuery.Parameters["@valor"].Value = valor;
                    comQuery.Parameters.Add("@clasificacion", SqlDbType.Int);
                    comQuery.Parameters["@clasificacion"].Value = clasificacion;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntDiagnostico diagnostico = new EntDiagnostico();

                            diagnostico.empleado = new EntEmpleado();
                            diagnostico.empleado.Empresa = new EntEmpresas();
                            diagnostico.empleado.Empresa.IdEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                            diagnostico.empleado.IdEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                            diagnostico.empleado.NoColaborador = Convert.ToString(dr["noColaborador"]);
                            diagnostico.empleado.Nombres = Convert.ToString(dr["nombre"]);
                            diagnostico.empleado.apellidoPaterno = Convert.ToString(dr["apellidoPaterno"]);
                            diagnostico.empleado.apellidoMaterno = Convert.ToString(dr["apellidoMaterno"]);
                            diagnostico.resultadoATS = Convert.ToString(dr["resultadoATS"]);
                            diagnostico.resultadoFRP = Convert.ToString(dr["resultadoFRP"]);
                            diagnostico.diagnostico = Convert.ToString(dr["diagnostico"]);

                            diagnosticos.Add(diagnostico);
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

            return diagnosticos;
        }
    }
}
