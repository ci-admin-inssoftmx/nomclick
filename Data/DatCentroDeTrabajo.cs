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
    public class DatCentroDeTrabajo
    {
        /// <summary>
        /// Variable de log.
        /// </summary>
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        /// <summary>
        /// metodo para llenar la lista de entidades de centros de trabajo activos
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <returns></returns>
        public List<EntCentroDeTrabajo> obtenerListaCentrosDeTrabajoActivos(int idEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = obtenerCentrosDeTrabajoActivos(idEmpresa);
                List<EntCentroDeTrabajo> lstCentroDeTrabajo = new List<EntCentroDeTrabajo>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCentroDeTrabajo centroDeTrabajo = new EntCentroDeTrabajo();
                    centroDeTrabajo.idCentroDeTrabajo = Convert.ToInt32(dr["idCentroDeTrabajo"]);
                    centroDeTrabajo.estatus = Convert.ToInt32(dr["estatus"]);
                    centroDeTrabajo.nombre = dr["nombre"].ToString();
                    lstCentroDeTrabajo.Add(centroDeTrabajo);
                }
                return lstCentroDeTrabajo;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        /// <summary>
        /// metodo para poblar datatable con los valores de base de datos de los centros de trabajo
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <returns></returns>
        private DataTable obtenerCentrosDeTrabajoActivos(int idEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append("SELECT ct.idCentroDeTrabajo " +
                                    ",ct.estatus " +
                                    ",ct.nombre " +
                                    "FROM tb_CentroDeTrabajo ct " +
                                    "where ct.idEmpresa = "+ idEmpresa +
                                    " and ct.estatus = 1 ");

                    SqlCommand com = new SqlCommand(query.ToString(), connection);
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
        /// <summary>
        /// metodo para llenar la lista de entidades de centros de trabajo activos e inactivos
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <returns></returns>
        public List<EntCentroDeTrabajo> obtenerListaCentrosDeTrabajoActivosYnoActivos(int idEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = obtenerCentrosDeTrabajoActivosYnoActivos(idEmpresa);
                List<EntCentroDeTrabajo> lstCentroDeTrabajo = new List<EntCentroDeTrabajo>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCentroDeTrabajo centroDeTrabajo = new EntCentroDeTrabajo();
                    centroDeTrabajo.idCentroDeTrabajo = Convert.ToInt16(dr["idCentroDeTrabajo"]);
                    centroDeTrabajo.estatus = Convert.ToInt16(dr["estatus"]);
                    centroDeTrabajo.nombre = dr["nombre"].ToString();
                    lstCentroDeTrabajo.Add(centroDeTrabajo);
                }
                return lstCentroDeTrabajo;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        /// <summary>
        /// metodo para poblar datatable con los valores de base de datos de los centros de trabajo
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <returns></returns>
        private DataTable obtenerCentrosDeTrabajoActivosYnoActivos(int idEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append("SELECT ct.idCentroDeTrabajo " +
                                   ",ct.estatus " +
                                   ",ct.nombre " +
                                    "FROM tb_CentroDeTrabajo ct " +
                                   "where ct.idEmpresa = " + idEmpresa );

                    SqlCommand com = new SqlCommand(query.ToString(), connection);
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

        public EntCentroDeTrabajo obtenerEmpresayCentro(int idEmpleado)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = obtenerInformacionCentroDeTrabajoIdEmpleado(idEmpleado);
                EntCentroDeTrabajo entCentroDeTrabajo = new EntCentroDeTrabajo();
                EntEmpresas Empresa = new EntEmpresas();
                DatIdentificacion di = new DatIdentificacion();
                foreach (DataRow dr in dt.Rows)
                {
                    entCentroDeTrabajo.idCentroDeTrabajo = Convert.ToInt32(dr["idCentroDeTrabajo"]);
                    entCentroDeTrabajo.nombre = dr["nombre"].ToString();
                    entCentroDeTrabajo.infoEmpresa = new EntEmpresas();
                    entCentroDeTrabajo.infoEmpresa.IdEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                    entCentroDeTrabajo.infoEmpresa.DescEmpresa = dr["descEmpresa"].ToString();
                    entCentroDeTrabajo.infoEmpresa.Empresa = new EntEmpresas();
                    if (!DBNull.Value.Equals(dr["idEmpresaPadre"]))
                    {
                        entCentroDeTrabajo.infoEmpresa.Empresa = new EntEmpresas();
                        entCentroDeTrabajo.infoEmpresa.Empresa.IdEmpresaPadre = Convert.ToInt32(dr["idEmpresaPadre"]);
                        entCentroDeTrabajo.infoEmpresa.Empresa.DescEmpresa = dr["descEmpresaPadre"].ToString();
                    }
                    string area = di.obtenerAreaPorEmpleado(idEmpleado, entCentroDeTrabajo.idCentroDeTrabajo);
                    entCentroDeTrabajo.area = area;

                }
                return entCentroDeTrabajo;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }



        /// <summary>
        /// metodo para validacion del nombre del centro de trabajo
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <param name="nombreCentro"></param>
        /// <returns></returns>
        public int existeNombreCentroDeTrabajo(int idEmpresa, string nombreCentro)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append("SELECT CASE WHEN EXISTS (SELECT 1 " +
                                    "FROM   tb_CentroDeTrabajo  WHERE  idEmpresa =" + idEmpresa +
                                    " AND  nombre = '" + nombreCentro + "'"+
                                    " ) THEN 1  ELSE 0 END "
                                    );
                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    return (int)com.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        /// <summary>
        /// metodo para insertar en base de datos el centro de trabajo 
        /// </summary>
        /// <param name="entCentroDeTrabajo"></param>
        /// <returns></returns>
        public int insertaCentroDeTrabajo(EntCentroDeTrabajo entCentroDeTrabajo)
        {
            StringBuilder query = new StringBuilder();

            int lineasAfectadas = 0;

            int idNivelCT = manipularRegistroCT(entCentroDeTrabajo);

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    query.Append("INSERT INTO dbo.tb_CentroDeTrabajo ");
                    query.Append("(estatus ");
                    query.Append(",nombre ");
                    query.Append(",responsable ");
                    query.Append(",calle ");
                    query.Append(",numeroExterior ");
                    query.Append(",numeroInterior ");
                    query.Append(",telefono ");
                    query.Append(",idCP ");
                    query.Append(",idEmpresa ");
                    query.Append(",idNivel) ");
                    query.Append("VALUES");
                    query.Append("( " + entCentroDeTrabajo.estatus);
                    query.Append(", '" + entCentroDeTrabajo.nombre+ "'");
                    query.Append(", '" + entCentroDeTrabajo.responsable + "'");
                    query.Append(", '" + entCentroDeTrabajo.calle + "'");
                    query.Append(", '" + entCentroDeTrabajo.numeroExterior + "'");
                    query.Append(", '" + entCentroDeTrabajo.numeroInterior + "'");
                    query.Append(", " + entCentroDeTrabajo.telefono);
                    query.Append(", " + entCentroDeTrabajo.infoCP.IdCP);
                    query.Append(", "+ entCentroDeTrabajo.infoEmpresa.IdEmpresa);
                    query.Append(", " + idNivelCT + ")");

                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    connection.Open();

                    lineasAfectadas = com.ExecuteNonQuery();

                    return lineasAfectadas > 0 ? idNivelCT : lineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        /// <summary>
        /// Recupera los centros de trabajo con base al identificador de la empresa/sub-empresa.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa/sub-empresa.</param>
        /// <returns>Coleccion de centros de trabajo.</returns>
        public List<EntCentroDeTrabajo> obtenerCentrosDeTrabajo(int idEmpresa)
        {
            List<EntCentroDeTrabajo> opciones = new List<EntCentroDeTrabajo>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT cenTrabajo.idCentroDeTrabajo, cenTrabajo.nombre 
                                    FROM tb_CentroDeTrabajo cenTrabajo
                                    WHERE cenTrabajo.idEmpresa = @idEmpresa
                                    AND cenTrabajo.estatus = 1
                                    ORDER BY cenTrabajo.nombre ASC";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = idEmpresa;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntCentroDeTrabajo opcion = new EntCentroDeTrabajo();
                            opcion.idCentroDeTrabajo = Convert.ToInt32(dr["idCentroDeTrabajo"]);
                            opcion.nombre = Convert.ToString(dr["nombre"]);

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
        /// Recupera los centros de trabajo con base al identificador de la empresa/sub-empresa que cuente con empleados activos.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa/sub-empresa.</param>
        /// <returns>Coleccion de centros de trabajo.</returns>
        public List<EntCentroDeTrabajo> obtenerCentrosDeTrabajoCarpetaDigital(int idEmpresa)
        {
            List<EntCentroDeTrabajo> opciones = new List<EntCentroDeTrabajo>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT cenTrabajo.idCentroDeTrabajo, cenTrabajo.nombre 
                                    FROM tb_CentroDeTrabajo cenTrabajo
                                    WHERE cenTrabajo.idEmpresa = @idEmpresa
                                    AND (Select count(*) from tb_EmpleadoCentroDeTrabajo  empCent 
                                         INNER JOIN tb_Empleados empleado ON empleado.IdEmpleado = empCent.idEmpleado and empleado.Estatus = 1
	                                     INNER JOIN tb_EnvioCuestionarios envio ON envio.idEmpleado = empleado.IdEmpleado
	                                     INNER JOIN tb_Evaluaciones evaluacion ON evaluacion.idEvaluacion = envio.idEvaluacion 
	                                     AND evaluacion.idGrupo = 12 AND evaluacion.clave = 1
	                                     INNER JOIN tb_ArchivosIdentificacion aiden ON aiden.idEnvio = envio.idEnvio
	                                     INNER JOIN tb_AccesoUsuariosColaborador colaborador ON colaborador.IdEmpleado = envio.idEmpleado
                                         WHERE empCent.idCentroDeTrabajo = cenTrabajo.idCentroDeTrabajo) > 0								
                                    AND cenTrabajo.estatus = 1
                                    ORDER BY cenTrabajo.nombre ASC";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = idEmpresa;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntCentroDeTrabajo opcion = new EntCentroDeTrabajo();
                            opcion.idCentroDeTrabajo = Convert.ToInt32(dr["idCentroDeTrabajo"]);
                            opcion.nombre = Convert.ToString(dr["nombre"]);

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
        /// metodo de acceso a datos paara actualizar el estatus del centro de baja a 0
        /// </summary>
        /// <param name="idCentroDeTrabajo"></param>
        /// <returns></returns>
        public int bajaLogicaCentroDeTrabajo(int idCentroDeTrabajo)
        {
            StringBuilder query = new StringBuilder();
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    query.Append("UPDATE dbo.tb_CentroDeTrabajo " +
                                    "SET estatus = 0 " +
                                    "WHERE idCentroDeTrabajo = " + idCentroDeTrabajo);
                    SqlCommand com = new SqlCommand(query.ToString(), connection);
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
        public EntCentroDeTrabajo obtenerInformacionCentroDeTrabajoPorId(int idCentroDeTrabajo)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = obtenerInformacionCentroDeTrabajo(idCentroDeTrabajo);
                EntCentroDeTrabajo entCentroDeTrabajo = new EntCentroDeTrabajo();
                EntEmpresas Empresa = new EntEmpresas();
                foreach (DataRow dr in dt.Rows)
                {
                    entCentroDeTrabajo.idCentroDeTrabajo = Convert.ToInt32(dr["idCentroDeTrabajo"]);
                    entCentroDeTrabajo.nombre = dr["nombre"].ToString();
                    entCentroDeTrabajo.estatus = Convert.ToInt32(dr["estatus"]);
                    entCentroDeTrabajo.responsable = dr["responsable"].ToString();
                    entCentroDeTrabajo.calle = dr["calle"].ToString();
                    entCentroDeTrabajo.numeroExterior = dr["numeroExterior"].ToString();
                    entCentroDeTrabajo.numeroInterior = dr["numeroInterior"].ToString();
                    entCentroDeTrabajo.telefono = dr["telefono"].ToString();
                    entCentroDeTrabajo.idNivel = Convert.ToInt32(dr["idNivel"]);
                    entCentroDeTrabajo.infoCP = new EntCodigosPostales();
                    entCentroDeTrabajo.infoCP.CodigoPostal = dr["codigoPostal"].ToString();
                    entCentroDeTrabajo.infoCP.IdColonia = dr["idColonia"].ToString();
                    entCentroDeTrabajo.infoCP.DescColonia = dr["descColonia"].ToString();
                    entCentroDeTrabajo.infoCP.DescDelegacionMunicipio = dr["descDelegMunic"].ToString();
                    entCentroDeTrabajo.infoCP.DescCiudad = dr["descCiudad"].ToString();
                    entCentroDeTrabajo.infoCP.DescEstado = dr["descEstado"].ToString();
                    entCentroDeTrabajo.infoCP.DescPais = dr["descPais"].ToString();
                    entCentroDeTrabajo.infoEmpresa = new EntEmpresas();
                    entCentroDeTrabajo.infoEmpresa.IdEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                    entCentroDeTrabajo.infoEmpresa.DescEmpresa = dr["descEmpresa"].ToString();
                    entCentroDeTrabajo.infoEmpresa.Empresa = new EntEmpresas();
                    if (!DBNull.Value.Equals(dr["idEmpresaPadre"]))
                    {
                        entCentroDeTrabajo.infoEmpresa.Empresa = new EntEmpresas();
                        entCentroDeTrabajo.infoEmpresa.Empresa.IdEmpresaPadre = Convert.ToInt32(dr["idEmpresaPadre"]);
                        entCentroDeTrabajo.infoEmpresa.Empresa.DescEmpresa = dr["descEmpresaPadre"].ToString();
                    }
                   
                }
                return entCentroDeTrabajo;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        /// <summary>
        /// metodo para poblar datatable con los valores de base de datos de un centro de trabajo por id
        /// </summary>
        /// <param name="idCentroDeTrabajo"></param>
        /// <returns></returns>
        private DataTable obtenerInformacionCentroDeTrabajo(int idCentroDeTrabajo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append(" select                               ");
                    query.Append(" ct.idCentroDeTrabajo,				");
                    query.Append(" ct.nombre,							");
                    query.Append(" ct.estatus, 							");
                    query.Append(" ct.responsable,						");
                    query.Append(" ct.calle,							");
                    query.Append(" ct.numeroExterior,					");
                    query.Append(" ct.numeroInterior,					");
                    query.Append(" ct.telefono,							");
                    query.Append(" ct.idNivel,							");
                    query.Append(" cp.CodigoPostal as codigoPostal, 	");
                    query.Append(" cp.IdColonia as idColonia,			");
                    query.Append(" cp.DescColonia as descColonia, 		");
                    query.Append(" cp.DescDelegMunic as descDelegMunic, ");
                    query.Append(" cp.DescCiudad as descCiudad, 		");
                    query.Append(" cp.DescEstado as descEstado, 		");
                    query.Append(" cp.DescPais as descPais,				");
                    query.Append(" em.IdEmpresa as idEmpresa,			");
                    query.Append(" em.DescEmpresa as descEmpresa,		");
                    query.Append(" emp.IdEmpresaPadre as idEmpresaPadre,");
                    query.Append(" emp.DescEmpresa as descEmpresaPadre	");
                    query.Append(" from dbo.tb_CentroDeTrabajo ct 		");
                    query.Append(" INNER JOIN dbo.tb_CodigosPostales cp ");
                    query.Append(" on cp.IdCP = ct.idCP 				");
                    query.Append(" INNER JOIN dbo.tb_Empresas em		");
                    query.Append(" on em.IdEmpresa = ct.idEmpresa		");
                    query.Append(" FULL OUTER JOIN dbo.tb_Empresas emp		");
                    query.Append(" on emp.IdEmpresa = em.IdEmpresaPadre	");
                    query.Append(" where idCentroDeTrabajo = " + idCentroDeTrabajo);

                    SqlCommand com = new SqlCommand(query.ToString(), connection);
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

        private DataTable obtenerInformacionCentroDeTrabajoIdEmpleado(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append(" select                                                          ");
                    query.Append(" empCentro.idEmpleado,                                           ");
                    query.Append(" empCentro.idCentroDeTrabajo,                                    ");
                    query.Append(" centro.nombre,                                                  ");
                    query.Append(" em.IdEmpresa as idEmpresa,                                      ");
                    query.Append(" em.DescEmpresa as descEmpresa,                                  ");
                    query.Append(" emp.IdEmpresaPadre as idEmpresaPadre,                           ");
                    query.Append(" emp.DescEmpresa as descEmpresaPadre                             ");
                    query.Append(" from tb_EmpleadoCentroDeTrabajo empCentro                       ");
                    query.Append(" 	FULL outer JOIN dbo.tb_CentroDeTrabajo centro ON               ");
                    query.Append(" 	centro.idCentroDeTrabajo = empCentro.idCentroDeTrabajo         ");
                    query.Append(" 	INNER JOIN dbo.tb_Empresas em		                           ");
                    query.Append(" 	on em.IdEmpresa = centro.idEmpresa		                       ");
                    query.Append(" 	FULL outer JOIN dbo.tb_Empresas emp		                       ");
                    query.Append(" 	on emp.IdEmpresa = em.IdEmpresaPadre	                       ");
                    query.Append("  where empCentro.idEmpleado = " + IdEmpleado                     );
                    query.Append("  and empCentro.clave = '1' ");




                    SqlCommand com = new SqlCommand(query.ToString(), connection);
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
        public int modificarCentroDeTrabajo(EntCentroDeTrabajo entCentroDeTrabajo, int idCentroDeTrabajo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append("UPDATE  dbo.tb_CentroDeTrabajo ");
                    query.Append(" SET estatus = " + entCentroDeTrabajo.estatus);
                    query.Append(",nombre = '" + entCentroDeTrabajo.nombre + "' ");
                    query.Append(",responsable = '" + entCentroDeTrabajo.responsable + "' ");
                    query.Append(",calle = '" + entCentroDeTrabajo.calle + "' ");
                    query.Append(",numeroExterior = '" + entCentroDeTrabajo.numeroExterior + "' ");
                    query.Append(",numeroInterior = '" + entCentroDeTrabajo.numeroInterior + "' ");
                    query.Append(",telefono = '" + entCentroDeTrabajo.telefono + "' ");
                    query.Append(",idCP  = " + entCentroDeTrabajo.infoCP.IdCP);
                    query.Append(",idEmpresa = '" + entCentroDeTrabajo.infoEmpresa.IdEmpresa + "' ");
                    query.Append("WHERE idCentroDeTrabajo = " + idCentroDeTrabajo);

                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    int LineasAfectadas = 0;
                    connection.Open();
                    LineasAfectadas = com.ExecuteNonQuery();

                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        /// <summary>
        /// Permite manipular el registro del CT en Niveles.
        /// </summary>
        /// <param name="ct">Datos del centro de trabajo</param>
        /// <returns>Identificador del nivel registrado.</returns>
        private int manipularRegistroCT(EntCentroDeTrabajo ct)
        {
            EntNivel nivel = new EntNivel();
            nivel.descripcion = ct.nombre;

            int idNivelCT = guardarNivel(nivel);

            return idNivelCT;
        }

        /// <summary>
        /// Permite recuperar el identificador del nivel del CT.
        /// </summary>
        /// <param name="idCentroDeTrabajo">Identificado del CT</param>
        /// <returns>El identificador del nivel del CT.</returns>
        public int obtenerIdNivelCT(int idCentroDeTrabajo)
        {
            int idNivelCT = 0;

            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    string query = @"SELECT ct.idNivel FROM tb_CentroDeTrabajo ct 
                                    WHERE ct.idCentroDeTrabajo = @idCentroDeTrabajo";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = idCentroDeTrabajo;

                    connection.Open();

                    idNivelCT = (int)comQuery.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return idNivelCT;
        }

        /// <summary>
        /// Permite modificar la desc del CT con base al identificador del nivel del CT.
        /// </summary>
        /// <param name="descripcion">Descripcion/Nombre del CT.</param>
        /// <param name="idNivelCT">Identificador del nivel del CT.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario False.</returns>
        public bool modificarNivelCT(string descripcion, int idNivelCT)
        {
            bool resultado = false;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string update = @"UPDATE tb_NivelesOrganizacionales 
                                    SET descripcion = @descripcion WHERE idNivel = @idNivel;";

                    SqlCommand comUpdate = new SqlCommand(update, connection);
                    comUpdate.Parameters.Add("@descripcion", SqlDbType.NVarChar);
                    comUpdate.Parameters["@descripcion"].Value = descripcion;
                    comUpdate.Parameters.Add("@idNivel", SqlDbType.Int);
                    comUpdate.Parameters["@idNivel"].Value = idNivelCT;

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
        /// Permite obtener los niveles inferiores con base al idPadre de los sub-niveles.
        /// </summary>
        /// <param name="idPadre">Identificador del padre de los sub-niveles.</param>
        /// <returns>Conjunto de objectos con la estructura de los niveles.</returns>
        public List<EntNivel> obtenerSubNiveles(int idPadre)
        {
            List<EntNivel> niveles = new List<EntNivel>();

            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    string query = @"SELECT nivel.idNivel, nivel.descripcion, nivel.idPadre 
                                    FROM tb_NivelesOrganizacionales nivel
                                    WHERE nivel.idPadre = @idPadre";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idPadre", SqlDbType.Int);
                    comQuery.Parameters["@idPadre"].Value = idPadre;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntNivel nivel = new EntNivel();
                            nivel.idNivel = Convert.ToInt32(dr["idNivel"]);
                            nivel.descripcion = Convert.ToString(dr["descripcion"]);
                            nivel.idPadre = Convert.ToInt32(dr["idPadre"]);

                            niveles.Add(nivel);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return niveles;
        }

        /// <summary>
        /// Valida si el nivel existe.
        /// </summary>
        /// <param name="idNivel">Identificador del nivel.</param>
        /// <returns>True si existe el registro, en caso contrario False.</returns>
        public bool nivelExistente(EntNivel nivel)
        {
            bool resultado = false;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT COUNT(*) AS conteo
                                    FROM tb_NivelesOrganizacionales nivel
                                    WHERE nivel.descripcion = @descripcion
                                    AND nivel.idPadre = @idPadre";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@descripcion", SqlDbType.NVarChar);
                    comQuery.Parameters["@descripcion"].Value = nivel.descripcion;
                    comQuery.Parameters.Add("@idPadre", SqlDbType.Int);
                    comQuery.Parameters["@idPadre"].Value = nivel.idPadre;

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
        /// Guarda el nivel con base al identificador unico del nivel del padre.
        /// </summary>
        /// <param name="nivel">Datos del nivel.</param>
        /// <returns>El identificador del nivel guardado, en caso contrario 0.</returns>
        public int guardarNivel(EntNivel nivel)
        {
            int idNivel = 0;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string insert = @"INSERT INTO tb_NivelesOrganizacionales(descripcion, idPadre) 
                                      OUTPUT inserted.idNivel VALUES(@descripcion, @idPadre)";

                    SqlCommand comInsert = new SqlCommand(insert, connection);
                    comInsert.Parameters.Add("@descripcion", SqlDbType.NVarChar);
                    comInsert.Parameters["@descripcion"].Value = nivel.descripcion;
                    comInsert.Parameters.Add("@idPadre", SqlDbType.Int);
                    comInsert.Parameters["@idPadre"].Value = nivel.idPadre;

                    connection.Open();

                    idNivel = (int)comInsert.ExecuteScalar();

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return idNivel;
        }

        /// <summary>
        /// Elimina el nivel con base al identificador unico del nivel.
        /// </summary>
        /// <param name="idNivel">Identificador del nivel.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario False.</returns>
        public bool eliminarNivel(int idNivel)
        {
            bool resultado = false;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string delete = @"DELETE FROM tb_NivelesOrganizacionales 
                                      WHERE idNivel = @idNivel AND idPadre != 0";

                    SqlCommand comDelete = new SqlCommand(delete, connection);
                    comDelete.Parameters.Add("@idNivel", SqlDbType.Int);
                    comDelete.Parameters["@idNivel"].Value = idNivel;

                    connection.Open();

                    int numFilasDelete = comDelete.ExecuteNonQuery();

                    resultado = numFilasDelete > 0;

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
    }
}
