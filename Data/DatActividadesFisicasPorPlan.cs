using System;
using System.Collections.Generic;
using System.Text;
using com.inssoftmx.Entity;
using System.Data.SqlClient;
using System.Data;

namespace com.inssoftmx.Data
{
    public class DatActividadesFisicasPorPlan 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public int AltaActividadesFisicasPorPlan(EntActividadesFisicasPorPlan ActividadesFisicas)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"INSERT INTO tb_ActividadesFisicasPorPlan (IdActividadDeportiva, IdPlanFisico)
                    VALUES(" + ActividadesFisicas.IdActividadFisicaPorPlan + "," + ActividadesFisicas.IdPlanFisico + ")");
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
        public DataTable GetActividadesFisicasPorPlanDat(int IdPlanFisico)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"SELECT ActDep.IdActividadDeportiva, ActDep.NombreActividadDeportiva, ActDep.Fotografia FROM tb_ActividadesDeportivas ActDep 
                        INNER JOIN tb_ActividadesFisicasPorPlan ActPorPlan ON ActDep.IdActividadDeportiva 
                        = ActPorPlan.IdActividadDeportiva WHERE ActPorPlan.IdPlanFisico =" + IdPlanFisico);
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
        public List<EntActividadesDeportivas> GetActividadesFisicasPorPlan(int IdPlanFisico)
        {
            try {
                DataTable dt = new DataTable();
                dt = GetActividadesFisicasPorPlanDat(IdPlanFisico);
                List<EntActividadesDeportivas> ListActividadesPorPlan = new List<EntActividadesDeportivas>();

                foreach (DataRow dr in dt.Rows)
                {
                    EntActividadesDeportivas ActividadPorPlan = new EntActividadesDeportivas();
                    ActividadPorPlan.IdActividadDeportiva = Convert.ToInt32(dr["IdActividadDeportiva"]);
                    ActividadPorPlan.NombreActividadDeportiva = dr["NombreActividadDeportiva"].ToString();
                    ActividadPorPlan.Fotografia = (byte[])dr["Fotografia"];
                    ActividadPorPlan.FotografiaString = Convert.ToBase64String(ActividadPorPlan.Fotografia);

                    ListActividadesPorPlan.Add(ActividadPorPlan);
                }

                return ListActividadesPorPlan;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public int DeleteActividadesDeportivasPorPlan(int IdPlanFisico)
        {
            try
            {
                int LineasAfectadas = 0;
                StringBuilder Query = new StringBuilder();
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    Query.Append(@"delete tb_ActividadesFisicasPorPlan where IdPlanFisico =" + IdPlanFisico);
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