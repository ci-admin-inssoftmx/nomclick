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
    public class DatReporteMediciones
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        /// <summary>
        /// capa de datos para obtener el numero de generos para el repoorte de mediciones
        /// </summary>
        /// <param name="segmentacion"></param>
        /// <returns></returns>
        public List<EntGenero> obtenerLIstaCuentaGenero(EntSegmentacionOrganizacional segmentacion)
        {
            try
            {
                DataTable dt = tablaObtenerGenero(segmentacion);
                List<EntGenero> generos = new List<EntGenero>();

                foreach (DataRow dr in dt.Rows)
                {
                    EntGenero genero = new EntGenero();
                    genero.IdGenero = Convert.ToInt32(dr["Genero"]);
                    genero.DescGenero = dr["DescGenero"].ToString();
                    generos.Add(genero);
                }
                return generos;

            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        /// <summary>
        /// consulta a la base de datos para obtener el numero de generos para el reporte de mediciones
        /// </summary>
        /// <param name="Segmentacion"></param>
        /// <returns></returns>
        public DataTable tablaObtenerGenero(EntSegmentacionOrganizacional Segmentacion)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ReporteMedicionesReferenciaICFGenero", connection);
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

        public List<EntDatosReportesMediciones> obtenerLIstaDatosGraficaReferenciaICF(EntSegmentacionOrganizacional segmentacion)
        {
            try
            {
                DataTable dt = tablaObtenerReferenciasICF(segmentacion);
                List<EntDatosReportesMediciones> listDatosGraficaReferenciaICF = new List<EntDatosReportesMediciones>();
                foreach (DataRow dr in dt.Rows)
                {
                    listDatosGraficaReferenciaICF.Add(new EntDatosReportesMediciones(dr["referenciaMedicion"].ToString(), Convert.ToInt32(dr["nuMediciones"])));
                }
                return listDatosGraficaReferenciaICF;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable tablaObtenerReferenciasICF(EntSegmentacionOrganizacional Segmentacion)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ReporteMedicionesReferenciaICF", connection);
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

        public List<EntDatosReportesMediciones> obtenerLIstaDatosGraficaReferenciaCintura(EntSegmentacionOrganizacional segmentacion)
        {
            try
            {
                DataTable dt = tablaObtenerReferenciasCintura(segmentacion);
                List<EntDatosReportesMediciones> listDatosGraficaReferenciaCintura = new List<EntDatosReportesMediciones>();
                foreach (DataRow dr in dt.Rows)
                {
                    listDatosGraficaReferenciaCintura.Add(new EntDatosReportesMediciones(dr["referenciaCintura"].ToString(), Convert.ToInt32(dr["nuMediciones"])));
                }
                return listDatosGraficaReferenciaCintura;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable tablaObtenerReferenciasCintura(EntSegmentacionOrganizacional Segmentacion)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ReporteMedicionesReferenciaCintura", connection);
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

        public List<EntMedicion> obtenerListadatosExcelMediciones(EntSegmentacionOrganizacional segmentacion)
        {
            try
            {
                DataTable dt = tablaObtenerDatosExcel(segmentacion);
                List<EntMedicion> listDatosExcel = new List<EntMedicion>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntMedicion entidadMedicion = new EntMedicion();
                    entidadMedicion.IdMediciones = Convert.ToInt32(dr["idMedicion"]);
                    entidadMedicion.FechaMedicion = Convert.ToDateTime(dr["fechaMedicion"]).ToString("dd/MM/yyyy");
                    entidadMedicion.Empleado = new EntEmpleado();
                    entidadMedicion.Empleado.IdEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                    entidadMedicion.Empleado.nombreCompletoEmpleado = Convert.ToString(dr["nombreEmpleado"]);
                    entidadMedicion.Empleado.noColaborador = Convert.ToString(dr["colaborador"]);
                    entidadMedicion.Empleado.descGenero = Convert.ToString(dr["descGenero"]);
                    entidadMedicion.Empleado.edadEmpleado = Convert.ToString(dr["edad"]);
                    entidadMedicion.peso = Convert.ToString(dr["peso"] is DBNull ? "" : dr["peso"]);
                    entidadMedicion.talla = Convert.ToString(dr["talla"] is DBNull ? "" : dr["talla"]);
                    entidadMedicion.idExploracionFisica = Convert.ToInt32(dr["idExploFisica"] is DBNull ? 0 : dr["idExploFisica"]);
                    entidadMedicion.imc = Convert.ToString(dr["imc"] is DBNull ? "": dr["imc"]);
                    entidadMedicion.referenciaIMC = Convert.ToString(dr["referenciaIMC"] is DBNull ? "" : dr["referenciaIMC"]);
                    entidadMedicion.CinturaCms = Convert.ToDecimal(dr["cinturaCms"]);
                    entidadMedicion.ReferenciaCintura = new EntCatReferenciaCinturaMediciones();
                    entidadMedicion.ReferenciaCintura.IdCatReferenciaCintura = Convert.ToInt32(dr["idCatReferenciaCintura"]);
                    entidadMedicion.ReferenciaCintura.DescCatReferenciaCintura = Convert.ToString(dr["referenciaCintura"]);
                    entidadMedicion.FCP0 = Convert.ToInt32(dr["fCP0"]);
                    entidadMedicion.Columna1 = Convert.ToInt32(dr["columna1"]);
                    entidadMedicion.FCP1 = Convert.ToInt32(dr["fCP1"]);
                    entidadMedicion.Columna2 = Convert.ToInt32(dr["columna2"]);
                    entidadMedicion.FCP2 = Convert.ToInt32(dr["fCP2"]);
                    entidadMedicion.Columna3 = Convert.ToInt32(dr["columna3"]);
                    entidadMedicion.IndiceRuffier = Convert.ToDecimal(dr["indiceRuffier"]);
                    entidadMedicion.valorICFR = Convert.ToString(dr["valorICFR"]);
                    entidadMedicion.IdClasificacionRuffier = Convert.ToInt32(dr["idClasificacionIndiceRuffier"]);
                    entidadMedicion.referenciaDescRufier = Convert.ToString(dr["referenciaRuffier"]);
                    entidadMedicion.NoLagartijas = Convert.ToInt32(dr["noLagartijas"]);
                    entidadMedicion.IdClasificacionLagartijas = Convert.ToInt32(dr["idClasificacionLagartijas"]);
                    entidadMedicion.referenciaDescLagartijas = Convert.ToString(dr["referenciaLagartijas"]);
                    entidadMedicion.Columna4 = Convert.ToInt32(dr["columna4"]);
                    entidadMedicion.NoAbdominales = Convert.ToInt32(dr["noAbdominales"]);
                    entidadMedicion.IdClasificacionAbdominales = Convert.ToInt32(dr["idClasificacionAbdominales"]);
                    entidadMedicion.referenciaDescAbdominales = Convert.ToString(dr["referenciaAbdominales"]);
                    entidadMedicion.Columna5 = Convert.ToInt32(dr["columna5"]);
                    entidadMedicion.FlexibilidadMediciones = new EntCatFlexibilidadMediciones();
                    entidadMedicion.FlexibilidadMediciones.IdCatFlexibilidad = Convert.ToInt32(dr["idCatFlexibilidad"]);
                    entidadMedicion.FlexibilidadMediciones.DescCatFlexibilidad = Convert.ToString(dr["flexibilidad"]);
                    entidadMedicion.FlexibilidadMediciones.ICFFlexibilidad = Convert.ToInt32(dr["idClasificacionFlexibilidad"]);
                    entidadMedicion.FlexibilidadMediciones.ReferenciaFlexibilidad = Convert.ToString(dr["referenciaFlexibilidad"]);
                    entidadMedicion.ClasificacionIGCF = Convert.ToString(dr["calificacionIGCF"]);
                    entidadMedicion.ReferenciaIGCF = Convert.ToString(dr["referenciaIGCF"]);
                    entidadMedicion.referenciaGeneral = Convert.ToString(dr["referenciaGeneral"]);
                    entidadMedicion.TensionArterialSistolica = Convert.ToDecimal(dr["tas"]);
                    entidadMedicion.TensionArterialDistolica = Convert.ToDecimal(dr["tad"]);
                    entidadMedicion.IdCatReferenciaTA = Convert.ToInt32(dr["idCatReferenciaTA"]);
                    entidadMedicion.referenciaTensionArterial = Convert.ToString(dr["referenciaTensionArterial"]);
                    entidadMedicion.Glucosa = Convert.ToInt32(dr["glucosa"]);
                    entidadMedicion.IdCatReferenciaGlucosa = Convert.ToInt32(dr["idCatReferenciaGlucosa"]);
                    entidadMedicion.referenciaGlucosa = Convert.ToString(dr["referenciaGlucosa"]);
                    entidadMedicion.Colesterol = Convert.ToInt32(dr["colesterol"]);
                    entidadMedicion.IdCatReferenicaColesterol = Convert.ToInt32(dr["idCatReferenciaColesterol"]);
                    entidadMedicion.referenciaColesterol = Convert.ToString(dr["referenciaColesterol"]);
                    entidadMedicion.Trigliceridos = Convert.ToInt32(dr["trigliceridos"]);
                    entidadMedicion.IdCatReferenciaTrigliceridos = Convert.ToInt32(dr["idCatReferenciaTrigliceridos"]);
                    entidadMedicion.referenciaTri = Convert.ToString(dr["referenciaTri"]);
                    listDatosExcel.Add(entidadMedicion);
                }
                return listDatosExcel;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable tablaObtenerDatosExcel(EntSegmentacionOrganizacional Segmentacion)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ReporteMedicionesExcel", connection);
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

    }
}
