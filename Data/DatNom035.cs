using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using com.inssoftmx.Entity;
using com.inssoftmx.Utils;

namespace com.inssoftmx.Data
{
    public class DatNom035 
    {
        /// <summary>
        /// Variable de log.
        /// </summary>
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Metodo que obtiene el catalogo con base al valor de la variable tipoCatalogo.
        /// </summary>
        /// <param name="tipoCatalogo">Representa el identificador del catalogo que se desea obtener de la BBDD.</param>
        /// <returns>Lista de opciones del catalogo.</returns>
        public List<EntCatNom035> obtenerCatalogo(int tipoCatalogo)
        {
            List<EntCatNom035> opciones = new List<EntCatNom035>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT valores.idGrupo, valores.clave, valores.valor 
                                        FROM tb_CatGrupos grupos
                                        RIGHT JOIN tb_CatValores valores
                                        ON valores.idGrupo = grupos.idGrupo
                                        WHERE grupos.idGrupo = @tipoCatalogo
                                        ORDER BY valores.clave ASC";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@tipoCatalogo", SqlDbType.Int);
                    comQuery.Parameters["@tipoCatalogo"].Value = tipoCatalogo;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntCatNom035 opcion = new EntCatNom035();
                            opcion.idGrupo = Convert.ToInt32(dr["idGrupo"]);
                            opcion.clave = Convert.ToString(dr["clave"]);
                            opcion.valor = Convert.ToString(dr["valor"]);

                            opciones.Add(opcion);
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

            return opciones;
        }

        /// <summary>
        /// Metodo que realiza el conteo de los empleados con base a los tipos de usuarios 
        /// que forman parte del conteo para la NOM035
        /// </summary>
        /// <param name="idEmpresa">Indentificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>Cantidad de empleados dentro de la contabilizacion.</returns>
        public int obtenerTotalEmpleadosConteo(int idEmpresa, int idCentroDeTrabajo)
        {
            int resultado = 0;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // por el momento la empresa siempre será 2 debido a que no hay un módulo de autoservicio para determinar
                    // los tipos de empleados aceptados para cada empresa.
                    string query = @" SELECT COUNT(empleado.IdEmpleado) AS conteo 
                                        FROM tb_Empleados empleado
                                        INNER JOIN tb_EmpresaConteo conteo
                                        ON conteo.idEmpresa = 2
                                        AND conteo.idGrupo = 8
                                        AND empleado.TipoColaborador IN (conteo.clave)
                                        INNER JOIN tb_EmpleadoCentroDeTrabajo empCenTra 
                                        ON empCenTra.idEmpleado = empleado.IdEmpleado
                                        and empCenTra.clave =1
                                        AND empCenTra.idCentroDeTrabajo = @idCentroDeTrabajo
                                        WHERE empleado.Estatus = 1";

                    SqlCommand comQuery = new SqlCommand(query, connection);           
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = idCentroDeTrabajo;
                    //comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    //comQuery.Parameters["@idEmpresa"].Value = idEmpresa;

                    connection.Open();

                    resultado = (int) comQuery.ExecuteScalar();

                    connection.Close();
                }
            } catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return resultado;
        }

        /// <summary>
        /// Metodo que consulta si hay evaluaciones actvivas de una empresa.
        /// </summary>
        /// <param name="idEmpresa">Indentificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>True si hay evaluaciones activas, en caso contrario false.</returns>
        public bool existenEvaluacionesActivas(int idEmpresa, int idCentroDeTrabajo)
        {
            bool resultado = false;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT COUNT(evaluacion.idEvaluacion) AS conteo
                                        FROM tb_Evaluaciones evaluacion
                                        WHERE evaluacion.idEmpresa = @idEmpresa 
                                        AND evaluacion.idCentroDeTrabajo = @idCentroDeTrabajo
                                        AND evaluacion.clave = 1";
                    
                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = idEmpresa;
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = idCentroDeTrabajo;

                    connection.Open();

                    int conteo = (int) comQuery.ExecuteScalar();

                    resultado = conteo > 0;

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
        /// Metodo que desactiva las evaluaciones que pertenecen a una empresa.
        /// </summary>
        /// <param name="idEmpresa">Indentificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        public bool desactivarEvaluaciones(int idEmpresa, int idCentroDeTrabajo)
        {
            bool resultado = false;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string update = @"UPDATE tb_Evaluaciones SET clave = 0, fechaFin = GETDATE() 
                                        WHERE clave = 1 AND idEmpresa = @idEmpresa
                                        AND idCentroDeTrabajo = @idCentroDeTrabajo";

                    SqlCommand comUpdate = new SqlCommand(update, connection);
                    comUpdate.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comUpdate.Parameters["@idEmpresa"].Value = idEmpresa;
                    comUpdate.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comUpdate.Parameters["@idCentroDeTrabajo"].Value = idCentroDeTrabajo;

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

        /// <summary>
        /// Metodo que crea una evaluacion.
        /// </summary>
        /// <param name="idEmpresa">Indentificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        public bool crearEvaluacion(int idEmpresa, int idCentroDeTrabajo)
        {
            bool resultado = false;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string insert = @"INSERT tb_Evaluaciones (idGrupo, clave, fechaInicio, fechaFin, idEmpresa, idCentroDeTrabajo) 
                                        VALUES(12, 1, GETDATE(), GETDATE(), @idEmpresa, @idCentroDeTrabajo)";

                    SqlCommand comInsert = new SqlCommand(insert, connection);
                    comInsert.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comInsert.Parameters["@idEmpresa"].Value = idEmpresa;
                    comInsert.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comInsert.Parameters["@idCentroDeTrabajo"].Value = idCentroDeTrabajo;

                    connection.Open();

                    int numFilasInsert = comInsert.ExecuteNonQuery();

                    resultado = numFilasInsert > 0;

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

        public bool actualizarFechaDeResolucion(DateTime fechaResolucion, int idEnvio)
        {
            bool resultadoDB = false;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string update = @"update tb_EnvioCuestionarios 
                                        set fechaResolucion = 
                                            case when fechaResolucion IS NOT NULL
                                                then (select fechaResolucion from tb_EnvioCuestionarios where idEnvio = @idEnvio)
		                                    else  @fechaResolucion
	                                         end
                                            where  idEnvio = @idEnvio";

                    SqlCommand comUpdate = new SqlCommand(update, connection);
                    comUpdate.Parameters.Add("@idEnvio", SqlDbType.Int);
                    comUpdate.Parameters["@idEnvio"].Value = idEnvio;
                    comUpdate.Parameters.Add("@fechaResolucion", SqlDbType.DateTime);
                    comUpdate.Parameters["@fechaResolucion"].Value = fechaResolucion;
                    connection.Open();

                    int numFilasUpdate = comUpdate.ExecuteNonQuery();

                    resultadoDB = numFilasUpdate > 0;

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return resultadoDB;
        }

        /// <summary>
        /// Metodo que obtine la evaluacion en curso de una empresa.
        /// </summary>
        /// <param name="idEmpresa">Indentificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>Datos de la evaluacion en curso de la empresa.</returns>
        public EntEvaluacion obtenerEvaluacionEnCurso(int idEmpresa, int idCentroDeTrabajo)
        {
            EntEvaluacion evaluacion = null;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT evaluacion.idEvaluacion, evaluacion.fechaInicio, evaluacion.fechaFin, 
                                        evaluacion.idEmpresa, evaluacion.idCentroDeTrabajo, valores.valor AS estatus,
                                        (SELECT count(*)FROM tb_Evaluaciones where idEmpresa = @idEmpresa
                                        AND  idCentroDeTrabajo =  @idCentroDeTrabajo) AS cicloEvaluacion
                                        FROM tb_Evaluaciones evaluacion 
                                        INNER JOIN tb_CatValores valores
                                        ON valores.idGrupo = evaluacion.idGrupo AND valores.clave = evaluacion.clave
                                        WHERE evaluacion.idEvaluacion = (SELECT MAX(tmp.idEvaluacion) 
                                        FROM tb_Evaluaciones tmp 
                                        WHERE tmp.idEmpresa = @idEmpresa
                                        AND tmp.idCentroDeTrabajo = @idCentroDeTrabajo
                                        AND tmp.clave = 1)";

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
                            evaluacion = new EntEvaluacion();
                            evaluacion.idEvaluacion = Convert.ToInt32(dr["idEvaluacion"]);
                            evaluacion.fechaInicio = Convert.ToDateTime(dr["fechaInicio"]);
                            evaluacion.fechaFin = Convert.ToDateTime(dr["fechaFin"]);
                            evaluacion.idEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                            evaluacion.idCentroDeTrabajo = Convert.ToInt32(dr["idCentroDeTrabajo"]);
                            evaluacion.cicloEvaluacion = Convert.ToInt32(dr["cicloEvaluacion"]);
                            evaluacion.estatus = Convert.ToString(dr["estatus"]);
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

            return evaluacion;
        }

        public bool registrarResultadoGuia(int idEnvio, int resultado)
        {
            bool resultadoDB = false;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string insert = @"INSERT tb_ResultadoGuia (idEnvio, idGrupo, clave)
                                        VALUES (@idEnvio,@idGrupo, @clave)";

                    SqlCommand comInsert = new SqlCommand(insert, connection);
                    comInsert.Parameters.Add("@idEnvio", SqlDbType.Int);
                    comInsert.Parameters["@idEnvio"].Value = idEnvio;
                    comInsert.Parameters.Add("@idGrupo", SqlDbType.Int);
                    comInsert.Parameters["@idGrupo"].Value = 25;
                    comInsert.Parameters.Add("@clave", SqlDbType.Int);
                    comInsert.Parameters["@clave"].Value = resultado;
                    connection.Open();

                    int numFilasInsert = comInsert.ExecuteNonQuery();

                    resultadoDB = numFilasInsert > 0;

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return resultadoDB;
        }
        public int borraPregunta(int idEnvioBorrar, int idPregunta)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string delete = @"DELETE FROM tb_Respuestas WHERE idEnvio = @idEnvioBorrar AND idPregunta =@idPregunta";

                SqlCommand comUpdate = new SqlCommand(delete, connection);
                comUpdate.Parameters.Add("@idEnvioBorrar", SqlDbType.Int);
                comUpdate.Parameters["@idEnvioBorrar"].Value = idEnvioBorrar;
                comUpdate.Parameters.Add("@idPregunta", SqlDbType.Int);
                comUpdate.Parameters["@idPregunta"].Value = idPregunta;
                connection.Open();

                int numFilasDelete = comUpdate.ExecuteNonQuery();

                connection.Close();

                return numFilasDelete;
            }
        }

        public bool actualizarResultadoGuia(int idEnvio, int resultado)
        {
            bool resultadoDB = false;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string update = @"UPDATE tb_ResultadoGuia SET clave = @clave 
                                        WHERE idEnvio = @idEnvio";

                    SqlCommand comUpdate = new SqlCommand(update, connection);
                    comUpdate.Parameters.Add("@idEnvio", SqlDbType.Int);
                    comUpdate.Parameters["@idEnvio"].Value = idEnvio;
                    comUpdate.Parameters.Add("@idGrupo", SqlDbType.Int);
                    comUpdate.Parameters["@idGrupo"].Value = 25;
                    comUpdate.Parameters.Add("@clave", SqlDbType.Int);
                    comUpdate.Parameters["@clave"].Value = resultado;
                    connection.Open();

                    int numFilasUpdate = comUpdate.ExecuteNonQuery();

                    resultadoDB = numFilasUpdate > 0;

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return resultadoDB;
        }

        /// <summary>
        /// Metodo que obtiene las guias de referencia de la NOM035 con base a los siguientes rangos
        /// del total de empleados dentro de la contabilizacion:
        /// 1-15  -> GR I
        /// 16-50 -> GR I y GR II
        /// +50   -> GR I y GR III
        /// </summary>
        /// <param name="totalEmpleados">Total de empleados.</param>
        /// <returns>Guias de referencias con bases al total de empleados.</returns>
        public List<EntGuiaReferencia> obtenerGuiasReferenciaPorPoblacion(int totalEmpleados)
        {
            List<EntGuiaReferencia> guiasRef = new List<EntGuiaReferencia>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT gr.idGuia, gr.descripcion, gr.version, valores.valor AS estatus 
                                        FROM tb_GuiasReferencia gr
                                        INNER JOIN tb_RangosGuias guia 
                                        ON gr.idGuia IN (guia.idGuia)
                                        INNER JOIN tb_Rangos rango 
                                        ON guia.idRango IN (rango.idRango)
                                        INNER JOIN tb_CatValores valores
                                        ON valores.idGrupo = gr.idGrupo AND valores.clave = gr.clave
                                        AND (@totalEmpleados) BETWEEN rango.RangoInicial AND rango.RangoFinal
                                        WHERE gr.clave = 1";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@totalEmpleados", SqlDbType.Int);
                    comQuery.Parameters["@totalEmpleados"].Value = totalEmpleados;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntGuiaReferencia gr = new EntGuiaReferencia();
                            gr.idGuia = Convert.ToInt32(dr["idGuia"]);
                            gr.desc = Convert.ToString(dr["descripcion"]);
                            gr.version = Convert.ToString(dr["version"]);
                            gr.estatus = Convert.ToString(dr["estatus"]);

                            guiasRef.Add(gr);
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

            return guiasRef;
        }

        /// <summary>
        /// Metodo que registra la relacion M:M entre la evaluacion en curso y las guias de referencia
        /// con base al total de empleados contabilizados de la NOM035.
        /// </summary>
        /// <param name="idEvaluacion">Identificador de la evaluacion.</param>
        /// <param name="idGuia">Identificador de la guia de referencia.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        public bool registarGuiaReferenciaPorEvaluacion(int idEvaluacion, int idGuia)
        {
            bool resultado = false;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string insert = @"INSERT tb_EvaluacionGuiasReferencia (idEvaluacion, idGuia, fecha) 
                                        VALUES (@idEvaluacion, @idGuia, GETDATE())";

                    SqlCommand comInsert = new SqlCommand(insert, connection);
                    comInsert.Parameters.Add("@idEvaluacion", SqlDbType.Int);
                    comInsert.Parameters["@idEvaluacion"].Value = idEvaluacion;
                    comInsert.Parameters.Add("@idGuia", SqlDbType.Int);
                    comInsert.Parameters["@idGuia"].Value = idGuia;

                    connection.Open();

                    int numFilasInsert = comInsert.ExecuteNonQuery();

                    resultado = numFilasInsert > 0;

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
        /// Metodo que obtiene la informacion del empleado con base al identificador del empleado.
        /// </summary>
        /// <param name="idEmpleado">Identificador del empleado.</param>
        /// <returns>Objeto con la informacion del empleado.</returns>
        public EntEmpleado obtenerInfoEmpleado(int idEmpleado)
        {
            EntEmpleado empleado = null;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    //Por el momento el id de empresa siempre será dos hasta qie se define la regla de conteo para cada empresa
                    string query = @"SELECT empleado.idEmpleado, empleado.idEmpresa, empleado.noColaborador, 
                                        dbo.decryptValue(empleado.nombres) AS nombre, 
                                        dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno,
                                        dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno,
                                        dbo.decryptValue(empleado.email) AS email,
                                        emCentro.idCentroDeTrabajo
                                        FROM tb_Empleados empleado
                                        INNER JOIN tb_EmpresaConteo conteo
                                        ON conteo.idEmpresa =2
                                        AND conteo.idGrupo = 8
                                        AND empleado.TipoColaborador IN (conteo.clave)
                                        INNER JOIN tb_EmpleadoCentroDeTrabajo emCentro
                                        ON emCentro.idEmpleado = empleado.IdEmpleado
                                        AND emCentro.idGrupo= 42 AND emCentro.clave = '1'
                                        WHERE empleado.Estatus = 1
                                        AND empleado.IdEmpleado = @idEmpleado";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    comQuery.Parameters["@idEmpleado"].Value = idEmpleado;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            empleado = new EntEmpleado();
                            empleado.Empresa = new EntEmpresas();
                            empleado.Empresa.IdEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                            empleado.IdEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                            empleado.NoColaborador = Convert.ToString(dr["noColaborador"]);
                            empleado.Nombres = Convert.ToString(dr["nombre"]);
                            empleado.apellidoPaterno = Convert.ToString(dr["apellidoPaterno"]);
                            empleado.apellidoMaterno = Convert.ToString(dr["apellidoMaterno"]);
                            empleado.Email = Convert.ToString(dr["email"]);
                            empleado.idCentroDeTrabajo = Convert.ToInt32(dr["idCentroDeTrabajo"]);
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

            return empleado;
        }

        /// <summary>
        /// Metodo que crea el registro del envio de la evaluacion a un empleado.
        /// </summary>
        /// <param name="idEmpleado">Identificador del empleado.</param>
        /// <param name="idEvaluacion">Identificador de la evaluacion.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        public bool registrarEnvioEvaluacion(int idEmpleado, int idEvaluacion)
        {
            bool resultado = false;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string insert = @"INSERT tb_EnvioCuestionarios (idEmpleado, idEvaluacion, idGrupo, 
                                        clave, estatusAviso, estatusInstrucciones) 
                                        VALUES (@idEmpleado, @idEvaluacion, 13, 0, 0, 0)";

                    SqlCommand comInsert = new SqlCommand(insert, connection);
                    comInsert.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    comInsert.Parameters["@idEmpleado"].Value = idEmpleado;
                    comInsert.Parameters.Add("@idEvaluacion", SqlDbType.Int);
                    comInsert.Parameters["@idEvaluacion"].Value = idEvaluacion;

                    connection.Open();

                    int numFilasInsert = comInsert.ExecuteNonQuery();

                    resultado = numFilasInsert > 0;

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
        /// Metodo que obtiene el registro del envio de la evaluacion de un empleado.
        /// </summary>
        /// <param name="idEmpleado">Identificador del empleado.</param>
        /// <returns>Datos del envio de evaluacion del empleado.</returns>
        public EntEnvioEvaluacion obtenerEnvioEvaluacion(int idEmpleado)
        {
            EntEnvioEvaluacion envio = null;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT envio.idEnvio, evaluacion.idEvaluacion, evaluacion.fechaInicio, 
                                        evaluacion.fechaFin, evaluacion.idEmpresa, evaluacion.idCentroDeTrabajo, valEva.valor AS estatusEva,
                                        valEnv.valor AS estatusProgreso, envio.estatusAviso, envio.estatusInstrucciones, envio.fechaResolucion
                                        FROM tb_EnvioCuestionarios envio
                                        INNER JOIN tb_CatValores valEnv
                                        ON valEnv.idGrupo = envio.idGrupo AND valEnv.clave = envio.clave
                                        INNER JOIN tb_Empleados empleado 
                                        ON envio.idEmpleado = empleado.IdEmpleado
                                        INNER JOIN tb_Evaluaciones evaluacion 
                                        ON evaluacion.clave = 1 AND evaluacion.idEmpresa = empleado.IdEmpresa
										inner join tb_EmpleadoCentroDeTrabajo empCentro 
										on empCentro.idEmpleado = empleado.IdEmpleado
										and empCentro.idCentroDeTrabajo = evaluacion.idCentroDeTrabajo
                                        INNER JOIN tb_CatValores valEva
                                        ON valEva.idGrupo = evaluacion.idGrupo AND valEva.clave = evaluacion.clave
                                        WHERE envio.idEmpleado = @idEmpleado";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    comQuery.Parameters["@idEmpleado"].Value = idEmpleado;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            envio = new EntEnvioEvaluacion();
                            envio.idEnvio = Convert.ToInt32(dr["idEnvio"]);
                            envio.evaluacion = new EntEvaluacion();
                            envio.evaluacion.idEvaluacion = Convert.ToInt32(dr["idEvaluacion"]);
                            envio.evaluacion.fechaInicio = Convert.ToDateTime(dr["fechaInicio"]);
                            envio.evaluacion.fechaFin = Convert.ToDateTime(dr["fechaFin"]);
                            envio.evaluacion.idEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                            envio.evaluacion.idCentroDeTrabajo = Convert.ToInt32(dr["idCentroDeTrabajo"]);
                            envio.evaluacion.estatus = Convert.ToString(dr["estatusEva"]);
                            envio.estatus = Convert.ToString(dr["estatusProgreso"]);
                            envio.estatusAviso = Convert.ToInt32(dr["estatusAviso"]);
                            envio.estatusInstrucciones = Convert.ToInt32(dr["estatusInstrucciones"]);
                            envio.FechaResolucion = dr["fechaResolucion"].ToString();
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

            return envio;
        }

        /// <summary>
        /// Metodo que actualiza el estatus del aviso de la evaluacion de un empleado.
        /// 0 = NO ACEPTADO
        /// 1 = ACEPTADO
        /// </summary>
        /// <param name="idEnvio">Identificador del envio de la evaluacion.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        public bool actualizarEstatusAviso(int idEnvio)
        {
            bool resultado = false;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string update = @"UPDATE tb_EnvioCuestionarios SET estatusAviso = 1 WHERE idEnvio = @idEnvio";

                    SqlCommand comUpdate = new SqlCommand(update, connection);
                    comUpdate.Parameters.Add("@idEnvio", SqlDbType.Int);
                    comUpdate.Parameters["@idEnvio"].Value = idEnvio;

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

        /// <summary>
        /// Metodo que actualiza el estatus del las instrucciones de la evaluacion de un empleado.
        /// 0 = NO ACEPTADAS
        /// 1 = ACEPTADAS
        /// </summary>
        /// <param name="idEnvio">Identificador del envio de la evaluacion.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        public bool actualizarEstatusInstrucciones(int idEnvio)
        {
            bool resultado = false;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string update = @"UPDATE tb_EnvioCuestionarios SET estatusInstrucciones = 1 WHERE idEnvio = @idEnvio";

                    SqlCommand comUpdate = new SqlCommand(update, connection);
                    comUpdate.Parameters.Add("@idEnvio", SqlDbType.Int);
                    comUpdate.Parameters["@idEnvio"].Value = idEnvio;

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

        /// <summary>
        /// Metodo que actualiza el progreso de la evaluacion de un empleado.
        /// 0 = INICIADO
        /// 1 = LEIDO
        /// 2 =	IMCOMPLETO
        /// 3 =	COMPLETO
        /// </summary>
        /// <param name="claveEstatus">Identificador del estatus.</param>
        /// <param name="idEnvio">Identificador del envio de la evaluacion.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        public bool actualizarProgresoEvaluacion(int claveEstatus, int idEnvio)
        {
            bool resultado = false;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string update = @"UPDATE tb_EnvioCuestionarios SET clave = @claveEstatus 
                                        WHERE idEnvio = @idEnvio";

                    SqlCommand comUpdate = new SqlCommand(update, connection);
                    comUpdate.Parameters.Add("@claveEstatus", SqlDbType.Int);
                    comUpdate.Parameters["@claveEstatus"].Value = claveEstatus;
                    comUpdate.Parameters.Add("@idEnvio", SqlDbType.Int);
                    comUpdate.Parameters["@idEnvio"].Value = idEnvio;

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

        /// <summary>
        /// Metodo que obtine las guias por evaluacion.
        /// 1-15  -> GR I
        /// 16-50 -> GR I y GR II
        /// +50   -> GR I y GR III
        /// </summary>
        /// <param name="idEvaluacion">Indentificador de la evaluacion.</param>
        /// <returns>Conjunto de guias asociadas a la evaluacion.</returns>
        public List<EntGuiaReferencia> obtenerGuiasPorEvaluacion(int idEvaluacion)
        {
            List<EntGuiaReferencia> guiasRef = new List<EntGuiaReferencia>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT gr.idGuia, gr.descripcion, catGuiaDC.descripcion AS descripcionAbrev, gr.version, valores.valor AS estatus  
                                        FROM tb_GuiasReferencia gr
                                        LEFT JOIN tb_EvaluacionGuiasReferencia egr ON egr.idGuia = gr.idGuia
                                        INNER JOIN tb_CatAlcancePlanAccion catGuiaDC ON egr.idGuia = catGuiaDC.idAlcance
                                        LEFT JOIN tb_Evaluaciones evaluacion ON egr.idEvaluacion = evaluacion.idEvaluacion
                                        INNER JOIN tb_CatValores valores ON valores.idGrupo = gr.idGrupo AND valores.clave = gr.clave
                                        WHERE evaluacion.idEvaluacion = @idEvaluacion 
										AND gr.clave = 1";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEvaluacion", SqlDbType.Int);
                    comQuery.Parameters["@idEvaluacion"].Value = idEvaluacion;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntGuiaReferencia gr = new EntGuiaReferencia();
                            gr.idGuia = Convert.ToInt32(dr["idGuia"]);
                            gr.desc = Convert.ToString(dr["descripcion"]);
                            gr.descripcionAbrev = Convert.ToString(dr["descripcionAbrev"]);
                            gr.version = Convert.ToString(dr["version"]);
                            gr.estatus = Convert.ToString(dr["estatus"]);

                            guiasRef.Add(gr);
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

            return guiasRef;
        }

        /// <summary>
        /// Metodo que obtine las secciones por guia.
        /// </summary>
        /// <param name="idGuia">Indentificador de la guia.</param>
        /// <returns>Conjunto de secciones por guia.</returns>
        public List<EntSeccion> obtenerSeccionesPorGuia(int idGuia)
        {
            List<EntSeccion> secciones = new List<EntSeccion>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT seccion.claveSeccion, seccion.descripcion
                                        FROM tb_Secciones seccion
                                        WHERE seccion.idGuia = @idGuia
                                        ORDER BY seccion.claveSeccion ASC";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idGuia", SqlDbType.Int);
                    comQuery.Parameters["@idGuia"].Value = idGuia;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntSeccion seccion = new EntSeccion();
                            seccion.claveSeccion = Convert.ToInt32(dr["claveSeccion"]);
                            seccion.desc = Convert.ToString(dr["descripcion"]);

                            if (seccion.claveSeccion > 0)
                            {
                                seccion.determinaSeccion = determinaSeccion(idGuia, seccion.claveSeccion);
                            }

                            secciones.Add(seccion);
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

            return secciones;
        }

        /// <summary>
        /// Metodo que valida si exite alguna pregunta que determina si se debe o no mostrar alguna seccion.
        /// </summary>
        /// <param name="idGuia">Identificador de la guia.</param>
        /// <param name="claveSeccion">Identificador de la seccion.</param>
        /// <returns>True si existe alguna pregunta que determina la seccion, en caso contrario false.</returns>
        private bool determinaSeccion(int idGuia, int claveSeccion)
        {
            bool resultado = false;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT COUNT(pregunta.idPregunta) AS conteo 
                                        FROM tb_Pregunta pregunta
                                        WHERE pregunta.claveSeccion = @claveSeccion
                                        AND pregunta.idGuia = @idGuia
                                        AND pregunta.noPregunta = 0";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@claveSeccion", SqlDbType.Int);
                    comQuery.Parameters["@claveSeccion"].Value = claveSeccion;
                    comQuery.Parameters.Add("@idGuia", SqlDbType.Int);
                    comQuery.Parameters["@idGuia"].Value = idGuia;

                    connection.Open();

                    int conteo = (int) comQuery.ExecuteScalar();

                    resultado = conteo > 0;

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
        /// Metodo que valida si la seccion ya fue contestada en su totalidad.
        /// </summary>
        /// <param name="idGuia">Identificador de la guia.</param>
        /// <param name="claveSeccion">Identificador de la seccion.</param>
        /// <returns>True si la seccion ya fue contestada en su totalidad, en caso contrario false.</returns>
        public bool seccionContestada(int idEnvio, int idGuia, int claveSeccion)
        {
            bool resultado = false;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT CASE WHEN (seccionContestada.noConsiderarPreguntas = 0 AND seccionContestada.preguntasContestadas = 1) OR
                    seccionContestada.noConsiderarPreguntas = 1 AND seccionContestada.preguntasContestadas = 0 THEN 1 ELSE 0 END AS resultado
                    FROM (SELECT (SELECT COUNT(*) FROM tb_Pregunta pregunta
                    LEFT JOIN tb_Respuestas respuesta
                    ON respuesta.idPregunta = pregunta.idPregunta
                    AND respuesta.idEnvio = @idEnvio
                    INNER JOIN tb_OpcionesPorPregunta opcionPregunta
                    ON opcionPregunta.idPregunta = respuesta.idPregunta
                    AND opcionPregunta.idOpcion = respuesta.idOpcion
                    WHERE opcionPregunta.idGrupo = 14 
                    AND opcionPregunta.clave = 2
                    AND pregunta.idGuia = @idGuia
                    AND pregunta.claveSeccion = @claveSeccion
                    AND pregunta.noPregunta = 0) AS noConsiderarPreguntas,
                    (SELECT CASE WHEN COUNT(respuesta.idPregunta) != 0 
                    AND COUNT(pregunta.idPregunta) = COUNT(respuesta.idPregunta)
                    THEN 1 ELSE 0 END AS todasPreguntas
                    FROM tb_Pregunta pregunta
                    LEFT JOIN tb_Respuestas respuesta
                    ON respuesta.idPregunta = pregunta.idPregunta
                    AND respuesta.idEnvio = @idEnvio
                    WHERE pregunta.idGuia = @idGuia
                    AND pregunta.claveSeccion = @claveSeccion
                    AND pregunta.noPregunta != 0) AS preguntasContestadas) seccionContestada";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEnvio", SqlDbType.Int);
                    comQuery.Parameters["@idEnvio"].Value = idEnvio;
                    comQuery.Parameters.Add("@idGuia", SqlDbType.Int);
                    comQuery.Parameters["@idGuia"].Value = idGuia;
                    comQuery.Parameters.Add("@claveSeccion", SqlDbType.Int);
                    comQuery.Parameters["@claveSeccion"].Value = claveSeccion;
                    

                    connection.Open();

                    int conteo = (int) comQuery.ExecuteScalar();

                    resultado = conteo > 0;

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
        /// Metodo que obtine las preguntas por guia y seccion.
        /// </summary>
        /// <param name="idGuia">Identificador de la guia.</param>
        /// <param name="claveSeccion">Identificador de la seccion.</param>
        /// <returns>Conjunto de preguntas por guia y seccion.</returns>
        public List<EntPregunta> obtenerPreguntasPorSeccion(int idGuia, int claveSeccion)
        {
            List<EntPregunta> preguntas = new List<EntPregunta>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT pregunta.idPregunta, pregunta.noPregunta, pregunta.pregunta 
                                        FROM tb_Pregunta pregunta
                                        WHERE pregunta.idGuia = @idGuia
                                        AND pregunta.claveSeccion = @claveSeccion
                                        ORDER BY pregunta.noPregunta ASC";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@claveSeccion", SqlDbType.Int);
                    comQuery.Parameters["@claveSeccion"].Value = claveSeccion;
                    comQuery.Parameters.Add("@idGuia", SqlDbType.Int);
                    comQuery.Parameters["@idGuia"].Value = idGuia;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntPregunta pregunta = new EntPregunta();
                            pregunta.idPregunta = Convert.ToInt32(dr["idPregunta"]);
                            pregunta.noPregunta = Convert.ToInt32(dr["noPregunta"]);
                            pregunta.pregunta = Convert.ToString(dr["pregunta"]);

                            preguntas.Add(pregunta);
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

            return preguntas;
        }

        /// <summary>
        /// Metodo que obtine las opciones por pregunta.
        /// </summary>
        /// <param name="idPregunta">Identificador de la pregunta.</param>
        /// <returns>Conjunto de opciones por pregunta.</returns>
        public List<EntOpcion> obtenerOpcionesPoPregunta(int idPregunta)
        {
            List<EntOpcion> opciones = new List<EntOpcion>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT opcion.idOpcion, valores.valor AS opcion, opcion.valor
                                        FROM tb_OpcionesPorPregunta opcion
                                        INNER JOIN tb_CatValores valores
                                        ON valores.idGrupo = opcion.idGrupo AND valores.clave = opcion.clave
                                        WHERE opcion.idPregunta = @idPregunta";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idPregunta", SqlDbType.Int);
                    comQuery.Parameters["@idPregunta"].Value = idPregunta;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntOpcion opcion = new EntOpcion();
                            opcion.idOpcion = Convert.ToInt32(dr["idOpcion"]);
                            opcion.opcion = Convert.ToString(dr["opcion"]);
                            opcion.valor = Convert.ToInt32(dr["valor"]);

                            opciones.Add(opcion);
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

            return opciones;
        }

        /// <summary>
        /// Metodo que obtine la opcion de respuesta por pregunta.
        /// </summary>
        /// <param name="idPregunta">Identificador de la pregunta.</param>
        /// <param name="idEnvio">Identificador del envio de la evaluacion.</param>
        /// <returns>Opcion de respuesta de la pregunta.</returns>
        public int obtenerOpcionPoPregunta(int idPregunta, int idEnvio)
        {
            int idOpcion = 0;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT respuesta.idOpcion
                                        FROM tb_Respuestas respuesta
                                        WHERE respuesta.idPregunta = @idPregunta
                                        AND respuesta.idEnvio = @idEnvio";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idPregunta", SqlDbType.Int);
                    comQuery.Parameters["@idPregunta"].Value = idPregunta;
                    comQuery.Parameters.Add("@idEnvio", SqlDbType.Int);
                    comQuery.Parameters["@idEnvio"].Value = idEnvio;

                    connection.Open();

                    idOpcion = (int) comQuery.ExecuteScalar();

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return idOpcion;
        }


        /// <summary>
        /// Metodo que valida si exite el registro de un archivo adjunto de una guia.
        /// </summary>
        /// <param name="idGuia">Identificador de la guia.</param>
        /// <param name="idEnvio">Identificador del envio de la evaluacion.</param>
        /// <returns>retorna una entidad respuesta</returns>
        public EntRespuesta existeArchivoAdjunto(int idEnvio, int idGuia)
        {
            EntRespuesta resultado = new EntRespuesta();
            string query = "";

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    query = @"SELECT COUNT(*) AS conteo
                                        FROM tb_ArchivosIdentificacion archivo
                                        WHERE archivo.idGuia = @idGuia
                                        AND archivo.idEnvio = @idEnvio";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idGuia", SqlDbType.Int);
                    comQuery.Parameters["@idGuia"].Value = idGuia;
                    comQuery.Parameters.Add("@idEnvio", SqlDbType.Int);
                    comQuery.Parameters["@idEnvio"].Value = idEnvio;

                    connection.Open();

                    int conteo = (int)comQuery.ExecuteScalar();

                    resultado.respuesta = conteo > 0;

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                query = query.Replace("@idGuia", idGuia.ToString());
                query = query.Replace("@idEnvio", idEnvio.ToString());
                resultado.mensaje = "código de seguimiento No: " + UtRespuesta.siguiente();
                resultado.esExcepcion = true;
                log.Error(resultado.mensaje + " " + query, ex);
                return resultado;
                throw new ApplicationException(resultado.mensaje + ex.Message);
            }
            return resultado;
        }

        /// <summary>
        /// Metodo que valida si exite el registro de la respuesta de una guia.
        /// </summary>
        /// <param name="idPregunta">Identificador de la pregunta.</param>
        /// <param name="idEnvio">Identificador del envio de la evaluacion.</param>
        /// <returns>True si existe la respuesta de la pregunta, en caso contrario false.</returns>
        public EntRespuesta existeRespuestaPregunta(int idPregunta, int idEnvio)
        {
            EntRespuesta resultado = new EntRespuesta();
            string query = "";
             
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                     query = @"SELECT COUNT(*) AS conteo
                                        FROM tb_Respuestas respuesta
                                        WHERE respuesta.idPregunta = @idPregunta
                                        AND respuesta.idEnvio = @idEnvio";
  
                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idPregunta", SqlDbType.Int);
                    comQuery.Parameters["@idPregunta"].Value = idPregunta;
                    comQuery.Parameters.Add("@idEnvio", SqlDbType.Int);
                    comQuery.Parameters["@idEnvio"].Value = idEnvio;

                    connection.Open();

                    int conteo = (int) comQuery.ExecuteScalar();

                    resultado.respuesta = conteo > 0;

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                query = query.Replace("@idPregunta", idPregunta.ToString());
                query = query.Replace("@idEnvio", idEnvio.ToString());
                resultado.mensaje = "código de seguimiento No: " + UtRespuesta.siguiente();
                resultado.esExcepcion = true;
                log.Error(resultado.mensaje+" "+query, ex);
                return resultado;
                throw new ApplicationException(resultado.mensaje+ex.Message);
            }
            return resultado;
        }
        /// <summary>
        /// Metodo que valida si exite el registro de resultado de guia.
        /// </summary>
        /// <param name="idEnvio">Identificador del envio de la evaluacion.</param>
        /// <returns>True si existe resultado, en caso contrario false.</returns>
        public bool existeResultadoGuia(int idEnvio)
        {
            bool resultado = false;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT COUNT(*) AS conteo
                                        FROM tb_ResultadoGuia resultado
                                        WHERE resultado.idEnvio = @idEnvio";
                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEnvio", SqlDbType.Int);
                    comQuery.Parameters["@idEnvio"].Value = idEnvio;
                    connection.Open();
                    int conteo = (int)comQuery.ExecuteScalar();
                    resultado = conteo > 0;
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
        /// Metodo que crea el registro de la respuesta de una pregunta.
        /// </summary>
        /// <param name="idOpcion">Identificador de la opcion pregunta.</param>
        /// <param name="idPregunta">Identificador de la pregunta.</param>
        /// <param name="idEnvio">Identificador del envio de la evaluacion.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        public EntRespuesta registrarRespuestaPregunta(int idOpcion, int idPregunta, int idEnvio)
        {
            EntRespuesta resultado = new EntRespuesta();
            string insert = "";
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    insert = @"INSERT tb_Respuestas (idOpcion, idPregunta, idEnvio)
                                        VALUES (@idOpcion, @idPregunta, @idEnvio)";

                    SqlCommand comInsert = new SqlCommand(insert, connection);
                    comInsert.Parameters.Add("@idOpcion", SqlDbType.Int);
                    comInsert.Parameters["@idOpcion"].Value = idOpcion;
                    comInsert.Parameters.Add("@idPregunta", SqlDbType.Int);
                    comInsert.Parameters["@idPregunta"].Value = idPregunta;
                    comInsert.Parameters.Add("@idEnvio", SqlDbType.Int);
                    comInsert.Parameters["@idEnvio"].Value = idEnvio;

                    connection.Open();

                    int numFilasInsert = comInsert.ExecuteNonQuery();

                    resultado.respuesta = numFilasInsert > 0;

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                insert = insert.Replace("@idPregunta", idPregunta.ToString());
                insert = insert.Replace("@idEnvio", idEnvio.ToString());
                insert = insert.Replace("@idOpcion", idOpcion.ToString());
                resultado.mensaje = "código de seguimiento No: " + UtRespuesta.siguiente();
                resultado.esExcepcion = true;
                log.Error(resultado.mensaje + " " + insert, ex);
                return resultado;
                throw new ApplicationException(resultado.mensaje + ex.Message);
            }

            return resultado;
        }

        /// <summary>
        /// Metodo que actuliza el registro de la respuesta de una pregunta.
        /// </summary>
        /// <param name="idOpcion">Identificador de la opcion pregunta.</param>
        /// <param name="idPregunta">Identificador de la pregunta.</param>
        /// <param name="idEnvio">Identificador del envio de la evaluacion.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario false.</returns>
        public EntRespuesta actualizarRespuestaPregunta(int idOpcion, int idPregunta, int idEnvio)
        {
            EntRespuesta resultado = new EntRespuesta();
            string update = "";
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    update = @"UPDATE tb_Respuestas SET idOpcion = @idOpcion 
                                        WHERE idPregunta = @idPregunta AND idEnvio = @idEnvio";

                    SqlCommand comUpdate = new SqlCommand(update, connection);
                    comUpdate.Parameters.Add("@idOpcion", SqlDbType.Int);
                    comUpdate.Parameters["@idOpcion"].Value = idOpcion;
                    comUpdate.Parameters.Add("@idPregunta", SqlDbType.Int);
                    comUpdate.Parameters["@idPregunta"].Value = idPregunta;
                    comUpdate.Parameters.Add("@idEnvio", SqlDbType.Int);
                    comUpdate.Parameters["@idEnvio"].Value = idEnvio;

                    connection.Open();

                    int numFilasUpdate = comUpdate.ExecuteNonQuery();

                    resultado.respuesta = numFilasUpdate > 0;

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                update = update.Replace("@idPregunta", idPregunta.ToString());
                update = update.Replace("@idEnvio", idEnvio.ToString());
                update = update.Replace("@idOpcion", idOpcion.ToString());
                resultado.mensaje = "código de seguimiento No: " + UtRespuesta.siguiente();
                resultado.esExcepcion = true;
                log.Error(resultado.mensaje + " " + update, ex);
                return resultado;
                throw new ApplicationException(resultado.mensaje + ex.Message);
            }

            return resultado;
        }

        /// <summary>
        /// Metodo que retorna los identificadores de los empleados con base al identificadoe de la empresa
        /// y el identificador del centro de trabajo para primera vez.
        /// </summary>
        /// <param name="idEmpresa"> Indentificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>Conjunto de identificadores de usuarios.</returns>
        public List<int> obtenerEmpleadosPrimeraVezTodos(int idEmpresa, int idCentroDeTrabajo)
        {
            List<int> empleados = new List<int>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT empleado.idEmpleado 
                                        FROM tb_Empleados empleado
                                        INNER JOIN tb_EmpleadoCentroDeTrabajo empleadoCentro
                                        ON empleadoCentro.idEmpleado = empleado.IdEmpleado
                                        AND empleadoCentro.clave = '1' 
                                        WHERE empleado.IdEmpresa = @idEmpresa
                                        AND empleado.Estatus = 1
                                        AND empleadoCentro.idCentroDeTrabajo = @idCentroDeTrabajo
                                        AND empleado.IdEmpleado IN (SELECT idEmpleado FROM tb_AccesoUsuariosColaborador)";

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
                            empleados.Add(Convert.ToInt32(dr["idEmpleado"]));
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

        public List<int> obtenerEmpleadosPrimeraVezTodosSindicato(int idEmpresa, int idCentroDeTrabajo)
        {
            List<int> empleados = new List<int>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
             
                    string query = @"SELECT  empleado.IdEmpleado FROM tb_Empleados empleado  
                    INNER JOIN tb_AccesoUsuariosColaborador acCol
                    ON acCol.IdEmpleado = empleado.IdEmpleado
                    AND acCol.IdEstatus = 1
                    INNER JOIN tb_EmpleadoCentroDeTrabajo empleCent                           
                    ON empleCent.idEmpleado = acCol.IdEmpleado                           
                    AND empleCent.clave='1'                          
                    INNER JOIN tb_CentroDeTrabajo centro               
                    ON centro.idCentroDeTrabajo = empleCent.idCentroDeTrabajo    
                    AND centro.estatus = 1                          
                    INNER JOIN tb_Empresas empresa             
                    ON empresa.IdEmpresa = centro.idEmpresa     
                    where empresa.Estatus = 1   
                    and empresa.IdEmpresa = @idEmpresa  AND empleCent.idCentroDeTrabajo = @idCentroDeTrabajo";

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
                            empleados.Add(Convert.ToInt32(dr["idEmpleado"]));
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



        

        /// <summary>
        /// Metodo que retorna los identificadores de los empleados con base al identificadoe de la empresa
        /// y el identificador del centro de trabajo para nuevo ingreso.
        /// </summary>
        /// <param name="idEmpresa"> Indentificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>Conjunto de identificadores de usuarios.</returns>
        public List<int> obtenerEmpleadosNuevoIngresoTodos(int idEmpresa, int idCentroDeTrabajo)
        {
            List<int> empleados = new List<int>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT empleado.IdEmpleado idEmpleado
                        FROM tb_Empleados empleado
                        INNER JOIN tb_EmpleadoCentroDeTrabajo empleadoCentro
                        ON empleadoCentro.idEmpleado = empleado.IdEmpleado
                        AND empleadoCentro.clave = '1'
                        INNER JOIN tb_Evaluaciones evaluacion
                        ON evaluacion.idCentroDeTrabajo = empleadoCentro.idCentroDeTrabajo
                        AND evaluacion.idEmpresa = empleado.IdEmpresa
                        AND evaluacion.idGrupo = 12
                        and evaluacion.clave =  1
                        WHERE NOT EXISTS(SELECT * FROM tb_EnvioCuestionarios envio
                        WHERE envio.idEmpleado = empleado.IdEmpleado)
                        AND empleado.IdEmpresa = @idEmpresa
                        AND empleado.Estatus = 1
                        AND empleadoCentro.idCentroDeTrabajo = @idCentroDeTrabajo
                        and empleado.IdEmpleado not in (select idEmpleado from tb_AccesoUsuariosStaff)";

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
                            empleados.Add(Convert.ToInt32(dr["idEmpleado"]));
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


        public List<int> obtenerEmpleadosNuevoIngresoTodosSindicato(int idEmpresa, int idCentroDeTrabajo)
        {
            List<int> empleados = new List<int>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string queryComplemento = idCentroDeTrabajo == 0 ?
                    @" OR  NOT EXISTS(SELECT * FROM tb_EnvioCuestionarios envio WHERE envio.idEmpleado = empleado.IdEmpleado) 
                    AND empresa.IdEmpresaPadre = @idEmpresa 
                    AND empleado.Estatus = 1"   : " AND empleadoCentro.idCentroDeTrabajo = "+idCentroDeTrabajo;

                    string query = @"SELECT empleado.IdEmpleado idEmpleado 
                    FROM tb_Empleados empleado
                    INNER JOIN tb_AccesoUsuariosColaborador acCol
                    ON acCol.IdEmpleado = empleado.IdEmpleado
                    AND acCol.IdEstatus = 1
                    INNER JOIN tb_Empresas empresa
                    ON empresa.IdEmpresa = empleado.IdEmpresa
                    AND empresa.Estatus = 1
                    INNER JOIN tb_EmpleadoCentroDeTrabajo empleadoCentro 
                    ON empleadoCentro.idEmpleado = empleado.IdEmpleado 
                    AND empleadoCentro.clave='1'  
                    INNER JOIN tb_Evaluaciones evaluacion 
                    ON evaluacion.idCentroDeTrabajo = empleadoCentro.idCentroDeTrabajo 
                    AND evaluacion.idEmpresa = empleado.IdEmpresa  
                    AND evaluacion.idGrupo = 12  
                    AND evaluacion.clave =  1  
                    WHERE  NOT EXISTS (SELECT * FROM tb_EnvioCuestionarios envio WHERE envio.idEmpleado = empleado.IdEmpleado) 
                    AND empresa.IdEmpresa = 8
                    AND empleado.Estatus = 1 "+ queryComplemento;

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = idEmpresa;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            empleados.Add(Convert.ToInt32(dr["idEmpleado"]));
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

        /// <summary>
        /// Método que obtiene las configuraciones generales por nombre de sección y variable.
        /// Si la el campo Variable es vación, devuelve todas las Variables asociadas a la sección.
        /// </summary>
        /// <param name="seccionName">busca en la columna sección de la tabla tb_ConfiguracionGeneral</param>
        /// <param name="variable">busca en la columna Variable de la tabla tb_ConfiguracionGeneral</param>
        /// <returns> Una lista llave valor de los resultados encntrados.</returns>
        public List<Dictionary<string, string>> obtenerConfiguracionesGenerales(string seccionName, string variable)
        {
            DataTable dt = new DataTable();
            List<Dictionary<string, string>> resultado = new List<Dictionary<string, string>>();
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ConsultaTbConfiguracionGeneral", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@Seccion", seccionName);
                    com.Parameters.AddWithValue("@Variable", variable);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    da.Fill(dt);
                }
                foreach (DataRow dr in dt.Rows)
                {
                    Dictionary<string, string> fila = new Dictionary<string, string>();
                    foreach (DataColumn dc in dt.Columns)
                    {
                        fila.Add(dc.ColumnName, dr[dc].ToString());
                    }
                    resultado.Add(fila);
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            return resultado;
        }

        public int insertaCalificacionFinal(int idEnvio, int idGuia)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_InsertaCalificacionFinal", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@idEnvioCuestionario", idEnvio);
                    com.Parameters.AddWithValue("@idGuia", idGuia);
                    int lineasAfectadas = 0;
                    connection.Open();
                    lineasAfectadas = com.ExecuteNonQuery();

                    return lineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        /// <summary>
        /// Metodo que obtiene el catalogo con base al valor de la variable tipoCatalogo.
        /// </summary>
        /// <param name="tipoCatalogo">Representa el identificador del catalogo que se desea obtener de la BBDD.</param>
        /// <returns>Lista de opciones del catalogo.</returns>
        public List<EntCatNom035> obtenerCatalogoPorNombreGrupo(string nombreCatalogo)
        {
            List<EntCatNom035> opciones = new List<EntCatNom035>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT valores.idGrupo, valores.clave, valores.valor 
                                        FROM tb_CatGrupos grupos
                                        RIGHT JOIN tb_CatValores valores
                                        ON valores.idGrupo = grupos.idGrupo
                                        WHERE grupos.nombre = @nombreCatalogo
                                        ORDER BY valores.clave ASC";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@nombreCatalogo", SqlDbType.NChar);
                    comQuery.Parameters["@nombreCatalogo"].Value = nombreCatalogo;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntCatNom035 opcion = new EntCatNom035();
                            opcion.idGrupo = Convert.ToInt32(dr["idGrupo"]);
                            opcion.clave = Convert.ToString(dr["clave"]);
                            opcion.valor = Convert.ToString(dr["valor"]);

                            opciones.Add(opcion);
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

            return opciones;
        }

        public EntCentroDeTrabajo obtenerCentroDeTrabajoOrigen(int idEmpleado)
        {
            EntCentroDeTrabajo entCentroDeTrabajo = new EntCentroDeTrabajo();
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT centro.idCentroDeTrabajo, centro.nombre FROM tb_EmpleadoCentroDeTrabajo empc
                      INNER JOIN tb_CentroDeTrabajo centro ON centro.idCentroDeTrabajo =
                      empc.idCentroDeTrabajo where empc.idEmpleado = @idEmpleado and empc.clave = 1";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    comQuery.Parameters["@idEmpleado"].Value = idEmpleado;
                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();
                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            entCentroDeTrabajo.idCentroDeTrabajo = DBNull.Value.Equals(dr["idCentroDeTrabajo"]) ? 0 : Convert.ToInt32(dr["idCentroDeTrabajo"]);
                            entCentroDeTrabajo.nombre = DBNull.Value.Equals(dr["nombre"]) ? "" : Convert.ToString(dr["nombre"]);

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

            return entCentroDeTrabajo;
        }


        public string obtenerPlanContratado() { 
        
            try
            {
                string planContratado = "";
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                  
                    string query = " select valor.valor from tb_PlanContratado planC "
                        +" INNER JOIN tb_CatValores valor"
                        +" ON planC.idGrupo = valor.idGrupo"
                        +" AND planC.clave = valor.clave"
                        +" WHERE planC.idEmpresa = 2 ";

                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    planContratado = Convert.ToString(com.ExecuteScalar());

                    return planContratado;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public List<EntCentroDeTrabajo> obtenerCentrosAcrearEvaluacion(EntFiltrosBusqueda filtros)
        {
            List<EntCentroDeTrabajo> listaCentrosDeTrabajo = new List<EntCentroDeTrabajo>();

            try
            {
                string query = @" SELECT DISTINCT centro.idCentroDeTrabajo, empresas.IdEmpresa, empresas.DescEmpresa, centro.nombre
                FROM tb_CentroDeTrabajo centro 
                INNER JOIN tb_Empresas empresas             
                ON empresas.IdEmpresa = centro.idEmpresa                
                AND empresas.Estatus = 1                    
                WHERE centro.estatus = 1            
                and empresas.IdEmpresa IN (SELECT empre.IdEmpresa FROM tb_Empresas empre WHERE empre.IdEmpresaPadre = @idEmpresa OR empre.IdEmpresa = @idEmpresa) 
                AND (SELECT COUNT(*) FROM tb_AccesoUsuariosColaborador acol INNER JOIN tb_Empleados emple
                ON emple.IdEmpleado = acol.IdEmpleado
                INNER JOIN tb_Empresas empre ON empre.IdEmpresa = emple.IdEmpresa
                AND empre.IdEmpresa IN (SELECT empre.IdEmpresa from tb_Empresas empre WHERE empre.IdEmpresaPadre = @idEmpresa OR empre.IdEmpresa = @idEmpresa)) > 0
                AND centro.idCentroDeTrabajo 
                NOT IN (SELECT eva.idCentroDeTrabajo 
                FROM tb_Evaluaciones eva WHERE eva.idEmpresa IN
	                (SELECT empre.IdEmpresa FROM tb_Empresas empre WHERE empre.IdEmpresaPadre = @idEmpresa OR empre.IdEmpresa = @idEmpresa)  
	                AND eva.clave = 1 AND eva.idCentroDeTrabajo = centro.idCentroDeTrabajo) ";

                EntCentroDeTrabajo entCentroDeTrabajo = null;
                EntEmpresas entEmpresa = null;
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    
                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = filtros.idEmpresa;
                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            entCentroDeTrabajo = new EntCentroDeTrabajo();
                            entEmpresa = new EntEmpresas();
                            entEmpresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                            entCentroDeTrabajo.nombre = Convert.ToString(dr["nombre"]);
                            entCentroDeTrabajo.idCentroDeTrabajo = Convert.ToInt32(dr["idCentroDeTrabajo"]);
                            entCentroDeTrabajo.infoEmpresa = entEmpresa;
                            listaCentrosDeTrabajo.Add(entCentroDeTrabajo);
                        }
                    }

                   
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return listaCentrosDeTrabajo;
        }



        public List<EntCentroDeTrabajo> obtenerCentrosAfectados(EntFiltrosBusqueda filtros)
        {
            List<EntCentroDeTrabajo> listaCentrosDeTrabajo = new List<EntCentroDeTrabajo>();

            try
            {

                string queryComplemento = filtros.idCentroDeTrabajo == 0
                        ? @" UNION
                        SELECT (SELECT empresa.DescEmpresa
	                        FROM tb_Empresas empresa
	                        WHERE empresa.IdEmpresa = @idEmpresa) as corporativo,
	                        empresa.DescEmpresa  AS subEmpresa,
	                        centro.nombre, 
	                        centro.idCentroDeTrabajo,
	                        empresa.IdEmpresa
	                        FROM tb_CentroDeTrabajo centro
                        INNER JOIN tb_Empresas empresa ON empresa.IdEmpresa = centro.idEmpresa
                        AND empresa.Estatus = 1
                        INNER JOIN tb_Evaluaciones evaluacion
                        ON evaluacion.idEmpresa = empresa.IdEmpresa
                        AND evaluacion.idCentroDeTrabajo  = centro.idCentroDeTrabajo
                        AND evaluacion.idGrupo = 12 AND evaluacion.clave ='1'
                        WHERE centro.estatus = 1
                        and empresa.IdEmpresaPadre = @idEmpresa "
                        : @"  AND centro.idCentroDeTrabajo = " + filtros.idCentroDeTrabajo;


                string query = @" SELECT * FROM (
                        SELECT empresa.DescEmpresa as corporativo,
                        ''  AS subEmpresa, 
                        centro.nombre,
                        centro.idCentroDeTrabajo,
                        empresa.IdEmpresa
                        FROM tb_CentroDeTrabajo centro
                        INNER JOIN tb_Empresas empresa ON empresa.IdEmpresa = centro.idEmpresa
                        AND empresa.Estatus = 1
                        INNER JOIN tb_Evaluaciones evaluacion
                        ON evaluacion.idEmpresa = empresa.IdEmpresa
                        AND evaluacion.idCentroDeTrabajo  = centro.idCentroDeTrabajo
                        AND evaluacion.idGrupo = 12 AND evaluacion.clave ='1'
                        WHERE centro.estatus = 1
                        and empresa.IdEmpresa= @idEmpresa  " + queryComplemento + ") centros";


                EntCentroDeTrabajo entCentroDeTrabajo = null;
                EntEmpresas entEmpresa = null;
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = filtros.idEmpresa;
                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            entCentroDeTrabajo = new EntCentroDeTrabajo();
                            entEmpresa = new EntEmpresas();
                            entEmpresa.DescEmpresa = Convert.ToString(dr["corporativo"]);
                            entEmpresa.DescSubEmpresa = Convert.ToString(dr["subEmpresa"]);
                            entEmpresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                            entCentroDeTrabajo.nombre = Convert.ToString(dr["nombre"]);
                            entCentroDeTrabajo.idCentroDeTrabajo = Convert.ToInt32(dr["idCentroDeTrabajo"]);
                            entCentroDeTrabajo.infoEmpresa = entEmpresa;
                            listaCentrosDeTrabajo.Add(entCentroDeTrabajo);
                        }
                    }


                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return listaCentrosDeTrabajo;
        }


        

        public bool crearEvaluacionSindicato(int idEmpresa, int idCentroDeTrabajo)
        {
            int idEvaluacion = 0;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string insert = @"INSERT tb_Evaluaciones (idGrupo, clave, fechaInicio, fechaFin, idEmpresa, idCentroDeTrabajo) 
                                         OUTPUT inserted.idEvaluacion VALUES(12, 1, GETDATE(), GETDATE(), @idEmpresa, @idCentroDeTrabajo)";

                    SqlCommand comInsert = new SqlCommand(insert, connection);
                    comInsert.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comInsert.Parameters["@idEmpresa"].Value = idEmpresa;
                    comInsert.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comInsert.Parameters["@idCentroDeTrabajo"].Value = idCentroDeTrabajo;

                    connection.Open();

                    idEvaluacion = (int)comInsert.ExecuteScalar();

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return idEvaluacion > 0;
        }



        public EntEmpleado obtenerInformacionEmpleadoPorId(int idEmpleado)
        {
            EntEmpleado entEmpleado = null;

            try
            {
                string query = @"SELECT DISTINCT empleado.IdEmpleado, empleado.IdEmpresa, emCentro.idCentroDeTrabajo
                FROM tb_Empleados empleado
                INNER JOIN tb_EmpleadoCentroDeTrabajo emCentro
                ON emCentro.idEmpleado = empleado.IdEmpleado
                AND emCentro.idGrupo= 42 AND emCentro.clave = '1'
                WHERE empleado.IdEmpleado = @idEmpleado ";

                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    comQuery.Parameters["@idEmpleado"].Value = idEmpleado;
                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                  
                        while (dr.Read())
                        {
                            entEmpleado = new EntEmpleado();
                            entEmpleado.IdEmpleado = DBNull.Value.Equals(dr["IdEmpleado"]) ? 0: Convert.ToInt32(dr["IdEmpleado"]);                     
                            entEmpleado.idCentroDeTrabajo = DBNull.Value.Equals(dr["idCentroDeTrabajo"]) ? 0 : Convert.ToInt32(dr["idCentroDeTrabajo"]);
                            entEmpleado.IdEmpresa = DBNull.Value.Equals(dr["IdEmpresa"]) ? 0 : Convert.ToInt32(dr["IdEmpresa"]);
                        }
                    }


                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return entEmpleado;
        }

        public bool existeNotificacion(int idEmpleado, int idCentroDeTrabajo)
        {
            bool existe = false;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    //Por el momento el id de empresa siempre será dos hasta qie se define la regla de conteo para cada empresa
                    string query = @"select count(*)
                    from tb_Evaluaciones evaluacion
                    inner join tb_EnvioCuestionarios cuestionario
                    on cuestionario.idEvaluacion = evaluacion.idEvaluacion
                    and cuestionario.idEmpleado = @idEmpleado
                    inner join tb_CentroDeTrabajo centro
                    on centro.idCentroDeTrabajo = evaluacion.idCentroDeTrabajo
                    and centro.idEmpresa = evaluacion.idEmpresa
                    inner join tb_EmpleadoCentroDeTrabajo empCen
                    on empCen.idCentroDeTrabajo = centro.idCentroDeTrabajo
                    and empCen.idEmpleado =  cuestionario.idEmpleado
                    and empCen.idCentroDeTrabajo = @idCentroDeTrabajo
                    INNER JOIN dbo.tb_Empresas empresaHija                          
                            on empresaHija.IdEmpresa = evaluacion.idEmpresa                      
                            FULL outer JOIN dbo.tb_Empresas empPadre                          
                            on empPadre.IdEmpresa = empresaHija.IdEmpresaPadre
                    inner join tb_EvaluacionGuiasReferencia EReferencia  
                    on EReferencia.idEvaluacion = cuestionario.idEvaluacion
                    inner join tb_GuiasReferencia guias
                    on guias.idGuia = EReferencia.idGuia
                    full outer join tb_ArchivosIdentificacion archivos
                    on archivos.idEnvio = cuestionario.idEnvio
                    and archivos.idGuia = guias.idGuia
                    where evaluacion.clave = 1
                    and archivos.idGuia IS NULL
                    OR  evaluacion.clave = 1
                    and archivos.idGuia IS NULL;";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    comQuery.Parameters["@idEmpleado"].Value = idEmpleado;
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = idCentroDeTrabajo;

                    connection.Open();
                    int resultado = (int)comQuery.ExecuteScalar();
                    existe = resultado > 0 ? true : false;

                    connection.Close();

                }
                    
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return existe;
        }



    }
}