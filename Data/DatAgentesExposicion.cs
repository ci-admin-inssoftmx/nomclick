using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatAgentesExposicion 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public DataTable TablaAgenteExposicionDet(int Agentes)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                StringBuilder Query = new StringBuilder();
                Query.Append("select IdCatAgenteDet,DescCatAgenteDet,IdCatAgente from tb_CatAgentesExposicionDet where IdCatAgente=" + Agentes + "");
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

        private DataTable GetAgentesExposicionPorAgente(int IdEmpleado, int IdCatAgente, string Fecha)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                StringBuilder Query = new StringBuilder();
                Query.Append(@"select CatExpDet.IdCatAgenteDet , DescCatAgenteDet, ExposicionAgente,TiempoExposicionAgente,UsoEpp,VigilanciaMedica,Fecha from tb_CatAgentesExposicion CatExp 
                             inner join tb_CatAgentesExposicionDet CatExpDet on CatExp.IdCatAgente = CatExpDet.IdCatAgente
                             inner join tb_AgentesExposicion ageExp on ageExp.IdCatAgenteDet = CatExpDet.IdCatAgenteDet where IdEmpleado = " + IdEmpleado + " and CatExp.IdCatAgente = " + IdCatAgente
                             + "and ageExp.Fecha = '" + Fecha + "'");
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

        public List<EntAgentesExposicion> LstAgentesExposicionPorAgente(int IdEmpleado, int IdCatAgente, string Fecha)
        {

            List<EntAgentesExposicion> AgentesExposicion = new List<EntAgentesExposicion>();
            DataTable dt = new DataTable();
            dt = GetAgentesExposicionPorAgente(IdEmpleado, IdCatAgente, Fecha);

            foreach (DataRow dr in dt.Rows)
            {
                EntAgentesExposicion Agente = new EntAgentesExposicion();

                Agente.IdAgente = Convert.ToInt32(dr["IdCatAgenteDet"]);
                Agente.CatAgenteDetalle = new EntCatAgentesExposicionDet();
                Agente.CatAgenteDetalle.DesCatAgenteDet = dr["DescCatAgenteDet"].ToString();
                Agente.ExposicionAgente = Convert.ToBoolean(dr["ExposicionAgente"]);
                Agente.TiempoExposicionAgente = dr["TiempoExposicionAgente"].ToString();
                Agente.UsoEpp = Convert.ToBoolean(dr["UsoEpp"]);
                Agente.VigilanciaMedica = Convert.ToBoolean(dr["VigilanciaMedica"]);
                Agente.Fecha = Convert.ToDateTime(dr["Fecha"]);

                AgentesExposicion.Add(Agente);
            }

            return AgentesExposicion;
        }
        public DataTable TablaAgenteExposicion()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                StringBuilder Query = new StringBuilder();
                Query.Append("select IdCatAgente,DesCatAgente from tb_CatAgentesExposicion");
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
        public List<EntCatAgentesExposicion> LLenarTablaAgentesCat()
        {
            DataTable dt = new DataTable();
            dt = TablaAgenteExposicion();
            List<EntCatAgentesExposicion> AgentesList = new List<EntCatAgentesExposicion>();
            foreach (DataRow dr in dt.Rows)
            {
                EntCatAgentesExposicion Agentes = new EntCatAgentesExposicion();

                Agentes.IdCatAgente = Convert.ToInt32(dr["IdCatAgente"]);
                Agentes.DesCatAgente = (dr["DesCatAgente"].ToString());

                AgentesList.Add(Agentes);
            }
            return AgentesList;
        }
        public List<EntCatAgentesExposicionDet> LLenarTablaAgentes(int agentes)
        {
            DataTable dt = new DataTable();
            dt = TablaAgenteExposicionDet(agentes);
            List<EntCatAgentesExposicionDet> AgentesList = new List<EntCatAgentesExposicionDet>();
            foreach (DataRow dr in dt.Rows)
            {
                EntCatAgentesExposicionDet Agentes = new EntCatAgentesExposicionDet();

                Agentes.IdCatAgenteDet = Convert.ToInt32(dr["IdCatAgenteDet"]);
                Agentes.DesCatAgenteDet = (dr["DescCatAgenteDet"].ToString());
                Agentes.CatAgente = new EntCatAgentesExposicion();
                Agentes.CatAgente.IdCatAgente = Convert.ToInt32(dr["IdCatAgente"]);

                AgentesList.Add(Agentes);
            }
            return AgentesList;
        }
        public List<EntCatAgentesExposicionDet> LlenarTablaAgentesTrabajo()
        {
            DataTable dt = new DataTable();
            dt = TablaAgenteExposicionDet();
            List<EntCatAgentesExposicionDet> AgentesList = new List<EntCatAgentesExposicionDet>();
            foreach (DataRow dr in dt.Rows)
            {
                EntCatAgentesExposicionDet Agentes = new EntCatAgentesExposicionDet();
                Agentes.IdCatAgenteDet = Convert.ToInt32(dr["IdCatAgenteDet"]);
                Agentes.DesCatAgenteDet = (dr["DescCatAgenteDet"].ToString());
                Agentes.CatAgente = new EntCatAgentesExposicion();
                Agentes.CatAgente.IdCatAgente = Convert.ToInt32(dr["IdCatAgente"]);
                AgentesList.Add(Agentes);
            }
            return AgentesList;
        }
        public DataTable TablaAgenteExposicionDet()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                StringBuilder Query = new StringBuilder();
                Query.Append("select IdCatAgenteDet,DescCatAgenteDet,IdCatAgente from tb_CatAgentesExposicionDet");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message);
            }
        }


        public DataTable SelectExposicion(int idHistoria)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                StringBuilder Query = new StringBuilder();
                Query.Append("select agente.ExposicionAgente,agente.TiempoExposicionAgente,agente.UsoEpp,agente.VigilanciaMedica,agente.IdCatAgenteDet " +
                             "from tb_AgentesExposicion as agente " +
                             "Inner join tb_CatAgentesExposicionDet as catagente on agente.IdCatAgenteDet = catagente.IdCatAgenteDet " +
                                 "where agente.IdHistoriaClinica = " + idHistoria + " ");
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

        public List<EntAgentesExposicion> lstExposicion(int idHistoria)
        {
            DataTable dt = new DataTable();
            dt = SelectExposicion(idHistoria);
            List<EntAgentesExposicion> lstAgentes = new List<EntAgentesExposicion>();
            foreach (DataRow dr in dt.Rows)
            {
                EntAgentesExposicion Expo = new EntAgentesExposicion();
                Expo.ExposicionAgente = Convert.ToBoolean(dr["ExposicionAgente"]);
                Expo.TiempoExposicionAgente = dr["TiempoExposicionAgente"].ToString();
                Expo.UsoEpp = Convert.ToBoolean(dr["UsoEpp"]);
                Expo.VigilanciaMedica = Convert.ToBoolean(dr["VigilanciaMedica"]);
                Expo.CatAgenteDetalle = new EntCatAgentesExposicionDet();
                Expo.CatAgenteDetalle.IdCatAgenteDet = Convert.ToInt32(dr["IdCatAgenteDet"]);
                lstAgentes.Add(Expo);
            }
            return lstAgentes;
        }
        public int InsertarAntecedentesExpo(List<EntAgentesExposicion> InserAntecedentes)
        {
            {
                try
                {
                    var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        int InserLaborales = 0;
                    foreach (EntAgentesExposicion AntExpo in InserAntecedentes)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("insert into tb_AgentesExposicion (IdCatAgenteDet,ExposicionAgente,TiempoExposicionAgente,UsoEpp,VigilanciaMedica,IdEmpleado,Fecha,IdHistoriaClinica) " +
                                     "values(" + AntExpo.CatAgenteDetalle.IdCatAgenteDet + "," + Convert.ToInt32(AntExpo.ExposicionAgente) + ", " +
                                       "'" + AntExpo.TiempoExposicionAgente + "'," + Convert.ToInt32(AntExpo.UsoEpp) + "," + Convert.ToInt32(AntExpo.VigilanciaMedica) + ", " +
                                            " " + AntExpo.IdEmpleado + ",'" + AntExpo.Fecha.Date.ToShortDateString() + "', " + AntExpo.IdHistoriaClinica + ")");
                            SqlCommand com = new SqlCommand(Query.ToString(), connection);
                            connection.Open();
                        InserLaborales = com.ExecuteNonQuery();
                            connection.Close();
                        }

                        return InserLaborales;
                    }
                }
                catch (Exception ex)
                {
                    log.Error(this, ex);
                    throw new ApplicationException(ex.Message);
                }
            }
        }
        public int udpateAntecedentesExpo(List<EntAgentesExposicion> InserAntecedentes)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserLaborales = 0;
                foreach (EntAgentesExposicion AntExpo in InserAntecedentes)
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("update tb_AgentesExposicion set ExposicionAgente=" + Convert.ToInt32(AntExpo.ExposicionAgente) + ",TiempoExposicionAgente='" + AntExpo.TiempoExposicionAgente + "'," +
                                "UsoEpp=" + Convert.ToInt32(AntExpo.UsoEpp) + ",VigilanciaMedica=" + Convert.ToInt32(AntExpo.VigilanciaMedica) + ",Fecha='" + AntExpo.Fecha.Date.ToShortDateString() + "' " +
                                       "Where IdHistoriaClinica=" + AntExpo.IdHistoriaClinica + " and  IdCatAgenteDet=" + AntExpo.CatAgenteDetalle.IdCatAgenteDet + "");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                    InserLaborales = com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return InserLaborales;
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
