using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using com.inssoftmx.Entity;

namespace com.inssoftmx.Data
{
    public class DatCargaMasiva
    {
        /// <summary>
        /// Variable de log.
        /// </summary>
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Obtiene el catalogo con base a una consulta y si es requerido el identificador.
        /// </summary>
        /// <param name="consulta">Consulta del catalogo.</param>
        /// <param name="identificador">Identificador del catalogo</param>
        /// <returns>Conjunto de opciones del catalogo.</returns>
        public List<EntCatNom035> obtenerCatalogo(string consulta, int identificador)
        {
            List<EntCatNom035> opciones = new List<EntCatNom035>();

            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    SqlCommand comQuery = new SqlCommand(consulta, connection);
                    comQuery.Parameters.Add("@identificador", SqlDbType.Int);
                    comQuery.Parameters["@identificador"].Value = identificador;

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

            return opciones;
        }

        /// <summary>
        /// Verifica si existe el empleado, por RFC o CURP o AP, AM, Nombres y Fecha nacimiento, como ultimo recurso 
        /// por numero de trabajador por centro de trabajo.
        /// </summary>
        /// <param name="empleado">Datos del empleado.</param>
        /// <returns>Si el empleado existe retorna los datos del Empleado.</returns>
        public EntEmpleado existeEmpleado(EntEmpleado empleado)
        {
            List<string> opcionesBusqueda = new List<string>() {
                "RFC", "CURP", "NOMBRES_FECHAS", "NO_TRABAJADOR"
            };

            EntEmpleado empleadoExistente = new EntEmpleado();

            foreach (string opcionBusqueda in opcionesBusqueda)
            {
                string query = @"SELECT empleado.IdEmpleado, empleado.NoColaborador, dbo.decryptValue(empleado.ApellidoPaterno) AS ApellidoPaterno,
                        dbo.decryptValue(empleado.ApellidoMaterno) AS ApellidoMaterno, dbo.decryptValue(empleado.Nombres) AS Nombres,
                        dbo.decryptValue(empleado.FechaNacimiento) AS FechaNacimiento, dbo.decryptValue(empleado.RFC) AS RFC, 
                        dbo.decryptValue(empleado.CURP) AS CURP, Estatus
                        FROM tb_Empleados empleado
                        INNER JOIN tb_EmpleadoCentroDeTrabajo emct ON empleado.IdEmpleado = emct.idEmpleado AND emct.clave ='1' 
                        WHERE {0}";

                if ("RFC".Equals(opcionBusqueda) && !string.IsNullOrEmpty(empleado.RFC))
                {
                    query = string.Format(query, "dbo.decryptValue(empleado.RFC) = @RFC");

                    empleadoExistente = bucarEmpleado(query, empleado);

                    if (empleadoExistente != null && empleadoExistente.IdEmpleado > 0)
                    {
                        break;
                    }
                }

                if ("CURP".Equals(opcionBusqueda) && !string.IsNullOrEmpty(empleado.CURP))
                {
                    query = string.Format(query, "dbo.decryptValue(empleado.CURP) = @CURP");

                    empleadoExistente = bucarEmpleado(query, empleado);

                    if (empleadoExistente != null && empleadoExistente.IdEmpleado > 0)
                    {
                        break;
                    }
                }

                if ("NOMBRES_FECHAS".Equals(opcionBusqueda))
                {
                    query = string.Format(query, @"dbo.decryptValue(empleado.ApellidoPaterno) = @ApellidoPaterno
                        AND dbo.decryptValue(empleado.ApellidoMaterno) = @ApellidoMaterno
                        AND dbo.decryptValue(empleado.Nombres) = @Nombres
                        AND CAST(dbo.decryptValue(empleado.FechaNacimiento) AS DATE) = CAST(@FechaNacimiento AS DATE)");

                    empleadoExistente = bucarEmpleado(query, empleado);

                    if (empleadoExistente != null && empleadoExistente.IdEmpleado > 0)
                    {
                        break;
                    }
                }

                if ("NO_TRABAJADOR".Equals(opcionBusqueda))
                {
                    query = string.Format(query, @"empleado.IdEmpresa = @idEmpresa
                        AND empleado.NoColaborador = @noColaborador
                        AND emct.idCentroDeTrabajo = @idCentroDeTrabajo");

                    empleadoExistente = bucarEmpleado(query, empleado);

                    if (empleadoExistente != null && empleadoExistente.IdEmpleado > 0)
                    {
                        break;
                    }
                }
            }

            return empleadoExistente;
        }

        /// <summary>
        /// Busca el empleado, por RFC o CURP o AP, AM, Nombres y Fecha nacimiento, como ultimo recurso 
        /// por numero de trabajador por centro de trabajo.
        /// </summary>
        /// <param name="empleado">Datos del empleado.</param>
        /// <returns>Si el empleado existe retorna los datos del Empleado.</returns>
        private EntEmpleado bucarEmpleado(string query, EntEmpleado empleado)
        {
            EntEmpleado empleadoExistente = new EntEmpleado();

            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@RFC", SqlDbType.NVarChar);
                    comQuery.Parameters["@RFC"].Value = (!string.IsNullOrEmpty(empleado.RFC) ? empleado.RFC : Convert.DBNull);
                    comQuery.Parameters.Add("@CURP", SqlDbType.NVarChar);
                    comQuery.Parameters["@CURP"].Value = (!string.IsNullOrEmpty(empleado.CURP) ? empleado.CURP : Convert.DBNull);
                    comQuery.Parameters.Add("@ApellidoPaterno", SqlDbType.NVarChar);
                    comQuery.Parameters["@ApellidoPaterno"].Value = empleado.ApellidoPaterno;
                    comQuery.Parameters.Add("@ApellidoMaterno", SqlDbType.NVarChar);
                    comQuery.Parameters["@ApellidoMaterno"].Value = empleado.ApellidoMaterno;
                    comQuery.Parameters.Add("@Nombres", SqlDbType.NVarChar);
                    comQuery.Parameters["@Nombres"].Value = empleado.Nombres;
                    comQuery.Parameters.Add("@FechaNacimiento", SqlDbType.Date);
                    comQuery.Parameters["@FechaNacimiento"].Value = empleado.FechaNacimiento;

                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = empleado.Empresa.IdEmpresa;
                    comQuery.Parameters.Add("@noColaborador", SqlDbType.NVarChar);
                    comQuery.Parameters["@noColaborador"].Value = empleado.NoColaborador;
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = empleado.EntCentroDeTrabajoList[0].idCentroDeTrabajo;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            empleadoExistente.IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]);
                            empleadoExistente.NoColaborador = Convert.ToString(dr["NoColaborador"]);
                            empleadoExistente.ApellidoPaterno = Convert.ToString(dr["ApellidoPaterno"]);
                            empleadoExistente.ApellidoMaterno = Convert.ToString(dr["ApellidoMaterno"]);
                            empleadoExistente.Nombres = Convert.ToString(dr["Nombres"]);
                            empleadoExistente.FechaNacimiento = Convert.ToDateTime(dr["FechaNacimiento"]).ToString("dd/MM/yyyy");
                            empleadoExistente.RFC = Convert.ToString(dr["RFC"]);
                            empleadoExistente.CURP = Convert.ToString(dr["CURP"]);
                            empleadoExistente.Estatus = Convert.ToInt32(dr["Estatus"]);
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

            return empleadoExistente;
        }

        /// <summary>
        /// Obtiene el identificador de la empresa con base a la coincidencia del nombre de una empresa.
        /// </summary>
        /// <param name="empresa">Nombre de la empresa</param>
        /// <returns>Identificador de la empresa.</returns>
        public int obtenerIdEmpresa(string empresa)
        {
            int idEmpresa = 0;

            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    string query = @"SELECT empresa.IdEmpresa AS idEmpresa 
                    FROM tb_Empresas empresa 
                    WHERE empresa.Estatus = 1 
                    AND empresa.DescEmpresa = @empresa";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@empresa", SqlDbType.NVarChar);
                    comQuery.Parameters["@empresa"].Value = empresa;

                    connection.Open();

                    idEmpresa = Convert.ToInt32(comQuery.ExecuteScalar() != null ? comQuery.ExecuteScalar() : 0);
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

            return idEmpresa;
        }
    }
}
