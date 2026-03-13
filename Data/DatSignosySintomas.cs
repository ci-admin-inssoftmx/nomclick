using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatSignosySintomas 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public DataTable ObtenerSignosSintomas()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                StringBuilder Query = new StringBuilder();
                Query.Append("select IdCatAparatosSistemas,DescCatAparatosSistemas from tb_CatAparatosSistemas");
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
        public List<EntCatSignosySintomas> CatSignos()
        {
            try {
                DataTable dt = new DataTable();
            dt = ObtenerSignosSintomas();
            List<EntCatSignosySintomas> listadeSignos = new List<EntCatSignosySintomas>();
            foreach (DataRow dr in dt.Rows)
            {
                EntCatSignosySintomas signos = new EntCatSignosySintomas();
                signos.idCatAparatosSistemas = Convert.ToInt32(dr["idCatAparatosSistemas"]);
                signos.DescCatAparatosSistemas = (dr["DescCatAparatosSistemas"].ToString());
                listadeSignos.Add(signos);
            }
            return listadeSignos;
        }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int InsertSintomas(List<EntAparatosSintomas> Sintomas)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserLaborales = 0;
                foreach (EntAparatosSintomas ApaSin in Sintomas)
                {
                    StringBuilder Query = new StringBuilder();
                        Query.Append("insert into tb_AparatosSistemas (idCatAparatoSistema,SignoSintoma,TiempoEvolucion,Observaciones,IdEmpleado,Fecha) " +
                                     "values(" + ApaSin.CatAparatoSistema.idCatAparatosSistemas + ",'" + ApaSin.SignoSintoma + "','" + ApaSin.TiempoEvolucion + "','" + ApaSin.Observaciones + "'," + ApaSin.IdEmpleado + ",'" + ApaSin.Fecha.Date.ToShortDateString() + "')");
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

        public DataTable DatosSintomasModf(int IdEmpleado,string Fecha)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select CatAparatos.IdCatAparatosSistemas,CatAparatos.DescCatAparatosSistemas,Aparatos.SignoSintoma,Aparatos.TiempoEvolucion,Aparatos.Observaciones from tb_AparatosSistemas  as Aparatos " +
                                "inner join tb_CatAparatosSistemas as CatAparatos on Aparatos.IdCatAparatoSistema = CatAparatos.IdCatAparatosSistemas " +
                             " where Aparatos.IdEmpleado = " + IdEmpleado + " and Aparatos.Fecha='" + Fecha + "'");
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
        public List<EntAparatosSintomas> lstSignos(int IdEmpleado, string Fecha)
        {
            try {
                DataTable dt = new DataTable();
                dt = DatosSintomasModf(IdEmpleado, Fecha);
                List<EntAparatosSintomas> listadeSignos = new List<EntAparatosSintomas>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntAparatosSintomas signos = new EntAparatosSintomas();
                    signos.CatAparatoSistema = new EntCatSignosySintomas();
                    signos.CatAparatoSistema.idCatAparatosSistemas = Convert.ToInt32(dr["idCatAparatosSistemas"]);
                    signos.SignoSintoma = (dr["SignoSintoma"].ToString());
                    signos.TiempoEvolucion = (dr["TiempoEvolucion"].ToString());
                    signos.Observaciones = (dr["Observaciones"].ToString());
                    listadeSignos.Add(signos);
                }
            return listadeSignos;
        }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int UpdateSintomas(List<EntAparatosSintomas> Sintomas)
        {       
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserLaborales = 0;
                foreach (EntAparatosSintomas ApaSin in Sintomas)
                {
                    StringBuilder Query = new StringBuilder();
                        Query.Append("update tb_AparatosSistemas set SignoSintoma='" + ApaSin.SignoSintoma + "',TiempoEvolucion='" + ApaSin.TiempoEvolucion + "'," +
                       " Observaciones='" + ApaSin.Observaciones + "' " +
                       " where IdEmpleado=" + ApaSin.IdEmpleado + " and Fecha='" + ApaSin.Fecha.ToShortDateString() + "' and idCatAparatoSistema=" + ApaSin.CatAparatoSistema.idCatAparatosSistemas + "");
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
