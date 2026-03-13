using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Data
{
    public class DatPrevencion
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private const string QUERY_UPDATE_ESTATUS_RECOMENDACION = @"UPDATE {0} set
        clave = @clave 
        WHERE idPlanAccion = @idPlanDeAccion
        and {1} = @idRecomendacion ";

        private const string QUERY_UPDATE_ESTATUS_EVENTO = @"UPDATE tb_Evento set
        claveEstatus= '3' 
        WHERE idEvento = @idEvento";

        private const string QUERY_UPDATE_ESTATUS_FINALIZADA_RECOMENDACION = @"UPDATE {0} set
        clave = 3 
        WHERE idPlanAccion = @idPlanDeAccion
        and {1} = @idRecomendacion ";

        private const string QUERY_UPDATE_FECHA_REALIZACION = @"UPDATE {0} set
        fechaRealizacion = @Fecha 
        WHERE idPlanAccion = @idPlanDeAccion
        and {1} = @idRecomendacion ";

        public List<EntEmpleado> obtenerListaDeTrabajadoresPrevencion(int idEmpresa, int idCentroDeTrabajo)
        {
            try
            {
                DataTable table = obtenerListaDeTrabajadores(idEmpresa, idCentroDeTrabajo);
                List<EntEmpleado> listaDeEmpleados = new List<EntEmpleado>();
                foreach (DataRow dr in table.Rows)
                {
                    EntEmpleado EntEmp = new EntEmpleado();
                    EntEmp.Empresa = new EntEmpresas();
                    EntEmp.IdEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                    EntEmp.Empresa.IdEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                    EntEmp.ApellidoPaterno = Convert.ToString(dr["apellidoPaterno"]);
                    EntEmp.ApellidoMaterno = Convert.ToString(dr["apellidoMaterno"]);
                    EntEmp.Nombres = Convert.ToString(dr["nombres"]);
                    EntEmp.NoColaborador = Convert.ToString(dr["noColaborador"]);
                    string area = obtenerAreaPorEmpleado(EntEmp.IdEmpleado, idCentroDeTrabajo);
                    EntEmp.area = area;
                    listaDeEmpleados.Add(EntEmp);
                }
                return listaDeEmpleados;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int modificarEventoPrevencion(EntEvento evento)
        {
            int filasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    string queryUpdate = "update [dbo].[tb_Evento] "
                                                      + " set nombre = '" + evento.nombre + "'"
                                                      + " ,idClaveEvento = " + evento.idClaveEvento
                                                      + " ,sede = '" + evento.sede + "'"
                                                      + " ,tipoFormato = " + evento.tipoFormato
                                                      + " ,fechaInicio = convert(datetime,'" + evento.fechaInicio + "')"
                                                      + " ,fechaVigencia = convert(datetime,'" + evento.fechaVigencia + "')"
                                                      + " ,planPreventivo = " + evento.planPreventivo
                                                      + " ,comentarios = '" + evento.comentarios + "'"
                                                      + " ,tipoAsignacion = " + evento.tipoAsignacion
                                                      + " ,idCentroDeTrabajo = " + evento.idCentroDeTrabajo
                                                      + " ,idCategoria = " + evento.idCategoria
                                                      + " ,idDominio = " + evento.idDominio
                                                      + " ,idDimension =  " + evento.idDimension
                                                      + " where idEvento  = " + evento.idEvento;






                    SqlCommand comUpdate = new SqlCommand(queryUpdate, connection);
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

        public int confirmarAsistencia(int idEvento, int idEmpleado, string tipoAccion, int tipoAsignacion, string comentarioEvaluacion)
        {
            string queryUpdate = "";

            //grupal
            if ("Confirmar".Equals(tipoAccion) && tipoAsignacion == 1)
            {

                queryUpdate = @"UPDATE tb_EventoTrabajador
                                set invitacion = 1
                                where idEvento =  @idEvento
                                and idEmpleado = @idEmpleado";
            }

            else if ("Confirmar".Equals(tipoAccion) && tipoAsignacion == 2)  //individual
            {

                queryUpdate = @"UPDATE grupoTrabajador
                                    SET grupoTrabajador.invitacion = 1
                                    FROM tb_GrupoTrabajador grupoTrabajador
                                    INNER JOIN tb_GrupoEvento grupo
                                    ON grupo.idGrupoEvento = grupoTrabajador.idGrupoEvento
                                    INNER JOIN tb_Evento evento
                                    ON evento.idEvento = grupo.idEvento
                                    where grupoTrabajador.idEmpleado = @idEmpleado
                                    AND evento.idEvento = @idEvento;

                                    UPDATE tb_EventoTrabajador
                                    set invitacion = 1
                                    where idEvento =  @idEvento
                                    and idEmpleado = @idEmpleado
                                    and tipoAsignacion = 2;";
            }
            else if ("Completar".Equals(tipoAccion) && tipoAsignacion == 1)
            {
                queryUpdate = @"UPDATE tb_EventoTrabajador
                                set cumplio = 1,
                                comentarioEvaluacion = @comentario
                                where idEvento =  @idEvento
                                and idEmpleado = @idEmpleado";
            }
            else
            {
                queryUpdate = @"UPDATE grupoTrabajador
                                    SET grupoTrabajador.cumplio = 1
                                    FROM tb_GrupoTrabajador grupoTrabajador
                                    INNER JOIN tb_GrupoEvento grupo
                                    ON grupo.idGrupoEvento = grupoTrabajador.idGrupoEvento
                                    INNER JOIN tb_Evento evento
                                    ON evento.idEvento = grupo.idEvento
                                    where grupoTrabajador.idEmpleado = @idEmpleado
                                    AND evento.idEvento = @idEvento;

                                    UPDATE tb_EventoTrabajador
                                    set cumplio = 1,
                                    comentarioEvaluacion = @comentario
                                    where idEvento =  @idEvento
                                    and idEmpleado = @idEmpleado
                                    and tipoAsignacion = 2;";
            }
          

            int filasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    SqlCommand comUpdate = new SqlCommand(queryUpdate, connection);
                    comUpdate.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    comUpdate.Parameters["@idEmpleado"].Value = idEmpleado;
                    comUpdate.Parameters.Add("@idEvento", SqlDbType.Int);
                    comUpdate.Parameters["@idEvento"].Value = idEvento;
                    comUpdate.Parameters.Add("@comentario", SqlDbType.NVarChar);
                    comUpdate.Parameters["@comentario"].Value = comentarioEvaluacion;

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

       

        public int modificarTrabajadorEventoPrevencion(EntEvento evento)
        {
            int filasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    string queryUpdate = "update [dbo].[tb_EventoTrabajador] "
                                                      + " set idEmpleado = " + evento.idEmpleado
                                                      + " where idEvento  = " + evento.idEvento;

                    SqlCommand comUpdate = new SqlCommand(queryUpdate, connection);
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



        public int modificarGruposEvento(EntGruposPrevencion grupo)
        {
            int filasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    string queryUpdate = "update [dbo].[tb_GrupoEvento] "
                                                      + " set nombreGrupo = '" + grupo.nombreGrupo + "'"
                                                      + ",fechaEvento = convert(datetime,'" + grupo.fechaEvento + "')"
                                                      + ",horaInicio = '" + grupo.horaInicio + "'"
                                                      + ",horaFin = '" + grupo.horaFin + "'"
                                                      + ",duracion = '" + grupo.duracion + "'"
                                                      + ",cupo = " + grupo.cupo
                                                      + " where idGrupoEvento  = " + grupo.idGrupo
                                                      + " AND idEvento =" + grupo.idEvento;

                    SqlCommand comUpdate = new SqlCommand(queryUpdate, connection);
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



        public EntEvento consultaInfoPrevencion(int idPrevencion, int idEmpleado)
        {

            EntEvento entEvento = new EntEvento();

            string queryGeneral = @"SELECT TOP 1  
                    evento.nombre nombre,
                    evento.idEvento idEvento,
                    evento.idClaveEvento idClaveEvento,
                    estatusEvento.valor as estatusEvento,
                    (SELECT catValores.valor FROM tb_CatValores catValores WHERE catValores.idGrupo = 31 AND catValores.clave = evento.idClaveEvento) As tipoEvento,
                    (SELECT COUNT(*) FROM tb_ArchivosEvento where idEvento = @idPrevencion) As tieneArchivo,
                    (SELECT top 1  ISNULL(NULLIF(archivo.nombreOriginalArchivo, ''), archivo.nombreArchivo) FROM tb_ArchivoTrabajadorEvento archivo where archivo.idEvento = @idPrevencion and archivo.idEmpleado=@idEmpleado) As nombreEvidenciaTrabajador,
                    evento.tipoAccion as accion,
                    evento.sede as  sede,
                    evento.tipoFormato as formato,
                    evento.fechaInicio as fechaInicio,
                    evento.fechaVigencia as fechaVigencia,
                    evento.planPreventivo as planPreventivo,
                    evento.comentarios as comentarios,
                    evento.tipoAsignacion as asignacion,
                    evento.idCategoria as categoria,
                    evento.idDominio as dominio,
                    evento.idDimension as dimension,
                    (SELECT comentarioEvaluacion from tb_EventoTrabajador where idEvento = @idPrevencion 
                        and idEmpleado=@idEmpleado)  as comentarioEvaluacion,
                    trabajador.idEmpleado as idEmpleado,
                    dbo.decryptValue(trabajador.Nombres) as nombreTrabajador,
                    dbo.decryptValue(trabajador.ApellidoPaterno) as apellidoPaterno,
                    dbo.decryptValue(trabajador.ApellidoMaterno) as   apellidoMaterno,
                    categoria.descripcion desCategoria,
                    dominioTb.descripcion desDominio,
                    dimensionTb.descripcion desDimension,
                    ISNULL(NULLIF(material.nombreOriginalArchivo, ''), material.nombreArchivo) AS nombreMaterial
                    ,ISNULL(NULLIF(evidencia.nombreOriginalArchivo, ''), evidencia.nombreArchivo) AS nombreEvidencia
                    ,evento.idPlanAccion
                    ,evento.idRecomendacion
                    ,evento.idNivel
                    ,evento.tipoRecomendacion
                    ,evento.descNivelRiesgo 
                    ,evento.descClasificacion 
                    from tb_Evento evento
                    LEFT JOIN tb_EventoTrabajador eventoT
                    ON eventoT.idEvento = evento.idEvento
                    LEFT JOIN tb_Empleados trabajador
                    ON trabajador.IdEmpleado =eventoT.idEmpleado
                    LEFT JOIN tb_Categoria categoria
                    ON categoria.idCategoria = evento.idCategoria
                    LEFT JOIN tb_Dominio dominioTb
                    ON dominioTb.idDominio = evento.idDominio
                    LEFT JOIN tb_Dimension dimensionTb
                    ON dimensionTb.idDimension = evento.idDimension
                    LEFT JOIN tb_ArchivosEvento material
                    ON material.idEvento = evento.idEvento
                    and material.tipo='material'
                    LEFT JOIN tb_ArchivosEvento evidencia
                    ON evidencia.idEvento = evento.idEvento
                    and evidencia.tipo='evidencia'  
                    LEFT JOIN tb_CatValores estatusEvento ON estatusEvento.idGrupo = evento.idGrupoEstatus and estatusEvento.clave=evento.claveEstatus                                  
                    where evento.idEvento = @idPrevencion";
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    SqlCommand comQuery = new SqlCommand(queryGeneral, connection);
                    comQuery.Parameters.Add("@idPrevencion", SqlDbType.Int);
                    comQuery.Parameters["@idPrevencion"].Value = idPrevencion;
                    comQuery.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    comQuery.Parameters["@idEmpleado"].Value = idEmpleado;
                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {

                            entEvento.nombre = dr["nombre"] != DBNull.Value ? Convert.ToString(dr["nombre"]) : "";
                            entEvento.tipoAccion = dr["accion"] != DBNull.Value ? Convert.ToInt32(dr["accion"]) : 0;
                            if (entEvento.tipoAccion == 1) entEvento.tipoAccionDesc = "Evento";
                            else entEvento.tipoAccionDesc = "Recomendación";
                            entEvento.evento = dr["tipoEvento"] != DBNull.Value ? Convert.ToString(dr["tipoEvento"]) : "";
                            entEvento.descEstatusEvento = dr["estatusEvento"] != DBNull.Value ? Convert.ToString(dr["estatusEvento"]) : "";
                            entEvento.idEvento = dr["idEvento"] != DBNull.Value ? Convert.ToInt32(dr["idEvento"]) : 0;
                            entEvento.sede = dr["sede"] != DBNull.Value ? Convert.ToString(dr["sede"]) : "";
                            entEvento.idCategoria = dr["categoria"] != DBNull.Value ? Convert.ToInt32(dr["categoria"]) : 0;
                            entEvento.idDominio = dr["dominio"] != DBNull.Value ? Convert.ToInt32(dr["dominio"]) : 0;
                            entEvento.idDimension = dr["dimension"] != DBNull.Value ? Convert.ToInt32(dr["dimension"]) : 0;
                            entEvento.idFormato = dr["formato"] != DBNull.Value ? Convert.ToInt32(dr["formato"]) : 0;
                            entEvento.idEmpleado = dr["idEmpleado"] != DBNull.Value ? Convert.ToInt32(dr["idEmpleado"]) : 0;
                            if (entEvento.idFormato == 1) entEvento.formato = "Presencial";
                            else entEvento.formato = "Virtual";
                            entEvento.fechaInicio = dr["fechaInicio"] != DBNull.Value ? Convert.ToDateTime(dr["fechaInicio"]).ToString("dd/MM/yyyy") : "";
                            entEvento.fechaVigencia = dr["fechaVigencia"] != DBNull.Value ? Convert.ToDateTime(dr["fechaVigencia"]).ToString("dd/MM/yyyy") : "";
                            entEvento.idPlanPreventivo = dr["planPreventivo"] != DBNull.Value ? Convert.ToInt32(dr["planPreventivo"]) : 0;
                            if (entEvento.idPlanPreventivo == 1) entEvento.planPreventivo = "Si";
                            else entEvento.planPreventivo = "No";
                            entEvento.comentarios = dr["comentarios"] != DBNull.Value ? Convert.ToString(dr["comentarios"]) : "";
                            entEvento.idAsignacion = dr["asignacion"] != DBNull.Value ? Convert.ToInt32(dr["asignacion"]) : 0;
                            if (entEvento.idAsignacion == 1) entEvento.asignacion = "Individual";
                            else entEvento.asignacion = "Grupal";
                            entEvento.tieneArchivos = dr["tieneArchivo"] != DBNull.Value ? Convert.ToInt32(dr["tieneArchivo"]) : 0;
                            string nombre = dr["nombreTrabajador"] != DBNull.Value ? Convert.ToString(dr["nombreTrabajador"]) : "";
                            string materno = dr["apellidoMaterno"] != DBNull.Value ? Convert.ToString(dr["apellidoMaterno"]) : "";
                            string paterno = dr["apellidoPaterno"] != DBNull.Value ? Convert.ToString(dr["apellidoPaterno"]) : "";
                            entEvento.nombreEmpleado = nombre + " " + paterno + " " + materno;
                            entEvento.desCategoria = dr["desCategoria"] != DBNull.Value ? Convert.ToString(dr["desCategoria"]) : "";
                            entEvento.desDominio = dr["desDominio"] != DBNull.Value ? Convert.ToString(dr["desDominio"]) : "";
                            entEvento.desDimension = dr["desDimension"] != DBNull.Value ? Convert.ToString(dr["desDimension"]) : "";
                            entEvento.idClaveEvento = dr["idClaveEvento"] != DBNull.Value ? Convert.ToString(dr["idClaveEvento"]) : "";
                            entEvento.nombreArchivoMaterial = dr["nombreMaterial"] != DBNull.Value ? Convert.ToString(dr["nombreMaterial"]) : "";
                            entEvento.nombreArchivoEvidencia = dr["nombreEvidencia"] != DBNull.Value ? Convert.ToString(dr["nombreEvidencia"]) : "";
                            entEvento.nombreEvidenciaTrabajador = dr["nombreEvidenciaTrabajador"] != DBNull.Value ? Convert.ToString(dr["nombreEvidenciaTrabajador"]) : "";
                            entEvento.comentarioEvaluacion = dr["comentarioEvaluacion"] != DBNull.Value ? Convert.ToString(dr["comentarioEvaluacion"]) : "";
                            entEvento.idPlanDeAccion = dr["idPlanAccion"] != DBNull.Value ? Convert.ToInt32(dr["idPlanAccion"]) : 0;
                            entEvento.idNivelPrioridad = dr["idNivel"] != DBNull.Value ? Convert.ToInt32(dr["idNivel"]) : 0;
                            entEvento.desNivelRiesgo = dr["descNivelRiesgo"] != DBNull.Value ? Convert.ToString(dr["descNivelRiesgo"]) : "";
                            entEvento.descClasificacion = dr["descClasificacion"] != DBNull.Value ? Convert.ToString(dr["descClasificacion"]) : "";
                            entEvento.idRecomendacion = dr["idRecomendacion"] != DBNull.Value ? Convert.ToInt32(dr["idRecomendacion"]) : 0;
                            entEvento.tipoRecomendacion = dr["tipoRecomendacion"] != DBNull.Value ? Convert.ToString(dr["tipoRecomendacion"]) : "";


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

            return entEvento;
        }

        public int bajaPrevencion(int idEvento)
        {
            int filasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    string update = @"update tb_Evento set estatus = 0 where idEvento = @idEvento";

                    SqlCommand comUpdate = new SqlCommand(update, connection);
                    comUpdate.Parameters.Add("@idEvento", SqlDbType.Int);
                    comUpdate.Parameters["@idEvento"].Value = idEvento;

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

        public List<EntEvento> obtenerPrevenciones(string modulo, int idEmpresa, int idCentroDeTrabajo)
        {
            List<EntEvento> listEntEvento = new List<EntEvento>();
            string queryComplemento = "";
            if (modulo == "Baja")
            {
                queryComplemento = "where evento.estatus = 1";

            }
            string queryGeneral = @"select evento.idEvento as idEvento, evento.nombre as nombreEvento, 
                                    (SELECT catValores.valor FROM tb_CatValores catValores WHERE catValores.idGrupo = 31 AND catValores.clave = evento.idClaveEvento) As evento,
                                    evento.tipoAsignacion As asignacion, evento.planPreventivo As planPreventivo, evento.fechaCreacion As fechaCreacion
                                    from tb_Evento evento INNER JOIN tb_Evaluaciones evaluacion 
                                    ON evaluacion.idEvaluacion = evento.idEvaluacion
                                    and evaluacion.idEmpresa = @idEmpresa
                                    and evaluacion.idCentroDeTrabajo = @idCentroDeTrabajo
                                    and evaluacion.idGrupo = 12
                                    and evaluacion.clave = 1 " + queryComplemento;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    SqlCommand comQuery = new SqlCommand(queryGeneral, connection);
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
                            EntEvento entEvento = new EntEvento();
                            entEvento.idEvento = Convert.ToInt32(dr["idEvento"]);
                            entEvento.nombre = Convert.ToString(dr["nombreEvento"]);
                            entEvento.evento = Convert.ToString(dr["evento"]);
                            if (Convert.ToInt32(dr["asignacion"]) == 1) entEvento.asignacion = "Individual";
                            else entEvento.asignacion = "Grupal";
                            if (Convert.ToInt32(dr["planPreventivo"]) == 1) entEvento.planPreventivo = "Si";
                            else entEvento.planPreventivo = "No";
                            entEvento.fechaCreacion = Convert.ToDateTime(dr["fechaCreacion"]).ToString("dd/MM/yyyy");
                            listEntEvento.Add(entEvento);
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

            return listEntEvento;
        }

        public string obtenerAreaPorEmpleado(int idEmpleado, int idCentroDeTrabajo)
        {
            try
            {
                string descripcionArea = "";
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append("SELECT  distinct subNivel.descripcion"
                                    + " FROM tb_NivelesOrganizacionales subNivel"
                                    + " INNER JOIN tb_NivelesOrganizacionales nivel"
                                    + " ON subNivel.idPadre = nivel.idNivel"
                                    + " AND nivel.descripcion = 'Área'"
                                    + " INNER JOIN tb_EmpleadoCentroDeTrabajoNiveles ectn"
                                    + " ON subNivel.idNivel = ectn.idNivel AND subNivel.idPadre = ectn.idNivelPadre"
                                    + " INNER JOIN tb_EmpleadoCentroDeTrabajo ect"
                                    + " ON ectn.idEmpleadoCentroDeTrabajo = ect.idEmpleadoCentroDeTrabajo and ect.clave='1' "
                                    + " WHERE ect.idEmpleado =" + idEmpleado
                                    + " AND ect.idCentroDeTrabajo =" + idCentroDeTrabajo);
                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    descripcionArea = Convert.ToString(com.ExecuteScalar());

                    return descripcionArea;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        private DataTable obtenerListaDeTrabajadores(int idEmpresa, int idCentroDeTrabajo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT empleado.IdEmpresa idEmpresa,"
                                    + " empleado.IdEmpleado idEmpleado,"
                                    + " empleado.NoColaborador noColaborador,"
                                    + " dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno,"
                                    + " dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno,"
                                    + " dbo.decryptValue(empleado.Nombres) nombres,"
                                    + " dbo.decryptValue(empleado.EMail) email"
                                    + " FROM tb_Empleados empleado"
                                    + " INNER JOIN tb_EmpleadoCentroDeTrabajo empleadoCentro"
                                    + " ON empleadoCentro.idEmpleado = empleado.IdEmpleado"
                                    + " AND empleadoCentro.clave = '1' "
                                    + " WHERE empleado.IdEmpresa =" + idEmpresa
                                    + " AND empleado.Estatus = 1"
                                    + " AND empleadoCentro.idCentroDeTrabajo =" + idCentroDeTrabajo);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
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
        public int guardaCamposEventoPrevencion(EntEvento evento)
        {
            int idEventoInsertado = insertaEventoPrevencion(evento);
            return idEventoInsertado;

        }


        public int insertaTrabajadoresPorEventoIndividual(int idEmpleado, int idEvento, int tipoAsignacion)
        {
            int resultado = 0;
            try
            {
                if (idEmpleado > 0)
                {
                    var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append(
                            "BEGIN IF NOT EXISTS (SELECT * FROM tb_EventoTrabajador WHERE idEvento=" + idEvento
                            +" AND idEmpleado=" + idEmpleado + " AND tipoAsignacion="+ tipoAsignacion+") "
                        + "BEGIN "
                           + "INSERT INTO [dbo].[tb_EventoTrabajador]"
                                        + "   (idEvento"
                                        + " ,idEmpleado "
                                        + " ,tipoAsignacion )"
                                            + " VALUES"
                                        + " (" + idEvento
                                        + " ," + idEmpleado
                                        + " ," + tipoAsignacion + ")"
                                        + "END "
                                        + "END ");


                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        resultado = com.ExecuteNonQuery();
                        if (resultado == 0)
                        {
                            log.Error("error al insertar el empleado en tb_EventoEmpleado, idEmpleado " + idEmpleado);
                        }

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



        public int insertaArchivosPorEvento(int idEvento, byte[] archivoBinario, string nombreArchivo, string nombreTipo, string nombreOriginal)
        {
            int filasInsertadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_InsertaArchivosEvento", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@idEvento", idEvento);
                    com.Parameters.AddWithValue("@archivo", archivoBinario);
                    com.Parameters.AddWithValue("@nombreArchivo", nombreArchivo);
                    com.Parameters.AddWithValue("@tipo", nombreTipo);
                    com.Parameters.AddWithValue("@nombreOriginal", nombreOriginal);
                    com.Parameters.Add("@id", SqlDbType.Int).Direction = ParameterDirection.Output;
                    connection.Open();
                    com.ExecuteNonQuery();
                    filasInsertadas = Convert.ToInt32(com.Parameters["@id"].Value);

                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            return filasInsertadas;
        }




        public int insertaEventoPrevencion(EntEvento evento)
        {
            int idEventoInsertado = 0;
            string fechaActual = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("INSERT INTO [dbo].[tb_Evento] "
                                   + " ([nombre] "
                                   + " ,[idGrupoEvento] "
                                   + " ,[idClaveEvento] "
                                   + " ,[sede] "
                                   + " ,[tipoFormato] "
                                   + " ,[fechaInicio] "
                                   + " ,[fechaVigencia] "
                                   + " ,[planPreventivo] "
                                   + " ,[comentarios] "
                                   + " ,[tipoAsignacion] "
                                   + " ,[idCentroDeTrabajo]"
                                   + " ,[fechaCreacion]  "
                                   + " ,[estatus]"
                                   + " ,[tipoAccion]"
                                   + " ,[idCategoria]"
                                   + " ,[idDominio]"
                                   + " ,[idDimension]"
                                   + " ,[idEmpresa]"
                                   + ",[idEvaluacion]"
                                   + ",[idPlanAccion] "
                                   + ",[idRecomendacion] "
                                   + ",[tipoRecomendacion] "
                                   + ",[idNivel] "
                                   + ",[descNivelRiesgo] "
                                   + ",[descClasificacion] "
                                   + ",[idGrupoEstatus]  "
                                   + ",[claveEstatus]) "
                             + " output INSERTED.idEvento VALUES "
                                 + "   ('" + evento.nombre + "'"
                                   + " , (select idGrupo from tb_CatGrupos where nombre = 'Tipo evento prevencion')"
                                   + " ," + evento.idClaveEvento
                                   + " ,'" + evento.sede + "'"
                                   + " ," + evento.tipoFormato
                                   + " ,convert(datetime,'" + evento.fechaInicio + "')"
                                    + " ,convert(datetime,'" + evento.fechaVigencia + "')"
                                   + " ," + evento.planPreventivo
                                   + " ,'" + evento.comentarios + "'"
                                   + " ," + evento.tipoAsignacion
                                   + " ," + evento.idCentroDeTrabajo
                                   + " ,convert(datetime,'" + fechaActual + "')"
                                    + " ,1"
                                    + "," + evento.tipoAccion
                                    + "," + evento.idCategoria
                                    + "," + evento.idDominio
                                    + "," + evento.idDimension
                                    + "," + evento.idEmpresa
                                    + "," + evento.idEvaluacion
                                    + "," + evento.idPlanDeAccion
                                    + "," + evento.idRecomendacion
                                    + ",'"+ evento.tipoRecomendacion + "'"
                                    + "," + evento.idNivelPrioridad
                                    + ",'"+ evento.desNivelRiesgo + "'"
                                    + ",'"+ evento.descClasificacion+ "'"
                                    + "," +38
                                    + ",'2')");


                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    idEventoInsertado = (int)com.ExecuteScalar();

                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return idEventoInsertado;
        }


        public int eliminaEvento(int idEvento)
        {
            int filasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("DELETE FROM tb_Evento where idEvento =" + idEvento);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    filasAfectadas = com.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return filasAfectadas;
        }



        public int eliminaTrabajadorPorEvento(int idEvento)
        {
            int filasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("DELETE FROM tb_EventoTrabajador where idEvento =" + idEvento);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    filasAfectadas = com.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return filasAfectadas;
        }


        public int eliminaTrabajadorPorGrupoEvento(int idGrupoEvento, int idEmpleado, int idEvento)
        {
            int filasAfectadas = 0;
            int filasAfectadasEvento = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    StringBuilder deleteEvento = new StringBuilder();
                    deleteEvento.Append("delete from tb_EventoTrabajador where idEvento="+ idEvento+" and idEmpleado="+ idEmpleado +" and tipoAsignacion = 2");
                    Query.Append("DELETE FROM tb_GrupoTrabajador where idGrupoEvento =" + idGrupoEvento + " AND idEmpleado=" + idEmpleado);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    SqlCommand comEvento = new SqlCommand(deleteEvento.ToString(), connection);
                    connection.Open();
                    filasAfectadas = com.ExecuteNonQuery();
                    filasAfectadasEvento = comEvento.ExecuteNonQuery();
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



        public EntListasNom035 obtenerListasNom035(int idEvaluacion)
        {
            EntListasNom035 entListasNom035 = new EntListasNom035();
            try
            {
                DataTable tableCategorias = obtenerDtCategoriasPorEvaluacion(idEvaluacion);
                DataTable tableDominios = obtenerDtDominiosPorEvaluacion(idEvaluacion);
                DataTable tableDimensiones = obtenerDtDimensionesPorEvaluacion(idEvaluacion);
                List<EntCatNom035> listaCategorias = obtenerListaDevaloresNom(tableCategorias);
                List<EntCatNom035> listaDominios = obtenerListaDevaloresNom(tableDominios);
                List<EntCatNom035> listaDimiensiones = obtenerListaDevaloresNom(tableDimensiones);
                entListasNom035.listaCategorias = listaCategorias;
                entListasNom035.listaDominios = listaDominios;
                entListasNom035.listaDimensiones = listaDimiensiones;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return entListasNom035;
        }



        private List<EntCatNom035> obtenerListaDevaloresNom(DataTable table)
        {
            List<EntCatNom035> listadeValores = new List<EntCatNom035>();
            EntCatNom035 entCatNom035;

            try
            {

                foreach (DataRow dr in table.Rows)
                {
                    entCatNom035 = new EntCatNom035();
                    entCatNom035.idGrupo = Convert.ToInt32(dr["idValor"]);
                    entCatNom035.valor = Convert.ToString(dr["descripcion"]);
                    listadeValores.Add(entCatNom035);
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            return listadeValores;

        }



        public DataTable obtenerDtCategoriasPorEvaluacion(int idEvaluacion)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(" SELECT distinct categoria.idCategoria as idValor, categoria.descripcion as descripcion FROM tb_Categoria categoria"
                                   + " LEFT JOIN tb_Dominio dominio"
                                   + " ON dominio.idCategoria = categoria.idCategoria"
                                   + " AND dominio.idDominio > 0"
                                   + " AND categoria.idCategoria > 0"
                                   + " LEFT JOIN tb_Dimension dimension"
                                   + " ON dominio.idDominio = dimension.idDominio"
                                   + " AND idDimension > 0"
                                   + " LEFT JOIN tb_Pregunta pregunta"
                                   + " ON pregunta.idDimension = dimension.idDimension"
                                   + " AND pregunta.idDimension > 0"
                                   + " LEFT JOIN tb_Evaluaciones evaluacion"
                                   + " ON evaluacion.idEvaluacion =" + idEvaluacion
                                   + " LEFT JOIN tb_EvaluacionGuiasReferencia evg"
                                   + " ON evg.idEvaluacion = evaluacion.idEvaluacion"
                                   + " AND evg.idGuia > 1"
                                   + " where pregunta.idGuia = evg.idGuia"
                                   + " GROUP BY categoria.idCategoria, categoria.descripcion");

                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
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



        public DataTable obtenerDtDominiosPorEvaluacion(int idEvaluacion)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select distinct dominio.idDominio as idValor, dominio.descripcion as descripcion from tb_Dominio dominio"
                                    + " LEFT JOIN tb_Dimension dimension"
                                    + " ON dominio.idDominio = dimension.idDominio"
                                    + " AND dominio.idDominio > 0"
                                    + " LEFT JOIN tb_Pregunta pregunta"
                                    + " ON pregunta.idDimension = dimension.idDimension"
                                    + " AND dimension.idDimension > 0"
                                    + " AND pregunta.idDimension > 0"
                                    + " LEFT JOIN tb_Evaluaciones evaluacion"
                                    + " ON evaluacion.idEvaluacion =" + idEvaluacion
                                    + " LEFT JOIN tb_EvaluacionGuiasReferencia evg"
                                    + " ON evg.idEvaluacion = evaluacion.idEvaluacion"
                                    + " AND evg.idGuia > 1"
                                    + " where pregunta.idGuia = evg.idGuia"
                                    + " GROUP BY dominio.idDominio, dominio.descripcion");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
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



        public DataTable obtenerDtDimensionesPorEvaluacion(int idEvaluacion)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(" select distinct dimension.idDimension as idValor, dimension.descripcion as descripcion from tb_Dimension dimension"
                                    + " LEFT JOIN tb_Pregunta pregunta"
                                    + " ON dimension.idDimension = pregunta.idDimension"
                                    + " AND pregunta.idDimension > 0"
                                    + " AND dimension.idDimension > 0"
                                    + " LEFT JOIN tb_Evaluaciones evaluacion"
                                    + " ON evaluacion.idEvaluacion =" + idEvaluacion
                                    + " LEFT JOIN tb_EvaluacionGuiasReferencia evg"
                                    + " ON evg.idEvaluacion = evaluacion.idEvaluacion"
                                    + " AND evg.idGuia > 1"
                                    + " where pregunta.idGuia = evg.idGuia"
                                    + " GROUP BY dimension.idDimension, dimension.descripcion ");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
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


        public byte[] obtenerArchivoBinario(int idEvento, int tipo, int idEmpleado, string tipoDoc)
        {
            try
            {
                StringBuilder query = new StringBuilder();
                if (tipo == 1)
                {
                    query.Append("SELECT TOP 1 archivos.archivo FROM tb_ArchivosEvento archivos"
                              + " WHERE archivos.idEvento = " + idEvento
                              + " AND archivos.tipo = '" + tipoDoc + "'");
                }
                else if (tipo == 2)
                {
                    query.Append("SELECT TOP 1 archivos.binario FROM tb_ArchivoTrabajadorEvento archivos"
                            + " WHERE archivos.idEvento = " + idEvento + " and idEmpleado = " + idEmpleado
                            + " AND archivos.tipo = '" + tipoDoc + "'");
                }
                else {
                    query.Append("SELECT TOP 1 archivos.archivo FROM tb_ArchivosEvento archivos"
                              + " WHERE archivos.idEvento = " + idEvento
                              + " AND archivos.tipo = '" + tipoDoc + "'");
                }


                byte[] binario;
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {                
                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    binario = com.ExecuteScalar() as Byte[];
                    return binario;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public string obtenerNombreArchivoBinario(int idEvento, int tipo,int idEmpleado, string tipoDoc)
        {
            try
            {

                StringBuilder query = new StringBuilder();
                if (tipo == 1)
                {
                    query.Append("SELECT TOP 1 "
                        + "ISNULL(NULLIF(archivos.nombreOriginalArchivo, ''), archivos.nombreArchivo) AS nombreArchivo "
                        + " FROM tb_ArchivosEvento archivos"
                        + " WHERE archivos.idEvento = " + idEvento
                        + " AND archivos.tipo = '" + tipoDoc + "'");
                }
                else if (tipo == 2)
                {
                    query.Append("SELECT TOP 1 "
                            + " ISNULL(NULLIF(archivos.nombreOriginalArchivo, ''), archivos.nombreArchivo) AS nombreArchivo "
                            + " FROM tb_ArchivoTrabajadorEvento archivos " 
                            + " WHERE archivos.idEvento = " + idEvento + " and idEmpleado = " + idEmpleado
                            + " AND archivos.tipo = '" + tipoDoc + "'");
                }
                else {
                    query.Append("SELECT TOP 1 "
                        + "ISNULL(NULLIF(archivos.nombreOriginalArchivo, ''), archivos.nombreArchivo) AS nombreArchivo "
                        + " FROM tb_ArchivosEvento archivos"
                        + " WHERE archivos.idEvento = " + idEvento
                        + " AND archivos.tipo = '" + tipoDoc + "'");
                }
                


                string nombre = "";
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    nombre = Convert.ToString(com.ExecuteScalar());
                    return nombre;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }




        public int insertarGrupos(EntGruposPrevencion grupo)
        {
            int idEventoInsertado = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("INSERT INTO [dbo].[tb_GrupoEvento] "
                                   + " (idEvento "
                                   + " ,nombreGrupo "
                                   + " ,fechaEvento "
                                   + " ,horaInicio "
                                   + " ,horaFin "
                                   + " ,duracion "
                                   + " ,cupo) "
                             + " output INSERTED.idGrupoEvento VALUES "
                                 + "   (" + grupo.idEvento
                                 + " , '" + grupo.nombreGrupo + "'"
                                 + " ,convert(datetime,'" + grupo.fechaEvento + "')"
                                 + " ,'" + grupo.horaInicio + "'"
                                 + " ,'" + grupo.horaFin + "'"
                                 + " ,'" + grupo.duracion + "'"
                                 + " ," + grupo.cupo + ")");


                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    idEventoInsertado = (int)com.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return idEventoInsertado;
        }



        public int insertarTrabajadorPorGrupo(EntEmpleado trabajador, int idGrupo)
        {
            int idEventoInsertado = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("BEGIN IF NOT EXISTS (SELECT * FROM tb_GrupoTrabajador WHERE idGrupoEvento=" + idGrupo + "  AND idEmpleado=" + trabajador.IdEmpleado + ") "
                        + "BEGIN "
                        + "INSERT INTO [dbo].[tb_GrupoTrabajador] "
                                   + " ([idGrupoEvento] "
                                   + " ,[idEmpleado] "
                                   + " ,[cumplio] "
                                   + " ,[invitacion]) "
                             + " output INSERTED.idGrupoTrabajador VALUES "
                                 + "(" + idGrupo
                                 + " , " + trabajador.IdEmpleado
                                 + " ,0"
                                 + " ,0)"
                                 + "END "
                                 + "END ");


                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    var exc = com.ExecuteScalar();
                    //4 empleado existe, 0, no se inserto, 1 se inserto
                    idEventoInsertado = exc == null ? 4 : exc != null && (int)exc > 0 ? 1 : 0;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return idEventoInsertado;
        }


        public int eleiminaTrabajadorGrupoEvento(EntEmpleado trabajador, int idGrupo)
        {
            int eliminados = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("delete from tb_GrupoTrabajador where idGrupoEvento=" + trabajador.IdEmpleado + " and idGrupoEvento=" + idGrupo);

                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();

                    //4 empleado existe, 0, no se inserto, 1 se inserto
                    eliminados = (int)com.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return eliminados;
        }



        public List<EntGruposPrevencion> obtenerGruposPorEvento(int idEvento, int idCentroDeTrabajo, string tipoAcceso, int idEmpleado)
        {
            List<EntGruposPrevencion> listaDeGrupos = new List<EntGruposPrevencion>();
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    if(tipoAcceso == "Colaborador")
                    {
                        query.Append("SELECT grupo.idGrupoEvento idGrupoEvento, " +
                                    " grupo.idEvento idEvento," + 
                                    " grupo.nombreGrupo nombreGrupo, " +
                                    " grupo.fechaEvento fechaEvento, " +
                                    " grupo.horaInicio horaInicio, " +
                                    " grupo.horaFin horaFin, " +
                                    " grupo.duracion duracion, " +
                                    " grupo.cupo cupo " +
                                    " FROM tb_GrupoEvento grupo " +
                                    " INNER JOIN tb_GrupoTrabajador grupoTrabajador " +
                                    " ON grupoTrabajador.idGrupoEvento = grupo.idGrupoEvento " +
                                    " AND grupoTrabajador.idEmpleado = " + idEmpleado +
                                    " WHERE grupo.idEvento = " + idEvento);
                    }
                    else
                    {
                        query.Append("SELECT  * FROM tb_GrupoEvento grupo WHERE grupo.idEvento =" + idEvento);
                    }

                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    EntGruposPrevencion entGruposPrevencion;

                    foreach (DataRow dr in dt.Rows)
                    {
                        entGruposPrevencion = new EntGruposPrevencion();
                        entGruposPrevencion.idGrupo = Convert.ToInt32(dr["idGrupoEvento"]);
                        entGruposPrevencion.idEvento = Convert.ToInt32(dr["idEvento"]);
                        entGruposPrevencion.nombreGrupo = Convert.ToString(dr["nombreGrupo"]);
                        entGruposPrevencion.fechaEvento = Convert.ToDateTime(dr["fechaEvento"]).ToString("dd/MM/yyyy");
                        entGruposPrevencion.horaInicio = Convert.ToString(dr["horaInicio"]);
                        entGruposPrevencion.horaFin = Convert.ToString(dr["horaFin"]);
                        entGruposPrevencion.duracion = Convert.ToString(dr["duracion"]);
                        entGruposPrevencion.cupo = Convert.ToInt32(dr["cupo"]);
                        entGruposPrevencion.trabajadores = obtenerTrabajadoresPorGrupoEvento(entGruposPrevencion.idGrupo, idCentroDeTrabajo);
                        listaDeGrupos.Add(entGruposPrevencion);
                    }

                    return listaDeGrupos;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public List<EntEmpleado> obtenerTrabajadoresPorGrupoEvento(int idGrupoEvento, int idCentroDeTrabajo)
        {

            List<EntEmpleado> listaEmpleados = new List<EntEmpleado>();
            try
            {

                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append("SELECT empleado.IdEmpleado, empleado.NoColaborador,"
                       + " dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno,"
                        + " dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno,"
                        + " dbo.decryptValue(empleado.Nombres) nombres"
                        + " FROM tb_GrupoTrabajador grupo"
                        + " INNER JOIN tb_Empleados empleado"
                        + " ON grupo.idEmpleado = empleado.IdEmpleado"
                        + " where grupo.idGrupoEvento =" + idGrupoEvento);


                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    EntEmpleado entEmpleado;

                    foreach (DataRow dr in dt.Rows)
                    {
                        entEmpleado = new EntEmpleado();
                        entEmpleado.IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]);
                        entEmpleado.NoColaborador = Convert.ToString(dr["NoColaborador"]);
                        entEmpleado.ApellidoPaterno = Convert.ToString(dr["apellidoPaterno"]);
                        entEmpleado.ApellidoMaterno = Convert.ToString(dr["apellidoMaterno"]);
                        entEmpleado.Nombres = Convert.ToString(dr["nombres"]);
                        string area = obtenerAreaPorEmpleado(entEmpleado.IdEmpleado, idCentroDeTrabajo);
                        entEmpleado.area = area;
                        listaEmpleados.Add(entEmpleado);
                    }

                    return listaEmpleados;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }






        public List<EntEmpleado> obtenerTrabajadoresPorGrupoEventoGrupal(int idGrupoEvento)
        {

            List<EntEmpleado> listaEmpleados = new List<EntEmpleado>();
            try
            {

                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append("SELECT IdEmpleado from tb_GrupoTrabajador where idGrupoEvento =" + idGrupoEvento);
                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    EntEmpleado entEmpleado;

                    foreach (DataRow dr in dt.Rows)
                    {
                        entEmpleado = new EntEmpleado();
                        entEmpleado.IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]);
                        listaEmpleados.Add(entEmpleado);
                    }

                    return listaEmpleados;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public int eliminaGrupoPorEvento(int idGrupo)
        {
            int filasAfectadas = 0;
            try
            {
                int eliminaTrabajadores = eliminaTrabajadorGrupoPorEvento(idGrupo);
                if (eliminaTrabajadores > 0)
                {

                    var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("DELETE FROM tb_GrupoEvento where idGrupoEvento =" + idGrupo);
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        filasAfectadas = com.ExecuteNonQuery();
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



        public int eliminaTrabajadorGrupoPorEvento(int idGrupo)
        {
            int filasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("DELETE FROM tb_GrupoTrabajador where idGrupoEvento =" + idGrupo);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    filasAfectadas = com.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            return filasAfectadas;
        }


        public int existeArchivoEvidenciaTrabajador(int idEvento, int idEmpleado)
        {

            int idArchivo = 0;
            try
            {            
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append("SELECT tbArc.idArchivoTrabajadorEvento FROM tb_ArchivoTrabajadorEvento tbArc"
                                  + " WHERE tbArc.idEvento =" + idEvento + " AND  tbArc.idEmpleado="+ idEmpleado);
                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    idArchivo = Convert.ToInt32(com.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return idArchivo;
        }


        public int guardaEvidenciaTrabajador(int idEvento, int idEmpleado, byte[] binario, string nombreArchivo, string tipo, string nombreOriginal)
        {
            int idArchivo = 0;

            try
            {
               
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string insert = @"INSERT INTO tb_ArchivoTrabajadorEvento output INSERTED.idArchivoTrabajadorEvento  
                    VALUES(@idEvento, @idEmpleado, @nombreArchivo, @binario, @tipo, @nombreOriginal)";

                    SqlCommand com = new SqlCommand(insert, connection);
                    com.Parameters.Add("@idEvento", SqlDbType.Int);
                    com.Parameters["@idEvento"].Value = idEvento;
                    com.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    com.Parameters["@idEmpleado"].Value = idEmpleado;
                    com.Parameters.Add("@nombreArchivo", SqlDbType.NVarChar);
                    com.Parameters["@nombreArchivo"].Value = nombreArchivo;
                    com.Parameters.Add("@binario", SqlDbType.VarBinary);
                    com.Parameters["@binario"].Value = binario;
                    com.Parameters.Add("@tipo", SqlDbType.NVarChar);
                    com.Parameters["@tipo"].Value = tipo;
                    com.Parameters.Add("@nombreOriginal", SqlDbType.NVarChar);
                    com.Parameters["@nombreOriginal"].Value = nombreOriginal;
                    connection.Open();
                    idArchivo = (int)com.ExecuteScalar();
                    connection.Close();
                }
                
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return idArchivo;
        }


        public int actualizaEvidenciaTrabajador(int idArchivo, int idEvento, int idEmpleado, byte[] binario, string nombreArchivo, string tipo, string nombreOriginal)
        {
            int filas = 0;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string insert = @"UPDATE tb_ArchivoTrabajadorEvento SET nombreArchivo=@nombreArchivo,
                     binario=@binario, tipo=@tipo, nombreOriginalArchivo=@nombreOriginal where idArchivoTrabajadorEvento=@idArchivo AND idEvento=@idEvento AND idEmpleado=@idEmpleado";

                    SqlCommand com = new SqlCommand(insert, connection);
                    com.Parameters.Add("@idArchivo", SqlDbType.Int);
                    com.Parameters["@idArchivo"].Value = idArchivo;
                    com.Parameters.Add("@idEvento", SqlDbType.Int);
                    com.Parameters["@idEvento"].Value = idEvento;
                    com.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    com.Parameters["@idEmpleado"].Value = idEmpleado;
                    com.Parameters.Add("@nombreArchivo", SqlDbType.NVarChar);
                    com.Parameters["@nombreArchivo"].Value = nombreArchivo;
                    com.Parameters.Add("@binario", SqlDbType.VarBinary);
                    com.Parameters["@binario"].Value = binario;
                    com.Parameters.Add("@tipo", SqlDbType.NVarChar);
                    com.Parameters["@tipo"].Value = tipo;
                    com.Parameters.Add("@nombreOriginal", SqlDbType.NVarChar);
                    com.Parameters["@nombreOriginal"].Value = nombreOriginal;
                    connection.Open();
                    filas = (int)com.ExecuteNonQuery();
                    connection.Close();
                }

            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            return filas;
        }



        public int aceptoInvitacionEvento(int idEvento, int idEmpleado, int tipoAsignacion)
        {

            int invitacion = 0;
            try
            {
                StringBuilder query = new StringBuilder();
                if (tipoAsignacion == 1) {
                    query.Append("  select invitacion from tb_EventoTrabajador where idEvento =" + idEvento + "  and idEmpleado =" + idEmpleado);
                } else {

                    query.Append(" select count(*) from tb_GrupoTrabajador gt"
                                       +" INNER JOIN tb_GrupoEvento gr"
                                       + "  ON gr.idGrupoEvento = gt.idGrupoEvento"
                                       + " INNER JOIN tb_Evento ev"
                                       + "  ON gr.idEvento = ev.idEvento"
                                       + "  where ev.idEvento ="+idEvento
                                       + "  and gt.idEmpleado ="+idEmpleado
                                       + "  and gt.invitacion = 1");
                }

                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                  
                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    invitacion = Convert.ToInt32(com.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return invitacion;
        }

        public int cumplioEvento(int idEvento, int idEmpleado, int tipoAsignacion)
        {

            int invitacion = 0;
            try
            {
                StringBuilder query = new StringBuilder();
                if (tipoAsignacion == 1)
                {
                    query.Append("  select cumplio from tb_EventoTrabajador where idEvento =" + idEvento + "  and idEmpleado =" + idEmpleado);
                }
                else {

                    query.Append(" select count(*) from tb_GrupoTrabajador gt"
                                       + " INNER JOIN tb_GrupoEvento gr"
                                       + "  ON gr.idGrupoEvento = gt.idGrupoEvento"
                                       + " INNER JOIN tb_Evento ev"
                                       + "  ON gr.idEvento = ev.idEvento"
                                       + "  where ev.idEvento =" + idEvento
                                       + "  and gt.idEmpleado =" + idEmpleado
                                       + "  and gt.cumplio = 1");
                }

                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    invitacion = Convert.ToInt32(com.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return invitacion;
        }

        public void modificarEstatusAFinalizadoRecomendacionPlanAccion(int idEvento, int idEmpleado)
        {
            if (1 == usuarioCumplioEvento(idEvento,idEmpleado))
            {
                EntEvento evento = obtenerInfoEvento(idEvento, idEmpleado);
                finalizarEstatusRecomendacionPlanAccion(evento);
            }
        }

        public EntEvento obtenerInfoEvento(int idEvento, int idEmpleado)
        {
            EntEvento evento = new EntEvento();

            try
            {
                string query = @"select                               "
                + " evento.idPlanAccion, 					"
                + " evento.idRecomendacion, 				"
                + " evento.tipoRecomendacion				"
                + " from tb_EventoTrabajador evTrab 		"
                + " inner join tb_Evento evento 			"
                + " on evTrab.idEvento = evento.idEvento	"
                + " where evTrab.idEvento = @idEvento "
                + " and evTrab.idEmpleado = @idEmpleado ";

                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                   

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEvento", SqlDbType.Int);
                    comQuery.Parameters["@idEvento"].Value = idEvento;
                    comQuery.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    comQuery.Parameters["@idEmpleado"].Value = idEmpleado;
                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            evento.idPlanDeAccion = Convert.ToInt32(dr["idPlanAccion"]);
                            evento.idRecomendacion = Convert.ToInt32(dr["idRecomendacion"]);
                            evento.tipoRecomendacion = Convert.ToString(dr["tipoRecomendacion"]);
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

            return evento;
        }


        private int usuarioCumplioEvento(int idEvento, int idEmpleado) {

            int cumplio = 0;
            try
            {
                StringBuilder query = new StringBuilder();
                query.Append(" select cumplio from tb_EventoTrabajador evTrab ");
                query.Append(" where evTrab.idEvento = " + idEvento);
                query.Append(" and evTrab.idEmpleado = " + idEmpleado);

                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    cumplio = Convert.ToInt32(com.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return cumplio;

        }

        public int modificarEstatusRecomendacionPlanAccion(EntEvento evento, string clave)
        {
            int filasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string tabla = obtenerTablaRecomendacion(evento.tipoRecomendacion.Trim());
                    string id = nombreIdRecomendacion(evento.tipoRecomendacion.Trim());
                    string query = string.Format(QUERY_UPDATE_ESTATUS_RECOMENDACION, tabla,id);


                    SqlCommand comUpdate = new SqlCommand(query, connection);
                    comUpdate.Parameters.Add("@idPlanDeAccion", SqlDbType.Int);
                    comUpdate.Parameters["@idPlanDeAccion"].Value = evento.idPlanDeAccion;
                    comUpdate.Parameters.Add("@idRecomendacion", SqlDbType.Int);
                    comUpdate.Parameters["@idRecomendacion"].Value = evento.idRecomendacion;
                    comUpdate.Parameters.Add("@clave", SqlDbType.NVarChar);
                    comUpdate.Parameters["@clave"].Value =clave;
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



        public int modificarFechaRealizacionPlanAccion(EntEvento evento)
        {
            int filasAfectadas = 0;
            try
            {

                string tabla = obtenerTablaRecomendacion(evento.tipoRecomendacion.Trim());
                string id = nombreIdRecomendacion(evento.tipoRecomendacion.Trim());
                string query = string.Format(QUERY_UPDATE_FECHA_REALIZACION, tabla, id);

                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                   SqlCommand comUpdate = new SqlCommand(query, connection);
                    comUpdate.Parameters.Add("@idPlanDeAccion", SqlDbType.Int);
                    comUpdate.Parameters["@idPlanDeAccion"].Value = evento.idPlanDeAccion;
                    comUpdate.Parameters.Add("@idRecomendacion", SqlDbType.Int);
                    comUpdate.Parameters["@idRecomendacion"].Value = evento.idRecomendacion;
                    comUpdate.Parameters.Add("@fecha", SqlDbType.DateTime);
                    comUpdate.Parameters["@fecha"].Value = evento.fechaInicio;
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

        public void finalizarEstatusRecomendacionPlanAccion(EntEvento evento)
        {
            int filasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string tabla = obtenerTablaRecomendacion(evento.tipoRecomendacion.Trim());
                    string id = nombreIdRecomendacion(evento.tipoRecomendacion.Trim());
                    string query = string.Format(QUERY_UPDATE_ESTATUS_FINALIZADA_RECOMENDACION, tabla, id);


                    SqlCommand comUpdate = new SqlCommand(query, connection);
                    comUpdate.Parameters.Add("@idPlanDeAccion", SqlDbType.Int);
                    comUpdate.Parameters["@idPlanDeAccion"].Value = evento.idPlanDeAccion;
                    comUpdate.Parameters.Add("@idRecomendacion", SqlDbType.Int);
                    comUpdate.Parameters["@idRecomendacion"].Value = evento.idRecomendacion;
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

        }

        private string obtenerTablaRecomendacion(string tipoRecomendacion) {
            return "categoria".Equals(tipoRecomendacion) ? "tb_PlanAccionRecomendacionesCategorias" :
                "dominio".Equals(tipoRecomendacion) ? "tb_PlanAccionRecomendacionesDominios": "tb_PlanAccionRecomendacionesCategorias";
        }

        private string nombreIdRecomendacion(string tipoRecomendacion) {
            return "categoria".Equals(tipoRecomendacion) ? "idPlanAccionRecoCat" :
                "dominio".Equals(tipoRecomendacion) ? "idPlanAccionRecoDom" : "idPlanAccionRecoCat";
        }


        public int obtenerIdEvento(int idPlanAccion, int idRecomendacion, string tipoRecomendacion)
        {

            int idEvento = 0;
            try
            {
                StringBuilder query = new StringBuilder();
                query.Append("  select evento.idEvento from tb_Evento evento where evento.idPlanAccion ="+ idPlanAccion +
                    " and evento.idRecomendacion ="+ idRecomendacion +
                    " and evento.tipoRecomendacion = '"+ tipoRecomendacion + "' ");
               
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    idEvento = Convert.ToInt32(com.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return idEvento;
        }

        public int eliminarDocumento(int idEvento, int tipo, int idEmpleado, string tipoDoc)
        {
            int respuesta = 0;

            try
            {
                StringBuilder query = new StringBuilder();
                if (tipo == 1)
                {
                    query.Append("DELETE FROM tb_ArchivosEvento "
                              + " WHERE idEvento = " + idEvento
                              + " AND tipo = '" + tipoDoc + "'");
                }
                else if (tipo == 2)
                {
                    query.Append("DELETE FROM tb_ArchivoTrabajadorEvento "
                            + " WHERE idEvento = " + idEvento + " and idEmpleado = " + idEmpleado
                            + " AND tipo = '" + tipoDoc + "'");
                }
                else {
                    query.Append("DELETE FROM tb_ArchivosEvento "
                              + " WHERE idEvento = " + idEvento
                              + " AND tipo = '" + tipoDoc + "'");
                }
                
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    respuesta = com.ExecuteNonQuery();
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return respuesta;
        }

        public bool actualizarEstatusEvento(int idEvento) {
            int filasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {                   
                    string query = string.Format(QUERY_UPDATE_ESTATUS_EVENTO, idEvento);

                    SqlCommand comUpdate = new SqlCommand(query, connection);
                    comUpdate.Parameters.Add("@idEvento", SqlDbType.Int);
                    comUpdate.Parameters["@idEvento"].Value = idEvento;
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
            return filasAfectadas > 0;
        }
    }
}
