using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Data
{
    public class DatReporteIndicadores
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public DataTable ObtenerCatalogoAntiguedades()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdCatAntiguedad, DescCatAntiguedad " +
                                    "FROM dbo.tb_CatAntiguedades");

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

        public List<EntCatAntiguedad> GetCatalogoAntiguedades()
        {
            try
            {
                DataTable dt = ObtenerCatalogoAntiguedades();
                List<EntCatAntiguedad> LstAntiguedad = new List<EntCatAntiguedad>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatAntiguedad Antiguedad = new EntCatAntiguedad();
                    Antiguedad.IdCatAntiguedad = Convert.ToInt32(dr["IdCatAntiguedad"]);
                    Antiguedad.DescCatAntiguedad = dr["DescCatAntiguedad"].ToString();
                    LstAntiguedad.Add(Antiguedad);
                }
                return LstAntiguedad;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable ObtenerCatalogoEdades()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdCatEdad, DescCatEdad " +
                                    "FROM tb_CatEdades");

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

        public List<EntCatEdad> GetCatalogoEdades()
        {
            try
            {
                DataTable dt = ObtenerCatalogoEdades();
                List<EntCatEdad> LstEdades = new List<EntCatEdad>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatEdad Edad = new EntCatEdad();
                    Edad.IdCatEdad = Convert.ToInt32(dr["IdCatEdad"]);
                    Edad.DescCatEdad = dr["DescCatEdad"].ToString();
                    LstEdades.Add(Edad);
                }
                return LstEdades;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerTotalesTiposHistoriaClinica(string FechaInicio, string FechaFin, string Generos,
            string SubCategoriaAntiguedad, string SubCategoriaEdad, string SubCategoriaEscolaridad, string SubCategoriaEstadoCivil,
            string UnidadNegocio, int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ReporteGlobalTipoExamen", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@FechaInicio", FechaInicio);
                    com.Parameters.AddWithValue("@FechaFin", FechaFin);
                    com.Parameters.AddWithValue("@Genero", Generos);
                    com.Parameters.AddWithValue("@UnidadNegocio", UnidadNegocio);
                    com.Parameters.AddWithValue("@IdEmpresa", IdEmpresa);
                    com.Parameters.AddWithValue("@Antiguedad", SubCategoriaAntiguedad);
                    com.Parameters.AddWithValue("@Edad", SubCategoriaEdad);
                    com.Parameters.AddWithValue("@Escolaridad", SubCategoriaEscolaridad);
                    com.Parameters.AddWithValue("@EstadoCivil", SubCategoriaEstadoCivil);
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

        public List<EntHistoriaClinicaTipos> ObtenerListaTotalesTiposHistoriaClinica(string FechaInicio, string FechaFin, string Generos,
            string SubCategoriaAntiguedad, string SubCategoriaEdad, string SubCategoriaEscolaridad, string SubCategoriaEstadoCivil,
            string UnidadNegocio, int IdEmpresa)
        {
            DataTable dt = ObtenerTotalesTiposHistoriaClinica(FechaInicio, FechaFin, Generos, SubCategoriaAntiguedad, SubCategoriaEdad,
                SubCategoriaEscolaridad, SubCategoriaEstadoCivil, UnidadNegocio, IdEmpresa);
            List<EntHistoriaClinicaTipos> LstTiposHistoriaClinica = new List<EntHistoriaClinicaTipos>();
            foreach(DataRow dr in dt.Rows)
            {
                EntHistoriaClinicaTipos Entidad = new EntHistoriaClinicaTipos();
                Entidad.idTipoHistoriaClinica = Convert.ToInt32(dr["Empleados"]);
                Entidad.DescTipoHistoriaClinica = dr["DescTipoHistoriaClinica"].ToString();
                LstTiposHistoriaClinica.Add(Entidad);
            }
            return LstTiposHistoriaClinica;
        }


        public List<EntGenero> GetObtenerTotalPorGenero(string FechaInicio, string FechaFin, string Generos,
            string SubCategoriaAntiguedad, string SubCategoriaEdad, string SubCategoriaEscolaridad, string SubCategoriaEstadoCivil,
            string UnidadNegocio, int IdEmpresa,  string nameStore)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerTotalPorGenero(FechaInicio, FechaFin, Generos, SubCategoriaAntiguedad, SubCategoriaEdad,
                SubCategoriaEscolaridad, SubCategoriaEstadoCivil, UnidadNegocio, IdEmpresa, nameStore);
                List<EntGenero> LstAtencionPorGenero = new List<EntGenero>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntGenero AtencionPorGenero = new EntGenero();
                    AtencionPorGenero.IdGenero = Convert.ToInt32(dr["Genero"]);
                    AtencionPorGenero.DescGenero = dr["DescGenero"].ToString();
                    LstAtencionPorGenero.Add(AtencionPorGenero);
                }
                return LstAtencionPorGenero;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerTotalPorGenero(string FechaInicio, string FechaFin, string Generos,
            string SubCategoriaAntiguedad, string SubCategoriaEdad, string SubCategoriaEscolaridad, string SubCategoriaEstadoCivil,
            string UnidadNegocio, int IdEmpresa, string nameStore)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand(nameStore, connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@FechaInicio", FechaInicio);
                    com.Parameters.AddWithValue("@FechaFin", FechaFin);
                    com.Parameters.AddWithValue("@Genero", Generos);
                    com.Parameters.AddWithValue("@UnidadNegocio", UnidadNegocio);
                    com.Parameters.AddWithValue("@IdEmpresa", IdEmpresa);
                    com.Parameters.AddWithValue("@Antiguedad", SubCategoriaAntiguedad);
                    com.Parameters.AddWithValue("@Edad", SubCategoriaEdad);
                    com.Parameters.AddWithValue("@Escolaridad", SubCategoriaEscolaridad);
                    com.Parameters.AddWithValue("@EstadoCivil", SubCategoriaEstadoCivil);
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

        public List<EntCatTipoRiesgo> ObtenerListaTotalesGraficas(string FechaInicio, string FechaFin, string Generos,
            string SubCategoriaAntiguedad, string SubCategoriaEdad, string SubCategoriaEscolaridad, string SubCategoriaEstadoCivil,
            string UnidadNegocio, int IdEmpresa, string nombreSP)
        {
            DataTable dt = ObtenerTotalesResultados(FechaInicio, FechaFin, Generos, SubCategoriaAntiguedad, SubCategoriaEdad,
                SubCategoriaEscolaridad, SubCategoriaEstadoCivil, UnidadNegocio, IdEmpresa, nombreSP);
            List<EntCatTipoRiesgo> LstResultadosExamenes = new List<EntCatTipoRiesgo>();
            foreach (DataRow dr in dt.Rows)
            {
                EntCatTipoRiesgo Entidad = new EntCatTipoRiesgo();
                Entidad.IdCatTipoRiesgo = Convert.ToInt32(dr["Empleados"]);
                Entidad.DescCatTipoRiesgo = dr["DescResultado"].ToString();
                LstResultadosExamenes.Add(Entidad);
            }
            return LstResultadosExamenes;
        }

        private DataTable ObtenerTotalesResultados(string FechaInicio, string FechaFin, string Generos,
    string SubCategoriaAntiguedad, string SubCategoriaEdad, string SubCategoriaEscolaridad, string SubCategoriaEstadoCivil,
    string UnidadNegocio, int IdEmpresa, string nombreSP)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand(nombreSP, connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@FechaInicio", FechaInicio);
                    com.Parameters.AddWithValue("@FechaFin", FechaFin);
                    com.Parameters.AddWithValue("@Genero", Generos);
                    com.Parameters.AddWithValue("@UnidadNegocio", UnidadNegocio);
                    com.Parameters.AddWithValue("@IdEmpresa", IdEmpresa);
                    com.Parameters.AddWithValue("@Antiguedad", SubCategoriaAntiguedad);
                    com.Parameters.AddWithValue("@Edad", SubCategoriaEdad);
                    com.Parameters.AddWithValue("@Escolaridad", SubCategoriaEscolaridad);
                    com.Parameters.AddWithValue("@EstadoCivil", SubCategoriaEstadoCivil);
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

        public DataTable ObtenerReporteExcel(string FechaInicio, string FechaFin, string Generos,
            string SubCategoriaAntiguedad, string SubCategoriaEdad, string SubCategoriaEscolaridad, string SubCategoriaEstadoCivil,
            string UnidadNegocio, int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ReporteIndicadoresExcel", connection);
                    com.CommandTimeout = 600;
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@FechaInicio", FechaInicio);
                    com.Parameters.AddWithValue("@FechaFin", FechaFin);
                    com.Parameters.AddWithValue("@Genero", Generos);
                    com.Parameters.AddWithValue("@UnidadNegocio", UnidadNegocio);
                    com.Parameters.AddWithValue("@IdEmpresa", IdEmpresa);
                    com.Parameters.AddWithValue("@Antiguedad", SubCategoriaAntiguedad);
                    com.Parameters.AddWithValue("@Edad", SubCategoriaEdad);
                    com.Parameters.AddWithValue("@Escolaridad", SubCategoriaEscolaridad);
                    com.Parameters.AddWithValue("@EstadoCivil", SubCategoriaEstadoCivil);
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
    }
}

