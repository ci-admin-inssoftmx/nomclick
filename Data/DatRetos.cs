using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatRetos 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public int AgregarReto(EntRetos Reto)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_TbInsertRetos", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@NombreReto", Reto.NombreReto);
                    com.Parameters.AddWithValue("@FechaInicio", Reto.FechaInicio);
                    com.Parameters.AddWithValue("@FechaFin", Reto.FechaFin);
                    com.Parameters.AddWithValue("@IdCategoria", Reto.Categoria.IdCategoria);
                    com.Parameters.AddWithValue("@IdSubCategoria", Reto.IdSubCategoria);
                    com.Parameters.AddWithValue("@Premio", Reto.Premio);
                    com.Parameters.AddWithValue("@DescPremio", Reto.DescPremio);
                    com.Parameters.AddWithValue("@ValorReto", Reto.ValorReto);
                    com.Parameters.AddWithValue("@IdTipoReto", Reto.IdTipoReto);
                    com.Parameters.AddWithValue("@IdEmpleado", Reto.Empleado.IdEmpleado);
                    com.Parameters.AddWithValue("@IdTipoUsuario", Reto.IdTipoUsuario);
                    com.Parameters.AddWithValue("@IdEstatus", Reto.IdEstatus);
                    com.Parameters.AddWithValue("@IdEmpresa", Reto.IdEmpresa);
                    int IdReto = 0;
                    connection.Open();
                    IdReto = Convert.ToInt32(com.ExecuteScalar());

                    return IdReto;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public int DeleteReto(int IdReto)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string Query = "UPDATE dbo.tb_Retos " +
                                "SET IdEstatus = 0 " +
                                "WHERE IdReto = " + IdReto;
                    SqlCommand com = new SqlCommand(Query, connection);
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
        
        public int ModificarReto(EntRetos Reto)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string Query = "UPDATE dbo.tb_Retos " +
                                "SET NombreReto = '" + Reto.NombreReto + "', " +
                                "Premio = '" + Reto.Premio + "', " +
                                "DescPremio = '" + Reto.DescPremio + "' " +
                                "WHERE IdReto = " + Reto.IdReto;
                    SqlCommand com = new SqlCommand(Query, connection);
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
        public int ModificarRetoEstaus(EntRetos Reto, int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_TbUpdateRetosEstatus", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@IdReto", Reto.IdReto);
                    com.Parameters.AddWithValue("@NombreReto", Reto.NombreReto);
                    com.Parameters.AddWithValue("@FechaInicio", Reto.FechaInicio);
                    com.Parameters.AddWithValue("@FechaFin", Reto.FechaFin);
                    com.Parameters.AddWithValue("@IdCategoria", Reto.Categoria.IdCategoria);
                    com.Parameters.AddWithValue("@Premio", Reto.Premio);
                    com.Parameters.AddWithValue("@DescPremio", Reto.DescPremio);
                    com.Parameters.AddWithValue("@IdTipoReto", Reto.IdTipoReto);
                    com.Parameters.AddWithValue("@IdEstatus", Reto.IdEstatus);
                    com.Parameters.AddWithValue("@IdEmpresa", IdEmpresa);
                    int LineasAfectadas = 0;
                    connection.Open();
                    LineasAfectadas = Convert.ToInt32(com.ExecuteScalar());

                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public DataTable ObtenerRetos(string Estatus,int IdEmpresa)
        {
            StringBuilder Query = new StringBuilder();
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    DataTable dt = new DataTable();
                    Query.Append(@"select Retos.IdReto,Retos.NombreReto,Retos.FechaInicio, Retos.FechaFin, Retos.Premio, Retos.ValorReto ,
                              CatEstatus.DescEstatus
		                       from tb_Retos as Retos
		                       inner join tb_CatEstatusRetos as CatEstatus 
                                       on CatEstatus.IdEstatus = Retos.IdEstatus 
		                       where Retos.IdEstatus in (" + Estatus + @")
                               and IdEmpresa = " + IdEmpresa + @"
		                       order by CatEstatus.Secuencia asc, Retos.FechaInicio asc, Retos.IdReto asc");
                    SqlDataAdapter da = new SqlDataAdapter(Query.ToString(), connection);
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
        public DataTable ObtenerParticipantesReto(int IdReto)
        {
            StringBuilder Query = new StringBuilder();
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    DataTable dt = new DataTable();
                    Query.Append(@"SELECT Empleado.IdEmpleado, dbo.decryptValue(Empleado.ApellidoPaterno) + ' ' + dbo.decryptValue(Empleado.ApellidoMaterno) + ' ' + dbo.decryptValue(Empleado.Nombres) AS Nombre, 
                                TipoReto.Descripcion AS TipoReto, Empleado.NoColaborador
                                FROM dbo.tb_EmpleadoReto as EmpleadoReto
                                INNER JOIN dbo.tb_Retos as Reto
                                ON Reto.IdReto = EmpleadoReto.IdReto
                                INNER JOIN dbo.tb_TipoReto as TipoReto
                                ON TipoReto.IdTipoReto = Reto.IdTipoReto
                                INNER JOIN dbo.tb_Empleados Empleado
                                ON EmpleadoReto.IdEmpleado = Empleado.IdEmpleado
                                WHERE EmpleadoReto.IdReto = " + IdReto + @"
                                ORDER BY dbo.decryptValue(Empleado.ApellidoPaterno) + ' ' + dbo.decryptValue(Empleado.ApellidoMaterno) + ' ' + dbo.decryptValue(Empleado.Nombres)");
                    SqlDataAdapter da = new SqlDataAdapter(Query.ToString(), connection);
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
        public List<EntEmpleadoReto> ObtenerParticipantesRetoLista(int IdReto)
        {
            try {
                DataTable dt = ObtenerParticipantesReto(IdReto);
                List<EntEmpleadoReto> LstEmpleadoReto = new List<EntEmpleadoReto>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntEmpleadoReto EntEmpRet = new EntEmpleadoReto();
                    EntEmpRet.Empleado = new EntEmpleado();
                    EntEmpRet.Empleado.NoColaborador = dr["NoColaborador"].ToString();
                    EntEmpRet.Nombre = dr["Nombre"].ToString();
                    LstEmpleadoReto.Add(EntEmpRet);
                }

                return LstEmpleadoReto;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public List<EntRetos> GetListReto(string Estatus , int IdEmpresa)
        {
            try {
                DataTable table = ObtenerRetos(Estatus, IdEmpresa);
                List<EntRetos> lst = new List<EntRetos>();
                foreach (DataRow dr in table.Rows)
                {
                    EntRetos EntTR = new EntRetos();
                    EntTR.IdReto = Convert.ToInt32(dr["IdReto"]);
                    EntTR.NombreReto = Convert.ToString(dr["NombreReto"]);
                    EntTR.FechaInicio = Convert.ToDateTime(dr["FechaInicio"]).ToString("dd/MM/yyyy");
                    EntTR.FechaFin = Convert.ToDateTime(dr["FechaFin"]).ToString("dd/MM/yyyy");
                    EntTR.Premio = Convert.ToString(dr["Premio"]);
                    EntTR.ValorReto = Convert.ToString(dr["ValorReto"]);
                    EntTR.DescEstatus = Convert.ToString(dr["DescEstatus"]);
                    lst.Add(EntTR);

                }

                return lst;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public DataTable ObtenerRetoPorId(int IdReto)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_TbSelectRetoPorId", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@IdReto", IdReto);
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
        public EntRetos ObtenerEntRetoPorId(int IdReto)
        {
            try {
                DataTable dt = ObtenerRetoPorId(IdReto);
                EntRetos Reto = new EntRetos();
                foreach (DataRow dr in dt.Rows)
                {
                    Reto.IdReto = Convert.ToInt32(dr["IdReto"]);
                    Reto.NombreReto = dr["NombreReto"].ToString();
                    Reto.FechaInicio = Convert.ToDateTime(dr["FechaInicio"]).ToString("dd/MM/yyyy");
                    Reto.FechaFin = Convert.ToDateTime(dr["FechaFin"]).ToString("dd/MM/yyyy");
                    Reto.Categoria = new EntCatCategoria();
                    Reto.Categoria.IdCategoria = Convert.ToInt32(dr["IdCategoria"]);
                    Reto.Categoria.DescCategoria = dr["DescCategoria"].ToString();
                    Reto.IdSubCategoria = dr["IdSubCategoria"].ToString();
                    Reto.DescSubCategoria = dr["SubCategoria"].ToString();
                    Reto.Premio = dr["Premio"].ToString();
                    Reto.DescPremio = dr["DescPremio"].ToString();
                    Reto.ValorReto = dr["ValorReto"].ToString();
                    Reto.TipoReto = new EntTipoReto();
                    Reto.IdTipoReto = Convert.ToInt32(dr["IdTipoReto"]);
                    Reto.TipoReto.Descripcion = dr["TipoReto"].ToString();
                    Reto.Retador = (dr["Retador"]).ToString();
                    Reto.DescTipoUsuario = dr["TipoUsuario"].ToString();
                    Reto.DescEstatus = dr["DescEstatus"].ToString();
                }

                return Reto;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}