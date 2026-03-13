using System;
using com.inssoftmx.Entity;
using System.Data;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace com.inssoftmx.Data
{
    public class DatPoliticas
    {
        /// <summary>
        /// Variable de log.
        /// </summary>
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private string queryGeneral = @"SELECT doComp.idDoComp, 
                        CONCAT(ISNULL(lectura.conteo, 0), '/', ISNULL(poblacion.conteo, 0)) AS estadisticaLectura, 
                        doComp.nombreDoc, doComp.idTipoDoc, tipoDoc.descripcion,
                        doComp.fechaVigor, doComp.fechaVigencia, doComp.obligatorio,
                        doComp.idEmpresa, ISNULL(doComp.idCentroDeTrabajo, 0) AS idCentroDeTrabajo, 
                        {0}
                        doComp.idEstatusDoc, estatusDoc.descripcion AS stDescripcion, cvEstatus.valor estatus,
                        CASE WHEN CAST(GETDATE() AS DATE) < CAST(doComp.fechaVigor AS DATE) THEN 'EN REVISIÓN'
                        WHEN CAST(GETDATE() AS DATE) BETWEEN CAST(doComp.fechaVigor AS DATE) AND CAST(doComp.fechaVigencia AS DATE) OR doComp.idGrupo = 30 AND doComp.clave = 1 THEN 'PUBLICADO'
                        WHEN CAST(GETDATE() AS DATE) > CAST(doComp.fechaVigencia AS DATE) THEN 'CADUCADO' END AS estatusProceso
                        FROM tb_DocumentosComplementarios doComp
                        INNER JOIN tb_CatTiposDoc tipoDoc ON doComp.idTipoDoc = tipoDoc.idTipoDoc
                        INNER JOIN tb_CatEstatusProcesoDoc estatusDoc ON doComp.idEstatusDoc = estatusDoc.idEstatusDoc
                        INNER JOIN tb_Empresas empresa ON doComp.idEmpresa = empresa.idEmpresa
                        {1}
                        INNER JOIN tb_CatValores cvEstatus on doComp.idGrupo = cvEstatus.idGrupo AND doComp.clave = cvEstatus.clave
                        LEFT JOIN(SELECT COUNT(*) AS conteo FROM tb_Empleados empleadoP
                        INNER JOIN tb_AccesoUsuariosColaborador trabajadorP ON empleadoP.IdEmpleado = trabajadorP.IdEmpleado AND empleadoP.Estatus = 1
                        INNER JOIN tb_Empresas empresaP ON empleadoP.IdEmpresa = empresaP.idEmpresa AND empresaP.IdEmpresa = @idEmpresa
                        INNER JOIN tb_EmpleadoCentroDeTrabajo ectP ON empleadoP.idEmpleado = ectP.idEmpleado AND ectP.clave='1'
                        INNER JOIN tb_CentroDeTrabajo ctP ON ectP.idCentroDeTrabajo = ctP.idCentroDeTrabajo AND ctP.idCentroDeTrabajo = @idCentroDeTrabajo
                        ) poblacion ON poblacion.conteo > 0
                        LEFT JOIN (SELECT COUNT(*) AS conteo, bitaDoc.idDoComp FROM tb_BitacoraDoc bitaDoc
                        INNER JOIN tb_AccesoUsuariosColaborador trabajadorL ON bitaDoc.idEmpleado = trabajadorL.IdEmpleado
                        INNER JOIN tb_Empleados empleadoL ON bitaDoc.idEmpleado = empleadoL.IdEmpleado AND empleadoL.Estatus = 1
                        INNER JOIN tb_Empresas empresaL ON empleadoL.IdEmpresa = empresaL.idEmpresa AND empresaL.IdEmpresa = @idEmpresa
                        INNER JOIN tb_EmpleadoCentroDeTrabajo ectL ON empleadoL.idEmpleado = ectL.idEmpleado AND ectL.clave='1' AND ectL.idCentroDeTrabajo = @idCentroDeTrabajo 
                        GROUP BY bitaDoc.idDoComp) lectura ON lectura.idDoComp = doComp.idDoComp AND poblacion.conteo > 0
                        {2}";

        public List<EntTipoComunicado> cargaTipoComunicado()
        {
            List<EntTipoComunicado> lstTipoComunicado = new List<EntTipoComunicado>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT tiposDoc.idTipoDoc, tiposDoc.descripcion
                        FROM tb_catTiposDoc tiposDoc";

                    SqlCommand comQuery = new SqlCommand(query, connection);

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntTipoComunicado entTipoComunicado = new EntTipoComunicado();
                            entTipoComunicado.idTipoDoc = Convert.ToInt32(dr["idTipoDoc"]);
                            entTipoComunicado.descDoc = Convert.ToString(dr["descripcion"]);

                            lstTipoComunicado.Add(entTipoComunicado);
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

            return lstTipoComunicado;
        }

        public List<EntEstatusProceso> cargarEstatusProcesos()
        {
            List<EntEstatusProceso> estatus = new List<EntEstatusProceso>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT estado.idEstatusDoc, estado.descripcion
                        FROM tb_CatEstatusProcesoDoc estado";

                    SqlCommand comQuery = new SqlCommand(query, connection);

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntEstatusProceso estado = new EntEstatusProceso();
                            estado.idEstatusDoc = Convert.ToInt32(dr["idEstatusDoc"]);
                            estado.descripcion = Convert.ToString(dr["descripcion"]);

                            estatus.Add(estado);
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

            return estatus;
        }

        public int guardaPolitica(EntPoliticas entPoliticas)
        {
            int resultado = 0;

            try
            {
                resultado = conteoDocs(entPoliticas);

                if (resultado > 0)
                {
                    var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string insert = @"INSERT INTO tb_DocumentosComplementarios 
                        VALUES(@nombreDoc, @idTipoDoc, @fechaVigor, @fechaVigencia, @obligatorio,
                        @idEmpresa, @idCentroDeTrabajo, @docBinario, @idEstatusDoc, @idGrupo, @clave)";

                        SqlCommand comInsert = new SqlCommand(insert, connection);
                        comInsert.Parameters.Add("@nombreDoc", SqlDbType.NVarChar);
                        comInsert.Parameters["@nombreDoc"].Value = entPoliticas.nombreDoc;
                        comInsert.Parameters.Add("@idTipoDoc", SqlDbType.Int);
                        comInsert.Parameters["@idTipoDoc"].Value = entPoliticas.entTipoComunicado.idTipoDoc;
                        comInsert.Parameters.Add("@fechaVigor", SqlDbType.Date);
                        comInsert.Parameters["@fechaVigor"].Value = entPoliticas.fechaVigor;
                        comInsert.Parameters.Add("@fechaVigencia", SqlDbType.Date);
                        comInsert.Parameters["@fechaVigencia"].Value = entPoliticas.fechaVigencia;
                        comInsert.Parameters.Add("@obligatorio", SqlDbType.Int);
                        comInsert.Parameters["@obligatorio"].Value = entPoliticas.obligatorio;
                        comInsert.Parameters.Add("@idEmpresa", SqlDbType.Int);
                        comInsert.Parameters["@idEmpresa"].Value = entPoliticas.idEmpresa;
                        comInsert.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                        comInsert.Parameters["@idCentroDeTrabajo"].Value = (entPoliticas.idCentroDeTrabajo > 0 ? entPoliticas.idCentroDeTrabajo : Convert.DBNull);
                        comInsert.Parameters.Add("@docBinario", SqlDbType.VarBinary);
                        comInsert.Parameters["@docBinario"].Value = entPoliticas.docBinario;
                        comInsert.Parameters.Add("@idEstatusDoc", SqlDbType.Int);
                        comInsert.Parameters["@idEstatusDoc"].Value = entPoliticas.entEstatusProceso.idEstatusDoc;
                        comInsert.Parameters.Add("@idGrupo", SqlDbType.Int);
                        comInsert.Parameters["@idGrupo"].Value = 12;
                        comInsert.Parameters.Add("@clave", SqlDbType.NVarChar);
                        comInsert.Parameters["@clave"].Value = "1";

                        connection.Open();

                        resultado = comInsert.ExecuteNonQuery();

                        connection.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return resultado;
        }

        private int conteoDocs(EntPoliticas entPolitica)
        {
            int resultado = 0;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT CASE WHEN COUNT(*) < 
                        (SELECT cvLimite.valor FROM tb_CatValores cvLimite WHERE cvLimite.idGrupo = 34 AND cvLimite.clave = 1)
                        THEN 1 ELSE -1 END 
                        FROM tb_DocumentosComplementarios doComp
                        WHERE doComp.clave = 1
                        AND doComp.idTipoDoc = @idTipoDoc 
                        AND doComp.idEmpresa = @idEmpresa 
                        {0}";

                    if (entPolitica.idCentroDeTrabajo > 0)
                    {
                        query = string.Format(query, "AND doComp.idCentroDeTrabajo = @idCentroDeTrabajo");
                    } else
                    {
                        query = string.Format(query, "");
                    }

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idTipoDoc", SqlDbType.Int);
                    comQuery.Parameters["@idTipoDoc"].Value = entPolitica.entTipoComunicado.idTipoDoc;
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = entPolitica.idEmpresa;
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = entPolitica.idCentroDeTrabajo;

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

        public List<EntPoliticas> obtenerPoliticasConsulta(EntPoliticas entPoliticas)
        {
            List<EntPoliticas> documentos = new List<EntPoliticas>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "";

                    if (entPoliticas != null && entPoliticas.idCentroDeTrabajo > 0)
                    {
                        query = string.Format(queryGeneral,
                            "",
                            "FULL OUTER JOIN tb_CentroDeTrabajo ct ON doComp.idCentroDeTrabajo = ct.idCentroDeTrabajo",
                            @"WHERE (doComp.idGrupo = 12 OR doComp.idGrupo = 30 AND doComp.clave = 1)
                            AND (doComp.idEmpresa = (SELECT IdEmpresaPadre FROM tb_Empresas empresa WHERE empresa.IdEmpresa = @idEmpresa) AND doComp.idCentroDeTrabajo IS NULL OR doComp.idGrupo = 30 AND doComp.clave = 1
                            OR doComp.idEmpresa = @idEmpresa AND doComp.idCentroDeTrabajo = @idCentroDeTrabajo OR doComp.idEmpresa = @idEmpresa AND doComp.idCentroDeTrabajo IS NULL)");
                    } else
                    {
                        query = string.Format(queryGeneral, "", "",
                            @"WHERE (doComp.idGrupo = 12 OR doComp.idGrupo = 30 AND doComp.clave = 1)
                            AND (doComp.idEmpresa = (SELECT IdEmpresaPadre FROM tb_Empresas empresa WHERE empresa.IdEmpresa = @idEmpresa) AND doComp.idCentroDeTrabajo IS NULL OR doComp.idGrupo = 30 AND doComp.clave = 1
                            OR doComp.idEmpresa = @idEmpresa AND doComp.idCentroDeTrabajo = @idCentroDeTrabajo OR doComp.idEmpresa = @idEmpresa AND doComp.idCentroDeTrabajo IS NULL)");
                    }

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = entPoliticas.idEmpresa;
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = (entPoliticas.idCentroDeTrabajo > 0 ? entPoliticas.idCentroDeTrabajo : Convert.DBNull);

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntPoliticas doc = new EntPoliticas();
                            doc.idDoComp = Convert.ToInt32(dr["idDoComp"]);
                            doc.estadisticaLectura = Convert.ToString(dr["estadisticaLectura"]);
                            doc.nombreDoc = Convert.ToString(dr["nombreDoc"]);
                            EntTipoComunicado entTipoComunicado = new EntTipoComunicado();
                            entTipoComunicado.idTipoDoc = Convert.ToInt32(dr["idTipoDoc"]);
                            entTipoComunicado.descDoc = Convert.ToString(dr["descripcion"]);
                            doc.entTipoComunicado = entTipoComunicado;
                            doc.fechaVigor = Convert.ToDateTime(dr["fechaVigor"]).ToString("dd/MM/yyyy");
                            doc.fechaVigencia = Convert.ToDateTime(dr["fechaVigencia"]).ToString("dd/MM/yyyy");
                            doc.obligatorio = Convert.ToInt32(dr["obligatorio"]);
                            doc.idEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                            doc.idCentroDeTrabajo = Convert.ToInt32(dr["idCentroDeTrabajo"]);
                            EntEstatusProceso entEstatusProceso = new EntEstatusProceso();
                            entEstatusProceso.idEstatusDoc = Convert.ToInt32(dr["idEstatusDoc"]);
                            entEstatusProceso.descripcion = Convert.ToString(dr["descripcion"]);
                            doc.entEstatusProceso = entEstatusProceso;
                            doc.estatus = Convert.ToString(dr["estatus"]);
                            doc.estatusProceso = Convert.ToString(dr["estatusProceso"]);

                            documentos.Add(doc);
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

            return documentos;
        }

        public List<EntPoliticas> obtenerPoliticasModificacion(EntPoliticas entPoliticas)
        {
            List<EntPoliticas> documentos = new List<EntPoliticas>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "";

                    if (entPoliticas != null && entPoliticas.idCentroDeTrabajo > 0)
                    {
                        query = string.Format(queryGeneral,
                            "",
                            "INNER JOIN tb_CentroDeTrabajo ct ON doComp.idCentroDeTrabajo = ct.idCentroDeTrabajo",
                            @"WHERE doComp.idGrupo = 12 AND doComp.idEstatusDoc = 1 AND doComp.idEmpresa = @idEmpresa AND doComp.idCentroDeTrabajo = @idCentroDeTrabajo");
                    }
                    else
                    {
                        query = string.Format(queryGeneral, "", "",
                            @"WHERE doComp.idGrupo = 12 AND doComp.idEstatusDoc = 1 AND doComp.idEmpresa = @idEmpresa ");
                    }

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = entPoliticas.idEmpresa;
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = (entPoliticas.idCentroDeTrabajo > 0 ? entPoliticas.idCentroDeTrabajo : Convert.DBNull);

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntPoliticas doc = new EntPoliticas();
                            doc.idDoComp = Convert.ToInt32(dr["idDoComp"]);
                            doc.estadisticaLectura = Convert.ToString(dr["estadisticaLectura"]);
                            doc.nombreDoc = Convert.ToString(dr["nombreDoc"]);
                            EntTipoComunicado entTipoComunicado = new EntTipoComunicado();
                            entTipoComunicado.idTipoDoc = Convert.ToInt32(dr["idTipoDoc"]);
                            entTipoComunicado.descDoc = Convert.ToString(dr["descripcion"]);
                            doc.entTipoComunicado = entTipoComunicado;
                            doc.fechaVigor = Convert.ToDateTime(dr["fechaVigor"]).ToString("dd/MM/yyyy");
                            doc.fechaVigencia = Convert.ToDateTime(dr["fechaVigencia"]).ToString("dd/MM/yyyy");
                            doc.obligatorio = Convert.ToInt32(dr["obligatorio"]);
                            doc.idEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                            doc.idCentroDeTrabajo = Convert.ToInt32(dr["idCentroDeTrabajo"]);
                            EntEstatusProceso entEstatusProceso = new EntEstatusProceso();
                            entEstatusProceso.idEstatusDoc = Convert.ToInt32(dr["idEstatusDoc"]);
                            entEstatusProceso.descripcion = Convert.ToString(dr["descripcion"]);
                            doc.entEstatusProceso = entEstatusProceso;
                            doc.estatus = Convert.ToString(dr["estatus"]);
                            doc.estatusProceso = Convert.ToString(dr["estatusProceso"]);

                            documentos.Add(doc);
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

            return documentos;
        }

        public List<EntPoliticas> obtenerPoliticasBaja(EntPoliticas entPoliticas)
        {
            List<EntPoliticas> documentos = new List<EntPoliticas>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "";

                    if (entPoliticas != null && entPoliticas.idCentroDeTrabajo > 0)
                    {
                        query = string.Format(queryGeneral,
                            "",
                            "INNER JOIN tb_CentroDeTrabajo ct ON doComp.idCentroDeTrabajo = ct.idCentroDeTrabajo",
                            @"WHERE doComp.idGrupo = 12 AND doComp.clave = 1
                            AND CAST(GETDATE() AS DATE) BETWEEN CAST(doComp.fechaVigor AS DATE) AND CAST(doComp.fechaVigencia AS DATE)
                            AND doComp.idEmpresa = @idEmpresa
                            AND doComp.idCentroDeTrabajo = @idCentroDeTrabajo");
                    }
                    else
                    {
                        query = string.Format(queryGeneral, "", "", 
                            @"WHERE doComp.idGrupo = 12 AND doComp.clave = 1
                            AND CAST(GETDATE() AS DATE) BETWEEN CAST(doComp.fechaVigor AS DATE) AND CAST(doComp.fechaVigencia AS DATE)
                            AND doComp.idEmpresa = @idEmpresa");
                    }

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = entPoliticas.idEmpresa;
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = (entPoliticas.idCentroDeTrabajo > 0 ? entPoliticas.idCentroDeTrabajo : Convert.DBNull);

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntPoliticas doc = new EntPoliticas();
                            doc.idDoComp = Convert.ToInt32(dr["idDoComp"]);
                            doc.estadisticaLectura = Convert.ToString(dr["estadisticaLectura"]);
                            doc.nombreDoc = Convert.ToString(dr["nombreDoc"]);
                            EntTipoComunicado entTipoComunicado = new EntTipoComunicado();
                            entTipoComunicado.idTipoDoc = Convert.ToInt32(dr["idTipoDoc"]);
                            entTipoComunicado.descDoc = Convert.ToString(dr["descripcion"]);
                            doc.entTipoComunicado = entTipoComunicado;
                            doc.fechaVigor = Convert.ToDateTime(dr["fechaVigor"]).ToString("dd/MM/yyyy");
                            doc.fechaVigencia = Convert.ToDateTime(dr["fechaVigencia"]).ToString("dd/MM/yyyy");
                            doc.obligatorio = Convert.ToInt32(dr["obligatorio"]);
                            doc.idEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                            doc.idCentroDeTrabajo = Convert.ToInt32(dr["idCentroDeTrabajo"]);
                            EntEstatusProceso entEstatusProceso = new EntEstatusProceso();
                            entEstatusProceso.idEstatusDoc = Convert.ToInt32(dr["idEstatusDoc"]);
                            entEstatusProceso.descripcion = Convert.ToString(dr["descripcion"]);
                            doc.entEstatusProceso = entEstatusProceso;
                            doc.estatus = Convert.ToString(dr["estatus"]);
                            doc.estatusProceso = Convert.ToString(dr["estatusProceso"]);

                            documentos.Add(doc);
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

            return documentos;
        }

        public List<EntPoliticas> obtenerPoliticasActivasConsulta(EntPoliticas entPoliticas)
        {
            List<EntPoliticas> documentos = new List<EntPoliticas>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "";

                    if (entPoliticas != null && entPoliticas.idCentroDeTrabajo > 0)
                    {
                        query = string.Format(queryGeneral,
                            "",
                            "FULL OUTER JOIN tb_CentroDeTrabajo ct ON doComp.idCentroDeTrabajo = ct.idCentroDeTrabajo",
                            @"WHERE (doComp.idGrupo = 12 AND doComp.clave = 1 OR doComp.idGrupo = 30 AND doComp.clave = 1)
                            AND (CAST(GETDATE() AS DATE) BETWEEN CAST(doComp.fechaVigor AS DATE) AND CAST(doComp.fechaVigencia AS DATE) AND doComp.idEstatusDoc = 2 OR doComp.idGrupo = 30 AND doComp.clave = 1)
                            AND (doComp.idEmpresa = (SELECT IdEmpresaPadre FROM tb_Empresas empresa WHERE empresa.IdEmpresa = @idEmpresa) AND doComp.idCentroDeTrabajo IS NULL OR doComp.idGrupo = 30 AND doComp.clave = 1
                            OR doComp.idEmpresa = @idEmpresa AND doComp.idCentroDeTrabajo = @idCentroDeTrabajo OR doComp.idEmpresa = @idEmpresa AND doComp.idCentroDeTrabajo IS NULL)");
                    }
                    else
                    {
                        query = string.Format(queryGeneral, "", "",
                            @"WHERE (doComp.idGrupo = 12 AND doComp.clave = 1 OR doComp.idGrupo = 30 AND doComp.clave = 1)
                            AND (CAST(GETDATE() AS DATE) BETWEEN CAST(doComp.fechaVigor AS DATE) AND CAST(doComp.fechaVigencia AS DATE) AND doComp.idEstatusDoc = 2 OR doComp.idGrupo = 30 AND doComp.clave = 1)
                            AND (doComp.idEmpresa = (SELECT IdEmpresaPadre FROM tb_Empresas empresa WHERE empresa.IdEmpresa = @idEmpresa) AND doComp.idCentroDeTrabajo IS NULL OR doComp.idGrupo = 30 AND doComp.clave = 1
                            OR doComp.idEmpresa = @idEmpresa AND doComp.idCentroDeTrabajo = @idCentroDeTrabajo OR doComp.idEmpresa = @idEmpresa AND doComp.idCentroDeTrabajo IS NULL)");
                    }

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = entPoliticas.idEmpresa;
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = (entPoliticas.idCentroDeTrabajo > 0 ? entPoliticas.idCentroDeTrabajo : Convert.DBNull);

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntPoliticas doc = new EntPoliticas();
                            doc.idDoComp = Convert.ToInt32(dr["idDoComp"]);
                            doc.estadisticaLectura = Convert.ToString(dr["estadisticaLectura"]);
                            doc.nombreDoc = Convert.ToString(dr["nombreDoc"]);
                            EntTipoComunicado entTipoComunicado = new EntTipoComunicado();
                            entTipoComunicado.idTipoDoc = Convert.ToInt32(dr["idTipoDoc"]);
                            entTipoComunicado.descDoc = Convert.ToString(dr["descripcion"]);
                            doc.entTipoComunicado = entTipoComunicado;
                            doc.fechaVigor = Convert.ToDateTime(dr["fechaVigor"]).ToString("dd/MM/yyyy");
                            doc.fechaVigencia = Convert.ToDateTime(dr["fechaVigencia"]).ToString("dd/MM/yyyy");
                            doc.obligatorio = Convert.ToInt32(dr["obligatorio"]);
                            doc.idEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                            doc.idCentroDeTrabajo = Convert.ToInt32(dr["idCentroDeTrabajo"]);
                            EntEstatusProceso entEstatusProceso = new EntEstatusProceso();
                            entEstatusProceso.idEstatusDoc = Convert.ToInt32(dr["idEstatusDoc"]);
                            entEstatusProceso.descripcion = Convert.ToString(dr["descripcion"]);
                            doc.entEstatusProceso = entEstatusProceso;
                            doc.estatus = Convert.ToString(dr["estatus"]);
                            doc.estatusProceso = Convert.ToString(dr["estatusProceso"]);

                            documentos.Add(doc);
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

            return documentos;
        }

        public int bajaPolitica(int idPolitica)
        {
            int filasAfectadas = 0;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string update = @"UPDATE tb_DocumentosComplementarios SET clave = @valor
                        WHERE idDoComp = @idDoComp";

                    SqlCommand comUpdate = new SqlCommand(update, connection);
                    comUpdate.Parameters.Add("@valor", SqlDbType.Int);
                    comUpdate.Parameters["@valor"].Value = 0;
                    comUpdate.Parameters.Add("@idDoComp", SqlDbType.Int);
                    comUpdate.Parameters["@idDoComp"].Value = idPolitica;

                    connection.Open();

                    filasAfectadas = comUpdate.ExecuteNonQuery();

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return filasAfectadas;
        }

        public EntPoliticas obtenerPolitica(int idDoComp, int idEmpresa)
        {
            EntPoliticas doc = new EntPoliticas();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = string.Format(queryGeneral, @"doComp.docBinario, 
                        CASE WHEN doComp.idGrupo = 30 AND doComp.clave = 1 
                        THEN (SELECT cvPlantilla.valor FROM tb_CatValores cvPlantilla WHERE cvPlantilla.idGrupo = 32 AND cvPlantilla.clave = doComp.idDoComp)
                        ELSE '' END AS docBinarioStr,", 
                        "", "WHERE doComp.idDoComp = @idDoComp");

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idDoComp", SqlDbType.Int);
                    comQuery.Parameters["@idDoComp"].Value = idDoComp;
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = idEmpresa;
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = Convert.DBNull;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            doc.idDoComp = Convert.ToInt32(dr["idDoComp"]);
                            doc.estadisticaLectura = Convert.ToString(dr["estadisticaLectura"]);
                            doc.nombreDoc = Convert.ToString(dr["nombreDoc"]);
                            EntTipoComunicado entTipoComunicado = new EntTipoComunicado();
                            entTipoComunicado.idTipoDoc = Convert.ToInt32(dr["idTipoDoc"]);
                            entTipoComunicado.descDoc = Convert.ToString(dr["descripcion"]);
                            doc.entTipoComunicado = entTipoComunicado;
                            doc.fechaVigor = Convert.ToDateTime(dr["fechaVigor"]).ToString("dd/MM/yyyy");
                            doc.fechaVigencia = Convert.ToDateTime(dr["fechaVigencia"]).ToString("dd/MM/yyyy");
                            doc.obligatorio = Convert.ToInt32(dr["obligatorio"]);
                            doc.idEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                            doc.idCentroDeTrabajo = Convert.ToInt32(dr["idCentroDeTrabajo"]);
                            doc.docBinario = DBNull.Value.Equals(dr["docBinario"]) ? null : (byte[])dr["docBinario"];
                            doc.docBinarioStr = Convert.ToString(dr["docBinarioStr"]);
                            if (doc.docBinario != null && doc.docBinario.Length > 0)
                            {
                                doc.docBinarioStr = Convert.ToBase64String(doc.docBinario);
                                doc.docBinario = null;
                            } else if (!string.IsNullOrEmpty(doc.docBinarioStr))
                            {
                                doc.docBinarioStr = complementarPlantilla(doc.docBinarioStr, idEmpresa);
                            }
                            EntEstatusProceso entEstatusProceso = new EntEstatusProceso();
                            entEstatusProceso.idEstatusDoc = Convert.ToInt32(dr["idEstatusDoc"]);
                            entEstatusProceso.descripcion = Convert.ToString(dr["descripcion"]);
                            doc.entEstatusProceso = entEstatusProceso;
                            doc.estatus = Convert.ToString(dr["estatus"]);
                            doc.estatusProceso = Convert.ToString(dr["estatusProceso"]);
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

            return doc;
        }

        public int modificarPolitica(EntPoliticas entPoliticas)
        {
            int filasAfectadas = 0;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string update = @"UPDATE tb_DocumentosComplementarios SET
                        nombreDoc = @nombreDoc, idTipoDoc = @idTipoDoc, fechaVigor = @fechaVigor, 
                        fechaVigencia = @fechaVigencia, obligatorio = @obligatorio, 
                        idEmpresa = @idEmpresa, idCentroDeTrabajo = @idCentroDeTrabajo, 
                        docBinario = @docBinario, idEstatusDoc = @idEstatusDoc, clave = @clave
                        WHERE idDoComp = @idDoComp";

                    SqlCommand comUpdate = new SqlCommand(update, connection);
                    comUpdate.Parameters.Add("@nombreDoc", SqlDbType.NVarChar);
                    comUpdate.Parameters["@nombreDoc"].Value = entPoliticas.nombreDoc;
                    comUpdate.Parameters.Add("@idTipoDoc", SqlDbType.Int);
                    comUpdate.Parameters["@idTipoDoc"].Value = entPoliticas.entTipoComunicado.idTipoDoc;
                    comUpdate.Parameters.Add("@fechaVigor", SqlDbType.Date);
                    comUpdate.Parameters["@fechaVigor"].Value = entPoliticas.fechaVigor;
                    comUpdate.Parameters.Add("@fechaVigencia", SqlDbType.Date);
                    comUpdate.Parameters["@fechaVigencia"].Value = entPoliticas.fechaVigencia;
                    comUpdate.Parameters.Add("@obligatorio", SqlDbType.Int);
                    comUpdate.Parameters["@obligatorio"].Value = entPoliticas.obligatorio;
                    comUpdate.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comUpdate.Parameters["@idEmpresa"].Value = entPoliticas.idEmpresa;
                    comUpdate.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comUpdate.Parameters["@idCentroDeTrabajo"].Value = (entPoliticas.idCentroDeTrabajo > 0 ? entPoliticas.idCentroDeTrabajo : Convert.DBNull);
                    comUpdate.Parameters.Add("@docBinario", SqlDbType.VarBinary);
                    comUpdate.Parameters["@docBinario"].Value = entPoliticas.docBinario;
                    comUpdate.Parameters.Add("@idEstatusDoc", SqlDbType.Int);
                    comUpdate.Parameters["@idEstatusDoc"].Value = entPoliticas.entEstatusProceso.idEstatusDoc;
                    comUpdate.Parameters.Add("@clave", SqlDbType.NVarChar);
                    comUpdate.Parameters["@clave"].Value = entPoliticas.estatus;
                    comUpdate.Parameters.Add("@idDoComp", SqlDbType.Int);
                    comUpdate.Parameters["@idDoComp"].Value = entPoliticas.idDoComp;
                    connection.Open();

                    filasAfectadas = comUpdate.ExecuteNonQuery();

                    connection.Close();

                    if (filasAfectadas > 0 && entPoliticas != null && entPoliticas.idDoComp > 0)
                    {
                        eliminarLecturasRegistradasPorDoc(entPoliticas.idDoComp);
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return filasAfectadas;
        }

        private int eliminarLecturasRegistradasPorDoc(int idDoComp)
        {
            int filasAfectadas = 0;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string delete = @"DELETE FROM tb_BitacoraDoc WHERE idDoComp = @idDoComp";

                    SqlCommand comDelete = new SqlCommand(delete, connection);
                    comDelete.Parameters.Add("@idDoComp", SqlDbType.Int);
                    comDelete.Parameters["@idDoComp"].Value = idDoComp;

                    connection.Open();

                    filasAfectadas = comDelete.ExecuteNonQuery();

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return filasAfectadas;
        }

        public List<EntPoliticas> obtenerPoliticasObligatorias(int idEmpleado, int idEmpresa, int idCentroDeTrabajo)
        {
            List<EntPoliticas> documentos = new List<EntPoliticas>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT doComp.idDoComp, 
                        doComp.nombreDoc, doComp.idTipoDoc, tipoDoc.descripcion,
                        doComp.fechaVigor, doComp.fechaVigencia, doComp.obligatorio,
                        doComp.idEmpresa, ISNULL(doComp.idCentroDeTrabajo, 0) AS idCentroDeTrabajo, 
                        doComp.docBinario,
                        CASE WHEN doComp.idGrupo = 30 AND doComp.clave = 1 
                        THEN (SELECT cvPlantilla.valor FROM tb_CatValores cvPlantilla WHERE cvPlantilla.idGrupo = 32 AND cvPlantilla.clave = doComp.idDoComp)
                        ELSE '' END AS docBinarioStr,
                        doComp.idEstatusDoc, estatusDoc.descripcion AS stDescripcion, cvEstatus.valor estatus,
                        CASE WHEN CAST(GETDATE() AS DATE) < CAST(doComp.fechaVigor AS DATE) THEN 'EN REVISIÓN'
                        WHEN CAST(GETDATE() AS DATE) BETWEEN CAST(doComp.fechaVigor AS DATE) AND CAST(doComp.fechaVigencia AS DATE) OR doComp.idGrupo = 30 AND doComp.clave = 1 THEN 'PUBLICADO'
                        WHEN CAST(GETDATE() AS DATE) > CAST(doComp.fechaVigencia AS DATE) THEN 'CADUCADO' END AS estatusProceso
                        FROM tb_DocumentosComplementarios doComp
                        INNER JOIN tb_CatTiposDoc tipoDoc ON doComp.idTipoDoc = tipoDoc.idTipoDoc
                        INNER JOIN tb_CatEstatusProcesoDoc estatusDoc ON doComp.idEstatusDoc = estatusDoc.idEstatusDoc
                        INNER JOIN tb_CatValores cvEstatus on doComp.idGrupo = cvEstatus.idGrupo AND doComp.clave = cvEstatus.clave
                        WHERE (NOT EXISTS 
                        (SELECT bitaDocL.* FROM tb_BitacoraDoc bitaDocL
                        INNER JOIN tb_Empleados empleadoL ON bitaDocL.idEmpleado = empleadoL.IdEmpleado AND empleadoL.IdEmpleado = @idEmpleado
                        WHERE bitaDocL.idDoComp = doComp.idDoComp) OR 
                        EXISTS 
                        (SELECT bitaDocL.* FROM tb_BitacoraDoc bitaDocL
                        INNER JOIN tb_Empleados empleadoL ON bitaDocL.idEmpleado = empleadoL.IdEmpleado AND empleadoL.IdEmpleado = @idEmpleado
                        WHERE bitaDocL.idDoComp = doComp.idDoComp AND bitaDocL.clave = 1))
                        AND doComp.obligatorio = 1
                        AND (doComp.idGrupo = 12 AND doComp.clave = 1 OR doComp.idGrupo = 30 AND doComp.clave = 1)
                        AND (CAST(GETDATE() AS DATE) BETWEEN CAST(doComp.fechaVigor AS DATE) AND CAST(doComp.fechaVigencia AS DATE) AND doComp.idEstatusDoc = 2 OR doComp.idGrupo = 30 AND doComp.clave = 1)
                        AND (doComp.idEmpresa = (SELECT IdEmpresaPadre FROM tb_Empresas empresa WHERE empresa.IdEmpresa = @idEmpresa) AND doComp.idCentroDeTrabajo IS NULL OR doComp.idGrupo = 30 AND doComp.clave = 1
                        OR doComp.idEmpresa = @idEmpresa AND doComp.idCentroDeTrabajo = @idCentroDeTrabajo OR doComp.idEmpresa = @idEmpresa AND doComp.idCentroDeTrabajo IS NULL)";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    comQuery.Parameters["@idEmpleado"].Value = idEmpleado;
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = idEmpresa;
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = (idCentroDeTrabajo > 0 ? idCentroDeTrabajo : Convert.DBNull);

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntPoliticas doc = new EntPoliticas();
                            doc.idDoComp = Convert.ToInt32(dr["idDoComp"]);
                            doc.nombreDoc = Convert.ToString(dr["nombreDoc"]);
                            EntTipoComunicado entTipoComunicado = new EntTipoComunicado();
                            entTipoComunicado.idTipoDoc = Convert.ToInt32(dr["idTipoDoc"]);
                            entTipoComunicado.descDoc = Convert.ToString(dr["descripcion"]);
                            doc.entTipoComunicado = entTipoComunicado;
                            doc.fechaVigor = Convert.ToDateTime(dr["fechaVigor"]).ToString("dd/MM/yyyy");
                            doc.fechaVigencia = Convert.ToDateTime(dr["fechaVigencia"]).ToString("dd/MM/yyyy");
                            doc.obligatorio = Convert.ToInt32(dr["obligatorio"]);
                            doc.idEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                            doc.idCentroDeTrabajo = Convert.ToInt32(dr["idCentroDeTrabajo"]);
                            doc.docBinario = DBNull.Value.Equals(dr["docBinario"]) ? null : (byte[])dr["docBinario"];
                            doc.docBinarioStr = Convert.ToString(dr["docBinarioStr"]);
                            if (doc.docBinario != null && doc.docBinario.Length > 0)
                            {
                                doc.docBinarioStr = Convert.ToBase64String(doc.docBinario);
                                doc.docBinario = null;
                            }
                            else if (!string.IsNullOrEmpty(doc.docBinarioStr))
                            {
                                doc.docBinarioStr = complementarPlantilla(doc.docBinarioStr, idEmpresa);
                            }
                            EntEstatusProceso entEstatusProceso = new EntEstatusProceso();
                            entEstatusProceso.idEstatusDoc = Convert.ToInt32(dr["idEstatusDoc"]);
                            entEstatusProceso.descripcion = Convert.ToString(dr["descripcion"]);
                            doc.entEstatusProceso = entEstatusProceso;
                            doc.estatus = Convert.ToString(dr["estatus"]);
                            doc.estatusProceso = Convert.ToString(dr["estatusProceso"]);

                            documentos.Add(doc);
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

            return documentos;
        }

        public int guardarLecturaPorDoc(int idDoComp, int idEmpleado, int clave)
        {
            int resultado = 0;

            int existe = existeRegistroLectura(idDoComp, idEmpleado);

            if (existe > 0)
            {
                if (clave == 4)
                {
                    resultado = actualizarRegistroLectura(idDoComp, idEmpleado, clave);
                }
            } else
            {
                resultado = insertarRegistroLectura(idDoComp, idEmpleado, clave);
            }

            return resultado;
        }

        private int existeRegistroLectura(int idDoComp, int idEmpleado)
        {
            int resultado = 0;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT COUNT(*) AS conteo FROM tb_BitacoraDoc bitaDoc 
                        WHERE bitaDoc.idDoComp = @idDoComp 
                        AND bitaDoc.idEmpleado = @idEmpleado";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idDoComp", SqlDbType.Int);
                    comQuery.Parameters["@idDoComp"].Value = idDoComp;
                    comQuery.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    comQuery.Parameters["@idEmpleado"].Value = idEmpleado;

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

        private int insertarRegistroLectura(int idDoComp, int idEmpleado, int clave)
        {
            int resultado = 0;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string insert = @"INSERT INTO tb_BitacoraDoc 
                        VALUES(@idDoComp, @idEmpleado, GETDATE(), @idGrupo, @clave)";

                    SqlCommand comInsert = new SqlCommand(insert, connection);
                    comInsert.Parameters.Add("@idDoComp", SqlDbType.Int);
                    comInsert.Parameters["@idDoComp"].Value = idDoComp;
                    comInsert.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    comInsert.Parameters["@idEmpleado"].Value = idEmpleado;
                    comInsert.Parameters.Add("@idGrupo", SqlDbType.Int);
                    comInsert.Parameters["@idGrupo"].Value = 13;
                    comInsert.Parameters.Add("@clave", SqlDbType.NVarChar);
                    comInsert.Parameters["@clave"].Value = clave;

                    connection.Open();

                    resultado = comInsert.ExecuteNonQuery();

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

        private int actualizarRegistroLectura(int idDoComp, int idEmpleado, int clave)
        {
            int resultado = 0;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string update = @"UPDATE tb_BitacoraDoc SET clave = @clave
                        WHERE idDoComp = @idDoComp 
                        AND idEmpleado = @idEmpleado";

                    SqlCommand comUpdate = new SqlCommand(update, connection);
                    comUpdate.Parameters.Add("@clave", SqlDbType.Int);
                    comUpdate.Parameters["@clave"].Value = clave;
                    comUpdate.Parameters.Add("@idDoComp", SqlDbType.Int);
                    comUpdate.Parameters["@idDoComp"].Value = idDoComp;
                    comUpdate.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    comUpdate.Parameters["@idEmpleado"].Value = idEmpleado;

                    connection.Open();

                    resultado = comUpdate.ExecuteNonQuery();
                    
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

        private string complementarPlantilla(string plantilla, int idEmpresa) 
        {
            Dictionary<string, string> parametros = new Dictionary<string, string>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT (SELECT cvImg.valor FROM tb_CatValores cvImg 
                        WHERE cvImg.idGrupo = 33 AND cvImg.clave = 'Logo_AllDoHealthy') AS imgIzquierda,
                        PathLogo imgDerecha, RazonSocial AS razonSocial 
                        FROM tb_Empresas empresa 
                        WHERE empresa.IdEmpresa =  @idEmpresa";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = idEmpresa;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            parametros.Add("{imgIzquierda}", Convert.ToString(dr["imgIzquierda"]));

                            byte[] binario = DBNull.Value.Equals(dr["imgDerecha"]) ? null : (byte[])dr["imgDerecha"];

                            if (binario != null)
                            {
                                parametros.Add("{imgDerecha}", "data:image/;base64," + Convert.ToBase64String(binario));
                            }

                            parametros.Add("{razonSocial}", Convert.ToString(dr["razonSocial"]));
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

            foreach (KeyValuePair<string, string> parametro in parametros)
            {
                plantilla = plantilla.Replace(parametro.Key, parametro.Value);
            }

            return plantilla;
        }
    }
}
