using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using com.inssoftmx.Utils;
using com.inssoftmx.Entity.CarpetaDigital;

namespace com.inssoftmx.Data

{
    public class DatCarpetaDigital
    {
        public InfoCarpetaDigital obtenerInformacionCarpetaDigital(int idEmpresa, int alcance, int tipoReporte, string idCentroTrabajo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ObtenerReporteCarpetaDigital", connection);
                    com.CommandTimeout = 140;
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@idEmpresa", idEmpresa);
                    com.Parameters.AddWithValue("@idCentrosDeTrabajo", idCentroTrabajo);
                    com.Parameters.AddWithValue("@alcance", alcance);
                    com.Parameters.AddWithValue("@tipoReporte", tipoReporte);

                    com.CommandType = System.Data.CommandType.StoredProcedure;

                    // Create output parameter. "-1" is used for nvarchar(max)
                    com.Parameters.Add(@"result", SqlDbType.NVarChar, -1).Direction = ParameterDirection.Output;
                    connection.Open();
                    // Execute the command
                    com.ExecuteNonQuery();
                    connection.Close();
                    // Get the values
                    string jsonn = com.Parameters[@"result"].Value.ToString();

                    return JsonTo.entidad<InfoCarpetaDigital>(jsonn);

                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            //return JsonTo.entidad<InfoCarpetaDigital>(json);

        }
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private const string QUERY_TRABAJADORES_ACTIVO = @"SELECT COUNT(*) FROM tb_Empleados empleado
INNER JOIN tb_AccesoUsuariosColaborador col ON col.IdEmpleado = empleado.IdEmpleado 
INNER JOIN  tb_EmpleadoCentroDeTrabajo empCent ON empCent.idEmpleado =  empleado.IdEmpleado 
AND empCent.clave='1' AND empCent.idCentroDeTrabajo IN {0} WHERE empleado.Estatus = 1";


        private const string QUERY_OBTENER_INFORMACION_GENERAL_EXCEL = @"SELECT 
        (SELECT emp.DescEmpresa  FROM tb_Empresas emp WHERE emp.IdEmpresa = 
        (SELECT emp.IdEmpresaPadre FROM tb_Empresas emp WHERE emp.IdEmpresa = empresa.IdEmpresa)) empresaPadre,
        empresa.IdEmpresa, 
        empresa.DescEmpresa, 
        centro.idCentroDeTrabajo, 
        centro.nombre nombreCentro
        FROM tb_Empresas empresa
        INNER join tb_CentroDeTrabajo centro ON centro.idEmpresa = empresa.IdEmpresa
        AND centro.idCentroDeTrabajo = @idCentroDeTrabajo
        WHERE empresa.Estatus =  1
        AND empresa.IdEmpresa =@idEmpresa";

        public int obtenertrabajadoresActivos(EntResumenEjecutivo solicitud)
        {
            int activos = 0;
            try
            {
                string query = obtenerQueryCentrosDeTrabajo(solicitud);

                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand comQuery = new SqlCommand(query, connection);

                    connection.Open();
                    activos = (int)comQuery.ExecuteScalar();
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            return activos;
        }



        public EntResumenEjecutivo obtenerInformacionGeneralExcel(EntResumenEjecutivo solicitud)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand comQuery = new SqlCommand(QUERY_OBTENER_INFORMACION_GENERAL_EXCEL, connection);
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = solicitud.resumenCentroDeTrabajo.idCentroDeTrabajo;
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = solicitud.resumenEmpresa.IdEmpresa;
                    connection.Open();
                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            solicitud.resumenEmpresa.DescEmpresa = obtenerNombreEmpresaPadre(dr);
                            solicitud.resumenEmpresa.DescSubEmpresa = obtenerStringReader(dr, "DescEmpresa");
                            solicitud.resumenCentroDeTrabajo.nombre = obtenerStringReader(dr, "nombreCentro");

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
            return solicitud;
        }






        private string obtenerNombreEmpresaPadre(SqlDataReader dr)
        {
            string empresaPadre = obtenerStringReader(dr, "empresaPadre");
            string subEmpresa = obtenerStringReader(dr, "DescEmpresa");
            return !string.IsNullOrEmpty(empresaPadre) ? empresaPadre : subEmpresa;



        }
        private string obtenerStringReader(SqlDataReader dr, string clave)
        {
            return DBNull.Value.Equals(dr[clave]) ? "" : Convert.ToString(dr[clave]);
        }

        private int obtenerIntReader(SqlDataReader dr, string clave)
        {
            return DBNull.Value.Equals(dr[clave]) ? 0 : Convert.ToInt32(dr[clave]);
        }


        private string obtenerQueryCentrosDeTrabajo(EntResumenEjecutivo solicitud)
        {

            StringBuilder queryBuilder = new StringBuilder();
            string query = "";
            if (solicitud.listaCentrosDeTrabajo.Count > 0)
            {

                queryBuilder.Append("(");
                foreach (EntCentroDeTrabajo centro in solicitud.listaCentrosDeTrabajo)
                {
                    queryBuilder.Append(Convert.ToString(centro.idCentroDeTrabajo));
                    queryBuilder.Append(",");
                }
                queryBuilder.Append("0)");
                query = string.Format(QUERY_TRABAJADORES_ACTIVO, queryBuilder.ToString());
            }

            return query;
        }


        private string obtenerQueryCentrosDeTrabajoResumen(EntResumenEjecutivo solicitud)
        {

            StringBuilder queryBuilder = new StringBuilder();
            string query = "";
            if (solicitud.listaCentrosDeTrabajo.Count > 0)
            {

                foreach (EntCentroDeTrabajo centro in solicitud.listaCentrosDeTrabajo)
                {
                    queryBuilder.Append(Convert.ToString(centro.idCentroDeTrabajo));
                    queryBuilder.Append(",");
                }
                queryBuilder.Append("0");
                query = string.Format(QUERY_TRABAJADORES_ACTIVO, queryBuilder.ToString());
            }
            return queryBuilder.ToString();
        }


        public EntResumenEjecutivo obtenerReporteResumenEjecutivo(EntResumenEjecutivo solicitud)
        {
            try
            {
                List<string> evaluadosAts = new List<string>();
                List<string> evaluadosFrp = new List<string>();
                string query = obtenerQueryCentrosDeTrabajoResumen(solicitud);
                solicitud.informacionResumenEjecutivo = new List<EntInfoResumenEjecutivo>();
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand comQuery = new SqlCommand("Spr_ObtenerReporteResumenEjecutivo", connection);
                    comQuery.CommandType = CommandType.StoredProcedure;
                    comQuery.Parameters.AddWithValue("@idEmpresa", solicitud.resumenEmpresa.IdEmpresa);
                    comQuery.Parameters.AddWithValue("@queryIn", query);
                    comQuery.Parameters.AddWithValue("@alcance", solicitud.alcance.clave);

                    connection.Open();
                    SqlDataReader dr = comQuery.ExecuteReader();
                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            solicitud.informacionResumenEjecutivo.Add(obtenerResumenEjecutivo(dr));

                            if (!trabajadorEvaluado(dr, "resultadoATS", evaluadosAts))
                            {
                                evaluadosAts.Add(obtenerStringReader(dr, "noTrabajador") + "-" + obtenerStringReader(dr, "centroTrabajo"));
                            }

                            if (!trabajadorEvaluado(dr, "resultadoFRP", evaluadosFrp))
                            {
                                evaluadosFrp.Add(obtenerStringReader(dr, "noTrabajador") + "-" + obtenerStringReader(dr, "centroTrabajo"));
                            }

                        }
                    }
                    solicitud.trabajadoresEvaluadosATS = evaluadosAts.Count;
                    solicitud.trabajadoresEvaluadosFRP = evaluadosFrp.Count;
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return solicitud;
        }


        public EntInfoResumenEjecutivo obtenerResumenEjecutivo(SqlDataReader dr)
        {
            EntInfoResumenEjecutivo entInfoResumenEjecutivo = new EntInfoResumenEjecutivo();
            entInfoResumenEjecutivo.empleado = new EntEmpleado();
            entInfoResumenEjecutivo.empleado.NoColaborador = obtenerStringReader(dr, "noTrabajador");
            entInfoResumenEjecutivo.empleado.Nombres = obtenerStringReader(dr, "nombre");
            entInfoResumenEjecutivo.empleado.ApellidoPaterno = obtenerStringReader(dr, "apellidoPaterno");
            entInfoResumenEjecutivo.empleado.ApellidoMaterno = obtenerStringReader(dr, "apellidoMaterno");
            entInfoResumenEjecutivo.empleado.descGenero = obtenerStringReader(dr, "genero");

            entInfoResumenEjecutivo.empleado.Empresa = new EntEmpresas();
            entInfoResumenEjecutivo.empleado.Empresa.DescEmpresa = obtenerStringReader(dr, "DescEmpresa");
            entInfoResumenEjecutivo.empleado.Empresa.DescSubEmpresa = "";


            entInfoResumenEjecutivo.descCentroDeTrabajo = obtenerStringReader(dr, "centroTrabajo");
            entInfoResumenEjecutivo.descCicloEvaluacion = obtenerStringReader(dr, "cicloEvaluacion");
            entInfoResumenEjecutivo.descResultadoATS = obtenerStringReader(dr, "resultadoATS");
            entInfoResumenEjecutivo.descResultadoFRP = obtenerStringReader(dr, "resultadoFRP");
            entInfoResumenEjecutivo.descripcionTipoFRP = obtenerStringReader(dr, "tipo");
            entInfoResumenEjecutivo.descripcionCatDominio = obtenerStringReader(dr, "tipoDesc");
            entInfoResumenEjecutivo.calificacion = obtenerStringReader(dr, "calificacion");
            entInfoResumenEjecutivo.fechaTerminacion = obtenerStringReader(dr, "fechaResolucion");
            return entInfoResumenEjecutivo;
        }


        private bool trabajadorEvaluado(SqlDataReader dr, string resultado, List<string> evaluados)
        {
            bool sumarColaborador = false;
            string noColaborador = obtenerStringReader(dr, "noTrabajador") + "-" + obtenerStringReader(dr, "centroTrabajo");
            string resultadoGuia = obtenerStringReader(dr, resultado);

            if (!string.IsNullOrEmpty(noColaborador) && !string.IsNullOrEmpty(resultadoGuia))
            {

                foreach (string colaborador in evaluados)
                {
                    if (colaborador.Equals(noColaborador))
                    {
                        sumarColaborador = true;
                    }
                }
            }
            else if (string.IsNullOrEmpty(resultadoGuia))
            {

                sumarColaborador = true;
            }
            else {
                sumarColaborador = false;
            }

            return sumarColaborador;
        }

        /// <summary>
        /// Recupera la informacion del reporte en formato json.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <param name="idCentroTrabajo">Conjunto de centros de trabajo separados por comas.</param>
        /// <param name="alcance">Identificador del alcance, 1 = total, 2 = muestra.</param>
        /// <param name="tipoReporte">Identificador del reporte, 1 = ejecutivo, 2 = evidencias.</param>
        /// <returns>JSON con la informacion del reporte.</returns>
        public string obtenerInfoReporteEvidencias(int idEmpresa, string idCentroTrabajo, int alcance, int tipoReporte)
        {
            string json = string.Empty;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ObtenerReporteCarpetaDigital", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@idEmpresa", idEmpresa);
                    com.Parameters.AddWithValue("@idCentrosDeTrabajo", idCentroTrabajo);
                    com.Parameters.AddWithValue("@alcance", alcance);
                    com.Parameters.AddWithValue("@tipoReporte", tipoReporte);
                    com.CommandTimeout = 0;

                    com.CommandType = CommandType.StoredProcedure;

                    // Create output parameter. "-1" is used for nvarchar(max)
                    com.Parameters.Add(@"result", SqlDbType.NVarChar, -1).Direction = ParameterDirection.Output;
                    connection.Open();
                    // Execute the command
                    com.ExecuteNonQuery();
                    connection.Close();
                    // Get the values
                    json = com.Parameters[@"result"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return json;
        }
    }
}
