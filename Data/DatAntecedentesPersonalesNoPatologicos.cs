using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatAntecedentesPersonalesNoPatologicos 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public DataTable CatTabaquismo()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                StringBuilder Query = new StringBuilder();
                Query.Append("select IdCatTabaquismoFrecuencia, DesCatTabaquismoFrecuencia from tb_CatTabaquismoFrecuencia order by IdCatTabaquismoFrecuencia");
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
        public List<EntCatTabaquismoFrecuencia> lstCatTabaquismo()
        {
            DataTable dt = new DataTable();
            dt = CatTabaquismo();
            List<EntCatTabaquismoFrecuencia> lstCt = new List<EntCatTabaquismoFrecuencia>();
            foreach (DataRow dr in dt.Rows)
            {
                EntCatTabaquismoFrecuencia Tab = new EntCatTabaquismoFrecuencia();
                Tab.IdCatTabaquismoFrecuencia = Convert.ToInt32(dr["IdCatTabaquismoFrecuencia"]);
                Tab.DescCatTabaquismoFrecuencia = (dr["DesCatTabaquismoFrecuencia"].ToString());
                lstCt.Add(Tab);
            }
            return lstCt;
        }
        public DataTable CatTabaquismoAnosHabito()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                StringBuilder Query = new StringBuilder();
                Query.Append("select IdCatTabaquismoAñosHabito, DesCatTabaquismoAñosHabito from tb_CatTabaquismoAñosHabito order by IdCatTabaquismoAñosHabito");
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
        public List<EntCatTabaquismoAnosHabito> lstCatTabaquismoAnos()
        {
            DataTable dt = new DataTable();
            dt = CatTabaquismoAnosHabito();
            List<EntCatTabaquismoAnosHabito> lstCt = new List<EntCatTabaquismoAnosHabito>();
            foreach (DataRow dr in dt.Rows)
            {
                EntCatTabaquismoAnosHabito AnosHabitos = new EntCatTabaquismoAnosHabito();
                AnosHabitos.IdCatTabaquismoAnosHabito = Convert.ToInt32(dr["IdCatTabaquismoAñosHabito"]);
                AnosHabitos.DescCatTabaquismoAnosHabito = (dr["DesCatTabaquismoAñosHabito"].ToString());
                lstCt.Add(AnosHabitos);
            }
            return lstCt;
        }

        public DataTable CatTabaquismoExfumador()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                StringBuilder Query = new StringBuilder();
                Query.Append("select IdCatTabaquismoExfumador, DesCatTabaquismoExfumador from tb_CatTabaquismoExfumador order by IdCatTabaquismoExfumador");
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

        public List<EntCatTabaquismoExfumador> lstCatTabaquismoExfumador()
        {
            DataTable dt = new DataTable();
            dt = CatTabaquismoExfumador();
            List<EntCatTabaquismoExfumador> lstCt = new List<EntCatTabaquismoExfumador>();
            foreach (DataRow dr in dt.Rows)
            {
                EntCatTabaquismoExfumador Exfumador = new EntCatTabaquismoExfumador();
                Exfumador.IdCatTabaquismoExfumador = Convert.ToInt32(dr["IdCatTabaquismoExfumador"]);
                Exfumador.DescCatTabaquismoExfumador = (dr["DesCatTabaquismoExfumador"].ToString());
                lstCt.Add(Exfumador);
            }
            return lstCt;
        }

        public int InsertTipoSanguineo(EntAntecedentesPersonalesNoPatologicos insertNoPat)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserNoPat = 0;
                StringBuilder Query = new StringBuilder();
                Query.Append("insert into tb_AntecedentesPersonalesNoPatologicos (GrupoSanguineo, Transfusiones,IdEmpleado,Fecha) " +
                              "values('" + insertNoPat.GrupoSanguineo + "'," + Convert.ToInt32(insertNoPat.Transfusiones) + "," + insertNoPat.IdEmpleado + ",'" + insertNoPat.Fecha.Date.ToShortDateString() + "')");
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

        public int InsertTabaquismo(EntTabaquismo tabaquismo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserTab = 0;
                StringBuilder Query = new StringBuilder();
                Query.Append("INSERT INTO dbo.tb_Tabaquismo( Fuma ,IdCatTabaquismoFrecuencia ,FrecuenciaDescriba ,EdadInicio ,IdCatTabaquismoAñosHabito ,IdCatTabaquismoExfumador ,IdEmpleado ,Fecha,NumeroCigarrosDia,AniosHabito,IndiceTabaquico) " +
                                 "values( " + tabaquismo.Fuma + "  ,NULL ,  NULL ,   NULL , NULL ,  " + tabaquismo.CatTabaquismoExfumador.IdCatTabaquismoExfumador + " ,  " + tabaquismo.IdEmpleado + " , '" + tabaquismo.Fecha.ToShortDateString() + "' ," + tabaquismo.NumeroCigarrosDia + "," + tabaquismo.AniosHabito + "," + tabaquismo.IndiceTabaquico + "   )");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                InserTab = com.ExecuteNonQuery();

                    return InserTab;
            }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int InsertarAlcoholismo(EntAlcoholismo Alcoholismo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    int InserAlcho = 0;
                Query.Append("INSERT INTO tb_Alcoholismo (ConsumeBebidasAlcoholicas,Frecuencia,IdEmpleado,Fecha) " +
                             "Values(" + Convert.ToInt32(Alcoholismo.ConsumeBebidasAlcoholicas) + ",'" + Alcoholismo.Frecuencia + "'," + Alcoholismo.IdEmpleado + ",'" + Alcoholismo.Fecha.Date.ToShortDateString() + "')");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                InserAlcho = com.ExecuteNonQuery();

                    return InserAlcho;
            }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int InsertarDrogas(EntDrogasFarmacos Drogas)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    int InserAlcho = 0;
                Query.Append("insert into tb_DrogasFarmacos (ConsumaDrogasFarmacos,TipoDrogasFarmacos,TiempoDrogasFarmacos,IdEmpleado,Fecha) " +
                             "values(" + Convert.ToInt32(Drogas.ConsumaDrogasFarmacos) + ",'" + Drogas.TipoDrogasFarmacos + "','" + Drogas.TiempoDrogasFarmacos + "'," + Drogas.IdEmpleado + ",'" + Drogas.Fecha.Date.ToShortDateString() + "')");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                InserAlcho = com.ExecuteNonQuery();

                    return InserAlcho;
            }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int InsertarEjercicio(EntHabitosEjercicio Ejercicios)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
            StringBuilder Query = new StringBuilder();
            int InserAlcho = 0;
                Query.Append("insert into tb_HabitosEjercicio (RealizaEjercicio,cual,Frecuencia,IdEmpleado,Fecha) " +
                             "values(" + Convert.ToInt32(Ejercicios.RealizaEjercicio) + ",'" + Ejercicios.Cual + "','" + Ejercicios.Frecuencia + "'," + Ejercicios.IdEmpleado + ",'" + Ejercicios.Fecha.Date.ToShortDateString() + "')");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                InserAlcho = com.ExecuteNonQuery();

                    return InserAlcho;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int InsertarCatLesiones(EntCatLesionesMusculoEsqueleticas CatLesiones)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
            StringBuilder Query = new StringBuilder();
            int InserAlcho = 0;
                Query.Append("insert into tb_CatLesionesMusculoEsqueleticas (Deporte,Hogar,Trabajo,Viapublica,IdEmpleado,Fecha) " +
                             "Values(" + Convert.ToInt32(CatLesiones.Deporte) + "," + Convert.ToInt32(CatLesiones.Hogar) + "," + Convert.ToInt32(CatLesiones.Trabajo) + "," + Convert.ToInt32(CatLesiones.Viapublica) + "," + CatLesiones.IdEmpleado + ", '" + CatLesiones.Fecha.Date.ToShortDateString() + "')");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                InserAlcho = com.ExecuteNonQuery();

                    return InserAlcho;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public int InsertarLesiones(EntLesionesMusculoEsqueleticas Lesiones)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
            StringBuilder Query = new StringBuilder();
            int InserAlcho = 0;
                Query.Append("insert into tb_LesionesMusculoEsqueleticas (PadeceLesiones,IdTipoLesion,Observaciones,IdEmpleado,Fecha,secuelas) " +
                             "values(" + Lesiones.PadeceLesiones + "," + Lesiones.TipoLesiones.IdTipoLesion + ",'" + Lesiones.Observaciones + "'," + Lesiones.IdEmpleado + ",'" + Lesiones.Fecha.Date.ToShortDateString() + "','" + Lesiones.Secuelas + "')");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                InserAlcho = com.ExecuteNonQuery();

                    return InserAlcho;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable BuscarCatLes(int Empleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                StringBuilder Query = new StringBuilder();
                Query.Append("select IdTipoLesion,Deporte,hogar,Trabajo,Viapublica,IdEmpleado from tb_CatLesionesMusculoEsqueleticas where IdEmpleado =" + Empleado + "");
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

        public EntCatLesionesMusculoEsqueleticas BuscarCatLesionesPorId(int busEmpledo)
        {
            DataTable dt = new DataTable();
            dt = BuscarCatLes(busEmpledo);
            EntCatLesionesMusculoEsqueleticas EntCatLes = new EntCatLesionesMusculoEsqueleticas();
            foreach (DataRow dr in dt.Rows)
            {
                EntCatLes.IdTipoLesion = Convert.ToInt32(dr["IdTipoLesion"]);
                EntCatLes.Deporte = Convert.ToBoolean(dr["Deporte"]);
                EntCatLes.Hogar = Convert.ToBoolean(dr["Hogar"]);
                EntCatLes.Trabajo = Convert.ToBoolean(dr["Trabajo"]);
                EntCatLes.Viapublica = Convert.ToBoolean(dr["Viapublica"]);
                EntCatLes.IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]);
            }
            return EntCatLes;
        }

        public int InsertarGine(EntAntecedentesGinecoObstetricos GineObstreticios)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
            StringBuilder Query = new StringBuilder();
            int InserAlcho = 0;
                Query.Append("insert into tb_AntecedentesGinecoObstetricos (Menarquia,Ritmo,Dismenorrea,Incapacitante,Dias,FUR,Gestas,Partos,Cesareas,Abortos,Observaciones,IdEmpleado,Fecha) " +
                             "values('" + GineObstreticios.Menarquia + "','" + GineObstreticios.Ritmo + "','" + GineObstreticios.Dismenorrea + "','" + GineObstreticios.Incapacitante + "','" + GineObstreticios.Dias + "','" + GineObstreticios.FUR + "'," +
                             "'" + GineObstreticios.Gestas + "','" + GineObstreticios.Partos + "','" + GineObstreticios.Cesareas + "','" + GineObstreticios.Abortos + "','" + GineObstreticios.Observaciones + "','" + GineObstreticios.IdEmpleado + "','" + GineObstreticios.Fecha.Date.ToShortDateString() + "')");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                InserAlcho = com.ExecuteNonQuery();

                    return InserAlcho;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable DatosModif(int IdEmpelado, string Fecha)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                StringBuilder Query = new StringBuilder();
                Query.Append("select GrupoSanguineo,Transfusiones from tb_AntecedentesPersonalesNoPatologicos " +
                             "where IdEmpleado = " + IdEmpelado + " and Fecha = '" + Fecha + "'");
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


        #region nombre


        #endregion

        public EntAntecedentesPersonalesNoPatologicos EntNoPatologicos(int IdEmpelado, string Fecha)
        {
            DataTable dt = new DataTable();
            dt = DatosModif(IdEmpelado, Fecha);
            EntAntecedentesPersonalesNoPatologicos entNoPato = new EntAntecedentesPersonalesNoPatologicos();
            foreach (DataRow dr in dt.Rows)
            {
                entNoPato.GrupoSanguineo = dr["GrupoSanguineo"].ToString();
                entNoPato.Transfusiones = Convert.ToInt32(dr["Transfusiones"]);
            }
            return entNoPato;
        }

        public DataTable DatoTabaquismoModf(int IdEmpleado, string Fecha)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                StringBuilder Query = new StringBuilder();
                Query.Append(" select tabaco.Fuma ,tabaco.IdCatTabaquismoFrecuencia ,tabaco.FrecuenciaDescriba ,tabaco.EdadInicio ,tabaco.IdCatTabaquismoAñosHabito ,exfuma.DesCatTabaquismoExfumador,tabaco.IdCatTabaquismoExfumador, tabaco.IdEmpleado, tabaco.Fecha, tabaco.NumeroCigarrosDia, tabaco.AniosHabito, tabaco.IndiceTabaquico  from tb_Tabaquismo tabaco INNER JOIN tb_CatTabaquismoExfumador exfuma ON tabaco.IdCatTabaquismoExfumador = exfuma.IdCatTabaquismoExfumador " +
                             " where tabaco.IdEmpleado = " + IdEmpleado + " and tabaco.Fecha ='" + Fecha + "'");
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

        public EntTabaquismo EntTabaco(int IdEmpelado, string Fecha)
        {
            DataTable dt = new DataTable();
            dt = DatoTabaquismoModf(IdEmpelado, Fecha);
            EntTabaquismo entTabaco = new EntTabaquismo();
            foreach (DataRow dr in dt.Rows)
            {
                entTabaco.Fuma = Convert.ToInt32(dr["Fuma"].ToString());
                //entTabaco.CatTabaquismoFrecuencia = new EntCatTabaquismoFrecuencia();
                //entTabaco.CatTabaquismoFrecuencia.IdCatTabaquismoFrecuencia = Convert.ToInt32(dr["IdCatTabaquismoFrecuencia"].ToString());
                //entTabaco.CatTabaquismoAnosHabito = new EntCatTabaquismoAnosHabito();
                //entTabaco.CatTabaquismoAnosHabito.IdCatTabaquismoAnosHabito = Convert.ToInt32(dr["IdCatTabaquismoAñosHabito"]);
                entTabaco.CatTabaquismoExfumador = new EntCatTabaquismoExfumador();
                entTabaco.CatTabaquismoExfumador.IdCatTabaquismoExfumador = Convert.ToInt32(dr["IdCatTabaquismoExfumador"]);
                entTabaco.CatTabaquismoExfumador.DescCatTabaquismoExfumador = dr["DesCatTabaquismoExfumador"].ToString();
                entTabaco.NumeroCigarrosDia = Convert.ToInt32(dr["NumeroCigarrosDia"].ToString());
                entTabaco.AniosHabito = Convert.ToDecimal(dr["AniosHabito"].ToString());
                entTabaco.IndiceTabaquico = Convert.ToDecimal(dr["IndiceTabaquico"].ToString());
            }
            return entTabaco;

        }

        public DataTable DatoalcoholismoModf(int IdEmpelado, string Fecha)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                StringBuilder Query = new StringBuilder();
                Query.Append("Select ConsumeBebidasAlcoholicas from tb_Alcoholismo where IdEmpleado = " + IdEmpelado + " and Fecha ='" + Fecha + "'");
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

        public EntAlcoholismo EntAlcoho(int IdEmpelado, string Fecha)
        {
            DataTable dt = new DataTable();
            dt = DatoalcoholismoModf(IdEmpelado, Fecha);
            EntAlcoholismo EntAlcoho = new EntAlcoholismo();
            foreach (DataRow dr in dt.Rows)
            {
                EntAlcoho.ConsumeBebidasAlcoholicas = Convert.ToInt32(dr["ConsumeBebidasAlcoholicas"]);

            }
            return EntAlcoho;
        }
        public DataTable DatosDrogasModf(int IdEmpelado, string Fecha)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                StringBuilder Query = new StringBuilder();
                Query.Append("select ConsumaDrogasFarmacos,TipoDrogasFarmacos,TiempoDrogasFarmacos from tb_DrogasFarmacos where IdEmpleado = " + IdEmpelado + " and Fecha ='" + Fecha + "'");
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

        public EntDrogasFarmacos EntDrogas(int IdEmpelado, string Fecha)
        {
            DataTable dt = new DataTable();
            dt = DatosDrogasModf(IdEmpelado, Fecha);
            EntDrogasFarmacos EntDrogas = new EntDrogasFarmacos();
            foreach (DataRow dr in dt.Rows)
            {
                EntDrogas.ConsumaDrogasFarmacos = Convert.ToInt32(dr["ConsumaDrogasFarmacos"]);
                EntDrogas.TipoDrogasFarmacos = dr["TipoDrogasFarmacos"].ToString();
                EntDrogas.TiempoDrogasFarmacos = dr["TiempoDrogasFarmacos"].ToString();

            }
            return EntDrogas;

        }

        public DataTable DatosEjersiciosModf(int IdEmpelado, string Fecha)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                StringBuilder Query = new StringBuilder();
                Query.Append("select RealizaEjercicio,Cual,Frecuencia from tb_HabitosEjercicio where IdEmpleado = " + IdEmpelado + " and Fecha ='" + Fecha + "'");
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

        public EntHabitosEjercicio EntHabitos(int IdEmpelado, string Fecha)
        {
            DataTable dt = new DataTable();
            dt = DatosEjersiciosModf(IdEmpelado, Fecha);
            EntHabitosEjercicio EntHabitos = new EntHabitosEjercicio();
            foreach (DataRow dr in dt.Rows)
            {
                EntHabitos.RealizaEjercicio = Convert.ToInt32(dr["RealizaEjercicio"]);
                EntHabitos.Cual = dr["Cual"].ToString();
                EntHabitos.Frecuencia = dr["Frecuencia"].ToString();

            }
            return EntHabitos;
        }


        public DataTable DatosCatLesionessModf(int IdEmpelado, string Fecha)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                StringBuilder Query = new StringBuilder();
                Query.Append("select Deporte,Hogar,Trabajo,Viapublica from tb_CatLesionesMusculoEsqueleticas where IdEmpleado = " + IdEmpelado + " and Fecha ='" + Fecha + "'");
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

        public EntCatLesionesMusculoEsqueleticas EntCatLesiones(int IdEmpelado, string Fecha)
        {
            DataTable dt = new DataTable();
            dt = DatosCatLesionessModf(IdEmpelado, Fecha);
            EntCatLesionesMusculoEsqueleticas EntCatLesiones = new EntCatLesionesMusculoEsqueleticas();
            foreach (DataRow dr in dt.Rows)
            {
                EntCatLesiones.Deporte = Convert.ToBoolean(dr["Deporte"]);
                EntCatLesiones.Hogar = Convert.ToBoolean(dr["Hogar"]);
                EntCatLesiones.Trabajo = Convert.ToBoolean(dr["Trabajo"]);
                EntCatLesiones.Viapublica = Convert.ToBoolean(dr["Viapublica"]);
            }
            return EntCatLesiones;
        }

        public DataTable DatosLesionessModf(int IdEmpelado, string Fecha)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                StringBuilder Query = new StringBuilder();
                Query.Append("select PadeceLesiones,Observaciones,Secuelas from tb_LesionesMusculoEsqueleticas where IdEmpleado = " + IdEmpelado + " and Fecha ='" + Fecha + "'");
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

        public EntLesionesMusculoEsqueleticas EntLesiones(int IdEmpelado, string Fecha)
        {
            DataTable dt = new DataTable();
            dt = DatosLesionessModf(IdEmpelado, Fecha);
            EntLesionesMusculoEsqueleticas EntLesiones = new EntLesionesMusculoEsqueleticas();
            foreach (DataRow dr in dt.Rows)
            {
                EntLesiones.PadeceLesiones = Convert.ToInt32(dr["PadeceLesiones"]);
                EntLesiones.Observaciones = dr["Observaciones"].ToString();
                EntLesiones.Secuelas = dr["Secuelas"].ToString();

            }
            return EntLesiones;
        }

        public DataTable DatosGinecoModf(int IdEmpelado, string Fecha)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                StringBuilder Query = new StringBuilder();
                Query.Append("select Menarquia,Ritmo,Dismenorrea,Incapacitante,Dias,FUR,Gestas,Partos,Cesareas,Abortos,Observaciones " +
                             " from tb_AntecedentesGinecoObstetricos where IdEmpleado = " + IdEmpelado + " and Fecha ='" + Fecha + "'");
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

        public EntAntecedentesGinecoObstetricos EntGineco(int IdEmpelado, string Fecha)
        {
            DataTable dt = new DataTable();
            dt = DatosGinecoModf(IdEmpelado, Fecha);
            EntAntecedentesGinecoObstetricos EntGineco = new EntAntecedentesGinecoObstetricos();
            foreach (DataRow dr in dt.Rows)
            {
                EntGineco.Menarquia = dr["Menarquia"].ToString();
                EntGineco.Ritmo = dr["Ritmo"].ToString();
                EntGineco.Dismenorrea = dr["Dismenorrea"].ToString();
                EntGineco.Incapacitante = dr["Incapacitante"].ToString();
                EntGineco.Dias = dr["Dias"].ToString();
                EntGineco.FUR = dr["FUR"].ToString();
                EntGineco.Gestas = dr["Gestas"].ToString();
                EntGineco.Partos = dr["Partos"].ToString();
                EntGineco.Cesareas = dr["Cesareas"].ToString();
                EntGineco.Abortos = dr["Abortos"].ToString();
                EntGineco.Observaciones = dr["Observaciones"].ToString();

            }
            return EntGineco;
        }

        public int updateTipoSanguineo(EntAntecedentesPersonalesNoPatologicos insertNoPat)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserNoPat = 0;
                StringBuilder Query = new StringBuilder();
                Query.Append("update tb_AntecedentesPersonalesNoPatologicos set GrupoSanguineo='" + insertNoPat.GrupoSanguineo + "', Transfusiones=" + Convert.ToInt32(insertNoPat.Transfusiones) + " " +
                       " Where IdEmpleado=" + insertNoPat.IdEmpleado + " and Fecha='" + insertNoPat.Fecha.ToShortDateString() + "'");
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

        public int updateTabaquismo(EntTabaquismo tabaquismo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserTab = 0;
                StringBuilder Query = new StringBuilder();
                    Query.Append("update tb_Tabaquismo SET Fuma = " + tabaquismo.Fuma + ", IdCatTabaquismoExfumador = " + tabaquismo.CatTabaquismoExfumador.IdCatTabaquismoExfumador + " ,NumeroCigarrosDia=  " + tabaquismo.NumeroCigarrosDia + ", AniosHabito =" + tabaquismo.AniosHabito + ",IndiceTabaquico= " + tabaquismo.IndiceTabaquico + " " +
                  "Where IdEmpleado=" + tabaquismo.IdEmpleado + " and Fecha='" + tabaquismo.Fecha.ToShortDateString() + "'");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                InserTab = com.ExecuteNonQuery();

                    return InserTab;
            }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int UdpateAlcoholismo(EntAlcoholismo Alcoholismo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserAlcho = 0;
                StringBuilder Query = new StringBuilder();
                Query.Append("Update tb_Alcoholismo set ConsumeBebidasAlcoholicas=" + Convert.ToInt32(Alcoholismo.ConsumeBebidasAlcoholicas) + ",Frecuencia='" + Alcoholismo.Frecuencia + "'  " +
                                " Where IdEmpleado=" + Alcoholismo.IdEmpleado + " and Fecha='" + Alcoholismo.Fecha.ToShortDateString() + "'");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                InserAlcho = com.ExecuteNonQuery();

                    return InserAlcho;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int UdpateDrogas(EntDrogasFarmacos Drogas)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
            {
                    int InserAlcho = 0;
                StringBuilder Query = new StringBuilder();
                Query.Append("update tb_DrogasFarmacos set ConsumaDrogasFarmacos=" + Convert.ToInt32(Drogas.ConsumaDrogasFarmacos) + ",TipoDrogasFarmacos='" + Drogas.TipoDrogasFarmacos + "',TiempoDrogasFarmacos='" + Drogas.TiempoDrogasFarmacos + "' " +
                     " Where IdEmpleado=" + Drogas.IdEmpleado + " and Fecha='" + Drogas.Fecha.ToShortDateString() + "'");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                InserAlcho = com.ExecuteNonQuery();

                    return InserAlcho;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int udpateEjercicio(EntHabitosEjercicio Ejercicios)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserAlcho = 0;
                StringBuilder Query = new StringBuilder();
                Query.Append("update tb_HabitosEjercicio set  RealizaEjercicio=" + Convert.ToInt32(Ejercicios.RealizaEjercicio) + ",cual='" + Ejercicios.Cual + "',Frecuencia='" + Ejercicios.Frecuencia + "'  " +
                      " Where IdEmpleado=" + Ejercicios.IdEmpleado + " and Fecha='" + Ejercicios.Fecha.ToShortDateString() + "'");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                InserAlcho = com.ExecuteNonQuery();

                    return InserAlcho;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int updateCatLesiones(EntCatLesionesMusculoEsqueleticas CatLesiones)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserAlcho = 0;
                StringBuilder Query = new StringBuilder();
                Query.Append("update tb_CatLesionesMusculoEsqueleticas set  Deporte=" + Convert.ToInt32(CatLesiones.Deporte) + ",Hogar=" + Convert.ToInt32(CatLesiones.Hogar) + ",Trabajo=" + Convert.ToInt32(CatLesiones.Trabajo) + ",Viapublica=" + Convert.ToInt32(CatLesiones.Viapublica) + " " +
                                              " Where IdEmpleado=" + CatLesiones.IdEmpleado + " and Fecha='" + CatLesiones.Fecha.ToShortDateString() + "'");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                InserAlcho = com.ExecuteNonQuery();

                    return InserAlcho;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int UpdateLesiones(EntLesionesMusculoEsqueleticas Lesiones)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserAlcho = 0;
                StringBuilder Query = new StringBuilder();
                Query.Append("update tb_LesionesMusculoEsqueleticas set PadeceLesiones=" + Lesiones.PadeceLesiones + ",IdTipoLesion=" + Lesiones.TipoLesiones.IdTipoLesion + ",Observaciones='" + Lesiones.Observaciones + "' ,secuelas = '" + Lesiones.Secuelas + "' " +
                                " Where IdEmpleado=" + Lesiones.IdEmpleado + " and Fecha='" + Lesiones.Fecha.ToShortDateString() + "'");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                InserAlcho = com.ExecuteNonQuery();

                    return InserAlcho;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int UpdateGine(EntAntecedentesGinecoObstetricos GineObstreticios)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserAlcho = 0;
                StringBuilder Query = new StringBuilder();
                Query.Append("update tb_AntecedentesGinecoObstetricos set Menarquia='" + GineObstreticios.Menarquia + "',Ritmo='" + GineObstreticios.Ritmo + "',Dismenorrea='" + GineObstreticios.Dismenorrea + "',Incapacitante='" + GineObstreticios.Incapacitante + "',Dias='" + GineObstreticios.Dias + "',FUR='" + GineObstreticios.FUR + "',Gestas='" + GineObstreticios.Gestas + "'," +
                             "Partos='" + GineObstreticios.Partos + "',Cesareas='" + GineObstreticios.Cesareas + "',Abortos='" + GineObstreticios.Abortos + "',Observaciones='" + GineObstreticios.Observaciones + "' " +
                                                 " Where IdEmpleado=" + GineObstreticios.IdEmpleado + " and Fecha='" + GineObstreticios.Fecha.ToShortDateString() + "'");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                InserAlcho = com.ExecuteNonQuery();

                    return InserAlcho;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable DAtosGineco(int IdEmpelado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                StringBuilder Query = new StringBuilder();
                Query.Append("select  Menarquia,Ritmo,Dismenorrea,Incapacitante,Dias,FUR,Gestas, " +
                             "Partos, Cesareas, Abortos, Observaciones from tb_AntecedentesGinecoObstetricos " +
                             "where IdEmpleado =" + IdEmpelado + " ");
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
        public EntAntecedentesGinecoObstetricos EntDAtosGineco(int IdEmpelado)
        {
            DataTable dt = new DataTable();
            dt = DAtosGineco(IdEmpelado);
            EntAntecedentesGinecoObstetricos EntGine = new EntAntecedentesGinecoObstetricos();
            foreach (DataRow dr in dt.Rows)
            {
                EntGine.Menarquia = dr["Menarquia"].ToString();
                EntGine.Ritmo = dr["Ritmo"].ToString();
                EntGine.Dismenorrea = dr["Dismenorrea"].ToString();
                EntGine.Incapacitante = dr["Incapacitante"].ToString();
                EntGine.Dias = dr["Dias"].ToString();
                EntGine.FUR = dr["FUR"].ToString();
                EntGine.Gestas = dr["Gestas"].ToString();
                EntGine.Partos = dr["Partos"].ToString();
                EntGine.Cesareas = dr["Cesareas"].ToString();
                EntGine.Abortos = dr["Abortos"].ToString();
                EntGine.Observaciones = dr["Observaciones"].ToString();
            }
            return EntGine;
        }
    }
}
