using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatHistoriaClinica
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public DataTable ObtenerTiposHistoriaClinica()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdTipoHistoriaClinica,DescTipoHistoriaClinica from tb_HistoriaClinicaTipos");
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

        public DataTable LlenarHistoriaClinicaPorId(int IdHistoriaClinica)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"SELECT IdHistoriaClinica, IdEmpleado, FechaHistoriaClinica, IdTipoHistoriaClinica, IdStaff,idTerminaHistoria FROM tb_HistoriaClinica
                             WHERE IdHistoriaClinica =" + IdHistoriaClinica);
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


        public EntHistoriaClinica GetHistoriaClinicaPorIdDat(int IdHistoriaClinica)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = LlenarHistoriaClinicaPorId(IdHistoriaClinica);
                EntHistoriaClinica HistoriaClinica = new EntHistoriaClinica();

                HistoriaClinica.IdHistoriaClinica = Convert.ToInt32(dt.Rows[0]["IdHistoriaClinica"]);
                HistoriaClinica.IdEmpleado = dt.Rows[0]["IdEmpleado"].ToString();
                HistoriaClinica.FechaHistoriaClinica = Convert.ToDateTime(dt.Rows[0]["FechaHistoriaClinica"]);
                HistoriaClinica.TipoHistoriaClinica = new EntHistoriaClinicaTipos();
                HistoriaClinica.TipoHistoriaClinica.idTipoHistoriaClinica = Convert.ToInt32(dt.Rows[0]["IdTipoHistoriaClinica"]);
                HistoriaClinica.Staff = new EntEmpleado();
                HistoriaClinica.Staff.IdEmpleado = Convert.ToInt32(dt.Rows[0]["IdStaff"]);

                return HistoriaClinica;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<EntHistoriaClinicaTipos> ListaTipos()
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerTiposHistoriaClinica();
                List<EntHistoriaClinicaTipos> LstTipos = new List<EntHistoriaClinicaTipos>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntHistoriaClinicaTipos tipos = new EntHistoriaClinicaTipos();
                    tipos.idTipoHistoriaClinica = Convert.ToInt32(dr["IdTipoHistoriaClinica"]);
                    tipos.DescTipoHistoriaClinica = (dr["DescTipoHistoriaClinica"].ToString());

                    LstTipos.Add(tipos);
                }
                return LstTipos;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int InsertHistoria(EntHistoriaClinica HistoriaClinica)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append("insert into tb_HistoriaClinica (IdEmpleado, FechaHistoriaClinica, IdTipoHistoriaClinica,IdStaff,idTerminaHistoria) " +
                                 "Values (" + HistoriaClinica.IdEmpleado + ",'" + HistoriaClinica.FechaHistoriaClinica.Date.ToShortDateString() + "'," + HistoriaClinica.TipoHistoriaClinica.idTipoHistoriaClinica + "," + HistoriaClinica.Staff.IdEmpleado + ", "+ HistoriaClinica .IdTerminaHistoria+ ")");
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

        public DataTable ConsultaHIstoriaClinica(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select Historia.idTerminaHistoria,termina.DescTerminaHistoria, Historia.IdHistoriaClinica,EmpleadoC.NoColaborador, Historia.FechaHistoriaClinica , conclusion.IdCatResultadosCompatibilidadHistoriaClinica, resultado.DescResultadosCompatibilidadHistoriaClinica, " +
                                 "Historia.IdStaff, dbo.decryptValue(Empleado.ApellidoPaterno) as ApellidoPaterno, " +
                                 " dbo.decryptValue(Empleado.ApellidoMaterno) as ApellidoMaterno, dbo.decryptValue(Empleado.Nombres) as Nombres , " +
                                 " Historia.IdTipoHistoriaClinica,tipo.DescTipoHistoriaClinica " +
                                 "from tb_HistoriaClinica as Historia " +                                  
                                 "INNER JOIN  tb_ConclusionesHistoriaClinica conclusion ON conclusion.IdHistoriaClinica = Historia.IdHistoriaClinica "+
                                " INNER JOIN  tb_CatResultadosCompatibilidadHistoriaClinica resultado ON resultado.IdCatResultadosCompatibilidadHistoriaClinica = conclusion.IdCatResultadosCompatibilidadHistoriaClinica "+
                                 " INNER JOIN tb_HistoriaClinicaTipos AS tipo ON Historia.IdTipoHistoriaClinica = tipo.IdTipoHistoriaClinica" +
                                 " INNER JOIN tb_CatTerminaHistoria AS termina ON Historia.idTerminaHistoria = termina.IdTerminaHistoria" +
                                 " inner join tb_Empleados as Empleado on Historia.IdStaff = Empleado.IdEmpleado " +
                                 " INNER JOIN  tb_Empleados AS EmpleadoC ON Historia.IdEmpleado = EmpleadoC.IdEmpleado " +
                                  "where Historia.IdEmpleado =" + IdEmpleado + " ORDER BY Historia.FechaHistoriaClinica desc ");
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

        public List<EntHistoriaClinica> lstCosultaHistoria(int IdEmpleado)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ConsultaHIstoriaClinica(IdEmpleado);
                List<EntHistoriaClinica> lstHistoria = new List<EntHistoriaClinica>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntHistoriaClinica historia = new EntHistoriaClinica();
                    historia.IdHistoriaClinica = Convert.ToInt32(dr["IdHistoriaClinica"]);
                    historia.IdEmpleado = dr["NoColaborador"].ToString();
                    historia.FechaHistoriaClinica = Convert.ToDateTime(dr["FechaHistoriaClinica"]);
                    historia.FechaString = dr["FechaHistoriaClinica"].ToString().Substring(0, 10);
                    historia.Staff = new EntEmpleado();
                    historia.Staff.IdEmpleado = Convert.ToInt32(dr["IdStaff"]);
                    historia.Staff.ApellidoPaterno = dr["ApellidoPaterno"].ToString();
                    historia.Staff.ApellidoMaterno = dr["ApellidoMaterno"].ToString();
                    historia.Staff.Nombres = dr["Nombres"].ToString();
                    historia.TipoHistoriaClinica = new EntHistoriaClinicaTipos();
                    historia.TipoHistoriaClinica.idTipoHistoriaClinica = Convert.ToInt32(dr["IdTipoHistoriaClinica"].ToString());
                    historia.TipoHistoriaClinica.DescTipoHistoriaClinica = dr["DescTipoHistoriaClinica"].ToString();
                    historia.IdTerminaHistoria = Convert.ToInt32(dr["idTerminaHistoria"].ToString());
                    historia.DescTerminaHistoria = dr["DescTerminaHistoria"].ToString(); 
                    historia.DescripcionResultado = dr["DescResultadosCompatibilidadHistoriaClinica"].ToString();
                    lstHistoria.Add(historia);
                }
                return lstHistoria;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        // METODOS MALFOY 

        private DataTable ObtenerHistoriaClinicaPorId(int IdHistoriaClincia)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"SELECT IdHistoriaClinica,IdEmpleado,FechaHistoriaClinica,IdTipoHistoriaClinica,IdStaff 
                             FROM tb_HistoriaClinica WHERE IdHistoriaClinica =" + IdHistoriaClincia);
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

        public EntHistoriaClinica GetHistoriaClinicaPorId(int IdHistoriaClincia)
        {
            try
            {
                EntHistoriaClinica HistoriaClinica = new EntHistoriaClinica();
                DataTable dt = new DataTable();
                dt = ObtenerHistoriaClinicaPorId(IdHistoriaClincia);

                HistoriaClinica.TipoHistoriaClinica = new EntHistoriaClinicaTipos();
                HistoriaClinica.Staff = new EntEmpleado();
                HistoriaClinica.IdHistoriaClinica = Convert.ToInt32(dt.Rows[0]["IdHistoriaClinica"]);
                HistoriaClinica.IdEmpleado = dt.Rows[0]["IdEmpleado"].ToString();
                HistoriaClinica.FechaHistoriaClinica = Convert.ToDateTime(dt.Rows[0]["FechaHistoriaClinica"]);
                HistoriaClinica.TipoHistoriaClinica.idTipoHistoriaClinica = Convert.ToInt32(dt.Rows[0]["IdTipoHistoriaClinica"]);
                HistoriaClinica.Staff.IdEmpleado = Convert.ToInt32(dt.Rows[0]["IdStaff"]);

                return HistoriaClinica;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable LLenarDatosHistoriaClinica(int idHistoria)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();

                    Query.Append("select tipos.IdTipoHistoriaClinica,tipos.DescTipoHistoriaClinica,historia.IdEmpleado,historia.FechaHistoriaClinica from tb_HistoriaClinica as historia " +
                                 "inner join tb_HistoriaClinicaTipos as tipos on historia.IdTipoHistoriaClinica = tipos.IdTipoHistoriaClinica " +
                                 "where historia.IdHistoriaClinica = " + idHistoria + " ");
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
        public EntHistoriaClinica LstLLenarDatosHistoria(int idHistoria)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = LLenarDatosHistoriaClinica(idHistoria);
                EntHistoriaClinica lstHistoria = new EntHistoriaClinica();

                foreach (DataRow dr in dt.Rows)
                {
                    //EntHistoriaClinica entHistoria = new EntHistoriaClinica();
                    lstHistoria.TipoHistoriaClinica = new EntHistoriaClinicaTipos();
                    lstHistoria.TipoHistoriaClinica.idTipoHistoriaClinica = Convert.ToInt32(dr["IdTipoHistoriaClinica"]);
                    lstHistoria.TipoHistoriaClinica.DescTipoHistoriaClinica = dr["DescTipoHistoriaClinica"].ToString();
                    lstHistoria.IdEmpleado = dr["IdEmpleado"].ToString();
                    lstHistoria.FechaHistoriaClinica = Convert.ToDateTime(dr["FechaHistoriaClinica"].ToString());
                }

                return lstHistoria;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public int UpdateHistoria(EntHistoriaClinica HistoriaClinica, int IdHistoria)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append("update tb_HistoriaClinica set  IdTipoHistoriaClinica=" + HistoriaClinica.TipoHistoriaClinica.idTipoHistoriaClinica + ",IdStaff=" + HistoriaClinica.Staff.IdEmpleado + " , idTerminaHistoria ="+HistoriaClinica.IdTerminaHistoria +" " +
                                     "Where IdHistoriaClinica = " + IdHistoria + " ");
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

        private DataTable ValidacionFechaHistoria(int IdEmpleado, string fecha)
        {
            StringBuilder Query = new StringBuilder();
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    Query.Append(@"select FechaHistoriaClinica from tb_HistoriaClinica
                             WHERE IdEmpleado =" + IdEmpleado + " and  FechaHistoriaClinica= '" + fecha + "'");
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


        public int DatosValidacionFechaHistoria(int IdEmpleado, string fecha)
        {
            try
            {
                int regreso = 0;
                DataTable dt = new DataTable();
                dt = ValidacionFechaHistoria(IdEmpleado, fecha);

                if (dt.Rows.Count > 0)
                {
                    regreso = 1;
                }

                return regreso;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable GetTablaIdtHistoria(EntHistoriaClinica HistoriaClinica)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdHistoriaClinica FROM dbo.tb_HistoriaClinica WHERE IdEmpleado= " + HistoriaClinica.IdEmpleado + " AND FechaHistoriaClinica='" + HistoriaClinica.FechaHistoriaClinica.ToShortDateString() + "'");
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


        public int GetIdtHistoria(EntHistoriaClinica HistoriaClinica)
        {
            try
            {
                int regresoIdHistoria = 0;
                DataTable dt = new DataTable();
                dt = GetTablaIdtHistoria(HistoriaClinica);
                if (dt.Rows.Count > 0)
                {
                    regresoIdHistoria = int.Parse(dt.Rows[0][0].ToString());
                }

                return regresoIdHistoria;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public List<EntHistoriaClinica> lstCosultaHistoriaTerminada(int IdEmpleado, String fecha)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ConsultaHIstoriaClinicaTerminada(IdEmpleado, fecha);
                List<EntHistoriaClinica> lstHistoria = new List<EntHistoriaClinica>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntHistoriaClinica historia = new EntHistoriaClinica();
                    historia.IdHistoriaClinica = Convert.ToInt32(dr["IdHistoriaClinica"]);
                    historia.IdEmpleado = dr["NoColaborador"].ToString();
                    historia.FechaHistoriaClinica = Convert.ToDateTime(dr["FechaHistoriaClinica"]);
                    historia.FechaString = dr["FechaHistoriaClinica"].ToString().Substring(0, 10);
                    historia.Staff = new EntEmpleado();
                    historia.Staff.IdEmpleado = Convert.ToInt32(dr["IdStaff"]);
                    historia.Staff.ApellidoPaterno = dr["ApellidoPaterno"].ToString();
                    historia.Staff.ApellidoMaterno = dr["ApellidoMaterno"].ToString();
                    historia.Staff.Nombres = dr["Nombres"].ToString();
                    historia.TipoHistoriaClinica = new EntHistoriaClinicaTipos();
                    historia.TipoHistoriaClinica.idTipoHistoriaClinica = Convert.ToInt32(dr["IdTipoHistoriaClinica"].ToString());
                    historia.TipoHistoriaClinica.DescTipoHistoriaClinica = dr["DescTipoHistoriaClinica"].ToString();
                    historia.IdTerminaHistoria = Convert.ToInt32(dr["idTerminaHistoria"].ToString());
                    lstHistoria.Add(historia);
                }
                return lstHistoria;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public DataTable ConsultaHIstoriaClinicaTerminada(int IdEmpleado, String fecha)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select Historia.idTerminaHistoria, Historia.IdHistoriaClinica,EmpleadoC.NoColaborador, Historia.FechaHistoriaClinica , " +
                                 "Historia.IdStaff, dbo.decryptValue(Empleado.ApellidoPaterno) as ApellidoPaterno, " +
                                 " dbo.decryptValue(Empleado.ApellidoMaterno) as ApellidoMaterno, dbo.decryptValue(Empleado.Nombres) as Nombres , " +
                                 " Historia.IdTipoHistoriaClinica,tipo.DescTipoHistoriaClinica " +
                                 "from tb_HistoriaClinica as Historia " +
                                 " INNER JOIN tb_HistoriaClinicaTipos AS tipo ON Historia.IdTipoHistoriaClinica = tipo.IdTipoHistoriaClinica" +
                                 " inner join tb_Empleados as Empleado on Historia.IdStaff = Empleado.IdEmpleado " +
                                 " INNER JOIN  tb_Empleados AS EmpleadoC ON Historia.IdEmpleado = EmpleadoC.IdEmpleado " +
                                  "where Historia.IdEmpleado =" + IdEmpleado + " and  FechaHistoriaClinica= '" + fecha + "' ORDER BY Historia.FechaHistoriaClinica desc ");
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

        /// <summary>
        /// Metodo para consultar configuraciones generales de historia clinica.
        /// </summary>
        /// <returns></returns>
        public DataTable configuracionesGenerales()
        {
            DataTable dt = new DataTable();
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ConsultaTbConfiguracionGeneral", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@Seccion", "HISTORIACLINICA");
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            return dt;
        }

        public DataTable consultaMedico(int idHistoria)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select dbo.decryptValue(Nombres) as Nombres, dbo.decryptValue(ApellidoPaterno) as ApellidoPaterno, dbo.decryptValue(ApellidoMaterno) as ApellidoMaterno " +
                                  "from tb_Empleados as empleados " +
                                  "inner join tb_HistoriaClinica as hc on empleados.IdEmpleado = hc.IdStaff "+
                                  "where hc.IdHistoriaClinica =" + idHistoria +" ");

                    SqlCommand com = new SqlCommand(Query.ToString(),connection);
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

        public List<EntHistoriaClinica>lstConsultaMedico(int idHistoria)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = consultaMedico(idHistoria);
                List<EntHistoriaClinica> lstMedico = new List<EntHistoriaClinica>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntHistoriaClinica historias = new EntHistoriaClinica();
                    historias.Staff = new EntEmpleado();
                    historias.Staff.ApellidoPaterno = dr["ApellidoPaterno"].ToString();
                    historias.Staff.ApellidoMaterno = dr["ApellidoMaterno"].ToString();
                    historias.Staff.Nombres = dr["Nombres"].ToString();
                    lstMedico.Add(historias);
                }
                return lstMedico;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}
