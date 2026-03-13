using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using com.inssoftmx.Entity;

namespace com.inssoftmx.Data
{
    public class DatPonderacionEmpleado
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public int PonderacionEmpleado(int IdEmpleado, decimal Glucosa, decimal Trigliceridos, decimal Colesterol, decimal IMC,decimal Peso, decimal Talla)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_SegmentacionInsertValores", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@IdEmpleado", IdEmpleado);
                    com.Parameters.AddWithValue("@Glucosa", Glucosa);
                    com.Parameters.AddWithValue("@Trigliceridos", Trigliceridos);
                    com.Parameters.AddWithValue("@Colesterol", Colesterol);
                    com.Parameters.AddWithValue("@IMC", IMC);
                    com.Parameters.AddWithValue("@Peso", Peso);
                    com.Parameters.AddWithValue("@Talla", Talla);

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

        public bool VerificarRegistroPonderacion(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT TOP 1 CASE " +
                                "WHEN(SELECT IdIndicadorValor FROM dbo.tb_IndicadoresValorPonderacion " +
                                "where IdEmpleado = " + IdEmpleado + " " +
                                "AND IdCatIndicador = 4 " +
                                "AND Estatus = 1 " +
                                "AND Fecha = CAST(GETDATE() as date)) IS NOT NULL THEN 1 " +
                                "ELSE 0 END " +
                                "FROM dbo.tb_IndicadoresValorPonderacion");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    bool existe = false;
                    connection.Open();
                    existe = Convert.ToBoolean(com.ExecuteScalar());

                    return existe;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        
        public  EntPreLlenado ObtenerPreLlenadoInformacion(int IdEmpleado)
        {
            EntPreLlenado entLlenado = new EntPreLlenado();
            DataTable table = ObtenerPreLlenado(IdEmpleado);
            if (table.Rows.Count != 0)
            {
                entLlenado.idEmpleado = IdEmpleado;
                entLlenado.fecha = table.Rows[0]["Fecha"].ToString();
                //llena entidad
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    switch (table.Rows[i]["IdCatIndicador"].ToString())
                    {
                        case "1":
                            entLlenado.Glucosa = table.Rows[i]["ValorIndicador"].ToString().Split('.')[0];
                            break;
                        case "2":
                            entLlenado.Trigliceridos = table.Rows[i]["ValorIndicador"].ToString();
                            break;
                        case "3":
                            entLlenado.Colesterol = table.Rows[i]["ValorIndicador"].ToString().Split('.')[0];
                            break;
                        case "4":
                            entLlenado.IMC = table.Rows[i]["ValorIndicador"].ToString();
                            break;
                        case "5":
                            entLlenado.Peso = table.Rows[i]["ValorIndicador"].ToString();
                            break;
                        case "6":
                            entLlenado.Talla = table.Rows[i]["ValorIndicador"].ToString();
                            break;
                    }
                }
            }

            return entLlenado;

            }

        public DataTable ObtenerPreLlenado(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"SELECT indicador.IdCatIndicador,catIndicador.DescCatIndicador,indicador.ValorIndicador,indicador.Fecha FROM dbo.tb_IndicadoresValorPonderacion indicador 
                                   INNER JOIN tb_CatIndicadoresPonderacion  catIndicador ON catIndicador.IdCatIndicador = indicador.IdCatIndicador  WHERE indicador.idEmpleado = "+IdEmpleado+" AND Estatus = 1");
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

        public int ActualizarPonderacionHistoriaClinica(int IdEmpleado, decimal IMC, decimal Peso, decimal Talla)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_SegmentacionInsertValoresHistoriaClinica", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@IdEmpleado", IdEmpleado);
                    com.Parameters.AddWithValue("@IMC", IMC);
                    com.Parameters.AddWithValue("@Peso", Peso);
                    com.Parameters.AddWithValue("@Talla", Talla);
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
    }
}
