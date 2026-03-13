using com.inssoftmx.Entity;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Collections.Generic;


namespace com.inssoftmx.Data
{
    public class DatSegmentacionOrganizacional 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public int InsertSegmentacionOrganizacional(int IdEmpleado, string privilegios)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_InsertPrivilegios", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@IdEmpleado", IdEmpleado);
                    com.Parameters.AddWithValue("@IdPrivilegios", privilegios);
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

        public int UpdateSegmentacionOrganizacional(int IdEmpleado, string privilegios)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_UpdatePrivilegios", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@IdEmpleado", IdEmpleado);
                    com.Parameters.AddWithValue("@IdPrivilegios", privilegios);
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

        public DataTable ObtenerSegmentacionOrganizacional(int idEmpleado)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdSegmentacionOrganizacional,IdAreaSalud,IdDivision,IdTerritorio, " +
                                 "IdEstatalBinomio, IdRegionPlanta, IdLugarTrabajo, IdUnidadNegocio " +
                                 "from tb_SegmentacionOrganizacionalEmpleado WHERE IdEmpleado=" + idEmpleado + "");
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

        public EntSegmentacionOrganizacional GetListSegmentacionOrganizacional(int idEmpleado)
        {
            try {
                DataTable table = ObtenerSegmentacionOrganizacional(idEmpleado);
                //List<EntSegmentacionOrganizacional> lst = new List<EntSegmentacionOrganizacional>();
                EntSegmentacionOrganizacional EntEmp = new EntSegmentacionOrganizacional();
                foreach (DataRow dr in table.Rows)
                {
                    EntEmp.IdAreaSalud = dr["IdAreaSalud"].ToString();
                    EntEmp.IdDivision = dr["IdDivision"].ToString();
                    EntEmp.IdTerritorio = dr["IdTerritorio"].ToString();
                    EntEmp.IdEstatalBinomio = dr["IdEstatalBinomio"].ToString();
                    EntEmp.IdRegionPlanta = dr["IdRegionPlanta"].ToString();
                    EntEmp.IdLugarTrabajo = dr["IdLugarTrabajo"].ToString();
                    EntEmp.IdUnidadNegocio = dr["IdUnidadNegocio"].ToString();
                    //lst.Add(EntEmp);
                }
                //return lst;
                return EntEmp;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable BuscarColaborador(string NoColaborador , int idEmpresa)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdEmpleado,NoColaborador from tb_Empleados WHERE NoColaborador='" + NoColaborador + "'and IdEmpresa="+ idEmpresa + "");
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
        public EntEmpleado GetEmpleado(string NoColaborador, int idEmpresa)
        {
            try
            {
                DataTable table = BuscarColaborador(NoColaborador, idEmpresa);
                EntEmpleado EntEmp = new EntEmpleado();
                foreach (DataRow dr in table.Rows)
                {
               
                    EntEmp.IdEmpleado = Convert.ToInt32(dr["IdEmpleado"].ToString());
                    EntEmp.NoColaborador = dr["NoColaborador"].ToString();
                   
                }
                return EntEmp;

            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }



        public DataTable obtenerDatosUnidadNegocio(int idEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select idUnidadNegocio from tb_SegmentacionOrganizacionalEmpleado where IdEmpleado=" + idEmpleado + "");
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
        public EntSegmentacionOrganizacional UnidadNegocio(int idEmpleado)
        {
            try
            {
                DataTable table = obtenerDatosUnidadNegocio(idEmpleado);
                EntSegmentacionOrganizacional EntEmp = new EntSegmentacionOrganizacional();
                foreach (DataRow dr in table.Rows)
                {
                    EntEmp.IdUnidadNegocio = dr["idUnidadNegocio"].ToString();
                }

                return EntEmp;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerPrivilegios(string Privilegios, int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_PrivilegiosConsultaAlta", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@UnidadNegocio", Privilegios);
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

        public List<EntCatUnidadNegocio> GetPrivilegios(string Privilegios, int IdEmpresa)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerPrivilegios(Privilegios, IdEmpresa);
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

        public string validarEmpleado(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string LineasAfectadas = "";
                    SqlCommand com = new SqlCommand("  select top 1 case when EXISTS(select IdEmpleado from tb_SegmentacionOrganizacionalEmpleado where IdEmpleado = "+IdEmpresa+") "+
                                                    "then 1 when  not exists(select IdEmpleado from tb_SegmentacionOrganizacionalEmpleado where IdEmpleado = " + IdEmpresa + ") " +
                                                    "then 0 end from tb_SegmentacionOrganizacionalEmpleado", connection);
                    connection.Open();
                    LineasAfectadas = com.ExecuteScalar().ToString();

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