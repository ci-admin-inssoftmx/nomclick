using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatEmpresas 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public int AgregarEmpresa(EntEmpresas Empresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_InsertEmpresa", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@DescEmpresa", Empresa.DescEmpresa);
                    com.Parameters.AddWithValue("@IdEmpresaPadre", Empresa.IdEmpresaPadre);
                    com.Parameters.AddWithValue("@Calle", Empresa.Calle);
                    com.Parameters.AddWithValue("@NumeroExterior", Empresa.NumeroExterior);
                    com.Parameters.AddWithValue("@NumeroInterior", Empresa.NumeroInterior);
                    com.Parameters.AddWithValue("@IdCodigoPostal", Empresa.CodigoPostal.IdCP);
                    com.Parameters.AddWithValue("@RFC", Empresa.RFC);
                    com.Parameters.AddWithValue("@RazonSocial", Empresa.RazonSocial);
                    com.Parameters.AddWithValue("@RepresentanteLegal", Empresa.RepresentanteLegal);
                    com.Parameters.AddWithValue("@PathLogo", Empresa.Logo);
                    com.Parameters.AddWithValue("@AvisoPrivacidad", Empresa.AvisoPrivacidad);
                    com.Parameters.AddWithValue("@IdGrupo", Empresa.IdGrupo);
                    com.Parameters.AddWithValue("@Clave", Empresa.ClaveGiro);
                    com.Parameters.AddWithValue("@Telefono", Empresa.Telefono);
                    com.Parameters.Add("@id", SqlDbType.Int).Direction = ParameterDirection.Output;
                    int idEmpresa = 0;
                    connection.Open();
                    com.ExecuteNonQuery();
                    idEmpresa = Convert.ToInt32(com.Parameters["@id"].Value);
                    return idEmpresa;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public int obtenerLicenciasPorEmpresa(int idEmpresa)
        {
            try
            {
                int licencias = 0;
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                    BEGIN 
                    DECLARE @licencias INT = 0;
                    IF(SELECT COUNT(*) FROM tb_PlanContratado where IdEmpresa = @idEmpresa ) = 1
                     BEGIN  SET @licencias = (SELECT licencias FROM tb_PlanContratado where IdEmpresa = @idEmpresa )
                     END
                    ELSE 
                    BEGIN  SET @licencias = 0 
                    END
                    END
                    SELECT @licencias";

                    SqlCommand com = new SqlCommand(query, connection);
                    com.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    com.Parameters["@idEmpresa"].Value = idEmpresa;

                    connection.Open();
                    licencias = (int)com.ExecuteScalar();
                    connection.Close();

                }

                return licencias;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public int obtenerIdEmpresaPadre(int idEmpresa)
        {
            try
            {

                StringBuilder query = null;
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    bool esEmpresaPadre = true;
                    int idEmpresaPadre = idEmpresa;
                    var id= new Object();
                    connection.Open();
                    while (esEmpresaPadre) {
                        query = new StringBuilder();
                        query.Append("select empresa.IdEmpresaPadre from tb_Empresas empresa  where empresa.IdEmpresa ="+ idEmpresaPadre);
                        SqlCommand com = new SqlCommand(query.ToString(), connection);
                       
                        id = com.ExecuteScalar();
                        if (!string.IsNullOrEmpty(id.ToString())) {
                            idEmpresaPadre = (int)id;
                        }
                        else {
                            esEmpresaPadre = false;
                        }  
                    }
                    connection.Close();

                    return idEmpresaPadre;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }



        public List<EntEmpresas> GetListEmpresasActivas(int IdEmpresa, int modulo)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerEmpresasActivas(IdEmpresa, modulo);
                List<EntEmpresas> LstEmpresas = new List<EntEmpresas>();
                EntEmpresas empresa = null;
                foreach (DataRow dr in dt.Rows)
                {
                    empresa = new EntEmpresas();
                    empresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                    empresa.DescEmpresa = dr["DescEmpresa"].ToString();
                    empresa.Estatus = Convert.ToInt32(dr["estatus"]);
                    empresa.Licencias = obtenerCantidadDeLicencias(Convert.ToString(dr["licenciasAsignadas"]), empresa.IdEmpresa);
                    empresa.LicenciasEnUso = Convert.ToString(obtenerCantidadDeLicenciasEnUso(empresa.IdEmpresa));
                    LstEmpresas.Add(empresa);
                }
                return LstEmpresas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerEmpresasActivas(int idEmpresa, int modulo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string queryBaja = modulo == 2 ? " empresa.Estatus = 1 AND " : "";

                    string query = @"SELECT empresa.IdEmpresa, empresa.DescEmpresa, empresa.Estatus,
										CASE WHEN plc.licencias Is NULL THEN 0 ELSE   plc.licencias END AS licencias,
                                        CASE WHEN valor.valor Is NULL THEN '' ELSE  valor.valor END AS licenciasAsignadas
                                        FROM tb_Empresas empresa
                                        LEFT JOIN tb_PlanContratado plc
                                        ON plc.idEmpresa = empresa.IdEmpresa
                                        LEFT JOIN tb_CatValores valor
                                        ON valor.idGrupo = plc.idGrupo
                                        and valor.clave = plc.clave
                                        WHERE " + queryBaja + @" empresa.IdEmpresaPadre = @idEmpresa order by empresa.IdEmpresa";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = idEmpresa;

     
                    SqlDataAdapter da = new SqlDataAdapter(comQuery);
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

        public List<EntEmpresas> GetListEmpresas(int IdEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerEmpresas(IdEmpresa);
                List<EntEmpresas> LstEmpresas = new List<EntEmpresas>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntEmpresas Empresa = new EntEmpresas();
                    Empresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                    Empresa.DescEmpresa = dr["DescEmpresa"].ToString();
                    LstEmpresas.Add(Empresa);
                }
                return LstEmpresas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerEmpresas(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdEmpresa, DescEmpresa " +
                                    "FROM dbo.tb_Empresas " +
                                    "WHERE IdEmpresa = " + IdEmpresa);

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

        public int EliminarEmpresa(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("UPDATE dbo.tb_Empresas " +
                                    "SET Estatus = 0 " +
                                    "WHERE IdEmpresa = " + IdEmpresa);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int LineasAfectadas = 0;
                    connection.Open();
                    LineasAfectadas = com.ExecuteNonQuery();
                    connection.Close();
                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public int eliminarLicenciasPlancontratado(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("DELETE FROM tb_PlanContratado WHERE idEmpresa=" + IdEmpresa);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int LineasAfectadas = 0;
                    connection.Open();
                    LineasAfectadas = com.ExecuteNonQuery();
                    connection.Close();
                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public int cambiarEstatusEmpleados(int IdEmpresa, int estatus)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("UPDATE dbo.tb_Empleados " +
                                    "SET Estatus ="+estatus+
                                    " WHERE IdEmpresa = " + IdEmpresa);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int LineasAfectadas = 0;
                    connection.Open();
                    LineasAfectadas = com.ExecuteNonQuery();
                    connection.Close();
                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public List<EntEmpresas> GetListEmpresasPorNombre(string DescEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerEmpresasPorNombre(DescEmpresa);
                List<EntEmpresas> LstEmpresas = new List<EntEmpresas>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntEmpresas Empresa = new EntEmpresas();
                    Empresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                    Empresa.DescEmpresa = dr["DescEmpresa"].ToString();
                    LstEmpresas.Add(Empresa);
                }
                return LstEmpresas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerEmpresasPorNombre(string DescEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdEmpresa, DescEmpresa " +
                                    " FROM dbo.tb_Empresas " +
                                    " WHERE Estatus = 1 " +
                                    " AND IdEmpresaPadre = 1 " +
                                    " AND DescEmpresa LIKE '%" + DescEmpresa + "%'");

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

        public EntEmpresas GetEmpresaPorId(int IdEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerInfoEmpresaPorId(IdEmpresa);
                EntEmpresas Empresa = new EntEmpresas();
                foreach (DataRow dr in dt.Rows)
                {
                    Empresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                    Empresa.IdEmpresaPadre = Convert.ToInt32(dr["IdEmpresaPadre"]);
                    Empresa.DescEmpresa = dr["DescEmpresa"].ToString();
                    Empresa.Calle = dr["Calle"].ToString();
                    Empresa.NumeroExterior = dr["NumeroExterior"].ToString();
                    Empresa.NumeroInterior = dr["NumeroInterior"].ToString();
                    Empresa.CodigoPostal = new EntCodigosPostales();
                    Empresa.CodigoPostal.CodigoPostal = dr["CodigoPostal"].ToString();
                    Empresa.CodigoPostal.IdColonia = dr["IdColonia"].ToString();
                    Empresa.CodigoPostal.DescColonia = dr["DescColonia"].ToString();
                    Empresa.CodigoPostal.DescDelegacionMunicipio = dr["DescDelegMunic"].ToString();
                    Empresa.CodigoPostal.DescCiudad = dr["DescCiudad"].ToString();
                    Empresa.CodigoPostal.DescEstado = dr["DescEstado"].ToString();
                    Empresa.CodigoPostal.DescPais = dr["DescPais"].ToString();
                    Empresa.RFC = dr["RFC"].ToString();
                    Empresa.RazonSocial = dr["RazonSocial"].ToString();
                    Empresa.RepresentanteLegal = dr["RepresentanteLegal"].ToString();
                    Empresa.Estatus = Convert.ToInt32(dr["Estatus"]);
                    Empresa.Logo = string.IsNullOrEmpty(dr["PathLogo"].ToString()) ? new byte[0] : (byte[])dr["PathLogo"];
                    if (Empresa.Logo != null) Empresa.logoStr = Convert.ToBase64String(Empresa.Logo);
                    Empresa.AvisoPrivacidad = dr["AvisoPrivacidad"].ToString();
                    Empresa.IdGrupo = Convert.ToInt32(dr["IdGrupo"]);
                    Empresa.ClaveGiro = dr["Clave"].ToString();
                    Empresa.Valor = dr["valor"].ToString();
                    Empresa.Licencias = dr["licencias"].ToString();
                    Empresa.TipoPlan = dr["tipoPlan"].ToString();
                    Empresa.Telefono = dr["telefono"].ToString();
                    Empresa.licenciasAsignadas = dr["licencias"] != DBNull.Value ? (int)dr["licencias"] : 0;
                    Empresa.eslicenciBajoDemanda = "Bajo demanda".Equals(Empresa.TipoPlan) ? 1 : 0;
                }
                return Empresa;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public int obtenerLicenciasEnUso(int idEmpresa)
        {
            int licenciasEnUso = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = idEmpresa == 2 ? @"SELECT COUNT(*) FROM tb_AccesoUsuariosColaborador col
                    INNER JOIN tb_Empleados empleado
                    ON col.IdEmpleado = empleado.IdEmpleado
                    INNER JOIN tb_Empresas empresa ON empresa.IdEmpresa =empleado.IdEmpresa
                    and empresa.Estatus = 1
                    INNER JOIN tb_EmpleadoCentroDeTrabajo empc 
                    ON empc.idEmpleado = empleado.IdEmpleado AND empc.clave = '1'
                    INNER JOIN tb_CentroDeTrabajo cen
                    ON cen.idCentroDeTrabajo = empc.idCentroDeTrabajo
                    AND cen.estatus = 1
                    WHERE col.IdEstatus = 1
                    AND empleado.Estatus = 1"
                                    :
                                    @"SELECT count(*) FROM tb_AccesoUsuariosColaborador acCol                          
                                    INNER JOIN tb_Empleados empleado
                                    ON empleado.IdEmpleado = acCol.IdEmpleado
                                    and  empleado.IdEmpresa IN (SELECT DISTINCT empresa.IdEmpresa FROM tb_Empresas empresa
                                    INNER JOIN tb_PlanContratado plc ON plc.idEmpresa = empresa.IdEmpresa
                                    WHERE  empresa.Estatus = 1 AND empresa.IdEmpresaPadre = @idEmpresa
                                    OR  empresa.Estatus = 1 AND empresa.IdEmpresa = @idEmpresa)
                                    AND empleado.Estatus = 1
                                    INNER JOIN tb_EmpleadoCentroDeTrabajo empc 
                                    ON empc.idEmpleado = empleado.IdEmpleado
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
                //El usuario administrador no se cuenta como licencia, por eso se resta uno
                return licenciasEnUso;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }




        public int obtenerLicenciasEnUsoPorEmpresa(int idEmpresa)
        {
            int licenciasEnUso = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query =  idEmpresa == 2 ? @"SELECT COUNT(*) FROM tb_AccesoUsuariosColaborador col
                    INNER JOIN tb_Empleados empleado
                    ON col.IdEmpleado = empleado.IdEmpleado
                    INNER JOIN tb_Empresas empresa ON empresa.IdEmpresa =empleado.IdEmpresa
                    and empresa.Estatus = 1
                    INNER JOIN tb_EmpleadoCentroDeTrabajo empc 
                    ON empc.idEmpleado = empleado.IdEmpleado AND empc.clave = '1'
                    INNER JOIN tb_CentroDeTrabajo cen
                    ON cen.idCentroDeTrabajo = empc.idCentroDeTrabajo
                    AND cen.estatus = 1
                    WHERE col.IdEstatus = 1
                    AND empleado.Estatus = 1"
                    :
                    @"SELECT count(*) FROM tb_AccesoUsuariosColaborador acCol
                                    INNER JOIN tb_Empleados empleado
                                    ON empleado.IdEmpleado = acCol.IdEmpleado
                                    and  empleado.IdEmpresa= @idEmpresa
                                    AND empleado.Estatus = 1
                                    INNER JOIN tb_EmpleadoCentroDeTrabajo empc 
                                    ON empc.idEmpleado = empleado.IdEmpleado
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
                //El usuario administrador no se cuenta como licencia, por eso se resta uno
                return licenciasEnUso;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerInfoEmpresaPorId(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT Empresa.IdEmpresa, Empresa.IdEmpresaPadre, Empresa.DescEmpresa, Empresa.Calle, Empresa.NumeroExterior, Empresa.NumeroInterior, " +
                                   " CP.CodigoPostal, CP.IdColonia, CP.DescColonia, CP.DescDelegMunic, CP.DescCiudad, CP.DescEstado, CP.DescPais, Empresa.RFC, Empresa.RazonSocial, " +
                                   " dbo.decryptValue(Empresa.RepresentanteLegal) AS RepresentanteLegal, " +
                                   " Empresa.Estatus, Empresa.PathLogo, Empresa.AvisoPrivacidad, Empresa.telefono, " +
                                   " Empresa.IdGrupo, Empresa.Clave, catValores.valor, "+
                                   " CASE WHEN planC.licencias IS NULL THEN 0 ELSE planC.licencias END as licencias, "+
                                   " CASE WHEN catValoresPlan.valor IS NULL THEN '' ELSE catValoresPlan.valor END as tipoPlan " +
                                   " FROM dbo.tb_Empresas Empresa " +
                                   " INNER JOIN dbo.tb_CodigosPostales CP " +
                                   " ON CP.IdCP = Empresa.IdCP " +
                                   " INNER JOIN dbo.tb_CatValores catValores " +
                                   " ON Empresa.IdGrupo = catValores.idGrupo " +
                                   " AND Empresa.Clave = catValores.clave " +
                                   " LEFT JOIN dbo.tb_PlanContratado planC " +
                                   " ON planC.idEmpresa =" + IdEmpresa +
                                   " LEFT JOIN dbo.tb_CatValores catValoresPlan " +
                                   " ON catValoresPlan.idGrupo = planC.idGrupo " +
                                   " AND catValoresPlan.clave = planC.clave " +
                                   " WHERE Empresa.IdEmpresa = " + IdEmpresa);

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

        public int ActualizaInfoEmpresaSnfoto(EntEmpresas Empresa)
        {
            try
            {
                string clave = Empresa.eslicenciBajoDemanda == 1 ? "5" : "6";
                int licencias = Empresa.eslicenciBajoDemanda == 1 ? 0 : Empresa.licenciasAsignadas;

                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("UPDATE tb_Empresas " +
                                    "SET DescEmpresa = '" + Empresa.DescEmpresa + "', " +
                                    "Calle = '" + Empresa.Calle + "', " +
                                    "NumeroExterior = '" + Empresa.NumeroExterior + "', " +
                                    "NumeroInterior = '" + Empresa.NumeroInterior + "', " +
                                    "IdCP = " + Empresa.CodigoPostal.IdCP + ", " +
                                    "RFC = '" + Empresa.RFC + "', " +
                                    "RazonSocial = '" + Empresa.RazonSocial + "', " +
                                    "RepresentanteLegal = dbo.encriptionValue('" + Empresa.RepresentanteLegal + "'), " +
                                    "Estatus = " + Empresa.Estatus + ", " +
                                    "PathLogo = NULL, " +
                                    "AvisoPrivacidad = '" + Empresa.AvisoPrivacidad + "', " +
                                    "IdGrupo = '" + Empresa.IdGrupo + "', " +
                                    "Clave = '" + Empresa.ClaveGiro + "', " +
                                    "telefono = '" + Empresa.Telefono + "' " +
                                    "WHERE IdEmpresa = " + Empresa.IdEmpresa);

                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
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



        public int actualizaPlanContratado(EntEmpresas Empresa)
        {

            int LineasAfectadas = 0;
            try
            {
                if (Empresa.IdEmpresa == 2) {
                    LineasAfectadas = 1;
                }
                else {

                    string clave = Empresa.eslicenciBajoDemanda == 1 ? "5" : "6";
                    int licencias = Empresa.eslicenciBajoDemanda == 1 ? 0 : Empresa.licenciasAsignadas;

                    var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        StringBuilder Query = new StringBuilder();


                        Query.Append(" BEGIN IF (SELECT empresa.IdEmpresaPadre FROM tb_Empresas empresa WHERE empresa.IdEmpresa =" + Empresa.IdEmpresa + ") > 0");
                        Query.Append(" BEGIN ");
                        Query.Append(" IF NOT EXISTS (SELECT * FROM tb_PlanContratado WHERE idEmpresa = " + Empresa.IdEmpresa + " ) ");
                        Query.Append(" BEGIN ");
                        Query.Append(" INSERT INTO dbo.tb_PlanContratado(idEmpresa, idGrupo, clave, licencias) ");
                        Query.Append(" OUTPUT INSERTED.idPlanContratado VALUES(" + Empresa.IdEmpresa + ", 17," + clave + ", " + licencias + " )");
                        Query.Append(" END ");
                        Query.Append(" ELSE ");
                        Query.Append(" BEGIN ");
                        Query.Append(" UPDATE tb_PlanContratado set clave = " + clave + ", licencias = " + licencias + "  where idEmpresa = " + Empresa.IdEmpresa + " ");
                        Query.Append(" END ");
                        Query.Append(" END ");
                        Query.Append(" END ");

                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                       
                        connection.Open();
                        LineasAfectadas = com.ExecuteNonQuery();

                    }

                 
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return LineasAfectadas;
        }

        public int ActualizarInfoEmpresa(EntEmpresas Empresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_UpdateEmpresa", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@IdEmpresa", Empresa.IdEmpresa);
                    com.Parameters.AddWithValue("@DescEmpresa", Empresa.DescEmpresa);
                    com.Parameters.AddWithValue("@Calle", Empresa.Calle);
                    com.Parameters.AddWithValue("@NumeroExterior", Empresa.NumeroExterior);
                    com.Parameters.AddWithValue("@NumeroInterior", Empresa.NumeroInterior);
                    com.Parameters.AddWithValue("@IdCp", Empresa.CodigoPostal.IdCP);
                    com.Parameters.AddWithValue("@RFC", Empresa.RFC);
                    com.Parameters.AddWithValue("@RazonSocial", Empresa.RazonSocial);
                    com.Parameters.AddWithValue("@RepresentanteLegal", Empresa.RepresentanteLegal);
                    com.Parameters.AddWithValue("@Estatus", Empresa.Estatus);
                    com.Parameters.AddWithValue("@PathLogo", Empresa.Logo);
                    com.Parameters.AddWithValue("@AvisoPrivacidad", Empresa.AvisoPrivacidad);
                    com.Parameters.AddWithValue("@IdGrupo", Empresa.IdGrupo);
                    com.Parameters.AddWithValue("@Clave", Empresa.ClaveGiro);
                    com.Parameters.AddWithValue("@Telefono", Empresa.Telefono);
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

        public List<EntEmpresas> GetListSubEmpresasActivas(int IdEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerSubEmpresasActivas(IdEmpresa);
                List<EntEmpresas> LstEmpresas = new List<EntEmpresas>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntEmpresas Empresa = new EntEmpresas();
                    Empresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                    Empresa.DescEmpresa = dr["DescEmpresa"].ToString();
                    Empresa.Estatus = Convert.ToInt32(dr["Estatus"]);
                    Empresa.Licencias = obtenerCantidadDeLicencias(Convert.ToString(dr["licenciasAsignadas"]), Empresa.IdEmpresa);
                    Empresa.licenciasAsignadas = obtenerCantidadDeLicenciasEnUso(Empresa.IdEmpresa);
                    LstEmpresas.Add(Empresa);
                }
                return LstEmpresas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private string obtenerCantidadDeLicencias(string tipoLicencias, int idEmpresa) {
            string cantidadDeLicencias = "";
            int licenciasenUso = obtenerLicenciasEnUsoPorEmpresa(idEmpresa);
            int licenciasPorEmpresa = obtenerLicenciasPorEmpresa(idEmpresa);

            if ("Asignadas".Equals(tipoLicencias) || idEmpresa == 2)
            {
                cantidadDeLicencias = licenciasenUso + "/" + licenciasPorEmpresa;
            }
            else if ("Bajo demanda".Equals(tipoLicencias))
            {
                cantidadDeLicencias = "" + licenciasenUso;
            } 
            else {
                cantidadDeLicencias = tipoLicencias;
            }

            return cantidadDeLicencias;
        }

        private int obtenerCantidadDeLicenciasEnUso(int idEmpresa)
        {
            int licenciasenUso = obtenerLicenciasEnUsoPorEmpresa(idEmpresa);           
            return licenciasenUso;
        }


        private DataTable ObtenerSubEmpresasActivas(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(" SELECT empresa.IdEmpresa, empresa.DescEmpresa, empresa.Estatus,plc.licencias, ");
                    Query.Append(" CASE WHEN valor.valor Is NULL THEN '0/0' ELSE  valor.valor END AS licenciasAsignadas ");
                    Query.Append(" FROM tb_Empresas empresa ");
                    Query.Append(" LEFT JOIN tb_PlanContratado plc ");
                    Query.Append(" ON plc.idEmpresa = empresa.IdEmpresa ");
                    Query.Append(" LEFT JOIN tb_CatValores valor ");
                    Query.Append(" ON valor.idGrupo = plc.idGrupo ");
                    Query.Append(" and valor.clave = plc.clave ");
                    Query.Append(" WHERE empresa.Estatus = 1 ");
                    Query.Append(" AND empresa.IdEmpresaPadre ="+ IdEmpresa);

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

        public List<EntEmpresas> GetListSubEmpresas(int IdEmpresa)
        {
            try
            {

                DataTable dt = new DataTable();
                dt = ObtenerSubEmpresas(IdEmpresa);
                List<EntEmpresas> LstEmpresas = new List<EntEmpresas>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntEmpresas Empresa = new EntEmpresas();
                    Empresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                    Empresa.DescEmpresa = dr["DescEmpresa"].ToString();
                    Empresa.Estatus = Convert.ToInt32(dr["Estatus"]);
                    Empresa.Licencias = obtenerCantidadDeLicencias(Convert.ToString(dr["licenciasAsignadas"]), Empresa.IdEmpresa);
                    Empresa.licenciasAsignadas = obtenerCantidadDeLicenciasEnUso(Empresa.IdEmpresa);
                    LstEmpresas.Add(Empresa);
                }
                return LstEmpresas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerSubEmpresas(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT empresa.IdEmpresa, empresa.DescEmpresa, empresa.Estatus, 
                    CASE WHEN plc.licencias IS NULL THEN '0' ELSE plc.licencias END AS licencias  , 
                    CASE WHEN valor.valor Is NULL THEN '0/0' ELSE  valor.valor END AS licenciasAsignadas 
                    FROM tb_Empresas empresa 
                    LEFT JOIN tb_PlanContratado plc  ON plc.idEmpresa = empresa.IdEmpresa  
                    LEFT JOIN tb_CatValores valor  ON valor.idGrupo = plc.idGrupo  and valor.clave = plc.clave 
                    WHERE empresa.IdEmpresaPadre = @idEmpresa ORDER BY  empresa.Estatus DESC ";

                    SqlCommand com = new SqlCommand(query, connection);
                    com.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    com.Parameters["@idEmpresa"].Value = IdEmpresa;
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

        public EntEmpresas GetSubEmpresaPorId(int IdEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerInfoSubEmpresaPorId(IdEmpresa);
                EntEmpresas Empresa = new EntEmpresas();
                foreach (DataRow dr in dt.Rows)
                {
                    Empresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                    Empresa.DescEmpresa = dr["DescEmpresa"].ToString();
                    Empresa.Calle = dr["Calle"].ToString();
                    Empresa.NumeroExterior = dr["NumeroExterior"].ToString();
                    Empresa.NumeroInterior = dr["NumeroInterior"].ToString();
                    Empresa.CodigoPostal = new EntCodigosPostales();
                    Empresa.CodigoPostal.CodigoPostal = dr["CodigoPostal"].ToString();
                    Empresa.CodigoPostal.IdColonia = dr["IdColonia"].ToString();
                    Empresa.CodigoPostal.DescColonia = dr["DescColonia"].ToString();
                    Empresa.CodigoPostal.DescDelegacionMunicipio = dr["DescDelegMunic"].ToString();
                    Empresa.CodigoPostal.DescCiudad = dr["DescCiudad"].ToString();
                    Empresa.CodigoPostal.DescEstado = dr["DescEstado"].ToString();
                    Empresa.CodigoPostal.DescPais = dr["DescPais"].ToString();
                    Empresa.RFC = dr["RFC"].ToString();
                    Empresa.RazonSocial = dr["RazonSocial"].ToString();
                    Empresa.RepresentanteLegal = dr["RepresentanteLegal"].ToString();
                    Empresa.Estatus = Convert.ToInt32(dr["Estatus"]);
                    Empresa.Logo = string.IsNullOrEmpty(dr["PathLogo"].ToString()) ? new byte[0] : (byte[])dr["PathLogo"];
                    if (Empresa.Logo != null) Empresa.logoStr = Convert.ToBase64String(Empresa.Logo);
                    Empresa.AvisoPrivacidad = dr["AvisoPrivacidad"].ToString();
                    Empresa.Empresa = new EntEmpresas();
                    Empresa.Empresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresaPadre"]);
                    Empresa.Empresa.DescEmpresa = dr["DescEmpresaPadre"].ToString();
                    Empresa.IdGrupo = Convert.ToInt32(dr["IdGrupo"]);
                    Empresa.ClaveGiro = dr["Clave"].ToString();
                    Empresa.Valor = dr["valor"].ToString();
                    Empresa.Telefono = dr["telefono"].ToString();
                    Empresa.licenciasAsignadas = dr["licencias"] != DBNull.Value ? (int)dr["licencias"] : 0;
                    Empresa.eslicenciBajoDemanda = "Bajo demanda".Equals(dr["tipoLicencia"].ToString()) ? 1 : 0; 
                  }
                return Empresa;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerInfoSubEmpresaPorId(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT Empresa.IdEmpresa, Empresa.DescEmpresa, Empresa.IdEmpresaPadre, Empresa2.DescEmpresa AS DescEmpresaPadre, Empresa.Calle, Empresa.NumeroExterior, " 
                                  +" Empresa.NumeroInterior, CP.CodigoPostal, CP.IdColonia, CP.DescColonia, CP.DescDelegMunic, CP.DescCiudad, CP.DescEstado, CP.DescPais,"
                                    + " Empresa.RFC, Empresa.RazonSocial, dbo.decryptValue(Empresa.RepresentanteLegal) AS RepresentanteLegal, Empresa.Estatus,"
                                    + " Empresa.PathLogo, Empresa.AvisoPrivacidad, Empresa.IdGrupo, Empresa.Clave, catValores.valor, Empresa.telefono,"
                                    + " CASE WHEN valor.valor IS NULL THEN 'No asignadas' ELSE valor.valor END AS tipoLicencia,"
                                    + " plc.licencias"
                                    + " FROM dbo.tb_Empresas Empresa"
                                    + " INNER JOIN dbo.tb_CodigosPostales CP"
                                    + " ON CP.IdCP = Empresa.IdCP"
                                    + " INNER JOIN dbo.tb_CatValores catValores ON Empresa.IdGrupo = catValores.idGrupo"
                                    + " and  Empresa.Clave = catValores.clave"
                                    + " INNER JOIN dbo.tb_Empresas Empresa2"
                                    + " ON Empresa2.IdEmpresa = Empresa.IdEmpresaPadre"
                                    + " LEFT JOIN tb_PlanContratado plc"
                                    + " ON plc.idEmpresa = Empresa.IdEmpresa"
                                    + " LEFT JOIN tb_CatValores valor"
                                    + " ON valor.idGrupo = plc.idGrupo"
                                    + " AND valor.clave = plc.clave"
                                    + " WHERE Empresa.IdEmpresa ="+ IdEmpresa);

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

        public List<EntEmpresas> GetEmpresasPadre(int IdEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerEmpresasPadre(IdEmpresa);
                List<EntEmpresas> LstEmpresas = new List<EntEmpresas>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntEmpresas Empresa = new EntEmpresas();
                    Empresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                    Empresa.DescEmpresa = dr["DescEmpresa"].ToString();
                    LstEmpresas.Add(Empresa);
                }
                return LstEmpresas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<EntEmpresas> GetEmpresasPadreSindicato(int IdEmpresa, int idEmpresaSesion)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerEmpresasPadreSindicato(IdEmpresa);
                List<EntEmpresas> LstEmpresas = new List<EntEmpresas>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntEmpresas Empresa = new EntEmpresas();
                    Empresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                    Empresa.DescEmpresa = dr["DescEmpresa"].ToString();
                    Empresa.esEnSesion = Empresa.IdEmpresa == idEmpresaSesion ? true : false;
                    LstEmpresas.Add(Empresa);
                }
                return LstEmpresas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public EntEmpresas obtenerIdEmpresaCentroTrabajo(int idCentroDeTrabajo)
        {
            int idEmpresa = 0;
            EntEmpresas entEmpresas = new EntEmpresas();
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT centro.idEmpresa, empresa.IdEmpresaPadre FROM tb_CentroDeTrabajo centro
                        INNER JOIN tb_Empresas empresa ON empresa.IdEmpresa = centro.idEmpresa
                        WHERE centro.idCentroDeTrabajo =@idCentroDeTrabajo";

                    SqlCommand com = new SqlCommand(query, connection);
                    com.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    com.Parameters["@idCentroDeTrabajo"].Value = idCentroDeTrabajo;
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    foreach (DataRow dr in dt.Rows)
                    {
                        entEmpresas = new EntEmpresas();
                        entEmpresas.IdEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                        entEmpresas.IdEmpresaPadre =  DBNull.Value.Equals(dr["IdEmpresaPadre"]) ? 0 : Convert.ToInt32(dr["IdEmpresaPadre"]);    
                    }


                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            return entEmpresas;
        }

        


        public List<EntEmpresas> GetEmpresasPadreAsignadas(EntAccesoUsuarios sesionUsuario)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerEmpresasPadreAsignadas(sesionUsuario.Empleado.IdEmpleado);
                List<EntEmpresas> LstEmpresas = new List<EntEmpresas>();
                int idEmpresa = 0;
                int idEmpresaPadre = 0;
                string descEmpresa = "";
                string descEmpresaPadre = "";

                foreach (DataRow dr in dt.Rows)
                {
                    EntEmpresas Empresa = new EntEmpresas();
                    idEmpresa = DBNull.Value.Equals(dr["IdEmpresa"]) ? 0 : Convert.ToInt32(dr["IdEmpresa"]);
                    idEmpresaPadre = DBNull.Value.Equals(dr["IdEmpresaPadre"]) ? 0 : Convert.ToInt32(dr["IdEmpresaPadre"]);
                    descEmpresa = DBNull.Value.Equals(dr["DescEmpresa"]) ? "" : Convert.ToString(dr["DescEmpresa"]);
                    descEmpresaPadre = DBNull.Value.Equals(dr["DescEmpresaPadre"]) ? "" : Convert.ToString(dr["DescEmpresaPadre"]);


                    Empresa.IdEmpresa = idEmpresaPadre == 1 ? idEmpresa : idEmpresaPadre;
                    Empresa.DescEmpresa = idEmpresaPadre == 1 ? descEmpresa : descEmpresaPadre;
                    Empresa.esEnSesion = Empresa.IdEmpresa == sesionUsuario.Empleado.IdEmpresa ? true : false;
                    LstEmpresas.Add(Empresa);
                }
                return LstEmpresas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<EntEmpresas> GetEmpresaAsignada(int idEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerEmpresaAsignada(idEmpresa);
                List<EntEmpresas> LstEmpresas = new List<EntEmpresas>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntEmpresas Empresa = new EntEmpresas();
                    Empresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                    Empresa.DescEmpresa = dr["DescEmpresa"].ToString();
                    Empresa.esEnSesion = Empresa.IdEmpresa == idEmpresa ? true : false;
                    LstEmpresas.Add(Empresa);
                }
                return LstEmpresas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }






        public List<EntEmpresas> GetEmpresasPadreCorporativas(int idEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerEmpresasPadreCorporativas(idEmpresa);
                List<EntEmpresas> LstEmpresas = new List<EntEmpresas>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntEmpresas Empresa = new EntEmpresas();
                    Empresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                    Empresa.DescEmpresa = dr["DescEmpresa"].ToString();
                    LstEmpresas.Add(Empresa);
                }
                return LstEmpresas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerEmpresasPadre(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdEmpresa, DescEmpresa " +
                                    "FROM dbo.tb_Empresas " +
                                    "WHERE Estatus = 1 " +
                                    "AND IdEmpresa = " + IdEmpresa + " order by DescEmpresa asc ");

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


        private DataTable ObtenerEmpresaAsignada(int idEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT DISTINCT  empresa.IdEmpresa, DescEmpresa 
                    FROM dbo.tb_Empresas empresa 
                    WHERE empresa.Estatus = 1
                    AND empresa.IdEmpresa = @idEmpresa
                    order by DescEmpresa asc";


                    SqlCommand com = new SqlCommand(query, connection);
                    com.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    com.Parameters["@idEmpresa"].Value = idEmpresa;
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



        private DataTable ObtenerEmpresasPadreAsignadas(int idEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"	SELECT DISTINCT 
					empresa.IdEmpresa, 
					empresa.DescEmpresa , 
				    (select em.DescEmpresa from tb_Empresas em where em.IdEmpresa = empresa.IdEmpresaPadre) as DescEmpresaPadre,
					(select em.IdEmpresa from tb_Empresas em where em.IdEmpresa = empresa.IdEmpresaPadre) as IdEmpresaPadre
                    FROM dbo.tb_Empresas empresa 
                    INNER JOIN tb_CentroDeTrabajo centro
                    ON centro.idEmpresa = empresa.IdEmpresa
                    AND centro.estatus = 1
                    INNER JOIN tb_EmpleadoCentroDeTrabajo emCent
                    ON emCent.idCentroDeTrabajo = centro.idCentroDeTrabajo
                    AND emCent.idEmpleado = @idEmpleado 
                    INNER JOIN tb_Empleados empleado
                    ON empleado.IdEmpleado = @idEmpleado
                    AND empleado.Estatus = 1
                    WHERE empresa.Estatus = 1
                    order by DescEmpresa asc";


                    SqlCommand com = new SqlCommand(query, connection);
                    com.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    com.Parameters["@idEmpleado"].Value = idEmpleado;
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



        private DataTable ObtenerEmpresasPadreSindicato(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdEmpresa, DescEmpresa " +
                                    "FROM dbo.tb_Empresas " +
                                    "WHERE Estatus = 1 " +
                                    "AND IdEmpresaPadre = " + IdEmpresa + " order by DescEmpresa asc ");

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


        

        private DataTable ObtenerEmpresasPadreCorporativas(int idEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT IdEmpresa, DescEmpresa FROM tb_Empresas where Estatus = 1 AND IdEmpresaPadre = @idEmpresa ";
                   
                    SqlCommand com = new SqlCommand(query, connection);
                    com.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    com.Parameters["@idEmpresa"].Value = idEmpresa;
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

        public List<EntEmpresas> GetEmpresasHijo(int IdEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerEmpresasHijo(IdEmpresa);
                List<EntEmpresas> LstEmpresas = new List<EntEmpresas>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntEmpresas Empresa = new EntEmpresas();
                    Empresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                    Empresa.DescEmpresa = dr["DescEmpresa"].ToString();
                    LstEmpresas.Add(Empresa);
                }
                return LstEmpresas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<EntEmpresas> GetListSubEmpresasActivasPorNombre(int IdEmpresa, string DescEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerSubEmpresasActivasPorNombre(IdEmpresa, DescEmpresa);
                List<EntEmpresas> LstSubEmpresas = new List<EntEmpresas>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntEmpresas Empresa = new EntEmpresas();
                    Empresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                    Empresa.DescEmpresa = dr["DescEmpresa"].ToString();
                    LstSubEmpresas.Add(Empresa);
                }
                return LstSubEmpresas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerSubEmpresasActivasPorNombre(int IdEmpresa, string DescEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdEmpresa, DescEmpresa " +
                                    "FROM dbo.tb_Empresas " +
                                    "WHERE Estatus = 1 " +
                                    "AND IdEmpresaPadre = " + IdEmpresa + " " +
                                    "AND DescEmpresa LIKE '%" + DescEmpresa + "%'");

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

        public List<EntEmpresas> GetListSubEmpresasPorNombre(int IdEmpresa, string DescEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerSubEmpresasPorNombre(IdEmpresa, DescEmpresa);
                List<EntEmpresas> LstSubEmpresas = new List<EntEmpresas>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntEmpresas Empresa = new EntEmpresas();
                    Empresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                    Empresa.DescEmpresa = dr["DescEmpresa"].ToString();
                    LstSubEmpresas.Add(Empresa);
                }
                return LstSubEmpresas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerSubEmpresasPorNombre(int IdEmpresa, string DescEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdEmpresa, DescEmpresa " +
                                    "FROM dbo.tb_Empresas " +
                                    "WHERE IdEmpresaPadre = " + IdEmpresa + " " +
                                    "AND DescEmpresa LIKE '%" + DescEmpresa + "%'");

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

        private DataTable ObtenerEmpresasHijo(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdEmpresa, DescEmpresa " +
                                    "FROM dbo.tb_Empresas " +
                                    "WHERE Estatus = 1 " +
                                    "AND IdEmpresaPadre = " + IdEmpresa + " order by DescEmpresa asc");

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

        
        public DataTable ObtenerImagenEmpresa(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select PathLogo from tb_Empresas where IdEmpresa = " + IdEmpresa + "");

                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    connection.Open();
                    da.Fill(dt);
                    connection.Close();
                    return dt;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public byte[] GetEmpresaFotografiaBytePorId(int IdEmpresa)
        {
            try
            {

                DataTable dt = new DataTable();
                dt = ObtenerImagenEmpresa(IdEmpresa);
                EntEmpresas Empresa = new EntEmpresas();
                foreach (DataRow dr in dt.Rows)
                {
                    Empresa.IdEmpresa = IdEmpresa;// Convert.ToInt32(dr["IdEmpresa"]);
                    Empresa.Logo = dr["PathLogo"] != null && !string.IsNullOrEmpty(dr["PathLogo"].ToString()) ? (byte[])dr["PathLogo"] : null;
                }
                return Empresa.Logo;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public EntEmpresas GetEmpresaFotografiaPorId(int IdEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerInfoSubEmpresaPorId(IdEmpresa);
                EntEmpresas Empresa = new EntEmpresas();
                foreach (DataRow dr in dt.Rows)
                {
                    Empresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                    Empresa.Logo = (byte[])dr["PathLogo"];             
                }
                return Empresa;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public string ObtenerAvisoPrivacidad(int IdEmpresa)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT AvisoPrivacidad " +
                                    "FROM dbo.tb_Empresas " +
                                    "WHERE IdEmpresa = " + IdEmpresa);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    string AvisoPrivacidad = string.Empty;
                    connection.Open();
                    AvisoPrivacidad = com.ExecuteScalar().ToString();

                    return AvisoPrivacidad;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public bool existeRFC(string rfc)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select 1 FROM tb_Empresas where RFC = '" + rfc + "'");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    bool Existe = false;
                    connection.Open();
                    Existe = Convert.ToBoolean(com.ExecuteScalar());

                    return Existe;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        /// <summary>
        /// metodo que obtiene la validacion si la empresa tiene licencias para dar de alta empleados
        /// </summary>
        /// <param name="idEmpresa"> identificador de empresa o subempresa</param>
        /// <param name="tipoCatalogo"> identificador del grupo de catalogo para obtener el numero de licencias</param>
        /// <returns>valor logico (false no contiene licencias, true contiene licencias) </returns>
        public int tieneLicencias(int idEmpresa, string modulo)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                int licenciasDisponibles = 0;

                using (connection)
                {
                    SqlCommand com = new SqlCommand("Spr_validaLicencias", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@idEmpresa", idEmpresa);
                    com.Parameters.AddWithValue("@modulo", modulo);

                    var returnParameter = com.Parameters.Add("@tieneLicencias", SqlDbType.Int);
                    returnParameter.Direction = ParameterDirection.ReturnValue;
                    connection.Open();
                    com.ExecuteNonQuery();
                    licenciasDisponibles = Convert.ToInt32(returnParameter.Value);
                    return licenciasDisponibles;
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
        }



        public int insertarTipodeLicencias(int idEmpresaInsertada, EntEmpresas empresa)
        {
            int licencias = 0;
            int idGrupo = 17;
            string clave = "";
            int idPlan = 0;

            try
            {
                if (empresa.eslicenciBajoDemanda == 1) {           
                    clave = "5";
                    licencias = 0;
                }
                else {
                    licencias = empresa.licenciasAsignadas;
                    clave = "6";
                }
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("INSERT INTO dbo.tb_PlanContratado "
                                       +" (idEmpresa "
                                       + " , idGrupo "
                                       + " , clave "
                                       + " , licencias) "
                                       + " output INSERTED.idPlanContratado VALUES "
                                       + " ("+ idEmpresaInsertada
                                       + " ,"+idGrupo
                                       + " ,"+clave
                                       + " ,"+ licencias+") ");


                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    idPlan = (int)com.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return idPlan;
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


        private DataTable obtenerEmpresaConAsignacionDeLicencias(int idEmpresaPadre)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(" SELECT plc.idEmpresa, plc.licencias FROM tb_PlanContratado plc ");
                    Query.Append(" INNER JOIN tb_Empresas empresa ");
                    Query.Append(" ON plc.idEmpresa = empresa.IdEmpresa ");
                    Query.Append(" AND empresa.IdEmpresaPadre ="+ idEmpresaPadre);
                    Query.Append(" WHERE plc.idGrupo = 17 and plc.clave = 6; ");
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


        public int obtenerLicenciasEnUsoNoAsignadas(int idEmpresaPadre, string queryInSubEmpresas)
        {
            int licenciasEnUso = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(" SELECT sum(suma)  FROM ");
                    Query.Append(" (SELECT Count(*) as suma FROM tb_Empleados empleado ");
                    Query.Append(" WHERE empleado.IdEmpresa IN(SELECT DISTINCT empresa.IdEmpresa FROM tb_Empresas empresa ");
                    Query.Append(" WHERE empresa.Estatus = 1 AND empresa.IdEmpresaPadre ="+ idEmpresaPadre + " and empresa.IdEmpresa not IN("+ queryInSubEmpresas + ") ");
                    Query.Append(" OR empresa.Estatus = 1 AND empresa.IdEmpresa = "+ idEmpresaPadre + "  AND empresa.IdEmpresa not IN("+ queryInSubEmpresas + ")) ");
                    Query.Append(" AND empleado.Estatus = 1 ");
                    Query.Append(" AND NOT EXISTS(SELECT * FROM tb_AccesoUsuariosStaff staff ");
                    Query.Append(" WHERE staff.IdEmpleado = empleado.IdEmpleado) ");
                    Query.Append(" union all ");
                    Query.Append(" SELECT count(*) FROM tb_AccesoUsuariosColaborador acCol ");
                    Query.Append(" INNER JOIN  tb_AccesoUsuariosStaff staff ON ");
                    Query.Append(" acCol.IdEmpleado = staff.IdEmpleado ");
                    Query.Append(" INNER JOIN tb_Empleados empleado ");
                    Query.Append(" ON empleado.IdEmpleado = acCol.IdEmpleado ");
                    Query.Append(" and  empleado.IdEmpresa IN(SELECT DISTINCT empresa.IdEmpresa FROM tb_Empresas empresa ");
                    Query.Append(" WHERE  empresa.Estatus = 1 AND empresa.IdEmpresaPadre ="+ idEmpresaPadre + " AND  empresa.IdEmpresa not IN("+ queryInSubEmpresas + ") ");
                    Query.Append(" OR  empresa.Estatus = 1 AND empresa.IdEmpresa ="+ idEmpresaPadre + " AND  empresa.IdEmpresa not IN("+ queryInSubEmpresas + ")) ");
                    Query.Append(" AND empleado.Estatus = 1 ");
                    Query.Append(" ) as licencias ");

                    SqlCommand comQuery = new SqlCommand(Query.ToString(), connection);                
                    connection.Open();
                    licenciasEnUso = (int)comQuery.ExecuteScalar();
                    connection.Close();
                }
                //El usuario administrador no se cuenta como licencia, por eso se resta uno
                return licenciasEnUso;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int actualizaDatosEmpresa(EntEmpresas datosEmpresa)
        {
            int filas = 0;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string insert = @"UPDATE [dbo].[tb_Empresas]
                                       SET [DescEmpresa] = @DesEmpresa
                                          ,[Calle] = @Calle
                                          ,[NumeroExterior] = @NumeroExterior
                                          ,[NumeroInterior] = @NumeroInterior
                                          ,[IdCP] = @IdCP
                                          ,[RFC] = @RFC
                                          ,[RazonSocial] = @RazonSocial
                                          ,[RepresentanteLegal] = dbo.encriptionValue('"+datosEmpresa.RepresentanteLegal+@"')
                                          ,[Estatus] = @Estatus
                                          ,[PathLogo] = @PathLogo
                                          ,[AvisoPrivacidad] = @AvisoPrivacidad
                                          ,[Clave] =@Clave
                                          ,[telefono] = @telefono
                                     WHERE  IdEmpresa = @idEmpresa
                                    ";

                    SqlCommand com = new SqlCommand(insert, connection);
                    com.Parameters.Add("@DesEmpresa", SqlDbType.NVarChar);
                    com.Parameters["@DesEmpresa"].Value = datosEmpresa.DescEmpresa;
                    com.Parameters.Add("@Calle", SqlDbType.NVarChar);
                    com.Parameters["@Calle"].Value = datosEmpresa.Calle;
                    com.Parameters.Add("@NumeroExterior", SqlDbType.NVarChar);
                    com.Parameters["@NumeroExterior"].Value = datosEmpresa.NumeroExterior;
                    com.Parameters.Add("@NumeroInterior", SqlDbType.NVarChar);
                    com.Parameters["@NumeroInterior"].Value = datosEmpresa.NumeroInterior;
                    com.Parameters.Add("@IdCP", SqlDbType.Int);
                    com.Parameters["@IdCP"].Value = datosEmpresa.CodigoPostal.IdCP;
                    com.Parameters.Add("@RFC", SqlDbType.NVarChar);
                    com.Parameters["@RFC"].Value = datosEmpresa.RFC;
                    com.Parameters.Add("@RazonSocial", SqlDbType.NVarChar);
                    com.Parameters["@RazonSocial"].Value = datosEmpresa.RazonSocial;
                    com.Parameters.Add("@Estatus", SqlDbType.Int);
                    com.Parameters["@Estatus"].Value = datosEmpresa.Estatus;
                    com.Parameters.Add("@PathLogo", SqlDbType.Image);
                    com.Parameters["@PathLogo"].Value = datosEmpresa.Logo;
                    com.Parameters.Add("@AvisoPrivacidad", SqlDbType.NVarChar);
                    com.Parameters["@AvisoPrivacidad"].Value = datosEmpresa.AvisoPrivacidad;
                    com.Parameters.Add("@Clave", SqlDbType.NVarChar);
                    com.Parameters["@Clave"].Value = datosEmpresa.ClaveGiro;
                    com.Parameters.Add("@telefono", SqlDbType.NVarChar);
                    com.Parameters["@telefono"].Value = datosEmpresa.Telefono;
                    com.Parameters.Add("@IdEmpresa", SqlDbType.Int);
                    com.Parameters["@IdEmpresa"].Value = datosEmpresa.IdEmpresa;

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

    }
}