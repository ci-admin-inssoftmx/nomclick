using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatMedicion
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public int altaMedicion(EntMedicion newMedicion)
        {
            StringBuilder Query = new StringBuilder();

            int LineasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    Query.Append(@"INSERT INTO tb_Mediciones (
                                        IdEmpleado, FechaMedicion,CinturaCms,IdCatReferenciaCintura,
                                        FCP0,Columna1,FCP1,Columna2,FCP2,Columna3,IndiceRuffier,IdClasificacionIndiceRuffier,
                                        NoLagartijas,IdClasificacionLagartijas,Columna4,
	                                    NoAbdominales,IdClasificacionAbdominales,Columna5,
                                        IdCatFlexibilidad,IdClasificacionFlexibilidad,
                                        CalificacionIGCF,ReferenciaIGCF,
                                        TensionArterialSistolica,TensionArterialDiastolica,IdCatReferenciaTA,
                                        Glucosa,IdCatReferenciaGlucosa,
                                        Colesterol,IdCatReferenciaColesterol,
                                        Trigliceridos,IdCatReferenciaTrigliceridos, idMedico) 
                                values (" + newMedicion.Empleado.IdEmpleado + ",'" + newMedicion.FechaMedicion + "'," + newMedicion.CinturaCms + "," + newMedicion.ReferenciaCintura.IdCatReferenciaCintura +
                                "," + newMedicion.FCP0 + "," + newMedicion.Columna1 + "," + newMedicion.FCP1 + "," + newMedicion.Columna2 + "," + newMedicion.FCP2 + "," + newMedicion.Columna3 + "," + newMedicion.IndiceRuffier + "," + newMedicion.IdClasificacionRuffier +
                                "," + newMedicion.NoLagartijas + "," + newMedicion.IdClasificacionLagartijas + "," + newMedicion.Columna4 +
                                "," + newMedicion.NoAbdominales + "," + newMedicion.IdClasificacionAbdominales + "," + newMedicion.Columna5 +
                                "," + newMedicion.FlexibilidadMediciones.IdCatFlexibilidad + "," + newMedicion.FlexibilidadMediciones.ICFFlexibilidad +
                                "," + newMedicion.ClasificacionIGCF + "," + newMedicion.ReferenciaIGCF +
                                "," + newMedicion.TensionArterialSistolica + "," + newMedicion.TensionArterialDistolica + "," + newMedicion.IdCatReferenciaTA +
                                "," + newMedicion.Glucosa + "," + newMedicion.IdCatReferenciaGlucosa +
                                "," + newMedicion.Colesterol + "," + newMedicion.IdCatReferenicaColesterol +
                                "," + newMedicion.Trigliceridos + "," + newMedicion.IdCatReferenciaTrigliceridos +
                                "," + newMedicion.idMedico +
                                ")");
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

        public int actualizaMedicion(EntMedicion newMedicion)
        {
            StringBuilder query = new StringBuilder();
            int lineasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    query.Append(" UPDATE tb_Mediciones " +
                " SET CinturaCms = " + newMedicion.CinturaCms + ", " +
                " IdCatReferenciaCintura = " + newMedicion.ReferenciaCintura.IdCatReferenciaCintura + ", " +
                " FCP0 = " + newMedicion.FCP0 + ", " +
                " Columna1 = " + newMedicion.Columna1 + ", " +
                " FCP1 = " + newMedicion.FCP1 + ", " +
                " Columna2 = " + newMedicion.Columna2 + ", " +
                " FCP2 = " + newMedicion.FCP2 + ", " +
                " Columna3 = " + newMedicion.Columna3 + ", " +
                " IndiceRuffier = " + newMedicion.IndiceRuffier + ", " +
                " IdClasificacionIndiceRuffier =" + newMedicion.IdClasificacionRuffier + ", " +
                " NoLagartijas = " + newMedicion.NoLagartijas + ", " +
                " IdClasificacionLagartijas = " + newMedicion.IdClasificacionLagartijas + ", " +
                " Columna4 = " + newMedicion.Columna4 + ", " +
                " NoAbdominales = " + newMedicion.NoAbdominales + "," +
                " IdClasificacionAbdominales = " + newMedicion.IdClasificacionAbdominales + "," +
                " Columna5 = " + newMedicion.Columna5 + ", " +
                " IdCatFlexibilidad = " + newMedicion.FlexibilidadMediciones.IdCatFlexibilidad + "," +
                " IdClasificacionFlexibilidad = " + newMedicion.FlexibilidadMediciones.ICFFlexibilidad + ", " +
                " CalificacionIGCF = " + newMedicion.ClasificacionIGCF + "," +
                " ReferenciaIGCF = " + newMedicion.ReferenciaIGCF + ", " +
                " TensionArterialSistolica = " + newMedicion.TensionArterialSistolica + "," +
                " TensionArterialDiastolica = " + newMedicion.TensionArterialDistolica + "," +
                " IdCatReferenciaTA = " + newMedicion.IdCatReferenciaTA + ", " +
                " Glucosa = " + newMedicion.Glucosa + "," +
                " IdCatReferenciaGlucosa = " + newMedicion.IdCatReferenciaGlucosa + "," +
                " Colesterol =" + newMedicion.Colesterol + "," +
                " IdCatReferenciaColesterol = " + newMedicion.IdCatReferenicaColesterol + ", " +
                " Trigliceridos =" + newMedicion.Trigliceridos + "," +
                " IdCatReferenciaTrigliceridos = " + newMedicion.IdCatReferenciaTrigliceridos + "," +
                " idMedico = " + newMedicion.idMedico + " where IdMedicion = " + newMedicion.IdMediciones);
                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    lineasAfectadas = com.ExecuteNonQuery();

                    return lineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int existeMedicion(int idEmpleado, string fecha)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = obtenerRegistro(idEmpleado, fecha);

                if (dt.Rows.Count == 0)
                {
                    return 0;
                }
                else
                {
                    return Convert.ToInt32(dt.Rows[0]["idMedicion"]);
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable obtenerRegistro(int idEmpleado, string fecha)
        {

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append($@"select top 1 * from tb_Mediciones where IdEmpleado = " + idEmpleado + " and FechaMedicion = '" + fecha + "'");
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

        public List<EntMedicion> obtenerDatosMedicionesPorIdEmpleado(int idEmpleado)
        {
            try
            {
                DataTable table = obtenerMedicionesPorIdEmpleado(idEmpleado);
                List<EntMedicion> listaEntidadMedicion = new List<EntMedicion>();
                foreach (DataRow dr in table.Rows)
                {
                    EntMedicion entidadMedicion = new EntMedicion();
                    entidadMedicion.IdMediciones = Convert.ToInt32(dr["idMedicion"]);
                    entidadMedicion.Empleado = new EntEmpleado();
                    entidadMedicion.Empleado.IdEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                    entidadMedicion.medico = Convert.ToString(dr["nombreMedico"]);
                    entidadMedicion.imc = Convert.ToString(dr["imc"]);
                    entidadMedicion.FechaMedicion = Convert.ToDateTime(dr["fechaMedicion"]).ToString("dd/MM/yyyy");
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
                    entidadMedicion.FlexibilidadMediciones.ICFFlexibilidad = Convert.ToInt32(dr["idClasificacionFlexibilidad"]);
                    entidadMedicion.FlexibilidadMediciones.ReferenciaFlexibilidad = Convert.ToString(dr["referenciaFlexibilidad"]);
                    entidadMedicion.ClasificacionIGCF = Convert.ToString(dr["calificacionIGCF"]);
                    entidadMedicion.ReferenciaIGCF = Convert.ToString(dr["referenciaIGCF"]);
                    entidadMedicion.referenciaGeneral = Convert.ToString(dr["referenciaGeneral"]);
                    entidadMedicion.TensionArterialSistolica = Convert.ToDecimal(dr["tas"]);
                    entidadMedicion.TensionArterialDistolica = Convert.ToDecimal(dr["tad"]);
                    entidadMedicion.IdCatReferenciaTA = Convert.ToInt32(dr["idCatReferenciaTA"]);
                    entidadMedicion.Glucosa = Convert.ToInt32(dr["glucosa"]);
                    entidadMedicion.IdCatReferenciaGlucosa = Convert.ToInt32(dr["idCatReferenciaGlucosa"]);
                    entidadMedicion.referenciaGlucosa = Convert.ToString(dr["referenciaGlucosa"]);
                    entidadMedicion.Colesterol = Convert.ToInt32(dr["colesterol"]);
                    entidadMedicion.IdCatReferenicaColesterol = Convert.ToInt32(dr["idCatReferenciaColesterol"]);
                    entidadMedicion.referenciaColesterol = Convert.ToString(dr["referenciaColesterol"]);
                    entidadMedicion.Trigliceridos = Convert.ToInt32(dr["trigliceridos"]);
                    entidadMedicion.IdCatReferenciaTrigliceridos = Convert.ToInt32(dr["idCatReferenciaTrigliceridos"]);
                    entidadMedicion.referenciaTri = Convert.ToString(dr["referenciaTri"]);
                    listaEntidadMedicion.Add(entidadMedicion);
                }
                return listaEntidadMedicion;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable obtenerMedicionesPorIdEmpleado(int idEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT TOP 1000 IdMedicion idMedicion   " +
                                 ",med.IdEmpleado idEmpleado  " +
                                 ", CONCAT(dbo.decryptValue(medico.Nombres), ' ', dbo.decryptValue(medico.ApellidoPaterno), ' ', dbo.decryptValue(medico.ApellidoMaterno)) nombreMedico " +
                                 ",med.FechaMedicion fechaMedicion  " +
                                 ",exploFisica.Peso peso " +
                                 ",exploFisica.Talla talla " +
                                 ",exploFisica.IdExploracionFisicaA idExploFisica " +
                                 ",exploFisica.IMC imc " +
                                 ",med.CinturaCms cinturaCms  " +
                                 ",med.IdCatReferenciaCintura idCatReferenciaCintura  " +
                                 ",catRefMed.DescCatReferenciaCintura  referenciaCintura  " +
                                 ",med.FCP0  fCP0  " +
                                 ",med.Columna1 columna1  " +
                                 ",med.FCP1 fCP1  " +
                                 ",med.Columna2 columna2  " +
                                 ",med.FCP2 fCP2  " +
                                 ",med.Columna3 columna3  " +
                                 ",med.IndiceRuffier indiceRuffier  " +
                                 ",med.IdClasificacionIndiceRuffier idClasificacionIndiceRuffier  " +
                                 ",catClasiMedRuf.ValorICF valorICFR  " +
                                 ",catClasiMedRuf.DiagnosticoClasificacion referenciaRuffier  " +
                                 ",med.NoLagartijas noLagartijas  " +
                                 ",med.IdClasificacionLagartijas idClasificacionLagartijas  " +
                                 ",catClasiMedLagar.DiagnosticoClasificacion referenciaLagartijas  " +
                                 ",med.Columna4 columna4  " +
                                 ",med.NoAbdominales noAbdominales  " +
                                 ",med.IdClasificacionAbdominales idClasificacionAbdominales  " +
                                 ",catClasiMedAbdo.DiagnosticoClasificacion referenciaAbdominales  " +
                                 ",med.Columna5 columna5  " +
                                 ",med.IdCatFlexibilidad idCatFlexibilidad  " +
                                 ",med.IdClasificacionFlexibilidad idClasificacionFlexibilidad  " +
                                 ",catFlexiMed.ReferenciaFlexibilidad referenciaFlexibilidad  " +
                                 ",med.CalificacionIGCF calificacionIGCF  " +
                                 ",med.ReferenciaIGCF referenciaIGCF  " +
                                 ",catClasiMedICFGeneral.DiagnosticoClasificacion referenciaGeneral  " +
                                 ",med.TensionArterialSistolica tas  " +
                                 ",med.TensionArterialDiastolica tad  " +
                                 ",med.IdCatReferenciaTA idCatReferenciaTA  " +
                                 ",med.Glucosa glucosa  " +
                                 ",med.IdCatReferenciaGlucosa idCatReferenciaGlucosa  " +
                                 ",cRMGlucosa.DescCatReferencia referenciaGlucosa  " +
                                 ",med.Colesterol colesterol  " +
                                 ",med.IdCatReferenciaColesterol idCatReferenciaColesterol  " +
                                 ",cRMColesterol.DescCatReferencia referenciaColesterol  " +
                                 ",med.Trigliceridos trigliceridos  " +
                                 ",med.IdCatReferenciaTrigliceridos idCatReferenciaTrigliceridos  " +
                                 ",cRMTri.DescCatReferencia referenciaTri  " +
                                  " FROM tb_Mediciones med    " +
                                  " FULL OUTER JOIN tb_CatReferenciaCinturaMediciones catRefMed on med.IdCatReferenciaCintura = catRefMed.IdCatReferenciaCintura    " +
                                  " FULL OUTER JOIN tb_CatClasificacionMediciones catClasiMedRuf on med.IdClasificacionIndiceRuffier = catClasiMedRuf.IdClasificacion    " +
                                  " FULL OUTER JOIN tb_CatClasificacionMediciones catClasiMedLagar on med.IdClasificacionLagartijas = catClasiMedLagar.IdClasificacion    " +
                                  " FULL OUTER JOIN tb_CatClasificacionMediciones catClasiMedAbdo on med.IdClasificacionAbdominales = catClasiMedAbdo.IdClasificacion    " +
                                  " FULL OUTER JOIN tb_CatFlexibilidadMediciones catFlexiMed on med.IdCatFlexibilidad = catFlexiMed.IdCatFlexibilidad    " +
                                  " FULL OUTER JOIN tb_CatClasificacionMediciones catClasiMedICFGeneral on med.ReferenciaIGCF = catClasiMedICFGeneral.ValorICF    " +
                                  " FULL OUTER JOIN tb_CatReferenciasMediciones cRMGlucosa on med.IdCatReferenciaGlucosa = cRMGlucosa.IdCatReferencia   " +
                                  " FULL OUTER JOIN tb_CatReferenciasMediciones cRMColesterol on med.IdCatReferenciaColesterol = cRMColesterol.IdCatReferencia   " +
                                  " FULL OUTER JOIN tb_CatReferenciasMediciones cRMTri on med.IdCatReferenciaTrigliceridos = cRMTri.IdCatReferencia   " +
                                  " FULL OUTER JOIN tb_ExploracionFisicaA exploFisica on med.IdEmpleado = exploFisica.IdEmpleado and med.FechaMedicion = exploFisica.Fecha " +
                                  " FULL OUTER JOIN tb_Empleados medico on med.idMedico = medico.IdEmpleado " +
                                  " where med.IdEmpleado =   " + idEmpleado + " order by FechaMedicion desc ");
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

        public EntMedicion obtenerDatosMedicionesPorIdMediciones(int idMedicion)
        {
            try
            {
                DataTable table = obtenerMedicionesPorIdMediciones(idMedicion);
                EntMedicion entidadMedicion = new EntMedicion();
                foreach (DataRow dr in table.Rows)
                {
                    entidadMedicion.IdMediciones = Convert.ToInt32(dr["idMedicion"]);
                    entidadMedicion.Empleado = new EntEmpleado();
                    entidadMedicion.Empleado.IdEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                    entidadMedicion.imc = Convert.ToString(dr["imc"]);
                    entidadMedicion.peso = Convert.ToString(dr["peso"]);
                    entidadMedicion.talla = Convert.ToString(dr["talla"]);
                    entidadMedicion.FechaMedicion = Convert.ToDateTime(dr["fechaMedicion"]).ToString("dd/MM/yyyy");
                    entidadMedicion.idExploracionFisica = Convert.ToInt32(dr["idExploFisica"]);
                    entidadMedicion.CinturaCms = Convert.ToDecimal(dr["cinturaCms"] is DBNull ? 0.0 : dr["cinturaCms"]);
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
                    entidadMedicion.FlexibilidadMediciones.ICFFlexibilidad = Convert.ToInt32(dr["idClasificacionFlexibilidad"]);
                    entidadMedicion.FlexibilidadMediciones.ReferenciaFlexibilidad = Convert.ToString(dr["referenciaFlexibilidad"]);
                    entidadMedicion.ClasificacionIGCF = Convert.ToString(dr["calificacionIGCF"]);
                    entidadMedicion.ReferenciaIGCF = Convert.ToString(dr["referenciaIGCF"]);
                    entidadMedicion.referenciaGeneral = Convert.ToString(dr["referenciaGeneral"]);
                    entidadMedicion.TensionArterialSistolica = Convert.ToDecimal(dr["tas"]);
                    entidadMedicion.TensionArterialDistolica = Convert.ToDecimal(dr["tad"]);
                    entidadMedicion.IdCatReferenciaTA = Convert.ToInt32(dr["idCatReferenciaTA"]);
                    entidadMedicion.Glucosa = Convert.ToInt32(dr["glucosa"]);
                    entidadMedicion.IdCatReferenciaGlucosa = Convert.ToInt32(dr["idCatReferenciaGlucosa"]);
                    entidadMedicion.referenciaGlucosa = Convert.ToString(dr["referenciaGlucosa"]);
                    entidadMedicion.Colesterol = Convert.ToInt32(dr["colesterol"]);
                    entidadMedicion.IdCatReferenicaColesterol = Convert.ToInt32(dr["idCatReferenciaColesterol"]);
                    entidadMedicion.referenciaColesterol = Convert.ToString(dr["referenciaColesterol"]);
                    entidadMedicion.Trigliceridos = Convert.ToInt32(dr["trigliceridos"]);
                    entidadMedicion.IdCatReferenciaTrigliceridos = Convert.ToInt32(dr["idCatReferenciaTrigliceridos"]);
                    entidadMedicion.referenciaTri = Convert.ToString(dr["referenciaTri"]);
                }
                return entidadMedicion;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable obtenerMedicionesPorIdMediciones(int idMedicion)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT TOP 1000 IdMedicion idMedicion   " +
                                ",med.IdEmpleado idEmpleado  " +
                                 ", CONCAT(dbo.decryptValue(medico.Nombres), ' ', dbo.decryptValue(medico.ApellidoPaterno), ' ', dbo.decryptValue(medico.ApellidoMaterno)) nombreMedico " +
                                 ",med.FechaMedicion fechaMedicion  " +
                                 ",exploFisica.Peso peso " +
                                 ",exploFisica.Talla talla " +
                                 ",exploFisica.IdExploracionFisicaA idExploFisica " +
                                 ",exploFisica.IMC imc " +
                                 ",med.CinturaCms cinturaCms  " +
                                 ",med.IdCatReferenciaCintura idCatReferenciaCintura  " +
                                 ",catRefMed.DescCatReferenciaCintura  referenciaCintura  " +
                                 ",med.FCP0  fCP0  " +
                                 ",med.Columna1 columna1  " +
                                 ",med.FCP1 fCP1  " +
                                 ",med.Columna2 columna2  " +
                                 ",med.FCP2 fCP2  " +
                                 ",med.Columna3 columna3  " +
                                 ",med.IndiceRuffier indiceRuffier  " +
                                 ",med.IdClasificacionIndiceRuffier idClasificacionIndiceRuffier  " +
                                 ",catClasiMedRuf.ValorICF valorICFR  " +
                                 ",catClasiMedRuf.DiagnosticoClasificacion referenciaRuffier  " +
                                 ",med.NoLagartijas noLagartijas  " +
                                 ",med.IdClasificacionLagartijas idClasificacionLagartijas  " +
                                 ",catClasiMedLagar.DiagnosticoClasificacion referenciaLagartijas  " +
                                 ",med.Columna4 columna4  " +
                                 ",med.NoAbdominales noAbdominales  " +
                                 ",med.IdClasificacionAbdominales idClasificacionAbdominales  " +
                                 ",catClasiMedAbdo.DiagnosticoClasificacion referenciaAbdominales  " +
                                 ",med.Columna5 columna5  " +
                                 ",med.IdCatFlexibilidad idCatFlexibilidad  " +
                                 ",med.IdClasificacionFlexibilidad idClasificacionFlexibilidad  " +
                                 ",catFlexiMed.ReferenciaFlexibilidad referenciaFlexibilidad  " +
                                 ",med.CalificacionIGCF calificacionIGCF  " +
                                 ",med.ReferenciaIGCF referenciaIGCF  " +
                                 ",catClasiMedICFGeneral.DiagnosticoClasificacion referenciaGeneral  " +
                                 ",med.TensionArterialSistolica tas  " +
                                 ",med.TensionArterialDiastolica tad  " +
                                 ",med.IdCatReferenciaTA idCatReferenciaTA  " +
                                 ",med.Glucosa glucosa  " +
                                 ",med.IdCatReferenciaGlucosa idCatReferenciaGlucosa  " +
                                 ",cRMGlucosa.DescCatReferencia referenciaGlucosa  " +
                                 ",med.Colesterol colesterol  " +
                                 ",med.IdCatReferenciaColesterol idCatReferenciaColesterol  " +
                                 ",cRMColesterol.DescCatReferencia referenciaColesterol  " +
                                 ",med.Trigliceridos trigliceridos  " +
                                 ",med.IdCatReferenciaTrigliceridos idCatReferenciaTrigliceridos  " +
                                 ",cRMTri.DescCatReferencia referenciaTri  " +
                                  " FROM tb_Mediciones med    " +
                                  " FULL OUTER JOIN tb_CatReferenciaCinturaMediciones catRefMed on med.IdCatReferenciaCintura = catRefMed.IdCatReferenciaCintura    " +
                                  " FULL OUTER JOIN tb_CatClasificacionMediciones catClasiMedRuf on med.IdClasificacionIndiceRuffier = catClasiMedRuf.IdClasificacion    " +
                                  " FULL OUTER JOIN tb_CatClasificacionMediciones catClasiMedLagar on med.IdClasificacionLagartijas = catClasiMedLagar.IdClasificacion    " +
                                  " FULL OUTER JOIN tb_CatClasificacionMediciones catClasiMedAbdo on med.IdClasificacionAbdominales = catClasiMedAbdo.IdClasificacion    " +
                                  " FULL OUTER JOIN tb_CatFlexibilidadMediciones catFlexiMed on med.IdCatFlexibilidad = catFlexiMed.IdCatFlexibilidad    " +
                                  " FULL OUTER JOIN tb_CatClasificacionMediciones catClasiMedICFGeneral on med.ReferenciaIGCF = catClasiMedICFGeneral.ValorICF    " +
                                  " FULL OUTER JOIN tb_CatReferenciasMediciones cRMGlucosa on med.IdCatReferenciaGlucosa = cRMGlucosa.IdCatReferencia   " +
                                  " FULL OUTER JOIN tb_CatReferenciasMediciones cRMColesterol on med.IdCatReferenciaColesterol = cRMColesterol.IdCatReferencia   " +
                                  " FULL OUTER JOIN tb_CatReferenciasMediciones cRMTri on med.IdCatReferenciaTrigliceridos = cRMTri.IdCatReferencia   " +
                                  " FULL OUTER JOIN tb_ExploracionFisicaA exploFisica on med.IdEmpleado = exploFisica.IdEmpleado and med.FechaMedicion = exploFisica.Fecha " +
                                  " FULL OUTER JOIN tb_Empleados medico on med.idMedico = medico.IdEmpleado " +
                                  " where med.IdMedicion = " + idMedicion);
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
    }
}