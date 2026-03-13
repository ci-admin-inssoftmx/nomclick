using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatExploracionFisica
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public DataTable CatExplocaionA()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdCatExploracionFisica,DescCatExploracionFisica from tb_CatExploracionFisica");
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
        public DataTable CatExploracionOjos()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdCatExploracionFisicaOjos, DescCatExploracionFisicaOjos from tb_CatExploracionFisicaOjos");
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
        public List<EntCatExploracionFisicas> ListaCatExplaracion()
        {
            try
            {
                DataTable dt = new DataTable();
                dt = CatExplocaionA();
                List<EntCatExploracionFisicas> CatExplaracion = new List<EntCatExploracionFisicas>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatExploracionFisicas catFisico = new EntCatExploracionFisicas();

                    catFisico.IdCatExploracionFisica = Convert.ToInt32(dr["IdCatExploracionFisica"]);
                    catFisico.DescCatExploracionFisica = (dr["DescCatExploracionFisica"].ToString());

                    CatExplaracion.Add(catFisico);
                }
                return CatExplaracion;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public List<EntCatExploracionFisicaOjos> ListaCatExplaracionOjos()
        {
            try
            {
                DataTable dt = new DataTable();
                dt = CatExploracionOjos();
                List<EntCatExploracionFisicaOjos> CatExplaracion = new List<EntCatExploracionFisicaOjos>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatExploracionFisicaOjos catFisico = new EntCatExploracionFisicaOjos();

                    catFisico.IdCatExploracionFisicaOjos = Convert.ToInt32(dr["IdCatExploracionFisicaOjos"]);
                    catFisico.DescCatExploracionFisicaOjos = (dr["DescCatExploracionFisicaOjos"].ToString());

                    CatExplaracion.Add(catFisico);
                }
                return CatExplaracion;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable DatosExplocaionA(int IdEmpleado, string Fecha)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select Peso ,Talla, IMC , TA,FC,FR , Temperatura,Soa2,EvaluacionIshihara from tb_ExploracionFisicaA " +
                                  "where IdEmpleado = " + IdEmpleado + " and Fecha = '" + Fecha + "'");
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
        public EntExploracionFisicaA ListaExplaracionaA(int IdEmpleado, string Fecha)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = DatosExplocaionA(IdEmpleado, Fecha);

                EntPreLlenado entPreLlenado = new EntPreLlenado();
                entPreLlenado = new DatPonderacionEmpleado().ObtenerPreLlenadoInformacion(IdEmpleado);
                EntExploracionFisicaA catFisico = new EntExploracionFisicaA();
                foreach (DataRow dr in dt.Rows)
                {
                    //catFisico.Peso = Convert.ToDecimal(dr["Peso"]);
                    //catFisico.Talla = Convert.ToDecimal(dr["Talla"]);
                    //catFisico.IMC = dr["IMC"].ToString();
                    catFisico.Peso = (entPreLlenado.Peso != null) ? Convert.ToDecimal(entPreLlenado.Peso):0;

            

                    catFisico.Talla = (entPreLlenado.Talla != null) ? Convert.ToDecimal(entPreLlenado.Talla): 0;
                    catFisico.IMC = (entPreLlenado.IMC != null) ? entPreLlenado.IMC.ToString(): "";
                    catFisico.TA = dr["TA"].ToString();
                    catFisico.FC = dr["FC"].ToString();
                    catFisico.FR = dr["FR"].ToString();
                    catFisico.Temperatura = dr["Temperatura"].ToString();
                    catFisico.Sao2 = dr["Soa2"].ToString();
                    catFisico.EvaluacionIshihara = dr["EvaluacionIshihara"].ToString();

                }
                return catFisico;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public DataTable DatosExplocaionB(int IdEmpleado, string Fecha)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select CatFisica.IdCatExploracionFisica,CatFisica.DescCatExploracionFisica,Fisica.Hallazgos,Fisica.Observaciones from tb_ExploracionFisicaB as Fisica " +
                                 "inner Join tb_CatExploracionFisica as CatFisica on Fisica.IdCatExploracionFisica = CatFisica.IdCatExploracionFisica " +
                                 "where Fisica.IdEmpleado = " + IdEmpleado + " and Fisica.Fecha = '" + Fecha + "'");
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
        public List<EntExploracionFisicaB> ListaExplaracionaB(int IdEmpleado, string Fecha)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = DatosExplocaionB(IdEmpleado, Fecha);
                List<EntExploracionFisicaB> CatExplaracion = new List<EntExploracionFisicaB>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntExploracionFisicaB catFisicoB = new EntExploracionFisicaB();

                    catFisicoB.ExplaracionB = new EntCatExploracionFisicas();
                    catFisicoB.ExplaracionB.IdCatExploracionFisica = Convert.ToInt32(dr["IdCatExploracionFisica"]);
                    catFisicoB.ExplaracionB.DescCatExploracionFisica = dr["DescCatExploracionFisica"].ToString();
                    catFisicoB.Hallazgos = dr["Hallazgos"].ToString();
                    catFisicoB.Observaciones = dr["Observaciones"].ToString();
                    CatExplaracion.Add(catFisicoB);
                }

                return CatExplaracion;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public DataTable DatosOjos(int IdEmpleado, string Fecha)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select CatOjos.IdCatExploracionFisicaOjos,CatOjos.DescCatExploracionFisicaOjos ,SinLentes,Corregido,CampoVisual,Vcromatica from tb_ExploracionFisicaOjos as Ojos " +
                                 "inner Join tb_CatExploracionFisicaOjos as CatOjos on Ojos.IdCatExploracionFisicaOjos = CatOjos.IdCatExploracionFisicaOjos " +
                                  "where IdEmpleado = " + IdEmpleado + " and Fecha = '" + Fecha + "'");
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

        public List<EntExploracionFisicaOjos> ListaExplaracionaOjos(int IdEmpleado, string Fecha)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = DatosOjos(IdEmpleado, Fecha);
                List<EntExploracionFisicaOjos> CatExplaracion = new List<EntExploracionFisicaOjos>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntExploracionFisicaOjos catFisicoOjos = new EntExploracionFisicaOjos();

                    catFisicoOjos.ExploracionOjos = new EntCatExploracionFisicaOjos();
                    catFisicoOjos.ExploracionOjos.IdCatExploracionFisicaOjos = Convert.ToInt32(dr["IdCatExploracionFisicaOjos"]);
                    catFisicoOjos.ExploracionOjos.DescCatExploracionFisicaOjos = dr["DescCatExploracionFisicaOjos"].ToString();
                    catFisicoOjos.SinLentes = dr["SinLentes"].ToString();
                    catFisicoOjos.Corregido = dr["Corregido"].ToString();
                    catFisicoOjos.CampoVisual = dr["CampoVisual"].ToString();
                    catFisicoOjos.Vcromatica = dr["Vcromatica"].ToString();
                    CatExplaracion.Add(catFisicoOjos);
                }
                return CatExplaracion;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public int UpdateExplaracionA(EntExploracionFisicaA ExperienciaA)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserExpA = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append("update tb_ExploracionFisicaA set Peso=" + ExperienciaA.Peso + ",Talla=" + ExperienciaA.Talla + ",IMC='" + ExperienciaA.IMC + "',TA='" + ExperienciaA.TA + "',FC='" + ExperienciaA.FC + "', " +
                                 "FR='" + ExperienciaA.FR + "',Temperatura='" + ExperienciaA.Temperatura + "',Soa2='" + ExperienciaA.Sao2 + "',EvaluacionIshihara='" + ExperienciaA.EvaluacionIshihara + "' " +
                                           "Where IdEmpleado=" + ExperienciaA.IdEmpleado + " and Fecha='" + ExperienciaA.Fecha.ToShortDateString() + "'");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    InserExpA = com.ExecuteNonQuery();

                    return InserExpA;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public int UpdateExplaracionB(List<EntExploracionFisicaB> ExploracionB)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserExpA = 0;
                    foreach (EntExploracionFisicaB ExpB in ExploracionB)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("update tb_ExploracionFisicaB set Hallazgos='" + ExpB.Hallazgos + "',Observaciones='" + ExpB.Observaciones + "'  " +
                                         " where IdEmpleado=" + ExpB.IdEmpleado + " and Fecha='" + ExpB.Fecha.ToShortDateString() + "' and IdCatExploracionFisica=" + ExpB.ExplaracionB.IdCatExploracionFisica + "");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        InserExpA = com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return InserExpA;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public int updateExploOjos(List<EntExploracionFisicaOjos> lstOjos)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int ExpOjos = 0;
                    foreach (EntExploracionFisicaOjos ExpoOjos in lstOjos)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("Update tb_ExploracionFisicaOjos set " +
                        "Miopia='" + ExpoOjos.Miopia + "',SinLentes='" + ExpoOjos.SinLentes + "',Corregido='" + ExpoOjos.Corregido + "'," + "CampoVisual='" + ExpoOjos.CampoVisual + "'," +
                        "Vcromatica='" + ExpoOjos.Vcromatica + "' " +
                               "where IdEmpleado=" + ExpoOjos.IdEmpleado + " and Fecha='" + ExpoOjos.Fecha.ToShortDateString() + "'  and  IdCatExploracionFisicaOjos=" + ExpoOjos.ExploracionOjos.IdCatExploracionFisicaOjos + "");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        ExpOjos = com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return ExpOjos;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int InsertExplaracionA(EntExploracionFisicaA ExperienciaA)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    int InserExpA = 0;
                    Query.Append("insert into tb_ExploracionFisicaA (Peso,Talla,IMC,TA,FC,FR,Temperatura,IdEmpleado,Fecha,Soa2,EvaluacionIshihara) " +
                                 "Values(" + ExperienciaA.Peso + "," + ExperienciaA.Talla + ",'" + ExperienciaA.IMC + "','" + ExperienciaA.TA + "','" + ExperienciaA.FC + "','" + ExperienciaA.FR + "','" + ExperienciaA.Temperatura + "'," + ExperienciaA.IdEmpleado + ",'" + ExperienciaA.Fecha.Date.ToShortDateString() + "','" + ExperienciaA.Sao2 + "','" + ExperienciaA.EvaluacionIshihara + "')");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    InserExpA = com.ExecuteNonQuery();

                    return InserExpA;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int InsertExplaracionB(List<EntExploracionFisicaB> ExploracionB)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserExpA = 0;
                    foreach (EntExploracionFisicaB ExpB in ExploracionB)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("insert into tb_ExploracionFisicaB (IdCatExploracionFisica,Hallazgos,Observaciones,IdEmpleado,Fecha) " +
                                      "values(" + ExpB.ExplaracionB.IdCatExploracionFisica + ",'" + ExpB.Hallazgos + "','" + ExpB.Observaciones + "'," + ExpB.IdEmpleado + ",'" + ExpB.Fecha.Date.ToShortDateString() + "')");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        InserExpA = com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return InserExpA;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int InsertExploOjos(List<EntExploracionFisicaOjos> lstOjos)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int ExpOjos = 0;
                    foreach (EntExploracionFisicaOjos ExpoOjos in lstOjos)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("Insert into tb_ExploracionFisicaOjos (IdCatExploracionFisicaOjos,SinLentes,Corregido,CampoVisual,Vcromatica,IdEmpleado,Fecha) " +
                                     "Values(" + ExpoOjos.ExploracionOjos.IdCatExploracionFisicaOjos + ",'" + ExpoOjos.SinLentes + "'," +
                                     "'" + ExpoOjos.Corregido + "','" + ExpoOjos.CampoVisual + "','" + ExpoOjos.Vcromatica + "'," + ExpoOjos.IdEmpleado + ", " +
                                     "'" + ExpoOjos.Fecha.Date.ToShortDateString() + "')");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        ExpOjos = com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return ExpOjos;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        #region Consulta Nutricional
        public DataTable ValidarCampodeFecha(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();

                    Query.Append("select top 1 Fecha from tb_ExploracionFisicaA where IdEmpleado= " + IdEmpleado + " order by Fecha desc");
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

        public EntExploracionFisicaA EntFecha(int IdEmpleado)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ValidarCampodeFecha(IdEmpleado);
                EntExploracionFisicaA fisica = new EntExploracionFisicaA();
                foreach (DataRow dr in dt.Rows)
                {
                    fisica.Fecha = Convert.ToDateTime(dr["Fecha"]);
                    fisica.FechaStr = fisica.Fecha.ToString("dd/MM/yyyy");
                }
                return fisica;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public DataTable ConsultaNutricionalDate(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();

                    Query.Append("select Expo.IdExploracionFisicaA ,Empleado.NoColaborador, Expo.IdEmpleado ,Expo.PesoActual,Expo.Talla,Expo.IMC,Expo.Fecha,dbo.decryptValue(Empleado.Edad) as Edad, dbo.decryptValue(Empleado.ApellidoPaterno) as ApellidoPaterno, " +
                                 "dbo.decryptValue(Empleado.ApellidoMaterno) as ApellidoMaterno, dbo.decryptValue(Empleado.Nombres) as Nombres " +
                                 "from tb_ExploracionFisicaA as Expo " +
                                 "inner join tb_Empleados as Empleado on Expo.IdEmpleado = Empleado.IdEmpleado " +
                                  "where Empleado.IdEmpleado =" + IdEmpleado + " order by Expo.Fecha desc");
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

        public List<EntExploracionFisicaA> ListaConsultaNutricional(int IdEmpleado)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ConsultaNutricionalDate(IdEmpleado);
                List<EntExploracionFisicaA> lstHistoria = new List<EntExploracionFisicaA>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntExploracionFisicaA fisica = new EntExploracionFisicaA();
                    fisica.IdExploracionFisicaA = Convert.ToInt32(dr["IdExploracionFisicaA"]);
                    fisica.PesoActual = string.IsNullOrEmpty(dr["PesoActual"].ToString()) ? 0 : Convert.ToDecimal(dr["PesoActual"]);
                    fisica.Talla = string.IsNullOrEmpty(dr["Talla"].ToString()) ? 0 : Convert.ToDecimal(dr["Talla"]);
                    fisica.IMC = dr["IMC"].ToString();
                    fisica.Fecha = Convert.ToDateTime(dr["Fecha"]).Date;
                    fisica.FechaStr = fisica.Fecha.ToString("dd/MM/yyyy");
                    fisica.Empleado = new EntEmpleado();
                    fisica.Empleado.IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]);
                    fisica.Empleado.NoColaborador = dr["NoColaborador"].ToString();
                    fisica.Empleado.Edad = Convert.ToInt32(dr["Edad"]);
                    fisica.Empleado.ApellidoPaterno = dr["ApellidoPaterno"].ToString();
                    fisica.Empleado.ApellidoMaterno = dr["ApellidoMaterno"].ToString();
                    fisica.Empleado.Nombres = dr["Nombres"].ToString();
                    lstHistoria.Add(fisica);
                }
                return lstHistoria;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable DatosPliconometria(int IdEmpleado, string Fecha)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();

                    Query.Append("select PliegueSubescapular,PliegueTriceps,PliegueBiceps,Plieguesupraileaco,MetabolismoBasal,ObservacionesPlicometria " +
                                 "from tb_Plicometria " +
                                 "where IdEmpleado =" + IdEmpleado + " and FechaPlicometria='" + Fecha + "' ");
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

        public EntPlicometria DatosPlicometria(int IdEmpleado, string Fecha)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = DatosPliconometria(IdEmpleado, Fecha);
                EntPlicometria Plico = new EntPlicometria();
                foreach (DataRow dr in dt.Rows)
                {
                    Plico.PliegueSubescapular = Convert.ToDecimal(dr["PliegueSubescapular"]);
                    Plico.PliegueTriceps = Convert.ToDecimal(dr["PliegueTriceps"]);
                    Plico.PliegueBiceps = Convert.ToDecimal(dr["PliegueBiceps"]);
                    Plico.Plieguesupraileaco = Convert.ToDecimal(dr["Plieguesupraileaco"]);
                    Plico.MetabolismoBasal = Convert.ToDecimal(dr["MetabolismoBasal"]);
                    Plico.ObservacionesPlicometria = dr["ObservacionesPlicometria"].ToString();
                }

                return Plico;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable DatosExpo(int IdConsulta)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select Peso, Talla, IMC, IdEmpleado, Fecha, PesoActual, PesoMeta, PesoMaximo, PesoMinimo, PesoIdeal, GrasaPorcentaje, GrasaKg, " +
                                 "GrasaViceral, MusculoPorcentaje, MusculoKg, CircunferenciaCintura, CircunferenciaCadera, IndiceCintura_Cadera, MetasObjetivos " +
                                 "from tb_ExploracionFisicaA " +
                                 "where IdExploracionFisicaA=" + IdConsulta + " ");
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

        public EntExploracionFisicaA DatosExposicion(int IdConsulta)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = DatosExpo(IdConsulta);
                EntExploracionFisicaA Expo = new EntExploracionFisicaA();
                foreach (DataRow dr in dt.Rows)
                {
                    Expo.Peso = string.IsNullOrEmpty(dr["Peso"].ToString()) ? 0 : Convert.ToDecimal(dr["Peso"]);
                    Expo.Talla = string.IsNullOrEmpty(dr["Talla"].ToString()) ? 0 : Convert.ToDecimal(dr["Talla"]);
                    Expo.IMC = dr["IMC"].ToString();
                    Expo.Empleado = new EntEmpleado();
                    Expo.Empleado.IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]);
                    Expo.Fecha = Convert.ToDateTime(dr["Fecha"]);
                    Expo.FechaStr = Expo.Fecha.ToString("dd/MM/yyyy");
                    Expo.PesoActual = string.IsNullOrEmpty(dr["PesoActual"].ToString()) ? 0 : Convert.ToDecimal(dr["PesoActual"]);
                    Expo.PesoMeta = string.IsNullOrEmpty(dr["PesoMeta"].ToString()) ? 0 : Convert.ToDecimal(dr["PesoMeta"]);
                    Expo.PesoMaximo = string.IsNullOrEmpty(dr["PesoMaximo"].ToString()) ? 0 : Convert.ToDecimal(dr["PesoMaximo"]);
                    Expo.PesoMinimo = string.IsNullOrEmpty(dr["PesoMinimo"].ToString()) ? 0 : Convert.ToDecimal(dr["PesoMinimo"]);
                    Expo.PesoIdeal = string.IsNullOrEmpty(dr["PesoIdeal"].ToString()) ? 0 : Convert.ToDecimal(dr["PesoIdeal"]);
                    Expo.Grasaporcentaje = string.IsNullOrEmpty(dr["GrasaPorcentaje"].ToString()) ? 0 : Convert.ToDecimal(dr["GrasaPorcentaje"]);
                    Expo.GrasaKg = string.IsNullOrEmpty(dr["GrasaKg"].ToString()) ? 0 : Convert.ToDecimal(dr["GrasaKg"]);
                    Expo.GrasaViceral = string.IsNullOrEmpty(dr["GrasaViceral"].ToString()) ? 0 : Convert.ToDecimal(dr["GrasaViceral"]);
                    Expo.Musculoporcentaje = string.IsNullOrEmpty(dr["MusculoPorcentaje"].ToString()) ? 0 : Convert.ToDecimal(dr["MusculoPorcentaje"]);
                    Expo.MusculoKg = string.IsNullOrEmpty(dr["MusculoKg"].ToString()) ? 0 : Convert.ToDecimal(dr["MusculoKg"]);
                    Expo.CincunferenciaCintura = string.IsNullOrEmpty(dr["CircunferenciaCintura"].ToString()) ? 0 : Convert.ToDecimal(dr["CircunferenciaCintura"]);
                    Expo.CincunferenciaCadera = string.IsNullOrEmpty(dr["CircunferenciaCadera"].ToString()) ? 0 : Convert.ToDecimal(dr["CircunferenciaCadera"]);
                    Expo.IndeciceCinturaCadera = string.IsNullOrEmpty(dr["IndiceCintura_Cadera"].ToString()) ? 0 : Convert.ToDecimal(dr["IndiceCintura_Cadera"]);
                    Expo.MetasyObjetivos = dr["MetasObjetivos"].ToString();
                }
                return Expo;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public int InsertarConsultaNutricional(EntExploracionFisicaA consultaMedica, EntPlicometria Plicometria)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_InsertConsultaNutricional", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@IdEmpleado", consultaMedica.IdEmpleado);
                    com.Parameters.AddWithValue("@Fecha", consultaMedica.Fecha);
                    com.Parameters.AddWithValue("@Peso", consultaMedica.Peso);
                    com.Parameters.AddWithValue("@Talla", consultaMedica.Talla);
                    com.Parameters.AddWithValue("@IMC", consultaMedica.IMC);
                    com.Parameters.AddWithValue("@PesoActual", consultaMedica.PesoActual);
                    com.Parameters.AddWithValue("@PesoMeta", consultaMedica.PesoMeta);
                    com.Parameters.AddWithValue("@PesoMaximo", consultaMedica.PesoMaximo);
                    com.Parameters.AddWithValue("@PesoMinimo", consultaMedica.PesoMinimo);
                    com.Parameters.AddWithValue("@PesoIdeal", consultaMedica.PesoIdeal);
                    com.Parameters.AddWithValue("@Grasaporcentaje", consultaMedica.Grasaporcentaje);
                    com.Parameters.AddWithValue("@GrasaKg", consultaMedica.GrasaKg);
                    com.Parameters.AddWithValue("@GrasaViceral", consultaMedica.GrasaViceral);
                    com.Parameters.AddWithValue("@Musculoporcentaje", consultaMedica.Musculoporcentaje);
                    com.Parameters.AddWithValue("@Musculokg", consultaMedica.MusculoKg);
                    com.Parameters.AddWithValue("@CincunferenciaCintura", consultaMedica.CincunferenciaCintura);
                    com.Parameters.AddWithValue("@CincunferenciaCadera", consultaMedica.CincunferenciaCadera);
                    com.Parameters.AddWithValue("@IndiceCinturaCadera", consultaMedica.IndeciceCinturaCadera);
                    com.Parameters.AddWithValue("@MetasObjs", consultaMedica.MetasyObjetivos);
                    //Plicometria
                    com.Parameters.AddWithValue("@PliegueSubescapular", Plicometria.PliegueSubescapular);
                    com.Parameters.AddWithValue("@PliegueTriceps", Plicometria.PliegueTriceps);
                    com.Parameters.AddWithValue("@PliegueBiceps", Plicometria.PliegueBiceps);
                    com.Parameters.AddWithValue("@Plieguesupraileaco", Plicometria.Plieguesupraileaco);
                    com.Parameters.AddWithValue("@MetabolismoBasal", Plicometria.MetabolismoBasal);
                    com.Parameters.AddWithValue("@ObservacionesPlicometria", Plicometria.ObservacionesPlicometria);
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
        public int UpdateConsultaNutricional(EntExploracionFisicaA consultaMedica, EntPlicometria Plicometria, string IdEmpleado, string Fecha, string Consulta)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_UpdateConsultaNutricional", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@IdEmpleado", IdEmpleado);
                    com.Parameters.AddWithValue("@Fecha", consultaMedica.Fecha);
                    com.Parameters.AddWithValue("@Peso", consultaMedica.Peso);
                    com.Parameters.AddWithValue("@Talla", consultaMedica.Talla);
                    com.Parameters.AddWithValue("@IMC", consultaMedica.IMC);
                    com.Parameters.AddWithValue("@PesoActual", consultaMedica.PesoActual);
                    com.Parameters.AddWithValue("@PesoMeta", consultaMedica.PesoMeta);
                    com.Parameters.AddWithValue("@PesoMaximo", consultaMedica.PesoMaximo);
                    com.Parameters.AddWithValue("@PesoMinimo", consultaMedica.PesoMinimo);
                    com.Parameters.AddWithValue("@PesoIdeal", consultaMedica.PesoIdeal);
                    com.Parameters.AddWithValue("@Grasaporcentaje", consultaMedica.Grasaporcentaje);
                    com.Parameters.AddWithValue("@GrasaKg", consultaMedica.GrasaKg);
                    com.Parameters.AddWithValue("@GrasaViceral", consultaMedica.GrasaViceral);
                    com.Parameters.AddWithValue("@Musculoporcentaje", consultaMedica.Musculoporcentaje);
                    com.Parameters.AddWithValue("@Musculokg", consultaMedica.MusculoKg);
                    com.Parameters.AddWithValue("@CincunferenciaCintura", consultaMedica.CincunferenciaCintura);
                    com.Parameters.AddWithValue("@CincunferenciaCadera", consultaMedica.CincunferenciaCadera);
                    com.Parameters.AddWithValue("@IndiceCinturaCadera", consultaMedica.IndeciceCinturaCadera);
                    com.Parameters.AddWithValue("@MetasObjs", consultaMedica.MetasyObjetivos);
                    com.Parameters.AddWithValue("@Consulta", Consulta);
                    com.Parameters.AddWithValue("@FechaMod", Fecha);
                    //Plicometria
                    com.Parameters.AddWithValue("@PliegueSubescapular", Plicometria.PliegueSubescapular);
                    com.Parameters.AddWithValue("@PliegueTriceps", Plicometria.PliegueTriceps);
                    com.Parameters.AddWithValue("@PliegueBiceps", Plicometria.PliegueBiceps);
                    com.Parameters.AddWithValue("@Plieguesupraileaco", Plicometria.Plieguesupraileaco);
                    com.Parameters.AddWithValue("@MetabolismoBasal", Plicometria.MetabolismoBasal);
                    com.Parameters.AddWithValue("@ObservacionesPlicometria", Plicometria.ObservacionesPlicometria);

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

        #endregion


        #region MODULO MEDICIONES 

        private DataTable cargarPesoTallaSiExisteTable(EntEmpleado Empleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append($@"SELECT Emp.NoColaborador, Emp.IdEmpleado, Fis.Peso, Fis.Talla, Fis.PesoActual, Fis.CircunferenciaCintura
                    FROM tb_Empleados Emp INNER JOIN tb_ExploracionFisicaA Fis ON Emp.IdEmpleado = Fis.IdEmpleado WHERE
                     Emp.NoColaborador = '{Empleado.noColaborador}' and Emp.IdEmpleado = {Empleado.IdEmpleado}  AND Fis.Fecha =
                    (SELECT MAX(Fecha) FROM tb_ExploracionFisicaA WHERE IdEmpleado = {Empleado.IdEmpleado})");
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

        public EntExploracionFisicaA getPesoTalla(int idEmpleado)
        {
            try
            {
                EntExploracionFisicaA exploracionFisicaA = new EntExploracionFisicaA();
                DataTable dt = new DataTable();
                dt = obtenerRegistroAnterior(idEmpleado);
                foreach (DataRow dr in dt.Rows)
                {
                    exploracionFisicaA.IdExploracionFisicaA = Convert.ToInt32(dr["IdExploracionFisicaA"]);
                    exploracionFisicaA.Fecha = Convert.ToDateTime(dr["Fecha"]);
                    exploracionFisicaA.FechaStr = exploracionFisicaA.Fecha.ToString("dd/MM/yyyy");
                    exploracionFisicaA.Peso = Convert.ToDecimal(dr["Peso"]);
                    exploracionFisicaA.Talla = Convert.ToDecimal(dr["Talla"]);
                    exploracionFisicaA.IMC = Convert.ToString(dr["IMC"]);
                    exploracionFisicaA.CincunferenciaCintura = Convert.ToDecimal(dr["CircunferenciaCintura"] == DBNull.Value ? 0.0 : dr["CircunferenciaCintura"]);
                }

                return exploracionFisicaA;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public EntExploracionFisicaA cargarPesoTallaSiExiste(EntEmpleado Empleado)
        {
            try
            {
                EntExploracionFisicaA Exploracion = new EntExploracionFisicaA();
                DataTable dt = new DataTable();
                dt = cargarPesoTallaSiExisteTable(Empleado);

                foreach (DataRow dr in dt.Rows)
                {
                    Exploracion.Peso = Convert.ToDecimal(dr["Peso"]);
                    Exploracion.Talla = Convert.ToDecimal(dr["Talla"]);
                    Exploracion.PesoActual = dr["PesoActual"].ToString() != "" ? Convert.ToDecimal(dr["PesoActual"]) : Convert.ToDecimal(0);
                    Exploracion.CincunferenciaCintura = dr["CircunferenciaCintura"].ToString() != "" ?
                        Convert.ToDecimal(dr["CircunferenciaCintura"]) : Convert.ToDecimal(0);
                }

                return Exploracion;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable obtenerRegistroExploracionFisicaA(int idEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("Select 1 as existe From tb_ExploracionFisicaA Where IdEmpleado= " + idEmpleado + " and Fecha = '" + DateTime.Now.ToShortDateString() + "'");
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

        public bool existeRegistroEnExploracionFisicaA(int idEmpleado)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = obtenerRegistroExploracionFisicaA(idEmpleado);

                if (dt.Rows.Count == 0)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int actualizarTallaPeso(string cintura, string imc, string peso, string talla, int idExploracionFisica)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    int LineasAfectadas = 0;
                    Query.Append("update tb_ExploracionFisicaA set CircunferenciaCintura = " + cintura + ", Peso =" + peso + ", PesoActual =" + peso + ", Talla='" + talla + " '," +
                        "IMC='" + imc + "'" +
                        " WHERE IdExploracionFisicaA = " + idExploracionFisica);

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

        public int insertarTallaPeso(string cintura, string imc, string peso, string talla, int idEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserExpA = 0;
                    EntExploracionFisicaA exploracionFisicaA = new EntExploracionFisicaA();
                    DataTable dt = new DataTable();
                    dt = obtenerRegistroAnterior(idEmpleado);

                    StringBuilder query = new StringBuilder();
                    if (dt.Rows.Count == 0)// si no trae resgistros solo se inserta informacion necesaria
                    {
                        query.Append("insert into tb_ExploracionFisicaA(Peso,Talla,IMC,TA,FC,FR, " +
                                 "Temperatura, IdEmpleado, Fecha, Soa2, EvaluacionIshihara, " +
                                 "PesoActual, PesoMeta, PesoMaximo, PesoMinimo, PesoIdeal, " +
                                 "GrasaPorcentaje, GrasaKg, GrasaViceral, MusculoPorcentaje, " +
                                 "MusculoKg, CircunferenciaCintura, CircunferenciaCadera, " +
                                 "IndiceCintura_Cadera, MetasObjetivos) " +
                                     "values(" + peso + "," + talla + ",'" + imc + "','','','',''," + idEmpleado + ",'" + DateTime.Now.ToShortDateString() + "','',''," + peso + ",null,null,null,null,null,null,null,null,null," + cintura + ",null,null,null)");
                    }
                    else // si trae registro se inserta informacion del registro y ademas se inserta los datos de mediciones
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            exploracionFisicaA.TA = Convert.ToString(dr["TA"]);
                            exploracionFisicaA.FC = Convert.ToString(dr["FC"]);
                            exploracionFisicaA.FR = Convert.ToString(dr["FR"]);
                            exploracionFisicaA.Temperatura = Convert.ToString(dr["Temperatura"]);
                            exploracionFisicaA.Sao2 = Convert.ToString(dr["Soa2"]);
                            exploracionFisicaA.EvaluacionIshihara = Convert.ToString(dr["EvaluacionIshihara"]);
                            exploracionFisicaA.PesoMeta = Convert.ToDecimal(dr["PesoMeta"] == DBNull.Value ? 0.0 : dr["PesoMeta"]);
                            exploracionFisicaA.PesoMaximo = Convert.ToDecimal(dr["PesoMaximo"] == DBNull.Value ? 0.0 : dr["PesoMaximo"]);
                            exploracionFisicaA.PesoMinimo = Convert.ToDecimal(dr["PesoMinimo"] == DBNull.Value ? 0.0 : dr["PesoMinimo"]);
                            exploracionFisicaA.PesoIdeal = Convert.ToDecimal(dr["PesoIdeal"] == DBNull.Value ? 0.0 : dr["PesoIdeal"]);
                            exploracionFisicaA.Grasaporcentaje = Convert.ToDecimal(dr["GrasaPorcentaje"] == DBNull.Value ? 0.0 : dr["GrasaPorcentaje"]);
                            exploracionFisicaA.GrasaKg = Convert.ToDecimal(dr["GrasaKg"] == DBNull.Value ? 0.0 : dr["GrasaKg"]);
                            exploracionFisicaA.GrasaViceral = Convert.ToDecimal(dr["GrasaViceral"] == DBNull.Value ? 0.0 : dr["GrasaViceral"]);
                            exploracionFisicaA.Musculoporcentaje = Convert.ToDecimal(dr["MusculoPorcentaje"] == DBNull.Value ? 0.0 : dr["MusculoPorcentaje"]);
                            exploracionFisicaA.MusculoKg = Convert.ToDecimal(dr["MusculoKg"] == DBNull.Value ? 0.0 : dr["MusculoKg"]);

                            exploracionFisicaA.CincunferenciaCadera = Convert.ToDecimal(dr["CircunferenciaCadera"] == DBNull.Value ? 0.0 : dr["CircunferenciaCadera"]);
                            exploracionFisicaA.IndeciceCinturaCadera = Convert.ToDecimal(dr["IndiceCintura_Cadera"] == DBNull.Value ? 0.0 : dr["IndiceCintura_Cadera"]);
                            exploracionFisicaA.MetasyObjetivos = Convert.ToString(dr["MetasObjetivos"]);
                        }
                        exploracionFisicaA.Peso = Convert.ToDecimal(peso);
                        exploracionFisicaA.PesoActual = Convert.ToDecimal(peso);
                        exploracionFisicaA.Talla = Convert.ToDecimal(talla);
                        exploracionFisicaA.IMC = Convert.ToString(imc);
                        exploracionFisicaA.IdEmpleado = Convert.ToInt32(idEmpleado);
                        exploracionFisicaA.CincunferenciaCintura = Convert.ToDecimal(cintura);
                        query.Append("insert into tb_ExploracionFisicaA(Peso,Talla,IMC, " +
                                                                    "TA,FC,FR, " +
                                                                    "Temperatura, IdEmpleado, Fecha, " +
                                                                    "Soa2, EvaluacionIshihara, PesoActual," +
                                                                    "PesoMeta, PesoMaximo, PesoMinimo, PesoIdeal, " +
                                                                    "GrasaPorcentaje, GrasaKg, GrasaViceral, MusculoPorcentaje, " +
                                                                    "MusculoKg, CircunferenciaCintura, CircunferenciaCadera, " +
                                                                    "IndiceCintura_Cadera, MetasObjetivos ) " +
                             " values(" + exploracionFisicaA.Peso + "," + exploracionFisicaA.Talla + ",'" + exploracionFisicaA.IMC +
                                 "','" + exploracionFisicaA.TA + "','" + exploracionFisicaA.FC + "','" + exploracionFisicaA.FR +
                                 "','" + exploracionFisicaA.Temperatura + "'," + exploracionFisicaA.IdEmpleado + ",'" + DateTime.Now.ToShortDateString() +
                                 "','" + exploracionFisicaA.Sao2 + "','" + exploracionFisicaA.EvaluacionIshihara + "'," + exploracionFisicaA.PesoActual +
                                 "," + exploracionFisicaA.PesoMeta + "," + exploracionFisicaA.PesoMaximo + "," + exploracionFisicaA.PesoMinimo + "," + exploracionFisicaA.PesoIdeal +
                                 "," + exploracionFisicaA.Grasaporcentaje + "," + exploracionFisicaA.GrasaKg + "," + exploracionFisicaA.GrasaViceral + "," + exploracionFisicaA.Musculoporcentaje +
                             "," + exploracionFisicaA.MusculoKg + "," + exploracionFisicaA.CincunferenciaCintura + "," + exploracionFisicaA.CincunferenciaCadera +
                             "," + exploracionFisicaA.IndeciceCinturaCadera + ",'" + exploracionFisicaA.MetasyObjetivos + "')");
                    }

                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    InserExpA = com.ExecuteNonQuery();

                    return InserExpA;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable obtenerRegistroAnterior(int idEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append($@"select top 1 * from tb_ExploracionFisicaA where IdEmpleado = " + idEmpleado + " and Fecha = (select max(Fecha) from tb_ExploracionFisicaA where IdEmpleado = " + idEmpleado + ")");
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
        #endregion
    }
}
