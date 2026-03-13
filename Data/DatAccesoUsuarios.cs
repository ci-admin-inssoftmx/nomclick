using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using com.inssoftmx.Entity;

namespace com.inssoftmx.Data
{
    public class DatAccesoUsuarios
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private const int ID_GRUPO_ASIGNACION_CENTRO_TRABAJO = 42;
        private const string CLAVE_ORIGEN_CENTO_TRABAJO = "2";
        private const string QUERY_OBTENER_CENTROS_ASIGNADOS = @"SELECT empc.idCentroDeTrabajo, cent.nombre, cent.idEmpresa FROM tb_EmpleadoCentroDeTrabajo empc
        INNER JOIN tb_CentroDeTrabajo cent ON cent.idCentroDeTrabajo = empc.idCentroDeTrabajo and cent.estatus = 1 
		INNER JOIN tb_Empresas emp ON emp.IdEmpresa = cent.idEmpresa
		INNER JOIN tb_Empresas empPadre ON empPadre.IdEmpresa = emp.IdEmpresaPadre
        WHERE empc.idEmpleado = @idEmpleado
        ORDER BY empPadre.DescEmpresa, emp.DescEmpresa, cent.nombre ASC";

        private const string QUERY_CENTROS_POR_EMPRESA = @"SELECT cenTrabajo.idCentroDeTrabajo, cenTrabajo.nombre
        FROM tb_CentroDeTrabajo cenTrabajo  WHERE cenTrabajo.idEmpresa = @idEmpresa   
        AND cenTrabajo.estatus = 1  ORDER BY cenTrabajo.nombre ASC";
        //COLABORADORES
        public EntAccesoUsuarios GetUsuarioColaborador(int IdEmpleado)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerUsuarioColaborador(IdEmpleado);
                EntAccesoUsuarios entAccesoUsuarios = new EntAccesoUsuarios();
                foreach (DataRow dr in dt.Rows)
                {
                    entAccesoUsuarios.IdAccesoUsuarioColaborador = int.Parse(dr["IdAccesoUsuarioColaborador"].ToString());
                    entAccesoUsuarios.Empleado = new EntEmpleado();
                    entAccesoUsuarios.Empleado.Nombres = dr["Nombre"].ToString();
                    entAccesoUsuarios.Empleado.IdEmpleado = int.Parse(dr["IdEmpleado"].ToString());
                    entAccesoUsuarios.Empleado.NoColaborador = dr["NoColaborador"].ToString();
                    entAccesoUsuarios.Empleado.Empresa = new EntEmpresas();
                    entAccesoUsuarios.Empleado.Empresa.IdEmpresa = int.Parse(dr["IdEmpresa"].ToString());
                    entAccesoUsuarios.Empleado.Empresa.DescEmpresa = dr["DescEmpresa"].ToString();

                    entAccesoUsuarios.Usuario = dr["UsuarioColaborador"].ToString();
                    entAccesoUsuarios.Contrasenia = dr["ContraseniaColaborador"].ToString();
                    entAccesoUsuarios.PasswordEncriptado = "";
                    entAccesoUsuarios.AvisoPrivacidad = int.Parse(dr["AvisoPrivacidad"].ToString());
                    entAccesoUsuarios.FechaAvisoPrivacidad = (string.IsNullOrEmpty(dr["FechaAvisoPrivacidad"].ToString())) ? DateTime.Now : Convert.ToDateTime(dr["FechaAvisoPrivacidad"].ToString());
                    entAccesoUsuarios.FechaAvisoPrivacidadStr = Convert.ToDateTime(string.IsNullOrEmpty(dr["FechaAvisoPrivacidad"].ToString()) ? DateTime.Now.ToString() : dr["FechaAvisoPrivacidad"].ToString()).ToString("dd/MM/yyyy");
                    entAccesoUsuarios.FechaUltimoAcceso = (string.IsNullOrEmpty(dr["FechaUltimoAcceso"].ToString())) ? DateTime.Now : Convert.ToDateTime(dr["FechaUltimoAcceso"].ToString());
                    entAccesoUsuarios.FechaUltimoAccesoStr = Convert.ToDateTime(string.IsNullOrEmpty(dr["FechaUltimoAcceso"].ToString()) ? DateTime.Now.ToString() : dr["FechaUltimoAcceso"].ToString()).ToString("dd/MM/yyyy");
                    entAccesoUsuarios.EstatusCambioContrasena = int.Parse(dr["EstatusCambioContrasena"].ToString());
                    entAccesoUsuarios.FechaCreacion = Convert.ToDateTime(dr["FechaCreacion"].ToString());
                    entAccesoUsuarios.FechaCreacionStr = Convert.ToDateTime(dr["FechaCreacion"]).ToString("dd/MM/yyyy");
                    entAccesoUsuarios.Intentos = int.Parse(dr["Intentos"].ToString());
                    entAccesoUsuarios.TipoAcceso = int.Parse(dr["TipoAcceso"].ToString());
                    entAccesoUsuarios.Rol = new EntRoles();
                    entAccesoUsuarios.Rol.IdRol = int.Parse(dr["IdRol"].ToString());
                    entAccesoUsuarios.Rol.DescRol = dr["DescRol"].ToString();
                    entAccesoUsuarios.Estatus = new EntCatEstatus();
                    entAccesoUsuarios.Estatus.IdEstatus = int.Parse(dr["IdEstatus"].ToString());
                    entAccesoUsuarios.Estatus.DescripcionEstatus = dr["DescripcionEstatus"].ToString();
                    entAccesoUsuarios.TipoUsuarioDesc = dr["TipoUsuario"].ToString();
                    entAccesoUsuarios.TipoAccesoDesc = dr["TipoAccesoDesc"].ToString();

                }
                return entAccesoUsuarios;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable ObtenerUsuarioColaborador(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT userC.IdAccesoUsuarioColaborador, userC.IdEmpleado,emp.NoColaborador, userC.UsuarioColaborador,userC.ContraseniaColaborador, 'Colaborador' AS TipoUsuario,userC.AvisoPrivacidad,userC.FechaAvisoPrivacidad,userC.EstatusCambioContrasena, ");
                    Query.Append("userC.FechaUltimoAcceso, userC.FechaCreacion,userC.Intentos,userC.TipoAcceso, CASE userC.TipoAcceso WHEN '1' THEN 'Portal Corporativo' WHEN '2' THEN 'Portal ADH' END AS TipoAccesoDesc, ");
                    Query.Append("userC.IdEstatus,catE.DescripcionEstatus,dbo.decryptValue(emp.Nombres) +' '+dbo.decryptValue(emp.ApellidoPaterno) +' '+dbo.decryptValue(emp.ApellidoMaterno) AS Nombre,emp.IdEmpresa, empr.DescEmpresa, userC.IdRol , rol.DescRol ");
                    Query.Append("FROM dbo.tb_AccesoUsuariosColaborador userC ");
                    Query.Append("JOIN dbo.tb_CatEstatus catE ON catE.IdEstatus = userC.IdEstatus ");
                    Query.Append("JOIN dbo.tb_Roles rol ON rol.IdRol= userC.IdRol ");
                    Query.Append("JOIN dbo.tb_Empleados emp ON emp.IdEmpleado = userC.IdEmpleado ");
                    Query.Append("JOIN  dbo.tb_Empresas empr ON empr.IdEmpresa = emp.IdEmpresa ");
                    Query.Append(" WHERE userC.IdEmpleado = " + IdEmpleado + "");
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

        public int InsertaUsuarioColaborador(EntAccesoUsuarios entAccesoUsuarioColaborador)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("INSERT dbo.tb_AccesoUsuariosColaborador ( IdEmpleado ,UsuarioColaborador ,ContraseniaColaborador ,PasswordEncriptado , ");
                    Query.Append("AvisoPrivacidad, FechaAvisoPrivacidad, FechaUltimoAcceso, EstatusCambioContrasena, FechaCreacion, ");
                    Query.Append("Intentos, TipoAcceso, IdRol, IdEstatus) ");
                    Query.Append("VALUES(" + entAccesoUsuarioColaborador.Empleado.IdEmpleado + ", '" + entAccesoUsuarioColaborador.Usuario + "', '" + entAccesoUsuarioColaborador.Contrasenia + "', '" + entAccesoUsuarioColaborador.PasswordEncriptado + "', ");
                    Query.Append("0, NULL, NULL, 0, GETDATE(), ");
                    Query.Append("0, " + entAccesoUsuarioColaborador.TipoAcceso +", "+ entAccesoUsuarioColaborador.Rol.IdRol + ", " + entAccesoUsuarioColaborador.Estatus.IdEstatus + ") ");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int Estatus = 0;
                    connection.Open();
                    Estatus = com.ExecuteNonQuery();

                    return Estatus;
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

        public int ActualizaUsuarioColaborador(EntAccesoUsuarios entAccesoUsuarios, bool RestableceContrasenia)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("UPDATE tb_AccesoUsuariosColaborador SET UsuarioColaborador='" + entAccesoUsuarios.Usuario + "', TipoAcceso= " + entAccesoUsuarios.TipoAcceso + ", IdRol= " + entAccesoUsuarios.Rol.IdRol + ",IdEstatus= " + entAccesoUsuarios.Estatus.IdEstatus + " , Intentos= 0 ");
                    if (RestableceContrasenia == true)
                    {
                        Query.Append(", ContraseniaColaborador='" + entAccesoUsuarios.Contrasenia + "', PasswordEncriptado='" + entAccesoUsuarios.PasswordEncriptado + "' ");
                    }
                    Query.Append("WHERE IdEmpleado = " + entAccesoUsuarios.IdAccesoUsuarioColaborador + " ");

                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int Estatus = 0;
                    connection.Open();
                    Estatus = com.ExecuteNonQuery();

                    return Estatus;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int EliminaUsuarioColaborador(int IdUsuarioEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("UPDATE tb_AccesoUsuariosColaborador SET IdEstatus= 0 WHERE IdEmpleado= " + IdUsuarioEmpleado + "");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int Estatus = 0;
                    connection.Open();
                    Estatus = com.ExecuteNonQuery();

                    return Estatus;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<EntEmpleado> ObtenerUsuariosEmpleados(int TipoEmpleado, string NoColaborador, string Nombre, int IdEmpresa, string Accion, int idCentroDeTrabajo)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerUsuariosEmpleadosCon(TipoEmpleado, NoColaborador, Nombre, IdEmpresa, Accion, idCentroDeTrabajo);
                List<EntEmpleado> LstEmppleado = new List<EntEmpleado>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntEmpleado entEmpleado = new EntEmpleado();
                    entEmpleado.IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]);
                    entEmpleado.noColaborador = dr["NoColaborador"].ToString();
                    entEmpleado.nombreCompletoEmpleado = dr["Nombre"].ToString();
                    entEmpleado.Empresa = new EntEmpresas();
                    entEmpleado.Empresa.IdEmpresa = int.Parse(dr["IdEmpresa"].ToString());
                    entEmpleado.Empresa.DescEmpresa = dr["DescEmpresa"].ToString();
                    entEmpleado.email = dr["Email"].ToString();
                    entEmpleado.AreadeSalud = new EntCatAreaDeSalud();
                    entEmpleado.AreadeSalud.DescCatAreaSalud = dr["DescCatAreaSalud"].ToString();
                    entEmpleado.usuario = dr["usuario"].ToString();
                    entEmpleado.nivelesAsignados = obtenerNivelesAsignados(entEmpleado.IdEmpleado, idCentroDeTrabajo);

                    LstEmppleado.Add(entEmpleado);
                }
                return LstEmppleado;

            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable ObtenerUsuariosEmpleadosCon(int TipoEmpleado, string NoColaborador, string Nombre, int IdEmpresa, string Accion, int idCentroDeTrabajo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT  emp.IdEmpleado,emp.NoColaborador, dbo.decryptValue(emp.Nombres) +' '+ dbo.decryptValue(emp.ApellidoPaterno) +' '+dbo.decryptValue(emp.ApellidoMaterno) AS Nombre,emp.IdEmpresa, empr.DescEmpresa , dbo.decryptValue(emp.email) as Email, ");
                    Query.Append(" CASE  WHEN  Area.DescCatAreaSalud IS NULL  THEN 'Sin información'    ELSE  Area.DescCatAreaSalud  END  AS DescCatAreaSalud, ");
                    Query.Append("emple.").Append(TipoEmpleado == 1 ? "UsuarioStaff" : "UsuarioColaborador").Append(" AS usuario");
                    Query.Append(" FROM dbo.tb_Empleados emp ");
                    Query.Append(" FULL OUTER  join tb_CatAreadeSalud as Area on emp.IdCatAreaSalud = Area.IdCatAreaSalud  AND emp.IdEmpresa = Area.IdEmpresa ");
                    Query.Append(" JOIN dbo.tb_Empresas empr ON empr.IdEmpresa= emp.IdEmpresa ");
                    Query.Append(" INNER JOIN tb_EmpleadoCentroDeTrabajo empCenTra on empCenTra.idEmpleado = emp.IdEmpleado AND empCenTra.clave = '1' ")
                        .Append(" AND empCenTra.idCentroDeTrabajo = ").Append(idCentroDeTrabajo);
                    Query.Append(" LEFT JOIN dbo.").Append(TipoEmpleado == 1 ? "tb_AccesoUsuariosStaff" : "tb_AccesoUsuariosColaborador").Append(" emple ");
                    Query.Append(" ON emple.IdEmpleado = emp.IdEmpleado ");
                    Query.Append("JOIN dbo.tb_CatEstatus st ON st.IdEstatus = emple.IdEstatus ");
                    Query.Append("WHERE emp.Estatus= 1 AND empr.Estatus= 1 AND emp.NoColaborador LIKE '%" + NoColaborador + "%' " +
                        " AND (empr.IdEmpresa = " + IdEmpresa + " OR empr.IdEmpresaPadre = " + IdEmpresa + ")" +
                        " AND dbo.decryptValue(emp.Nombres) + ' ' +  dbo.decryptValue(emp.ApellidoPaterno) + ' ' + dbo.decryptValue(emp.ApellidoMaterno) LIKE '%" + Nombre + "%'");
                    Query.Append(" AND st.IdEstatus IN ").Append(Accion.Equals("2") ? " (1) " : " (SELECT ce.IdEstatus FROM tb_CatEstatus ce) ");
                    Query.Append(" AND emple.IdRol NOT IN ((SELECT cv.clave FROM tb_CatValores cv WHERE cv.idGrupo = 19)) ");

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

        public List<EntEmpleado> ObtenerUsuariosEmpleadosSinUsuario(int TipoEmpleado, string NoColaborador, string Nombre, int IdEmpresa, int idCentroDeTrabajo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    DataTable dt = new DataTable();
                    dt = ObtenerUsuariosEmpleadosSin(TipoEmpleado, NoColaborador, Nombre, IdEmpresa, idCentroDeTrabajo);
                    List<EntEmpleado> LstEmppleado = new List<EntEmpleado>();
                    foreach (DataRow dr in dt.Rows)
                    {
                        EntEmpleado entEmpleado = new EntEmpleado();
                        entEmpleado.Estatus = Convert.ToInt32(dr["Estatus"]);
                        entEmpleado.IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]);
                        entEmpleado.noColaborador = dr["NoColaborador"].ToString();
                        entEmpleado.nombreCompletoEmpleado = dr["Nombre"].ToString();
                        entEmpleado.Empresa = new EntEmpresas();
                        entEmpleado.Empresa.IdEmpresa = int.Parse(dr["IdEmpresa"].ToString());
                        entEmpleado.Empresa.DescEmpresa = dr["DescEmpresa"].ToString();
                        entEmpleado.email = dr["Email"].ToString();
                        entEmpleado.AreadeSalud = new EntCatAreaDeSalud();
                        entEmpleado.AreadeSalud.DescCatAreaSalud = dr["DescCatAreaSalud"].ToString();
                        entEmpleado.nivelesAsignados = obtenerNivelesAsignados(entEmpleado.IdEmpleado, idCentroDeTrabajo);

                        LstEmppleado.Add(entEmpleado);
                    }
                    return LstEmppleado;
                }

            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerUsuariosEmpleadosSin(int TipoEmpleado, string NoColaborador, string Nombre, int IdEmpresa, int idCentroDeTrabajo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT emp.Estatus, emp.IdEmpleado, emp.NoColaborador, dbo.decryptValue(emp.Nombres) +' '+ dbo.decryptValue(emp.ApellidoPaterno) +' '+dbo.decryptValue(emp.ApellidoMaterno) AS Nombre, emp.IdEmpresa, empr.DescEmpresa, dbo.decryptValue(emp.email) as Email,  ");
                    Query.Append(" CASE  WHEN  Area.DescCatAreaSalud IS NULL  THEN 'Sin información'    ELSE  Area.DescCatAreaSalud  END  AS DescCatAreaSalud ");
                    Query.Append(" FROM dbo.tb_Empleados emp ");
                    Query.Append(" FULL OUTER  join tb_CatAreadeSalud as Area on emp.IdCatAreaSalud = Area.IdCatAreaSalud  AND emp.IdEmpresa = Area.IdEmpresa ");
                    Query.Append(" JOIN dbo.tb_Empresas empr ON empr.IdEmpresa = emp.IdEmpresa ");
                    Query.Append(" INNER JOIN tb_EmpleadoCentroDeTrabajo empCenTra on empCenTra.idEmpleado = emp.IdEmpleado AND empCenTra.clave = '1' ")
                        .Append(" AND empCenTra.idCentroDeTrabajo = ").Append(idCentroDeTrabajo);
                    Query.Append(" LEFT JOIN dbo.").Append(TipoEmpleado == 1 ? "tb_AccesoUsuariosStaff" : "tb_AccesoUsuariosColaborador").Append(" emple ");
                    Query.Append(" ON emple.IdEmpleado = emp.IdEmpleado WHERE emp.Estatus= 1 AND empr.Estatus= 1 " +
                        " AND emp.NoColaborador LIKE '%" + NoColaborador + "%' " +
                        " AND dbo.decryptValue(emp.Nombres) + ' ' + dbo.decryptValue(emp.ApellidoPaterno) + ' ' + dbo.decryptValue(emp.ApellidoMaterno) LIKE '%" + Nombre + "%'" +
                        " AND (empr.IdEmpresa = " + IdEmpresa + " OR empr.IdEmpresaPadre = " + IdEmpresa + ")");
                    Query.Append("AND emple.").Append(TipoEmpleado == 1 ? "UsuarioStaff" : "UsuarioColaborador").Append(" IS NULL ");
                    Query.Append(@" AND emp.IdEmpleado NOT IN (SELECT staff.IdEmpleado FROM tb_AccesoUsuariosStaff staff 
                                    WHERE staff.IdRol IN((SELECT cv.clave FROM tb_CatValores cv WHERE cv.idGrupo = 19)) UNION
                                    SELECT colaborador.IdEmpleado FROM tb_AccesoUsuariosColaborador colaborador
                                    WHERE colaborador.IdRol IN ((SELECT cv.clave FROM tb_CatValores cv WHERE cv.idGrupo = 19)))");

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


        //STAFF 

        public EntAccesoUsuarios GetUsuarioStaff(int IdEmpleado)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerUsuarioStaff(IdEmpleado);
                EntAccesoUsuarios entAccesoUsuarios = new EntAccesoUsuarios();
                foreach (DataRow dr in dt.Rows)
                {
                    entAccesoUsuarios.IdAccesoUsuarioColaborador = int.Parse(dr["IdAccesoUsuarioStaff"].ToString());
                    entAccesoUsuarios.Empleado = new EntEmpleado();
                    entAccesoUsuarios.Empleado.Nombres = dr["Nombre"].ToString();
                    entAccesoUsuarios.Empleado.IdEmpleado = int.Parse(dr["IdEmpleado"].ToString());
                    entAccesoUsuarios.Empleado.NoColaborador = dr["NoColaborador"].ToString();
                    entAccesoUsuarios.Empleado.Empresa = new EntEmpresas();
                    entAccesoUsuarios.Empleado.Empresa.IdEmpresa = int.Parse(dr["IdEmpresa"].ToString());
                    entAccesoUsuarios.Empleado.Empresa.DescEmpresa = dr["DescEmpresa"].ToString();

                    entAccesoUsuarios.Usuario = dr["UsuarioStaff"].ToString();
                    entAccesoUsuarios.Contrasenia = dr["ContraseniaStaff"].ToString();
                    entAccesoUsuarios.PasswordEncriptado = "";
                    entAccesoUsuarios.AvisoPrivacidad = int.Parse(dr["AvisoPrivacidad"].ToString());
                    entAccesoUsuarios.FechaAvisoPrivacidad = (string.IsNullOrEmpty(dr["FechaAvisoPrivacidad"].ToString())) ? DateTime.Now : Convert.ToDateTime(dr["FechaAvisoPrivacidad"].ToString());
                    entAccesoUsuarios.FechaAvisoPrivacidadStr = Convert.ToDateTime(string.IsNullOrEmpty(dr["FechaAvisoPrivacidad"].ToString()) ? DateTime.Now.ToString() : dr["FechaAvisoPrivacidad"].ToString()).ToString("dd/MM/yyyy");
                    entAccesoUsuarios.FechaUltimoAcceso = (string.IsNullOrEmpty(dr["FechaUltimoAcceso"].ToString())) ? DateTime.Now : Convert.ToDateTime(dr["FechaUltimoAcceso"].ToString());
                    entAccesoUsuarios.FechaUltimoAccesoStr = Convert.ToDateTime(string.IsNullOrEmpty(dr["FechaUltimoAcceso"].ToString()) ? DateTime.Now.ToString() : dr["FechaUltimoAcceso"].ToString()).ToString("dd/MM/yyyy");
                    entAccesoUsuarios.EstatusCambioContrasena = int.Parse(dr["EstatusCambioContrasena"].ToString());
                    entAccesoUsuarios.FechaCreacion = Convert.ToDateTime(dr["FechaCreacion"].ToString());
                    entAccesoUsuarios.FechaCreacionStr = Convert.ToDateTime(dr["FechaCreacion"]).ToString("dd/MM/yyyy");
                    entAccesoUsuarios.Intentos = int.Parse(dr["Intentos"].ToString());
                    entAccesoUsuarios.TipoAcceso = int.Parse(dr["TipoAcceso"].ToString());
                    entAccesoUsuarios.Rol = new EntRoles();
                    entAccesoUsuarios.Rol.IdRol = int.Parse(dr["IdRol"].ToString());
                    entAccesoUsuarios.Rol.DescRol = dr["DescRol"].ToString();
                    entAccesoUsuarios.Estatus = new EntCatEstatus();
                    entAccesoUsuarios.Estatus.IdEstatus = int.Parse(dr["IdEstatus"].ToString());
                    entAccesoUsuarios.Estatus.DescripcionEstatus = dr["DescripcionEstatus"].ToString();
                    entAccesoUsuarios.TipoUsuarioDesc = dr["TipoUsuario"].ToString();
                    entAccesoUsuarios.TipoAccesoDesc = dr["TipoAccesoDesc"].ToString();

                }
                return entAccesoUsuarios;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerUsuarioStaff(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT userS.IdAccesoUsuarioStaff, userS.IdEmpleado,emp.NoColaborador, userS.UsuarioStaff,userS.ContraseniaStaff, 'STAFF' AS TipoUsuario,userS.AvisoPrivacidad,userS.FechaAvisoPrivacidad,userS.EstatusCambioContrasena, ");
                    Query.Append("userS.FechaUltimoAcceso, userS.FechaCreacion,userS.Intentos,userS.TipoAcceso, CASE userS.TipoAcceso WHEN '1' THEN 'Portal Corporativo' WHEN '2' THEN 'Portal ADH' END AS TipoAccesoDesc, ");
                    Query.Append("userS.IdEstatus,catE.DescripcionEstatus,dbo.decryptValue(emp.Nombres) +' '+dbo.decryptValue(emp.ApellidoPaterno) +' '+dbo.decryptValue(emp.ApellidoMaterno) AS Nombre,emp.IdEmpresa, empr.DescEmpresa,userS.IdRol , rol.DescRol ");
                    Query.Append("FROM dbo.tb_AccesoUsuariosStaff userS ");
                    Query.Append("JOIN dbo.tb_CatEstatus catE ON catE.IdEstatus = userS.IdEstatus ");
                    Query.Append("JOIN dbo.tb_Roles rol ON rol.IdRol= userS.IdRol ");
                    Query.Append("JOIN dbo.tb_Empleados emp ON emp.IdEmpleado = userS.IdEmpleado ");
                    Query.Append("JOIN  dbo.tb_Empresas empr ON empr.IdEmpresa = emp.IdEmpresa ");
                    Query.Append("WHERE userS.IdEmpleado = " + IdEmpleado + " ");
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

        public int InsertaUsuarioStaff(EntAccesoUsuarios entAccesoUsuarioStaff)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("INSERT dbo.tb_AccesoUsuariosStaff (IdEmpleado ,UsuarioStaff ,ContraseniaStaff ,PasswordEncriptado , ");
                    Query.Append("AvisoPrivacidad ,FechaAvisoPrivacidad ,FechaUltimoAcceso ,EstatusCambioContrasena ,FechaCreacion , ");
                    Query.Append("Intentos ,TipoAcceso ,IdRol ,IdEstatus) ");
                    Query.Append("VALUES  ( " + entAccesoUsuarioStaff.Empleado.IdEmpleado + " ,'" + entAccesoUsuarioStaff.Usuario + "' ,'" + entAccesoUsuarioStaff.Contrasenia + "' ,'" + entAccesoUsuarioStaff.PasswordEncriptado + "' ,  ");
                    Query.Append(" 0 ,NULL ,NULL ,0 ,GETDATE() , ");
                    Query.Append(" 0 ," + entAccesoUsuarioStaff.TipoAcceso + " ," + entAccesoUsuarioStaff.Rol.IdRol + " ," + entAccesoUsuarioStaff.Estatus.IdEstatus + ") ");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int Estatus = 0;
                    connection.Open();
                    Estatus = com.ExecuteNonQuery();

                    return Estatus;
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

        public int ActualizaUsuarioStaff(EntAccesoUsuarios entAccesoUsuarios, bool RestableceContrasenia)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("UPDATE tb_AccesoUsuariosStaff SET UsuarioStaff ='" + entAccesoUsuarios.Usuario + "', IdRol= " + entAccesoUsuarios.Rol.IdRol + " ,IdEstatus = " + entAccesoUsuarios.Estatus.IdEstatus + " , Intentos= 0 ");
                    if (RestableceContrasenia == true)
                    {
                        Query.Append(" , ContraseniaStaff = '" + entAccesoUsuarios.Contrasenia + "',PasswordEncriptado = '" + entAccesoUsuarios.PasswordEncriptado + "' ");
                    }
                    Query.Append("WHERE IdEmpleado = " + entAccesoUsuarios.IdAccesoUsuarioColaborador + " ");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int Estatus = 0;
                    connection.Open();
                    Estatus = com.ExecuteNonQuery();

                    return Estatus;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int EliminaUsuarioStaff(int idEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("UPDATE tb_AccesoUsuariosStaff SET IdEstatus= 0 WHERE IdEmpleado = " + idEmpleado + "");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int Estatus = 0;
                    connection.Open();
                    Estatus = com.ExecuteNonQuery();

                    return Estatus;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int ActualizarFechaUltimoAcceso(string tipoAcceso, int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("UPDATE dbo.tb_AccesoUsuarios" + tipoAcceso + " " +
                                    "SET FechaUltimoAcceso = GETDATE() " +
                                    "WHERE IdEmpleado = " + IdEmpleado);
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

        //GENERALES
        private DataTable ObtenerEstatusPorEmpresa(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdEstatus, DescripcionEstatus " +
                                    "FROM dbo.tb_CatEstatus");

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

        public List<EntCatEstatus> GetListEstatusEmpresa(int IdEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerEstatusPorEmpresa(IdEmpresa);
                List<EntCatEstatus> LstEmpresas = new List<EntCatEstatus>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatEstatus Estatus = new EntCatEstatus();
                    Estatus.IdEstatus = Convert.ToInt32(dr["IdEstatus"]);
                    Estatus.DescripcionEstatus = dr["DescripcionEstatus"].ToString();
                    LstEmpresas.Add(Estatus);
                }
                return LstEmpresas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public DataTable ObtenerEstatusInactivo(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(" SELECT IdEstatus FROM dbo.tb_CatEstatus WHERE DescripcionEstatus='INACTIVO' ");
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

        /// <summary>
        /// Query que trae los privilegios para un staff
        /// </summary>
        /// <returns></returns>
        public DataTable ObtenerCaPrivilegios(int idEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT AreaSalud.IdCatAreaSalud, AreaSalud.DescCatAreaSalud,  " +
                                 "Division.IdCatDivision, Division.DescCatDivision, " +
                                 "Territorio.IdCatTerritorio, Territorio.DescCatTerritorio, " +
                                 "EstatalBinomio.IdCatEstatalBinomio, EstatalBinomio.DescCatEstatalBinomio, " +
                                 "RegionPlanta.IdCatRegionPlanta, RegionPlanta.DescCatRegionPlanta, " +
                                 "LugarTrabajo.IdCatLugarTrabajo, LugarTrabajo.DescCatLugarTrabajo, " +
                                 "UnidadNegocio.IdCatUnidadNegocio, UnidadNegocio.DescCatUnidadNegocio " +
                                 "FROM dbo.tb_CatAreadeSalud AreaSalud " +
                                 "INNER JOIN dbo.tb_CatDivision Division " +
                                 "ON Division.IdCatAreaSalud = AreaSalud.IdCatAreaSalud  and Division.IdEmpresa = AreaSalud.IdEmpresa " +
                                 "INNER JOIN dbo.tb_CatTerritorio Territorio " +
                                 "ON Territorio.IdCatDivision = Division.IdCatDivision and Territorio.IdEmpresa = Division.IdEmpresa " +
                                 "INNER JOIN dbo.tb_CatEstatalBinomio EstatalBinomio " +
                                 "ON EstatalBinomio.IdCatTerritorio = Territorio.IdCatTerritorio  and EstatalBinomio.IdEmpresa = Territorio.IdEmpresa " +
                                 "INNER JOIN dbo.tb_CatRegionPlanta RegionPlanta " +
                                 "ON RegionPlanta.IdCatEstatalBinomio = EstatalBinomio.IdCatEstatalBinomio  and RegionPlanta.IdEmpresa = EstatalBinomio.IdEmpresa " +
                                 "INNER JOIN dbo.tb_CatLugaresTrabajo LugarTrabajo " +
                                 "ON LugarTrabajo.IdCatRegionPlanta = RegionPlanta.IdCatRegionPlanta and LugarTrabajo.IdEmpresa = RegionPlanta.IdEmpresa " +
                                 "FULL JOIN dbo.tb_CatUnidadNegocio UnidadNegocio " +
                                 "ON UnidadNegocio.IdCatLugarTrabajo = LugarTrabajo.IdCatLugarTrabajo and UnidadNegocio.IdEmpresa = LugarTrabajo.IdEmpresa " +
                                 "where AreaSalud.IdEmpresa = " + idEmpresa + " and Division.IdEmpresa = " + idEmpresa + " and Territorio.IdEmpresa = " + idEmpresa + " and EstatalBinomio.IdEmpresa = " + idEmpresa + " and RegionPlanta.IdEmpresa = " + idEmpresa + " " +
                                 "and LugarTrabajo.IdEmpresa = " + idEmpresa + " and UnidadNegocio.idEmpresa = " + idEmpresa + "");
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

        public List<EntCatUnidadNegocio> lstPrivilegiosStaff(int idEmpresa)
        {
            DataTable dt = new DataTable();
            dt = ObtenerCaPrivilegios(idEmpresa);
            List<EntCatUnidadNegocio> lstUnidad = new List<EntCatUnidadNegocio>();
            foreach (DataRow dr in dt.Rows)
            {
                EntCatUnidadNegocio unidad = new EntCatUnidadNegocio();
                unidad.IdCatUnidadNegocio = (!string.IsNullOrEmpty(dr["IdCatUnidadNegocio"].ToString())) ? Convert.ToInt32(dr["IdCatUnidadNegocio"]) : 0;
                unidad.DescCatUnidadNegocio = (!string.IsNullOrEmpty(dr["DescCatUnidadNegocio"].ToString())) ? dr["DescCatUnidadNegocio"].ToString() : "";
                unidad.LugarTrabajo = new EntCatLugaresTrabajo();
                unidad.LugarTrabajo.IdCatLugarTrabajo = Convert.ToInt32(dr["IdCatLugarTrabajo"]);
                unidad.LugarTrabajo.DescCatLugarTrabajo = dr["DescCatLugarTrabajo"].ToString();
                unidad.LugarTrabajo.RegionPlanta = new EntCatRegionPlanta();
                unidad.LugarTrabajo.RegionPlanta.IdCatRegionPlanta = Convert.ToInt32(dr["IdCatRegionPlanta"]);
                unidad.LugarTrabajo.RegionPlanta.DescCatRegionPlanta = dr["DescCatRegionPlanta"].ToString();
                unidad.LugarTrabajo.RegionPlanta.EstatalBinomio = new EntCatEstatalBinomio();
                unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio = Convert.ToInt32(dr["IdCatEstatalBinomio"]);
                unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio = dr["DescCatEstatalBinomio"].ToString();
                unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio = new EntCatTerritorio();
                unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio = Convert.ToInt32(dr["IdCatTerritorio"]);
                unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio = dr["DescCatTerritorio"].ToString();
                unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division = new EntCatDivision();
                unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision = Convert.ToInt32(dr["IdCatDivision"]);
                unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision = dr["DescCatDivision"].ToString();
                unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud = new EntCatAreaDeSalud();
                unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud = Convert.ToInt32(dr["IdCatAreaSalud"]);
                unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud = dr["DescCatAreaSalud"].ToString();
                lstUnidad.Add(unidad);
            }
            return lstUnidad;
        }

        public int actualizarTbEmpleadoEstatus(int idEmpleado, int estatus)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("UPDATE dbo.tb_Empleados " +
                                    "set Estatus = " + estatus +
                                    "WHERE IdEmpleado = " + idEmpleado);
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

        public List<EntCatEstatus> obtenerListaEstatusUsuarioColStaff(int idEmpleado)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = obtenerEstatusUsuarioColStaff(idEmpleado);
                List<EntCatEstatus> LstEmpresas = new List<EntCatEstatus>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatEstatus estatus = new EntCatEstatus();
                    estatus.IdEstatus = Convert.ToInt32(dr["estatus"]);
                    estatus.DescripcionEstatus = dr["descripcionTabla"].ToString();
                    LstEmpresas.Add(estatus);
                }
                return LstEmpresas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public DataTable obtenerEstatusUsuarioColStaff(int idEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(" select IdEstatus as estatus,'staff' as descripcionTabla from tb_AccesoUsuariosStaff ");
                    Query.Append("  WHERE IdEmpleado = " + idEmpleado);
                    Query.Append(" union all ");
                    Query.Append(" select IdEstatus as estatus,'colaborador' as descripcionTabla from tb_AccesoUsuariosColaborador ");
                    Query.Append("  WHERE IdEmpleado = " + idEmpleado);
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

        private List<EntNivel> obtenerNivelesAsignados(int idEmpleado, int idCentroDeTrabajo)
        {
            return new DatPersonalEmpresa().obtenerNivelesAsignados(idEmpleado, idCentroDeTrabajo);
        }

        public int asignarCentroDeTrabajo(int idEmpleado, int idCentroDeTrabajo)
        {
            int resultado = 0;

            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    string insert = @"INSERT tb_EmpleadoCentroDeTrabajo(idEmpleado, idCentroDeTrabajo,idGrupo,clave) 
                                        OUTPUT inserted.idEmpleadoCentroDeTrabajo VALUES(@idEmpleado, @idCentroDeTrabajo,@idGrupo,@clave)";

                    SqlCommand comInsert = new SqlCommand(insert, connection);
                    comInsert.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    comInsert.Parameters["@idEmpleado"].Value = idEmpleado;
                    comInsert.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comInsert.Parameters["@idCentroDeTrabajo"].Value = idCentroDeTrabajo;
                    comInsert.Parameters.Add("@idGrupo", SqlDbType.Int);
                    comInsert.Parameters["@idGrupo"].Value = ID_GRUPO_ASIGNACION_CENTRO_TRABAJO;
                    comInsert.Parameters.Add("@clave", SqlDbType.NVarChar);
                    comInsert.Parameters["@clave"].Value = CLAVE_ORIGEN_CENTO_TRABAJO;

                    connection.Open();

                    resultado = (int)comInsert.ExecuteScalar();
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

            return resultado;
        }

        public List<EntCentroDeTrabajo> obtenerCentrosDeTrabajoAsignados(int idEmpleado)
        {

            List<EntCentroDeTrabajo> listaCentrosDeTrabajo = new List<EntCentroDeTrabajo>();
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand comQuery = new SqlCommand(QUERY_OBTENER_CENTROS_ASIGNADOS, connection);
                    comQuery.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    comQuery.Parameters["@idEmpleado"].Value = idEmpleado;

                    connection.Open();
                    SqlDataReader dr = comQuery.ExecuteReader();

                    
                    EntCentroDeTrabajo entCentroDeTrabajo = null;

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            entCentroDeTrabajo = new EntCentroDeTrabajo();
                            entCentroDeTrabajo.idCentroDeTrabajo = DBNull.Value.Equals(dr["idCentroDeTrabajo"]) ? 0 : Convert.ToInt32(dr["idCentroDeTrabajo"]);
                            entCentroDeTrabajo.nombre = DBNull.Value.Equals(dr["nombre"]) ? "" : Convert.ToString(dr["nombre"]);
                            entCentroDeTrabajo.idEmpresa = DBNull.Value.Equals(dr["idEmpresa"]) ? 0 : Convert.ToInt32(dr["idEmpresa"]); 

                            entCentroDeTrabajo.jerarquiaCT = obtenerJerarquia(entCentroDeTrabajo.idCentroDeTrabajo, entCentroDeTrabajo.nombre);

                            listaCentrosDeTrabajo.Add(entCentroDeTrabajo);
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
            return listaCentrosDeTrabajo;
        }

        private string obtenerJerarquia(int idCentroDeTrabajo, string nombreCT)
        {
            string jerarquia = string.Empty;
            EntEmpresas empresa = null;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT emps.idEmpresa, emps.descEmpresa, emps.idEmpresaPadre FROM tb_CentroDeTrabajo cts
                        INNER JOIN tb_Empresas emps ON emps.IdEmpresa = cts.idEmpresa
                        WHERE cts.idCentroDeTrabajo = @idCentroDeTrabajo";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = idCentroDeTrabajo;

                    connection.Open();
                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            empresa = new EntEmpresas();
                            empresa.IdEmpresa = DBNull.Value.Equals(dr["idEmpresa"]) ? 0 : Convert.ToInt32(dr["idEmpresa"]);
                            empresa.DescEmpresa = DBNull.Value.Equals(dr["descEmpresa"]) ? "" : Convert.ToString(dr["descEmpresa"]);
                            empresa.IdEmpresaPadre = DBNull.Value.Equals(dr["idEmpresaPadre"]) ? 0 : Convert.ToInt32(dr["idEmpresaPadre"]);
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

            if (empresa != null)
            {
                jerarquia = empresa.DescEmpresa + ", " + nombreCT;

                if (empresa.idEmpresaPadre > 1)
                {
                    jerarquia = obtenerJerarquiaSuperior(jerarquia, empresa.idEmpresaPadre);
                }
            }

            return jerarquia;
        }

        private string obtenerJerarquiaSuperior(string jerarquia, int idEmpresa)
        {
            EntEmpresas empresa = null;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT emps.idEmpresa, emps.descEmpresa, emps.idEmpresaPadre FROM tb_Empresas emps
                        WHERE emps.IdEmpresa = @idEmpresa";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = idEmpresa;

                    connection.Open();
                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            empresa = new EntEmpresas();
                            empresa.IdEmpresa = DBNull.Value.Equals(dr["idEmpresa"]) ? 0 : Convert.ToInt32(dr["idEmpresa"]);
                            empresa.DescEmpresa = DBNull.Value.Equals(dr["descEmpresa"]) ? "" : Convert.ToString(dr["descEmpresa"]);
                            empresa.IdEmpresaPadre = DBNull.Value.Equals(dr["idEmpresaPadre"]) ? 0 : Convert.ToInt32(dr["idEmpresaPadre"]);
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

            if (empresa != null)
            {
                jerarquia = empresa.DescEmpresa + ", " + jerarquia;

                if (empresa.idEmpresaPadre > 1)
                {
                    obtenerJerarquiaSuperior(jerarquia, empresa.IdEmpresaPadre);
                }
            }

            return jerarquia;
        }

        public List<EntCentroDeTrabajo> obtenerCentrosDeTrabajoPorEmpresa(int idEmpresa)
        {

            List<EntCentroDeTrabajo> listaCentrosDeTrabajo = new List<EntCentroDeTrabajo>();
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand comQuery = new SqlCommand(QUERY_CENTROS_POR_EMPRESA, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = idEmpresa;

                    connection.Open();
                    SqlDataReader dr = comQuery.ExecuteReader();


                    EntCentroDeTrabajo entCentroDeTrabajo = null;

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            entCentroDeTrabajo = new EntCentroDeTrabajo();
                            entCentroDeTrabajo.idCentroDeTrabajo = DBNull.Value.Equals(dr["idCentroDeTrabajo"]) ? 0 : Convert.ToInt32(dr["idCentroDeTrabajo"]);
                            entCentroDeTrabajo.nombre = DBNull.Value.Equals(dr["nombre"]) ? "" : Convert.ToString(dr["nombre"]);
                            listaCentrosDeTrabajo.Add(entCentroDeTrabajo);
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
            return listaCentrosDeTrabajo;
        }

        public int obtenerCentroDeTrabajoOrigen(int idEmpleado) {

            int idCentroDeTrabjo = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append("SELECT distinct empC.idCentroDeTrabajo FROM tb_EmpleadoCentroDeTrabajo empC WHERE idEmpleado ="+
                        idEmpleado+" AND empC.idGrupo = 42 AND empC.clave = '1'");
                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    idCentroDeTrabjo = Convert.ToInt32(com.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return idCentroDeTrabjo;
        }


        public int eliminaCentrosDeTrabajoAsignados(int idCentroDeTrabajo, int idEmpleado) {

            int filasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("DELETE FROM tb_EmpleadoCentroDeTrabajo where idCentroDeTrabajo =" +idCentroDeTrabajo
                        +" AND idEmpleado ="+idEmpleado);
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

        /// <summary>
        /// Recupera apartir del idEmpresa las empresas inferiores.
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <returns></returns>
        public List<EntEmpresas> obtenerEmpresas(int idEmpresa)
        {
            List<EntEmpresas> empresas = new List<EntEmpresas>();
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT empresas.idEmpresa, empresas.descEmpresa, empresas.idEmpresaPadre 
                        FROM tb_Empresas empresas 
						WHERE empresas.IdEmpresaPadre = @idEmpresa 
						AND empresas.Estatus = 1 
						ORDER BY empresas.IdEmpresa ASC";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    comQuery.Parameters["@idEmpresa"].Value = idEmpresa;

                    connection.Open();
                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntEmpresas empresa = new EntEmpresas();
                            empresa.IdEmpresa = DBNull.Value.Equals(dr["idEmpresa"]) ? 0 : Convert.ToInt32(dr["idEmpresa"]);
                            empresa.DescEmpresa = DBNull.Value.Equals(dr["descEmpresa"]) ? "" : Convert.ToString(dr["descEmpresa"]);
                            empresa.IdEmpresaPadre = DBNull.Value.Equals(dr["idEmpresaPadre"]) ? 0 : Convert.ToInt32(dr["idEmpresaPadre"]);

                            empresas.Add(empresa);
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

            return empresas;
        }
    }
}