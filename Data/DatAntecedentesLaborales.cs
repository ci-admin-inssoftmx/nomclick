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
    public class DatAntecedentesLaborales 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public int InsertarAntecedentesLaboralesSinInfo(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserLaborales = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append("insert into tb_AntecedentesLaborales (IdEmpleado, EmpresaAntecedenteLaboral,PuestoEmpresaAntecedenteLaboral,DuracionPustoAntecedenteLaboral,AntecedenteRTEP) " +
                                 "values(" + IdEmpleado + ", null, null, null,null)");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    InserLaborales = com.ExecuteNonQuery();

                    return InserLaborales;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public int UpdateAntecedentesLaboralesSinInfo(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserLaborales = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append("Update tb_AntecedentesLaborales set IdEmpleado=" + IdEmpleado + ", EmpresaAntecedenteLaboral=null,PuestoEmpresaAntecedenteLaboral=null,DuracionPustoAntecedenteLaboral=null,AntecedenteRTEP=null ");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    InserLaborales = com.ExecuteNonQuery();

                    return InserLaborales;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public int InsertarAntecedentesLaborales(List<EntAntecedentesLaborales> EntAntecedentesLaborales,int regresoIdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserLaborales = 0;
                    foreach (EntAntecedentesLaborales AntLAb in EntAntecedentesLaborales)
                    {
                        StringBuilder Query = new StringBuilder();
                        //EntAntecedentesLaborales AntLAb = new Entity.EntAntecedentesLaborales();
                        Query.Append("insert into tb_AntecedentesLaborales (IdEmpleado, EmpresaAntecedenteLaboral,PuestoEmpresaAntecedenteLaboral,DuracionPustoAntecedenteLaboral,AntecedenteRTEP) " +
                                     "values(" + regresoIdEmpleado + ", '" + AntLAb.EmpresaAntecedenteLaboral + "', '" + AntLAb.PuestoEmpresaAntecedenteLaboral + "', '" + AntLAb.DuracionPustoAntecedenteLaboral + "','" + AntLAb.AntecedenteRTEP + "')");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        InserLaborales = com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return InserLaborales;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int InsertarRespuestasPregutasHistoriaClinica(List<EntRespuestasPreguntasHistoriaClinica> EntRespuestasPreguntas, int IdHistoria)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserLaborales = 0;
                    foreach (EntRespuestasPreguntasHistoriaClinica EntRespueta in EntRespuestasPreguntas)
                    {
                        StringBuilder Query = new StringBuilder();
                        //EntAntecedentesLaborales AntLAb = new Entity.EntAntecedentesLaborales();
                        Query.Append("INSERT INTO dbo.tb_RespuestasPreguntasHistoriaClinica ( IdPreguntaSeccion ,DetalleRespuesta ,IdHistoriaClinica) " +
                                     "values(" + EntRespueta.PreguntaSeccion.IdPreguntaSeccion + ", '" + EntRespueta.DetalleRespuesta + "', " + IdHistoria + ")");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        InserLaborales = com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return InserLaborales;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int UpdateRespuestasPregutasHistoriaClinica(List<EntRespuestasPreguntasHistoriaClinica> EntRespuestasPreguntas, int IdHistoria)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserLaborales = 0;
                    foreach (EntRespuestasPreguntasHistoriaClinica EntRespueta in EntRespuestasPreguntas)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("Update tb_RespuestasPreguntasHistoriaClinica set DetalleRespuesta='" + EntRespueta.DetalleRespuesta + "' ,IdHistoriaClinica=" + IdHistoria + " " +
                                      " Where IdHistoriaClinica=" + IdHistoria + " and  IdPreguntaSeccion =" + EntRespueta.PreguntaSeccion.IdPreguntaSeccion + "");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        InserLaborales = com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return InserLaborales;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public DataTable BuscoHistoriaClinicaEmpleado(int IdEmpleado, string Fecha)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdHistoriaClinica FROM tb_HistoriaClinica WHERE IdEmpleado= " + IdEmpleado + " AND FechaHistoriaClinica='" + Fecha + "' ");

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

        public DataTable SelectDatosModLaboral(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select EmpresaAntecedenteLaboral,PuestoEmpresaAntecedenteLaboral,DuracionPustoAntecedenteLaboral, AntecedenteRTEP " +
                                 " from tb_AntecedentesLaborales where IdEmpleado = " + IdEmpleado + " ORDER BY IdAntecedenteLaboral asc ");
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

        public List<EntAntecedentesLaborales> lstSelectModLab(int IdEmpleado)
        {
            DataTable dt = new DataTable();
            dt = SelectDatosModLaboral(IdEmpleado);
            List<EntAntecedentesLaborales> lst = new List<EntAntecedentesLaborales>();
            foreach (DataRow dr in dt.Rows)
            {
                EntAntecedentesLaborales lab = new EntAntecedentesLaborales();
                lab.EmpresaAntecedenteLaboral = dr["EmpresaAntecedenteLaboral"].ToString();
                lab.PuestoEmpresaAntecedenteLaboral = dr["PuestoEmpresaAntecedenteLaboral"].ToString();
                lab.DuracionPustoAntecedenteLaboral = dr["DuracionPustoAntecedenteLaboral"].ToString();
                lab.AntecedenteRTEP = dr["AntecedenteRTEP"].ToString();
                lst.Add(lab);
            }
            return lst;
        }
        public int updateAntecedentesLaborales(List<EntAntecedentesLaborales> EntAntecedentesLaborales, int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserLaborales = 0;
                    foreach (EntAntecedentesLaborales AntLAb in EntAntecedentesLaborales)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("update tb_AntecedentesLaborales set EmpresaAntecedenteLaboral= '" + AntLAb.EmpresaAntecedenteLaboral + "',PuestoEmpresaAntecedenteLaboral= '" + AntLAb.PuestoEmpresaAntecedenteLaboral + "',DuracionPustoAntecedenteLaboral= '" + AntLAb.DuracionPustoAntecedenteLaboral + "',AntecedenteRTEP='" + AntLAb.AntecedenteRTEP + "' " +
                                     "Where IdEmpleado=" + IdEmpleado + "");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        InserLaborales = com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return InserLaborales;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public int InsertEmpleadoHistoriaClinica(EntEmpleado EntEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserLaborales = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append(" INSERT INTO dbo.tb_EmpleadoHistoriaClinica ( NombreEmpleado ,IdGenero ,IdEstadoCivil ,IdEscolaridad ,FechaNacimiento ,Edad ,FechaAlta ,Estatus,IdEmpresa)" +
                                 " VALUES  ( '" + EntEmpleado.NombreCompleto + "' ," + EntEmpleado.IdGenero + " , " + EntEmpleado.EstadoCivil.IdCatEstadoCivil + " , " + EntEmpleado.Escolaridad.IdCatEscolaridad + " , '" + EntEmpleado.FechaNacimiento + "' , '" + EntEmpleado.Edad + "' , GETDATE() , 1 ," + EntEmpleado.Empresa.IdEmpresa + " )");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    InserLaborales = com.ExecuteNonQuery();

                    return InserLaborales;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable GetIdEmpleadoHistoriaClinica(EntEmpleado EntEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdEmpleadoExterno FROM dbo.tb_EmpleadoHistoriaClinica WHERE NombreEmpleado='" + EntEmpleado.NombreCompleto + "' AND FechaNacimiento= '" + EntEmpleado.FechaNacimiento + "' AND FechaAlta= '" + EntEmpleado.FechaAltaPrograma + "' ");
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

        public int InsertEmpleadoTemporal(EntEmpleado EntEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserLaborales = 0;
                    StringBuilder Query = new StringBuilder();
                    Query.Append(" INSERT INTO dbo.tb_Empleados (IdEmpresa, NoColaborador, ApellidoPaterno, ApellidoMaterno, Nombres, IdGenero, FechaNacimiento, " +
               "Edad, CURP, RFC, IdCatEstadoCivil, LugarNacimiento, IdCatNacionalidad, IdCatEscolaridad, Fotografia, " +
             " Calle, Numero, IdCP, TelefonoParticular, TelefonoOficina, ExtensionOficina, Celular, EMail, " +
             " FechaAltaEmpresa, FechaBajaEmpresa, FechaAltaPrograma, FechaBajaPrograma, IdCatNivel, IdCatLugarTrabajo, " +
             " IdServicioMedico, DescServiciomedico, IdCatReligion, TipoColaborador, Estatus, CedulaProfesional) " +
             "VALUES( " + EntEmpleado.Empresa.IdEmpresa + ", " +
            "  'TEMPORAL', dbo.encriptionValue('    '), dbo.encriptionValue('    '), " +
             " dbo.encriptionValue('" + EntEmpleado.NombreCompleto + "'), " +
            " " + EntEmpleado.IdGenero + " , " +
            "  dbo.encriptionValue('" + EntEmpleado.FechaNacimiento + "'), " +
            "   dbo.encriptionValue('" + EntEmpleado.Edad + "'), " +
            "  NULL, NULL, " + EntEmpleado.EstadoCivil.IdCatEstadoCivil + ", '', 73, " + EntEmpleado.Escolaridad.IdCatEscolaridad + ", NULL, NULL, NULL, 1, '', '', '', NULL, dbo.encriptionValue('temporal@empresa.com'), GETDATE(), null, " +
            "  GETDATE(), null, null, 1, 0, NULL, 11, 1, 1, NULL) ");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    InserLaborales = com.ExecuteNonQuery();

                    return InserLaborales;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable GetIdEmpleadoTempral(EntEmpleado EntEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdEmpleado FROM tb_Empleados WHERE NoColaborador='TEMPORAL'  AND dbo.decryptValue(Nombres) = '" + EntEmpleado.NombreCompleto + "'  AND  dbo.decryptValue(FechaNacimiento) = '" + EntEmpleado.FechaNacimiento + "'   AND  IdEmpresa = " + EntEmpleado.Empresa.IdEmpresa + "");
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


        public int EliminaAntecedentesLaborales( int regresoIdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserLaborales = 0;
                    StringBuilder Query = new StringBuilder();
                    //EntAntecedentesLaborales AntLAb = new Entity.EntAntecedentesLaborales();
                    Query.Append("DELETE  FROM tb_AntecedentesLaborales WHERE IdEmpleado = " + regresoIdEmpleado);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    InserLaborales = com.ExecuteNonQuery();

                    return InserLaborales;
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