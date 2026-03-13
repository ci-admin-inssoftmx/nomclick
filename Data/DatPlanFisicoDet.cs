using System;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatPlanFisicoDet 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public int AltaPlanFisicoDetGenero(int TipoGenero, int IdPlanFisico)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"INSERT INTO tb_PlanFiscoDet (IdEmpleado,IdPlanFisico)
                        SELECT Emp.IdEmpleado," + IdPlanFisico + " AS IdPlanFisico FROM tb_Empleados Emp " +
                        "WHERE Emp.IdGenero = " + TipoGenero);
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


        public int AltaPlanFiscoDetColaborador(int IdEmpleado, int IdPlanFisico)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"INSERT INTO tb_PlanFiscoDet (IdEmpleado, IdPlanFisico) values(" + IdEmpleado + "," + IdPlanFisico + ") ");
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


        public int DeletePlanFisicoDet(int IdPlanFisico)
        {
           try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"DELETE tb_PlanFiscoDet  WHERE IdPlanFisico =" + IdPlanFisico);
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


        public int GetIdEmpleado(int IdPlanFisico)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int IdEmpleado = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"SELECT IdEmpleado FROM tb_PlanFiscoDet WHERE IdPlanFisico =" + IdPlanFisico);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    IdEmpleado = Convert.ToInt32(com.ExecuteScalar());

                    return IdEmpleado;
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