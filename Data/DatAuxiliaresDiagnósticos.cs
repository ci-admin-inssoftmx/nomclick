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
    public class DatAuxiliaresDiagnósticos
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public DataTable CatAuxiliares()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select cat.IdCatAuxDiagnostico,cat.DescCatAuxDiagnostico,tipo.IdTipoAuxiliares, tipo.DescTipoAuxiliares " +
                                  "from tb_CatAuxiliaresDiagnosticos as cat " +
                                  "inner Join tb_TipoAuxiliaresDiagnosticos as tipo on tipo.IdTipoAuxiliares = cat.IdTipoAuxiliares   ORDER BY IdCatAuxDiagnostico asc");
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
        public List<EntCatAuxiliaresDiagnosticos> listaAuxiliares()
        {
            try
            {
                DataTable dt = new DataTable();
                dt = CatAuxiliares();
                List<EntCatAuxiliaresDiagnosticos> listaAux = new List<EntCatAuxiliaresDiagnosticos>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatAuxiliaresDiagnosticos Aux = new EntCatAuxiliaresDiagnosticos();
                    Aux.IdCatAuxDiagnostico = Convert.ToInt32(dr["IdCatAuxDiagnostico"]);
                    Aux.DescCatAuxDiagnostico = (dr["DescCatAuxDiagnostico"].ToString());
                    Aux.TipoAuxiliares = new EntTipoAuxiliaresDiagnosticos();
                    Aux.TipoAuxiliares.IdTipoAuxiliares = Convert.ToInt32(dr["IdTipoAuxiliares"]);
                    Aux.TipoAuxiliares.DescTipoAuxiliares = (dr["DescTipoAuxiliares"].ToString());
                    listaAux.Add(Aux);
                }
                return listaAux;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public int InsertarAuxDiag(List<EntAuxiliaresDiagnosticos> lstAux)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserLaborales = 0;
                    foreach (EntAuxiliaresDiagnosticos AntLAb in lstAux)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("insert into tb_AuxiliaresDiagnosticos (IdCatAuxDiagnostico,Normal,Hallazgos,IdEmpleado,Fecha) " +
                                     "values(" + AntLAb.AuxDiagnostico.IdCatAuxDiagnostico + ",'" + AntLAb.Normal + "','" + AntLAb.Hallazgos + "'," + AntLAb.IdEmpleado + ",'" + AntLAb.Fecha.Date.ToShortDateString() + "')");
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

        public DataTable DatosDiagnosticoLaboral(int IdEmpleado, string Fecha)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select IdCatAuxDiagnostico, Normal, Hallazgos from tb_AuxiliaresDiagnosticos " +
                                "where IdEmpleado = " + IdEmpleado + " and Fecha='" + Fecha + "' ");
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

        public List<EntAuxiliaresDiagnosticos> lstSelectModLab(int IdEmpleado, string Fecha)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = DatosDiagnosticoLaboral(IdEmpleado, Fecha);
                List<EntAuxiliaresDiagnosticos> lstDiag = new List<EntAuxiliaresDiagnosticos>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntAuxiliaresDiagnosticos Diag = new EntAuxiliaresDiagnosticos();
                    Diag.AuxDiagnostico = new EntCatAuxiliaresDiagnosticos();
                    Diag.AuxDiagnostico.IdCatAuxDiagnostico = Convert.ToInt32(dr["IdCatAuxDiagnostico"].ToString());
                    Diag.Normal = dr["Normal"].ToString();
                    Diag.Hallazgos = dr["Hallazgos"].ToString();

                    lstDiag.Add(Diag);
                }
                return lstDiag;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int UpdateAuxDiag(List<EntAuxiliaresDiagnosticos> lstAux)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserLaborales = 0;
                    foreach (EntAuxiliaresDiagnosticos AntLAb in lstAux)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("update tb_AuxiliaresDiagnosticos set Normal='" + AntLAb.Normal + "',Hallazgos='" + AntLAb.Hallazgos + "' " +
                                                    "Where IdEmpleado=" + AntLAb.IdEmpleado + " and Fecha='" + AntLAb.Fecha.ToShortDateString() + "' and IdCatAuxDiagnostico=" + AntLAb.AuxDiagnostico.IdCatAuxDiagnostico + "");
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

        /// <summary>
        /// Sobrecarga para el metodo deleteArchivos
        /// </summary>
        /// <param name="idHistoriaClinica">id de historia para modificar</param>
        /// <param name="idArchivos">id de archivos que NO se van a ELIMINAR (deben venir separados por coma)</param>
        /// <returns></returns>
        public int deleteArchivos(int idHistoriaClinica, string idArchivos)
        {
            int LineasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append(" DELETE FROM tb_AuxiliaresDiagnosticosArchivo " +
                                " where idHistoriaClinica = " + idHistoriaClinica);
                    query.Append(" AND IdAuxiliaresDiagnosticosArchivo NOT IN (" + ((idArchivos == "") ? "0" : idArchivos) + ")");
                    SqlCommand comm = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    comm.ExecuteNonQuery();
                    connection.Close();
                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

        }
        public int deleteArchivos(int idHistoriaClinica)
        {
            int LineasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append(" DELETE FROM tb_AuxiliaresDiagnosticosArchivo " +
                                " where idHistoriaClinica = " + idHistoriaClinica);
                    SqlCommand comm = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    comm.ExecuteNonQuery();
                    connection.Close();
                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

        }
        //Archivos auxiliares y diagnostico

        public int insertaArchivosAuxiliares(List<EntAuxiliaresDiagnosticoArchivo> EntArchivo, int idHistoriaClinica)
        {
            int LineasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append(" DELETE FROM tb_AuxiliaresDiagnosticosArchivo " +
                                " where idHistoriaClinica = " + idHistoriaClinica);
                    SqlCommand comm = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    comm.ExecuteNonQuery();
                    connection.Close();

                    foreach (EntAuxiliaresDiagnosticoArchivo archivo in EntArchivo)
                    {

                        SqlCommand com = new SqlCommand("Spr_InsertArchivosAuxiliaresDiagnosticos", connection);
                        com.CommandType = CommandType.StoredProcedure;
                        com.Parameters.AddWithValue("@Archivo", archivo.Archivo);
                        com.Parameters.AddWithValue("@NombreArchivo", archivo.NombreArchivo);
                        com.Parameters.AddWithValue("@ExtensionArchivo", archivo.ExtensionArchivo);
                        com.Parameters.AddWithValue("@IdTipoAuxiliares", archivo.IdTipoAuxiliares);
                        com.Parameters.AddWithValue("@IdHistoriaClinica", archivo.IdHistoriaClinica);
                        connection.Open();
                        LineasAfectadas = com.ExecuteNonQuery();

                        connection.Close();
                    }
                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int insertaArchivo(EntAuxiliaresDiagnosticoArchivo EntArchivo)
        {
            int LineasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                        SqlCommand com = new SqlCommand("Spr_InsertArchivosAuxiliaresDiagnosticos", connection);
                        com.CommandType = CommandType.StoredProcedure;
                        com.Parameters.AddWithValue("@Archivo", EntArchivo.Archivo);
                        com.Parameters.AddWithValue("@NombreArchivo", EntArchivo.NombreArchivo);
                        com.Parameters.AddWithValue("@ExtensionArchivo", EntArchivo.ExtensionArchivo);
                        com.Parameters.AddWithValue("@IdTipoAuxiliares", EntArchivo.IdTipoAuxiliares);
                        com.Parameters.AddWithValue("@IdHistoriaClinica", EntArchivo.IdHistoriaClinica);
                        connection.Open();
                        LineasAfectadas = com.ExecuteNonQuery();

                        connection.Close();
                    }
                    return LineasAfectadas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int insertChunked(string fragmento, int idHistoriaClinica, int idTipoAuxiliar)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int insertChunk = 0;

                    StringBuilder Query = new StringBuilder();
                    Query.Append("insert into ChunkArchive (chunk,tipoAuxiliar,idIdentificador) " +
                                 "values('" + fragmento + "'," + idTipoAuxiliar + "," + idHistoriaClinica + ")");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    insertChunk = com.ExecuteNonQuery();
                    connection.Close();


                    return insertChunk;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<String> getChunked(int idHistoriaClinica, int idTipoAuxiliar)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = getChunkedd(idHistoriaClinica, idTipoAuxiliar);
                List<String> listaAux = new List<String>();
                foreach (DataRow dr in dt.Rows)
                {
                    String chunkedFile = (dr["chunk"].ToString());
                    listaAux.Add(chunkedFile);
                }
                return listaAux;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public DataTable getChunkedd(int idHistoriaClinica, int idTipoAuxiliar)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT chunk,tipoAuxiliar,idIdentificador FROM ChunkArchive where tipoAuxiliar = " + idTipoAuxiliar + " and idIdentificador = " + idHistoriaClinica +" order by idChunk asc");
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

        public int deleteChunkedArchivos(int idHistoriaClinica, int idTipoAuxiliara)
        {
            int LineasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append(" DELETE FROM ChunkArchive " +
                                " where tipoAuxiliar = " + idTipoAuxiliara + " and idIdentificador =" + idHistoriaClinica);
                    SqlCommand comm = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    comm.ExecuteNonQuery();
                    connection.Close();
                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

        }

        public int updateArchivosAuxiliares(int IdHistoria ,string tipoArchivo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int InserLaborales = 0;

                    StringBuilder query = new StringBuilder();
                    query.Append(" UPDATE tb_AuxiliaresDiagnosticosArchivo " +
                                " SET Estatus = 0 where idHistoriaClinica = " + IdHistoria +
                                " AND IdTipoAuxiliares = "+ tipoArchivo);
                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    InserLaborales = com.ExecuteNonQuery();
                    connection.Close();


                    return InserLaborales;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public List<EntAuxiliaresDiagnosticoArchivo> getArchivosAuxiliares(int IdHistoria)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = archivosHistoria(IdHistoria);
                List<EntAuxiliaresDiagnosticoArchivo> listaArchivos = new List<EntAuxiliaresDiagnosticoArchivo>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntAuxiliaresDiagnosticoArchivo Aux = new EntAuxiliaresDiagnosticoArchivo();
                    Aux.IdAuxiliaresDiagnosticoArchivo = Convert.ToInt32(dr["IdAuxiliaresDiagnosticosArchivo"]);
                    //Aux.Archivo =  (byte[])dr["Archivo"];

                    //byte[] objImgByte = (byte[])dr["Archivo"];
                    //string base64String = Convert.ToBase64String(objImgByte, 0, objImgByte.Length);
                    //Aux.Archivo64 = base64String;
                    Aux.NombreArchivo = (dr["NombreArchivo"].ToString());
                    Aux.ExtensionArchivo = (dr["ExtensionArchivo"].ToString());
                    Aux.IdTipoAuxiliares = Convert.ToInt32(dr["IdTipoAuxiliares"]);
                    Aux.IdHistoriaClinica = Convert.ToInt32(dr["IdHistoriaClinica"]);
                    Aux.Estatus = Convert.ToInt32(dr["Estatus"]);
                    Aux.Tamano = dr["Tamano"].ToString();
                    listaArchivos.Add(Aux);
                }
                return listaArchivos;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public DataTable archivosHistoria(int idHistoria)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder QueryP = new StringBuilder();
                    QueryP.Append("SELECT IdAuxiliaresDiagnosticosArchivo, NombreArchivo ,ExtensionArchivo ,IdTipoAuxiliares ,IdHistoriaClinica , Estatus, DATALENGTH(Archivo) as Tamano FROM dbo.tb_AuxiliaresDiagnosticosArchivo WHERE IdHistoriaClinica = " + idHistoria+" and Estatus= 1");
                    SqlCommand com = new SqlCommand(QueryP.ToString(), connection);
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

        /// <summary>
        /// Metodo para consultar un archivo y sus propiedades
        /// </summary>
        /// <param name="IdHistoria">...</param>
        /// <param name="idArchivo">...</param>
        /// <returns></returns>
        public DataTable ArchivosHistoriaClinica(int IdHistoria, int idArchivo)
        {
            try
            {
                DataTable dt = new DataTable();
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder QueryP = new StringBuilder();
                    QueryP.Append("SELECT Archivo, NombreArchivo ,ExtensionArchivo FROM dbo.tb_AuxiliaresDiagnosticosArchivo ");
                    QueryP.Append("WHERE IdHistoriaClinica = " + IdHistoria + " and Estatus= 1 AND IdAuxiliaresDiagnosticosArchivo = " + idArchivo);
                    SqlCommand com = new SqlCommand(QueryP.ToString(), connection);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    da.Fill(dt);
                }
                return dt;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

    }
}
