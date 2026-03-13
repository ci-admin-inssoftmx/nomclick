using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatCatAntecedentesPersonalesPatologicos 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public DataTable ObtenerTablaHitoriaPersonalMenor6()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdCatAntecedentesPersonalesPatologicos, DescCatAntecedentesPersonalesPatologicos from tb_CatAntecedentesPersonalesPatologicos where IdCatAntecedentesPersonalesPatologicos in (1,2,3,4,5,6,1001) ORDER BY IdCatAntecedentesPersonalesPatologicos asc ");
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

        public DataTable ObtenerTablaHitoriaPersonalMayor7()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdCatAntecedentesPersonalesPatologicos, DescCatAntecedentesPersonalesPatologicos from tb_CatAntecedentesPersonalesPatologicos where IdCatAntecedentesPersonalesPatologicos in(7,8,9,10,11,12)");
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

        public List<EntCatAntecedentesPersonalesPatologicos> ListaTablaHistoriaPersonalmenor6()
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerTablaHitoriaPersonalMenor6();
                List<EntCatAntecedentesPersonalesPatologicos> ListaTabla = new List<EntCatAntecedentesPersonalesPatologicos>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatAntecedentesPersonalesPatologicos Lista = new EntCatAntecedentesPersonalesPatologicos();
                    Lista.IdCatAntecedentesPersonalesPatologicos = Convert.ToInt32(dr["IdCatAntecedentesPersonalesPatologicos"]);
                    Lista.DescCatAntecedentesPersonalesPatologicos = (dr["DescCatAntecedentesPersonalesPatologicos"].ToString());

                    ListaTabla.Add(Lista);
                }

                return ListaTabla;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<EntCatAntecedentesPersonalesPatologicos> ListaTablaHistoriaPersonalMayor7()
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerTablaHitoriaPersonalMayor7();
                List<EntCatAntecedentesPersonalesPatologicos> ListaTabla = new List<EntCatAntecedentesPersonalesPatologicos>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatAntecedentesPersonalesPatologicos Lista = new EntCatAntecedentesPersonalesPatologicos();
                    Lista.IdCatAntecedentesPersonalesPatologicos = Convert.ToInt32(dr["IdCatAntecedentesPersonalesPatologicos"]);
                    Lista.DescCatAntecedentesPersonalesPatologicos = (dr["DescCatAntecedentesPersonalesPatologicos"].ToString());

                    ListaTabla.Add(Lista);
                }

                return ListaTabla;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int InertarAntecedentesPerPat(List<EntAntecedentesPersonalesPatologicos> insertPer)
        {           
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InsertPat = 0;
                    foreach (EntAntecedentesPersonalesPatologicos AntFam in insertPer)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("insert into tb_AntecedentesPersonalesPatologicos (IdCatAntecedentesPersonalesPatologicos,PadecioAntecedentesPersonalesPatologicos,Comentario,IdEmpleado) " +
                                      "Values(" + AntFam.CatAntecedentesPersonalesPatologicos.IdCatAntecedentesPersonalesPatologicos + "," + Convert.ToInt32(AntFam.PadecioAntecedentesPersonalesPatologicos) + ",'" + AntFam.Comentarios + "'," + AntFam.IdEmpleado + ")");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        InsertPat = com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return InsertPat;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int EliminaAntecedentesPerPat(List<EntAntecedentesPersonalesPatologicos> insertPer)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InsertPat = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append("delete from  tb_AntecedentesPersonalesPatologicos where IdEmpleado = " + insertPer[0].IdEmpleado + "");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    InsertPat = com.ExecuteNonQuery();

                    return InsertPat;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int InertarAntecedentesPerPatMayor7(List<EntAntecedentesPersonalesPatologicos> insertPer)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    int InsertPat = 0;
                    foreach (EntAntecedentesPersonalesPatologicos AntFam in insertPer)
                    {
                        Query.Append("insert into tb_AntecedentesPersonalesPatologicos (IdCatAntecedentesPersonalesPatologicos,PadecioAntecedentesPersonalesPatologicos,Comentario,IdEmpleado) " +
                                      "Values(" + AntFam.CatAntecedentesPersonalesPatologicos.IdCatAntecedentesPersonalesPatologicos + "," + AntFam.PadecioAntecedentesPersonalesPatologicos + "," + AntFam.Comentarios + "," + AntFam.IdEmpleado + ")");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        InsertPat = com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return InsertPat;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable selectModdif(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdCatAntecedentesPersonalesPatologicos,PadecioAntecedentesPersonalesPatologicos,Comentario from tb_AntecedentesPersonalesPatologicos " +
                                 "where IdEmpleado=" + IdEmpleado + "  ORDER BY IdCatAntecedentesPersonalesPatologicos asc");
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

        public List<EntAntecedentesPersonalesPatologicos> lstAntePatolo(int IdEmpleado)
        {
            try {
                DataTable dt = new DataTable();
                dt = selectModdif(IdEmpleado);
                List<EntAntecedentesPersonalesPatologicos> lstante = new List<EntAntecedentesPersonalesPatologicos>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntAntecedentesPersonalesPatologicos entAnt = new EntAntecedentesPersonalesPatologicos();
                    entAnt.CatAntecedentesPersonalesPatologicos = new EntCatAntecedentesPersonalesPatologicos();
                    entAnt.CatAntecedentesPersonalesPatologicos.IdCatAntecedentesPersonalesPatologicos = Convert.ToInt32(dr["IdCatAntecedentesPersonalesPatologicos"]);
                    entAnt.PadecioAntecedentesPersonalesPatologicos = Convert.ToInt32(dr["PadecioAntecedentesPersonalesPatologicos"]);
                    entAnt.Comentarios = dr["Comentario"].ToString();
                    lstante.Add(entAnt);
                }

                return lstante;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int updateAntecedentesPerPat(List<EntAntecedentesPersonalesPatologicos> insertPer, int IdEmpleado )
        {            
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InsertPat = 0;
                    foreach (EntAntecedentesPersonalesPatologicos AntFam in insertPer)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("update tb_AntecedentesPersonalesPatologicos set PadecioAntecedentesPersonalesPatologicos=" + Convert.ToInt32(AntFam.PadecioAntecedentesPersonalesPatologicos) + ",Comentario='" + AntFam.Comentarios + "'  " +
                            "Where IdEmpleado=" + IdEmpleado + " and IdCatAntecedentesPersonalesPatologicos=" + AntFam.CatAntecedentesPersonalesPatologicos.IdCatAntecedentesPersonalesPatologicos + "");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        InsertPat = com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return InsertPat;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        #region AntecedentesPersonales

        public int EliminarAntecedentesPersonales(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int EliminarAntecedentes = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append("delete tb_AntecedentesPersonalesPatologicos where IdEmpleado =" + IdEmpleado + "");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    EliminarAntecedentes = com.ExecuteNonQuery();

                    return EliminarAntecedentes;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public int InertarAntecedentesPersonales(List<EntAntecedentesPersonalesPatologicos> insertPer, int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    EliminarAntecedentesPersonales(IdEmpleado);
                    int InsertPat = 0;
                    foreach (EntAntecedentesPersonalesPatologicos AntFam in insertPer)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("insert into tb_AntecedentesPersonalesPatologicos (IdCatAntecedentesPersonalesPatologicos,PadecioAntecedentesPersonalesPatologicos,Comentario,IdEmpleado) " +
                                      "Values(" + AntFam.CatAntecedentesPersonalesPatologicos.IdCatAntecedentesPersonalesPatologicos + "," + Convert.ToInt32(AntFam.PadecioAntecedentesPersonalesPatologicos) + ",'" + AntFam.Comentarios + "'," + AntFam.IdEmpleado + ")");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        InsertPat = com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return InsertPat;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        #endregion
    }
}