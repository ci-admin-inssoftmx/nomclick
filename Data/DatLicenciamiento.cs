using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace com.inssoftmx.Data
{
    public  class DatLicenciamiento
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Obtiene la información de licenciamiento por empresa.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <returns>Lista de sub-empresas.</returns>
        public List<EntLicenciamiento> obtenerLicenciasPorSubEmpresas(int idEmpresa)
        {
            List<EntLicenciamiento> listaDeEmpresas = new List<EntLicenciamiento>();
            try {
                EntLicenciamiento entLicenciamiento;
                DataTable dataEmpresas = obtenerListaDeSubEmpresa(idEmpresa);
                foreach (DataRow dr in dataEmpresas.Rows)
                {
                    entLicenciamiento = new EntLicenciamiento();
                    entLicenciamiento.idEmpresa = obtenerValorInt(dr, "IdEmpresa");
                    entLicenciamiento.descEmpresa = obtenerValorString(dr, "DescEmpresa");
                    entLicenciamiento.idGrupo = obtenerValorInt(dr, "idGrupo");
                    entLicenciamiento.clave = obtenerValorString(dr, "clave");
                    entLicenciamiento.licenciasAsignadas = obtenerValorInt(dr, "licencias");
                    entLicenciamiento.esBajoDemanda = obtenerValorBajoDemanda(dr, "bajoDemanda");
                    entLicenciamiento.estatus = obtenerValorInt(dr, "estatus");
                    entLicenciamiento.descEstatus = obtenerValorString(dr, "desEstatus");
                    entLicenciamiento.licenciasEnUso = obtenerLicenciasEnUsoPorEmpresa(entLicenciamiento.idEmpresa);
                    listaDeEmpresas.Add(entLicenciamiento);
                }
            }
            catch (Exception ex) {
                log.Error(this, ex);
                log.Error("Error obteniendo los datos de las subEmpresas");
                throw new ApplicationException(ex.Message);
            }      
            return listaDeEmpresas;
        }

        /// <summary>
        /// Obtiene la información de licenciamiento por empresa.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <returns>Lista de sub-empresas.</returns>
        public List<EntLicenciamiento> obtenerLicenciasPorEmpresas(int idEmpresa)
        {
            List<EntLicenciamiento> listaDeEmpresas = new List<EntLicenciamiento>();
            try
            {
                EntLicenciamiento entLicenciamiento;
                DataTable dataEmpresas = obtenerListaDeEmpresas(idEmpresa);
                foreach (DataRow dr in dataEmpresas.Rows)
                {
                    entLicenciamiento = new EntLicenciamiento();
                    entLicenciamiento.idEmpresa = obtenerValorInt(dr, "IdEmpresa");
                    entLicenciamiento.descEmpresa = obtenerValorString(dr, "corporativo");
                    entLicenciamiento.descSubEmpresa = obtenerValorString(dr, "subempresa");
                    entLicenciamiento.idGrupo = obtenerValorInt(dr, "idGrupo");
                    entLicenciamiento.clave = obtenerValorString(dr, "clave");
                    entLicenciamiento.licenciasAsignadas = obtenerValorInt(dr, "licencias");
                    entLicenciamiento.esBajoDemanda = obtenerValorBajoDemanda(dr, "bajoDemanda");
                    entLicenciamiento.estatus = obtenerValorInt(dr, "estatus");
                    entLicenciamiento.descEstatus = obtenerValorString(dr, "desEstatus");
                    entLicenciamiento.licenciasEnUso = obtenerLicenciasEnUsoPorEmpresa(entLicenciamiento.idEmpresa);
                    listaDeEmpresas.Add(entLicenciamiento);
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                log.Error("Error obteniendo los datos de las subEmpresas");
                throw new ApplicationException(ex.Message);
            }
            return listaDeEmpresas;
        }

        


        /// <summary>
        /// Determina si son licencias bajo demanda.
        /// </summary>
        /// <param name="dr">DataRow datos del query por fila.</param>
        /// <param name="valor">Nombre del la llave a buscar</param>
        /// <returns> valor boolean.</returns>
        private bool obtenerValorBajoDemanda(DataRow dr, string valor)
        {
            return dr[valor] != DBNull.Value ? "SI".Equals(Convert.ToString(dr[valor])) : false;
        }

        /// <summary>
        /// Buscar un valor a traves de una clave y lo convierte en un tipo string.
        /// </summary>
        /// <param name="dr">DataRow datos del query por fila.</param>
        /// <param name="valor">Nombre del la llave a buscar</param>
        /// <returns>Valor string.</returns>
        private string obtenerValorString(DataRow dr, string valor) {
            return dr[valor] != DBNull.Value ? Convert.ToString(dr[valor]): "";
        }

        /// <summary>
        ///  Buscar un valor a traves de una clave y lo convierte en un tipo int.
        /// </summary>
        /// <param name="dr">DataRow datos del query por fila.</param>
        /// <param name="valor">Nombre del la llave a buscar</param>
        /// <returns> valor entero.</returns>
        private int obtenerValorInt(DataRow dr, string valor)
        {
            return dr[valor] != DBNull.Value ? Convert.ToInt32(dr[valor]) : 0;
        }


        /// <summary>
        ///  Obtiene un conjunto de filas de subempresas.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <returns>valor dataTable</returns>
        private DataTable obtenerListaDeSubEmpresa(int idEmpresa)
        {

            StringBuilder query = new StringBuilder();
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    query.Append(" SELECT empresa.IdEmpresa, ");
                    query.Append(" empresa.DescEmpresa, ");
                    query.Append(" plc.idGrupo, ");
                    query.Append(" plc.clave, ");
                    query.Append(" CASE WHEN(plc.idGrupo = 17 AND plc.clave = 6) ");
                    query.Append(" THEN plc.licencias ELSE 0 END AS licencias, ");
                    query.Append(" CASE WHEN(plc.idGrupo = 17 AND plc.clave = 6) ");
                    query.Append(" THEN 'NO' ELSE 'SI' END AS bajoDemanda, ");
                    query.Append(" empresa.Estatus estatus, ");
                    query.Append(" CASE WHEN empresa.Estatus = 1 ");
                    query.Append(" THEN 'Activo' ELSE 'Inactivo' END AS desEstatus ");
                    query.Append(" FROM tb_PlanContratado plc ");
                    query.Append(" INNER JOIN tb_Empresas empresa ");
                    query.Append(" ON empresa.IdEmpresa = plc.idEmpresa ");
                    query.Append(" AND empresa.IdEmpresaPadre =" + idEmpresa);
                    query.Append(" AND empresa.Estatus = 1");
                    query.Append(" OR empresa.IdEmpresa = plc.idEmpresa ");
                    query.Append(" AND empresa.IdEmpresa ="+idEmpresa);
                    query.Append(" AND empresa.Estatus = 1");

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
                log.Error(query.ToString());
                throw new ApplicationException(ex.Message);
            }
        }



        /// <summary>
        ///  Obtiene un conjunto de filas de subempresas.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <returns>valor dataTable</returns>
        private DataTable obtenerListaDeEmpresas(int idEmpresa)
        {
            try
            {
               
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ObtenerLicenciamiento", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@idEmpresa", idEmpresa);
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
        ///  Obtiene las licencias en uso por empresa.
        ///  Se cuenta como licencia aquellos trabajadores que se encuentran en tb_Empleados con estatus 1
        ///  que pertenecen a esa empresa. 
        ///  Los empleados con rol tipo staff no se cuentan.
        ///  Los empleados con dos accesso staff y trabajador si se cuentan como licencia.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <returns></returns>
        public int obtenerLicenciasEnUsoPorEmpresa(int idEmpresa)
        {
            int licenciasEnUso = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT DISTINCT count(*) FROM tb_AccesoUsuariosColaborador acCol
                                        INNER JOIN tb_Empleados empleado
                                        ON empleado.IdEmpleado = acCol.IdEmpleado
                                        and  empleado.IdEmpresa=@idEmpresa
                                        AND empleado.Estatus = 1
                                        INNER JOIN tb_EmpleadoCentroDeTrabajo empc 
										ON empc.idEmpleado = empleado.IdEmpleado
                                        AND empc.clave ='1'
										INNER JOIN tb_CentroDeTrabajo cen
										ON cen.idCentroDeTrabajo = empc.idCentroDeTrabajo
										AND cen.estatus = 1";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = idEmpresa;
                    connection.Open();

                    licenciasEnUso = (int)comQuery.ExecuteScalar();
                    connection.Close();
                }                
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return licenciasEnUso;
        }


        /// <summary>
        /// Obtiene las licecncias en uso de los centros de trabajo asociados a una empresa.
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <returns>Lista de centros</returns>
        public List<EntLicenciamiento> obtenerLicenciasPorCentrosDeTrabajo(int idEmpresa)
        {
            List<EntLicenciamiento> listaCentrosDeTrabajo = new List<EntLicenciamiento>();
            try
            {
                EntLicenciamiento entLicenciamiento;
                DataTable dataEmpresas = obtenerCentroSDeTrabajoPorEmpresa(idEmpresa);
                foreach (DataRow dr in dataEmpresas.Rows)
                {
                    entLicenciamiento = new EntLicenciamiento();
                    entLicenciamiento.idCentroDeTrabajo = obtenerValorInt(dr, "idCentroDeTrabajo");
                    entLicenciamiento.nombreCentroDeTrabajo = obtenerValorString(dr, "nombre");
                    int licenciasEnUso = obtenerLicenciasEnUsoPorCentroDeTrabajo(entLicenciamiento.idCentroDeTrabajo);
                    entLicenciamiento.licenciasEnUso = licenciasEnUso;
                    entLicenciamiento.estatus = licenciasEnUso > 0 ? 1 : 0;
                    entLicenciamiento.descEstatus = obtnerDescripcionEstatusCentro(licenciasEnUso);
                    listaCentrosDeTrabajo.Add(entLicenciamiento);
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                log.Error("Error obteniendo los datos de las subEmpresas");
                throw new ApplicationException(ex.Message);
            }
            return listaCentrosDeTrabajo;
        }

        private string obtnerDescripcionEstatusCentro(int licenciasEnUso) {
            return licenciasEnUso > 0 ? "Activo" : "Inactivo";

        }


        /// <summary>
        /// metodo para extraer los centros de trabajo por empresa.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <returns> datatable centros de trabajo.</returns>
        private DataTable obtenerCentroSDeTrabajoPorEmpresa(int idEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append(" SELECT ct.idCentroDeTrabajo ");
                    query.Append(" ,ct.estatus ");
                    query.Append(" ,ct.nombre ");
                    query.Append(" FROM tb_CentroDeTrabajo ct  ");
                    query.Append(" WHERE ct.idEmpresa = " + idEmpresa);
                    query.Append(" AND ct.estatus = 1 ");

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
        /// Obtiene el conteo de licecnicas usadas segun el critero de licecncias activas.
        /// </summary>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>licencias en uso.</returns>
        public int obtenerLicenciasEnUsoPorCentroDeTrabajo(int idCentroDeTrabajo)
        {
            int licenciasEnUso = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT count(*) FROM tb_AccesoUsuariosColaborador acCol
                                        INNER JOIN tb_Empleados empleado
                                        ON empleado.IdEmpleado = acCol.IdEmpleado
                                        AND empleado.Estatus = 1
                                        INNER JOIN tb_EmpleadoCentroDeTrabajo empC
                                        ON empC.idEmpleado = empleado.IdEmpleado
                                        AND empc.clave = '1' 
                                        AND empC.idCentroDeTrabajo = @idCentroTrabajo";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idCentroTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroTrabajo"].Value = idCentroDeTrabajo;
                    connection.Open();

                    licenciasEnUso = (int)comQuery.ExecuteScalar();
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return licenciasEnUso;
        }
    }
}
