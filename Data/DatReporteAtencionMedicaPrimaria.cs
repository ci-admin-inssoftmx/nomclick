using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace com.inssoftmx.Data
{
    public class DatReporteAtencionMedicaPrimaria 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private DataTable ObtenerPrivilegiosPorUsuario(int IdEmpleado, int IdEmpresa)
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

        public List<EntCatUnidadNegocio> GetPrivilegiosPorUsuario(int IdEmpleado, int IdEmpresa)
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerPrivilegiosPorUsuario(IdEmpleado, IdEmpresa);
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

        private DataTable ObtenerTotalEnfermedadesGenerales(string FechaInicio, string FechaFin, string IdGeneros, string TiposConsulta, string UnidadesNegocio, int IdEmpresa)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ReporteAtencionEnfermedadesGrales", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@FechaInicio", FechaInicio);
                    com.Parameters.AddWithValue("@FechaFin", FechaFin);
                    com.Parameters.AddWithValue("@Genero", IdGeneros);
                    com.Parameters.AddWithValue("@TipoConsulta", TiposConsulta);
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
         
        public List<EntGrupoEnfermedades> GetTotalEnfermedadesGenerales(string FechaInicio, string FechaFin, string IdGeneros, string TiposConsulta, string UnidadesNegocio, int IdEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerTotalEnfermedadesGenerales(FechaInicio, FechaFin, IdGeneros, TiposConsulta, UnidadesNegocio, IdEmpresa);
                List<EntGrupoEnfermedades> LstGrupoEnfermedades = new List<EntGrupoEnfermedades>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntGrupoEnfermedades GrupoEnfermedades = new EntGrupoEnfermedades();
                    GrupoEnfermedades.idGrupoEnfermedad = Convert.ToInt32(dr["Empleados"]);
                    GrupoEnfermedades.descGrupoEnfermedad = dr["DescCatGrupoEnfermedad"].ToString();
                    LstGrupoEnfermedades.Add(GrupoEnfermedades);
                }
                return LstGrupoEnfermedades;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerTotalTiposAtencion(string FechaInicio, string FechaFin, string IdGeneros, string TiposConsulta, string UnidadNegocio, int IdEmpresa)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ReporteAtencionMedica", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@FechaInicio", FechaInicio);
                    com.Parameters.AddWithValue("@FechaFin", FechaFin);
                    com.Parameters.AddWithValue("@Genero", IdGeneros);
                    com.Parameters.AddWithValue("@TipoConsulta", TiposConsulta);
                    com.Parameters.AddWithValue("@UnidadNegocio", UnidadNegocio);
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

        public List<EntCatTipoAtencionMedica> GetTotalTiposAtencion(string FechaInicio, string FechaFin, string IdGeneros, string TiposConsulta, string UnidadNegocio, int IdEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerTotalTiposAtencion(FechaInicio, FechaFin, IdGeneros, TiposConsulta, UnidadNegocio, IdEmpresa);
                List<EntCatTipoAtencionMedica> LstTiposAtencion = new List<EntCatTipoAtencionMedica>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatTipoAtencionMedica TipoAtencionMedica = new EntCatTipoAtencionMedica();
                    TipoAtencionMedica.IdCatTipoAtencionMedica = Convert.ToInt32(dr["Empleados"]);
                    TipoAtencionMedica.DescTipoAtencionMedica = dr["DescTipoAtencionMedica"].ToString();
                    LstTiposAtencion.Add(TipoAtencionMedica);
                }
                return LstTiposAtencion;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerTotalTiposAtencionPorGenero(string FechaInicio, string FechaFin, string IdGeneros, string TiposConsulta, string UnidadesNegocio, int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ReporteAtencionMedicaGenero", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@FechaInicio", FechaInicio);
                    com.Parameters.AddWithValue("@FechaFin", FechaFin);
                    com.Parameters.AddWithValue("@Genero", IdGeneros);
                    com.Parameters.AddWithValue("@TipoConsulta", TiposConsulta);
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



        public List<EntGenero> GetTiposAtencionPorGenero(string FechaInicio, string FechaFin, string IdGeneros, string TiposConsulta, string UnidadesNegocio, int IdEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerTotalTiposAtencionPorGenero(FechaInicio, FechaFin, IdGeneros, TiposConsulta, UnidadesNegocio, IdEmpresa);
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

        private DataTable ObtenerTotalTiposAtencionPorTipoConsulta(string FechaInicio, string FechaFin, string IdGeneros, string TiposConsulta, string UnidadesNegocio, int IdEmpresa)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ReporteAtencionMedicaTipoConsulta", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@FechaInicio", FechaInicio);
                    com.Parameters.AddWithValue("@FechaFin", FechaFin);
                    com.Parameters.AddWithValue("@Genero", IdGeneros);
                    com.Parameters.AddWithValue("@TipoConsulta", TiposConsulta);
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

        public List<EntTipoConsulta> GetTotalTiposAtencionPorTipoConsulta(string FechaInicio, string FechaFin, string IdGeneros, string TiposConsulta, string UnidadesNegocio, int IdEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerTotalTiposAtencionPorTipoConsulta(FechaInicio, FechaFin, IdGeneros, TiposConsulta, UnidadesNegocio, IdEmpresa);
                List<EntTipoConsulta> LstTiposConsulta = new List<EntTipoConsulta>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntTipoConsulta TipoConsulta = new EntTipoConsulta();
                    TipoConsulta.idTipoConsulta = Convert.ToInt32(dr["TipoConsulta"]);
                    TipoConsulta.descTipoConsulta = dr["DescTipoConsulta"].ToString();
                    LstTiposConsulta.Add(TipoConsulta);
                }
                return LstTiposConsulta;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        } 

        private DataTable ObtenerResultadosArbol(string UnidadesNegocio, int IdEmpresa)
        {
            try {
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

        public List<EntCatUnidadNegocio> GetResultadosArbol(string UnidadesNegocio, int IdEmpresa)
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerResultadosArbol(UnidadesNegocio, IdEmpresa);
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
                    unidad.LugarTrabajo.RegionPlanta.DescCatRegionPlanta = dr["DesCatRegionPlanta"].ToString();
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio = new EntCatEstatalBinomio();
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.IdCatEstatalBinomio = Convert.ToInt32(dr["IdCatEstatalBinomio"]);
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.DescCatEstatalBinomio = dr["DescCatEstatalBinomio"].ToString();
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio = new EntCatTerritorio();
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.IdCatTerritorio = Convert.ToInt32(dr["IdCatTerritorio"]);
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.DescCatTerritorio = dr["DescCatTerritorio"].ToString();
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division = new EntCatDivision();
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.IdCatDivision = Convert.ToInt32(dr["IdCatDivision"]);
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.DescCatDivision = dr["DesCatDivision"].ToString();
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

        public DataTable ObtenerEnfermedadesGeneralesExcel(string FechaInicio, string FechaFin, string IdGeneros, string TiposConsulta, string UnidadesNegocio, int IdEmpresa)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ReporteAtencionEnfermedadesGralesExcel", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@FechaInicio", FechaInicio);
                    com.Parameters.AddWithValue("@FechaFin", FechaFin);
                    com.Parameters.AddWithValue("@Genero", IdGeneros);
                    com.Parameters.AddWithValue("@TipoConsulta", TiposConsulta);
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

        public DataTable ObtenerAtencionMedicaExcel(string FechaInicio, string FechaFin, string IdGeneros, string TiposConsulta, string UnidadesNegocio, int IdEmpresa)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand com = new SqlCommand("Spr_ReporteAtencionMedicaExcel", connection);
                com.CommandType = CommandType.StoredProcedure;
                com.Parameters.AddWithValue("@FechaInicio", FechaInicio);
                com.Parameters.AddWithValue("@FechaFin", FechaFin);
                com.Parameters.AddWithValue("@Genero", IdGeneros);
                com.Parameters.AddWithValue("@TipoConsulta", TiposConsulta);
                com.Parameters.AddWithValue("@UnidadNegocio", UnidadesNegocio);
                com.Parameters.AddWithValue("@IdEmpresa", IdEmpresa);
                SqlDataAdapter da = new SqlDataAdapter(com);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public DataTable ObtenerAreasSalud(string UnidadesNegocio, int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ReporteAtencionAreasSaludCubiertas", connection);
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

        public List<EntCatUnidadNegocio> GetAreasSalud(string UnidadesNegocio, int IdEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerAreasSalud(UnidadesNegocio, IdEmpresa);
                List<EntCatUnidadNegocio> lstUnidad = new List<EntCatUnidadNegocio>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatUnidadNegocio unidad = new EntCatUnidadNegocio();
                    unidad.LugarTrabajo = new EntCatLugaresTrabajo();
                    unidad.LugarTrabajo.RegionPlanta = new EntCatRegionPlanta();
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio = new EntCatEstatalBinomio();
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio = new EntCatTerritorio();
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division = new EntCatDivision();
                    unidad.LugarTrabajo.RegionPlanta.EstatalBinomio.Territorio.Division.AreaSalud = new EntCatAreaDeSalud();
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
    }
}