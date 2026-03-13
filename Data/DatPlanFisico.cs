using System;
using System.Collections.Generic;
using System.Text;
using com.inssoftmx.Entity;
using System.Data.SqlClient;
using System.Data;

namespace com.inssoftmx.Data
{
    public class DatPlanFisico 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public int AltaPlanFisico(EntPlanFisico PlanFisico, out int IdPlanFisico)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    IdPlanFisico = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"INSERT INTO tb_PlanFisico (DescPlanFisico, FechaInicio, FechaFin, IdTipoFiltroPlanFisico, IdTipoRiesgoGenero, IdTipoPlanFisico,IdEmpresa)
                    VALUES('" + PlanFisico.DescPlanFisico + "', CONVERT(date,'" + PlanFisico.FechaInicio + "'), CONVERT(date,'" + PlanFisico.FechaFin + "'),"
                        + PlanFisico.FiltroPlanFisico.IdCatTipoFiltroPlanFisico + ", " + PlanFisico.EntCatTipoRiesgo.IdCatTipoRiesgo + "," + PlanFisico.IdTipoPlanFisico + "," + PlanFisico.Empresa.IdEmpresa + "   )");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    LineasAfectadas = com.ExecuteNonQuery();

                    if (LineasAfectadas != 0)
                    {
                        IdPlanFisico = GetIdActividadDeportiva();
                    }

                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int GetIdActividadDeportiva()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select MAX(IdPlanFisico) as IdPlanFisico from tb_PlanFisico");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return Convert.ToInt32(dt.Rows[0]["IdPlanFisico"]);
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable GetTablePhysicalPlan(int IdTipoPlanFisico, int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"SELECT IdPlanFisico, DescPlanFisico, FechaInicio, FechaFin, CASE WHEN IdTipoFiltroPlanFisico = 1 THEN 'Riesgo' WHEN IdTipoFiltroPlanFisico = 2 THEN 'Genero'
                        WHEN IdTipoFiltroPlanFisico = 3 THEN 'Empleado' END AS DescTipoFiltroPlanFisico
                        FROM tb_PlanFisico where IdTipoPlanFisico = " + IdTipoPlanFisico + " and idEmpresa = " + IdEmpresa);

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
        public List<EntPlanFisico> GetListPhysicalPlan(int IdTipoPlanFisico, int IdEmpresa )
        {
            try {
                List<EntPlanFisico> ListPlanFisico = new List<EntPlanFisico>();
                DataTable dt = new DataTable();
                dt = GetTablePhysicalPlan(IdTipoPlanFisico, IdEmpresa);

                foreach (DataRow dr in dt.Rows)
                {
                    EntPlanFisico PlanFisico = new EntPlanFisico();
                    PlanFisico.FiltroPlanFisico = new EntCatTipoFiltroPlanFisico();
                    PlanFisico.IdPlanFisico = Convert.ToInt32(dr["IdPlanFisico"]);
                    PlanFisico.DescPlanFisico = dr["DescPlanFisico"].ToString();
                    PlanFisico.FechaInicio = dr["FechaInicio"].ToString();
                    PlanFisico.FechaFin = dr["FechaFin"].ToString();
                    PlanFisico.FiltroPlanFisico.DescTipoFiltroPlanFisico = dr["DescTipoFiltroPlanFisico"].ToString();

                    ListPlanFisico.Add(PlanFisico);
                }

                return ListPlanFisico;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable GetPlanFisicoPorIdDat(int IdPlanFisico)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"SELECT IdPlanFisico, DescPlanFisico, FechaInicio, FechaFin, IdTipoFiltroPlanFisico, TipFil.DescTipoFiltroPlanFisico, idTipoRiesgoGenero
                                FROM tb_PlanFisico PlnFi INNER JOIN tb_CatTipoFiltroPlanFisico TipFil ON
                                PlnFi.IdTipoFiltroPlanFisico  = TipFil.IdCatTipoFiltroPlanFisico  
                                 WHERE IdPlanFisico =" + IdPlanFisico);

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

        public EntPlanFisico GetPlanFisicoPorId(int IdPlanFisico)
        {
            try {
                DataTable dt = new DataTable();
                dt = GetPlanFisicoPorIdDat(IdPlanFisico);
                EntPlanFisico Plan = new EntPlanFisico();

                Plan.FiltroPlanFisico = new EntCatTipoFiltroPlanFisico();
                Plan.IdPlanFisico = Convert.ToInt32(dt.Rows[0]["IdPlanFisico"]);
                Plan.DescPlanFisico = dt.Rows[0]["DescPlanFisico"].ToString();
                Plan.FechaInicio = dt.Rows[0]["FechaInicio"].ToString();
                Plan.FechaFin = dt.Rows[0]["FechaFin"].ToString();
                Plan.FiltroPlanFisico.IdCatTipoFiltroPlanFisico = Convert.ToInt32(dt.Rows[0]["IdTipoFiltroPlanFisico"]);
                Plan.FiltroPlanFisico.DescTipoFiltroPlanFisico = dt.Rows[0]["DescTipoFiltroPlanFisico"].ToString();
                Plan.EntCatTipoRiesgo.IdCatTipoRiesgo = Convert.ToInt32(dt.Rows[0]["IdTipoRiesgoGenero"]);

                return Plan;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int DeletePhysicalPlan(int IdPlanFisico)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"DELETE tb_PlanFisico WHERE IdPlanFisico =" + IdPlanFisico);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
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


        public int DeleteActivitiesPerPlan(int IdPlanFisico)
        {
           try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"DELETE tb_ActividadesFisicasPorPlan WHERE IdPlanFisico =" + IdPlanFisico);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    LineasAfectadas = com.ExecuteNonQuery();
                    LineasAfectadas = DeleteActivitiesPerPlanDet(IdPlanFisico);
                    LineasAfectadas = DeletePlan(IdPlanFisico);

                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int DeleteActivitiesPerPlanDet(int IdPlanFisico)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"delete tb_PlanFiscoDet WHERE IdPlanFisico =" + IdPlanFisico);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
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

        public int DeletePlan(int IdPlanFisico)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"delete tb_PlanFisico WHERE IdPlanFisico =" + IdPlanFisico);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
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

        public int UpdatePlanFisico(EntPlanFisico PlanFisico)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"update tb_PlanFisico set DescPlanFisico = '" + PlanFisico.DescPlanFisico + "', FechaInicio ='" + PlanFisico.FechaInicio + "',FechaFin ='" + PlanFisico.FechaFin + "'," +
                    "IdTipoFiltroPlanFisico =" + PlanFisico.FiltroPlanFisico.IdCatTipoFiltroPlanFisico + ", IdTipoRiesgoGenero = " + PlanFisico.EntCatTipoRiesgo.IdCatTipoRiesgo + "where IdPlanFisico =" + PlanFisico.IdPlanFisico);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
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

        public int UpdatePlanFisicoPorGenero(EntPlanFisico PlanFisico)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"update tb_PlanFisico set DescPlanFisico = '" + PlanFisico.DescPlanFisico + "', FechaInicio ='" + PlanFisico.FechaInicio + "',FechaFin ='" + PlanFisico.FechaFin + "'," +
                    "IdTipoFiltroPlanFisico =" + PlanFisico.FiltroPlanFisico.IdCatTipoFiltroPlanFisico + ", IdTipoRiesgoGenero = " + PlanFisico.EntCatTipoRiesgo.IdCatTipoRiesgo + "where IdPlanFisico =" + PlanFisico.IdPlanFisico);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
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
    }
}