using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatAntecedentesFamiliares 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public DataTable CatAntecedentesFamiliares()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdCatAntecedentesFamiliares, DescCaAntecedentesFamiliares from tb_CatAntecedentesFamiliares");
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
        public List<EntCatAntecedentesFamiliares> ListaAntecedentesFamiliares()
        {
            try {
                DataTable dt = new DataTable();
                dt = CatAntecedentesFamiliares();
                List<EntCatAntecedentesFamiliares> ListaAntecedentes = new List<EntCatAntecedentesFamiliares>();

                foreach (DataRow dr in dt.Rows)
                {
                    EntCatAntecedentesFamiliares Antecedente = new EntCatAntecedentesFamiliares();
                    Antecedente.IdCatAntecedentesFamiliares = Convert.ToInt32(dr["IdCatAntecedentesFamiliares"]);
                    Antecedente.DescCaAntecedentesFamiliares = (dr["DescCaAntecedentesFamiliares"].ToString());
                    ListaAntecedentes.Add(Antecedente);
                }

                return ListaAntecedentes;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public int InsertarAntFamiliares(List<EntAntecedentesFamiliares> InsertFamiliares)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InsertFam = 0;
                    foreach (EntAntecedentesFamiliares AntFam in InsertFamiliares)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("insert into tb_AntecedentesFamiliares (IdCatAntecedentesFamiliares,Abuelos,Padres,Hermanos,Hijos,Otros,Comentario,IdEmpleado) " +
                                      "Values(" + AntFam.CatAntecedentesFamiliares.IdCatAntecedentesFamiliares + "," + Convert.ToInt32(AntFam.Abuelos) + ", " +
                                      " " + Convert.ToInt32(AntFam.Padres) + "," + Convert.ToInt32(AntFam.Hermanos) + " , " +
                                      " " + Convert.ToInt32(AntFam.Hijos) + ",'" + AntFam.Otros + "','" + AntFam.Comentarios + "'," + AntFam.IdEmpleado + ")");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        InsertFam = com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return InsertFam;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public DataTable SelectDatos(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT CatAnte.IdCatAntecedentesFamiliares,CatAnte.DescCaAntecedentesFamiliares ,anteFam.Abuelos,anteFam.Padres,anteFam.Hermanos,anteFam.Hijos,anteFam.Otros,anteFam.Comentario " +
                                  "FROM tb_AntecedentesFamiliares as anteFam " +
                                  "INNER JOIN tb_CatAntecedentesFamiliares as CatAnte on anteFam.IdCatAntecedentesFamiliares = CatAnte.IdCatAntecedentesFamiliares " +
                                  "WHERE anteFam.IdEmpleado = " + IdEmpleado + "");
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
        public List<EntAntecedentesFamiliares> lstAntec(int IdEmpleado)
        {
            try {
                DataTable dt = new DataTable();
                dt = SelectDatos(IdEmpleado);
                List<EntAntecedentesFamiliares> lstAntecedentes = new List<EntAntecedentesFamiliares>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntAntecedentesFamiliares entAnt = new EntAntecedentesFamiliares();
                    entAnt.CatAntecedentesFamiliares = new EntCatAntecedentesFamiliares();
                    entAnt.CatAntecedentesFamiliares.IdCatAntecedentesFamiliares = Convert.ToInt32(dr["IdCatAntecedentesFamiliares"]);
                    entAnt.Abuelos = Convert.ToBoolean(dr["Abuelos"]);
                    entAnt.Padres = Convert.ToBoolean(dr["Padres"]);
                    entAnt.Hermanos = Convert.ToBoolean(dr["Hermanos"]);
                    entAnt.Hijos = Convert.ToBoolean(dr["Hijos"]);
                    entAnt.Otros = dr["Otros"].ToString();
                    entAnt.Comentarios = dr["Comentario"].ToString();
                    lstAntecedentes.Add(entAnt);
                }

                return lstAntecedentes;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public DataTable SelectDatosTop9(int IdEmpleado)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT TOP 9 CatAnte.IdCatAntecedentesFamiliares,CatAnte.DescCaAntecedentesFamiliares ,anteFam.Abuelos,anteFam.Padres,anteFam.Hermanos,anteFam.Hijos,anteFam.Otros,anteFam.Comentario " +
                                  "FROM tb_AntecedentesFamiliares as anteFam " +
                                  "INNER JOIN tb_CatAntecedentesFamiliares as CatAnte on anteFam.IdCatAntecedentesFamiliares = CatAnte.IdCatAntecedentesFamiliares " +
                                  "WHERE anteFam.IdEmpleado = " + IdEmpleado + "");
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
        public List<EntAntecedentesFamiliares> ListAntecedentesFamiliaresTop9(int IdEmpleado)
        {
            try {
                DataTable dt = new DataTable();
                dt = SelectDatosTop9(IdEmpleado);
                List<EntAntecedentesFamiliares> lstAntecedentes = new List<EntAntecedentesFamiliares>();

                foreach (DataRow dr in dt.Rows)
                {
                    EntAntecedentesFamiliares entAnt = new EntAntecedentesFamiliares();
                    entAnt.CatAntecedentesFamiliares = new EntCatAntecedentesFamiliares();
                    entAnt.CatAntecedentesFamiliares.IdCatAntecedentesFamiliares = Convert.ToInt32(dr["IdCatAntecedentesFamiliares"]);
                    entAnt.CatAntecedentesFamiliares.DescCaAntecedentesFamiliares = dr["DescCaAntecedentesFamiliares"].ToString();
                    entAnt.Abuelos = Convert.ToBoolean(dr["Abuelos"]);
                    entAnt.Padres = Convert.ToBoolean(dr["Padres"]);
                    entAnt.Hermanos = Convert.ToBoolean(dr["Hermanos"]);
                    entAnt.Hijos = Convert.ToBoolean(dr["Hijos"]);
                    entAnt.Otros = dr["Otros"].ToString();
                    entAnt.Comentarios = dr["Comentario"].ToString();
                    lstAntecedentes.Add(entAnt);
                }

                return lstAntecedentes;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public int udpateAntFamiliares(List<EntAntecedentesFamiliares> InsertFamiliares, int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InsertFam = 0;
                    foreach (EntAntecedentesFamiliares AntFam in InsertFamiliares)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append(" update tb_AntecedentesFamiliares set  " +
                                     "Abuelos=" + Convert.ToInt32(AntFam.Abuelos) + ",Padres=" + Convert.ToInt32(AntFam.Padres) + ",Hermanos=" + Convert.ToInt32(AntFam.Hermanos) + " , " +
                                     "Hijos=" + Convert.ToInt32(AntFam.Hijos) + ",Otros='" + AntFam.Otros + "',Comentario='" + AntFam.Comentarios + "'" +
                                      " where IdEmpleado=" + IdEmpleado + " AND IdCatAntecedentesFamiliares=" + AntFam.CatAntecedentesFamiliares.IdCatAntecedentesFamiliares + "");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        InsertFam = com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return InsertFam;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        #region ANTECEDENTES

        public int EliminarAntecedentes(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int EliminarAntecedentes = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append("delete tb_AntecedentesFamiliares where IdEmpleado =" + IdEmpleado + "");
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
        public int InsertarAntecedentes(List<EntAntecedentesFamiliares> InsertFamiliares, int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    EliminarAntecedentes(IdEmpleado);
                    int InsertFam = 0;
                    foreach (EntAntecedentesFamiliares AntFam in InsertFamiliares)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("insert into tb_AntecedentesFamiliares (IdCatAntecedentesFamiliares,Abuelos,Padres,Hermanos,Hijos,Otros,Comentario,IdEmpleado) " +
                                      "Values(" + AntFam.CatAntecedentesFamiliares.IdCatAntecedentesFamiliares + "," + Convert.ToInt32(AntFam.Abuelos) + ", " +
                                      " " + Convert.ToInt32(AntFam.Padres) + "," + Convert.ToInt32(AntFam.Hermanos) + " , " +
                                      " " + Convert.ToInt32(AntFam.Hijos) + ",'" + AntFam.Otros + "','" + AntFam.Comentarios + "'," + AntFam.IdEmpleado + ")");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        InsertFam = com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return InsertFam;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public int UpdateAntecedentesAntecedentes(List<EntAntecedentesFamiliares> InsertFamiliares, int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    EliminarAntecedentes(IdEmpleado);
                    int InsertFam = 0;
                    foreach (EntAntecedentesFamiliares AntFam in InsertFamiliares)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("insert into tb_AntecedentesFamiliares (IdCatAntecedentesFamiliares,Abuelos,Padres,Hermanos,Hijos,Otros,Comentario,IdEmpleado) " +
                                      "Values(" + AntFam.CatAntecedentesFamiliares.IdCatAntecedentesFamiliares + "," + Convert.ToInt32(AntFam.Abuelos) + ", " +
                                      " " + Convert.ToInt32(AntFam.Padres) + "," + Convert.ToInt32(AntFam.Hermanos) + " , " +
                                      " " + Convert.ToInt32(AntFam.Hijos) + ",'" + AntFam.Otros + "','" + AntFam.Comentarios + "'," + AntFam.IdEmpleado + ")");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        InsertFam = com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return InsertFam;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public int AltaBitacoraHistoriaClinica(int IdMedico, int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    int LineasAfectadas = 0;
                    Query.Append("insert into tb_BitacoraAntecedentesFamiliares( IdStaff,IdEmpleado,Fecha )" +
                                 " values(" + IdMedico + ", " + IdEmpleado + ", CONVERT(datetime,GETDATE(),121))");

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

        public DataTable DatosConsultaGrid(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select bitacora.IdBitacoraAntecedentesFamiliraes,bitacora.Fecha, bitacora.IdEmpleado,bitacora.IdStaff,Empleado.NoColaborador, " +
                                 "dbo.decryptValue(Empleado.ApellidoPaterno) as ApellidoPaterno, " +
                                 "dbo.decryptValue(Empleado.ApellidoMaterno) as ApellidoMaterno, " +
                                 "dbo.decryptValue(Empleado.Nombres) as Nombres, " +
                                 "dbo.decryptValue(Medico.ApellidoPaterno) as ApellidoPaternoMedico, " +
                                 "dbo.decryptValue(Medico.ApellidoMaterno) as ApellidoMaternoMedico, " +
                                 "dbo.decryptValue(Medico.Nombres) as NombresMedico " +
                                 "from tb_BitacoraAntecedentesFamiliares as bitacora " +
                                 "inner join tb_Empleados as Empleado on bitacora.IdEmpleado = Empleado.IdEmpleado " +
                                 "inner join tb_Empleados as Medico on bitacora.IdStaff = Medico.IdEmpleado " +
                                 "WHERE Empleado.IdEmpleado = " + IdEmpleado + "");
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
        public List<EntBitacoraAntecedentes> EntBitacoraGrid(int IdEmpleado)
        {
            try {
                DataTable dt = new DataTable();
                dt = DatosConsultaGrid(IdEmpleado);
                List<EntBitacoraAntecedentes> lstBitacora = new List<EntBitacoraAntecedentes>();

                foreach (DataRow dr in dt.Rows)
                {
                    EntBitacoraAntecedentes EntAntecedentes = new EntBitacoraAntecedentes();
                    EntAntecedentes.IdBitacoraAntecedentesFamiliraes = Convert.ToInt32(dr["IdBitacoraAntecedentesFamiliraes"]);
                    EntAntecedentes.Fecha = Convert.ToDateTime(dr["Fecha"]);
                    EntAntecedentes.Empleado = new EntEmpleado();
                    EntAntecedentes.Empleado.IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]);
                    EntAntecedentes.Empleado.NoColaborador = dr["NoColaborador"].ToString();
                    EntAntecedentes.Empleado.ApellidoPaterno = dr["ApellidoPaterno"].ToString();
                    EntAntecedentes.Empleado.ApellidoMaterno = dr["ApellidoMaterno"].ToString();
                    EntAntecedentes.Empleado.Nombres = dr["Nombres"].ToString();
                    EntAntecedentes.staff = new EntEmpleado();
                    EntAntecedentes.staff.IdEmpleado = Convert.ToInt32(dr["IdStaff"]);
                    EntAntecedentes.staff.NoColaborador = dr["NoColaborador"].ToString();
                    EntAntecedentes.staff.ApellidoPaterno = dr["ApellidoPaternoMedico"].ToString();
                    EntAntecedentes.staff.ApellidoMaterno = dr["ApellidoMaternoMedico"].ToString();
                    EntAntecedentes.staff.Nombres = dr["NombresMedico"].ToString();
                    lstBitacora.Add(EntAntecedentes);

                }
                return lstBitacora;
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