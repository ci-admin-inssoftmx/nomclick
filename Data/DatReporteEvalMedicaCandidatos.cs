using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using com.inssoftmx.Entity;

namespace com.inssoftmx.Data
{
    public class DatReporteEvalMedicaCandidatos
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        //Consulta para Gráficas
        public DataTable TablaGarficaSegment(EntSegmentacionOrganizacional Segmentacion)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ConsultaEvaluacionMedicaCandidatosGrafica", connection);
                    com.CommandType = CommandType.StoredProcedure;

                    com.Parameters.AddWithValue("@FechaInicio", Segmentacion.FechaInicio);
                    com.Parameters.AddWithValue("@FechaFin", Segmentacion.FechaFin);
                    com.Parameters.AddWithValue("@Genero", Segmentacion.Generos);

                    com.Parameters.AddWithValue("@UnidadNegocio", Segmentacion.IdUnidadNegocio);
                    com.Parameters.AddWithValue("@IdEmpresa", Segmentacion.Empleado.IdEmpresa);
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
        public DataTable TablaGarfica(EntSegmentacionOrganizacional Segmentacion)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ConsultaEvaluacionMedicaCandidatosGrafica", connection);
                    com.CommandType = CommandType.StoredProcedure;

                    com.Parameters.AddWithValue("@FechaInicio", Segmentacion.FechaInicio);
                    com.Parameters.AddWithValue("@FechaFin", Segmentacion.FechaFin);
                    com.Parameters.AddWithValue("@IdGenero", Segmentacion.Generos);

                    com.Parameters.AddWithValue("@IdCatUnidadNegocio", Segmentacion.IdUnidadNegocio);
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
        //--------------------------------------------------
        //Cosulta para contar el tipo de genero para labels.
        //--------------------------------------------------
        public DataTable TablaObtenerGenero(EntSegmentacionOrganizacional Segmentacion)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ObtenerGenerosNoCompatibiladad", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@FechaInicio", Segmentacion.FechaInicio);
                    com.Parameters.AddWithValue("@FechaFin", Segmentacion.FechaFin);
                    com.Parameters.AddWithValue("@Genero", Segmentacion.Generos);
                    com.Parameters.AddWithValue("@UnidadNegocio", Segmentacion.IdUnidadNegocio);
                    com.Parameters.AddWithValue("@IdEmpresa", Segmentacion.Empleado.IdEmpresa);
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
        //--------------------------------------------------
        //Cosulta para Caracteristicas Compatibilidad.
        //--------------------------------------------------
        public DataTable TablaCatCaracteristicasCompatibilidad()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("select * from tb_CatCaracteristicasCompatibilidadHistoriaClinica where IdCatCaracteristicasCompatibilidadHistoriaClinica > 0 ", connection);                    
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
        public DataTable RegionEmpleadostaff(int IdEmpleado)
        {
            try
            {

                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string Query = "Select  Region.DescCatRegionPlanta as region " +
                                   "from tb_Empleados as Empleado inner JOIN dbo.tb_CatRegionPlanta Region " +
                                   "ON Region.IdCatRegionPlanta = Empleado.IdCatRegionPlanta and Region.IdEmpresa = Empleado.IdEmpresa  where Empleado.IdEmpleado = " + IdEmpleado;
                    SqlCommand com = new SqlCommand(Query, connection);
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
        public string obtenerRegionSttaf(int idEmpleado)
        {
            string regionSttaf = string.Empty;
            DataTable dt = RegionEmpleadostaff(idEmpleado);
            foreach (DataRow dr in dt.Rows)
            {
                regionSttaf = dr["region"].ToString();
            }

            return regionSttaf;
        }


        public List<EntCaracteristicasCompatibilidadHistoriaClinica> ObtenerLIstaCaracteristicasCompatibilidad()
        {
            try
            {
                DataTable dt = TablaCatCaracteristicasCompatibilidad();
                List<EntCaracteristicasCompatibilidadHistoriaClinica> EntListaCaracteristicas = new List<EntCaracteristicasCompatibilidadHistoriaClinica>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCaracteristicasCompatibilidadHistoriaClinica lista = new EntCaracteristicasCompatibilidadHistoriaClinica();
                    lista.IdCatCaracteristicasCompatibilidadHistoriaClinica = Convert.ToInt32(dr["IdCatCaracteristicasCompatibilidadHistoriaClinica"]);
                    lista.DescCatCaracteristicasCompatibilidadHistoriaClinica = dr["DescCatCaracteristicasCompatibilidadHistoriaClinica"].ToString();

                    EntListaCaracteristicas.Add(lista);
                }

                return EntListaCaracteristicas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        //--------------------------------------------------
        //Cosulta para Caracteristicas Compatibilidad.
        //--------------------------------------------------
        public DataTable TablaCatResultaods()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("select * from tb_CatResultadosCompatibilidadHistoriaClinica ", connection);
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
        public List<EntCatResultadosCompatibilidadHistoriaClinica> ObtenerLIstaResultadosCompatibilidadHistoriaClinica()
        {
            try
            {
                DataTable dt = TablaCatResultaods();
                List<EntCatResultadosCompatibilidadHistoriaClinica> EntListaCatREsultados = new List<EntCatResultadosCompatibilidadHistoriaClinica>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatResultadosCompatibilidadHistoriaClinica lista = new EntCatResultadosCompatibilidadHistoriaClinica();
                    lista.IdCatResultadosCompatibilidadHistoriaClinica = Convert.ToInt32(dr["IdCatResultadosCompatibilidadHistoriaClinica"]);
                    lista.DescResultadosCompatibilidadHistoriaClinica = dr["DescResultadosCompatibilidadHistoriaClinica"].ToString();

                    EntListaCatREsultados.Add(lista);
                }

                return EntListaCatREsultados;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        //------------------------------
        //Consulta para reporte de excel.
        //------------------------------
        public DataTable TablaReporteExcel(EntSegmentacionOrganizacional Segmentacion)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ConsultaEvaluacionMedicaCandidatosExcel", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@FechaInicio", Segmentacion.FechaInicio);
                    com.Parameters.AddWithValue("@FechaFin", Segmentacion.FechaFin);
                    com.Parameters.AddWithValue("@Genero", Segmentacion.Generos);

                    com.Parameters.AddWithValue("@UnidadNegocio", Segmentacion.IdUnidadNegocio);
                    com.Parameters.AddWithValue("@IdEmpresa", Segmentacion.Empleado.IdEmpresa);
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

        public DataTable ReportePruebaEstatalesRegionales(EntSegmentacionOrganizacional Segmentacion)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ReportePruebaEstatalesRegionales", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@FechaInicio", Segmentacion.FechaInicio);
                    com.Parameters.AddWithValue("@FechaFin", Segmentacion.FechaFin);
                    com.Parameters.AddWithValue("@Genero", Segmentacion.Generos);

                    com.Parameters.AddWithValue("@UnidadNegocio", Segmentacion.IdUnidadNegocio);
                    com.Parameters.AddWithValue("@IdEmpresa", Segmentacion.Empleado.IdEmpresa);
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
        //------------------------------------------------------------------------------------------------------------------------------------
        //Nuevo query gráficas
        public List<EntListaSegmentacion> ObtenerLIstaGraficaSegmet(EntSegmentacionOrganizacional Segmentacion)
        {
            try
            {
                DataTable dt = TablaGarficaSegment(Segmentacion);
                List<EntListaSegmentacion> entListaSegmentacion = new List<EntListaSegmentacion>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntListaSegmentacion lista = new EntListaSegmentacion();
                    lista.CatCarCompatibilidad = new EntCaracteristicasCompatibilidadHistoriaClinica();
                    lista.CatCarCompatibilidad.DescCatCaracteristicasCompatibilidadHistoriaClinica = dr["DescCatCaracteristicasCompatibilidadHistoriaClinica"].ToString();
                    lista.CatCarCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica = Convert.ToInt32(dr["IdCatCaracteristicasCompatibilidadHistoriaClinica"]);
                    lista.CatResultados = new EntCatResultadosCompatibilidadHistoriaClinica();
                    lista.CatResultados.DescResultadosCompatibilidadHistoriaClinica = dr["DescResultadosCompatibilidadHistoriaClinica"].ToString();
                    lista.CatResultados.IdCatResultadosCompatibilidadHistoriaClinica = Convert.ToInt32(dr["IdCatResultadosCompatibilidadHistoriaClinica"]);

                    lista.Consultas = dr["Consultas"].ToString();
                    lista.Fecha = dr["Fecha"].ToString();
                    lista.Mes = Convert.ToInt32(dr["Mes"]);
                    lista.Años = Convert.ToInt32(dr["Años"]);

                    entListaSegmentacion.Add(lista);
                }

                return entListaSegmentacion;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        //----------------------------------------------------------------------------------------------------
        public List<EntListaSegmentacion> ObtenerLIstaExcel(EntSegmentacionOrganizacional Segmentacion)
        {
            try
            {
                DataTable dt = TablaReporteExcel(Segmentacion);
                List<EntListaSegmentacion> entListaSegmentacion = new List<EntListaSegmentacion>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntListaSegmentacion lista = new EntListaSegmentacion();
                    lista.IdCatEstatalBinomio = Convert.ToInt32(dr["IdCatEstatalBinomio"]);
                    lista.DescCatRegionPlanta = dr["DescCatRegionPlanta"].ToString();
                    lista.IdCatRegionPlanta = Convert.ToInt32(dr["IdCatRegionPlanta"]);
                    lista.DescCatEstatalBinomio = dr["DescCatEstatalBinomio"].ToString();
                    lista.CatCarCompatibilidad = new EntCaracteristicasCompatibilidadHistoriaClinica();
                    lista.CatCarCompatibilidad.DescCatCaracteristicasCompatibilidadHistoriaClinica = dr["DescCatCaracteristicasCompatibilidadHistoriaClinica"].ToString();
                    lista.CatCarCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica = Convert.ToInt32(dr["IdCatCaracteristicasCompatibilidadHistoriaClinica"]);
                    lista.CatResultados = new EntCatResultadosCompatibilidadHistoriaClinica();
                    lista.CatResultados.DescResultadosCompatibilidadHistoriaClinica = dr["DescResultadosCompatibilidadHistoriaClinica"].ToString();
                    lista.CatResultados.IdCatResultadosCompatibilidadHistoriaClinica = Convert.ToInt32(dr["IdCatResultadosCompatibilidadHistoriaClinica"]);

                    lista.Consultas = dr["Consultas"].ToString();
                    lista.Fecha = dr["Fecha"].ToString();
                    lista.Mes = Convert.ToInt32(dr["Mes"]);
                    lista.Años = Convert.ToInt32(dr["Años"]);

                    entListaSegmentacion.Add(lista);
                }

                return entListaSegmentacion;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public List<EntListaSegmentacion> ObtenerLIstaEstatalesExcel(EntSegmentacionOrganizacional Segmentacion)
        {
            try
            {
                DataTable dt = ReportePruebaEstatalesRegionales(Segmentacion);
                List<EntListaSegmentacion> entListaSegmentacion = new List<EntListaSegmentacion>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntListaSegmentacion lista = new EntListaSegmentacion();
                    lista.IdCatEstatalBinomio = Convert.ToInt32(dr["IdCatEstatalBinomio"]);
                    lista.DescCatEstatalBinomio = dr["DescCatEstatalBinomio"].ToString();

                    lista.IdCatRegionPlanta = Convert.ToInt32(dr["IdCatRegionPlanta"]);
                    lista.DescCatRegionPlanta = dr["DescCatRegionPlanta"].ToString();
                    entListaSegmentacion.Add(lista);
                }

                return entListaSegmentacion;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        //------------------------------------
        //Consulta de segmetación para árbol
        //-----------------------------------
        public DataTable ObtenerPermisosSegmentacionPorEmpleado(int IdEmpleado, int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_SelectPermisosSegmentacionPorEmpleado", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@IdEmpleado", IdEmpleado);
                    com.Parameters.AddWithValue("@IdEmpresa", IdEmpresa);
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
        //-----------------------------
        //Árbol resultados para labels.
        //-----------------------------
        private DataTable ObtenerResultadosArbolCandidatos(string UnidadesNegocio, int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ReporteAtencionResultadosArbol", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@UnidadNegocio", UnidadesNegocio);
                    com.Parameters.AddWithValue("@IdEmpresa", IdEmpresa);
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

        public List<EntCatUnidadNegocio> GetResultadosArbolCandidatos(string UnidadesNegocio,  int IdEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerResultadosArbolCandidatos(UnidadesNegocio, IdEmpresa);
                List<EntCatUnidadNegocio> lstUnidad = new List<EntCatUnidadNegocio>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatUnidadNegocio unidad = new EntCatUnidadNegocio();
                    unidad.IdCatUnidadNegocio = (!string.IsNullOrEmpty(dr["IdCatUnidadNegocio"].ToString())) ? Convert.ToInt32(dr["IdCatUnidadNegocio"]) : 0;
                    unidad.DescCatUnidadNegocio = (!string.IsNullOrEmpty(dr["DescCatUnidadNegocio"].ToString())) ? dr["DescCatUnidadNegocio"].ToString() : "";
                    unidad.LugarTrabajo = new EntCatLugaresTrabajo();
                    unidad.LugarTrabajo.IdCatLugarTrabajo = Convert.ToInt32(dr["IdCatLugarTrabajo"]);
                    unidad.LugarTrabajo.DescCatLugarTrabajo = dr["DescCatLugarTrabajo"].ToString();
                    unidad.LugarTrabajo.RegionPlanta = new EntCatRegionPlanta();
                    unidad.LugarTrabajo.RegionPlanta.IdCatRegionPlanta = Convert.ToInt32(dr["IdCatRegionPlanta"]);
                    unidad.LugarTrabajo.RegionPlanta.DescCatRegionPlanta = dr["DescCatRegionPlanta"].ToString();
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio = new EntCatEstatalBinomio();
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio = Convert.ToInt32(dr["IdCatEstatalBinomio"]);
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio = dr["DescCatEstatalBinomio"].ToString();
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio = new EntCatTerritorio();
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio = Convert.ToInt32(dr["IdCatTerritorio"]);
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio = dr["DescCatTerritorio"].ToString();
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division = new EntCatDivision();
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision = Convert.ToInt32(dr["IdCatDivision"]);
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision = dr["DescCatDivision"].ToString();
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud = new EntCatAreaDeSalud();
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.IdCatAreaSalud = Convert.ToInt32(dr["IdCatAreaSalud"]);
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud.DescCatAreaSalud = dr["DescCatAreaSalud"].ToString();
                    lstUnidad.Add(unidad);
                }

                return lstUnidad;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }



        public List<EntListaSegmentacion> ObtenerLIstaPermisosSegmentacionPorEmpleado(int IdEmpleado, int IdEmpresa)
        {
            try
            {
                DataTable dt = ObtenerPermisosSegmentacionPorEmpleado(IdEmpleado, IdEmpresa);
                List<EntListaSegmentacion> entListaSegmentacion = new List<EntListaSegmentacion>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntListaSegmentacion lista = new EntListaSegmentacion();

                    lista.IdCatAreaSalud = Convert.ToInt32(dr["IdCatAreaSalud"]);
                    lista.DescCatAreaSalud = dr["DescCatAreaSalud"].ToString();

                    lista.IdCatDivision = Convert.ToInt32(dr["IdCatDivision"]);
                    lista.DescCatDivison = dr["DescCatDivision"].ToString();

                    lista.IdCatTerritorio = Convert.ToInt32(dr["IdCatTerritorio"]);
                    lista.DescCatTerritorio = dr["DescCatTerritorio"].ToString();

                    lista.IdCatEstatalBinomio = Convert.ToInt32(dr["IdCatEstatalBinomio"]);
                    lista.DescCatEstatalBinomio = dr["DescCatEstatalBinomio"].ToString();

                    lista.IdCatRegionPlanta = Convert.ToInt32(dr["IdCatRegionPlanta"]);
                    lista.DescCatRegionPlanta = dr["DescCatRegionPlanta"].ToString();

                    lista.IdCatLugarTrabajo = Convert.ToInt32(dr["IdCatLugarTrabajo"]);
                    lista.DescLugarTrabajo = dr["DescCatLugarTrabajo"].ToString();

                    lista.IdCatUnidadNegocio = Convert.ToInt32(dr["IdCatUnidadNegocio"]);
                    lista.DescCatUnidadNegocio = dr["DescCatUnidadNegocio"].ToString();

                    entListaSegmentacion.Add(lista);
                }

                return entListaSegmentacion;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public List<EntReporteEvaluacionMedicaCandidatos> ObtenerLIstaGraficas(EntSegmentacionOrganizacional Segmentacion)
        {
            try
            {
                DataTable dt = TablaGarfica(Segmentacion);
                EntReporteEvaluacionMedicaCandidatos lista = new EntReporteEvaluacionMedicaCandidatos();
                List<EntReporteEvaluacionMedicaCandidatos> entListaEntReporte = new List<EntReporteEvaluacionMedicaCandidatos>();

          
                    foreach (DataRow dr in dt.Rows)
                    {

                        lista.Compatible = Convert.ToInt32(String.IsNullOrEmpty(dr["Compatible"].ToString()) ? 0 : dr["Compatible"]);
                        lista.NoCompatible = Convert.ToInt32(String.IsNullOrEmpty(dr["NoCompatible"].ToString()) ? 0 : dr["NoCompatible"]);
                        lista.Incompleto = Convert.ToInt32(String.IsNullOrEmpty(dr["Incompleto"].ToString()) ? 0 : dr["Incompleto"]);
                        lista.NA = Convert.ToInt32(String.IsNullOrEmpty(dr["NA"].ToString()) ? 0 : dr["NA"]);
                        lista.ColumnaLumbar = Convert.ToInt32(String.IsNullOrEmpty(dr["ColumnaLumbar"].ToString()) ? 0 : dr["ColumnaLumbar"]);
                        lista.Visual = Convert.ToInt32(String.IsNullOrEmpty(dr["Visual"].ToString()) ? 0 : dr["NoCompatible"]);
                        lista.Audiologico = Convert.ToInt32(String.IsNullOrEmpty(dr["Audiologico"].ToString()) ? 0 : dr["Audiologico"]);
                        lista.MusculoEsqueleticos = Convert.ToInt32(String.IsNullOrEmpty(dr["MusculoEsqueleticos"].ToString()) ? 0 : dr["MusculoEsqueleticos"]);
                        lista.Metabolicos = Convert.ToInt32(String.IsNullOrEmpty(dr["Metabolicos"].ToString()) ? 0 : dr["Metabolicos"]);
                        lista.Genitourinario = Convert.ToInt32(String.IsNullOrEmpty(dr["Genitourinario"].ToString()) ? 0 : dr["Genitourinario"]);
                        lista.Adicciones = Convert.ToInt32(String.IsNullOrEmpty(dr["Adicciones"].ToString()) ? 0 : dr["Adicciones"]);
                        lista.Neurologicos = Convert.ToInt32(String.IsNullOrEmpty(dr["Neurologicos"].ToString()) ? 0 : dr["Neurologicos"]);
                        lista.Respiratorios = Convert.ToInt32(String.IsNullOrEmpty(dr["Respiratorios"].ToString()) ? 0 : dr["Respiratorios"]);
                        lista.Sanguineos = Convert.ToInt32(String.IsNullOrEmpty(dr["Sanguineos"].ToString()) ? 0 : dr["Sanguineos"]);
                        lista.OtrasCausas = Convert.ToInt32(String.IsNullOrEmpty(dr["OtrasCausas"].ToString()) ? 0 : dr["OtrasCausas"]);
                        entListaEntReporte.Add(lista);
                    }

                    return entListaEntReporte;
                
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<EntGenero> ObtenerLIstaCuentaGenero(EntSegmentacionOrganizacional Segmentacion)
        {
            try
            {
                DataTable dt = TablaObtenerGenero(Segmentacion);
                List<EntGenero> Generos = new List<EntGenero>();

                foreach (DataRow dr in dt.Rows)
                {
                    EntGenero Genero = new EntGenero();
                    Genero.IdGenero = Convert.ToInt32(dr["Genero"]);
                    Genero.DescGenero = dr["DescGenero"].ToString();
                    Generos.Add(Genero);
                }
                return Generos;
                
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

    }
}

