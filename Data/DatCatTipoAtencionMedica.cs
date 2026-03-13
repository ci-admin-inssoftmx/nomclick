using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Data.SqlClient;
using com.inssoftmx.Entity;
using System;

namespace com.inssoftmx.Data
{
    public class DatCatTipoAtencionMedica
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public DataTable ObtenerTipoAtencionMedicaEmpleado() {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdCatTipoAtencionMedica,DescTipoAtencionMedica FROM tb_CatTipoAtencionMedica");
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

        public List<EntGrupoEnfermedades> obtenerGrupoEnfermedades()
        {
            try {
                DataTable dt = new DataTable();
                dt = obtenerDatosGrupoEnfermedades();
                List<EntGrupoEnfermedades> ListEntGrupoEnfermedades = new List<EntGrupoEnfermedades>();

                foreach (DataRow dr in dt.Rows)
                {
                    EntGrupoEnfermedades entGrupoEnfermedades = new EntGrupoEnfermedades();
                    entGrupoEnfermedades.idGrupoEnfermedad = int.Parse(dr["idGrupoEnfermedad"].ToString());
                    entGrupoEnfermedades.descGrupoEnfermedad = dr["descGrupoEnfermedad"].ToString();

                    ListEntGrupoEnfermedades.Add(entGrupoEnfermedades);
                }

                return ListEntGrupoEnfermedades;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable obtenerDatosGrupoEnfermedades()
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdCatGrupoEnfermedad idGrupoEnfermedad, DescCatGrupoEnfermedad descGrupoEnfermedad from tb_CatGrupoEnfermedadesNotaEvolucion");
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

        public List<EntTipoConsulta> obtenerTipoConsulta()
        {
            try {
                DataTable dt = new DataTable();
                dt = obtenerDatosTipoConsulta();
                List<EntTipoConsulta> listEntTipoConsulta = new List<EntTipoConsulta>();

                foreach (DataRow dr in dt.Rows)
                {
                    EntTipoConsulta entTipoConsulta = new EntTipoConsulta();
                    entTipoConsulta.idTipoConsulta = int.Parse(dr["idTipoConsulta"].ToString());
                    entTipoConsulta.descTipoConsulta = dr["descTipoConsulta"].ToString();

                    listEntTipoConsulta.Add(entTipoConsulta);
                }

                return listEntTipoConsulta;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable obtenerDatosTipoConsulta()
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdCatTipoConsulta idTipoConsulta, DescTipoConsulta descTipoConsulta from tb_CatTipoConsultaNotaEvolucion");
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

        public List<EntCatTipoAtencionMedica> ObtenerTipoAtencionMedica() {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerTipoAtencionMedicaEmpleado();
                List<EntCatTipoAtencionMedica> TipoAtencionMedicaEmpleado = new List<EntCatTipoAtencionMedica>();

                foreach (DataRow dr in dt.Rows)
                {
                    EntCatTipoAtencionMedica TipoAtencion = new EntCatTipoAtencionMedica();
                    TipoAtencion.IdCatTipoAtencionMedica = int.Parse(dr["IdCatTipoAtencionMedica"].ToString());
                    TipoAtencion.DescTipoAtencionMedica = dr["DescTipoAtencionMedica"].ToString();

                    TipoAtencionMedicaEmpleado.Add(TipoAtencion);
                }

                return TipoAtencionMedicaEmpleado;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}