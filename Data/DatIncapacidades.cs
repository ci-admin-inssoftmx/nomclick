using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatIncapacidades 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public DataTable TblCatincapacidades()
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
            StringBuilder Query = new StringBuilder();
            Query.Append("select IdCatIncapacidad,DescCatIncapacidad from tb_CatIncapacidades");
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
        public List<EntCatIncapacidades> lstCatIncapacidades()
        {
            try {
                DataTable dt = new DataTable();
            dt = TblCatincapacidades();
            List<EntCatIncapacidades> lstCatInca = new List<EntCatIncapacidades>();
            foreach (DataRow dr in dt.Rows)
            {
                EntCatIncapacidades catIn = new EntCatIncapacidades();
                catIn.IdCatIncapacidad = Convert.ToInt32(dr["IdCatIncapacidad"]);
                catIn.DescCatIncapacidad = dr["DescCatIncapacidad"].ToString();
                lstCatInca.Add(catIn);
            }

            return lstCatInca;
        }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public int InsertIncapacidad(List<EntIncapacidades> insertIntc)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserNoPat = 0;
                foreach (EntIncapacidades CatIncapacidad in insertIntc)
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("insert into  tb_Incapacidades (IdCatIncapacidad,PadeceIncapacidad,IdEmpleado,Fecha) " +
                             "values(" + CatIncapacidad.CatIncapacidad.IdCatIncapacidad + "," + Convert.ToInt32(CatIncapacidad.PadeceIncapacidad) + "," + CatIncapacidad.IdEmpleado + ",'" + CatIncapacidad.Fecha.Date.ToShortDateString() + "')");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                    InserNoPat = com.ExecuteNonQuery();
                        connection.Close();
                }

                    return InserNoPat;
            }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public int UpdateIncapacidad(List<EntIncapacidades> insertIntc, int IdEmpleado, string Fecha)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserNoPat = 0;
                foreach (EntIncapacidades CatIncapacidad in insertIntc)
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("update  tb_Incapacidades " +
                                 "set IdCatIncapacidad=" + CatIncapacidad.CatIncapacidad.IdCatIncapacidad + ",PadeceIncapacidad=" + Convert.ToInt32(CatIncapacidad.PadeceIncapacidad) + ",Fecha='" + CatIncapacidad.Fecha.Date.ToShortDateString() + "' " +
                                 "Where IdEmpleado=" + IdEmpleado + " and Fecha='" + Fecha + "'");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                    InserNoPat = com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return InserNoPat;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public DataTable BusCarIncapacidad(int IdEmpleado, string Fecha, string IdCatIncapacidad)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
            StringBuilder Query = new StringBuilder();

            Query.Append("select IdIncapacidad,IdCatIncapacidad,PadeceIncapacidad,IdEmpleado from tb_Incapacidades  " +
                                      "Where IdEmpleado=" + IdEmpleado + " and Fecha='" + Fecha + "' and  IdCatIncapacidad in(" + IdCatIncapacidad + ")");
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
        public List<EntIncapacidades> lstIncapacidades(int IdEmpleado, string Feha, string IdCatIncapacidad)
        {
            try {
                DataTable dt = new DataTable();
                dt = BusCarIncapacidad(IdEmpleado, Feha, IdCatIncapacidad);
            List<EntIncapacidades> lstCatInca = new List<EntIncapacidades>();
            foreach (DataRow dr in dt.Rows)
            {
                EntIncapacidades catIn = new EntIncapacidades();
                catIn.IdIncapacidad = Convert.ToInt32(dr["IdIncapacidad"]);
                catIn.CatIncapacidad = new EntCatIncapacidades();
                catIn.CatIncapacidad.IdCatIncapacidad = Convert.ToInt32(dr["IdCatIncapacidad"]);
                catIn.PadeceIncapacidad = Convert.ToInt32(dr["PadeceIncapacidad"]);
                catIn.IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]);

                lstCatInca.Add(catIn);
            }

            return lstCatInca;
        }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int InsertIncapacidadDetalle(List<EntIncapacidadDetalle> insertIntc)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserNoPat = 0;
                foreach (EntIncapacidadDetalle AntFam in insertIntc)
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("insert into  tb_IncapacidadesDetalle (IdIncapacidad,Diagnostico,IPP_IPT_Invalidez,Año,Duracion,DescEvolucion) " +
                             "values(" + AntFam.Incapacidad.IdIncapacidad + ",'" + AntFam.Diagnostico + "','" + AntFam.IPP_IPT_Invalidez + "','" + AntFam.Año + "','" + AntFam.Duracion + "','" + AntFam.DescEvolucion + "')");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                    InserNoPat = com.ExecuteNonQuery();
                        connection.Close();
                }

                    return InserNoPat;
            }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int UpdateIncapacidadDetalle(List<EntIncapacidadDetalle> UpdateIntc, int IdEmpleado, string Fecha)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    int InserNoPat = 0;
                foreach (EntIncapacidadDetalle AntFam in UpdateIntc)
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("update tb_IncapacidadesDetalle set IdIncapacidad=" + AntFam.Incapacidad.IdIncapacidad + ",Diagnostico='" + AntFam.Diagnostico + "', " +
                                 "IPP_IPT_Invalidez='" + AntFam.IPP_IPT_Invalidez + "',Año='" + AntFam.Año + "',Duracion='" + AntFam.Duracion + "',DescEvolucion='" + AntFam.DescEvolucion + "' " +
                                 "where IdEmpleado=" + IdEmpleado + " and Fecha='" + Fecha + "'");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                    InserNoPat = com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return InserNoPat;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable BusCarIncapacidadDetalle(int IdEmpleado, string Fecha, string IdCatIncapacidad)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
            StringBuilder Query = new StringBuilder();

                    Query.Append("SELECT DISTINCT inca.IdIncapacidad, ISNULL(detalle.Diagnostico, '') Diagnostico"+
                  ", ISNULL(detalle.IPP_IPT_Invalidez, '') IPP_IPT_Invalidez "+
                   ", ISNULL(detalle.Año, '') Año                            "+
                   ", ISNULL(detalle.Duracion, '') Duracion                  "+
                   ", ISNULL(detalle.DescEvolucion, '') DescEvolucion        "+
                   "  FROM tb_Incapacidades inca                             "+
                   "  LEFT JOIN tb_IncapacidadesDetalle detalle              "+
                   "  ON inca.IdIncapacidad = detalle.IdIncapacidad          "+
                  "Where inca.IdEmpleado=" + IdEmpleado + " and inca.Fecha='" + Fecha + "' and inca.IdCatIncapacidad in(" + IdCatIncapacidad + ")");
                    //Query.Append("SELECT inca.IdIncapacidad,detalle.Diagnostico,detalle.IPP_IPT_Invalidez,detalle.Año,detalle.Duracion,detalle.DescEvolucion  " +
                    //            " FROM tb_Incapacidades inca INNER JOIN tb_IncapacidadesDetalle detalle ON inca.IdIncapacidad = detalle.IdIncapacidad " +
                    //                    "Where inca.IdEmpleado=" + IdEmpleado + " and inca.Fecha='" + Fecha + "' and inca.IdCatIncapacidad in(" + IdCatIncapacidad + ")");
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
        public List<EntIncapacidadDetalle> lstIncapacidadesDetalle(int IdEmpleado, string Fecha, string IdCatIncapacidad)
        {
            try {
                DataTable dt = new DataTable();
                dt = BusCarIncapacidadDetalle(IdEmpleado, Fecha, IdCatIncapacidad);
            List<EntIncapacidadDetalle> lstCatInca = new List<EntIncapacidadDetalle>();
            foreach (DataRow dr in dt.Rows)
            {
                EntIncapacidadDetalle catIn = new EntIncapacidadDetalle();
                catIn.Incapacidad = new EntIncapacidades();
                catIn.Incapacidad.IdIncapacidad = Convert.ToInt32(dr["IdIncapacidad"]);
                catIn.Diagnostico = dr["Diagnostico"].ToString();
                catIn.IPP_IPT_Invalidez = dr["IPP_IPT_Invalidez"].ToString();
                catIn.Año = dr["Año"].ToString();
                catIn.Duracion = dr["Duracion"].ToString();
                catIn.DescEvolucion = dr["DescEvolucion"].ToString();

                lstCatInca.Add(catIn);
            }
            return lstCatInca;
        }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int DeleteHistoriaPorFechaDetalle(int IdEmpleado, string Fecha)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserNoPat = 0;
                StringBuilder Query = new StringBuilder();
                    Query.Append("delete FROM tb_IncapacidadesDetalle WHERE IdIncapacidad IN ( SELECT IdIncapacidad FROM tb_Incapacidades WHERE IdEmpleado=" + IdEmpleado + " AND Fecha='" + Fecha + "')");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                InserNoPat = com.ExecuteNonQuery();

                    return InserNoPat;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int DeleteHistoriaPorFecha(int IdEmpleado, string Fecha)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserNoPat = 0;
                StringBuilder Query = new StringBuilder();
                Query.Append("delete  FROM tb_Incapacidades  WHERE IdEmpleado=" + IdEmpleado + " AND Fecha='" + Fecha + "'");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                InserNoPat = com.ExecuteNonQuery();

                    return InserNoPat;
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
