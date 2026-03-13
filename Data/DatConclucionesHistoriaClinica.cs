using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatConclucionesHistoriaClinica 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public DataTable ObtenerGradoSalud()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdCatGradoSalud,DescCatGradoSalud,IdEmpresa from tb_CatGradoSalud order by IdCatGradoSalud");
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
        public DataTable ObtenerSubGradoSalud()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdCatSubGradoSalud,DescCatSubGradoSalud from tb_CatSubGradoSalud order by IdCatSubGradoSalud");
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
        public DataTable ObtenerGradoSaludDiagnostico()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdCatGradoSaludPorDiagnostico, DescCatGradoSaludPorDiagnostico from tb_CatGradoSaludPordiagnostico order by IdCatGradoSaludPorDiagnostico");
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
        public DataTable ObtenerCaracteristicasCompatibilidadHistoriaClinica()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdCatCaracteristicasCompatibilidadHistoriaClinica, DescCatCaracteristicasCompatibilidadHistoriaClinica from tb_CatCaracteristicasCompatibilidadHistoriaClinica order by IdCatCaracteristicasCompatibilidadHistoriaClinica");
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
        public DataTable ObtenerResultadosCompatibilidadHistoriaClinica()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdCatResultadosCompatibilidadHistoriaClinica, DescResultadosCompatibilidadHistoriaClinica from tb_CatResultadosCompatibilidadHistoriaClinica order by IdCatResultadosCompatibilidadHistoriaClinica");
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
        public List<EntCatResultadosCompatibilidadHistoriaClinica> listaresultadoCompatibilidadHistoriaClinica()
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerResultadosCompatibilidadHistoriaClinica();
                List<EntCatResultadosCompatibilidadHistoriaClinica> lista = new List<EntCatResultadosCompatibilidadHistoriaClinica>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatResultadosCompatibilidadHistoriaClinica carac = new EntCatResultadosCompatibilidadHistoriaClinica();
                    carac.IdCatResultadosCompatibilidadHistoriaClinica = Convert.ToInt32(dr["IdCatResultadosCompatibilidadHistoriaClinica"]);
                    carac.DescResultadosCompatibilidadHistoriaClinica = (dr["DescResultadosCompatibilidadHistoriaClinica"].ToString());
                    lista.Add(carac);
                }

                return lista;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public List<EntCaracteristicasCompatibilidadHistoriaClinica> listaEntCaracteristicasCompatibilidadHistoriaClinica()
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerCaracteristicasCompatibilidadHistoriaClinica();
                List<EntCaracteristicasCompatibilidadHistoriaClinica> lista = new List<EntCaracteristicasCompatibilidadHistoriaClinica>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCaracteristicasCompatibilidadHistoriaClinica carac = new EntCaracteristicasCompatibilidadHistoriaClinica();
                    carac.IdCatCaracteristicasCompatibilidadHistoriaClinica = Convert.ToInt32(dr["IdCatCaracteristicasCompatibilidadHistoriaClinica"]);
                    carac.DescCatCaracteristicasCompatibilidadHistoriaClinica = (dr["DescCatCaracteristicasCompatibilidadHistoriaClinica"].ToString());
                    lista.Add(carac);
                }
                return lista;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public List<EntCatGradoSalud> ListaGradoSalud()
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerGradoSalud();
                List<EntCatGradoSalud> lista = new List<EntCatGradoSalud>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatGradoSalud grado = new EntCatGradoSalud();
                    grado.IdCatGradoSalud = Convert.ToInt32(dr["IdCatGradoSalud"]);
                    grado.DescCatGradoSalud = (dr["DescCatGradoSalud"].ToString());
                    grado.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                    lista.Add(grado);
                }
                return lista;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public List<EntCatGradoSalud> ListaSubGradoSalud()
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerSubGradoSalud();
                List<EntCatGradoSalud> lista = new List<EntCatGradoSalud>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatGradoSalud grado = new EntCatGradoSalud();
                    grado.IdCatGradoSalud = Convert.ToInt32(dr["IdCatSubGradoSalud"]);
                    grado.DescCatGradoSalud = (dr["DescCatSubGradoSalud"].ToString());

                    lista.Add(grado);
                }
                return lista;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public List<EntCatGradoSaludPordiagnostico> ListaGradoSaludDiag()
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerGradoSaludDiagnostico();
                List<EntCatGradoSaludPordiagnostico> lista = new List<EntCatGradoSaludPordiagnostico>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatGradoSaludPordiagnostico grado = new EntCatGradoSaludPordiagnostico();
                    grado.IdCatGradoSaludPorDiagnostico = Convert.ToInt32(dr["IdCatGradoSaludPorDiagnostico"]);
                    grado.DescCatGradoSaludPorDiagnostico = (dr["DescCatGradoSaludPorDiagnostico"].ToString());

                    lista.Add(grado);
                }
                return lista;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public DataTable ObtenerPreguntas(int TipoSeccion)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select pregunta.IdPreguntaSeccion,pregunta.DescPreguntaSeccion ,Seccion.IdSeccion,seccion.DescSeccion " +
                                  "from tb_PreguntasSeccionHistoriaClinica pregunta " +
                                   "inner join tb_SeccionesHistoriaClinica as seccion on pregunta.IdPreguntaSeccion = seccion.IdSeccion " +
                                   " WHERE seccion.IdSeccion = " + TipoSeccion + "");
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
        public List<EntPreguntasSeccionHistoriaClinica> lstPreguntas(int TipoSeccion)
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerPreguntas(TipoSeccion);
                List<EntPreguntasSeccionHistoriaClinica> lstPre = new List<EntPreguntasSeccionHistoriaClinica>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntPreguntasSeccionHistoriaClinica Pre = new EntPreguntasSeccionHistoriaClinica();
                    Pre.IdPreguntaSeccion = Convert.ToInt32(dr["IdPreguntaSeccion"]);
                    Pre.Seccion = new EntSeccionesHistoriaClinica();
                    Pre.Seccion.IdSeccion = Convert.ToInt32(dr["IdSeccion"]);
                    Pre.DescPreguntaSeccion = (dr["DescPreguntaSeccion"].ToString());
                    lstPre.Add(Pre);
                }
                return lstPre;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public DataTable DatosConclusion(int IdHistoria)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select Historia.ConclusionEtimologico, Historia.ConclusionNosologico,Historia.ConclusionClinico,clinico.DescCatGradoSaludPorDiagnostico, " +
    "Historia.ConclusionOtros, Historia.IdCatResultadosCompatibilidadHistoriaClinica, resultado.DescResultadosCompatibilidadHistoriaClinica, " +
    "Historia.IdCatCaracteristicasCompatibilidad, compatibilidad.DescCatCaracteristicasCompatibilidadHistoriaClinica, " +
    "Historia.IdCatGradoSalud, GradoSalud.DescCatGradoSalud, Historia.IdCatGradoSaludPorDiagnostico, subGradoSalud.DescCatSubGradoSalud, " +
    "Historia.PronosticoVida, Historia.PronosticoFuncion, Historia.PronosticoTrabajo, Historia.ObservacionesEspeciales, Historia.EntregaResultados1, " +
    "Historia.EntregaResultados2, Historia.EntregaResultados3, Historia.EntregaResultados4, Historia.EntregaResultados5, Historia.Comentario " +
    "FROM tb_ConclusionesHistoriaClinica as Historia " +
    "FULL outer join tb_CatGradoSaludPordiagnostico as clinico on Historia.ConclusionClinico = clinico.IdCatGradoSaludPorDiagnostico " +
    "FULL OUTER join tb_CatResultadosCompatibilidadHistoriaClinica as resultado on Historia.IdCatResultadosCompatibilidadHistoriaClinica = resultado.IdCatResultadosCompatibilidadHistoriaClinica " +
    "FULL outer join tb_CatCaracteristicasCompatibilidadHistoriaClinica as compatibilidad on Historia.IdCatCaracteristicasCompatibilidad = compatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica " +
    "FULL outer join tb_CatGradoSalud as GradoSalud on Historia.IdCatGradoSalud = GradoSalud.IdCatGradoSalud " +
    "FULL OUTER JOIN dbo.tb_CatSubGradoSalud AS subGradoSalud ON Historia.IdCatGradoSaludPorDiagnostico = subGradoSalud.IdCatSubGradoSalud " +
                                 "where Historia.IdHistoriaClinica = " + IdHistoria + " ");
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
        public EntConclusionesHistoriaClinica EntConclusiones(int IdHistoria)
        {
            try {
                DataTable dt = new DataTable();
                dt = DatosConclusion(IdHistoria);
                EntConclusionesHistoriaClinica Conclucion = new EntConclusionesHistoriaClinica();
                foreach (DataRow dr in dt.Rows)
                {
                    Conclucion.ConclusionEtimologico = dr["ConclusionEtimologico"].ToString();
                    Conclucion.ConclusionNosologico = dr["ConclusionNosologico"].ToString();
                    Conclucion.ConclusionClinico = dr["ConclusionClinico"].ToString();               
                    Conclucion.ConclusionOtros = dr["ConclusionOtros"].ToString();
                    Conclucion.ResultadosCompatibilidadHistoriaClinica = new EntCatResultadosCompatibilidadHistoriaClinica();
                    Conclucion.ResultadosCompatibilidadHistoriaClinica.DescResultadosCompatibilidadHistoriaClinica = dr["DescResultadosCompatibilidadHistoriaClinica"].ToString();
                    Conclucion.ResultadosCompatibilidadHistoriaClinica.IdCatResultadosCompatibilidadHistoriaClinica = Convert.ToInt32(dr["IdCatResultadosCompatibilidadHistoriaClinica"].ToString());

                    Conclucion.CaracteristicasCompatibilidad = new EntCaracteristicasCompatibilidadHistoriaClinica();
                    Conclucion.CaracteristicasCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica = Convert.ToInt32(dr["IdCatCaracteristicasCompatibilidad"].ToString());
                    Conclucion.CaracteristicasCompatibilidad.DescCatCaracteristicasCompatibilidadHistoriaClinica = dr["DescCatCaracteristicasCompatibilidadHistoriaClinica"].ToString();
                    Conclucion.GradoSalud = new EntCatGradoSalud();
                    Conclucion.GradoSalud.IdCatGradoSalud = Convert.ToInt32(dr["IdCatGradoSalud"].ToString());
                    Conclucion.GradoSalud.DescCatGradoSalud = dr["DescCatGradoSalud"].ToString();
                    Conclucion.GradoSaludPorDiagnostico = new EntCatGradoSaludPordiagnostico();
                    Conclucion.GradoSaludPorDiagnostico.IdCatGradoSaludPorDiagnostico = Convert.ToInt32(dr["IdCatGradoSaludPorDiagnostico"].ToString());
                    Conclucion.GradoSaludPorDiagnostico.DescCatGradoSaludPorDiagnostico = dr["DescCatSubGradoSalud"].ToString();
                    Conclucion.PronosticoVida = dr["PronosticoVida"].ToString();
                    Conclucion.PronosticoFuncion = dr["PronosticoFuncion"].ToString();
                    Conclucion.PronosticoTrabajo = dr["PronosticoTrabajo"].ToString();
                    Conclucion.ObservacionesEspeciales = dr["ObservacionesEspeciales"].ToString();
                    Conclucion.EntregaResultados1 = dr["EntregaResultados1"].ToString();
                    Conclucion.EntregaResultados2 = dr["EntregaResultados2"].ToString();
                    Conclucion.EntregaResultados3 = dr["EntregaResultados3"].ToString();
                    Conclucion.EntregaResultados4 = dr["EntregaResultados4"].ToString();
                    Conclucion.EntregaResultados5 = dr["EntregaResultados5"].ToString();
                    Conclucion.Comentario = dr["Comentario"].ToString();
                }
                return Conclucion;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public int InsertarConclusiones(EntConclusionesHistoriaClinica EntConclusiones)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    int LineasAfectadas = 0;
                    int IdHistoriaClinica = 0;
                    Query.Append("insert into tb_ConclusionesHistoriaClinica (ConclusionEtimologico,ConclusionNosologico,ConclusionClinico,ConclusionOtros, " +
                             "IdCatResultadosCompatibilidadHistoriaClinica, IdCatCaracteristicasCompatibilidad, IdCatGradoSalud, IdCatGradoSaludPorDiagnostico, " +
                             "PronosticoVida, PronosticoFuncion, PronosticoTrabajo, ObservacionesEspeciales, IdEmpleado, EntregaResultados1, EntregaResultados2, EntregaResultados3, EntregaResultados4, EntregaResultados5, fecha, Comentario, IdHistoriaClinica) " +
                             "Values('" + EntConclusiones.ConclusionEtimologico + "','" + EntConclusiones.ConclusionNosologico + "','" + EntConclusiones.ConclusionClinico + "', " +
                             " '" + EntConclusiones.ConclusionOtros + "'," + EntConclusiones.ResultadosCompatibilidadHistoriaClinica.IdCatResultadosCompatibilidadHistoriaClinica + ", " +
                             " " + EntConclusiones.CaracteristicasCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica + "," + EntConclusiones.GradoSalud.IdCatGradoSalud + "," + EntConclusiones.GradoSaludPorDiagnostico.IdCatGradoSaludPorDiagnostico + ", " +
                             " '" + EntConclusiones.PronosticoVida + "','" + EntConclusiones.PronosticoFuncion + "','" + EntConclusiones.PronosticoTrabajo + "','" + EntConclusiones.ObservacionesEspeciales + "', " +
                             " " + EntConclusiones.IdEmpleado + ",'" + EntConclusiones.EntregaResultados1 + "', '" + EntConclusiones.EntregaResultados2 + "','" + EntConclusiones.EntregaResultados3 + "', '" + EntConclusiones.EntregaResultados4 + "', '" + EntConclusiones.EntregaResultados5 + "','" + EntConclusiones.Fecha.Date.ToShortDateString() + "','" + EntConclusiones.Comentario + "', " + EntConclusiones.IdHistoriaClinica + ")");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    LineasAfectadas = com.ExecuteNonQuery();

                    if (LineasAfectadas != 0)
                    {
                        IdHistoriaClinica = GeIdHistoriaClinicaDat(EntConclusiones.IdEmpleado);
                        EntHistoriaClinica ConsultaHIstoria = ObtenerHistiaClinica(IdHistoriaClinica);
                        LineasAfectadas = AltaBitacoraHistoriaClinica(ConsultaHIstoria.IdHistoriaClinica, ConsultaHIstoria.Staff.IdEmpleado);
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
        public int UpdateConclusiones(EntConclusionesHistoriaClinica EntConclusiones)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    int LineasAfectadas = 0;
                    int InserConlcusiones = 0;
                    Query.Append("update tb_ConclusionesHistoriaClinica set ConclusionEtimologico='" + EntConclusiones.ConclusionEtimologico + "',ConclusionNosologico='" + EntConclusiones.ConclusionNosologico + "',ConclusionClinico = '" + EntConclusiones.ConclusionClinico + "',ConclusionOtros='" + EntConclusiones.ConclusionOtros + "', " +
                             "IdCatResultadosCompatibilidadHistoriaClinica=" + EntConclusiones.ResultadosCompatibilidadHistoriaClinica.IdCatResultadosCompatibilidadHistoriaClinica + ", IdCatCaracteristicasCompatibilidad=" + EntConclusiones.CaracteristicasCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica + ", " +
                             " IdCatGradoSalud= " + EntConclusiones.GradoSalud.IdCatGradoSalud + ", IdCatGradoSaludPorDiagnostico= " + EntConclusiones.GradoSaludPorDiagnostico.IdCatGradoSaludPorDiagnostico + ", " +
                             "PronosticoVida='" + EntConclusiones.PronosticoVida + "', PronosticoFuncion='" + EntConclusiones.PronosticoFuncion + "', PronosticoTrabajo='" + EntConclusiones.PronosticoTrabajo + "', ObservacionesEspeciales='" + EntConclusiones.ObservacionesEspeciales + "', " +
                             " EntregaResultados1='" + EntConclusiones.EntregaResultados1 + "', EntregaResultados2= '" + EntConclusiones.EntregaResultados2 + "', EntregaResultados3='" + EntConclusiones.EntregaResultados3 + "', EntregaResultados4='" + EntConclusiones.EntregaResultados4 + "', EntregaResultados5='" + EntConclusiones.EntregaResultados5 + "',  Comentario='" + EntConclusiones.Comentario + "' " +
                             "where IdHistoriaClinica=" + EntConclusiones.IdHistoriaClinica + " ");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    LineasAfectadas = com.ExecuteNonQuery();

                    if (LineasAfectadas != 0)
                    {
                        InserConlcusiones = GeIdHistoriaClinicaDat(EntConclusiones.IdEmpleado);
                        EntHistoriaClinica ConsultaHIstoria = ObtenerHistiaClinica(InserConlcusiones);
                        LineasAfectadas = AltaBitacoraHistoriaClinica(ConsultaHIstoria.IdHistoriaClinica, ConsultaHIstoria.Staff.IdEmpleado);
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
        private DataTable ObtnerIdHistoriaClinica(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select Max(IdHistoriaClinica) IdHistoriaClinica from tb_HistoriaClinica where IdEmpleado= " + IdEmpleado + " ");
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
        public int GeIdHistoriaClinicaDat(int IdEmpleado)
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtnerIdHistoriaClinica(IdEmpleado);
                int IdHistoriaClinica = 0;

                IdHistoriaClinica = Convert.ToInt32(dt.Rows[0]["IdHistoriaClinica"]);

                return IdHistoriaClinica;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public DataTable ObtenerDatosHistoria(int IdHistoriaClinica)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdHistoriaClinica,IdEmpleado,IdStaff from tb_HistoriaClinica where IdHistoriaClinica=" + IdHistoriaClinica + "");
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
        public EntHistoriaClinica ObtenerHistiaClinica(int IdHistoriaClinica)
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerDatosHistoria(IdHistoriaClinica);
                EntHistoriaClinica Hist = new EntHistoriaClinica();
                foreach (DataRow dr in dt.Rows)
                {
                    Hist.IdHistoriaClinica = Convert.ToInt32(dr["IdHistoriaClinica"]);
                    Hist.IdEmpleado = dr["IdEmpleado"].ToString();
                    Hist.Staff = new EntEmpleado();
                    Hist.Staff.IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]);
                }
                return Hist;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public int AltaBitacoraHistoriaClinica(int IdEvolucionMedica, int IdMedico)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    int LineasAfectadas = 0;
                    Query.Append("insert into tb_BitacoraHistoriaClinica( IdHistoriaClinica,IdStaff,FechaModificacion )" +
                             " values(" + IdEvolucionMedica + ", " + IdMedico + ", CONVERT(datetime,GETDATE(),121))");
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